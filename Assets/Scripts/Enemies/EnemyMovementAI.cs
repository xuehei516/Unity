using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
[DisallowMultipleComponent]
public class EnemyMovementAI : MonoBehaviour
{
    [Tooltip("敌人移动的详细信息")]
	[SerializeField] private MovementDetailsSO movementDetails;

	private Enemy enemy;
	/// <summary>
	/// 移动步骤的栈，用于存储敌人移动的路径
	/// </summary>
	private Stack<Vector3> movementSteps = new Stack<Vector3>();
	/// <summary>
	/// 玩家位置的引用，用于敌人追击玩家时的移动
	/// </summary>
	private Vector3 playerReferencePosition;
	/// <summary>
	/// 敌人移动协程
	/// </summary>
	private Coroutine moveEnemyRoutine;
	/// <summary>
	/// 敌人路径重建的冷却时间
	/// </summary>
	private float currentEnemyPathRebuildCooldown;
	private WaitForFixedUpdate waitForFixedUpdate;
	[HideInInspector] public float moveSpeed;
	private bool chasePlayer = false;
	[HideInInspector] public int updateFrameNumber = 1;
	private List<Vector2Int> surroundingPositionList = new List<Vector2Int>();

	private void Awake()
	{
		enemy = GetComponent<Enemy>();

		waitForFixedUpdate = new WaitForFixedUpdate();

		moveSpeed = movementDetails.GetMoveSpeed();
	}

	private void Start()
	{
		playerReferencePosition = GameManager.Instance.GetPlayer().GetPlayerPosition();
	}

	private void Update()
	{
		moveEnemy();
	}

	/// <summary>
	/// 敌人移动逻辑
	/// </summary>
	private void moveEnemy()
	{
		if (currentEnemyPathRebuildCooldown > 0f)
			currentEnemyPathRebuildCooldown -= Time.deltaTime;

		// 如果敌人还没有开始追击玩家，并且玩家距离敌人的距离小于追击距离，则开始追击玩家
		if (!chasePlayer && Vector3.Distance(transform.position, GameManager.Instance.GetPlayer().GetPlayerPosition()) < enemy.enemyDetailsSO.chaseDistance)
		{
			chasePlayer = true;
		}

		/*chasePlayer等价于
		if (!chasePlayer)
			return;
		*/

		// 如果游戏总帧数对设置的目标帧数取模不等于更新帧数，则返回，避免敌人同一帧同时进行路径重建，导致性能问题
		if (Time.frameCount % Settings.targetFrameRateToSpreadPathfindingOver != updateFrameNumber)
		{
			return;
		}

		// 如果敌人允许追击玩家，并且当前敌人路径重建的冷却时间小于等于0，或者玩家的位置与上次记录玩家位置的距离大于设置的玩家移动距离，则重新创建路径
		if (chasePlayer && (currentEnemyPathRebuildCooldown <= 0f || (Vector3.Distance(playerReferencePosition, GameManager.Instance.GetPlayer().GetPlayerPosition()) >
			Settings.playerMoveDistanceToRebuildPath)))
		{
			// 重置冷却时间为设置的敌人路径重建冷却时间
			currentEnemyPathRebuildCooldown = Settings.enemyPathRebuildCooldown;

			// 记录构建路径玩家位置
			playerReferencePosition = GameManager.Instance.GetPlayer().GetPlayerPosition();

			CreatePath();

			if (movementSteps != null)
			{
				if (moveEnemyRoutine != null)
				{
					enemy.idleEvent.CallIdleEvent();
					StopCoroutine(moveEnemyRoutine);
				}

				moveEnemyRoutine = StartCoroutine(MoveEnemyRoutine(movementSteps));
			}
		}
	}

	/// <summary>
	/// 创建敌人移动路径的方法，使用A*算法计算从敌人当前位置到玩家最近的非障碍物网格位置的路径
	/// </summary>
	private void CreatePath()
	{
		Room currentRoom = GameManager.Instance.GetCurrentRoom();

		Grid grid = currentRoom.instantiatedRoom.grid;

		Vector3Int enemyGridPosition = grid.WorldToCell(transform.position);
		Vector3Int playerGridPosition = GetNearestNonObstaclePlayerPosition(currentRoom);

		movementSteps = AStar.BuildPath(currentRoom, enemyGridPosition, playerGridPosition);

		// 避免敌人先试图倒退走到脚下网格中心点（起点）
		if (movementSteps != null)
		{
			movementSteps.Pop();
		}
		else
		{
			enemy.idleEvent.CallIdleEvent();
		}
	}

	/// <summary>
	/// 玩家可能站在障碍物上，敌人无法到达玩家所在的网格位置
	/// </summary>
	/// <param name="currentRoom"></param>
	/// <returns></returns>
	private Vector3Int GetNearestNonObstaclePlayerPosition(Room currentRoom)
	{
		Vector3 playerPosition = GameManager.Instance.GetPlayer().GetPlayerPosition();

		Vector3Int playerCellPosition = currentRoom.instantiatedRoom.grid.WorldToCell(playerPosition);

		// 获取玩家在当前房间的网格位置，并判断移动代价
		Vector2Int adjustedPlayerCellPosition = new Vector2Int(playerCellPosition.x - currentRoom.templateLowerBounds.x,
			playerCellPosition.y - currentRoom.templateLowerBounds.y);

		int obstacle = Mathf.Min(currentRoom.instantiatedRoom.aStarMovementPenaltyArray[adjustedPlayerCellPosition.x, adjustedPlayerCellPosition.y],
			currentRoom.instantiatedRoom.aStarItemObstaclesArray[adjustedPlayerCellPosition.x, adjustedPlayerCellPosition.y]);
		
		if (obstacle != 0)
		{
			return playerCellPosition;
		}
		else
		{
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					if (i == 0 && j == 0)
					{
						continue;
					}

					surroundingPositionList.Add(new Vector2Int(i, j));
				}
			}

			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					int index = Random.Range(0, surroundingPositionList.Count);

					try
					{
						obstacle = Mathf.Min(currentRoom.instantiatedRoom.aStarMovementPenaltyArray[adjustedPlayerCellPosition.x + surroundingPositionList[index].x, adjustedPlayerCellPosition.y + surroundingPositionList[index].y],
							currentRoom.instantiatedRoom.aStarItemObstaclesArray[adjustedPlayerCellPosition.x + surroundingPositionList[index].x, adjustedPlayerCellPosition.y + surroundingPositionList[index].y]);

						if (obstacle != 0)
						{
							return new Vector3Int(playerCellPosition.x + surroundingPositionList[index].x, playerCellPosition.y + surroundingPositionList[index].y, 0);
						}
					}
					catch
					{
						continue;
					}

					surroundingPositionList.RemoveAt(index);
				}
			}

			return (Vector3Int)currentRoom.spawnPositionArray[Random.Range(0, currentRoom.spawnPositionArray.Length)];
			#region 旧的检查相邻网格位置的代码
			//		for (int i = -1; i <= 1; i++)
			//		{
			//			for (int j = -1; j <= 1; j++)
			//			{
			//				if (i == 0 && j == 0)
			//				{
			//					continue;
			//				}

			//				// 检查相邻网格位置是否为障碍物或可移动物体，如果不是，则返回该网格的全局位置
			//				try
			//				{
			//					obstacle = Mathf.Min(currentRoom.instantiatedRoom.aStarMovementPenaltyArray[adjustedPlayerCellPosition.x + i, adjustedPlayerCellPosition.y + j],
			//						currentRoom.instantiatedRoom.aStarItemObstaclesArray[adjustedPlayerCellPosition.x + i, adjustedPlayerCellPosition.y + j]);
			//					if (obstacle != 0)
			//					{
			//						return new Vector3Int(playerCellPosition.x + i, playerCellPosition.y + j, 0);
			//					}
			//				}// 数组越界异常则判断下一个邻居
			//				catch
			//				{
			//					continue;
			//				}
			//			}
			//		}
			//		
			//
			//		// 如果全部都不行，则默认返回玩家所在位置，死马当活马医
			//		return playerCellPosition;
			//
			#endregion



		}
	}

	/// <summary>
	/// 敌人移动协程，逐步移动到路径上的每个点
	/// </summary>
	/// <param name="movementSteps"></param>
	/// <returns></returns>
	private IEnumerator MoveEnemyRoutine(Stack<Vector3> movementSteps)
	{
		while(movementSteps.Count >0)
		{
			// 获取下一个移动位置，逐物理帧移动到该位置，直到距离小于0.2f
			Vector3 nextPosition = movementSteps.Pop();

			while(Vector3.Distance(nextPosition, transform.position) > 0.2f)
			{
				enemy.movementToPositionEvent.CallMovementToPositionEvent(nextPosition, transform.position, 
					moveSpeed, (nextPosition - transform.position).normalized);

				yield return waitForFixedUpdate;
			}

			yield return waitForFixedUpdate;
		}

		// 当走完栈里所有的点，意味着到达玩家身边或者路径走到尽头，让敌人待机
		enemy.idleEvent.CallIdleEvent();
	}

	/// <summary>
	/// 设置敌人移动AI的更新帧数，用于在不同帧率下分散敌人的路径重建，避免性能问题
	/// </summary>
	/// <param name="frameNumber"></param>
	public void SetUpdateFrameNumber(int frameNumber) 
	{
		updateFrameNumber = frameNumber;
	}

}
