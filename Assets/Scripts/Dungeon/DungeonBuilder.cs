using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


[DisallowMultipleComponent]
public class DungeonBuilder : SingletonMonbehaviour<DungeonBuilder>
{
	/// <summary>
    /// 存储已生成的房间的数据字典
    /// </summary>
	public Dictionary<string,Room> dungeonBuilderRoomDictionary = new Dictionary<string, Room>();
	/// <summary>
    /// 房间模板的数据字典
    /// </summary>
	private Dictionary<string, RoomTemplateSO> roomTemplateDictionary = new Dictionary<string, RoomTemplateSO>();
	/// <summary>
    /// 当前地牢关卡可用的所有房间模板的列表
    /// </summary>
	private List<RoomTemplateSO> roomTemplateList = null;
	/// <summary>
    /// 包含所有房间节点类型的列表
    /// </summary>
	private RoomNodeTypeListSO roomNodeTypeList;
	/// <summary>
    /// 标记当前地牢生成过程是否最终成功的标志位
    /// </summary>
	private bool dungeonBuildSussessful;

	[Header("调试")]
	[Tooltip("测试用：开启后所有普通房间的敌人直接标记为已清除（不生成敌人、不锁门），Boss房不受影响，方便快速跑到Boss房测试。测试完记得关掉。")]
	[SerializeField] private bool debugSkipRegularRoomEnemies = true;

    //该单例实例化时，加载房间类型列表
    protected override void Awake()
    {
        base.Awake();

        LoadRoomNodeTypeList();
    }

	private void OnEnable()
	{
		GameResources.Instance.dimmedMaterial.SetFloat("Alpha_Slider", 0f);
	}

	private void OnDisable()
	{
		GameResources.Instance.dimmedMaterial.SetFloat("Alpha_Slider", 1f);
	}

	/// <summary>
    /// 从游戏资源中加载房间节点类型列表
    /// </summary>
	private void LoadRoomNodeTypeList()
    {
        roomNodeTypeList = GameResources.Instance.roomNodeTypeList;
	}

    /// <summary>
    /// 生成地牢
    /// </summary>
    /// <param name="currentDungeonLevel"></param>
    /// <returns></returns>
    public bool GenerateDungeon(DungeonLevelSO currentDungeonLevel)
    {
        roomTemplateList = currentDungeonLevel.roomTemplateList;

        LoadRoomTemplatesIntoDictionary();

        dungeonBuildSussessful = false;
        int dungeonBuildAttempts = 0;

		//选择一个随机的房间节点图，并尝试用它来构建地牢，直到成功或者达到最大尝试次数为止
		while (!dungeonBuildSussessful && dungeonBuildAttempts < Settings.maxDungeonBuildAttempts)
        {
            dungeonBuildAttempts++;

            RoomNodeGraphSO roomNOdeGraph = SelectRandomRoomNodeGraph(currentDungeonLevel.roomNodeGraphsList);

            int dungeonRebuildAttemptsForNodeGraph = 0;
            dungeonBuildSussessful = false;

			//对于每个房间节点图，尝试用它来构建地牢，直到成功或者达到最大尝试次数为止
			while (!dungeonBuildSussessful && dungeonRebuildAttemptsForNodeGraph <= Settings.maxDungeonRebuildAttemptsForRoomGraph)
            {
                //每次用房间节点图构建地牢时先清空上一次循环创建的失败的地牢
                ClearDungeon();

				dungeonRebuildAttemptsForNodeGraph++;

                dungeonBuildSussessful = AttemptToBuildRandomDungeon(roomNOdeGraph);
            }

			//如果用当前房间节点图成功构建了地牢，就实例化地牢的房间游戏对象
			if (dungeonBuildSussessful)
			{
				InstantiateRoomGameobjects();
			}
		}

        return dungeonBuildSussessful;
    }

	/// <summary>
    /// 随机选择房间节点图
    /// </summary>
    /// <param name="roomNodeGraphList"></param>
    /// <returns></returns>
	private RoomNodeGraphSO SelectRandomRoomNodeGraph(List<RoomNodeGraphSO> roomNodeGraphList)
    {
        if (roomNodeGraphList.Count > 0)
        {
			//随机选择房间节点图,Range的范围为0 ~ roomNodeGraphList.Count-1
			return roomNodeGraphList[Random.Range(0, roomNodeGraphList.Count)];
        }
        else
        {
            print("该列表无房间节点图");
            return null;
        }
    }

	/// <summary>
    /// 在已生成的房间的数据Dictionary中清除地牢
    /// </summary>
	private void ClearDungeon()
    {
        if (dungeonBuilderRoomDictionary.Count >0)
        {
            foreach(KeyValuePair<string,Room> keyvaluepair in dungeonBuilderRoomDictionary)
            {
                Room room = keyvaluepair.Value;

                if (room.instantiatedRoom != null)
                {
                    Destroy(room.instantiatedRoom.gameObject);
                }
            }

            dungeonBuilderRoomDictionary.Clear();
        }
    }

	/// <summary>
    /// 尝试用房间节点图构建地牢
    /// </summary>
    /// <param name="roomNodeGraph"></param>
    /// <returns></returns>
	private bool AttemptToBuildRandomDungeon(RoomNodeGraphSO roomNodeGraph)
    {
        //用于存储待处理的房间节点的队列
        Queue<RoomNodeSO> openRoomNodeQueue = new Queue<RoomNodeSO>();

        //获取入口房间节点
        RoomNodeSO entranceNode = roomNodeGraph.GetRoomNode(roomNodeTypeList.list.Find(x => x.isEntrance));

        if (entranceNode)
        {
            openRoomNodeQueue.Enqueue(entranceNode);
        }
        else
        {
            print("该房间节点图无入口房间节点");
            return false;
        }

		//若有房间重叠则标记为false，继续用当前房间节点图构建地牢，直到达到最大尝试次数为止
		bool noRoomOverlaps = true;

		//实际处理待处理的房间节点队列中的房间节点
		noRoomOverlaps = ProcessRoomsInOpenRoomNodeQueue(roomNodeGraph, openRoomNodeQueue, noRoomOverlaps);

		//如果所有房间节点都被处理了，并且没有房间重叠，就返回true，否则返回false
		if (openRoomNodeQueue.Count == 0 && noRoomOverlaps)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

	/// <summary>
    /// 处理待处理的房间节点队列中的房间节点，直到队列为空或者发现房间重叠为止
    /// </summary>
    /// <param name="roomNodeGraph"></param>
    /// <param name="openRoomNodeQueue"></param>
    /// <param name="noRoomOverlaps"></param>
    /// <returns></returns>
	private bool ProcessRoomsInOpenRoomNodeQueue(RoomNodeGraphSO roomNodeGraph, Queue<RoomNodeSO> openRoomNodeQueue, bool noRoomOverlaps)
    {
		//当待处理的房间节点队列不为空，并且没有发现房间重叠时，继续处理房间节点
		while (openRoomNodeQueue.Count > 0 && noRoomOverlaps)
        {
			//从待处理队列中取出一个房间节点进行处理
			RoomNodeSO roomNode = openRoomNodeQueue.Dequeue();

			//从入口房间节点开始，按照广度优先的方式处理房间节点图中的房间节点，将所有节点添加到待处理队列中
			foreach (RoomNodeSO childRoomNode in roomNodeGraph.GetChildRoomNodes(roomNode))
            {
                openRoomNodeQueue.Enqueue(childRoomNode);
			}

            //特殊处理入口房间节点
			if (roomNode.roomNodeType.isEntrance)
			{
				RoomTemplateSO roomTemplate = GetRandomRoomTemplate(roomNode.roomNodeType);

                Room room = CreateRooomFromRoomTemplate(roomTemplate, roomNode);

                //设置为已放置，并加入到以生产的房间Dictionary中
                room.isPositioned = true;

                dungeonBuilderRoomDictionary.Add(room.id, room);
			}
			else//处理其他单个房间节点，检查是否可以在不重叠的情况下放置房间
			{
                Room parentRoom = dungeonBuilderRoomDictionary[roomNode.parentRoomNodeIDList[0]];

                noRoomOverlaps = CanPlaceRoomWithNoOverlaps(roomNode, parentRoom);
			}
		}

        return noRoomOverlaps;
    }

	/// <summary>
    /// 从当前Level的房间模板列表中随机选择一个与房间节点类型匹配的房间模板
    /// </summary>
    /// <param name="roomNodeType"></param>
    /// <returns></returns>
	private RoomTemplateSO GetRandomRoomTemplate(RoomNodeTypeSO roomNodeType)
    {
        List<RoomTemplateSO> matchingRoomTemplateList = roomTemplateList.FindAll((RoomTemplateSO x) => x.roomNodeType == roomNodeType);

        if (matchingRoomTemplateList.Count > 0)
        {
            return matchingRoomTemplateList[Random.Range(0, matchingRoomTemplateList.Count)];
        }
        else
        {
            print("该房间节点类型无房间模板");
            return null;
		}

	}

	/// <summary>
    /// 根据房间模板和房间节点创建并初始化一个房间
    /// </summary>
    /// <param name="roomTemplate"></param>
    /// <param name="roomNode"></param>
    /// <returns></returns>
	private Room CreateRooomFromRoomTemplate(RoomTemplateSO roomTemplate, RoomNodeSO roomNode)
    {
        Room room = new Room();

        room.templateId = roomTemplate.guid;
        room.id = roomNode.id;
		room.prefab = roomTemplate.prefab;
        room.roomNodeType = roomTemplate.roomNodeType;
		room.spawnPositionArray = roomTemplate.spawnPositionArray;
        room.lowerBounds = roomTemplate.lowerBounds;
        room.upperBounds = roomTemplate.upperBounds;
		room.templateLowerBounds = roomTemplate.lowerBounds;
        room.templateUpperBounds = roomTemplate.upperBounds;
        room.battleMusicSO = roomTemplate.battleMusic;
        room.ambientMusicSO = roomTemplate.ambientMusic;
        
        room.childRoomIDList = CopyStringList(roomNode.childRoomNodeIDList);
        room.doorwayList = CopyDoorwayList(roomTemplate.doorwayList);

		//入口房间没有父节点，所以父房间ID设置为空，并且标记为之前访问过，其他房间有父节点，给Room设置父房间ID
		if (roomNode.parentRoomNodeIDList.Count == 0)
        {
            room.parentRoomID = "";
            room.isPreviouslyVisited = true;

            GameManager.Instance.SetCurrentRoom(room);
		}
        else
        {
            room.parentRoomID = roomNode.parentRoomNodeIDList[0];
		}

        room.enemiesByLevelList = roomTemplate.enemiesByLevelList;
        room.roomLevelEnemySpawnParametersList = roomTemplate.roomEnemySpawnParametersList;

        // 调试：开启后普通房间（非Boss房）直接标记为已清除，不生成敌人、不锁门，方便快速测试Boss房
        if (debugSkipRegularRoomEnemies && !room.roomNodeType.isBossRoom)
        {
            room.isClearedOfEnemies = true;
        }
        else if (room.GetNumberOfEnemiesToSpawn(GameManager.Instance.GetCurrentDungeonLevel()) > 0)
        {
            room.isClearedOfEnemies = false;
        }
        else
        {
            room.isClearedOfEnemies = true;
        }

		return room;
	}


	/// <summary>
    /// 检查单个节点是否可以在不重叠的情况下放置房间
    /// </summary>
    /// <param name="roomNode"></param>
    /// <param name="parentRoom"></param>
    /// <returns></returns>
	private bool CanPlaceRoomWithNoOverlaps(RoomNodeSO roomNode, Room parentRoom)
    {
        //房间重叠
        bool roomOverlaps = true;

		//尝试放置房间，并检查是否有重叠，如果有重叠就继续调整位置,循环为了遍历父节点所有门口
		while (roomOverlaps)
        {
			//获取父节点的未连接且可用的门口列表
			List<Doorway> unconnectedAvaliableParentDoorways = GetUnconnectedAvailableDoorways(parentRoom.doorwayList).ToList();
        
            if (unconnectedAvaliableParentDoorways.Count == 0)
            {
                print("父房间无可用门口");
				return false;
            }

			//随机选择一个父节点的未连接且可用的门口
			Doorway doorwayParent = unconnectedAvaliableParentDoorways[Random.Range(0, unconnectedAvaliableParentDoorways.Count)];

			//为当前房间节点随机选择一个与父节点的门口方向一致的房间模板，对应入口节点创建，只是多了判断房间类型
			RoomTemplateSO roomTemplate = GetRandomTemplateForRoomConsistentWithParent(roomNode, doorwayParent);

            Room room = CreateRooomFromRoomTemplate(roomTemplate, roomNode);

            //真正放置房间
            if (PlaceTheRoom(parentRoom, doorwayParent, room))
            {
                roomOverlaps = false;

                room.isPositioned = true;

                dungeonBuilderRoomDictionary.Add(room.id, room);
			}
            else
            {
                roomOverlaps = true;
			}
		}

        return true;
	}


	/// <summary>
	/// 获取房间的未连接且可用的门口列表
	/// </summary>
	/// <param name="doorwayList"></param>
	/// <returns></returns>
	private IEnumerable<Doorway> GetUnconnectedAvailableDoorways(List<Doorway> doorwayList)
    {
        foreach (Doorway doorway in doorwayList)
        {
            if (!doorway.isConnected && !doorway.isUnavailable)
            {
                yield return doorway;
            }
        }
    }

	/// <summary>
    /// 根据父节点要连接的门口方向，随机选择一个与房间节点类型匹配的房间模板，并且与父节点的门口方向一致
    /// </summary>
    /// <param name="roomNode"></param>
    /// <param name="doorwayParent"></param>
    /// <returns></returns>
	private RoomTemplateSO GetRandomTemplateForRoomConsistentWithParent(RoomNodeSO roomNode, Doorway doorwayParent)
    {
        RoomTemplateSO roomTemplate = null;

		//如果房间是走廊类型，则父节点是房间，根据随机选择的父节点门道方向，随机选择一个与走廊类型匹配的房间模板
		if (roomNode.roomNodeType.isCorridor)
        {
            switch (doorwayParent.orientation)
            {
                case Orientation.north:
                case Orientation.south:
                    roomTemplate = GetRandomRoomTemplate(roomNodeTypeList.list.Find(x => x.isCorridorNS));
                    break;

                case Orientation.east:
                case Orientation.west:
                    roomTemplate = GetRandomRoomTemplate(roomNodeTypeList.list.Find(x => x.isCorridorEW));
                    break;

                case Orientation.none:
                    print("门口方向无效");
                    break;

                default:
                    break;
			}
		}//否则为房间类型，父节点为走廊，根据随机选择的父节点走廊的门口方向，随机选择一个与房间类型匹配的房间模板
		else
        {
            roomTemplate = GetRandomRoomTemplate(roomNode.roomNodeType);
        }

        return roomTemplate;
	}

    /// <summary>
    /// 放置房间，根据父门口位置和方向，计算出应放置房间的左下角和右上角位置，检查是否有重叠
    /// </summary>
    /// <param name="parentRoom"></param>
    /// <param name="doorwayParent"></param>
    /// <param name="room"></param>
    /// <returns></returns>
    private bool PlaceTheRoom(Room parentRoom, Doorway doorwayParent, Room room)
    {
		//得到当前房间模板中与父节点门口方向相反的门口
		Doorway doorway = GetOppositeDoorway(doorwayParent, room);

        if (doorway == null)
        {
            doorwayParent.isUnavailable = true;

            print("未找到与父节点门口方向相反的门口，无法放置房间");

            return false;
		}

		//父房间门道实际位置 = 父房间要放置的左下角 + 父房间门道在房间模板中的位置 - 父房间的初始左下角
		Vector2Int parentDoorwayPosition = parentRoom.lowerBounds + doorwayParent.position - parentRoom.templateLowerBounds;

        //远离父节点
        Vector2Int adjustment = Vector2Int.zero;

        switch (doorway.orientation)
        {
            case Orientation.north:
                adjustment = new Vector2Int(0, -1);
                break;
            case Orientation.south:
                adjustment = new Vector2Int(0, 1);
                break;
            case Orientation.east:
                adjustment = new Vector2Int(-1, 0);
                break;
            case Orientation.west:
                adjustment = new Vector2Int(1, 0);
                break;
            case Orientation.none:
                print("门口方向无效");
                break;

			default:
                print("门口方向无效");
                break;
		}

		//实际放置房间的左下角 = 父房间门道实际位置 + 调整位置 + 当前房间模板中与父节点门口方向相反的门口在房间模板中的位置 - 当前房间模板的初始左下角
		room.lowerBounds = parentDoorwayPosition + adjustment + (room.templateLowerBounds - doorway.position);
        room.upperBounds = room.lowerBounds + room.templateUpperBounds - room.templateLowerBounds;

        Room overlappingRoom = CheckForRoomOverlap(room);

        //为空则表示没有重叠
        if(overlappingRoom == null)
        {
            doorwayParent.isConnected = true;
            doorwayParent.isUnavailable = true;

            doorway.isConnected = true;
            doorway.isUnavailable = true;

            return true;
		}
		else//如果有重叠，标记父节点的该门口不可用，并返回false，继续调整位置，避免重复判断
		{
            doorwayParent.isUnavailable = true;
            print("房间重叠，无法放置房间");
            return false;
		}

	}

    /// <summary>
    /// 根据父节点随机取到的门道方向，在房间门道列表中选择相反的方向返回
    /// </summary>
    /// <param name="doorwayParent"></param>
    /// <param name="room"></param>
    /// <returns></returns>
    private Doorway GetOppositeDoorway(Doorway doorwayParent, Room room)
    {
        foreach (Doorway doorwayToCheck in room.doorwayList)
        {
            if (doorwayParent.orientation == Orientation.east && doorwayToCheck.orientation == Orientation.west)
            {
                return doorwayToCheck;
            }
            else if (doorwayParent.orientation == Orientation.west && doorwayToCheck.orientation == Orientation.east)
            {
                return doorwayToCheck;
            }
            else if (doorwayParent.orientation == Orientation.north && doorwayToCheck.orientation == Orientation.south)
            {
                return doorwayToCheck;
            }
            else if (doorwayParent.orientation == Orientation.south && doorwayToCheck.orientation == Orientation.north)
            {
                return doorwayToCheck;
			}
		}
        print("未找到与父节点门口方向相反的门口");
        return null;
	}

    private Room CheckForRoomOverlap(Room roomToTest)
    {
        foreach(KeyValuePair<string, Room> keyValuePair in dungeonBuilderRoomDictionary)
        {
            Room room = keyValuePair.Value;

			//如果是同一个房间或者房间未放置，就跳过重叠检查
			if (room.id == roomToTest.id || !room.isPositioned)
            {
                continue;
			}

            if (IsOverLappingRoom(roomToTest, room))
            {
                return room;
            }
		}
        return null;
    }

	/// <summary>
    /// 检查两个房间是否重叠
    /// </summary>
    /// <param name="room1"></param>
    /// <param name="room2"></param>
    /// <returns></returns>
	private bool IsOverLappingRoom(Room room1, Room room2)
    {
        if (room1.lowerBounds.x > room2.upperBounds.x || room1.upperBounds.x < room2.lowerBounds.x 
            || room1.lowerBounds.y > room2.upperBounds.y || room1.upperBounds.y < room2.lowerBounds.y)
        {
            return false;
        }
        else
        {
            return true;
        }
    }


	/// <summary>
    /// 实例化地牢中所有已成功规划好位置的房间游戏对象
    /// </summary>
	private void InstantiateRoomGameobjects()
    {
        // 遍历已被确认放置的所有房间数据
        foreach(KeyValuePair<string, Room> keyValuePair in dungeonBuilderRoomDictionary)
        {
            Room room = keyValuePair.Value;

            // 算法规划的实际环境左下角(lowerBounds) 减去 预制体自身的内部偏离(templateLowerBounds)
            // 这样能够保证房间预制体生成后，房间内容的左下角恰好在算法规划好的左下角位置
            Vector3 roomPosition = new Vector3(room.lowerBounds.x - room.templateLowerBounds.x,
                room.lowerBounds.y - room.templateLowerBounds.y, 0);

            GameObject roomGameObject = Instantiate(room.prefab, roomPosition, Quaternion.identity, transform);

            InstantiatedRoom instantiatedRoom = roomGameObject.GetComponent<InstantiatedRoom>();

			// 将房间的逻辑/数据模型传递给实体房间脚本
			instantiatedRoom.room = room;

			// 调用实体房间的初始化方法
			instantiatedRoom.Initialise();

			// 将实体房间的引用反向保存到逻辑/数据模型中，方便后续通过数据管理实体对象（比如在清空地牢时销毁它们）
			room.instantiatedRoom = instantiatedRoom;
		}
    }


    //复制字符串列表，而不是直接赋值字符串列表的引用，以避免修改原始字符串列表
    //修改引用会直接修改底层 ScriptableObject 资产的数据
    private List<string> CopyStringList(List<string> oldStringList)
    {
        List<string> newStringList = new List<string>();

        foreach(string str in oldStringList)
        {
            newStringList.Add(str);
		}

        return newStringList;
	}

    private List<Doorway> CopyDoorwayList(List<Doorway> oldDoorwayList)
    {
        List<Doorway> newDoorwayList= new List<Doorway>();

        foreach(Doorway doorway in oldDoorwayList)
        {
            Doorway newDoorway = new Doorway();
            newDoorway.position = doorway.position;
            newDoorway.orientation = doorway.orientation;
            newDoorway.doorPrefab = doorway.doorPrefab;
            newDoorway.doorwayStartCopyPosition = doorway.doorwayStartCopyPosition;
            newDoorway.doorwayCopyTileWidth = doorway.doorwayCopyTileWidth;
            newDoorway.doorwayCopyTileHeight = doorway.doorwayCopyTileHeight;
            newDoorway.isConnected = doorway.isConnected;
            newDoorway.isUnavailable = doorway.isUnavailable;

            newDoorwayList.Add(newDoorway);
		}

        return newDoorwayList;
	}


	/// <summary>
    /// 从房间模板List中加载房间模板到Dictionary中
    /// </summary>
	private void LoadRoomTemplatesIntoDictionary()
    {
        roomTemplateDictionary.Clear();

        foreach(RoomTemplateSO roomTemplate in roomTemplateList)
        {
            if (!roomTemplateDictionary.ContainsKey(roomTemplate.guid))
            {
                roomTemplateDictionary.Add(roomTemplate.guid, roomTemplate);
            }
            else
            {
                print("房间模板键值对重复");
            }
        }
    }

	//通过房间模板ID从房间模板Dictionary中获取房间模板数据
	public RoomTemplateSO GetRoomTemPlate(string roomTemplateID)
    {
        if (roomTemplateDictionary.TryGetValue(roomTemplateID, out RoomTemplateSO roomTemplate))
        {
            return roomTemplate;
        }
        else
        {
            print("未找到房间模板");
            return null;
        }
    }

	//通过房间ID从已生成的房间Dictionary中获取房间数据
	public Room GetRoom(string roomID)
    {
        if (dungeonBuilderRoomDictionary.TryGetValue(roomID, out Room room))
        {
            return room;
        }
        else
        {
            print("未找到房间");
            return null;
        }
	}
}
