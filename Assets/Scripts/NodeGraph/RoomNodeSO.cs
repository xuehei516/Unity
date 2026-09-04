using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

/// <summary>
/// 表示地牢节点图中的一个单独的房间节点。
/// 存储了该节点的基本属性、所属图表以及与其他节点的连接关系（父子关系）。
/// </summary>
public class RoomNodeSO : ScriptableObject
{
    // 此节点的全局唯一标识符 由 GUID 生成，用于在序列化和连接时唯一确定该节点
    public string id;

    // 连接到此节点的所有父级节点 ID 列表
    public List<string> parentRoomNodeIDList = new List<string>();

    // 此节点连接到的所有子级节点 ID 列表
    public List<string> childRoomNodeIDList = new List<string>();

    // 对此节点所属的主房间节点图的引用
    [HideInInspector] public RoomNodeGraphSO roomNodeGraph;

    // 当前房间节点的具体类型（例如：Entrance, BossRoom, Corridor 等）
    public RoomNodeTypeSO roomNodeType;

    // 全局的所有房间类型列表的引用 (常用于在自定义编辑器中进行类型的切换或验证)
    [HideInInspector] public RoomNodeTypeListSO roomNodeTypeList;

    #region Editor code
#if UNITY_EDITOR
    [HideInInspector] public Rect rect;
    [HideInInspector] public bool isLeftClickDragging = false;
    [HideInInspector] public bool isSelected = false;
    /// <summary>
    /// 房间节点初始化函数
    /// </summary>
    /// <param name="rect"></param>
    /// <param name="nodeGraph"></param>
    /// <param name="roomNodeType"></param>
    public void Initialise(Rect rect, RoomNodeGraphSO nodeGraph, RoomNodeTypeSO roomNodeType)
    {
        this.rect = rect;
        this.id = Guid.NewGuid().ToString();
        this.name = "RoomNode";
        this.roomNodeGraph = nodeGraph;
        this.roomNodeType = roomNodeType;

        roomNodeTypeList = GameResources.Instance.roomNodeTypeList;

    }
    /// <summary>
    /// 绘制函数
    /// </summary>
    /// <param name="nodeStyle"></param>
    public void Draw(GUIStyle nodeStyle)
    {
        //rect是节点在编辑器窗口中的位置和大小，nodeStyle是节点的视觉样式（背景图、边框等）
        //强行圈出一段指定坐标和尺寸的局部矩形区域
        GUILayout.BeginArea(rect, nodeStyle);

        //与EndChangeCheck（）配对使用，监测在编辑器中是否有任何GUI元素发生了变化，有变化则标记为Dirty，确保修改会被保存
        EditorGUI.BeginChangeCheck();

        //如果当前节点已经有父节点连接，或者它是一个入口节点，就直接显示它的类型名称，不允许更改
        if (parentRoomNodeIDList.Count > 0 || roomNodeType.isEntrance)
        {
            EditorGUILayout.LabelField(roomNodeType.roomNodeTypeName);
        }
        else
        {
            //如果房间节点有类型，则默认选中
            int selected = roomNodeTypeList.list.FindIndex(x => x == roomNodeType);

            ///<summary>
            ///EditorGUILayout.Popup 会在节点面板上画出一个下拉框。
            /// - "" 表示下拉框前面不带文本标签。
            /// - selected 是下拉框打开时的默认选中项。
            /// - GetRoomNodeTypesToDisplay() 提供下拉框中显示的所有选项文本（字符串数组）。
            /// 用户操作下拉框后，selection 会接收到用户新选中的那个类型的索引。
            ///</summary>
            int selection = EditorGUILayout.Popup("", selected, GetRoomNodeTypesToDisplay());

            // 根据用户选中的新索引，将当前节点的 roomNodeType 替换为列表中对应的新类型
            roomNodeType = roomNodeTypeList.list[selection];

            //selected表示更改前的类型索引，selection表示更改后的类型索引，如果两者不同，说明用户更改了房间类型
            //如果用户更改了房间类型，并且新旧类型之间存在走廊或Boss房间的连接规则被违反了，就需要断开这些不合法的连接
            if (roomNodeTypeList.list[selected].isCorridor && !roomNodeTypeList.list[selection].isCorridor ||
                !roomNodeTypeList.list[selected].isCorridor && roomNodeTypeList.list[selection].isCorridor ||
                !roomNodeTypeList.list[selected].isBossRoom && roomNodeTypeList.list[selection].isBossRoom)
            {
                if (childRoomNodeIDList.Count > 0)
                {
                    //遍历当前房间节点的子节点ID列表，找到对应的子节点，并删除它们之间的父子
                    for (int i = childRoomNodeIDList.Count - 1; i >= 0; i--)
                    {
                        //通过子节点ID列表中的ID在房间图字典里找到对应的子节点
                        RoomNodeSO childRoomNode = roomNodeGraph.GetRoomNode(childRoomNodeIDList[i]);

                        if (childRoomNode != null)
                        {
                            RemoveChildRoomNodeIDFromRoomNode(childRoomNode.id);

                            childRoomNode.RemoveParentRoomNodeIDFromRoomNode(id);
                        }
                    }
                }
            }
        }



        if (EditorGUI.EndChangeCheck())
        {
            EditorUtility.SetDirty(this);
        }

        GUILayout.EndArea();

    }
    /// <summary>
    /// 从全局房间类型列表中提取出需要在节点编辑器中显示的类型名称，返回一个字符串数组
    /// </summary>
    /// <returns></returns>
    private string[] GetRoomNodeTypesToDisplay()
    {
        string[] roomArray = new string[roomNodeTypeList.list.Count];

        for (int i = 0; i < roomNodeTypeList.list.Count; i++)
        {
            if (roomNodeTypeList.list[i].displayInNodeGraphEditor)
            {
                roomArray[i] = roomNodeTypeList.list[i].roomNodeTypeName;
            }
        }
        return roomArray;
    }
    /// <summary>
    /// 处理编辑器窗口中在节点上的事件（鼠标点击、拖动等）
    /// </summary>
    /// <param name="currentEvent"></param>
    public void ProcessEvents(Event currentEvent)
    {
        switch (currentEvent.type)
        {
            case EventType.MouseDown:
                ProcessMouseDownEvent(currentEvent);
                break;
            case EventType.MouseUp:
                ProcessMouseUpEvent(currentEvent);
                break;
            case EventType.MouseDrag:
                ProcessMouseDragEvent(currentEvent);
                break;

            default:
                break;
        }
    }

    /// <summary>
    /// 专门处理鼠标按下事件
    /// </summary>
    /// <param name="currentEvent"></param>
    private void ProcessMouseDownEvent(Event currentEvent)
    {
        if (currentEvent.button == 0) //左键
        {
            ProcessLeftClickDownEvent();
        }
        else if (currentEvent.button == 1) //右键
        {
            ProcessRightClickDownEvent(currentEvent);
        }
    }

    /// <summary>
    /// 当用户按下左键时触发，将该节点设置为当前选中的对象，以便在编辑器中显示其属性。
    /// </summary>
    private void ProcessLeftClickDownEvent()
    {
        //也在Unity编辑器中选中这个节点，以便在Inspector窗口显示它的属性
        Selection.activeObject = this;

        if (!isSelected)
            isSelected = true;
        else if (isSelected)
            isSelected = false;
    }

    /// <summary>
    /// 当用户按下右键时触发，调用房间节点图的 SetNodeToDrawConnectionLineFrom 方法，开始从当前节点绘制连接线，并将当前鼠标位置传递给该方法以更新连线的起点位置。
    /// </summary>
    /// <param name="currentEvent"></param>
    private void ProcessRightClickDownEvent(Event currentEvent)
    {
        roomNodeGraph.SetNodeToDrawConnectionLineFrom(this, currentEvent.mousePosition);
    }

    /// <summary>
    /// 专门处理鼠标抬起事件
    /// </summary>
    /// <param name="currentEvent"></param>
    private void ProcessMouseUpEvent(Event currentEvent)
    {
        if (currentEvent.button == 0) //左键
        {
            ProcessLeftClickUpEvent();
        }
    }

    /// <summary>
    /// 当用户抬起左键时触发，结束节点的拖动状态和选中状态。
    /// </summary>
    private void ProcessLeftClickUpEvent()
    {
        if (isLeftClickDragging)
        {
            isLeftClickDragging = false;
        }
    }

    /// <summary>
    /// 专门处理鼠标拖动节点事件
    /// </summary>
    /// <param name="currentEvent"></param>
    private void ProcessMouseDragEvent(Event currentEvent)
    {
        if (currentEvent.button == 0) //左键
        {
            ProcessLeftClickDragEvent(currentEvent);
        }
    }

    /// <summary>
    /// 当用户在节点上按住左键并拖动时触发，更新节点的位置以实现拖动效果，并标记GUI已改变以便刷新显示。
    /// </summary>
    /// <param name="currentEvent"></param>
    private void ProcessLeftClickDragEvent(Event currentEvent)
    {

        isLeftClickDragging = true;

        DragNode(currentEvent.delta);
        GUI.changed = true;

    }

    /// <summary>
    /// 根据鼠标拖动的距离（delta），更新节点的位置，并标记为Dirty以确保修改会被保存。
    /// </summary>
    /// <param name="delta"></param>
    public void DragNode(Vector2 delta)
    {
        rect.position += delta;
        //当节点被拖动时，标记为Dirty，确保修改会被保存
        EditorUtility.SetDirty(this);
    }

    public bool AddChildRoomNodeIDToRoomNode(string childID)
    {
        if (IsChildRoomValid(childID))
        {
            childRoomNodeIDList.Add(childID);
            EditorUtility.SetDirty(this);
            return true;
        }

        return false;
    }

    public bool AddParentRoomNodeIDToRoomNode(string parentID)
    {
        parentRoomNodeIDList.Add(parentID);
        EditorUtility.SetDirty(this);
        return true;
    }

    public bool RemoveChildRoomNodeIDFromRoomNode(string childID)
    {
        if (childRoomNodeIDList.Contains(childID))
        {
            childRoomNodeIDList.Remove(childID);
            return true;
        }
        return false;
    }


    public bool RemoveParentRoomNodeIDFromRoomNode(string childID)
    {
        if (parentRoomNodeIDList.Contains(childID))
        {
            parentRoomNodeIDList.Remove(childID);
            return true;
        }
        return false;
    }

    //验证要连接的子节点是否合法,childID是将要被连接节点的ID
    private bool IsChildRoomValid(string childID)
    {
        bool isConnectedBossNodeAlready = false;

        //遍历所有房间节点，找到boss房间，并检查boss房间是否有父节点
        foreach (RoomNodeSO roomNode in roomNodeGraph.roomNodeList)
        {
            if (roomNode.roomNodeType.isBossRoom && roomNode.parentRoomNodeIDList.Count > 0)
            {
                isConnectedBossNodeAlready = true;
            }
        }

        //如果要连接的子节点是boss房间，并且已经有一个父节点连接到另一个boss房间了，则连接无效
        if (roomNodeGraph.GetRoomNode(childID).roomNodeType.isBossRoom && isConnectedBossNodeAlready)
        {
            return false;
        }

        //如果要连接的子节点的类型是None（无效类型），则连接无效
        if (roomNodeGraph.GetRoomNode(childID).roomNodeType.isNone)
        {
            return false;
        }

        //如果要连接的子节点已经在当前节点的子节点列表中，则连接无效（避免重复连接）
        if (childRoomNodeIDList.Contains(childID))
        {
            return false;
        }

        //如果要连接的子节点的ID与当前节点的ID相同，则连接无效（避免自连接）
        if (id == childID)
        {
            return false;
        }

        //如果要连接的子节点已经在当前节点的父节点列表中，则连接无效（避免循环连接）
        if (parentRoomNodeIDList.Contains(childID))
        {
            return false;
        }

        //如果要连接的子节点已经有父节点连接了，则连接无效（避免一个节点有多个父节点）
        if (roomNodeGraph.GetRoomNode(childID).parentRoomNodeIDList.Count > 0)
        {
            return false;
        }

        //如果当前节点和要连接的子节点都是走廊类型，则连接无效（避免走廊之间直接连接）
        if (roomNodeGraph.GetRoomNode(childID).roomNodeType.isCorridor && roomNodeType.isCorridor)
        {
            return false;
        }

        //如果要连接的子节点不是走廊类型，并且当前节点也不是走廊类型，则连接无效（避免房间直接连接房间）
        if (!roomNodeGraph.GetRoomNode(childID).roomNodeType.isCorridor && !roomNodeType.isCorridor)
        {
            return false;
        }

        //如果要连接的子节点是走廊类型，但当前节点已经有最大数量的走廊子节点了，则连接无效（避免一个房间连接过多走廊节点）
        if (roomNodeGraph.GetRoomNode(childID).roomNodeType.isCorridor && childRoomNodeIDList.Count >= Settings.maxChildCorridors)
        {
            return false;
        }

        //如果要连接的子节点是入口节点，则连接无效（避免任何节点连接到入口节点）
        if (roomNodeGraph.GetRoomNode(childID).roomNodeType.isEntrance)
        {
            return false;
        }

        //如果连接的子节点不是走廊类型，并且当前节点已经有子节点了，则连接无效（避免一个走廊节点连接多个非走廊节点）
        if (!roomNodeGraph.GetRoomNode(childID).roomNodeType.isCorridor && childRoomNodeIDList.Count > 0)
        {
            return false;
        }

        return true;
    }


#endif

    #endregion
}
