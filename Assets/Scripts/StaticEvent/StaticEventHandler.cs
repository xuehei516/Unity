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
	/// 房间敌人被消灭事件，在房间敌人被消灭时调用
	/// </summary>
	public static event Action<RoomEnemiesDefeatedEventArgs> OnRoomEnemiesDefeated;

	/// <summary>
	/// 发布房间敌人被消灭事件，传入房间对象
	/// </summary>
	/// <param name="room"></param>
	public static void CallRoomEnemiesDefeatedEvent(Room room)
	{
		OnRoomEnemiesDefeated?.Invoke(new RoomEnemiesDefeatedEventArgs()
		{
			room = room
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
