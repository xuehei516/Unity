using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundEffect_", menuName = "Scriptable Objects/Sounds/SoundEffect")]
public class SoundEffectSO : ScriptableObject
{
	[Space(10)]
	[Header("音效详情")]

	[Tooltip("音效名称")]
	public string soundEffectName;

	[Tooltip("音效预制体")]
	public GameObject soundPrefab;

	[Tooltip("要播放的音效")]
	public AudioClip soundEffectClip;

	[Tooltip("音效音调随机变化最小值")]
	[Range(0.1f, 1.5f)] public float soundEffectPitchRandomVariationMin = 0.8f;

	[Tooltip("音效音调随机变化最大值")]
	[Range(0.1f, 1.5f)] public float soundEffectPitchRandomVariationMax = 1.2f;

	[Tooltip("音效音量")]
	[Range(0f, 1f)]public float soundEffectVolume = 1f;

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckEmptyString(this, nameof(soundEffectName), soundEffectName);
		HelperUtilities.ValidateCheckNullValue(this, nameof(soundPrefab), soundPrefab);
		HelperUtilities.ValidateCheckNullValue(this, nameof(soundEffectClip), soundEffectClip);
		HelperUtilities.ValidateCheckPositiveRange(this, nameof(soundEffectPitchRandomVariationMin), soundEffectPitchRandomVariationMin, nameof(soundEffectPitchRandomVariationMax), soundEffectPitchRandomVariationMax, false);
		HelperUtilities.ValidateCheckPositiveValue(this, nameof(soundEffectVolume), soundEffectVolume, true);
	}
#endif
}
