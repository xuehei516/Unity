using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class MusicManager : SingletonMonbehaviour<MusicManager>
{
    private AudioSource musicAudioSource;
    private AudioClip currentAudioClip;

	private Coroutine playMusicRoutine;
	private Coroutine fadeOutMusicCoroutine;
	private Coroutine fadeInMusicCoroutine;

    public int musicVolume = 10;

	protected override void Awake()
	{
		base.Awake();

		musicAudioSource = GetComponent<AudioSource>();

		// 立刻切换到静音快照，避免在游戏开始时播放音乐
		GameResources.Instance.musicOffSnapshot.TransitionTo(0f);
	}

	private void Start()
	{
		// PlayerPrefs常用于保存和加载游戏设置，例如音量、分数等。
		// 这里检查是否存在保存的音乐音量设置，如果存在，则加载该设置。
		if (PlayerPrefs.HasKey("musicVolume"))
		{
			musicVolume = PlayerPrefs.GetInt("musicVolume");
		}

		SetMusicVolume(musicVolume);
	}

	private void OnDisable()
	{
		PlayerPrefs.SetInt("musicVolume", musicVolume);
	}

	/// <summary>
	/// 播放音乐，如果当前音乐与要播放的音乐不同，则先淡出当前音乐，再淡入新音乐
	/// </summary>
	/// <param name="musicTrackSO"></param>
	/// <param name="fadeOutTime"></param>
	/// <param name="fadeInTime"></param>
	public void PlayMusic(MusicTrackSO musicTrackSO, float fadeOutTime = Settings.musicFadeOutTime, float fadeInTime = Settings.musicFadeInTime)
	{
		if (playMusicRoutine != null)
		{
			StopCoroutine(playMusicRoutine);
		}

		playMusicRoutine = StartCoroutine(PlayMusicRoutine(musicTrackSO, fadeOutTime, fadeInTime));
	}

	private IEnumerator PlayMusicRoutine(MusicTrackSO musicTrackSO, float fadeOutTime, float fadeInTime)
	{
		if (fadeOutMusicCoroutine != null)
		{
			StopCoroutine(fadeOutMusicCoroutine);
		}

		if (fadeInMusicCoroutine != null)
		{
			StopCoroutine(fadeInMusicCoroutine);
		}

		if (currentAudioClip != musicTrackSO.musicClip)
		{ 
			yield return fadeOutMusicCoroutine = StartCoroutine(FadeOutMusic(fadeOutTime));

			currentAudioClip = musicTrackSO.musicClip;

			yield return fadeInMusicCoroutine = StartCoroutine(FadeInMusic(musicTrackSO, fadeInTime));
		}

		playMusicRoutine = null;
	}

	/// <summary>
	/// 淡出音乐，并等待淡出完成
	/// </summary>
	/// <param name="fadeOutTime"></param>
	/// <returns></returns>
	private IEnumerator FadeOutMusic(float fadeOutTime)
	{
		GameResources.Instance.musicOffSnapshot.TransitionTo(fadeOutTime);

		yield return new WaitForSeconds(fadeOutTime);

		fadeOutMusicCoroutine = null;
	}

	/// <summary>
	/// 淡入音乐，并等待淡入完成
	/// </summary>
	/// <param name="fadeInTime"></param>
	/// <returns></returns>
	private IEnumerator FadeInMusic(MusicTrackSO musicTrackSO, float fadeInTime)
	{
		musicAudioSource.clip = musicTrackSO.musicClip;
		musicAudioSource.volume = musicTrackSO.musicVolume;
		musicAudioSource.Play();

		GameResources.Instance.musicOnFullSnapshot.TransitionTo(fadeInTime);

		yield return new WaitForSeconds(fadeInTime);

		fadeInMusicCoroutine = null;
	}

	/// <summary>
	/// 设置音乐音量，如果音量为0，则设置为静音，否则将线性音量转换为分贝值
	/// </summary>
	/// <param name="volume"></param>
	private void SetMusicVolume(int volume)
	{
		float muteDecibels = -80f;

		if (volume == 0)
		{
			GameResources.Instance.musicMasterMixerGroup.audioMixer.SetFloat("musicVolume", muteDecibels);
		}
		else
		{
			GameResources.Instance.musicMasterMixerGroup.audioMixer.SetFloat("musicVolume", HelperUtilities.LinearToDecibels(volume));
		}
	}

	public void AddMusicVolume()
	{
		int maxMusicVolume = 20;
		if (musicVolume >= maxMusicVolume)
		{
			return;
		}

		musicVolume += 1;
		SetMusicVolume(musicVolume);
	}

	public void ReduceMusicVolume()
	{
		int minMusicVolume = 0;
		if (musicVolume <= minMusicVolume)
		{
			return;
		}
		musicVolume -= 1;
		SetMusicVolume(musicVolume);
	}
}