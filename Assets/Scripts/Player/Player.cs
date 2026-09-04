using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

#region 需要的组件
[RequireComponent(typeof(SortingGroup))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Idle))]
[RequireComponent(typeof(IdleEvent))]
[RequireComponent(typeof(AimWeapon))]
[RequireComponent(typeof(AimWeaponEvent))]
[RequireComponent(typeof(PlayerControl))]
[RequireComponent(typeof(AnimatePlayer))]
[RequireComponent(typeof(MovementByVelocity))]
[RequireComponent(typeof(MovementByVelocityEvent))]
[RequireComponent(typeof(MovementToPosition))]
[RequireComponent(typeof(MovementToPositionEvent))]
[RequireComponent(typeof(SetActiveWeaponEvent))]
[RequireComponent(typeof(ActiveWeapon))]
[RequireComponent(typeof(FireWeaponEvent))]
[RequireComponent(typeof(WeaponFiredEvent))]
[RequireComponent(typeof(FireWeapon))]
[RequireComponent(typeof(ReloadWeaponEvent))]
[RequireComponent(typeof(WeaponReloadedEvent))]
[RequireComponent(typeof(ReloadWeapon))]
[RequireComponent(typeof(HealthEvent))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(DestroyedEvent))]
[RequireComponent(typeof(Destroyed))]
[RequireComponent(typeof(DealContactDamage))]
[RequireComponent(typeof(ReceiveContactDamage))]
[DisallowMultipleComponent]
#endregion
public class Player : MonoBehaviour
{

	[HideInInspector] public PlayerDetailsSO playerDetails;
	[HideInInspector] public Health health;
	[HideInInspector] public SpriteRenderer[] spriteRenderersArray;
	[HideInInspector] public Animator animator;
	[HideInInspector] public PlayerControl playerControl;
	/// <summary>
	/// 玩家当前拥有的武器列表
	/// </summary>
	public List<Weapon> weaponList = new List<Weapon>();

	[HideInInspector] public IdleEvent idleEvent;
	[HideInInspector] public AimWeaponEvent aimWeaponEvent;
	[HideInInspector] public MovementByVelocityEvent movementByVelocityEvent;
	[HideInInspector] public MovementToPositionEvent movementToPositionEvent;
	[HideInInspector] public SetActiveWeaponEvent setActiveWeaponEvent;
	[HideInInspector] public ActiveWeapon activeWeapon;
	[HideInInspector] public FireWeaponEvent fireWeaponEvent;
	[HideInInspector] public WeaponFiredEvent weaponFiredEvent;
	[HideInInspector] public ReloadWeaponEvent reloadWeaponEvent;
	[HideInInspector] public WeaponReloadedEvent weaponReloadEvent;
	[HideInInspector] public HealthEvent healthEvent;
	[HideInInspector] public DestroyedEvent destroyedEvent;

	[HideInInspector] public FlashEffect flashEffect;

	private void Awake()
	{
		health = GetComponent<Health>();
		spriteRenderersArray = GetComponentsInChildren<SpriteRenderer>();
		animator = GetComponent<Animator>();
		playerControl = GetComponent<PlayerControl>();

		idleEvent = GetComponent<IdleEvent>();
		aimWeaponEvent = GetComponent<AimWeaponEvent>();
		movementByVelocityEvent = GetComponent<MovementByVelocityEvent>();
		movementToPositionEvent = GetComponent<MovementToPositionEvent>();
		setActiveWeaponEvent = GetComponent<SetActiveWeaponEvent>();
		activeWeapon = GetComponent<ActiveWeapon>();
		fireWeaponEvent = GetComponent<FireWeaponEvent>();
		weaponFiredEvent = GetComponent<WeaponFiredEvent>();
		reloadWeaponEvent = GetComponent<ReloadWeaponEvent>();
		weaponReloadEvent = GetComponent<WeaponReloadedEvent>();
		healthEvent = GetComponent<HealthEvent>();
		destroyedEvent = GetComponent<DestroyedEvent>();

		flashEffect = GetComponent<FlashEffect>();
	}

	private void OnEnable()
	{
		healthEvent.OnHealthChanged += HealthEvent_OnHealthChanged;
	}

	private void OnDisable()
	{
		healthEvent.OnHealthChanged -= HealthEvent_OnHealthChanged;
	}

	private void HealthEvent_OnHealthChanged(HealthEvent healthEvent, HealthEventArgs healthEventArgs)
	{
		if (healthEventArgs.damageAmount > 0)
			StartCoroutine(PostFlashAfterHitCoroutine());

		if (healthEventArgs.healthAmount <= 0)
		{
			destroyedEvent.CallDestroyedEvent(true, 0);
		}
	}

	private IEnumerator PostFlashAfterHitCoroutine()
	{
		health.isDamageable = false;

		yield return flashEffect.FlashRoutine(playerDetails.immuneShader, Color.white, playerDetails.immuneAfterHitTime, spriteRenderersArray, spriteRenderersArray[0].material);
		
		health.isDamageable = true;
	}

	/// <summary>
	/// 负责接收外部数据并设置玩家的属性，玩家的生命值
	/// </summary>
	/// <param name="playerDetailsSO"></param>
	public void Initialize(PlayerDetailsSO playerDetailsSO)
	{
		this.playerDetails = playerDetailsSO;

		CreatePlayerStartingWeapons();

		SetPlayerHealth();
	}

	/// <summary>
	/// 创建玩家的初始武器
	/// </summary>
	private void CreatePlayerStartingWeapons()
	{
		weaponList.Clear();

		foreach (WeaponDetailsSO weaponDetails in playerDetails.startingWeaponList)
		{
			AddWeaponToPlayer(weaponDetails);
		}
	}

	/// <summary>
	/// 设置玩家的初始和当前生命值
	/// </summary>
	private void SetPlayerHealth()
	{
		health.SetStartingHealth(playerDetails.playerHealthAmount);
	}

	/// <summary>
	/// 为玩家添加武器，初始化玩家和获得新武器时调用
	/// </summary>
	public Weapon AddWeaponToPlayer(WeaponDetailsSO weaponDetails)
	{
		Weapon weapon = new Weapon()
		{
			weaponDetails = weaponDetails,
			weaponReloadTimer = 0f,
			weaponClipRemainingAmmo = weaponDetails.weaponClipAmmoCapacity,
			weaponRemainingAmmo = weaponDetails.weaponAmmoCapacity,
			isWeaponReloading = false
		};

		weaponList.Add(weapon);

		//设置新武器在武器列表中的位置
		weapon.weaponListPosition = weaponList.Count;

		//把新武器设置为当前激活的武器
		setActiveWeaponEvent.CallSetActiveWeaponEvent(weapon);

		return weapon;
	}

	/// <summary>
	/// 玩家是否持有指定的武器
	/// </summary>
	/// <param name="weaponDetailsSO"></param>
	/// <returns></returns>
	public bool IsWeaponHeldByPlayer(WeaponDetailsSO weaponDetailsSO)
	{
		foreach (Weapon weapon in weaponList)
		{
			if (weapon.weaponDetails == weaponDetailsSO)
				return true;
		}

		return false;
	}

	/// <summary>
	/// 获取玩家的当前位置
	/// </summary>
	/// <returns></returns>
	public Vector3 GetPlayerPosition()
	{
		return transform.position;
	}
}
