using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 订阅者，处理角色动画
[RequireComponent(typeof(Player))]
[DisallowMultipleComponent]
public class AnimatePlayer : MonoBehaviour
{
	private Player player;

	private void Awake()
	{
		player = GetComponent<Player>();
	}

	private void OnEnable()
	{
		//订阅默认状态事件
		player.idleEvent.OnIdle += IdleEvent_OnIdle;

		//订阅移动事件
		player.movementByVelocityEvent.OnMovementByVelocity += MovementByVelocityEvent_OnMovementByVelocity;

		player.movementToPositionEvent.OnMovementToPosition += MovementToPositionEvent_OnMovementToPosition;
		//订阅瞄准事件
		player.aimWeaponEvent.OnWeaponAim += AimWeaponEvent_OnAimWeapon;
	}


	private void OnDisable()
	{
		player.idleEvent.OnIdle -= IdleEvent_OnIdle;
		player.movementByVelocityEvent.OnMovementByVelocity -= MovementByVelocityEvent_OnMovementByVelocity;
		player.movementToPositionEvent.OnMovementToPosition -= MovementToPositionEvent_OnMovementToPosition;
		player.aimWeaponEvent.OnWeaponAim -= AimWeaponEvent_OnAimWeapon;
	}

	/// <summary>
	/// 订阅默认状态事件
	/// </summary>
	/// <param name="idleEvent"></param>
	private void IdleEvent_OnIdle(IdleEvent idleEvent)
	{
		InitializeRollAnimationParameters();

		SetIdleAnimationParameters();
	}

	/// <summary>
	/// 设置 Idle 动画参数
	/// </summary>
	private void SetIdleAnimationParameters()
	{
		player.animator.SetBool(Settings.isMoving, false);
		player.animator.SetBool(Settings.isIdle, true);
	}

	/// <summary>
	/// 订阅移动事件
	/// </summary>
	/// <param name="movementByVelocityEvent"></param>
	/// <param name="movementByVelocityArgs"></param>
	private void MovementByVelocityEvent_OnMovementByVelocity(MovementByVelocityEvent movementByVelocityEvent, MovementByVelocityArgs movementByVelocityArgs)
	{
		InitializeRollAnimationParameters();

		SetMovementAnimationParameters();
	}

	/// <summary>
	/// 设置 Move 动画参数
	/// </summary>
	private void SetMovementAnimationParameters()
	{
		player.animator.SetBool(Settings.isIdle, false);
		player.animator.SetBool(Settings.isMoving, true);
	}

	/// <summary>
	/// 订阅移动位置事件
	/// </summary>
	/// <param name="movementToPositionEvent"></param>
	/// <param name="movementToPositionArgs"></param>
	private void MovementToPositionEvent_OnMovementToPosition(MovementToPositionEvent movementToPositionEvent, MovementToPositionArgs movementToPositionArgs)
	{
		InitializeAimAnimationParameters();

		InitializeRollAnimationParameters();

		SetMovementToPositionAnimationParameters(movementToPositionArgs);
	}

	/// <summary>
	/// 设置 MovementToPosition 动画参数
	/// </summary>
	/// <param name="movementToPositionArgs"></param>
	private void SetMovementToPositionAnimationParameters(MovementToPositionArgs movementToPositionArgs)
	{
		if (movementToPositionArgs.isRolling)
		{
			if (movementToPositionArgs.moveDirection.x > 0f)
			{
				player.animator.SetBool(Settings.rollRight, true);
			}
			else if (movementToPositionArgs.moveDirection.x < 0f)
			{
				player.animator.SetBool(Settings.rollLeft, true);
			}
			else if (movementToPositionArgs.moveDirection.y > 0f)
			{
				player.animator.SetBool(Settings.rollUp, true);
			}
			else if (movementToPositionArgs.moveDirection.y < 0f)
			{
				player.animator.SetBool(Settings.rollDown, true);
			}
		}
	}

	/// <summary>
	/// 订阅瞄准事件
	/// </summary>
	/// <param name="aimWeaponEvent"></param>
	/// <param name="aimWeaponEventArgs"></param>
	private void AimWeaponEvent_OnAimWeapon(AimWeaponEvent aimWeaponEvent, AimWeaponEventArgs aimWeaponEventArgs)
	{
		InitializeAimAnimationParameters();

		SetAimWeaponAnimationParameters(aimWeaponEventArgs.aimDirection);
	}

	/// <summary>
	/// 初始化瞄准动画参数，所有参数为false
	/// </summary>
	private void InitializeAimAnimationParameters()
	{
		player.animator.SetBool(Settings.aimUp, false);
		player.animator.SetBool(Settings.aimUpRight, false);
		player.animator.SetBool(Settings.aimUpLeft, false);
		player.animator.SetBool(Settings.aimDown, false);
		player.animator.SetBool(Settings.aimRight, false);
		player.animator.SetBool(Settings.aimLeft, false);
	}

	/// <summary>
	/// 初始化翻滚动画参数，所有参数为false
	/// </summary>
	private void InitializeRollAnimationParameters()
	{
		player.animator.SetBool(Settings.rollUp, false);
		player.animator.SetBool(Settings.rollDown, false);
		player.animator.SetBool(Settings.rollLeft, false);
		player.animator.SetBool(Settings.rollRight, false);
	}

	/// <summary>
	/// 根据 AimDirection 设置 AimWeapon 动画参数
	/// </summary>
	/// <param name="aimDirection"></param>
	private void SetAimWeaponAnimationParameters(AimDirection aimDirection)
	{
		switch (aimDirection)
		{
			case AimDirection.Up:
				player.animator.SetBool(Settings.aimUp, true);
				break;
			case AimDirection.UpRight:
				player.animator.SetBool(Settings.aimUpRight, true);
				break;
			case AimDirection.UpLeft:
				player.animator.SetBool(Settings.aimUpLeft, true);
				break;
			case AimDirection.Down:
				player.animator.SetBool(Settings.aimDown, true);
				break;
			case AimDirection.Right:
				player.animator.SetBool(Settings.aimRight, true);
				break;
			case AimDirection.Left:
				player.animator.SetBool(Settings.aimLeft, true);
				break;
		}
	}
}
