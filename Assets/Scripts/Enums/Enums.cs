
//房间的朝向
public enum Orientation
{
    north,
    east,
    south,
    west,
    none
}

//瞄准方向
public enum AimDirection
{
    Up,
    UpRight,
    UpLeft,
    Right,
    Left,
    Down
}

//游戏状态
public enum GameState
{
    /// <summary>
    /// 游戏开始
    /// </summary>
    gameStarted,
    /// <summary>
    /// 正在闯关
    /// </summary>
    playingLevel,
    /// <summary>
    /// 与敌人交战
    /// </summary>
    engagingEnemies,
	/// <summary>
    /// 准备对战Boss阶段
    /// </summary>
	bossStage,
	/// <summary>
    /// 与Boss交战
    /// </summary>
	engagingBoss,
	/// <summary>
    /// 关卡完成
    /// </summary>
	levelCompleted,
	/// <summary>
    /// 游戏胜利
    /// </summary>
	gameWon,
	/// <summary>
    /// 游戏失败
    /// </summary>
	gameLost,
	/// <summary>
    /// 游戏暂停
    /// </summary>
	gamePaused,
	/// <summary>
	/// 地牢概览地图
	/// </summary>
	dungeonOverviewMap,
	/// <summary>
    /// 游戏重启
    /// </summary>
	restartGame
}

public enum ChestSpawnEvent
{
    onRoomEntry,
    onEnemiesDefeated
}

public enum ChestSpawnPosition
{
    atSpawnerPosition,
    atPlayerPosition
}

public enum ChestState
{
    closed,
    healthItem,
    ammoItem,
    weaponItem,
    empty
}

