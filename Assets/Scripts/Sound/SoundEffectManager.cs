using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class SoundEffectManager : SingletonMonbehaviour<SoundEffectManager>
{
	[Tooltip("音效音量")]
	public int soundsVolume = 8;

	private void Start()
	{
		if (PlayerPrefs.HasKey("soundsVolume"))
		{
			soundsVolume = PlayerPrefs.GetInt("soundsVolume");
		}

		SetSoundsVolume(soundsVolume);
	}

	private void OnDisable()
	{
		PlayerPrefs.SetInt("soundsVolume", soundsVolume);
	}

	/// <summary>
	/// 播放音效
	/// </summary>
	/// <param name="soundEffect"></param>
	public void PlaySoundEffect(SoundEffectSO soundEffect)
	{
		SoundEffect sound = (SoundEffect)PoolManager.Instance.ReuseComponent(soundEffect.soundPrefab, Vector3.zero, Quaternion.identity);
		sound.SetSound(soundEffect);
		sound.gameObject.SetActive(true);
		
		StartCoroutine(DisableSound(sound, soundEffect.soundEffectClip.length / sound.Pitch));
	}

	/// <summary>
	/// 等待音效时间后，失活使声音停止播放
	/// </summary>
	/// <param name="sound"></param>
	/// <param name="soundDuration"></param>
	/// <returns></returns>
	private IEnumerator DisableSound(SoundEffect sound, float soundDuration)
	{
		yield return new WaitForSeconds(soundDuration);
		sound.gameObject.SetActive(false);
	}

	/// <summary>
	/// 设置音效音量,根据传入的音量值设置分贝值，如果音量为0，则设置为静音
	/// </summary>
	/// <param name="soundsVolume"></param>
	private void SetSoundsVolume(int soundsVolume)
	{
		float muteDecibels = -80f;

		if (soundsVolume == 0)
		{
			GameResources.Instance.soundMasterMixerGroup.audioMixer.SetFloat("soundsVolume", muteDecibels);
		}
		else
		{
			GameResources.Instance.soundMasterMixerGroup.audioMixer.SetFloat("soundsVolume", HelperUtilities.LinearToDecibels(soundsVolume));
		}
	}

	public void AddSoundsVolume()
	{
		int maxSoundsVolume = 20;
		if (soundsVolume >= maxSoundsVolume)
		{
			return;
		}

		soundsVolume++;
		SetSoundsVolume(soundsVolume);
	}

	public void ReduceSoundsVolume()
	{
		int minSoundsVolume = 0;
		if (soundsVolume <= minSoundsVolume)
		{
			return;
		}
		soundsVolume--;
		SetSoundsVolume(soundsVolume);
	}
}
