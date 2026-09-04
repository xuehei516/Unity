using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "Room_", menuName = "Scriptable Objects/Dungeon/Room")]
public class RoomTemplateSO : ScriptableObject
{
    [HideInInspector] public string guid;

	#region Header 房间预制体

	[Space(10)]
    [Header("房间预制体")]

    #endregion Header ROOM PREFAB

    #region Tooltip

    [Tooltip("房间预制体（应包含该房间的所有瓦片地图(Tilemaps)和环境游戏对象）")]

    #endregion Tooltip
    public GameObject prefab;

    [HideInInspector] public GameObject previousPrefab; // 用于在复制该对象且更改预制体时重新生成 GUID

    [Tooltip("战斗音乐")]
    public MusicTrackSO battleMusic;

    [Tooltip("环境音乐")]
    public MusicTrackSO ambientMusic;

	#region Header 房间结构

	[Space(10)]
    [Header("房间配置")]

    #endregion Header ROOM CONFIGURATION
    #region Tooltip

    [Tooltip("房间节点类型SO。房间节点类型对应于房间节点图中使用的房间节点。" +
        "唯一的例外是走廊。在房间节点图中仅有抽象的'Corridor'走廊类型。" +
        "而对于房间模板来说，有2种具体的走廊节点类型 - CorridorNS(南北走向) 和 CorridorEW(东西走向)。")]

    #endregion Tooltip
    public RoomNodeTypeSO roomNodeType;

    #region Tooltip
    [Tooltip("房间模板的左下角边界")]
    #endregion Tooltip
    public Vector2Int lowerBounds;

    #region Tooltip
    [Tooltip("房间模板的右上角边界")]
    #endregion Tooltip
    public Vector2Int upperBounds;

    #region Tooltip

    [Tooltip("一个房间最多应有4个门道（出入口）- 分别对应东南西北四个方位。" +
        "这些出入口统一为3格瓦片的宽度，中间那格瓦片的位置即为门道的坐标'position'")]

    #endregion Tooltip
    [SerializeField]
    public List<Doorway> doorwayList;

    #region Tooltip

    [Tooltip("每个房间的可能生成位置（用于生成敌人和宝箱）应以瓦片地图坐标的形式添加到此数组中")]

    #endregion Tooltip
    public Vector2Int[] spawnPositionArray;

    [Header("敌人详情")]

    [Tooltip("保存不同关卡生成敌人列表的列表")]
    public List<SpawnableObjectsByLevel<EnemyDetailsSO>> enemiesByLevelList;

    [Tooltip("保存不同关卡生成敌人参数的列表")]
    public List<RoomEnemySpawnParameters> roomEnemySpawnParametersList;

	/// <summary>
	/// 返回该房间模板的门道（出入口）列表
	/// </summary>
	public List<Doorway> GetDoorwayList()
    {
        return doorwayList;
    }

    #region Validation

#if UNITY_EDITOR

    // 验证 SO 字段
    private void OnValidate()
    {
        // 如果 GUID 为空或者预制体发生更改，则设置唯一的 GUID
        if (guid == "" || previousPrefab != prefab)
        {
            guid = GUID.Generate().ToString();
            previousPrefab = prefab;
            EditorUtility.SetDirty(this);
        }

        HelperUtilities.ValidateCheckEnumerableValues(this, nameof(doorwayList), doorwayList);

        // 检查生成位置是否已有效填充
        HelperUtilities.ValidateCheckEnumerableValues(this, nameof(spawnPositionArray), spawnPositionArray);
    }

#endif

    #endregion Validation
}