using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoPattern: MonoBehaviour, IFireable
{
    [Tooltip("弹药发射模式")]
    [SerializeField] private Ammo[] ammoArray;

    private float ammoRange;
    private float ammoSpeed;
    private Vector3 fireDirectionVector;
    private float fireDirectionAngle;
    private AmmoDetailsSO ammoDetailsSO;
    private float ammoChargeTimer;

    public GameObject GetGameObject()
    {
        return gameObject;
    }

    public void InitialiseAmmo(AmmoDetailsSO ammoDetails, float aimAngle, float weaponAimAngle,
		 Vector3 weaponAimDirectionVector, bool overrideAmmoMovement)
    {
        ammoDetailsSO = ammoDetails;
        ammoRange = ammoDetailsSO.ammoRange;

        ammoSpeed = Random.Range(ammoDetailsSO.ammoSpeedMin, ammoDetailsSO.ammoSpeedMax);

		SetFireDirection(ammoDetails, aimAngle, weaponAimAngle, weaponAimDirectionVector);

        foreach(Ammo ammo in ammoArray)
        {
            ammo.InitialiseAmmo(ammoDetails, aimAngle, weaponAimAngle, weaponAimDirectionVector, true);
		}

        if (ammoDetailsSO.ammoChargeTime > 0f)
        {
            ammoChargeTimer = ammoDetailsSO.ammoChargeTime;
        }
        else
        {
            ammoChargeTimer = 0f;
        }

		gameObject.SetActive(true);
	}

	private void Update()
	{
		if (ammoChargeTimer > 0f)
        {
            ammoChargeTimer -= Time.deltaTime;
            return;
        }

		// 计算本帧子弹应该移动的距离向量：方向 * 速度 * 每帧时间
		Vector3 distanceVector = fireDirectionVector * ammoSpeed * Time.deltaTime;

        transform.position += distanceVector;

		// 计算本帧子弹旋转角度：旋转速度 * 每帧时间
		transform.Rotate(new Vector3(0f, 0f, ammoDetailsSO.ammoRotationSpeed * Time.deltaTime));
	
        ammoRange -= distanceVector.magnitude;//magnitude 为向量的长度

        if (ammoRange < 0f)
        {
            DisableAmmo();
		}
	}

    private void DisableAmmo()
    {
		gameObject.SetActive(false);
	}

    private void SetFireDirection(AmmoDetailsSO ammoDetailsSO, float aimAngle, float weaponAimAngle, Vector3 weaponAimDirectionVector)
    {
        int spreadToggle = Random.Range(0,2) * 2 - 1; // 随机选择 -1 或 1

		// 如果 鼠标/准星 距离武器的向量长度小于设定的阈值，使用人物瞄准角度，否则使用武器瞄准角度
		if (weaponAimDirectionVector.magnitude < Settings.useAimAngleDistance)
		{
			fireDirectionAngle = aimAngle;
		}
		else
		{
			fireDirectionAngle = weaponAimAngle;
		}

        fireDirectionAngle += Random.Range(ammoDetailsSO.ammoSpreadMin, ammoDetailsSO.ammoSpreadMax) * spreadToggle;
	
        //transform.eulerAngles = new Vector3(0f, 0f, fireDirectionAngle);

        fireDirectionVector = HelperUtilities.GetDirectionVectorFromAngle(fireDirectionAngle);
	}
}
