using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon
{
	/// <summary>
	/// 武器详情
	/// </summary>
	public WeaponDetailsSO weaponDetails;
	/// <summary>
	/// 武器在武器列表中的位置，从1开始，是逻辑上的第几把武器，而不是列表索引
	/// </summary>
	public int weaponListPosition;
    /// <summary>
	/// 武器的重新装填计时器
	/// </summary>
    public float weaponReloadTimer;
	/// <summary>
	/// 武器弹夹剩余弹药
	/// </summary>
	public int weaponClipRemainingAmmo;
	/// <summary>
	/// 武器剩余总弹药
	/// </summary>
	public int weaponRemainingAmmo;
	/// <summary>
	/// 武器是否正在重新装填
	/// </summary>
	public bool isWeaponReloading;
}
