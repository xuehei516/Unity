using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class MoveItem : MonoBehaviour
{
	[Space(10)]
	[Header("音效详情")]

	[Tooltip("移动音效")]
	[SerializeField] private SoundEffectSO moveSoundEffectSO;

	[Tooltip("移动音效播放间隔")]
	[SerializeField] private float soundInterval = 0.15f;

	[HideInInspector] public BoxCollider2D boxCollider2D;
	private Rigidbody2D rigidBody2D;
	private InstantiatedRoom instantiatedRoom;
	/// <summary>
	/// 上一次移动的位置
	/// </summary>
	private Vector3 previousPosition;
	/// <summary>
	/// 时间间隔计时器
	/// </summary>
	private float soundIntervalTimer = 0f;

	private void Awake()
	{
		boxCollider2D = GetComponent<BoxCollider2D>();
		rigidBody2D = GetComponent<Rigidbody2D>();
		instantiatedRoom = GetComponentInParent<InstantiatedRoom>();

		instantiatedRoom.moveableItemsList.Add(this);
	}

	private void Update()
	{
		if (soundIntervalTimer > 0f)
		{
			soundIntervalTimer -= Time.deltaTime;
		}
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		UpdateObstackles();
	}

	/// <summary>
	/// 更新障碍物
	/// </summary>
	private void UpdateObstackles()
	{
		// 确认物体在房间边界内
		ConfineItemToRoomBounds();

		// 更新房间的障碍物信息
		instantiatedRoom.UpdateObstacles();

		previousPosition = transform.position;

		if (Mathf.Abs(rigidBody2D.velocity.magnitude) > 0.001f)
		{
			// 按时间间隔播放移动音效
			if (moveSoundEffectSO != null && soundIntervalTimer <= 0)
			{
				SoundEffectManager.Instance.PlaySoundEffect(moveSoundEffectSO);
				soundIntervalTimer = soundInterval;
			}
		}
	}

	/// <summary>
	/// 确认物体在房间边界内
	/// </summary>
	private void ConfineItemToRoomBounds()
	{
		Bounds itemBounds = boxCollider2D.bounds;
		Bounds roomBounds = instantiatedRoom.roomColliderBounds;

		// 如果物体超出房间边界，则将其位置重置为上一个位置
		if (itemBounds.min.x <= roomBounds.min.x ||
			itemBounds.max.x >= roomBounds.max.x ||
			itemBounds.min.y <= roomBounds.min.y ||
			itemBounds.max.y >= roomBounds.max.y)
		{
			transform.position = previousPosition;
		}
	}
}
