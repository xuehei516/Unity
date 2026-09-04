using System;

[System.Serializable]
public class Score
{
	public string playerName;
	public string levelDescription;
	public long playerScore;

	/*
	public int CompareTo(Score other)
	{
		// CompareTo返回值小时，当前对象排在前面，返回值大时当前对象排在后面
		return other.playerScore.CompareTo(playerScore);
	}
	*/
}