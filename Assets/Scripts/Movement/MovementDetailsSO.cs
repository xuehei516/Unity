using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "MovementDetails_", menuName = "Scriptable Objects/Movement/MovementDetails")]
public class MovementDetailsSO : ScriptableObject
{
    [Space(10)]
	[Header("移动设置")]

	/// <summary>
	/// 用于玩家则保证最大最小移动速度相同，敌人则可以设置不同的最大最小移动速度来实现随机移动速度
	/// </summary>
	[Tooltip("最小移动速度")]
	public float minMovementSpeed = 8f;

	[Tooltip("最大移动速度")]
	public float maxMovementSpeed = 8f;

	[Tooltip("翻滚速度")]
	public float rollSpeed;

	[Tooltip("翻滚距离")]
	public float rollDistance;

	[Tooltip("翻滚冷却时间")]
	public float rollCooldownTime;

	/// <summary>
	/// 获取移动速度，如果最小和最大移动速度相同，则返回最小移动速度，否则返回随机范围内的移动速度
	/// </summary>
	/// <returns></returns>
	public float GetMoveSpeed()
	{
		if (minMovementSpeed == maxMovementSpeed)
		{
			return minMovementSpeed;
		}
		else
		{
			return Random.Range(minMovementSpeed, maxMovementSpeed);
		}
	}

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckPositiveRange(this, nameof(minMovementSpeed), minMovementSpeed, nameof(maxMovementSpeed), maxMovementSpeed, false);
		if (rollDistance != 0f || rollCooldownTime != 0f || rollSpeed != 0f)
		{
			HelperUtilities.ValidateCheckPositiveValue(this, nameof(rollDistance), rollDistance, false);
			HelperUtilities.ValidateCheckPositiveValue(this, nameof(rollCooldownTime), rollCooldownTime, false);
			HelperUtilities.ValidateCheckPositiveValue(this, nameof(rollSpeed), rollSpeed, false);
		}
	}
#endif
}
