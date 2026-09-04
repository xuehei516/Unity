using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Settings
{
	#region
	/// <summary>
	/// 每个单位多少像素
	/// </summary>
	public const float pixelsPerUnit = 16f; 
	/// <summary>
	/// 每个瓦片多少像素
	/// </summary>
	public const float tileSizePixels = 16f; 
	#endregion

	#region 地牢生成设置
	/// <summary>
	/// 控制在使用同一张房间节点图时的局部最大重试次数
	/// </summary>
	public const int maxDungeonRebuildAttemptsForRoomGraph = 1000;
	/// <summary>
	/// 控制生成整个地牢的全局最大尝试次数
	/// </summary>
	public const int maxDungeonBuildAttempts = 10;
	#endregion

	#region 房间设置
	/// <summary>
	/// 房间淡入时间
	/// </summary>
	public const float fadeInTime = 0.5f;
	/// <summary>
	/// 每个房间最多连接的走廊数量
	/// </summary>
	public const int maxChildCorridors = 3;
	/// <summary>
	/// 门解锁延迟时间
	/// </summary>
	public const float doorUnlockDelay = 1f;
	#endregion

	//提升运行性能 和 避免硬编码字符串
	#region 动画参数
	public static int aimUp = Animator.StringToHash("aimUp");
	public static int aimDown = Animator.StringToHash("aimDown");
	public static int aimUpRight = Animator.StringToHash("aimUpRight");
	public static int aimUpLeft = Animator.StringToHash("aimUpLeft");
	public static int aimRight = Animator.StringToHash("aimRight");
	public static int aimLeft = Animator.StringToHash("aimLeft");
	public static int isIdle = Animator.StringToHash("isIdle");
	public static int isMoving = Animator.StringToHash("isMoving");
	public static int rollUp = Animator.StringToHash("rollUp");
	public static int rollDown = Animator.StringToHash("rollDown");
	public static int rollRight = Animator.StringToHash("rollRight");
	public static int rollLeft = Animator.StringToHash("rollLeft");
	public static int flipUp = Animator.StringToHash("flipUp");
	public static int flipDown = Animator.StringToHash("flipDown");
	public static int flipRight = Animator.StringToHash("flipRight");
	public static int flipLeft = Animator.StringToHash("flipLeft");
	public static int use = Animator.StringToHash("use");
	/// <summary>
	/// 玩家动画的基础速度
	/// </summary>
	public static float baseSpeedForPlayerAnimations = 8f;
	/// <summary>
	/// 敌人动画的基础速度
	/// </summary>
	public static float baseSpeedForEnemyAnimations = 3f;

	public static int open = Animator.StringToHash("open");

	public static int destroy = Animator.StringToHash("destroy");
	public static string stateDestroyed = "Destroyed";
	#endregion

	#region 游戏对象标签
	public const string playerTag = "Player";
	public const string playerWeapon = "PlayerWeapon";
	#endregion

	#region 发射控制
	/// <summary>
	/// 目标距离小于该值时，则使用玩家的瞄准角度，否则使用武器的瞄准角度
	/// </summary>
	public const float useAimAngleDistance = 3.5f;
	#endregion

	#region 敌人参数
	/// <summary>
	/// 敌人默认血量
	/// </summary>
	public const int defaultEnemyHealth = 20;
	#endregion

	#region UI 参数
	/// <summary>
	/// 弹药图标间距
	/// </summary>
	public const float uiAmmoIconSpacing = 4f;
	/// <summary>
	/// 生命图标间距
	/// </summary>
	public const float uiHeartSpacing = 16f;
	#endregion

	#region A* 寻路参数
	/// <summary>
	/// 默认的A*移动代价
	/// </summary>
	public const int defaultAStarMovementPenalty = 40;
	/// <summary>
	/// A*寻路中，优先选择的移动代价
	/// </summary>
	public const int preferredAStarMovementPenalty = 1;
	public const int targetFrameRateToSpreadPathfindingOver = 60;
	/// <summary>
	/// 距离玩家移动超过该值时，敌人会重新计算路径
	/// </summary>
	public const float playerMoveDistanceToRebuildPath = 3f;
	/// <summary>
	/// 敌人重新计算路径的冷却时间，避免频繁计算路径
	/// </summary>
	public const float enemyPathRebuildCooldown = 2f;
	#endregion

	#region 接触碰撞参数
	/// <summary>
	/// 敌人层掩码，使用位运算表示第15层
	/// </summary>
	public static int enemyLayerMask = LayerMask.GetMask("Enemy");

	/// <summary>
	/// 接触伤害碰撞延迟
	/// </summary>
	public const float contactDamageCollisionResetDelay = 0.5f;
	#endregion

	#region 音频参数
	/// <summary>
	/// 音乐淡出时间
	/// </summary>
	public const float musicFadeOutTime = 0.5f;
	/// <summary>
	/// 音乐淡入时间
	/// </summary>
	public const float musicFadeInTime = 0.5f;
	#endregion

	#region 分数设置
	/// <summary>
	/// 要保存的最高分数量
	/// </summary>
	public const int numberOfHighScoresToSave = 100;
	#endregion
}
