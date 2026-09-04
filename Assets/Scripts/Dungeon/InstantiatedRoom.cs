using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))] // 强制依赖BoxCollider2D组件，确保房间有边界碰撞体
public class InstantiatedRoom : MonoBehaviour
{
	/// <summary>
	/// 与该实例化房间对应的房间生成数据节点
	/// </summary>
	[HideInInspector] public Room room;
	/// <summary>
	/// 房间的网格组件
	/// </summary>
	[HideInInspector] public Grid grid;
	/// <summary>
	/// 地面瓦片地图
	/// </summary>
	[HideInInspector] public Tilemap groundTilemap;
	/// <summary>
	/// 装饰物1瓦片地图
	/// </summary>
	[HideInInspector] public Tilemap decoration1Tilemap;
	/// <summary>
	/// 装饰物2瓦片地图
	/// </summary>
	[HideInInspector] public Tilemap decoration2Tilemap;
	/// <summary>
	/// 前景瓦片地图（挡在角色前面的层）
	/// </summary>
	[HideInInspector] public Tilemap frontTilemap;
	/// <summary>
	/// 碰撞瓦片地图（用于环境碰撞检测，不可通行区域）
	/// </summary>
	[HideInInspector] public Tilemap collisionTilemap;
	/// <summary>
	/// 小地图瓦片地图
	/// </summary>
	[HideInInspector] public Tilemap minimapTilemap;
	/// <summary>
	/// 房间二维碰撞体的边界框大小
	/// </summary>
	[HideInInspector] public Bounds roomColliderBounds;
	/// <summary>
	/// 静态碰撞瓦片的障碍数组
	/// </summary>
	[HideInInspector] public int[,] aStarMovementPenaltyArray;
	/// <summary>
	/// 可移动物品的障碍数组
	/// </summary>
	[HideInInspector] public int[,] aStarItemObstaclesArray;
	/// <summary>
	/// 可移动物体列表
	/// </summary>
	[HideInInspector] public List<MoveItem> moveableItemsList = new List<MoveItem>();

	/// <summary>
	/// 房间的边界碰撞体组件，用于检测玩家进入房间的触发区域
	/// </summary>
	private BoxCollider2D boxCollider2DTrigger;

	[SerializeField] private GameObject environmentGameObject;

	private void Awake()
	{
		boxCollider2DTrigger = GetComponent<BoxCollider2D>();

		roomColliderBounds = boxCollider2DTrigger.bounds;
	}

	private void Start()
	{
		UpdateObstacles();
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		// 当玩家进入房间的触发区域时，调用静态事件处理器来通知房间已改变
		if (collision.gameObject.CompareTag(Settings.playerTag) && GameManager.Instance.GetCurrentRoom() != room)
		{
			room.isPreviouslyVisited = true;

			StaticEventHandler.CallRoomChangedEvent(room);
		}
	}

	/// <summary>
	///	初始化方法，由地牢生成器（DungeonBuilder）在实例化该预制体后调用
	/// </summary>
	/// <param name="roomGameObject"></param>
	public void Initialise()
	{
		// 获取并填充房间对象下的所有Tilemap变量，初始化
		GetTilemapMemberVariables();

		// 由于碰撞瓦片图层只用于碰撞检测，不需要渲染，因此禁用其TilemapRenderer组件
		DisableCollisionTilemapRenderer();

		// 添加网格移动代价和首选路径信息，用于A*寻路算法
		AddObstaclesAndPreferredPaths();

		// 封堵未连接的门道，防止玩家通过这些门道进入不应该进入的区域
		BlockOffUnusedDoorWays();

		// 在房间内添加门对象，根据门道的连接状态和朝向来放置门的预制体
		AddDoorsToRooms();

		CreateItemObstaclesArray();
	}

	/// <summary>
	/// 获取并填充房间对象下的所有Tilemap变量，初始化
	/// </summary>
	/// <param name="roomGameObject"></param>
	private void GetTilemapMemberVariables()
	{
		// 获取Grid组件
		grid = GetComponentInChildren<Grid>();

		// 获取房间子对象下所有的Tilemap组件
		Tilemap[] tilemaps = GetComponentsInChildren<Tilemap>();

		// 遍历所有获取到的Tilemap，根据它们的Tag进行分类赋值
		foreach (Tilemap tilemap in tilemaps)
		{
			if (tilemap.gameObject.tag == "groundTilemap")
			{
				groundTilemap = tilemap;
			}
			else if (tilemap.gameObject.tag == "decoration1Tilemap")
			{
				decoration1Tilemap = tilemap;
			}
			else if (tilemap.gameObject.tag == "decoration2Tilemap")
			{
				decoration2Tilemap = tilemap;
			}
			else if (tilemap.gameObject.tag == "frontTilemap")
			{
				frontTilemap = tilemap;
			}
			else if (tilemap.gameObject.tag == "collisionTilemap")
			{
				collisionTilemap = tilemap;
			}
			else if (tilemap.gameObject.tag == "minimapTilemap")
			{
				minimapTilemap = tilemap;
			}
		}
	}

	/// <summary>
	/// 由于碰撞瓦片图层只用于碰撞检测，不需要渲染，因此禁用其TilemapRenderer组件
	/// </summary>
	private void DisableCollisionTilemapRenderer()
	{
		collisionTilemap.gameObject.GetComponent<TilemapRenderer>().enabled = false;
	}

	/// <summary>
	/// 封堵未连接的门道，防止玩家通过这些门道进入不应该进入的区域
	/// </summary>
	private void BlockOffUnusedDoorWays()
	{
		//对于每个门道的瓦片地图层，检查门道是否已连接，如果未连接，则在该层上封堵门道
		foreach (Doorway doorway in room.doorwayList)
		{
			if (doorway.isConnected)
				continue;

			if (collisionTilemap != null)
			{
				BlockADoorwayOnTilemapLayer(collisionTilemap, doorway);
			}

			if (frontTilemap != null)
			{
				BlockADoorwayOnTilemapLayer(frontTilemap, doorway);
			}

			if (minimapTilemap != null)
			{
				BlockADoorwayOnTilemapLayer(minimapTilemap, doorway);
			}

			if (decoration1Tilemap != null)
			{
				BlockADoorwayOnTilemapLayer(decoration1Tilemap, doorway);
			}

			if (decoration2Tilemap != null)
			{
				BlockADoorwayOnTilemapLayer(decoration2Tilemap, doorway);
			}

			if (groundTilemap != null)
			{
				BlockADoorwayOnTilemapLayer(groundTilemap, doorway);
			}
		}
	}

	/// <summary>
	/// 根据门道的朝向，在指定的Tilemap层上封堵该门道
	/// </summary>
	/// <param name="tilemap"></param>
	/// <param name="doorway"></param>
	private void BlockADoorwayOnTilemapLayer(Tilemap tilemap, Doorway doorway)
	{
		switch (doorway.orientation)
		{
			case Orientation.north:
			case Orientation.south:
				BlockDoorwayHorizontally(tilemap, doorway);
				break;

			case Orientation.east:
			case Orientation.west:
				BlockDoorwayVertically(tilemap, doorway);
				break;

			case Orientation.none:
				break;
		}

	}

	/// <summary>
	/// 水平封堵门道
	/// </summary>
	/// <param name="tilemap"></param>
	/// <param name="doorway"></param>
	private void BlockDoorwayHorizontally(Tilemap tilemap, Doorway doorway)
	{
		Vector2Int startPosition = doorway.doorwayStartCopyPosition;

		//当一列处理完，再处理下一列
		for (int xPos = 0; xPos < doorway.doorwayCopyTileWidth; xPos++)
		{
			for (int yPos = 0; yPos < doorway.doorwayCopyTileHeight; yPos++)
			{
				//获取指定坐标源瓦片的变换矩阵（包含该瓦片的旋转、缩放等数据）
				Matrix4x4 transformMatrix = tilemap.GetTransformMatrix(new Vector3Int(startPosition.x + xPos,
					startPosition.y - yPos, 0));

				//读取源瓦片的图像数据，然后赋值给目标位置
				tilemap.SetTile(new Vector3Int(startPosition.x + 1 + xPos, startPosition.y - yPos, 0),
					tilemap.GetTile(new Vector3Int(startPosition.x + xPos, startPosition.y - yPos, 0)));

				//将第一步获取到的变换矩阵应用到刚放置好的新瓦片上
				tilemap.SetTransformMatrix(new Vector3Int(startPosition.x + 1 + xPos, startPosition.y - yPos, 0),
					transformMatrix);
			}
		}
	}

	/// <summary>
	/// 垂直封堵门道
	/// </summary>
	/// <param name="tilemap"></param>
	/// <param name="doorway"></param>
	private void BlockDoorwayVertically(Tilemap tilemap, Doorway doorway)
	{
		Vector2Int startPosition = doorway.doorwayStartCopyPosition;

		for (int yPos = 0; yPos < doorway.doorwayCopyTileHeight; yPos++)
		{
			for (int xPos = 0; xPos < doorway.doorwayCopyTileWidth; xPos++)
			{
				Matrix4x4 transformMatrix = tilemap.GetTransformMatrix(new Vector3Int(startPosition.x + xPos,
					startPosition.y - yPos, 0));

				tilemap.SetTile(new Vector3Int(startPosition.x + xPos, startPosition.y - 1 - yPos, 0),
					tilemap.GetTile(new Vector3Int(startPosition.x + xPos, startPosition.y - yPos, 0)));

				tilemap.SetTransformMatrix(new Vector3Int(startPosition.x + xPos, startPosition.y - 1 - yPos, 0),
					transformMatrix);
			}
		}
	}

	/// <summary>
	/// 添加默认移动代价，静态障碍物和首选路径信息，用于A*寻路算法
	/// </summary>
	private void AddObstaclesAndPreferredPaths()
	{
		aStarMovementPenaltyArray = new int[room.templateUpperBounds.x - room.templateLowerBounds.x + 1, room.templateUpperBounds.y - room.templateLowerBounds.y + 1];

		// 遍历碰撞层每个瓦片，移动代价设为默认值，碰撞瓦片（障碍物）设为0
		for (int x = 0; x < (room.templateUpperBounds.x - room.templateLowerBounds.x + 1); x++)
		{
			for (int y = 0; y < (room.templateUpperBounds.y - room.templateLowerBounds.y + 1); y++)
			{
				aStarMovementPenaltyArray[x, y] = Settings.defaultAStarMovementPenalty;

				TileBase tile = collisionTilemap.GetTile(new Vector3Int(x + room.templateLowerBounds.x, y + room.templateLowerBounds.y, 0));

				foreach (TileBase collisionTile in GameResources.Instance.enemyUnwalkableCollisionTilesArray)
				{
					if (tile == collisionTile)
					{
						aStarMovementPenaltyArray[x, y] = 0;
						break;
					}
				}

				if (tile == GameResources.Instance.preferredEnemyPathTile)
				{
					aStarMovementPenaltyArray[x, y] = Settings.preferredAStarMovementPenalty;
				}
			}
		}
	}

	/// <summary>
	/// 在房间内添加门对象，根据门道的连接状态和朝向来放置门的预制体
	/// </summary>
	private void AddDoorsToRooms()
	{
		// 是走廊房间则不添加门对象
		if (room.roomNodeType.isCorridorEW || room.roomNodeType.isCorridorNS)
		{
			return;
		}
		// 遍历所有房间的门道列表，如果门道已连接且有对应的门预制体，则根据门道的朝向在房间内实例化并放置门对象
		foreach (Doorway doorway in room.doorwayList)
		{
			if (doorway.doorPrefab != null && doorway.isConnected)
			{
				//计算瓦片距离，用于根据门道的朝向正确放置门对象的位置
				float tileDistance = Settings.tileSizePixels / Settings.pixelsPerUnit;

				GameObject door = null;

				if (doorway.orientation == Orientation.north)
				{
					door = Instantiate(doorway.doorPrefab, gameObject.transform);
					door.transform.localPosition = new Vector3(doorway.position.x + tileDistance / 2f,
						doorway.position.y + tileDistance, 0);
				}
				else if (doorway.orientation == Orientation.south)
				{
					door = Instantiate(doorway.doorPrefab, gameObject.transform);
					door.transform.localPosition = new Vector3(doorway.position.x + tileDistance / 2f,
						doorway.position.y - tileDistance, 0);
				}
				else if (doorway.orientation == Orientation.east)
				{
					door = Instantiate(doorway.doorPrefab, gameObject.transform);
					door.transform.localPosition = new Vector3(doorway.position.x + tileDistance,
						doorway.position.y + tileDistance * 1.25f, 0);
				}
				else if (doorway.orientation == Orientation.west)
				{
					door = Instantiate(doorway.doorPrefab, gameObject.transform);
					door.transform.localPosition = new Vector3(doorway.position.x,
						doorway.position.y + tileDistance * 1.25f, 0);
				}

				Door doorComponent = door.GetComponent<Door>();

				if (room.roomNodeType.isBossRoom)
				{
					doorComponent.isBossRoomDoor = true;

					doorComponent.LockDoor();

					GameObject skullIcon = Instantiate(GameResources.Instance.minimapSkullPrefab, transform);
					skullIcon.transform.localPosition = door.transform.localPosition;
				}
			}
		}
	}

	/// <summary>
	/// 锁定房间内的所有门，并禁用房间的碰撞体，以防止玩家在锁定状态下离开房间
	/// </summary>
	public void LockDoors()
	{
		Door[] doorArray = GetComponentsInChildren<Door>();

		foreach (Door door in doorArray)
		{
			door.LockDoor();
		}

		DisableRoomCollider();
	}

	/// <summary>
	/// 解锁房间内的所有门，并在指定延迟后启用房间的碰撞体，以允许玩家离开房间
	/// </summary>
	/// <param name="doorUnlockDelay"></param>
	public void UnlockDoors(float doorUnlockDelay)
	{
		StartCoroutine(UnlockDoorsRoutine(doorUnlockDelay));
	}

	private IEnumerator UnlockDoorsRoutine(float doorUnlockDelay)
	{
		yield return new WaitForSeconds(doorUnlockDelay);

		Door[] doorArray = GetComponentsInChildren<Door>();

		foreach (Door door in doorArray)
		{
			door.UnlockDoor();
		}

		EnableRoomCollider();
	}


	/// <summary>
	/// 禁用房间的碰撞体
	/// </summary>
	private void DisableRoomCollider()
	{
		boxCollider2DTrigger.enabled = false;
	}

	/// <summary>
	/// 启用房间的碰撞体
	/// </summary>
	private void EnableRoomCollider()
	{
		boxCollider2DTrigger.enabled = true;
	}

	/// <summary>
	/// 创建A*寻路算法中用于标记障碍物的二维数组大小
	/// </summary>
	private void CreateItemObstaclesArray()
	{
		aStarItemObstaclesArray = new int[room.templateUpperBounds.x - room.templateLowerBounds.x + 1, room.templateUpperBounds.y - room.templateLowerBounds.y + 1];

	}

	/// <summary>
	/// 更新障碍物信息
	/// </summary>
	public void UpdateObstacles()
	{
		for (int x = 0; x < (room.templateUpperBounds.x - room.templateLowerBounds.x + 1); x++)
		{
			for (int y = 0; y < (room.templateUpperBounds.y - room.templateLowerBounds.y + 1); y++)
			{
				aStarItemObstaclesArray[x, y] = Settings.defaultAStarMovementPenalty;
			}
		}

		// 根据障碍物位置，更新aStarItemObstaclesArray数组，将障碍物所在的网格位置标记为0，表示不可通行
		foreach (MoveItem moveItem in moveableItemsList)
		{
			Vector3Int colliderBoundsMin = grid.WorldToCell(moveItem.boxCollider2D.bounds.min);
			Vector3Int colliderBoundsMax = grid.WorldToCell(moveItem.boxCollider2D.bounds.max);

			for (int x = colliderBoundsMin.x; x <= colliderBoundsMax.x; x++)
			{
				for (int y = colliderBoundsMin.y; y <= colliderBoundsMax.y; y++)
				{
					aStarItemObstaclesArray[x - room.templateLowerBounds.x, y - room.templateLowerBounds.y] = 0;
				}
			}
		}
	}

	public void ActiveEnvironmentGameObjects()
	{
		if (environmentGameObject != null)
		{
			environmentGameObject.SetActive(true);
		}
	}

	public void DeactiveEnvironmentGameObjects()
	{
		if (environmentGameObject != null)
		{
			environmentGameObject.SetActive(false);
		}
	}
}