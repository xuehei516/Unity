using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveRooms : MonoBehaviour
{
    [Tooltip("小地图摄像机")]
    [SerializeField] private Camera minMapCamera;

	[Tooltip("主摄像机")]
	[SerializeField] private Camera mainCamera;

	private void Start()
	{
		StartCoroutine(EnableRoomsRoutine());
	}

	private IEnumerator EnableRoomsRoutine()
	{
		yield return new WaitForSeconds(0.5f);

		while(true)
		{
			EnableRooms();

			yield return new WaitForSeconds(0.75f);
		}
	}

	private void EnableRooms()
	{
		if (GameManager.Instance.gameState == GameState.dungeonOverviewMap)
			return;

		HelperUtilities.CameraWorldPositionBounds(out Vector2Int miniMapCameraWorldPositionLowerBounds,
				out Vector2Int miniMapCameraWorldPositionUpperBounds, minMapCamera);

		HelperUtilities.CameraWorldPositionBounds(out Vector2Int mainCameraWorldPositionLowerBounds,
				out Vector2Int mainCameraWorldPositionUpperBounds, mainCamera);

		foreach (KeyValuePair<string,Room> keyValuePair in DungeonBuilder.Instance.dungeonBuilderRoomDictionary)
		{
			Room room = keyValuePair.Value;

			// 只要房间的边界与小地图摄像机的边界有交集，就启用该房间
			if (room.lowerBounds.x <= miniMapCameraWorldPositionUpperBounds.x && room.lowerBounds.y <= miniMapCameraWorldPositionUpperBounds.y &&
				room.upperBounds.x >= miniMapCameraWorldPositionLowerBounds.x && room.upperBounds.y >= miniMapCameraWorldPositionLowerBounds.y)
			{
				room.instantiatedRoom.gameObject.SetActive(true);

				// 在小地图摄像机看到的情况下，再判断主摄像机看到的情况，启用或禁用房间物品
				if (room.lowerBounds.x <= mainCameraWorldPositionUpperBounds.x && room.lowerBounds.y <= mainCameraWorldPositionUpperBounds.y &&
					room.upperBounds.x >= mainCameraWorldPositionLowerBounds.x && room.upperBounds.y >= mainCameraWorldPositionLowerBounds.y)
				{
					room.instantiatedRoom.ActiveEnvironmentGameObjects();
				}
				else
				{
					room.instantiatedRoom.DeactiveEnvironmentGameObjects();
				}
			}
			else
			{
				room.instantiatedRoom.gameObject.SetActive(false);
			}
		}
	}
}
