using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class FireWeaponEvent : MonoBehaviour
{
	public event Action<FireWeaponEvent, FireWeaponEventArgs> OnFireWeapon;

	/// <summary>
	/// 调用开火武器事件，传入参数是否开火，是否在上一帧开火，瞄准方向，玩家瞄准角度，武器瞄准角度，武器瞄准方向向量
	/// </summary>
	/// <param name="fire"></param>
	/// <param name="firePreviousFrame"></param>
	/// <param name="aimDirection"></param>
	/// <param name="aimAngle"></param>
	/// <param name="weaponAimAngle"></param>
	/// <param name="weaponAimDirection"></param>
	public void CallFireWeaponEvent(bool fire, bool firePreviousFrame, AimDirection aimDirection, float aimAngle, float weaponAimAngle, Vector3 weaponAimDirectionVector)
	{
		OnFireWeapon?.Invoke(this, new FireWeaponEventArgs()
		{
			fire = fire,
			firePreviousFrame = firePreviousFrame,
			aimDirection = aimDirection,
			aimAngle = aimAngle,
			weaponAimAngle = weaponAimAngle,
			weaponAimDirectionVector = weaponAimDirectionVector
		});
	}
}

public class FireWeaponEventArgs :EventArgs
{
	// 是否开火
	public bool fire;
	// 是否在上一帧开火
	public bool firePreviousFrame;
    // 瞄准方向枚举
    public AimDirection aimDirection;
	// 玩家瞄准角度
	public float aimAngle;
	// 武器瞄准角度
	public float weaponAimAngle;
	// 武器瞄准方向向量
    public Vector3 weaponAimDirectionVector;
}