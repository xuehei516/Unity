using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
	[SerializeField] private GameObject playButton;

	[SerializeField] private GameObject highScoresButton;

	[SerializeField] private GameObject returnToMainMenuButton;

	[SerializeField] private GameObject instructionsButton;

	[SerializeField] private GameObject quitButton;

	/// <summary>
	/// 是否已经显示高分榜
	/// </summary>
	private bool isHighScoresDisplayed = false;
	/// <summary>
	/// 是否已经显示说明场景
	/// </summary>
	private bool isInstructionSceneDisplayed = false;

	private void Start()
	{
		MusicManager.Instance.PlayMusic(GameResources.Instance.mainMenuMusicSO, 0f, 2f);

		SceneManager.LoadSceneAsync("CharacterSelectorScene", LoadSceneMode.Additive);

		returnToMainMenuButton.SetActive(false);
	}

	/// <summary>
	/// 开始游戏按钮
	/// </summary>
	public void PlayGame()
	{
		SceneManager.LoadSceneAsync("MainGameScene");
	}

	/// <summary>
	/// 加载高分榜按钮
	/// </summary>
	public void LoadHighScores()
	{
		isHighScoresDisplayed = true;

		playButton.SetActive(false);
		highScoresButton.SetActive(false);
		instructionsButton.SetActive(false);
		quitButton.SetActive(false);

		returnToMainMenuButton.SetActive(true);

		SceneManager.UnloadSceneAsync("CharacterSelectorScene");

		SceneManager.LoadSceneAsync("HighScoresScene", LoadSceneMode.Additive);
	}

	/// <summary>
	/// 返回角色选择器场景按钮
	/// </summary>
	public void LoadCharacterSelector()
	{
		if (isHighScoresDisplayed)
		{
			SceneManager.UnloadSceneAsync("HighScoresScene");
			isHighScoresDisplayed = false;
		}

		if (isInstructionSceneDisplayed)
		{
			SceneManager.UnloadSceneAsync("InstructionScene");
			isInstructionSceneDisplayed = false;
		}

		playButton.SetActive(true);
		highScoresButton.SetActive(true);
		instructionsButton.SetActive(true);
		quitButton.SetActive(true);

		returnToMainMenuButton.SetActive(false);

		SceneManager.LoadSceneAsync("CharacterSelectorScene", LoadSceneMode.Additive);
	}

	/// <summary>
	/// 加载说明场景按钮
	/// </summary>
	public void LoadInstructions()
	{
		isInstructionSceneDisplayed = true;

		playButton.SetActive(false);
		highScoresButton.SetActive(false);
		instructionsButton.SetActive(false);
		quitButton.SetActive(false);

		returnToMainMenuButton.SetActive(true);

		SceneManager.UnloadSceneAsync("CharacterSelectorScene");

		SceneManager.LoadSceneAsync("InstructionScene", LoadSceneMode.Additive);
	}

	/// <summary>
	/// 退出游戏按钮
	/// </summary>
	public void QuitGame()
	{
		// Unity 编辑器中不会退出游戏
		Application.Quit();
	}
}