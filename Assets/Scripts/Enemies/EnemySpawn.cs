using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn : SingletonMonbehaviour<EnemySpawn>
{
	/// <summary>
	/// 要生成的敌人数量
	/// </summary>
    private int enemiesToSpawn;
	/// <summary>
	/// 已生成的敌人数量总数，用于给敌人编号
	/// </summary>
	private int enemiesSpawnedSoFar;
	/// <summary>
	/// 当前房间中存在的敌人数量
	/// </summary>
	private int currentEnemyCount;
	/// <summary>
	/// 敌人最大同时存在数量
	/// </summary>
	private int enemyMaxConcurrentSpawnNumber;
	private Room currentRoom;
    private RoomEnemySpawnParameters roomEnemySpawnParameter;

	private void OnEnable()
	{
		StaticEventHandler.OnRoomChanged += StaticEventHandler_OnRoomChanged;
	}

	private void OnDisable()
	{
		StaticEventHandler.OnRoomChanged -= StaticEventHandler_OnRoomChanged;
	}

	private void StaticEventHandler_OnRoomChanged(RoomChangedEventArgs roomChangedEventArgs)
	{
		currentEnemyCount = 0;
		enemiesSpawnedSoFar = 0;

		currentRoom = roomChangedEventArgs.room;

		MusicManager.Instance.PlayMusic(currentRoom.ambientMusicSO, 0.4f, 2f);

		// 如果当前房间是走廊或者入口，则不生成敌人
		if (currentRoom.roomNodeType.isCorridor || currentRoom.roomNodeType.isEntrance)
		{
			return;
		}
		// 如果房间敌人已经被清空，则不生成敌人
		if (currentRoom.isClearedOfEnemies)
		{
			return;
		}

		// 获取当前房间的敌人生成参数
		roomEnemySpawnParameter = currentRoom.GetRoomEnemySpawnParameters(GameManager.Instance.GetCurrentDungeonLevel());

		// 获取敌人生成数量
		enemiesToSpawn = currentRoom.GetNumberOfEnemiesToSpawn(GameManager.Instance.GetCurrentDungeonLevel());

		if (enemiesToSpawn == 0)
		{
			currentRoom.isClearedOfEnemies = true;
			return;
		}

		MusicManager.Instance.PlayMusic(currentRoom.battleMusicSO, 0.4f, 0.5f);

		enemyMaxConcurrentSpawnNumber = GetConcurrentEnemies();

		currentRoom.instantiatedRoom.LockDoors();

		SpawnEnemies();
	}

	/// <summary>
	/// 实际生成敌人方法
	/// </summary>
	private void SpawnEnemies()
	{
		if (GameManager.Instance.gameState == GameState.bossStage)
		{
			GameManager.Instance.previousGameState = GameManager.Instance.gameState;
			GameManager.Instance.gameState = GameState.engagingBoss;
		}

		else if (GameManager.Instance.gameState == GameState.playingLevel)
		{
			GameManager.Instance.previousGameState = GameManager.Instance.gameState;
			GameManager.Instance.gameState = GameState.engagingEnemies;
		}

		StartCoroutine(SpawnEnemiesRoutine());
	}

	private IEnumerator SpawnEnemiesRoutine()
	{
		Grid grid = currentRoom.instantiatedRoom.grid;

		RandomSpawnableObject<EnemyDetailsSO> randomEnemyHelperClass = new RandomSpawnableObject<EnemyDetailsSO>(currentRoom.enemiesByLevelList);

		// 如果当前房间有出生点才生成敌人
		if (currentRoom.spawnPositionArray.Length > 0)
		{
			for (int i = 0; i < enemiesToSpawn; i++)
			{
				while(currentEnemyCount >= enemyMaxConcurrentSpawnNumber)
				{
					yield return null;
				}

				// 随机获取一个出生点
				Vector3Int cellPosition = (Vector3Int)currentRoom.spawnPositionArray[Random.Range(0, currentRoom.spawnPositionArray.Length)];

				CreateEnemy(randomEnemyHelperClass.GetItem(), grid.CellToWorld(cellPosition));

				yield return new WaitForSeconds(GetEnemySpawnInterval());
			}
		}	
	}

	/// <summary>
	/// 获取敌人生成间隔
	/// </summary>
	/// <returns></returns>
	private float GetEnemySpawnInterval()
	{
		return (Random.Range(roomEnemySpawnParameter.minSpawnInterval, roomEnemySpawnParameter.maxSpawnInterval));
	}

	/// <summary>
	/// 获取最多敌人存在数量
	/// </summary>
	/// <returns></returns>
	private int GetConcurrentEnemies()
	{
		return Random.Range(roomEnemySpawnParameter.minConcurrentEnemies, roomEnemySpawnParameter.maxConcurrentEnemies);
	}
	
	/// <summary>
	/// 创建敌人实例
	/// </summary>
	/// <param name="enemyDetailsSO"></param>
	/// <param name="spawnPosition"></param>
	private void CreateEnemy(EnemyDetailsSO enemyDetailsSO, Vector3 spawnPosition)
	{
		enemiesSpawnedSoFar++;
		currentEnemyCount++;

		DungeonLevelSO dungeonLevelSO = GameManager.Instance.GetCurrentDungeonLevel();

		GameObject enemy = Instantiate(enemyDetailsSO.enemyPrefab, spawnPosition, Quaternion.identity, transform);

		enemy.GetComponent<Enemy>().InitializeEnemy(enemyDetailsSO, enemiesSpawnedSoFar, dungeonLevelSO);
	
		enemy.GetComponent<DestroyedEvent>().OnDestroyed += Enemy_OnDestroyed;
	}

	private void Enemy_OnDestroyed(DestroyedEvent destroyedEvent, DestroyedEventArgs destroyedEventArgs)
	{
		destroyedEvent.OnDestroyed -= Enemy_OnDestroyed;

		currentEnemyCount--;

		StaticEventHandler.CallPointsScoredEvent(destroyedEventArgs.points);

		// 如果当前敌人数量小于等于0，并且已经生成的敌人数量等于要生成的敌人数量，则说明当前房间的敌人已经被清空
		if (currentEnemyCount <= 0 && enemiesSpawnedSoFar == enemiesToSpawn)
		{
			currentRoom.isClearedOfEnemies = true;

			if (GameManager.Instance.gameState == GameState.engagingEnemies)
			{
				GameManager.Instance.previousGameState = GameManager.Instance.gameState;
				GameManager.Instance.gameState = GameState.playingLevel;
			}
			else if(GameManager.Instance.gameState == GameState.engagingBoss)
			{
				GameManager.Instance.previousGameState = GameManager.Instance.gameState;
				GameManager.Instance.gameState = GameState.bossStage;
			}

			currentRoom.instantiatedRoom.UnlockDoors(Settings.doorUnlockDelay);

			MusicManager.Instance.PlayMusic(currentRoom.ambientMusicSO, 0.4f, 2f);

			StaticEventHandler.CallRoomEnemiesDefeatedEvent(currentRoom);
		}
	}
}
