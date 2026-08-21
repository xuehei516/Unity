using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

#region 需要的组件
[RequireComponent(typeof(SortingGroup))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AnimateEnemy))]
[RequireComponent(typeof(MovementToPositionEvent))]
[RequireComponent(typeof(MovementToPosition))]
[RequireComponent(typeof(Idle))]
[RequireComponent(typeof(IdleEvent))]
[RequireComponent(typeof(EnemyMovementAI))]
[RequireComponent(typeof(MaterializeEffect))]
[RequireComponent(typeof(AimWeaponEvent))]
[RequireComponent(typeof(FireWeaponEvent))]
[RequireComponent(typeof(SetActiveWeaponEvent))]
[RequireComponent(typeof(WeaponFiredEvent))]
[RequireComponent(typeof(WeaponReloadedEvent))]
[RequireComponent(typeof(HealthEvent))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(DestroyedEvent))]
[RequireComponent(typeof(Destroyed))]
[RequireComponent(typeof(DealContactDamage))]
#endregion
[DisallowMultipleComponent]
public class Enemy : MonoBehaviour
{
	[HideInInspector] public EnemyDetailsSO enemyDetailsSO;
	private EnemyMovementAI enemyMovementAI;
	private CircleCollider2D circleCollider2D;
	private PolygonCollider2D polygonCollider2D;
	[HideInInspector] public SpriteRenderer[] spriteRendererArray;
	[HideInInspector] public Animator animator;
	[HideInInspector] public MaterializeEffect materializeEffect;

	[HideInInspector] public IdleEvent idleEvent;
	[HideInInspector] public MovementToPositionEvent movementToPositionEvent;
	[HideInInspector] public AimWeaponEvent aimWeaponEvent;
	[HideInInspector] public FireWeaponEvent fireWeaponEvent;
	[HideInInspector] public SetActiveWeaponEvent SetActiveWeaponEvent;
	[HideInInspector] public WeaponFiredEvent weaponFiredEvent;
	[HideInInspector] public WeaponReloadedEvent weaponReloadedEvent;
	[HideInInspector] public HealthEvent healthEvent;
	[HideInInspector] public DestroyedEvent destroyedEvent;

	[HideInInspector] public Health health;
	public HealthBar healthBar;
	[HideInInspector] public FireWeapon fireWeapon;
	
	private void Awake()
	{
		circleCollider2D = GetComponent<CircleCollider2D>();
		polygonCollider2D = GetComponent<PolygonCollider2D>();
		spriteRendererArray = GetComponentsInChildren<SpriteRenderer>();
		animator = GetComponent<Animator>();
		enemyMovementAI = GetComponent<EnemyMovementAI>();
		materializeEffect = GetComponent<MaterializeEffect>();

		idleEvent = GetComponent<IdleEvent>();
		movementToPositionEvent = GetComponent<MovementToPositionEvent>();
		aimWeaponEvent = GetComponent<AimWeaponEvent>();
		fireWeaponEvent = GetComponent<FireWeaponEvent>();
		SetActiveWeaponEvent = GetComponent<SetActiveWeaponEvent>();
		weaponFiredEvent = GetComponent<WeaponFiredEvent>();
		weaponReloadedEvent = GetComponent<WeaponReloadedEvent>();
		healthEvent = GetComponent<HealthEvent>();
		destroyedEvent = GetComponent<DestroyedEvent>();

		health = GetComponent<Health>();
		fireWeapon = GetComponent<FireWeapon>();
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
		if (healthEventArgs.healthAmount <= 0)
		{
			// 敌人死亡
			destroyedEvent.CallDestroyedEvent(false, health.GetStartingHealth());
		}
	}

	/// <summary>
	/// 初始化敌人方法
	/// </summary>
	/// <param name="enemyDetailsSO"></param>
	/// <param name="enemySpawnNumber"></param>
	/// <param name="dungeonLevelSO"></param>
	public void InitializeEnemy(EnemyDetailsSO enemyDetailsSO, int enemySpawnNumber, DungeonLevelSO dungeonLevelSO)
	{
		this.enemyDetailsSO = enemyDetailsSO;

		SetEnemyMovementUpdateFrame(enemySpawnNumber);

		SetEnemyStartingHealth(dungeonLevelSO);

		SetEnemyHealthBar();

		SetEnemyStartingWeapon();

		SetEnemyAnimationSpeed();

		StartCoroutine(MaterializeEnemy());

	}

	/// <summary>
	/// 设置敌人初始武器
	/// </summary>
	private void SetEnemyStartingWeapon()
	{
		if (enemyDetailsSO.enemyWeaponDetailsSO != null)
		{
			Weapon weapon = new Weapon()
			{
				weaponDetails = enemyDetailsSO.enemyWeaponDetailsSO,
				weaponListPosition = 1,
				weaponReloadTimer = 0f,
				weaponClipRemainingAmmo = enemyDetailsSO.enemyWeaponDetailsSO.weaponClipAmmoCapacity,
				weaponRemainingAmmo = enemyDetailsSO.enemyWeaponDetailsSO.weaponAmmoCapacity,
				isWeaponReloading = false
			};

			SetActiveWeaponEvent.CallSetActiveWeaponEvent(weapon);
		}
	}

	/// <summary>
	/// 设置敌人初始血量
	/// </summary>
	/// <param name="dungeonLevelSO"></param>
	private void SetEnemyStartingHealth(DungeonLevelSO dungeonLevelSO)
	{
		foreach(EnemyHealthDetails enemyHealthDetails in enemyDetailsSO.enemyHealthDetailsArray)
		{
			if (enemyHealthDetails.DungeonLevelSO == dungeonLevelSO)
			{
				health.SetStartingHealth(enemyHealthDetails.enemyHealthAmount);
				return;
			}
		}

		health.SetStartingHealth(Settings.defaultEnemyHealth);
	}

	private void SetEnemyHealthBar()
	{
		if (enemyDetailsSO.isHealthBarDisplay)
			healthBar.EnableHealthBar();
		else
			healthBar.DisableHealthBar();
	}

	/// <summary>
	/// 设置敌人的移动更新帧数，以便在不同的帧上更新敌人的路径寻找，从而分散计算负载
	/// </summary>
	/// <param name="enemySpawnNumber"></param>
	private void SetEnemyMovementUpdateFrame(int enemySpawnNumber)
	{
		enemyMovementAI.SetUpdateFrameNumber(enemySpawnNumber % Settings.targetFrameRateToSpreadPathfindingOver);
	}

	/// <summary>
	/// 设置敌人的动画速度，使其与敌人的移动速度成比例
	/// </summary>
	private void SetEnemyAnimationSpeed()
	{
		animator.speed = enemyMovementAI.moveSpeed / Settings.baseSpeedForEnemyAnimations;
	}

	/// <summary>
	/// 敌人材质化协程
	/// </summary>
	/// <returns></returns>
	private IEnumerator MaterializeEnemy()
	{
		circleCollider2D.enabled = false;
		polygonCollider2D.enabled = false;
		enemyMovementAI.enabled = false;
		fireWeapon.enabled = false;

		// 触发并等待该协程结束
		yield return materializeEffect.MaterializeRoutine(enemyDetailsSO.enemyMaterializeShader, enemyDetailsSO.enemyMaterializeColor, enemyDetailsSO.enemyMaterializeTime, spriteRendererArray, enemyDetailsSO.enemyStandardMaterial);

		circleCollider2D.enabled = true;
		polygonCollider2D.enabled = true;
		enemyMovementAI.enabled = true;
		fireWeapon.enabled = true;
	}
}
