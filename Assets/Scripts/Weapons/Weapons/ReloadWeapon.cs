using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ReloadWeaponEvent))]
[RequireComponent(typeof(WeaponReloadedEvent))]
[RequireComponent(typeof(SetActiveWeaponEvent))]
[DisallowMultipleComponent]

public class ReloadWeapon : MonoBehaviour
{
    private ReloadWeaponEvent reloadWeaponEvent;
    private WeaponReloadedEvent weaponReloadEvent;
    private SetActiveWeaponEvent setActiveWeaponEvent;
	/// <summary>
	/// 当前换弹协程
	/// </summary>
	private Coroutine reloadWeaponCoroutine;
	/// <summary>
	/// 记录当前正在执行换弹协程的武器
	/// </summary>
	private Weapon currentReloadingWeapon;
	/// <summary>
	/// 用于存储被打断换弹等待恢复的武器队列
	/// </summary>
	private Queue<Weapon> interruptedWeaponQueue = new Queue<Weapon>();

	private void Awake()
	{
		reloadWeaponEvent = GetComponent<ReloadWeaponEvent>();
		weaponReloadEvent = GetComponent<WeaponReloadedEvent>();
		setActiveWeaponEvent = GetComponent<SetActiveWeaponEvent>();
	}

	private void OnEnable()
	{
		reloadWeaponEvent.OnReloadWeaponEvent += ReloadWeaponEvent_OnReloadWeapon;

		setActiveWeaponEvent.OnSetActiveWeapon += SetActiveWeaponEvent_OnSetActiveWeapon;
	}

	private void OnDisable()
	{
		reloadWeaponEvent.OnReloadWeaponEvent -= ReloadWeaponEvent_OnReloadWeapon;

		setActiveWeaponEvent.OnSetActiveWeapon -= SetActiveWeaponEvent_OnSetActiveWeapon;
	}

	private void ReloadWeaponEvent_OnReloadWeapon(ReloadWeaponEvent weaponReloadEvent, ReloadWeaponEventArgs weaponReloadEventArgs)
	{
		StartReloadWeapon(weaponReloadEventArgs);
	}

	/// <summary>
	/// 开始换弹
	/// </summary>
	/// <param name="reloadWeaponEventArgs"></param>
	private void StartReloadWeapon(ReloadWeaponEventArgs reloadWeaponEventArgs)
	{
		// 如果协程对象不为空，则强制停止
		if (reloadWeaponCoroutine != null)
		{
			StopCoroutine(reloadWeaponCoroutine);

			// 需要换弹的武器和当前正在换弹的武器不一样，才将当前正在换弹的武器加入到被打断换弹等待恢复的武器列表中
			if (currentReloadingWeapon != null && currentReloadingWeapon != reloadWeaponEventArgs.weapon)
			{
				if (!interruptedWeaponQueue.Contains(currentReloadingWeapon))
				{
					interruptedWeaponQueue.Enqueue(currentReloadingWeapon);
				}
			}
		}

		currentReloadingWeapon = reloadWeaponEventArgs.weapon;
		reloadWeaponCoroutine = StartCoroutine(ReloadWeaponRoutine(reloadWeaponEventArgs.weapon, reloadWeaponEventArgs.topUpAmmoPercent));
	}

	private void SetActiveWeaponEvent_OnSetActiveWeapon(SetActiveWeaponEvent setActiveWeaponEvent, SetActiveWeaponEventArgs setActiveWeaponEventArgs)
	{
		// 当切出来的那把枪被打断换弹时，才继续换弹
		if (setActiveWeaponEventArgs.weapon.isWeaponReloading)
		{
			if (reloadWeaponCoroutine != null)
			{
				StopCoroutine(reloadWeaponCoroutine);

				if (currentReloadingWeapon != null && currentReloadingWeapon != setActiveWeaponEventArgs.weapon)
				{
					if (!interruptedWeaponQueue.Contains(currentReloadingWeapon))
					{
						interruptedWeaponQueue.Enqueue(currentReloadingWeapon);
					}
				}
			}

			currentReloadingWeapon = setActiveWeaponEventArgs.weapon;
			reloadWeaponCoroutine = StartCoroutine(ReloadWeaponRoutine(setActiveWeaponEventArgs.weapon, 0));
		}
	}

	private IEnumerator ReloadWeaponRoutine(Weapon weapon, int topUpAmmoPercent)
	{
		// 武器换弹音效不为空时，播放武器换弹音效
		if (weapon.weaponDetails.weaponReloadingSoundEffect != null)
		{
			SoundEffectManager.Instance.PlaySoundEffect(weapon.weaponDetails.weaponReloadingSoundEffect);
		}

		// 表示武器正在换弹
		weapon.isWeaponReloading = true;

		//循环检测换回计时器，如果时间没达到武器设定的换弹时间，则一直暂停并等待下一帧
		while (weapon.weaponReloadTimer < weapon.weaponDetails.weaponReloadTime)
		{
			weapon.weaponReloadTimer += Time.deltaTime;
			yield return null;
		}

		// --- 以下是读条完毕后的弹药结算逻辑 ---
		// 1.补充总弹药数量
		if (topUpAmmoPercent != 0)// 如果topUpAmmoPercent不为0，则表示需要补充弹药
		{
			// 计算需要补充的弹药数量，按百分比计算（浮点数四舍五入取整）
			int ammoIncrease = Mathf.RoundToInt(weapon.weaponDetails.weaponAmmoCapacity * (topUpAmmoPercent / 100f));

			// 计算补充后的总弹药数量
			int totalAmmo = weapon.weaponRemainingAmmo + ammoIncrease;

			// 保证总弹药数量不超过武器的最大弹药容量
			if (totalAmmo > weapon.weaponDetails.weaponAmmoCapacity)
			{
				weapon.weaponRemainingAmmo = weapon.weaponDetails.weaponAmmoCapacity;
			}
			else
			{
				weapon.weaponRemainingAmmo = totalAmmo;
			}
		}

		// 2.补充弹夹剩余弹药数量
		// 如果武器有无限弹药，则直接将弹夹剩余弹药设置为弹夹容量
		if (weapon.weaponDetails.hasInfiniteAmmo)
		{
			weapon.weaponClipRemainingAmmo = weapon.weaponDetails.weaponClipAmmoCapacity;
		}
		// 如果武器剩余总弹药大于等于弹夹容量，则将弹夹剩余弹药设置为弹夹容量
		else if(weapon.weaponRemainingAmmo >= weapon.weaponDetails.weaponClipAmmoCapacity)
		{
			weapon.weaponClipRemainingAmmo = weapon.weaponDetails.weaponClipAmmoCapacity;
		}
		// 如果武器剩余总弹药小于弹夹容量，则将弹夹剩余弹药设置为剩余总弹药
		else
		{
			weapon.weaponClipRemainingAmmo = weapon.weaponRemainingAmmo;
		}

		//重置换弹计时器和换弹状态
		weapon.weaponReloadTimer = 0f;

		weapon.isWeaponReloading = false;

		// 触发换弹完成事件
		weaponReloadEvent.CallWeaponReloadEvent(weapon);

		if(interruptedWeaponQueue.Count > 0)
		{
			currentReloadingWeapon = interruptedWeaponQueue.Dequeue();

			reloadWeaponCoroutine = StartCoroutine(ReloadWeaponRoutine(currentReloadingWeapon, 0));
		}
	}
}
