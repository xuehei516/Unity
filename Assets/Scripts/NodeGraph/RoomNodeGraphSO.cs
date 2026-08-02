using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 房间节点图的 ScriptableObject。
/// 表示一个完整的地图/地牢布局结构，包含该图表中的所有房间节点。
/// </summary>
[CreateAssetMenu(fileName = "RoomNodeGraph", menuName = "Scriptable Objects/Dungeon/Room Node Graph")]
public class RoomNodeGraphSO : ScriptableObject
{
    /// <summary>
    /// 全局房间节点类型列表的引用 (用于在编辑器中获取所有可用的房间类型)
    /// </summary>
    [HideInInspector] public RoomNodeTypeListSO roomNodeTypeList;

    /// <summary>
    /// 存储此节点图中所有的房间节点实例
    /// </summary>
    [HideInInspector] public List<RoomNodeSO> roomNodeList = new List<RoomNodeSO>();

    /// <summary>
    /// 房间节点字典。
    /// Key 为房间节点的 ID (GUID)，Value 为对应的 RoomNodeSO 实例。
    /// 用于通过 ID 快速查找具体的房间节点
    /// </summary>
    [HideInInspector] public Dictionary<string, RoomNodeSO> roomNodeDictionary = new Dictionary<string, RoomNodeSO>();

	private void Awake()
	{
        LoadRoomNodeDictionary();
	}

	/// 从 roomNodeList 中加载数据到 roomNodeDictionary 中，以便通过 ID 快速查找房间节点
	private void LoadRoomNodeDictionary()
    {
        roomNodeDictionary.Clear();

        foreach(RoomNodeSO node in roomNodeList)
        {
            roomNodeDictionary[node.id] = node;
		}
	}

	/// 通过房间节点 ID 获取对应的 RoomNodeSO 实例
	/// out 允许方法通过参数将内部产生的额外结果“输出”给外部变量，从而实现“一次返回多个值”的效果。
	/// 被out修饰的参数在方法内部必须被赋值，且在方法外部调用时不需要初始化。
	public RoomNodeSO GetRoomNode(string roomNodeID)
    {
        if (roomNodeDictionary.TryGetValue(roomNodeID, out RoomNodeSO roomNode))
        {
            return roomNode;
        }

        return null;
	}

	// 通过房间节点类型获取对应的 RoomNodeSO 实例
	public RoomNodeSO GetRoomNode(RoomNodeTypeSO roomNodeType)
    {
		foreach (RoomNodeSO node in roomNodeList)
		{
			if (node.roomNodeType == roomNodeType)
            {
                return node;
            }
		}

        return null;
	}

    public IEnumerable<RoomNodeSO> GetChildRoomNodes(RoomNodeSO parentroomNodeSO)
    {
        foreach (string childID in parentroomNodeSO.childRoomNodeIDList)
        {
            yield return GetRoomNode(childID);
        }
    }
	#region 对比
	/*
	public List<RoomNodeSO> GetChildRoomNodes(RoomNodeSO parentroomNodeSO)
	{
		// 1. 创建一个临时的 List 用来盛放结果
		List<RoomNodeSO> childNodes = new List<RoomNodeSO>();

		foreach (string childID in parentroomNodeSO.childRoomNodeIDList)
		{
			// 2. 将获取到的子节点添加到 List 中
			childNodes.Add(GetRoomNode(childID));
		}

		// 3. 循环结束后，统一返回组装好的 List
		return childNodes;
	}*/
	#endregion

	#region Editor code
#if UNITY_EDITOR
	//用来记录用户想要从哪一个节点开始画线
	[HideInInspector] public RoomNodeSO roomNodeToDrawLineFrom = null;
	//记录当前连线末端的位置
	[HideInInspector] public Vector2 linePosition;

	public void OnValidate()
	{
		LoadRoomNodeDictionary();
	}

	//触发了“开始拖拽连线”的操作时，编辑器脚本就会调用这个方法
	public void SetNodeToDrawConnectionLineFrom(RoomNodeSO node,Vector2 position)
    {
        roomNodeToDrawLineFrom = node;
        linePosition = position;
	}

#endif

#endregion

}
