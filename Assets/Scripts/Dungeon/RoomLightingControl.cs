using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[DisallowMultipleComponent]
[RequireComponent(typeof(InstantiatedRoom))]
//订阅者，当玩家进入房间时，检查房间是否已经点亮，如果没有点亮，则淡入房间的灯光和门的灯光
public class RoomLightingControl : MonoBehaviour
{
	private InstantiatedRoom instantiatedRoom;

	private void Awake()
	{
		instantiatedRoom = GetComponent<InstantiatedRoom>();
	}

	private void OnEnable()
	{
		StaticEventHandler.OnRoomChanged += StaticEventHandler_OnRoomChanged;
	}

	private void OnDisable()
	{
		StaticEventHandler.OnRoomChanged -= StaticEventHandler_OnRoomChanged;
	}

	private void StaticEventHandler_OnRoomChanged(RoomChangedEventArgs roomChangedEventArgs)
	{
		//如果玩家进入的房间是当前房间，并且当前房间没有点亮
		if (roomChangedEventArgs.room == instantiatedRoom.room && !instantiatedRoom.room.isLit)
		{
			// 淡入房间
			FadeInRoomLighting();

			instantiatedRoom.ActiveEnvironmentGameObjects();

			// 淡入房间物品
			FadeInEnvironmentLighting();

			// 淡入门
			FadeInDoors();

			instantiatedRoom.room.isLit = true;
		}
	}

	/// <summary>
	/// 淡入房间
	/// </summary>
	private void FadeInRoomLighting()
	{
		StartCoroutine(FadeInRoomLightingRoutine(instantiatedRoom));
	}

	/// <summary>
	/// 淡入房间的协程
	/// </summary>
	/// <param name="instantiatedRoom"></param>
	/// <returns></returns>
	private IEnumerator FadeInRoomLightingRoutine(InstantiatedRoom instantiatedRoom)
	{
		//new一个新对象，修改的是新对象，不能直接修改原来对象的属性，因为它可能会被其他房间共享
		Material material = new Material(GameResources.Instance.variableLitShader);

		instantiatedRoom.groundTilemap.GetComponent<TilemapRenderer>().material = material;
		instantiatedRoom.decoration1Tilemap.GetComponent<TilemapRenderer>().material = material;
		instantiatedRoom.decoration2Tilemap.GetComponent<TilemapRenderer>().material = material;
		instantiatedRoom.frontTilemap.GetComponent<TilemapRenderer>().material = material;
		instantiatedRoom.minimapTilemap.GetComponent<TilemapRenderer>().material = material;

		for (float i = 0.05f; i <= 1f; i += Time.deltaTime / Settings.fadeInTime)
		{
			material.SetFloat("Alpha_Slider", i);
			yield return null;
		}
		
		instantiatedRoom.groundTilemap.GetComponent<TilemapRenderer>().material = GameResources.Instance.litMaterial;
		instantiatedRoom.decoration1Tilemap.GetComponent<TilemapRenderer>().material = GameResources.Instance.litMaterial;
		instantiatedRoom.decoration2Tilemap.GetComponent<TilemapRenderer>().material = GameResources.Instance.litMaterial;
		instantiatedRoom.frontTilemap.GetComponent<TilemapRenderer>().material = GameResources.Instance.litMaterial;
		instantiatedRoom.minimapTilemap.GetComponent<TilemapRenderer>().material = GameResources.Instance.litMaterial;
		
	}

	/// <summary>
	/// 淡入房间的门
	/// </summary>
	private void FadeInDoors()
	{
		Door[] doorArray = GetComponentsInChildren<Door>();

		foreach (Door door in doorArray)
		{
			DoorLightingControl doorLightingControl = door.GetComponentInChildren<DoorLightingControl>();

			doorLightingControl.FadeInDoor(door);
		}
	}

	/// <summary>
	/// 淡入房间的环境物品
	/// </summary>
	private void FadeInEnvironmentLighting()
	{
		StartCoroutine(FadeInRoomLightingRoutine());
	}

	private IEnumerator FadeInRoomLightingRoutine()
	{
		Material material = new Material(GameResources.Instance.variableLitShader);

		Environment[] environmentsArray = GetComponentsInChildren<Environment>();

		foreach (Environment environment in environmentsArray)
		{
			environment.spriteRenderer.material = material;
		}

		// 与上述写法类似
		float alpha = 0.05f;
		while (alpha < 1f)
		{
			material.SetFloat("Alpha_Slider", alpha);
			alpha += Time.deltaTime / Settings.fadeInTime;
			yield return null;
		}


		foreach (Environment environment in environmentsArray)
		{
			environment.spriteRenderer.material = GameResources.Instance.litMaterial;
		}
	}
}
