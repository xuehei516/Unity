using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
	[Tooltip("音乐音量文本")]
	[SerializeField] private TextMeshProUGUI musicLevelText;

	[Tooltip("音效音量文本")]
	[SerializeField] private TextMeshProUGUI soundsLevelText;

	private void Start()
	{
		gameObject.SetActive(false);
	}

	private void OnEnable()
	{
		Time.timeScale = 0f;

		StartCoroutine(InitializeUI());
	}

	private void OnDisable()
	{
		Time.timeScale = 1f;
	}

	private IEnumerator InitializeUI()
	{
		yield return null;

		soundsLevelText.SetText(SoundEffectManager.Instance.soundsVolume.ToString());
		musicLevelText.SetText(MusicManager.Instance.musicVolume.ToString());
	}

	public void LoadMainMenu()
	{
		SceneManager.LoadScene("MainMenuScene");
	}

	public void AddMusicVolume()
	{
		MusicManager.Instance.AddMusicVolume();
		musicLevelText.SetText(MusicManager.Instance.musicVolume.ToString());
	}

	public void ReduceMusicVolume()
	{
		MusicManager.Instance.ReduceMusicVolume();
		musicLevelText.SetText(MusicManager.Instance.musicVolume.ToString());
	}

	public void AddSoundsVolume()
	{
		SoundEffectManager.Instance.AddSoundsVolume();
		soundsLevelText.SetText(SoundEffectManager.Instance.soundsVolume.ToString());
	}

	public void ReduceSoundsVolume()
	{
		SoundEffectManager.Instance.ReduceSoundsVolume();
		soundsLevelText.SetText(SoundEffectManager.Instance.soundsVolume.ToString());
	}

}
