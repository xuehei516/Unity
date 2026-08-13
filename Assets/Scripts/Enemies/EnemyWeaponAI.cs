using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
[DisallowMultipleComponent]
public class EnemyWeaponAI : MonoBehaviour
{
    [Tooltip("敌人子弹碰撞的层")]
    [SerializeField] private LayerMask layerMask;

	[Tooltip("敌人开火位置")]
	[SerializeField] private Transform weaponShootPosition;

    private Enemy enemy;
    private EnemyDetailsSO enemyDetailsSO;
    private float firingIntervalTimer;
    private float firingDurationTimer;

	private void Awake()
	{
		enemy = GetComponent<Enemy>();
	}

	private void Start()
	{
		enemyDetailsSO = enemy.enemyDetailsSO;

		firingIntervalTimer = GetRandomFiringInterval();
		firingDurationTimer = GetRandomFiringDuration();
	}

	private void Update()
	{
		if (firingIntervalTimer > 0f)
			firingIntervalTimer -= Time.deltaTime;

		// 开火间隔小于0，可以发射（不同于开火时的间隔）
		if (firingIntervalTimer < 0f)
		{
			if (firingDurationTimer >= 0f)
			{
				firingDurationTimer -= Time.deltaTime;

				EnemyFireWeapon();
			}
			else
			{
				firingIntervalTimer = GetRandomFiringInterval();
				firingDurationTimer = GetRandomFiringDuration();
			}
		}
	}

	private float GetRandomFiringInterval()
	{
		return Random.Range(enemyDetailsSO.firingIntervalMin, enemyDetailsSO.firingIntervalMax);
	}

	private float GetRandomFiringDuration()
	{
		return Random.Range(enemyDetailsSO.firingDurationMin, enemyDetailsSO.firingDurationMax);
	}

	private void EnemyFireWeapon()
	{
		// 敌人预制体到玩家的方向向量
		Vector3 enemyDirectionVector = (GameManager.Instance.GetPlayer().GetPlayerPosition() - transform.position).normalized;

		// 敌人武器到玩家的方向向量
		Vector3 weaponDirectionVector = (GameManager.Instance.GetPlayer().GetPlayerPosition() - weaponShootPosition.position).normalized;

		float enemyAngleDegrees = HelperUtilities.GetAngleFromVector(enemyDirectionVector);
		float weaponAngleDegrees = HelperUtilities.GetAngleFromVector(weaponDirectionVector);

		AimDirection enemyAimdirection = HelperUtilities.GetAimDirection(enemyAngleDegrees);

		enemy.aimWeaponEvent.CallAimWeaponEvent(enemyAimdirection, enemyAngleDegrees, weaponAngleDegrees, weaponDirectionVector);

		if (enemyDetailsSO.enemyWeaponDetailsSO != null)
		{
			// 弹药射程
			float enemyRange = enemyDetailsSO.enemyWeaponDetailsSO.weaponCurrentAmmoSO.ammoRange;

			if (enemyDirectionVector.magnitude <= enemyRange)
			{
				// 如果敌人需要视线要求，并且玩家不在敌人的视线范围内，则返回，不开火
				if (enemyDetailsSO.firingLineOfSightRequired && !IsPlayerInLineOfSight(weaponDirectionVector,enemyRange))
				{
					return;
				}

				enemy.fireWeaponEvent.CallFireWeaponEvent(true, true, enemyAimdirection, enemyAngleDegrees, enemyAngleDegrees, weaponDirectionVector);
			}
		}
	}

	/// <summary>
	/// 检查玩家是否在敌人的视线范围内
	/// </summary>
	/// <param name="weaponDirectionVector">武器瞄准方向向量</param>
	/// <param name="enemyRange">敌人射程</param>
	/// <returns></returns>
	private bool IsPlayerInLineOfSight(Vector3 weaponDirectionVector, float enemyRange)
	{
		// 发射一条射线，检测是否击中玩家
		RaycastHit2D raycastHit2D = Physics2D.Raycast(weaponShootPosition.position, weaponDirectionVector, enemyRange, layerMask);

		// 射线击中且击中对象的标签是玩家标签，则返回true，否则返回false
		if (raycastHit2D && raycastHit2D.transform.CompareTag(Settings.playerTag))
		{
			return true;
		}
		else
		{
			return false;
		}
	}
}
