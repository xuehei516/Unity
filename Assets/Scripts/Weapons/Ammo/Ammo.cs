using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class Ammo : MonoBehaviour, IFireable
{
	[Tooltip("轨迹渲染器")]
	[SerializeField] private TrailRenderer trailRenderer;

	private float ammoRange = 0f;
	private float ammoSpeed;
	private Vector3 fireDirectionVector;
	private float fireDirectionAngle;
	private SpriteRenderer spriteRenderer;
	private AmmoDetailsSO ammoDetails;
	private float ammoChargeTimer;
	/// <summary>
	/// 是否设置了弹药材质
	/// </summary>
	private bool isAmmoMaterialSet = false;
	/// <summary>
	/// 是否覆盖弹药移动，单个子弹是否属于弹幕
	/// </summary>
	private bool overrideAmmoMovement;

	private bool hasHit = false;
	private void Awake()
	{
		spriteRenderer = GetComponent<SpriteRenderer>();
	}

	private void Update()
	{
		// 弹药如果有充能时间，时间结束后再发射
		if (ammoChargeTimer > 0f)
		{
			ammoChargeTimer -= Time.deltaTime;
			return;
		}

		// 弹药充能时间结束或者无充能时间，设置弹药材质
		if (!isAmmoMaterialSet)
		{
			SetAmmoMaterial(ammoDetails.ammoMaterial);
			isAmmoMaterialSet = true;
		}

		if (!overrideAmmoMovement)
		{
			// 计算本帧子弹应该移动的距离向量：方向 * 速度 * 每帧时间
			Vector3 distanceVector = fireDirectionVector * ammoSpeed * Time.deltaTime;

			transform.position += distanceVector;

			ammoRange -= distanceVector.magnitude;//magnitude 为向量的长度

			// 子弹到达最大射程后禁用子弹
			if (ammoRange <= 0f)
			{
				if (ammoDetails.isPlayerAmmo)
				{
					StaticEventHandler.CallMultiplierEvent(false);
				}

				DisableAmmo();
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (hasHit)
			return;

		hasHit = true;

		DealDamage(collision);

		AmmoHitEffect();

		DisableAmmo();
	}

	/// <summary>
	/// 处理弹药碰撞时的伤害逻辑
	/// </summary>
	/// <param name="collision"></param>
	private void DealDamage(Collider2D collision)
	{
		Health health = collision.GetComponent<Health>();

		if (health != null)
		{
			health.TakeDamage(ammoDetails.ammoDamage);
		}

		if (ammoDetails.isPlayerAmmo)
		{
			if ((1 << collision.gameObject.layer & Settings.enemyLayerMask) != 0)
			{ 
				StaticEventHandler.CallMultiplierEvent(true);
			}
			else
			{ 
				StaticEventHandler.CallMultiplierEvent(false); 
			}
		}
		
	}

	/// <summary>
	/// 弹药命中特效
	/// </summary>
	private void AmmoHitEffect()
	{
		if (ammoDetails.ammoHitEffectSO != null && ammoDetails.ammoHitEffectSO.AmmoHitEffectPrefab != null)
		{
			AmmoHitEffect ammoHitEffect = (AmmoHitEffect)PoolManager.Instance.ReuseComponent(ammoDetails.ammoHitEffectSO.AmmoHitEffectPrefab, transform.position, Quaternion.identity);
		
			ammoHitEffect.SetAmmoHitEffect(ammoDetails.ammoHitEffectSO);

			ammoHitEffect.gameObject.SetActive(true);
		}
	}

	/// <summary>
	/// 停用弹药（方便对象池复用，而不是直接摧毁）
	/// </summary>
	private void DisableAmmo()
	{
		gameObject.SetActive(false);
	}

	/// <summary>
	/// 设置弹药渲染使用的材质
	/// </summary>
	/// <param name="ammoMaterial"></param>
	private void SetAmmoMaterial(Material ammoMaterial)
	{
		spriteRenderer.material = ammoMaterial;
	}

	/// <summary>
	/// 获取弹药的GameObject引用，方便对象池管理
	/// </summary>
	/// <returns></returns>
	public GameObject GetGameObject()
	{
		return gameObject;
	}



	/// <summary>
	/// 初始化弹药，发射前调用，设置弹药的属性和状态
	/// </summary>
	/// <param name="ammoDetails"></param>
	/// <param name="aimAngle"></param>
	/// <param name="weaponAimAngle"></param>
	/// <param name="ammoSpeed"></param>
	/// <param name="weaponAimDirectionVector"></param>
	/// <param name="overrideAmmoMovement"></param>
	/// <exception cref="System.NotImplementedException"></exception>
	public void InitialiseAmmo(AmmoDetailsSO ammoDetails, float aimAngle, float weaponAimAngle, Vector3 weaponAimDirectionVector, bool overrideAmmoMovement = false)
	{
		#region Ammo
		this.ammoDetails = ammoDetails;

		SetFireDirection(ammoDetails, aimAngle, weaponAimAngle, weaponAimDirectionVector);

		spriteRenderer.sprite = ammoDetails.ammoSprite;

		//如果有弹药充能时间，则设置为弹药充能材质，否则设置为弹药材质
		if (ammoDetails.ammoChargeTime > 0f)
		{
			ammoChargeTimer = ammoDetails.ammoChargeTime;
			SetAmmoMaterial(ammoDetails.ammoChargeMaterial);
			isAmmoMaterialSet = false;
		}
		else
		{
			ammoChargeTimer = 0f;
			SetAmmoMaterial(ammoDetails.ammoMaterial);
			isAmmoMaterialSet = true;
		}

		ammoRange = ammoDetails.ammoRange;

		ammoSpeed = Random.Range(ammoDetails.ammoSpeedMin, ammoDetails.ammoSpeedMax);

		this.overrideAmmoMovement = overrideAmmoMovement;

		hasHit = false;

		gameObject.SetActive(true);
		#endregion

		#region Trail
		if (ammoDetails.isAmmoTrail)
		{
			trailRenderer.gameObject.SetActive(true);
			trailRenderer.enabled = true;
			trailRenderer.emitting = true;
			trailRenderer.material = ammoDetails.ammoTrailMaterial;
			trailRenderer.startWidth = ammoDetails.ammoTrailStartWidth;
			trailRenderer.endWidth = ammoDetails.ammoTrailEndWidth;
			trailRenderer.time = ammoDetails.ammoTrailTime;
		}
		else
		{
			trailRenderer.emitting = false;
			trailRenderer.gameObject.SetActive(false);
		}
		#endregion
	}

	/// <summary>
	/// 设置开火的发射方向和散布，散布加上基础角度，得到最终的发射角度
	/// </summary>
	/// <param name="ammoDetails"></param>
	/// <param name="aimAngle"></param>
	/// <param name="weaponAimAngle"></param>
	/// <param name="weaponAimDirectionVector"></param>
	private void SetFireDirection(AmmoDetailsSO ammoDetails, float aimAngle, float weaponAimAngle, Vector3 weaponAimDirectionVector)
	{
		int spreadToggle = Random.Range(0, 2) * 2 - 1; // 随机选择 -1 或 1

		// 如果 鼠标/准星 距离武器的向量长度小于设定的阈值，使用人物瞄准角度，否则使用武器瞄准角度
		if (weaponAimDirectionVector.magnitude < Settings.useAimAngleDistance)
		{
			fireDirectionAngle = aimAngle;
		}
		else
		{
			fireDirectionAngle = weaponAimAngle;
		}

		// 在基础角度上叠加随机的散布角度
		fireDirectionAngle += Random.Range(ammoDetails.ammoSpreadMin, ammoDetails.ammoSpreadMax) * spreadToggle;

		transform.eulerAngles = new Vector3(0f, 0f, fireDirectionAngle);

		fireDirectionVector = HelperUtilities.GetDirectionVectorFromAngle(fireDirectionAngle);
	}

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckNullValue(this, nameof(trailRenderer), trailRenderer);
	}
#endif
}
