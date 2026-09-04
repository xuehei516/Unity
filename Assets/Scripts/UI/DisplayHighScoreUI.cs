using UnityEngine;

public class DisplayHighScoresUI : MonoBehaviour
{
	[Space(10)]
	[Header("对象引用")]
	
	[Tooltip("生成内容锚点")]
	[SerializeField] private Transform contentAnchorTransform;

	[Tooltip("分数预制体")]
	[SerializeField] private GameObject scorePrefab;

	private void Start()
	{
		DisplayScores();
	}

	/// <summary>
	/// 展示分数
	/// </summary>
	private void DisplayScores()
	{
		HighScores highScores = HighScoreManager.Instance.GetHighScores();
		GameObject scoreGameobject;

		// 遍历分数列表并实例化分数预制体
		int rank = 0;
		foreach (Score score in highScores.scoreList)
		{
			rank++;

			// 实例化分数预制体
			scoreGameobject = Instantiate(scorePrefab, contentAnchorTransform);

			ScorePrefab scorePrefabUI = scoreGameobject.GetComponent<ScorePrefab>();

			// 填充分数预制体的数据
			scorePrefabUI.rankTMP.text = rank.ToString();
			scorePrefabUI.nameTMP.text = score.playerName;
			scorePrefabUI.levelTMP.text = score.levelDescription;
			scorePrefabUI.scoreTMP.text = score.playerScore.ToString("###,###0");
		}

		// 通过实例化空的分数预制体，添加空行
		scoreGameobject = Instantiate(scorePrefab, contentAnchorTransform);
	}
}
