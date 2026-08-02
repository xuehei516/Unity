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

		enemy.idleEvent.OnIdle += idleEvent_OnIdle;
	}

	private void OnDisable()
	{
		enemy.movementToPositionEvent.OnMovementToPosition -= MovementToPositionEvent_OnMovementToPosition;
	
		enemy.idleEvent.OnIdle -= idleEvent_OnIdle;
	}

	private void MovementToPositionEvent_OnMovementToPosition(MovementToPositionEvent movementToPositionEvent, MovementToPositionArgs movementToPositionArgs)
	{
		if (enemy.transform.position.x < GameManager.Instance.GetPlayer().GetPlayerPosition().x)
		{
			InitialiseAimAnimationParameters();

			SetAimWeaponAnimationParameters(AimDirection.Right);
		}
		else
		{
			InitialiseAimAnimationParameters();

			SetAimWeaponAnimationParameters(AimDirection.Left);
		}

		SetMovementAnimationParameters();
	}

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
