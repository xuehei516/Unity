using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class Minimap : MonoBehaviour
{

	[Tooltip("小地图玩家图标的GameObject")]
	[SerializeField] private GameObject miniMapPlayer;

	private Transform playerTransform;

	private void Awake()
	{
		playerTransform = GameManager.Instance.GetPlayer().transform;

		// 设置Cinemachine虚拟相机跟随玩家
		CinemachineVirtualCamera cinemachineVirtualCamera = GetComponentInChildren<CinemachineVirtualCamera>();
		cinemachineVirtualCamera.Follow = playerTransform;

		// 设置小地图玩家图标为当前玩家详情中的图标
		SpriteRenderer spriteRenderer = miniMapPlayer.GetComponent<SpriteRenderer>();
		if (spriteRenderer != null)
		{
			spriteRenderer.sprite = GameManager.Instance.GetPlayerMinimapIcno();
		}
	}

	// 令牌小地图玩家图标跟随玩家位置
	private void Update()
	{
		if (miniMapPlayer != null && playerTransform != null)
		{
			miniMapPlayer.transform.position = playerTransform.position;
		}
	}
}
