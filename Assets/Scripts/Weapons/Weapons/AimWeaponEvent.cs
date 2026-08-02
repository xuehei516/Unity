using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 武器瞄准事件: 当角色瞄准武器时触发的事件
[DisallowMultipleComponent]
public class AimWeaponEvent : MonoBehaviour
{
	//OnWeaponAim 事件: 这是一个多播委托（基于 Action）。
	//其他脚本可以“订阅”这个事件（通过 +=）。这意味着当这个事件被触发时，所有订阅了它的方法都会被自动执行。
	public event Action<AimWeaponEvent, AimWeaponEventArgs> OnWeaponAim;

	/// <summary>
	/// 调用此方法触发角色瞄准武器时的事件，传入瞄准方向、瞄准角度、武器瞄准角度和武器瞄准方向向量
	/// </summary>
	/// <param name="aimDirection"></param>
	/// <param name="aimAngle"></param>
	/// <param name="weaponAimAngle"></param>
	/// <param name="weaponAimDirectionVector"></param>
	public void CallAimWeaponEvent(AimDirection aimDirection, float aimAngle, float weaponAimAngle, Vector3 weaponAimDirectionVector)
	{
		// 如果有订阅者，则触发该事件
		// 事件触发时，会传递当前对象（this）和一个包含瞄准信息的 AimWeaponEventArgs 实例给所有订阅者
		// 这就是订阅者的实参，它们可以在自己的事件处理方法中使用这些信息来执行相应的逻辑
		OnWeaponAim?.Invoke(this, new AimWeaponEventArgs()
		{
			aimDirection = aimDirection,
			aimAngle = aimAngle,
			weaponAimAngle = weaponAimAngle,
			weaponAimDirectionVector = weaponAimDirectionVector
		});
	}
}

public class AimWeaponEventArgs : EventArgs
{
	//瞄准方向
	public AimDirection aimDirection;
	//瞄准角度（鼠标光标与角色之间的角度）
	public float aimAngle;
	//武器瞄准角度（鼠标光标与武器之间的角度）
	public float weaponAimAngle;
	//武器瞄准方向向量
	public Vector3 weaponAimDirectionVector;
}
