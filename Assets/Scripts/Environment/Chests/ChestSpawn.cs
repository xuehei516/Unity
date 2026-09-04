using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChestSpawn : MonoBehaviour
{
    [System.Serializable]
    private struct RangeByLevel
    {
        public DungeonLevelSO dungeonLevel;
        [Range(0, 100)] public int min;
        [Range(0, 100)] public int max;
	}

    [Space(10)]
    [Header("宝箱预制体")]

    [Tooltip("宝箱预制体")]
	[SerializeField] private GameObject chestPrefab;

    [Space(10)]
    [Header("生成设置")]

    [Tooltip("宝箱生成的最小概率")]
    [SerializeField] [Range(0,100)] private int chestSpawnChanceMin;

    [Tooltip("宝箱生成的最大概率")]
    [SerializeField] [Range(0,100)] private int chestSpawnChanceMax;

	[Tooltip("每个关卡的宝箱生成概率列表")]
    [SerializeField] private List<RangeByLevel> chestSpawnChanceByLevelList;

    [Space(10)]
    [Header("生成详情")]

    [SerializeField] private ChestSpawnEvent chestSpawnEvent;
    [SerializeField] private ChestSpawnPosition chestSpawnPosition;

    [Tooltip("生成物品的最小数量")]
	[SerializeField] [Range(0, 3)] private int numberOfItemsToSpawnMin;
	[Tooltip("生成物品的最大数量")]
	[SerializeField] [Range(0, 3)] private int numberOfItemsToSpawnMax;

    [Tooltip("每个关卡的武器生成列表")]
	[SerializeField] private List<SpawnableObjectsByLevel<WeaponDetailsSO>> weaponSpawnByLevelList;
    [Tooltip("每个关卡的生命值生成列表")]
	[SerializeField] private List<RangeByLevel> healthSpawnByLevelList;
    [Tooltip("每个关卡的弹药生成列表")]
	[SerializeField] private List<RangeByLevel> ammoSpawnByLevelList;

    /// <summary>
    /// 宝箱是否已生成
    /// </summary>
	private bool chestSpawned = false;
	private Room chestRoom;

	private void OnEnable()
	{
		
		StaticEventHandler.OnRoomChanged += StaticEventHandler_OnRoomChanged;

		StaticEventHandler.OnRoomEnemiesDefeated += StaticEventHandler_OnRoomEnemiesDefeated;
	}

	private void OnDisable()
	{
		
		StaticEventHandler.OnRoomChanged -= StaticEventHandler_OnRoomChanged;

		StaticEventHandler.OnRoomEnemiesDefeated -= StaticEventHandler_OnRoomEnemiesDefeated;
	}

	private void StaticEventHandler_OnRoomChanged(RoomChangedEventArgs roomChangedEventArgs)
	{
		// 获取要生成宝箱的房间
		if (chestRoom == null)
		{
			chestRoom = GetComponentInParent<InstantiatedRoom>().room;
		}

		if (!chestSpawned && chestSpawnEvent == ChestSpawnEvent.onRoomEntry && chestRoom == roomChangedEventArgs.room)
		{
			SpawnChest();
		}
	}

	private void StaticEventHandler_OnRoomEnemiesDefeated(RoomEnemiesDefeatedEventArgs roomEnemiesDefeatedArgs)
	{
		// 获取要生成宝箱的房间
		if (chestRoom == null)
		{
			chestRoom = GetComponentInParent<InstantiatedRoom>().room;
		}

		if (!chestSpawned && chestSpawnEvent == ChestSpawnEvent.onEnemiesDefeated && chestRoom == roomEnemiesDefeatedArgs.room)
		{
			SpawnChest();
		}
	}

	/// <summary>
	/// 生成宝箱方法
	/// </summary>
	private void SpawnChest()
	{
		chestSpawned = true;

		// 随机决定是否生成宝箱
		if (!RandomSpawnChest()) 
			return;

		// 获取要生成的弹药、生命值和武器物品的数量（每种最多1个）
		GetItemsToSpawn(out int ammoNum, out int healthNum, out int weaponNum);

		// 实例化宝箱
		GameObject chestGameObject = Instantiate(chestPrefab, transform);

		// 设置宝箱位置
		if (chestSpawnPosition == ChestSpawnPosition.atSpawnerPosition)
		{
			chestGameObject.transform.position = transform.position;
		}
		else if (chestSpawnPosition == ChestSpawnPosition.atPlayerPosition)
		{
			// 获取距离玩家最近的位置
			Vector3 spawnPosition = HelperUtilities.GetSpawnPositionNearestToPlayer(GameManager.Instance.GetPlayer().transform.position);

			// 计算一些随机偏移
			Vector3 variation = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0);

			chestGameObject.transform.position = spawnPosition + variation;
		}

		// 获取 Chest 组件
		Chest chest = chestGameObject.GetComponent<Chest>();

		// 初始化宝箱
		if (chestSpawnEvent == ChestSpawnEvent.onRoomEntry)
		{
			// 不使用材质化效果
			chest.Initialize(false, GetHealthPercentToSpawn(healthNum), GetWeaponDetailsToSpawn(weaponNum), GetAmmoPercentToSpawn(ammoNum));
		}
		else
		{
			// 使用材质化效果
			chest.Initialize(true, GetHealthPercentToSpawn(healthNum), GetWeaponDetailsToSpawn(weaponNum), GetAmmoPercentToSpawn(ammoNum));
		}
	}

	/// <summary>
	/// 随机决定是否生成宝箱
	/// </summary>
	/// <returns></returns>
	private bool RandomSpawnChest()
	{
		int chancePercent = Random.Range(chestSpawnChanceMin, chestSpawnChanceMax + 1);

		// 检查是否为当前关卡设置了覆盖的宝箱生成概率
		foreach (RangeByLevel rangeByLevel in chestSpawnChanceByLevelList)
		{
			if (rangeByLevel.dungeonLevel == GameManager.Instance.GetCurrentDungeonLevel())
			{
				chancePercent = Random.Range(rangeByLevel.min, rangeByLevel.max + 1);
				break;
			}
		}

		// 获取1到100的随机数
		int randomPercent = Random.Range(1, 100 + 1);

		if (randomPercent <= chancePercent)
		{
			return true;
		}
		else
		{
			return false;
		}
	}

	/// <summary>
	/// 获取要生成的物品
	/// </summary>
	/// <param name="ammo"></param>
	/// <param name="health"></param>
	/// <param name="weapons"></param>
	private void GetItemsToSpawn(out int ammo, out int health, out int weapons)
	{
		ammo = 0;
		health = 0;
		weapons = 0;

		// 要生成的物品数量
		int numberOfItemsToSpawn = Random.Range(numberOfItemsToSpawnMin, numberOfItemsToSpawnMax + 1);

		int choice;

		// 随机决定生成什么物品
		if (numberOfItemsToSpawn == 1)
		{
			choice = Random.Range(0, 3);
			if (choice == 0) 
			{
				weapons++; 
				return; 
			}
			if (choice == 1) 
			{ 
				ammo++; 
				return; 
			}
			if (choice == 2) 
			{ 
				health++; 
				return;
			}
			return;
		}
		else if (numberOfItemsToSpawn == 2)
		{
			choice = Random.Range(0, 3);
			if (choice == 0) 
			{ 
				weapons++; 
				ammo++; 
				return; 
			}
			if (choice == 1) 
			{ 
				ammo++; 
				health++; 
				return; 
			}
			if (choice == 2) 
			{ 
				health++; 
				weapons++; 
				return; 
			}
		}
		else if (numberOfItemsToSpawn >= 3)
		{
			weapons++;
			ammo++;
			health++;
			return;
		}
	}

	/// <summary>
	/// 获取要生成的弹药百分比
	/// </summary>
	/// <param name="ammoNumber"></param>
	/// <returns></returns>
	private int GetAmmoPercentToSpawn(int ammoNumber)
	{
		if (ammoNumber == 0) 
			return 0;

		// 根据每个关卡设置弹药生成百分比
		foreach (RangeByLevel spawnPercentByLevel in ammoSpawnByLevelList)
		{
			if (spawnPercentByLevel.dungeonLevel == GameManager.Instance.GetCurrentDungeonLevel())
			{
				return Random.Range(spawnPercentByLevel.min, spawnPercentByLevel.max);
			}
		}

		return 0;
	}

	/// <summary>
	/// 获取要生成的生命值百分比
	/// </summary>
	/// <param name="healthNumber"></param>
	/// <returns></returns>
	private int GetHealthPercentToSpawn(int healthNumber)
	{
		if (healthNumber == 0) 
			return 0;

		// 根据每个关卡设置生命值生成百分比
		foreach (RangeByLevel spawnPercentByLevel in healthSpawnByLevelList)
		{
			if (spawnPercentByLevel.dungeonLevel == GameManager.Instance.GetCurrentDungeonLevel())
			{
				return Random.Range(spawnPercentByLevel.min, spawnPercentByLevel.max);
			}
		}

		return 0;
	}

	/// <summary>
	/// 获取要生成的武器
	/// </summary>
	/// <param name="weaponNumber"></param>
	/// <returns></returns>
	private WeaponDetailsSO GetWeaponDetailsToSpawn(int weaponNumber)
	{
		if (weaponNumber == 0)
			return null;

		// 使用随机生成物品类生成随机武器
		RandomSpawnableObject<WeaponDetailsSO> weaponRandom = new RandomSpawnableObject<WeaponDetailsSO>(weaponSpawnByLevelList);

		WeaponDetailsSO weaponDetails = weaponRandom.GetItem();

		return weaponDetails;
	}

	#region Validation
#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckNullValue(this, nameof(chestPrefab), chestPrefab);
		HelperUtilities.ValidateCheckPositiveRange(this, nameof(chestSpawnChanceMin), chestSpawnChanceMin, nameof(chestSpawnChanceMax), chestSpawnChanceMax, true);

		if (chestSpawnChanceByLevelList != null && chestSpawnChanceByLevelList.Count > 0)
		{
			HelperUtilities.ValidateCheckEnumerableValues(this, nameof(chestSpawnChanceByLevelList), chestSpawnChanceByLevelList);

			foreach (RangeByLevel rangeByLevel in chestSpawnChanceByLevelList)
			{
				HelperUtilities.ValidateCheckNullValue(this, nameof(rangeByLevel.dungeonLevel), rangeByLevel.dungeonLevel);
				HelperUtilities.ValidateCheckPositiveRange(this, nameof(rangeByLevel.min), rangeByLevel.min, nameof(rangeByLevel.max), rangeByLevel.max, true);
			}
		}

		HelperUtilities.ValidateCheckPositiveRange(this, nameof(numberOfItemsToSpawnMin), numberOfItemsToSpawnMin, nameof(numberOfItemsToSpawnMax), numberOfItemsToSpawnMax, true);

		if (weaponSpawnByLevelList != null && weaponSpawnByLevelList.Count > 0)
		{
			foreach (SpawnableObjectsByLevel<WeaponDetailsSO> weaponDetailsByLevel in weaponSpawnByLevelList)
			{
				HelperUtilities.ValidateCheckNullValue(this, nameof(weaponDetailsByLevel.dungeonLevel), weaponDetailsByLevel.dungeonLevel);

				foreach (SpawnableObjectRatio<WeaponDetailsSO> weaponRatio in weaponDetailsByLevel.spawnableObjectRatioList)
				{
					HelperUtilities.ValidateCheckNullValue(this, nameof(weaponRatio.dungeonObject), weaponRatio.dungeonObject);

					HelperUtilities.ValidateCheckPositiveValue(this, nameof(weaponRatio.ratio), weaponRatio.ratio, true);
				}
			}
		}

		if (healthSpawnByLevelList != null && healthSpawnByLevelList.Count > 0)
		{
			HelperUtilities.ValidateCheckEnumerableValues(this, nameof(healthSpawnByLevelList), healthSpawnByLevelList);

			foreach (RangeByLevel rangeByLevel in healthSpawnByLevelList)
			{
				HelperUtilities.ValidateCheckNullValue(this, nameof(rangeByLevel.dungeonLevel), rangeByLevel.dungeonLevel);
				HelperUtilities.ValidateCheckPositiveRange(this, nameof(rangeByLevel.min), rangeByLevel.min, nameof(rangeByLevel.max), rangeByLevel.max, true);
			}
		}

		if (ammoSpawnByLevelList != null && ammoSpawnByLevelList.Count > 0)
		{
			HelperUtilities.ValidateCheckEnumerableValues(this, nameof(ammoSpawnByLevelList), ammoSpawnByLevelList);
			foreach (RangeByLevel rangeByLevel in ammoSpawnByLevelList)
			{
				HelperUtilities.ValidateCheckNullValue(this, nameof(rangeByLevel.dungeonLevel), rangeByLevel.dungeonLevel);
				HelperUtilities.ValidateCheckPositiveRange(this, nameof(rangeByLevel.min), rangeByLevel.min, nameof(rangeByLevel.max), rangeByLevel.max, true);
			}
		}

	}

#endif

	#endregion Validation
}
