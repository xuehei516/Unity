using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(CinemachineTargetGroup))]
public class CinemachineTarget : MonoBehaviour
{
    private CinemachineTargetGroup cinemachineTargetGroup;

	[Tooltip("鼠标光标游戏对象的 Transform")]
	[SerializeField] private Transform cursorTarget;

	private void Awake()
	{
		cinemachineTargetGroup = GetComponent<CinemachineTargetGroup>();
	}

	private void Start()
	{
		SetCinemachineTargetGroup();
	}

	/// <summary>
	/// 构造一个 Cinemachine 目标数组
	/// </summary>
	private void SetCinemachineTargetGroup()
	{
		// 创建玩家所在的目标结构体，配置权重和半径
		CinemachineTargetGroup.Target cinemachineGroupTarget_player = new CinemachineTargetGroup.Target()
		{
			weight = 3f,// 目标权重，数值越大表示该目标对相机的影响越大
			radius = 2.5f,// 目标半径，数值越大表示相机在跟随该目标时会保持更远的距离
			target = GameManager.Instance.GetPlayer().transform// 从游戏全局管理器中获取玩家的 Transform
		};

		// 创建鼠标光标所在的目标结构体，配置权重和半径
		CinemachineTargetGroup.Target cinemachineGroupTarget_cursor = new CinemachineTargetGroup.Target()
		{
			weight = 1f,
			radius = 1f,
			target = cursorTarget
		};
		// 构造一个 Cinemachine 目标数组，并将刚刚配置好的玩家目标存入其中
		CinemachineTargetGroup.Target[] cinemachineTargetArray = new CinemachineTargetGroup.Target[] 
		{ cinemachineGroupTarget_player, cinemachineGroupTarget_cursor };

		// 将新的目标数组赋值给组件的内部目标列表，完成目标刷新
		cinemachineTargetGroup.m_Targets = cinemachineTargetArray;
	}

	private void Update()
	{
		cursorTarget.position = HelperUtilities.GetMouseWorldPosition();
	}
}
