using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[DisallowMultipleComponent]
public class SoundEffect : MonoBehaviour
{
    private AudioSource audioSource;

	public float Pitch => audioSource.pitch;

	private void Awake()
	{
		audioSource = GetComponent<AudioSource>();
	}

	private void OnEnable()
	{
		if (audioSource != null)
		{
			audioSource.Play();
		}
	}

	private void OnDisable()
	{
		if (audioSource != null)
		{
			audioSource.Stop();
		}
	}

	/// <summary>
	/// 根据传入的音效SO设置音效
	/// </summary>
	/// <param name="soundEffect"></param>
	public void SetSound(SoundEffectSO soundEffect)
	{
		// 随机设置音效音调
		audioSource.pitch = Random.Range(soundEffect.soundEffectPitchRandomVariationMin, soundEffect.soundEffectPitchRandomVariationMax);

		audioSource.volume = soundEffect.soundEffectVolume;
		audioSource.clip = soundEffect.soundEffectClip;
	}
}