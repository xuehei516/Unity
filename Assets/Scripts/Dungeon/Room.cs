using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//用于存储房间生成数据的类，包含房间的基本属性、连接关系以及生成状态等信息
public class Room
{
	#region 变量
	/// <summary>
	/// 房间的唯一标识符
	/// </summary>
	public string id;

	/// <summary>
	/// 对应的房间模板ID
	/// </summary>
	public string templateId;

	/// <summary>
	/// 房间使用的预制体
	/// </summary>
	public GameObject prefab;

	/// <summary>
	/// 房间的节点类型（例如：入口，Boss，宝藏房间等）
	/// </summary>
	public RoomNodeTypeSO roomNodeType;

	/// <summary>
	/// 房间的左下角边界，世界坐标
	/// </summary>
	public Vector2Int lowerBounds;

	/// <summary>
	/// 房间的右上角边界，世界坐标
	/// </summary>
	public Vector2Int upperBounds;

	/// <summary>
	/// 房间模板的左下角边界，prefrab中定义的位置
	/// </summary>
	public Vector2Int templateLowerBounds;

	/// <summary>
	/// 房间模板的右上角边界，prefrab中定义的位置
	/// </summary>
	public Vector2Int templateUpperBounds;

	/// <summary>
	/// 房间内的生成位置数组（用于生成敌人、道具等）
	/// </summary>
	public Vector2Int[] spawnPositionArray;

	/// <summary>
	/// 相连的子房间的ID列表
	/// </summary>
	public List<string> childRoomIDList;

	/// <summary>
	/// 父房间（来源房间）的ID
	/// </summary>
	public string parentRoomID;

	/// <summary>
	/// 房间内的门道列表
	/// </summary>
	public List<Doorway> doorwayList;

	/// <summary>
	/// 标记房间是否已经被放置在场景中
	/// </summary>
	public bool isPositioned = false;

	/// <summary>
	/// 场景中实际生成的房间实例引用
	/// </summary>
	public InstantiatedRoom instantiatedRoom;

	/// <summary>
	/// 房间是否已经被点亮（例如在小地图或视野中可见）
	/// </summary>
	public bool isLit = false;

	/// <summary>
	/// 房间内的敌人是否已被清空
	/// </summary>
	public bool isClearedOfEnemies = false;

	/// <summary>
	/// 玩家之前是否访问过此房间
	/// </summary>
	public bool isPreviouslyVisited = false;

	/// <summary>
	/// 战斗音乐
	/// </summary>
	public MusicTrackSO battleMusicSO;
	
	/// <summary>
	/// 环境音乐
	/// </summary>
	public MusicTrackSO ambientMusicSO;

	[Tooltip("保存房间在不同关卡中生成敌人对象的列表")] 
	public List<SpawnableObjectsByLevel<EnemyDetailsSO>> enemiesByLevelList;

	[Tooltip("保存不同关卡生成敌人参数的列表")]
	public List<RoomEnemySpawnParameters> roomLevelEnemySpawnParametersList;

	#endregion

	public Room()
	{
		childRoomIDList = new List<string>();
		doorwayList = new List<Doorway>();
	}
	

	/// <summary>
	/// 根据传入的地牢关卡获取房间的随机生成敌人总数
	/// </summary>
	/// <param name="dungeonLevelSO"></param>
	/// <returns></returns>
	public int GetNumberOfEnemiesToSpawn(DungeonLevelSO dungeonLevelSO)
	{
		foreach (RoomEnemySpawnParameters roomEnemySpawnParameters in roomLevelEnemySpawnParametersList)
		{
			if (roomEnemySpawnParameters.dungeonLevelSO == dungeonLevelSO)
			{
				return Random.Range(roomEnemySpawnParameters.minTotalEnemiesToSpawn, roomEnemySpawnParameters.maxTotalEnemiesToSpawn + 1);
			}
		}

		return 0;
	}


	/// <summary>
	/// 根据传入的地牢关卡获取房间的敌人生成参数
	/// </summary>
	/// <param name="dungeonLevelSO"></param>
	/// <returns></returns>
	public RoomEnemySpawnParameters GetRoomEnemySpawnParameters(DungeonLevelSO dungeonLevelSO)
	{
		foreach(RoomEnemySpawnParameters roomEnemySpawnParameters in roomLevelEnemySpawnParametersList)
		{
			if (roomEnemySpawnParameters.dungeonLevelSO == dungeonLevelSO)
			{
				return roomEnemySpawnParameters;
			}
		}

		return null;
	}
}
