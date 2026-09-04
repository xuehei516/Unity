using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class StaticEventHandler
{
	/// <summary>
	/// 房间改变事件，在房间改变时调用
	/// </summary>
	public static event Action<RoomChangedEventArgs> OnRoomChanged;

	/// <summary>
	/// 发布房间改变事件，传入房间对象
	/// </summary>
	/// <param name="room"></param>
	public static void CallRoomChangedEvent(Room room)
	{
		OnRoomChanged?.Invoke(new RoomChangedEventArgs()
		{
			room = room
		});
	}

	/// <summary>
	/// 房间敌人被完全消灭事件，在房间敌人被完全消灭时调用
	/// </summary>
	public static event Action<RoomEnemiesDefeatedEventArgs> OnRoomEnemiesDefeated;

	/// <summary>
	/// 发布房间敌人被完全消灭事件，传入房间对象
	/// </summary>
	/// <param name="room"></param>
	public static void CallRoomEnemiesDefeatedEvent(Room room)
	{
		OnRoomEnemiesDefeated?.Invoke(new RoomEnemiesDefeatedEventArgs()
		{
			room = room
		});

	}

	/// <summary>
	/// 得分事件，在销毁时调用
	/// </summary>
	public static event Action<PointsScoredArgs> OnPointsScored;

	/// <summary>
	/// 发布得分事件，传入得分增量
	/// </summary>
	/// <param name="points"></param>
	public static void CallPointsScoredEvent(int points)
	{
		OnPointsScored?.Invoke(new PointsScoredArgs()
		{
			points = points
		});
	}

	/// <summary>
	/// 总分事件，分数变化后调用
	/// </summary>
	public static event Action<ScoreChangedEventArgs> OnScoreChanged;

	/// <summary>
	/// 总分事件，传入总分数，以及当前倍率
	/// </summary>
	/// <param name="score"></param>
	public static void CallScoreAndMultiplierChangedEvent(long score, int multiplier)
	{
		OnScoreChanged?.Invoke(new ScoreChangedEventArgs()
		{
			score = score,
			multiplier = multiplier
		});
	}

	/// <summary>
	/// 倍率事件，在子弹命中和达到最大射程时调用
	/// </summary>
	public static event Action<MultiplierArgs> OnMultiplier;

	/// <summary>
	/// 倍率事件，传入是否增加倍率
	/// </summary>
	/// <param name="multiplier"></param>
	public static void CallMultiplierEvent(bool multiplier)
	{
		OnMultiplier?.Invoke(new MultiplierArgs()
		{
			multiplier = multiplier
		});
	}
}

public class RoomChangedEventArgs : EventArgs
{
	public Room room;
}

public class RoomEnemiesDefeatedEventArgs : EventArgs
{
	public Room room;
}

public class PointsScoredArgs : EventArgs
{
	/// <summary>
	/// 分数增量
	/// </summary>
	public int points;
}

public class ScoreChangedEventArgs : EventArgs
{
	/// <summary>
	/// 总分数
	/// </summary>
	public long score;
	//
	public int multiplier;
}

public class MultiplierArgs : EventArgs
{
	public bool multiplier;
}
