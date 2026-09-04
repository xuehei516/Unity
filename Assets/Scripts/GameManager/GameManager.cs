using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


[DisallowMultipleComponent]
public class GameManager : SingletonMonbehaviour<GameManager>
{
	[Header("地牢关卡")]
	[Tooltip("在此放入地牢关卡(DungeonLevelSO)的ScriptableObject数据")]
	[SerializeField] private List<DungeonLevelSO> dungeonLevelList;

	[Tooltip("当前地牢关卡列表的索引")]
	[SerializeField] private int currentDungeonLevelListIndex = 0;

	[SerializeField] private Camera dungeonMapCamera;
	[SerializeField] private Cinemachine.CinemachineVirtualCamera dungeonMainCinemachine;

	private Room currentRoom;
	private Room previousRoom;
	private PlayerDetailsSO playerDetails;
	private Player player;

	private int gameScore;
	private int scoreMultiplier;
	private InstantiatedRoom bossRoom;
	private bool isFading;

	[Header("游戏UI")]

	[Tooltip("游戏消息UI文本")]
	[SerializeField] private TextMeshProUGUI messageTextUI;
	[Tooltip("游戏消息的CanvasGroup")]
	[SerializeField] private CanvasGroup canvasGroup;
	[Tooltip("暂停菜单UI")]
	[SerializeField] private GameObject pauseMenuUI;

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

	private void OnEnable()
	{
		StaticEventHandler.OnRoomChanged += StaticEventHandler_OnRoomChanged;

		StaticEventHandler.OnPointsScored += StaticEventHandler_OnPointsScored;

		StaticEventHandler.OnMultiplier += StaticEventHandler_OnMultiplier;

		StaticEventHandler.OnRoomEnemiesDefeated += StaticEventHandler_OnRoomEnemiesDefeated;

		player.destroyedEvent.OnDestroyed += Player_destroyedEvent;
	}

	private void OnDisable()
	{
		StaticEventHandler.OnRoomChanged -= StaticEventHandler_OnRoomChanged;

		StaticEventHandler.OnPointsScored -= StaticEventHandler_OnPointsScored;

		StaticEventHandler.OnMultiplier -= StaticEventHandler_OnMultiplier;

		StaticEventHandler.OnRoomEnemiesDefeated -= StaticEventHandler_OnRoomEnemiesDefeated;

		player.destroyedEvent.OnDestroyed -= Player_destroyedEvent;
	}

	private void StaticEventHandler_OnRoomChanged(RoomChangedEventArgs roomChangedEventArgs)
	{
		SetCurrentRoom(roomChangedEventArgs.room);
	}

	private void StaticEventHandler_OnPointsScored(PointsScoredArgs pointsScoredArgs)
	{
		gameScore += pointsScoredArgs.points * scoreMultiplier;

		StaticEventHandler.CallScoreAndMultiplierChangedEvent(gameScore, scoreMultiplier);
	}

	private void StaticEventHandler_OnMultiplier(MultiplierArgs multiplierArgs)
	{
		if (multiplierArgs.multiplier)
		{
			scoreMultiplier++;
		}
		else
		{
			scoreMultiplier = 1;
		}

		scoreMultiplier = Mathf.Clamp(scoreMultiplier, 1, 30);

		StaticEventHandler.CallScoreAndMultiplierChangedEvent(gameScore, scoreMultiplier);
	}

	private void StaticEventHandler_OnRoomEnemiesDefeated(RoomEnemiesDefeatedEventArgs roomEnemiesDefeatedEventArgs)
	{
		RoomEnemiesDefeated();
	}

	/// <summary>
	/// 检查整个地牢关卡中敌人是否被完全清除，并根据情况切换当前游戏状态
	/// </summary>
	private void RoomEnemiesDefeated()
	{
		bool isDungeonClearOfRegularEnemies = true;
		bossRoom = null;

		foreach (KeyValuePair<string, Room> keyValuePair in DungeonBuilder.Instance.dungeonBuilderRoomDictionary)
		{
			// 获取该关卡的Boss房间
			if (keyValuePair.Value.roomNodeType.isBossRoom)
			{
				bossRoom = keyValuePair.Value.instantiatedRoom;
				continue;
			}

			// 检查每个房间是否已经清除敌人
			if (!keyValuePair.Value.isClearedOfEnemies)
			{
				isDungeonClearOfRegularEnemies = false;
				break;
			}
		}

		// 如果所有普通房间的敌人都被清除，并且Boss房间不存在或已经清除敌人，则根据当前关卡索引决定游戏状态
		if ((isDungeonClearOfRegularEnemies && bossRoom == null) || (isDungeonClearOfRegularEnemies && bossRoom.room.isClearedOfEnemies))
		{
			if (currentDungeonLevelListIndex < dungeonLevelList.Count - 1)
			{
				SetCurrentGameState(GameState.levelCompleted);
			}
			else
			{
				SetCurrentGameState(GameState.gameWon);
			}
		}
		// 如果所有普通房间的敌人都被清除，但Boss房间存在且未清除敌人，则进入Boss阶段
		else if (isDungeonClearOfRegularEnemies && bossRoom != null && !bossRoom.room.isClearedOfEnemies)
		{
			SetCurrentGameState(GameState.bossStage);
			StartCoroutine(BossStage());
		}
	}

	private void Player_destroyedEvent(DestroyedEvent destroyedEvent, DestroyedEventArgs destroyedEventArgs)
	{
		SetCurrentGameState(GameState.gameLost);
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

	private void Start()
	{
		gameState = GameState.gameStarted;
		previousGameState = gameState;

		gameScore = 0;

		scoreMultiplier = 1;

		StartCoroutine(Fade(0f, 1f, 0f, Color.black));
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
			// 游戏开始
			case GameState.gameStarted:
				//构建好地牢关卡后，切换到游玩地牢关卡的状态
				CreateDungeonByDungeonLevel(currentDungeonLevelListIndex);
				SetCurrentGameState(GameState.playingLevel);

				RoomEnemiesDefeated();
				break;

			// 正在游玩地牢关卡
			case GameState.playingLevel:
				DungeonMapInput();

				PauseMenuInput();
				break;

			// 准备与Boss交战阶段，玩家需要找到Boss
			case GameState.bossStage:
				DungeonMapInput();

				PauseMenuInput();
				break;

			// 玩家正在与敌人交战
			case GameState.engagingEnemies:
				PauseMenuInput();
				break;

			// 玩家正在与Boss交战
			case GameState.engagingBoss:
				PauseMenuInput();
				break;

			// 地牢概览地图状态，玩家正在查看整个地牢关卡的布局
			case GameState.dungeonOverviewMap:
				DungeonMapInput();

				DungeonMapTransmitInput();
				break;

			// 游戏暂停状态
			case GameState.gamePaused:
				PauseMenuInput();
				break;

			// 关卡完成
			case GameState.levelCompleted:
				if (previousGameState != GameState.levelCompleted)
				{
					StartCoroutine(LevelCompleted());
				}
				
				break;

			// 游戏胜利
			case GameState.gameWon:
				if (previousGameState != GameState.gameWon)
				{
					StopAllCoroutines();
					StartCoroutine(GameWon());
				}

				break;

			// 游戏失败
			case GameState.gameLost:
				if (previousGameState != GameState.gameLost)
				{
					StopAllCoroutines();
					StartCoroutine(GameLost());
				}

				break;

			// 游戏重启
			case GameState.restartGame:
				RestartGame();

				break;
		}

	}

	/// <summary>
	/// 通过地牢关卡列表索引生成地牢关卡，并将玩家放置在离当前房间中心最近的生成位置
	/// </summary>
	/// <param name="dungeonLevelListIndex"></param>
	private void CreateDungeonByDungeonLevel(int dungeonLevelListIndex)
	{
		bool dungeonBuilderSuccessfully = DungeonBuilder.Instance.GenerateDungeon(dungeonLevelList[dungeonLevelListIndex]);

		if (!dungeonBuilderSuccessfully)
		{
			Debug.LogError("无法生成地牢关卡，索引: " + dungeonLevelListIndex);
		}

		//生成地牢关卡后，获取当前房间，并调用房间切换事件，以便其他系统可以响应房间的改变
		StaticEventHandler.CallRoomChangedEvent(currentRoom);

		player.transform.position = new Vector3((currentRoom.lowerBounds.x + currentRoom.upperBounds.x) / 2f,
			(currentRoom.lowerBounds.y + currentRoom.upperBounds.y) / 2f, 0f);

		player.transform.position = HelperUtilities.GetSpawnPositionNearestToPlayer(player.transform.position);


		StartCoroutine(DisplayDungeonLevelText());
	}


	/// <summary>
	/// 打开或关闭地牢概览地图的输入处理
	/// </summary>
	private void DungeonMapInput()
	{
		if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.M))
		{
			if (isFading)
				return;

			if (gameState != GameState.dungeonOverviewMap)
			{
				DungeonMap.Instance.DisplayDungeonOverViewMap();
			}
			else
			{
				DungeonMap.Instance.ClearDungeonOverViewMap();
			}
		}
	}

	/// <summary>
	/// 地牢地图传送输入
	/// </summary>
	private void DungeonMapTransmitInput()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Vector3 worldPositon = dungeonMapCamera.ScreenToWorldPoint(Input.mousePosition);
			worldPositon = new Vector3(worldPositon.x, worldPositon.y, 0f);

			Collider2D[] collider2DArray = Physics2D.OverlapCircleAll(new Vector2(worldPositon.x, worldPositon.y), 1f);

			foreach (Collider2D collider2D in collider2DArray)
			{
				if (collider2D.GetComponent<InstantiatedRoom>() != null)
				{
					InstantiatedRoom instantiatedRoom = collider2D.GetComponent<InstantiatedRoom>();

					if (instantiatedRoom.room.isClearedOfEnemies && instantiatedRoom.room.isPreviouslyVisited)
					{
						StartCoroutine(MovePlayerToRoom(worldPositon, instantiatedRoom.room));
					}
				}
			}
		}
	}

	private void PauseMenuInput()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			PauseMenu();
		}
	}

	public void PauseMenu()
	{
		if (isFading)
			return;

		if (gameState != GameState.gamePaused)
		{
			pauseMenuUI.SetActive(true);
			GetPlayer().playerControl.DisablePlayer();

			SetCurrentGameState(GameState.gamePaused);
		}
		else if (gameState == GameState.gamePaused)
		{
			pauseMenuUI.SetActive(false);
			GetPlayer().playerControl.EnablePlayer();

			SetCurrentGameState(previousGameState);
		}
	}

	private IEnumerator MovePlayerToRoom(Vector3 worldPosition, Room room)
	{
		StaticEventHandler.CallRoomChangedEvent(room);

		yield return Fade(0f, 1f, 0f, Color.black);

		dungeonMapCamera.GetComponentInParent<DungeonMap>().ClearDungeonOverViewMap();

		GetPlayer().playerControl.DisablePlayer();

		Vector3 spawnPosition = HelperUtilities.GetSpawnPositionNearestToPlayer(GetPlayer().transform.position);

		GetPlayer().transform.position = spawnPosition;

		yield return Fade(1f, 0f, 1f, Color.black);

		GetPlayer().playerControl.EnablePlayer();
	}

	/// <summary>
	/// 进入Boss阶段的逻辑
	/// </summary>
	/// <returns></returns>
	private IEnumerator BossStage()
	{
		bossRoom.gameObject.SetActive(true);

		bossRoom.UnlockDoors(0f);

		yield return new WaitForSeconds(5f);

		isFading = true;

		yield return Fade(0f, 1f, 2f, new Color(0.6f, 0f, 0f, 0.4f));

		yield return DisplayMessageRoutine($"WELL DONE  {GameResources.Instance.currentPlayer.playerName}!  YOU'VE SURVIVED ....SO FAR\n\nNOW FIND AND DEFEAT THE BOSS....GOOD LUCK!", Color.white, 5f);

		yield return Fade(1f, 0f, 2f, new Color(0f, 0f, 0f, 0.4f));

		isFading = false;
	}

	/// <summary>
	/// 关卡完成后的逻辑
	/// </summary>
	/// <returns></returns>
	private IEnumerator LevelCompleted()
	{
		SetCurrentGameState(GameState.playingLevel);

		yield return new WaitForSeconds(2f);

		isFading = true;

		yield return Fade(0f, 1f, 2f, new Color(0f, 0f, 0f, 0.4f));

		yield return DisplayMessageRoutine($"WELL DONE {GameResources.Instance.currentPlayer.playerName}! \n\nYOU'VE SURVIVED THIS DUNGEON LEVEL", Color.white, 5f);

		yield return DisplayMessageRoutine($"COLLECT ANY LOOT ....THEN PRESS RETURN\n\nTO DESCEND FURTHER INTO THE DUNGEON", Color.white, 5f);

		yield return Fade(1f, 0f, 2f, new Color(0f, 0f, 0f, 0.4f));

		while (!Input.GetKeyDown(KeyCode.Return))// 等待玩家按下回车键以继续
		{
			yield return null;
		}

		yield return null;

		currentDungeonLevelListIndex++;

		CreateDungeonByDungeonLevel(currentDungeonLevelListIndex);

		isFading = false;
	}

	/// <summary>
	/// 游戏胜利后的逻辑
	/// </summary>
	/// <returns></returns>
	private IEnumerator GameWon()
	{
		previousGameState = GameState.gameWon;

		dungeonMainCinemachine.Follow = null;

		int rank = HighScoreManager.Instance.GetRank(gameScore);

		string rankText;

		if (rank > 0 && rank <= Settings.numberOfHighScoresToSave)
		{
			rankText = "YOUR SCORE IS RANKED " + rank.ToString("#0") + " IN THE TOP " + Settings.numberOfHighScoresToSave.ToString("#0");

			string name = GameResources.Instance.currentPlayer.playerName;

			if (name == "")
			{
				name = playerDetails.playerCharacterName.ToUpper();
			}

			HighScoreManager.Instance.AddScore(new Score() {
				playerName = name,
				levelDescription = "LEVEL " + (currentDungeonLevelListIndex + 1).ToString() + " - " + GetCurrentDungeonLevel().levelName.ToUpper(),
				playerScore = gameScore }
			);
		}
		else
		{
			rankText = "YOUR SCORE ISN'T RANKED IN THE TOP " + Settings.numberOfHighScoresToSave.ToString("#0");
		}

		yield return new WaitForSeconds(1f);

		GetPlayer().playerControl.DisablePlayer();

		isFading = true;

		yield return Fade(0f, 1f, 2f, Color.black);

		yield return DisplayMessageRoutine($"WELL DONE {GameResources.Instance.currentPlayer.playerName}! YOU HAVE DEFEATED THE DUNGEON", Color.white, 3f);

		yield return DisplayMessageRoutine($"YOU SCORED {gameScore.ToString("###,###0")} \n\n {rankText}", Color.white, 4f);

		yield return DisplayMessageRoutine($"PRESS RETURN TO RESTART THE GAME", Color.white, 0f);

		gameState = GameState.restartGame;

		isFading = false;
	}

	/// <summary>
	/// 游戏失败后的逻辑
	/// </summary>
	/// <returns></returns>
	private IEnumerator GameLost()
	{
		previousGameState = GameState.gameLost;

		dungeonMainCinemachine.Follow = null;

		int rank = HighScoreManager.Instance.GetRank(gameScore);

		string rankText;

		if (rank > 0 && rank <= Settings.numberOfHighScoresToSave)
		{
			rankText = "YOUR SCORE IS RANKED " + rank.ToString("#0") + " IN THE TOP " + Settings.numberOfHighScoresToSave.ToString("#0");

			string name = GameResources.Instance.currentPlayer.playerName;

			if (name == "")
			{
				name = playerDetails.playerCharacterName.ToUpper();
			}


			HighScoreManager.Instance.AddScore(new Score()
			{
				playerName = name,
				levelDescription = "LEVEL " + (currentDungeonLevelListIndex + 1).ToString() + " - " + GetCurrentDungeonLevel().levelName.ToUpper(),
				playerScore = gameScore
			}
			);
		}
		else
		{
			rankText = "YOUR SCORE ISN'T RANKED IN THE TOP " + Settings.numberOfHighScoresToSave.ToString("#0");
		}

		yield return new WaitForSeconds(1f);

		GetPlayer().playerControl.DisablePlayer();

		yield return new WaitForSeconds(1f);

		isFading = true;

		yield return Fade(0f, 1f, 2f, Color.black);

		Enemy[] enemyArray = FindObjectsOfType<Enemy>();
		foreach (Enemy enemy in enemyArray)
		{
			enemy.gameObject.SetActive(false);
		}

		yield return DisplayMessageRoutine($"BAD LUCK {GameResources.Instance.currentPlayer.playerName} ! YOU HAVE SUCCUMBED TO THE DUNGEON", Color.white, 2f);

		yield return DisplayMessageRoutine($"YOU SCORED {gameScore.ToString("###,###0")} \n\n {rankText}", Color.white, 4f);

		yield return DisplayMessageRoutine($"PRESS RETURN TO RESTART THE GAME", Color.white, 0f);

		gameState = GameState.restartGame;

		isFading = false;
	}

	/// <summary>
	/// 重启游戏逻辑
	/// </summary>
	private void RestartGame()
	{
		SceneManager.LoadScene("MainMenuScene");
	}

	/// <summary>
	/// 淡入淡出效果协程
	/// </summary>
	/// <param name="startAlpha"></param>
	/// <param name="targetAlpha"></param>
	/// <param name="fadeSeconds"></param>
	/// <param name="color"></param>
	/// <returns></returns>
	private IEnumerator Fade(float startAlpha, float targetAlpha, float fadeSeconds, Color color)
	{
		Image image = canvasGroup.GetComponent<Image>();
		image.color = color;

		float time = 0f;

		while (time <= fadeSeconds)
		{
			time += Time.deltaTime;
			canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeSeconds);
			yield return null;
		}

	}

	/// <summary>
	/// 显示地牢关卡文本的协程
	/// </summary>
	/// <returns></returns>
	private IEnumerator DisplayDungeonLevelText()
	{
		isFading = true;

		yield return Fade(0f, 1f, 0f, Color.black);

		GetPlayer().playerControl.DisablePlayer();

		string messageText = $"Level{currentDungeonLevelListIndex + 1}\n\n{dungeonLevelList[currentDungeonLevelListIndex].levelName.ToUpper()}";

		// 等待文本显示协程完成后再继续执行后续逻辑
		yield return DisplayMessageRoutine(messageText, Color.white, 2f);

		GetPlayer().playerControl.EnablePlayer();

		yield return Fade(1f, 0f, 1f, Color.black);

		isFading = false;
	}

	/// <summary>
	/// 显示文本协程
	/// </summary>
	/// <param name="text"></param>
	/// <param name="color"></param>
	/// <param name="displaySeconds"></param>
	/// <returns></returns>
	private IEnumerator DisplayMessageRoutine(string text, Color color, float displaySeconds)
	{
		messageTextUI.text = text;

		yield return FadeTextRoutine(0f, 1f, 0.5f, color);

		// 定时消息显示，允许等待指定的秒数，或者直到玩家按下回车键
		if (displaySeconds > 0f)
		{
			float time = 0;

			while (time <= displaySeconds && !Input.GetKeyDown(KeyCode.Return))
			{
				time += Time.deltaTime;
				yield return null;
			}
		}
		// 如果displaySeconds为0或负数，则等待玩家按下回车键
		else
		{
			while (!Input.GetKeyDown(KeyCode.Return))
			{
				yield return null;
			}
		}

		yield return FadeTextRoutine(1f, 0f, 0.5f, color);

		messageTextUI.text = string.Empty;
	}

	private IEnumerator FadeTextRoutine(float startAlpha, float targetAlpha, float fadeSeconds, Color color)
	{

		float alphaTime = 0;

		while (alphaTime <= fadeSeconds)
		{
			alphaTime += Time.deltaTime;
			messageTextUI.color = new Color(color.r, color.g, color.b, Mathf.Lerp(startAlpha, targetAlpha, alphaTime / fadeSeconds));

			yield return null;
		}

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

	/// <summary>
	/// 设置当前游戏状态
	/// </summary>
	/// <param name="gameState"></param>
	public void SetCurrentGameState(GameState gameState)
	{
		previousGameState = this.gameState;
		this.gameState = gameState;
	}
#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckEnumerableValues(this, nameof(dungeonLevelList), dungeonLevelList);
	}

#endif
}