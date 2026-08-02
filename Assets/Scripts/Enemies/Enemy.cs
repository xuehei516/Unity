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
[RequireComponent(typeof(MovementToPositionEvent))]
[RequireComponent(typeof(MovementToPosition))]
[RequireComponent(typeof(Idle))]
[RequireComponent(typeof(IdleEvent))]
[RequireComponent(typeof(EnemyMovementAI))]
#endregion
[DisallowMultipleComponent]
public class Enemy : MonoBehaviour
{
	public EnemyDetailsSO enemyDetailsSO;
	private EnemyMovementAI enemyMovementAI;
	private CircleCollider2D circleCollider2D;
	private PolygonCollider2D polygonCollider2D;
	[HideInInspector] public SpriteRenderer[] spriteRendererArray;
	[HideInInspector] public Animator animator;

	[HideInInspector] public IdleEvent idleEvent;
	[HideInInspector] public MovementToPositionEvent movementToPositionEvent;

	private void Awake()
	{
		circleCollider2D = GetComponent<CircleCollider2D>();
		polygonCollider2D = GetComponent<PolygonCollider2D>();
		spriteRendererArray = GetComponentsInChildren<SpriteRenderer>();
		animator = GetComponent<Animator>();
		enemyMovementAI = GetComponent<EnemyMovementAI>();

		idleEvent = GetComponent<IdleEvent>();
		movementToPositionEvent = GetComponent<MovementToPositionEvent>();
	}
}
