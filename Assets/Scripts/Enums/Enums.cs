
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
    gameStarted,
    playingLevel,
    engagingEnemies,
    bossStage,
    engagingBoss,
    levelCompleted,
    gameWon,
    gameLost,
	gamePaused,
    dungeonOverviewMap,
    restartGame
}


