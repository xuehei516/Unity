using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIWeaponStatusUI : MonoBehaviour
{
    [Space(10)]
    [Header("UI引用")]

    [Tooltip("武器图标")]
    [SerializeField] private Image weaponImage;

    [Tooltip("弹药图标父级容器")]
	[SerializeField] private Transform ammoHolderTransform;

    [Tooltip("正在装弹文本")]
    [SerializeField] private TextMeshProUGUI reloadText;

    [Tooltip("剩余弹药文本")]
    [SerializeField] private TextMeshProUGUI ammoRemainingText;

    [Tooltip("武器名称文本")]
    [SerializeField] private TextMeshProUGUI weaponNameText;

    [Tooltip("装弹进度条")]
	[SerializeField] private Transform reloadBar;

    [Tooltip("装弹进度条图像")]
    [SerializeField] private Image barImage;

    private Player player;
	/// <summary>
	/// 弹药图标列表
	/// </summary>
	private List<GameObject> ammoIconList = new List<GameObject>();
	/// <summary>
    /// 管理装弹进度条的协程
    /// </summary>
	private Coroutine reloadWeaponCoroutine;
	/// <summary>
    /// 管理装弹文本闪烁的协程
    /// </summary>
	private Coroutine blinkingReloadTextCoroutine;

	private void Awake()
	{
		player = GameManager.Instance.GetPlayer();
	}

	private void OnEnable()
	{
		// 激活武器事件
		player.setActiveWeaponEvent.OnSetActiveWeapon += SetActiveWeaponEvent_OnSetActiveWeapon;

		// 武器已开火事件
		player.weaponFiredEvent.OnWeaponFired += WeaponFiredEvent_OnWeaponFired;

		// 武器装弹事件
		player.reloadWeaponEvent.OnReloadWeaponEvent += ReloadWeaponEvent_OnReloadWeapon;

		// 武器装弹完成事件
		player.weaponReloadEvent.OnWeaponReloaded += WeaponReloadedEvent_OnWeaponReloaded;
	}

	private void OnDisable()
	{
		player.setActiveWeaponEvent.OnSetActiveWeapon -= SetActiveWeaponEvent_OnSetActiveWeapon;

        player.weaponFiredEvent.OnWeaponFired -= WeaponFiredEvent_OnWeaponFired;

        player.reloadWeaponEvent.OnReloadWeaponEvent -= ReloadWeaponEvent_OnReloadWeapon;

        player.weaponReloadEvent.OnWeaponReloaded -= WeaponReloadedEvent_OnWeaponReloaded;
	}

	private void Start()
	{
		SetActiveWeapon(player.activeWeapon.GetCurrentWeapon());
	}

	/// <summary>
	/// 响应切换武器事件
	/// </summary>
	/// <param name="activeWeapon"></param>
	/// <param name="setActiveWeaponEventArgs"></param>
	private void SetActiveWeaponEvent_OnSetActiveWeapon(SetActiveWeaponEvent activeWeapon,SetActiveWeaponEventArgs setActiveWeaponEventArgs)
	{
		SetActiveWeapon(setActiveWeaponEventArgs.weapon);
	}

	/// <summary>
	/// 响应切换武器事件调用函数，全面刷新所有 UI 元素
	/// </summary>
	/// <param name="activeWeapon"></param>
	/// <param name="setActiveWeaponEventArgs"></param>
	private void SetActiveWeapon(Weapon weapon)
	{
		UpdateActiveWeaponImage(weapon);
		UpdateActiveWeaponName(weapon);
		UpdateAmmoText(weapon);
		UpdateAmmoLoadedIcons(weapon);

		if(weapon.isWeaponReloading)
		{
			UpdateWeaponReloadBar(weapon);
		}
		else
		{
			ResetWeaponReloadBar();
		}

		UpdateReloadText(weapon);
	}

	/// <summary>
	/// 响应武器已开火事件
	/// </summary>
	/// <param name="weaponFiredEvent"></param>
	/// <param name="weaponFiredEventArgs"></param>
	private void WeaponFiredEvent_OnWeaponFired(WeaponFiredEvent weaponFiredEvent, WeaponFiredEventArgs weaponFiredEventArgs)
	{
		WeaponFired(weaponFiredEventArgs.weapon);
	}

	/// <summary>
	/// 响应武器已开火事件调用函数，仅刷新弹药文本、子弹图标，并检查是否需要显示“装弹提示”
	/// </summary>
	/// <param name="weaponFiredEvent"></param>
	/// <param name="weaponFiredEventArgs"></param>
	private void WeaponFired(Weapon weapon)
	{
		UpdateAmmoText(weapon);
		UpdateAmmoLoadedIcons(weapon);
		UpdateReloadText(weapon);
	}

	/// <summary>
	/// 响应开始换弹事件，启动装弹进度条的动画
	/// </summary>
	/// <param name="reloadWeaponEvent"></param>
	/// <param name="reloadWeaponEventArgs"></param>
	private void ReloadWeaponEvent_OnReloadWeapon(ReloadWeaponEvent reloadWeaponEvent, ReloadWeaponEventArgs reloadWeaponEventArgs)
	{
		UpdateWeaponReloadBar(reloadWeaponEventArgs.weapon);
	}

	/// <summary>
	/// 响应换弹完成事件
	/// </summary>
	/// <param name="weaponReloadEvent"></param>
	/// <param name="weaponReloadEventArgs"></param>
	private void WeaponReloadedEvent_OnWeaponReloaded(WeaponReloadedEvent weaponReloadEvent, WeaponReloadEventArgs weaponReloadEventArgs)
	{
		WeaponReloaded(weaponReloadEventArgs.weapon);
	}

	/// <summary>
	/// 响应换弹完成事件调用函数，重置进度条，刷新装弹后的弹药 UI
	/// </summary>
	/// <param name="weaponReloadEvent"></param>
	/// <param name="weaponReloadEventArgs"></param>
	private void WeaponReloaded(Weapon weapon)
	{
		if (player.activeWeapon.GetCurrentWeapon() == weapon)
		{
			UpdateReloadText(weapon);
			UpdateAmmoText(weapon);
			UpdateAmmoLoadedIcons(weapon);
			ResetWeaponReloadBar();
		}
	}

	/// <summary>
	/// 更新武器的 Sprite 图标
	/// </summary>
	/// <param name="weapon"></param>
	private void UpdateActiveWeaponImage(Weapon weapon)
	{
		weaponImage.sprite = weapon.weaponDetails.weaponSprite;
	}

	/// <summary>
	/// 显示武器在背包中的编号和名称
	/// </summary>
	/// <param name="weapon"></param>
	private void UpdateActiveWeaponName(Weapon weapon)
	{
		weaponNameText.text = $"({weapon.weaponListPosition}) {weapon.weaponDetails.weaponName.ToUpper()}";
	}

	/// <summary>
	/// 判断对应武器是否无限弹药,根据情况显示剩余弹药数量或“随便打”
	/// </summary>
	/// <param name="weapon"></param>
	private void UpdateAmmoText(Weapon weapon)
	{
		if (weapon.weaponDetails.hasInfiniteAmmo)
		{
			ammoRemainingText.text = "INFINITE AMMO";
		}
		else
		{
			ammoRemainingText.text = $"{weapon.weaponRemainingAmmo.ToString()} / {weapon.weaponDetails.weaponAmmoCapacity}";
		}
	}

	/// <summary>
	/// 管理弹匣内子弹图标显示
	/// </summary>
	/// <param name="weapon"></param>
	private void UpdateAmmoLoadedIcons(Weapon weapon)
	{
		ClearAmmoLoadedIcons();

		for (int i = 0; i < weapon.weaponClipRemainingAmmo; i++)
		{
			GameObject ammoIcon = Instantiate(GameResources.Instance.ammoIconPrefab, ammoHolderTransform);

			ammoIcon.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, Settings.uiAmmoIconSpacing * i);

			ammoIconList.Add(ammoIcon);
		}
	}

	/// <summary>
	/// 清除所有弹药图标
	/// </summary>
	private void ClearAmmoLoadedIcons()
	{
		foreach (GameObject ammoIcon in ammoIconList)
		{
			Destroy(ammoIcon);
		}
		ammoIconList.Clear();
	}

	/// <summary>
	/// 更新装弹进度条和装弹提示文本，若武器无限弹药则不显示进度条
	/// </summary>
	/// <param name="weapon"></param>
	private void UpdateWeaponReloadBar(Weapon weapon)
	{
		if (weapon.weaponDetails.hasInfiniteClipCapacity)
			return;

		UpdateReloadText(weapon);
		StopReloadWeaponCoroutine();

		reloadWeaponCoroutine = StartCoroutine(UpdateWeaponReloadBarCoroutine(weapon));
	}

	/// <summary>
	/// 装弹进度条协程，根据武器的装弹时间和当前装弹计时器，动态更新进度条的填充比例
	/// </summary>
	/// <param name="weapon"></param>
	/// <returns></returns>
	private IEnumerator UpdateWeaponReloadBarCoroutine(Weapon weapon)
	{
		// 如果武器弹夹已满，则不需要显示装弹进度条
		if (weapon.weaponClipRemainingAmmo == weapon.weaponDetails.weaponClipAmmoCapacity)
			yield break;

		barImage.color = Color.red;

		while(weapon.isWeaponReloading)
		{
			float barfill = weapon.weaponReloadTimer / weapon.weaponDetails.weaponReloadTime;

			reloadBar.transform.localScale = new Vector3(barfill, 1f, 1f);

			yield return null;
		}
	}

	/// <summary>
	/// 装弹完成或切换武器时，停止拉伸动画，将进度条恢复填满并变回绿色
	/// </summary>
	private void ResetWeaponReloadBar()
	{
		StopReloadWeaponCoroutine();

		barImage.color = Color.green;

		reloadBar.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	/// <summary>
	/// 停止装弹进度条协程
	/// </summary>
	private void StopReloadWeaponCoroutine()
	{
		if (reloadWeaponCoroutine != null)
		{
			StopCoroutine(reloadWeaponCoroutine);
		}
	}

	/// <summary>
	/// 更新装弹提示文本，若武器无限弹药则不显示提示文本
	/// </summary>
	/// <param name="weapon"></param>
	private void UpdateReloadText(Weapon weapon)
	{
		if(!weapon.weaponDetails.hasInfiniteAmmo && weapon.weaponRemainingAmmo <= 0 &&
			weapon.weaponClipRemainingAmmo <= 0)
		{
			// 彻底没子弹：显示红色常亮文本 "NO AMMO"
			StopBlinkingReloadTextCoroutine();
			reloadText.color = Color.red;
			reloadText.text = "NO AMMO";
		}
		// 武器弹夹不是无限容量，且弹夹内剩余子弹为 0 或者武器正在装弹，则显示“正在换弹”文本并闪烁
		else if((!weapon.weaponDetails.hasInfiniteClipCapacity) &&
			(weapon.weaponClipRemainingAmmo <= 0 || weapon.isWeaponReloading))
		{
			reloadText.color = Color.red;

			StopBlinkingReloadTextCoroutine();

			blinkingReloadTextCoroutine = StartCoroutine(StartBlinkingReloadTextCoroutine());
		}
		else
		{
			StopBlinkingReloadText();
		}
	}

	/// <summary>
	/// 闪烁“正在换弹”文本的协程
	/// </summary>
	/// <returns></returns>
	private IEnumerator StartBlinkingReloadTextCoroutine()
	{
		while(true)
		{
			reloadText.text = "RELOAD";
			yield return new WaitForSeconds(0.3f);
			reloadText.text = "";
			yield return new WaitForSeconds(0.3f);
		}
	}

	/// <summary>
	/// 停止闪烁“正在换弹”文本
	/// </summary>
	private void StopBlinkingReloadText()
	{
		StopBlinkingReloadTextCoroutine();

		reloadText.text = "";
	}

	/// <summary>
	/// 停止闪烁“正在换弹”文本的协程
	/// </summary>
	private void StopBlinkingReloadTextCoroutine()
	{
		if (blinkingReloadTextCoroutine != null)
		{
			StopCoroutine(blinkingReloadTextCoroutine);
		}
	}

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckNullValue(this, nameof(weaponImage), weaponImage);
		HelperUtilities.ValidateCheckNullValue(this, nameof(ammoHolderTransform), ammoHolderTransform);
		HelperUtilities.ValidateCheckNullValue(this, nameof(reloadText), reloadText);
		HelperUtilities.ValidateCheckNullValue(this, nameof(ammoRemainingText), ammoRemainingText);
		HelperUtilities.ValidateCheckNullValue(this, nameof(reloadBar), reloadBar);
		HelperUtilities.ValidateCheckNullValue(this, nameof(weaponNameText), weaponNameText);
		HelperUtilities.ValidateCheckNullValue(this, nameof(reloadBar), reloadBar);
		HelperUtilities.ValidateCheckNullValue(this, nameof(barImage), barImage);
	}
#endif
}
