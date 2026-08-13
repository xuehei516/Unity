using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="DungeonLevel_", menuName = "Scriptable Objects/Dungeon/Dungeon Level")]
public class DungeonLevelSO : ScriptableObject
{
	#region Header 基础关卡细节
	[Space(10)]
	[Header("基础关卡细节")]
	#endregion

	#region 
	[Space(10)]
	[Tooltip("关卡的名称")]
	#endregion
	public string levelName;// 关卡的名称

	#region Header RoomTemplates类型的关卡
	[Space(10)]
	[Header("关卡的RoomTemplates")]
	#endregion

	#region Tooltip
	[Tooltip("关卡中包含的房间模板（RoomTemplates）列表")]
	#endregion
	public List<RoomTemplateSO> roomTemplateList;

	#region
	[Space(10)]
	[Header("关卡的RoomNodeGraphs")]
	#endregion

	#region Tooltip
	[Tooltip("关卡中包含的房间节点图（RoomNodeGraphs）列表")]
	#endregion
	public List<RoomNodeGraphSO> roomNodeGraphsList;


#if UNITY_EDITOR
	private void OnValidate()
	{
		//检查关卡名称，两个列表及其中元素是否为空
		HelperUtilities.ValidateCheckEmptyString(this, nameof(levelName), levelName);

		if (HelperUtilities.ValidateCheckEnumerableValues(this, nameof(roomTemplateList), roomTemplateList))
			return;
		if (HelperUtilities.ValidateCheckEnumerableValues(this, nameof(roomNodeGraphsList), roomNodeGraphsList))
			return;

		//检查roomTemplateList列表中是否包含
		//至少一个东西向走廊的RoomTemplateSO、一个南北向走廊的RoomTemplateSO和一个入口的RoomTemplateSO
		bool isEWCorridor = false;
		bool isNSCorridor = false;
		bool isEntrance = false;

		foreach(RoomTemplateSO roomTemplateSO in roomTemplateList)
		{
			if (roomTemplateSO == null)
				return;

			if (roomTemplateSO.roomNodeType.isCorridorEW)
				isEWCorridor = true;
			if (roomTemplateSO.roomNodeType.isCorridorNS)
				isNSCorridor = true;
			if (roomTemplateSO.roomNodeType.isEntrance)
				isEntrance = true;
		}

		if (isEWCorridor == false)
			Debug.Log($"{name}关卡的roomTemplateList列表中没有包含任何东西向走廊的RoomTemplateSO");
		if (isNSCorridor == false)
			Debug.Log($"{name}关卡的roomTemplateList列表中没有包含任何南北向走廊的RoomTemplateSO");
		if (isEntrance == false)
			Debug.Log($"{name}关卡的roomTemplateList列表中没有包含任何入口的RoomTemplateSO");


		//找到房间节点图
		foreach(RoomNodeGraphSO roomNodeGraphSO in roomNodeGraphsList)
		{
			if (roomNodeGraphSO == null)
				return;

			//找到房间节点图中的房间节点
			foreach (RoomNodeSO roomNodeSO in roomNodeGraphSO.roomNodeList)
			{
				if (roomNodeSO == null)
					continue;

				//跳过已判断的类型
				if (roomNodeSO.roomNodeType.isEntrance || roomNodeSO.roomNodeType.isCorridorEW ||
				 roomNodeSO.roomNodeType.isCorridorNS || roomNodeSO.roomNodeType.isCorridor ||
				 roomNodeSO.roomNodeType.isNone)
					continue;

				bool isRoomNodeTypeFound = false;

				//对于单个房间节点，遍历关卡的roomTemplateList列表，类型一致则表示正常
				foreach (RoomTemplateSO roomTemplateSO in roomTemplateList)
				{
					if (roomTemplateSO == null)
						continue;
					if (roomNodeSO.roomNodeType == roomTemplateSO.roomNodeType)
					{
						isRoomNodeTypeFound = true;
						break;
					}
				}

				if (isRoomNodeTypeFound == false)
					Debug.Log($"{name}关卡的roomNodeGraphsList列表中的{roomNodeGraphSO.name}的roomNodeList列表中" +
						$"的{roomNodeSO.name}的roomNodeType在关卡的roomTemplateList列表中没有找到匹配的RoomTemplateSO");

			}

		}
	}
#endif
}
