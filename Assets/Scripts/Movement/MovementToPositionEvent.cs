using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 角色移动到目标位置事件: 当角色移动到一个新的位置时触发的事件
[DisallowMultipleComponent]
public class MovementToPositionEvent : MonoBehaviour
{
    public event Action<MovementToPositionEvent, MovementToPositionArgs> OnMovementToPosition;

	/// <summary>
	/// 调用移动到目标位置事件，传入移动位置、当前角色位置、移动速度、移动方向和是否正在翻滚的参数
	/// </summary>
	/// <param name="movePosition"></param>
	/// <param name="currentPosition"></param>
	/// <param name="moveSpeed"></param>
	/// <param name="moveDirection"></param>
	/// <param name="isRolling"></param>
	public void CallMovementToPositionEvent(Vector3 movePosition, Vector3 currentPosition, 
	float moveSpeed, Vector2 moveDirection, bool isRolling = false)
    {
		OnMovementToPosition?.Invoke(this, new MovementToPositionArgs()
		{
			movePosition = movePosition,
			currentPosition = currentPosition,
			moveSpeed = moveSpeed,
			moveDirection = moveDirection,
			isRolling = isRolling
		});
	}
}

public class MovementToPositionArgs : EventArgs
{
	/// <summary>
	/// 目标位置
	/// </summary>
	public Vector3 movePosition;
	/// <summary>
	/// 当前角色位置
	/// </summary>
	public Vector3 currentPosition;
	/// <summary>
	/// 移动速度
	/// </summary>
	public float moveSpeed;
	/// <summary>
	/// 移动方向向量
	/// </summary>
	public Vector2 moveDirection;
	/// <summary>
	/// 是否正在翻滚
	/// </summary>
	public bool isRolling;
}

