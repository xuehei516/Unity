using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IFireable
{
	/// <summary>
	/// 弹药初始化方法，传入参数弹药详情，瞄准角度，武器瞄准角度，弹药速度，武器瞄准方向向量，以及是否覆盖弹药移动
	/// </summary>
	/// <param name="ammoDetails"></param>
	/// <param name="aimAngle"></param>
	/// <param name="weaponAimAngle"></param>
	/// <param name="ammoSpeed"></param>
	/// <param name="weaponAimDirectionVector"></param>
	/// <param name="overrideAmmoMovement"></param>
	void InitialiseAmmo(AmmoDetailsSO ammoDetails, float aimAngle, float weaponAimAngle, 
         Vector3 weaponAimDirectionVector, bool overrideAmmoMovement = false);

    GameObject GetGameObject();
}
