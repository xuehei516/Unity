using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Settings
{
	#region
	public const float pixelsPerUnit = 16f; //每个单位多少像素
	public const float tileSizePixels = 16f; //每个瓦片多少像素
	#endregion

	#region 地牢生成设置
	public const int maxDungeonRebuildAttemptsForRoomGraph = 1000;//控制在使用同一张房间节点图时的局部最大重试次数
	public const int maxDungeonBuildAttempts = 10;//控制生成整个地牢的全局最大尝试次数
	#endregion

	#region 房间设置
	public const float fadeInTime = 0.5f; //房间淡入时间
	public const int maxChildCorridors = 3; //每个房间最多连接的走廊数量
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
	/// <summary>
	/// 玩家动画的基础速度
	/// </summary>
	public static float baseSpeedForPlayerAnimations = 8f;

	public static int open = Animator.StringToHash("open");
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

	#region UI 参数
	/// <summary>
	/// 弹药图标间距
	/// </summary>
	public const float uiAmmoIconSpacing = 4f;
	#endregion

	#region A*寻路参数
	/// <summary>
	/// 默认的A*移动代价
	/// </summary>
	public const int defaultAStarMovementPenalty = 40;

	/// <summary>
	/// A*寻路中，优先选择的移动代价
	/// </summary>
	public const int preferredAStarMovementPenalty = 1;

	/// <summary>
	/// 距离玩家移动超过该值时，敌人会重新计算路径
	/// </summary>
	public const float playerMoveDistanceToRebuildPath = 3f;

	/// <summary>
	/// 敌人重新计算路径的冷却时间，避免频繁计算路径
	/// </summary>
	public const float enemyPathRebuildCooldown = 2f;
	#endregion

}
