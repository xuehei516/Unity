using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class HighScoreManager : SingletonMonbehaviour<HighScoreManager>
{
	private const string HighScoresFileName = "DungeonGunnerHighScores.json";

	private HighScores highScores = new HighScores();

	protected override void Awake()
	{
		base.Awake();

		LoadScores();
	}

	/// <summary>
	/// 加载分数从文件中
	/// </summary>
	private void LoadScores()
	{
		string filePath = GetHighScoresFilePath();

		// 如果文件存在，则从 JSON 文件中加载分数
		if (!File.Exists(filePath))
			return;

		try
		{
			// 从路径得到 JSON 字符串，并将其反序列化为 HighScores 对象
			string json = File.ReadAllText(filePath);
			HighScores loadedHighScores = JsonUtility.FromJson<HighScores>(json);

			// 如果从文件中加载的高分榜不为空，则将其赋值给 highScores
			if (loadedHighScores != null)
			{
				highScores = loadedHighScores;
			}
		}
		catch (System.Exception exception)
		{
			Debug.LogError($"Failed to load high scores from JSON: {exception.Message}");
			highScores = new HighScores();
		}
	}

	/// <summary>
	/// 添加分数到列表中，传入分数对象
	/// </summary>
	/// <param name="score">分数对象</param>
	/// <param name="rank">排名</param>
	public void AddScore(Score score)
	{
		highScores.scoreList.Add(score);

		// 如果分数列表超过了保存的最大数量，则移除最后一个分数
		if (highScores.scoreList.Count > Settings.numberOfHighScoresToSave)
		{
			highScores.scoreList.RemoveAt(Settings.numberOfHighScoresToSave);
		}

		// 实现自动排序的另一种方法，让管理器自排序
		highScores.scoreList.Sort(
			(a, b) => b.playerScore.CompareTo(a.playerScore)
		);

		SaveScores();
	}

	/// <summary>
	/// 保存分数到文件中
	/// </summary>
	private void SaveScores()
	{
		try
		{
			// 将 highScores 对象序列化为 JSON 字符串，并写入文件
			string json = JsonUtility.ToJson(highScores, true);
			File.WriteAllText(GetHighScoresFilePath(), json);
		}
		catch (System.Exception exception)
		{
			Debug.LogError($"Failed to save high scores to JSON: {exception.Message}");
		}
	}

	/// <summary>
	/// 获取高分榜文件路径
	/// </summary>
	/// <returns></returns>
	private string GetHighScoresFilePath()
	{
		return Path.Combine(Application.persistentDataPath, HighScoresFileName);
	}

	/// <summary>
	/// 获取高分列表
	/// </summary>
	/// <returns></returns>
	public HighScores GetHighScores()
	{
		return highScores;
	}

	/// <summary>
	/// 获取分数的排名
	/// </summary>
	/// <param name="playerScore">玩家分数</param>
	/// <returns>排名</returns>
	public int GetRank(long playerScore)
	{
		if (highScores.scoreList.Count == 0)
			return 1;

		int rank = 0;

		// 遍历分数列表，找到玩家分数的排名
		for (int i = 0; i < highScores.scoreList.Count; i++)
		{
			rank++;

			if (playerScore >= highScores.scoreList[i].playerScore)
			{
				return rank;
			}
		}

		// 如果遍历完了列表，仍然没有找到比输入分数低的分数，则说明输入分数是最低的，返回排行榜最大排名+1
		if (highScores.scoreList.Count < Settings.numberOfHighScoresToSave)
			return highScores.scoreList.Count + 1;

		return 0;
	}
}
