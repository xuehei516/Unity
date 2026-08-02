using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//房间的类型，例如：可以创建一个名为 RoomNodeType_Boss 的资产，并把 isBossRoom 勾选上
[CreateAssetMenu(fileName = "RoomNodeType_", menuName = "Scriptable Objects/Dungeon/Room Node Type")]
public class RoomNodeTypeSO : ScriptableObject
{
	//节点类型名称
	public string roomNodeTypeName;

    #region Header
    [Header("是否在编辑器菜单中显示。默认为 true。用于控制你的自定义编辑器")]
	#endregion Header
	public bool displayInNodeGraphEditor = true;
	#region Header
	[Header("是否为走廊")]
	#endregion Header
	public bool isCorridor;
	#region Header
	[Header("是否为南北向走廊")]
	#endregion Header
	public bool isCorridorNS;
	#region Header
	[Header("是否为东西向走廊")]
	#endregion Header
	public bool isCorridorEW;
	#region Header
	[Header("是否为入口起点")]
	#endregion Header
	public bool isEntrance;
	#region Header
	[Header("是否为 Boss 房")]
	#endregion Header
	public bool isBossRoom;
	#region Header
	[Header("是否为空房间")]
	#endregion Header
	public bool isNone;

#if UNITY_EDITOR
	//仅在编辑器中调用，编辑器中的脚本被加载或值被更改时调用
	//nameof语法糖，获取变量名字符串，避免硬编码写错
	//判断当前对象的 roomNodeTypeName 是否为空字符串，如果是，则在编辑器中显示一个错误消息
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckEmptyString(this, nameof(roomNodeTypeName), roomNodeTypeName);
	}
#endif
}
