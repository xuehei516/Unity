using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Player))]
[DisallowMultipleComponent]
// 发布者，控制玩家输入并调用事件
public class PlayerControl : MonoBehaviour
{
	[Tooltip("玩家移动设置")]
	[SerializeField] private MovementDetailsSO movementDetails;

	private Player player;
	private bool leftMouseDownPrevious = false;
	/// <summary>
	/// 当前武器索引，从1开始，是逻辑上的第几把武器，而不是列表索引
	/// </summary>
	private int currentWeaponIndex = 1;
	private float moveSpeed;

	/// <summary>
	/// 玩家翻滚协程
	/// </summary>
	private Coroutine playerRollCoroutine;
	/// <summary>
	/// 等待固定更新的协程
	/// </summary>
	private WaitForFixedUpdate waitForFixedUpdate;

	[HideInInspector] public bool isPlayerRolling = false;
	private float playerRollCooldownTimer = 0f;
	private bool isPlayerMovementDisabled = false;

	private void Awake()
	{
		player = GetComponent<Player>();

		moveSpeed = movementDetails.GetMoveSpeed();
	}

	private void Start()
	{
		waitForFixedUpdate = new WaitForFixedUpdate();

		SetStartingWeapon();

		SetPlayerAnimationSpeed();
	}

	/// <summary>
	/// 设置初始武器
	/// </summary>
	private void SetStartingWeapon()
	{
		int index = 1;

		//找到与玩家数据中设置的初始武器一致的武器，index 是列表中的第几把武器
		foreach (Weapon weapon in player.weaponList)
		{
			if (weapon.weaponDetails == player.playerDetails.startingWeapon)
			{
				SetWeaponByIndex(index);
				break;
			}

			index++;
		}
	}

	/// <summary>
	/// 根据逻辑索引激活武器
	/// </summary>
	/// <param name="weaponIndex"></param>
	private void SetWeaponByIndex(int weaponIndex)
	{
		if (weaponIndex - 1 < player.weaponList.Count)
		{
			currentWeaponIndex = weaponIndex;
			player.setActiveWeaponEvent.CallSetActiveWeaponEvent(player.weaponList[weaponIndex - 1]);
		}
	}

	/// <summary>
	/// 根据玩家移动速度设置动画播放速度，确保动画与玩家移动速度同步
	/// </summary>
	private void SetPlayerAnimationSpeed()
	{
		// 根据玩家移动速度和基础速度计算动画播放速度
		player.animator.speed = moveSpeed / Settings.baseSpeedForPlayerAnimations;
	}

	private void Update()
	{
		if (isPlayerMovementDisabled)
			return;

		if (isPlayerRolling)
			return;

		MovementInput();

		WeaponInput();

		UseItemInput();

		PlayerRollCooldownTimer();
	}

	/// <summary>
	/// 玩家移动输入
	/// </summary>
	private void MovementInput()
	{
		//获取水平和垂直输入
		float horizontalMovement = Input.GetAxisRaw("Horizontal");
		float verticalMovement = Input.GetAxisRaw("Vertical");

		bool rightMouseButtonDown = Input.GetMouseButtonDown(1);//鼠标右键按下

		Vector2 direction = new Vector2(horizontalMovement, verticalMovement).normalized;

		if (direction != Vector2.zero)
		{
			if (!rightMouseButtonDown)
			{
				player.movementByVelocityEvent.CallMovementByVelocityEvent(direction, moveSpeed);
			}
			//如果按下右键且翻滚冷却时间结束，调用翻滚方法
			else if (rightMouseButtonDown && playerRollCooldownTimer <= 0f)
			{
				PlayerRoll(direction);
			}
		}
		else
		{
			if (rightMouseButtonDown && playerRollCooldownTimer <= 0f)
			{
				Vector3 mouseWorldPosition = HelperUtilities.GetMouseWorldPosition();
				Vector3 aimDirection = (mouseWorldPosition - player.transform.position).normalized;
				
				PlayerRoll((Vector2)aimDirection);
			}
			else
			{
				player.idleEvent.CallIdleEvent();
			}
		}
	}

	private void PlayerRoll(Vector2 direction)
	{
		// 获取已开启的翻滚协程，方便后续暂停
		playerRollCoroutine = StartCoroutine(PlayerRollRoutine(direction));
	}

	/// <summary>
	/// 玩家翻滚协程，计算翻滚的最终位置，并每帧调用翻滚事件，直到玩家与目标位置的距离小于最小距离
	/// </summary>
	/// <param name="direction"></param>
	/// <returns></returns>
	private IEnumerator PlayerRollRoutine(Vector2 direction)
	{
		//设置一个最小距离，当玩家与目标位置的距离小于这个值时，停止翻滚协程，避免玩家在目标位置附近来回移动
		float minDistance = 0.2f;

		isPlayerRolling = true;

		//计算翻滚的最终位置：当前位置 + 翻滚方向 * 翻滚距离
		Vector3 targetPosition = player.transform.position + (Vector3)direction * movementDetails.rollDistance;

		//每帧调用翻滚事件，直到玩家与目标位置的距离小于最小距离
		while (Vector3.Distance(player.transform.position, targetPosition) > minDistance)
		{
			player.movementToPositionEvent.CallMovementToPositionEvent(targetPosition, player.transform.position,
				movementDetails.rollSpeed, direction, isPlayerRolling);

			//等待一个物理帧，保证翻滚事件在每个物理帧都被调用一次，与订阅者的物理更新同步，确保翻滚移动的平滑和一致性
			yield return waitForFixedUpdate;
		}
		 
		isPlayerRolling = false;

		//重置翻滚冷却计时器
		playerRollCooldownTimer = movementDetails.rollCooldownTime;

		player.transform.position = targetPosition;
	}

	/// <summary>
	/// 玩家翻滚冷却计时器，每帧减少时间，直到冷却时间结束
	/// </summary>
	private void PlayerRollCooldownTimer()
	{
		if (playerRollCooldownTimer > 0f)
		{
			playerRollCooldownTimer -= Time.deltaTime;
		}
	}

	/// <summary>
	/// 武器输入，调用事件触发
	/// </summary>
	private void WeaponInput()
	{
		// 武器方向向量
		Vector3 weaponDirection;
		// 武器角度，玩家角度
		float weaponAngleDegrees, playerAngleDegrees;
		// 玩家瞄准方向枚举
		AimDirection playerAimDirection;

		AimWeaponInput(out weaponDirection, out weaponAngleDegrees, out playerAngleDegrees, out playerAimDirection);
	
		FireWeaponInput(weaponDirection, weaponAngleDegrees, playerAngleDegrees, playerAimDirection);

		SwitchWeaponInput();
		
		ReloadWeaponInput();
	}


	/// <summary>
	/// 获取武器输入，计算武器方向、武器角度、玩家角度和玩家瞄准方向
	/// </summary>
	/// <param name="weaponDirection"></param>
	/// <param name="weaponAngleDegrees"></param>
	/// <param name="playerAngleDegrees"></param>
	/// <param name="playerAimDirection"></param>
	private void AimWeaponInput(out Vector3 weaponDirection, out float weaponAngleDegrees, out float playerAngleDegrees, out AimDirection playerAimDirection)
	{
		//获取鼠标世界位置
		Vector3 mouseWorldPosition = HelperUtilities.GetMouseWorldPosition();

		//计算武器和玩家方向向量
		weaponDirection = (mouseWorldPosition - player.activeWeapon.GetShootPosition());

		Vector3 playerDirection = (mouseWorldPosition - transform.position);

		//计算武器角度和玩家角度
		weaponAngleDegrees = HelperUtilities.GetAngleFromVector(weaponDirection);

		playerAngleDegrees = HelperUtilities.GetAngleFromVector(playerDirection);

		//根据武器角度获取玩家瞄准方向
		playerAimDirection = HelperUtilities.GetAimDirection(playerAngleDegrees);

		player.aimWeaponEvent.CallAimWeaponEvent(playerAimDirection, playerAngleDegrees, weaponAngleDegrees, weaponDirection);
	}

	/// <summary>
	/// 监听鼠标左键按下事件，调用开火事件
	/// </summary>
	/// <param name="weaponDirection"></param>
	/// <param name="weaponAngleDegrees"></param>
	/// <param name="playerAngleDegrees"></param>
	/// <param name="playerAimDirection"></param>
	private void FireWeaponInput(Vector3 weaponDirection, float weaponAngleDegrees, float playerAngleDegrees, AimDirection playerAimDirection)
	{
		if (Input.GetMouseButton(0))//鼠标左键按下
		{
			player.fireWeaponEvent.CallFireWeaponEvent(true, leftMouseDownPrevious, playerAimDirection, playerAngleDegrees, weaponAngleDegrees, weaponDirection);
		}
		leftMouseDownPrevious = Input.GetMouseButton(0);
	}

	private void SwitchWeaponInput()
	{
		if (Input.mouseScrollDelta.y < 0f)//鼠标滚轮向下滚动
		{
			NextWeapon();
		}
		
		if (Input.mouseScrollDelta.y > 0f)//鼠标滚轮向上滚动
		{
			PreviousWeapon();
		}

		for (int i = 0; i <= 9; i++)
		{
			if (Input.GetKeyDown(KeyCode.Alpha0 + i))
			{
				SetWeaponByIndex(i);
				break;
			}
		}

		if (Input.GetKeyDown(KeyCode.Minus))//按下减号键切换到上一把武器
		{
			SetCurrentWeaponToFirstInTheList();
		}
	}

	/// <summary>
	/// 切换到上一件武器
	/// </summary>
	private void PreviousWeapon()
	{
		currentWeaponIndex--;

		if (currentWeaponIndex < 1)
		{
			currentWeaponIndex = player.weaponList.Count;
		}

		SetWeaponByIndex(currentWeaponIndex);
	}

	/// <summary>
	/// 设置当前武器为列表中的第一件武器，并将其他武器按顺序排列
	/// </summary>
	private void SetCurrentWeaponToFirstInTheList()
	{
		List<Weapon> tempWeaponList = new List<Weapon>();

		// 将当前武器设置为列表中的第一件武器
		Weapon currentWeapon = player.activeWeapon.GetCurrentWeapon();
		currentWeapon.weaponListPosition = 1;
		tempWeaponList.Add(currentWeapon);

		// 将其他武器按顺序排列，确保当前武器在列表中的第一位
		int index = 2;
		foreach(Weapon weapon in player.weaponList)
		{
			if (!tempWeaponList.Contains(weapon))
			{
				tempWeaponList.Add(weapon);
				weapon.weaponListPosition = index;
				index++;
			}
		}

		//将重新排列后的武器列表赋值给玩家的武器列表，并设置当前武器索引为1，激活第一件武器
		player.weaponList = tempWeaponList;
		currentWeaponIndex = 1;
		SetWeaponByIndex(currentWeaponIndex);
	}

	/// <summary>
	/// 切换到下一件武器
	/// </summary>
	private void NextWeapon()
	{
		currentWeaponIndex++;

		if (currentWeaponIndex > player.weaponList.Count)
		{
			currentWeaponIndex = 1;
		}

		SetWeaponByIndex(currentWeaponIndex);
	}

	/// <summary>
	/// 监听R键按下事件，调用重新装填事件
	/// </summary>
	private void ReloadWeaponInput()
	{
		if (Input.GetKeyDown(KeyCode.R))//按下R键重新装填
		{
			Weapon currentWeapon = player.activeWeapon.GetCurrentWeapon();

			// 检查当前武器是否正在重新装填，如果是则不需要重新装填
			if (currentWeapon.isWeaponReloading)
				return;

			// 检查当前武器没有总剩余子弹且没有无限弹药，如果是则不需要重新装填
			if (currentWeapon.weaponRemainingAmmo <= 0 && !currentWeapon.weaponDetails.hasInfiniteAmmo)
				return;

			// 检查当前武器的弹夹剩余子弹是否已满，如果已满则不需要重新装填
			if (currentWeapon.weaponClipRemainingAmmo == currentWeapon.weaponDetails.weaponClipAmmoCapacity)
				return;


			player.reloadWeaponEvent.CallReloadWeaponEvent(player.activeWeapon.GetCurrentWeapon(), 0);
		}
	}

	private void UseItemInput()
	{
		if (Input.GetKeyDown(KeyCode.E))//按下E键使用物品
		{
			float useItemRaius = 2f;

			// 获取玩家周围指定半径内的所有碰撞体，传入一个点和半径
			Collider2D[] collider2dArray = Physics2D.OverlapCircleAll(player.GetPlayerPosition(), useItemRaius);
		
			foreach(Collider2D collider2D in collider2dArray)
			{
				IUseable iUseable = collider2D.GetComponent<IUseable>();

				if (iUseable != null)
				{
					iUseable.UseItem();
					break;
				}
			}
		}
	}

	/// <summary>
	/// 当玩家与其他物体发生碰撞时，停止翻滚协程
	/// </summary>
	/// <param name="collision"></param>
	private void OnCollisionEnter2D(Collision2D collision)
	{
		StopPlayerRollRoutine();
	}

	/// <summary>
	/// 当玩家与其他物体持续碰撞时，停止翻滚协程
	/// </summary>
	/// <param name="collision"></param>
	private void OnCollisionStay2D(Collision2D collision)
	{
		StopPlayerRollRoutine();
	}

	/// <summary>
	/// 暂停翻滚协程，并退出翻滚状态
	/// </summary>
	private void StopPlayerRollRoutine()
	{
		if (playerRollCoroutine != null)
		{
			StopCoroutine(playerRollCoroutine);

			isPlayerRolling = false;
		}
	}

	public void EnablePlayer()
	{
		isPlayerMovementDisabled = false;
	}

	public void DisablePlayer()
	{
		isPlayerMovementDisabled = true;
		player.idleEvent.CallIdleEvent();
	}

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckNullValue(this, nameof(movementDetails), movementDetails);
	}
#endif
}
