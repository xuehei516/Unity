using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RoomEnemySpawnParameters
{
	[Tooltip("地牢关卡")]
	public DungeonLevelSO dungeonLevelSO;

	[Tooltip("最少敌人生成数量")]
	public int minTotalEnemiesToSpawn;

	[Tooltip("最多敌人生成数量")]
	public int maxTotalEnemiesToSpawn;

	[Tooltip("最少同时存在的敌人数量")]
	public int minConcurrentEnemies;

	[Tooltip("最多同时存在的敌人数量")]
	public int maxConcurrentEnemies;

	[Tooltip("最小敌人生成间隔")]
	public int minSpawnInterval;

	[Tooltip("最大敌人生成间隔")]
	public int maxSpawnInterval;
}
