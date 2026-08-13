using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[DisallowMultipleComponent]
public class GameManager : SingletonMonbehaviour<GameManager>
{
	[Header("地牢关卡")]
	[Tooltip("在此放入地牢关卡(DungeonLevelSO)的ScriptableObject数据")]
	[SerializeField] private List<DungeonLevelSO> dungeonLevelList;

	[Tooltip("当前地牢关卡列表的索引")]
	[SerializeField] private int currentDungeonLevelListIndex = 0;

	private Room currentRoom;
	private Room previousRoom;
	private PlayerDetailsSO playerDetails;
	private Player player;

	/// <summary>
	/// 当前游戏状态
	/// </summary>
	[HideInInspector] public GameState gameState;
	/// <summary>
	/// 上一个游戏状态
	/// </summary>
	[HideInInspector] public GameState previousGameState;

	protected override void Awake()
	{
		base.Awake();

		//从GameResources单例中获取当前玩家的细节数据
		playerDetails = GameResources.Instance.currentPlayer.playerDetails;

		InstantiatePlayer();
	}

	/// <summary>
	/// 实例化玩家角色，并将玩家细节数据传递给玩家角色进行初始化
	/// </summary>
	private void InstantiatePlayer()
	{
		//实例化创建玩家角色
		GameObject playerGameObject = Instantiate(playerDetails.playerPrefab);

		player = playerGameObject.GetComponent<Player>();

		//将玩家细节数据传递给玩家角色进行初始化
		player.Initialize(playerDetails);
	}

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
		SetCurrentRoom(roomChangedEventArgs.room);
	}
	private void Start()
	{
		gameState = GameState.gameStarted;
		previousGameState = gameState;
	}

	private void Update()
	{
		HandleGameState();

		//测试用
		if (Input.GetKeyDown(KeyCode.P))
		{
			gameState = GameState.gameStarted;
		}
	}

	/// <summary>
	/// 根据游戏状态执行不同的逻辑
	/// </summary>
	private void HandleGameState()
	{
		switch (gameState)
		{
			case GameState.gameStarted:
				//构建好地牢关卡后，切换到游玩地牢关卡的状态
				PlayDungeonLevel(currentDungeonLevelListIndex);
				gameState = GameState.playingLevel;
				break;
		}

	}

	/// <summary>
	/// 通过地牢关卡列表索引生成地牢关卡，并将玩家放置在离当前房间中心最近的生成位置
	/// </summary>
	/// <param name="dungeonLevelListIndex"></param>
	private void PlayDungeonLevel(int dungeonLevelListIndex)
	{
		bool dungeonBuilderSuccessfully = DungeonBuilder.Instance.GenerateDungeon(dungeonLevelList[dungeonLevelListIndex]);

		if (!dungeonBuilderSuccessfully)
		{
			Debug.LogError("无法生成地牢关卡，索引: " + dungeonLevelListIndex);
		}

		//生成地牢关卡后，获取当前房间，并调用房间切换事件，以便其他系统可以响应房间的改变
		StaticEventHandler.CallRoomChangedEvent(currentRoom);

		player.transform.position = new Vector3((currentRoom.lowerBounds.x + currentRoom.upperBounds.x) /2f,
			(currentRoom.lowerBounds.y + currentRoom.upperBounds.y) / 2f, 0f);

		player.transform.position = HelperUtilities.GetSpawnPositionNearestToPlayer(player.transform.position);
	}


	/// <summary>
	/// 设置当前房间，并记录设置之前的房间，以便在需要时进行切换
	/// </summary>
	/// <param name="room"></param>
	public void SetCurrentRoom(Room room)
	{
		previousRoom = currentRoom;
		currentRoom = room;
	}
	public Room GetCurrentRoom()
	{
		return currentRoom;
	}

	public Player GetPlayer()
	{
		return player;
	}

	/// <summary>
	/// 获取玩家详情中的小地图头像
	/// </summary>
	/// <returns></returns>
	public Sprite GetPlayerMinimapIcno()
	{
		return playerDetails.playerMiniMapIcon;
	}

	/// <summary>
	/// 根据当前地牢关卡列表索引获取地牢关卡
	/// </summary>
	/// <returns></returns>
	public DungeonLevelSO GetCurrentDungeonLevel()
	{
		return dungeonLevelList[currentDungeonLevelListIndex];
	}

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckEnumerableValues(this, nameof(dungeonLevelList), dungeonLevelList);
	}
}
#endif