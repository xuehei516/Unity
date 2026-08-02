using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class ReloadWeaponEvent : MonoBehaviour
{
    public event Action<ReloadWeaponEvent, ReloadWeaponEventArgs> OnReloadWeaponEvent;

	/// <summary>
    /// 调用装弹事件，传入要装弹的武器和装弹的百分比
    /// </summary>
    /// <param name="weapon"></param>
    /// <param name="topUpAmmoPercent"></param>
	public void CallReloadWeaponEvent(Weapon weapon, int topUpAmmoPercent)
    {
        OnReloadWeaponEvent?.Invoke(this, new ReloadWeaponEventArgs()
        {
            weapon = weapon,
            topUpAmmoPercent = topUpAmmoPercent
		});
	}
}

public class ReloadWeaponEventArgs : EventArgs
{
    // 要装弹的武器
    public Weapon weapon;
	// 添加弹药的百分比
	public int topUpAmmoPercent;
}
