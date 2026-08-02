using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(MovementToPositionEvent))]
[DisallowMultipleComponent]
public class MovementToPosition : MonoBehaviour
{
    private Rigidbody2D rigidBody2D;
    private MovementToPositionEvent movementToPositionEvent;

	private void Awake()
	{
		rigidBody2D = GetComponent<Rigidbody2D>();
		movementToPositionEvent = GetComponent<MovementToPositionEvent>();
	}

	private void OnEnable()
	{
		movementToPositionEvent.OnMovementToPosition += MovementToPositionEvent_OnMovementToPosition;
	}

	private void OnDisable()
	{
		movementToPositionEvent.OnMovementToPosition -= MovementToPositionEvent_OnMovementToPosition;
	}

	private void MovementToPositionEvent_OnMovementToPosition(MovementToPositionEvent movementToPositionEvent, MovementToPositionArgs movementToPositionArgs)
	{
		MoveRigidBody(movementToPositionArgs.movePosition, movementToPositionArgs.currentPosition, movementToPositionArgs.moveSpeed);
	}

	//每帧计算当前位置和目标位置之间的单位向量，并移动一段距离，之间位置重合时向量为零，角色停止移动
	private void MoveRigidBody(Vector3 movePosition, Vector3 currentPosition, float moveSpeed)
	{
		// 计算方向向量
		Vector2 unitVector = Vector3.Normalize(movePosition - currentPosition);

		rigidBody2D.MovePosition(rigidBody2D.position + (unitVector * moveSpeed * Time.fixedDeltaTime));
	}
}
