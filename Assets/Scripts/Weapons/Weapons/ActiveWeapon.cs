using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SetActiveWeaponEvent))]
[DisallowMultipleComponent]
public class ActiveWeapon : MonoBehaviour
{
    [Tooltip("武器精灵渲染器")]
    [SerializeField] private SpriteRenderer weaponSpriteRenderer;
    [Tooltip("武器碰撞体")]
    [SerializeField] private PolygonCollider2D weaponPolygonCollider2D;
    [Tooltip("武器发射位置")]
    [SerializeField] private Transform weaponShootPositionTransform;
    [Tooltip("武器特效位置")]
    [SerializeField] private Transform weaponEffectPositionTransform;

    private SetActiveWeaponEvent setActiveWeaponEvent;
    private Weapon currentWeapon;

	private void Awake()
	{
		setActiveWeaponEvent = GetComponent<SetActiveWeaponEvent>();
	}

	private void OnEnable()
	{
        setActiveWeaponEvent.OnSetActiveWeapon += SetActiveWeaponEvent_OnSetActiveWeapon;
	}

	private void OnDisable()
	{
		setActiveWeaponEvent.OnSetActiveWeapon -= SetActiveWeaponEvent_OnSetActiveWeapon;
	}

	private void SetActiveWeaponEvent_OnSetActiveWeapon(SetActiveWeaponEvent setActiveWeaponEvent,SetActiveWeaponEventArgs setActiveWeaponEventArgs)
	{
		SetWeapon(setActiveWeaponEventArgs.weapon);
	}

	/// <summary>
	/// 设置当前激活武器的精灵，碰撞体和发射位置
	/// </summary>
	/// <param name="weapon"></param>
	private void SetWeapon(Weapon weapon)
	{
		currentWeapon = weapon;

		weaponSpriteRenderer.sprite = currentWeapon.weaponDetails.weaponSprite;

		// 从 sprite 设置的物理形状设置多边形碰撞体
		if (weaponPolygonCollider2D != null && weaponSpriteRenderer != null && weaponSpriteRenderer.sprite != null)
		{
			List<Vector2> spritePhysicsShapePositionsList = new List<Vector2>();
			weaponSpriteRenderer.sprite.GetPhysicsShape(0, spritePhysicsShapePositionsList);

			weaponPolygonCollider2D.points = spritePhysicsShapePositionsList.ToArray();
		}

		weaponShootPositionTransform.localPosition = currentWeapon.weaponDetails.weaponShootPosition;
	}

	/// <summary>
	/// 获取当前激活武器使用的弹药详情
	/// </summary>
	/// <returns></returns>
	public AmmoDetailsSO GetCurrentAmmo()
	{
		return currentWeapon.weaponDetails.weaponCurrentAmmoSO;
	}

	/// <summary>
	/// 获取当前激活的武器
	/// </summary>
	/// <returns></returns>
	public Weapon GetCurrentWeapon()
	{
		return currentWeapon;
	}

	/// <summary>
	/// 获取当前激活武器的绝对发射位置
	/// </summary>
	/// <returns></returns>
	public Vector3 GetShootPosition()
	{
		return weaponShootPositionTransform.position;
	}

	public void RemoveCurrentWeapon()
	{
		currentWeapon = null;
	}

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckNullValue(this, nameof(weaponSpriteRenderer), weaponSpriteRenderer);
		HelperUtilities.ValidateCheckNullValue(this, nameof(weaponPolygonCollider2D), weaponPolygonCollider2D);
		HelperUtilities.ValidateCheckNullValue(this, nameof(weaponShootPositionTransform), weaponShootPositionTransform);
		HelperUtilities.ValidateCheckNullValue(this, nameof(weaponEffectPositionTransform), weaponEffectPositionTransform);
	}
#endif
}
