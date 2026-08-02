using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//房间节点类型列表
[CreateAssetMenu(fileName = "RoomNodeTypeListSO", menuName = "Scriptable Objects/Dungeon/Room Node Type List")]
public class RoomNodeTypeListSO : ScriptableObject
{
	#region 房间节点类型列表
	[Space(10)]
    [Header("房间类型列表")]
	#endregion
	#region Tooltip
	[Tooltip("持有所有地牢房间的脚本化对象")]
	#endregion
	public List<RoomNodeTypeSO> list;

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckEnumerableValues(this, nameof(list), list);
	}
#endif
}
