using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class DungeonMap : SingletonMonbehaviour<DungeonMap>
{
    [SerializeField] private GameObject minimapUI;
    private Camera cameraDungeonMap;
	private Camera cameraMain;

	private void Start()
	{
		cameraMain = Camera.main;

		Transform playerTransform = GameManager.Instance.GetPlayer().transform;

		CinemachineVirtualCamera cinemachineVirtualCamera = GetComponentInChildren<CinemachineVirtualCamera>();
		cinemachineVirtualCamera.Follow = playerTransform;

		cameraDungeonMap = GetComponentInChildren<Camera>();

		cameraDungeonMap.gameObject.SetActive(false);
	}

	/// <summary>
	/// 显示地牢概览地图，并且房间都设置为激活状态
	/// </summary>
	public void DisplayDungeonOverViewMap()
	{
		GameManager.Instance.SetCurrentGameState(GameState.dungeonOverviewMap);

		cameraMain.gameObject.SetActive(false);
		cameraDungeonMap.gameObject.SetActive(true);

		ActivateRoomsForDisplay();

		minimapUI.SetActive(false);
	}

	/// <summary>
	/// 清除地牢概览地图，恢复到之前的游戏状态
	/// </summary>
	public void ClearDungeonOverViewMap()
	{
		GameManager.Instance.SetCurrentGameState(GameManager.Instance.previousGameState);

		cameraMain.gameObject.SetActive(true);
		cameraDungeonMap.gameObject.SetActive(false);

		minimapUI.SetActive(true);
	}

	private void ActivateRoomsForDisplay()
	{
		foreach (KeyValuePair<string, Room> keyValuePair in DungeonBuilder.Instance.dungeonBuilderRoomDictionary)
		{
			keyValuePair.Value.instantiatedRoom.gameObject.SetActive(true);
		}
	}
}
