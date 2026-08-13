using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
[DisallowMultipleComponent]
public class AnimateEnemy : MonoBehaviour
{
    private Enemy enemy;

	private void Awake()
	{
		enemy = GetComponent<Enemy>();
	}

	private void OnEnable()
	{
		enemy.movementToPositionEvent.OnMovementToPosition += MovementToPositionEvent_OnMovementToPosition;

		enemy.aimWeaponEvent.OnWeaponAim += AimWeaponEvent_OnWeaponAim;

		enemy.idleEvent.OnIdle += idleEvent_OnIdle;
	}

	private void OnDisable()
	{
		enemy.movementToPositionEvent.OnMovementToPosition -= MovementToPositionEvent_OnMovementToPosition;

		enemy.aimWeaponEvent.OnWeaponAim -= AimWeaponEvent_OnWeaponAim;

		enemy.idleEvent.OnIdle -= idleEvent_OnIdle;
	}

	/// <summary>
	/// 订阅移动事件
	/// </summary>
	/// <param name="movementToPositionEvent"></param>
	/// <param name="movementToPositionArgs"></param>
	private void MovementToPositionEvent_OnMovementToPosition(MovementToPositionEvent movementToPositionEvent, MovementToPositionArgs movementToPositionArgs)
	{
		SetMovementAnimationParameters();
	}

	/// <summary>
	/// 订阅瞄准事件
	/// </summary>
	/// <param name="aimWeaponEvent"></param>
	/// <param name="aimWeaponEventArgs"></param>
	private void AimWeaponEvent_OnWeaponAim(AimWeaponEvent aimWeaponEvent, AimWeaponEventArgs aimWeaponEventArgs)
	{
		InitialiseAimAnimationParameters();

		SetAimWeaponAnimationParameters(aimWeaponEventArgs.aimDirection);
	}

	/// <summary>
	/// 订阅默认事件
	/// </summary>
	/// <param name="idleEvent"></param>
	private void idleEvent_OnIdle(IdleEvent idleEvent)
	{
		SetIdleAnimationParameters();
	}

	/// <summary>
	/// 初始化瞄准动画参数，全部设置为false
	/// </summary>
	private void InitialiseAimAnimationParameters()
	{
		enemy.animator.SetBool(Settings.aimUp, false);
		enemy.animator.SetBool(Settings.aimUpLeft, false);
		enemy.animator.SetBool(Settings.aimUpRight, false);
		enemy.animator.SetBool(Settings.aimRight, false);
		enemy.animator.SetBool(Settings.aimLeft, false);
		enemy.animator.SetBool(Settings.aimDown, false);
	}

	/// <summary>
	/// 设置移动动画参数
	/// </summary>
	private void SetMovementAnimationParameters()
	{
		enemy.animator.SetBool(Settings.isMoving, true);
		enemy.animator.SetBool(Settings.isIdle, false);
	}

	/// <summary>
	/// 设置Idle动画参数
	/// </summary>
	private void SetIdleAnimationParameters()
	{
		enemy.animator.SetBool(Settings.isMoving, false);
		enemy.animator.SetBool(Settings.isIdle, true);
	}

	/// <summary>
	/// 设置瞄准动画参数
	/// </summary>
	/// <param name="aimDirection"></param>
	private void SetAimWeaponAnimationParameters(AimDirection aimDirection)
	{
		switch (aimDirection)
		{
			case AimDirection.Up:
				enemy.animator.SetBool(Settings.aimUp, true);
				break;
			case AimDirection.UpRight:
				enemy.animator.SetBool(Settings.aimUpRight, true);
				break;
			case AimDirection.UpLeft:
				enemy.animator.SetBool(Settings.aimUpLeft, true);
				break;
			case AimDirection.Right:
				enemy.animator.SetBool(Settings.aimRight, true);
				break;
			case AimDirection.Left:
				enemy.animator.SetBool(Settings.aimLeft, true);
				break;
			case AimDirection.Down:
				enemy.animator.SetBool(Settings.aimDown, true);
				break;
		}
	}
}
