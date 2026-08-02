using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ActiveWeapon))]
[RequireComponent(typeof(WeaponFiredEvent))]
[RequireComponent(typeof(FireWeaponEvent))]
[RequireComponent (typeof(ReloadWeaponEvent))]
[DisallowMultipleComponent]
public class FireWeapon : MonoBehaviour
{
	/// <summary>
	/// 开火冷却计时器
	/// </summary>
	private float fireRateCooldownTimer = 0f;
	/// <summary>
	/// 开火预充能计时器
	/// </summary>
	private float firePreChargeTimer = 0f;

	private ActiveWeapon activeWeapon;
	private WeaponFiredEvent weaponFiredEvent;
	private FireWeaponEvent fireWeaponEvent;
	private ReloadWeaponEvent reloadWeaponEvent;
	private void Awake()
	{
		activeWeapon = GetComponent<ActiveWeapon>();
		weaponFiredEvent = GetComponent<WeaponFiredEvent>();
		fireWeaponEvent = GetComponent<FireWeaponEvent>();
		reloadWeaponEvent = GetComponent<ReloadWeaponEvent>();
	}

	private void OnEnable()
	{
		fireWeaponEvent.OnFireWeapon += FireWeaponEvent_OnFireWeapon;
	}

	private void OnDisable()
	{
		fireWeaponEvent.OnFireWeapon -= FireWeaponEvent_OnFireWeapon;
	}

	private void Update()
	{
		if (fireRateCooldownTimer > 0f) 
		{
			fireRateCooldownTimer -= Time.deltaTime;
		}
	}

	private void FireWeaponEvent_OnFireWeapon(FireWeaponEvent fireWeaponEvent, FireWeaponEventArgs fireWeaponEventArgs)
	{
		WeaponFire(fireWeaponEventArgs);
	}

	private void WeaponFire(FireWeaponEventArgs fireWeaponEventArgs)
	{
		WeaponPreCharge(fireWeaponEventArgs);

		if (fireWeaponEventArgs.fire)
		{
			if(IsWeaponReadyToFire())
			{
				FireAmmo(fireWeaponEventArgs.aimAngle, fireWeaponEventArgs.weaponAimAngle, fireWeaponEventArgs.weaponAimDirectionVector);

				ResetCoolDownTimer();

				ResetPreChargeTimer();
			}
		}
	}

	/// <summary>
	/// 武器开火预充能处理，如果上一帧开火，则减少预充能计时器，否则重置预充能计时器
	/// </summary>
	/// <param name="fireWeaponEventArgs"></param>
	private void WeaponPreCharge(FireWeaponEventArgs fireWeaponEventArgs)
	{
		if (fireWeaponEventArgs.firePreviousFrame)
		{
			firePreChargeTimer -= Time.deltaTime;
		}
		else
		{
			ResetPreChargeTimer();
		}
	}

	/// <summary>
	/// 判断武器是否可以开火
	/// </summary>
	/// <returns></returns>
	private bool IsWeaponReadyToFire()
	{
		// 检查当前武器是否还有弹药，如果没有弹药并且武器没有无限弹药，则返回 false
		if (activeWeapon.GetCurrentWeapon().weaponRemainingAmmo <= 0 && !activeWeapon.GetCurrentWeapon().weaponDetails.hasInfiniteAmmo)
			return false;

		// 检查当前武器是否正在装弹，如果正在装弹，则返回 false
		if (activeWeapon.GetCurrentWeapon().isWeaponReloading)
			return false;

		// 检查武器开火速率，若距离上一次开火时间未达到开火间隔，则返回 false
		if (fireRateCooldownTimer > 0f)
			return false;

		// 检查武器开火预充能时间，若充能时间未达到开火预充能时间，则返回 false
		if (firePreChargeTimer > 0f)
			return false;

		// 不是无限弹夹容量的武器，且弹夹剩余子弹为 0，则返回 false
		if (activeWeapon.GetCurrentWeapon().weaponClipRemainingAmmo <= 0 && !activeWeapon.GetCurrentWeapon().weaponDetails.hasInfiniteClipCapacity)
		{
			reloadWeaponEvent.CallReloadWeaponEvent(activeWeapon.GetCurrentWeapon(), 0);

			return false; 
		}

		return true;
	}

	/// <summary>
	/// 实际发射子弹
	/// </summary>
	/// <param name="aimAngle"></param>
	/// <param name="weaponAimAngle"></param>
	/// <param name="weaponAimDirectionVector"></param>
	private void FireAmmo(float aimAngle, float weaponAimAngle, Vector3 weaponAimDirectionVector)
	{
		AmmoDetailsSO currentAmmo = activeWeapon.GetCurrentAmmo();

		if(currentAmmo != null)
		{
			StartCoroutine(FireAmmoRoutine(currentAmmo, aimAngle, weaponAimAngle, weaponAimDirectionVector));
		}
	}

	private IEnumerator FireAmmoRoutine(AmmoDetailsSO currentAmmo, float aimAngle, float weaponAimAngle, Vector3 weaponAimDirectionVector)
	{
		// 生成的当前弹药数量
		int ammoCounter = 0;

		// 随机生成每次开火生成的弹药数量
		int ammoPerShot = Random.Range(currentAmmo.ammoSpawnAmountMin, currentAmmo.ammoSpawnAmountMax + 1);

		// 随机生成每次开火生成的弹药间隔时间
		float ammoSpawnInterval;

		if (ammoPerShot > 1)
		{
			ammoSpawnInterval = Random.Range(currentAmmo.ammoSpawnIntervalMin, currentAmmo.ammoSpawnIntervalMax);
		}
		else
		{
			ammoSpawnInterval = 0f;
		}

		// 当 ammoCounter 小于 ammoPerShot 时，循环生成弹药，每次生成后等待 ammoSpawnInterval 秒
		while (ammoCounter < ammoPerShot)
		{
			ammoCounter++;

			// 随机选择一个弹药预制体
			GameObject ammoPrefab = currentAmmo.ammoPrefabArray[Random.Range(0, currentAmmo.ammoPrefabArray.Length)];

			IFireable ammo = (IFireable)PoolManager.Instance.ReuseComponent(ammoPrefab, activeWeapon.GetShootPosition(), Quaternion.identity);
			ammo.InitialiseAmmo(currentAmmo, aimAngle, weaponAimAngle, weaponAimDirectionVector);

			// 调用武器发射特效
			WeaponShootEffect(aimAngle);

			yield return new WaitForSeconds(ammoSpawnInterval);
		}

		// 如果武器弹夹不是无限容量，则减少弹夹剩余弹药数量
		if (!activeWeapon.GetCurrentWeapon().weaponDetails.hasInfiniteClipCapacity)
		{
			activeWeapon.GetCurrentWeapon().weaponClipRemainingAmmo--;
		}
		// 如果武器弹药不是无限数量，则减少武器剩余总弹药数量
		if (!activeWeapon.GetCurrentWeapon().weaponDetails.hasInfiniteAmmo)
		{
			activeWeapon.GetCurrentWeapon().weaponRemainingAmmo--;
		}

		// 调用武器已开火事件，传入当前武器的引用
		weaponFiredEvent.CallWeaponFiredEvent(activeWeapon.GetCurrentWeapon());

		WeaponSoundEffect();

		Weapon currentWeapon = activeWeapon.GetCurrentWeapon();
		// 如果武器弹夹剩余弹药为 0 且武器没有无限弹夹容量，则调用装弹事件
		if (currentWeapon.weaponClipRemainingAmmo <= 0 && !currentWeapon.weaponDetails.hasInfiniteClipCapacity
			&& (currentWeapon.weaponRemainingAmmo > 0 || currentWeapon.weaponDetails.hasInfiniteAmmo))
		{
			reloadWeaponEvent.CallReloadWeaponEvent(currentWeapon, 0);
		}
	}

	/// <summary>
	/// 武器开火音效不为空时，播放武器开火音效
	/// </summary>
	private void WeaponSoundEffect()
	{
		if (activeWeapon.GetCurrentWeapon().weaponDetails.weaponFiringSoundEffect !=null)
		{
			SoundEffectManager.Instance.PlaySoundEffect(activeWeapon.GetCurrentWeapon().weaponDetails.weaponFiringSoundEffect);
		}
	}

	/// <summary>
	/// 武器发射特效
	/// </summary>
	/// <param name="aimAngle"></param>
	private void WeaponShootEffect(float aimAngle)
	{
		if(activeWeapon.GetCurrentWeapon().weaponDetails.WeaponShootEffect != null &&
			activeWeapon.GetCurrentWeapon().weaponDetails.WeaponShootEffect.weaponShootEffectPrefab != null)
		{
			WeaponShootEffect weaponShootEffect = (WeaponShootEffect)PoolManager.Instance.ReuseComponent
				(activeWeapon.GetCurrentWeapon().weaponDetails.WeaponShootEffect.weaponShootEffectPrefab, activeWeapon.GetShootPosition(), Quaternion.identity);
			
			weaponShootEffect.SetWeaponShootEffect(activeWeapon.GetCurrentWeapon().weaponDetails.WeaponShootEffect, aimAngle);

			weaponShootEffect.gameObject.SetActive(true);
		}
	}

	/// <summary>
	/// 重置开火冷却计时器为当前武器的开火速率（射速）
	/// </summary>
	private void ResetCoolDownTimer()
	{
		fireRateCooldownTimer = activeWeapon.GetCurrentWeapon().weaponDetails.weaponFireRate;
	}

	/// <summary>
	/// 重置开火预充能计时器为当前武器的开火预充能时间
	/// </summary>
	private void ResetPreChargeTimer()
	{
		firePreChargeTimer = activeWeapon.GetCurrentWeapon().weaponDetails.weaponPrechargeTime;
	}
}
