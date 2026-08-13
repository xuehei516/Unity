using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 随机获取可生成对象的类，构造函数接收一个可生成对象列表
/// </summary>
/// <typeparam name="T"></typeparam>
public class RandomSpawnableObject<T>
{
	/// <summary>
	/// 用于存储随机抽取时的“概率区间”
	/// 如果生成的随机数落入 [lowBoundaryValue, highBoundaryValue] 区间内，即可抽中该对象。
	/// </summary> 
	private struct chanceBoundaries
    {
		public T spawnableObject;// 待生成的泛型对象
		public int lowBoundaryValue;// 该对象对应权重区间的下界
		public int highBoundaryValue;// 该对象对应权重区间的上界
	}

	/// <summary>
    /// 生成对象的总权重值，用于计算随机数的范围
    /// </summary>
	private int ratioValueTotal = 0;
	/// <summary>
    /// 存储计算好的概率区间的列表
    /// </summary>
	private List<chanceBoundaries> chanceBoundariesList = new List<chanceBoundaries>();
	/// <summary>
    /// 房间的不同地牢关卡对应的可生成对象列表的列表
    /// </summary>
	private List<SpawnableObjectsByLevel<T>> spawnableObjectsByLevelList;

    public RandomSpawnableObject(List<SpawnableObjectsByLevel<T>> spawnableObjectsByLevelList)
    {
        this.spawnableObjectsByLevelList = spawnableObjectsByLevelList;
	}

	/// <summary>
    /// 按照权重随机获取一个对象
    /// </summary>
    /// <returns></returns>
	public T GetItem()
    {
        // 重置数据
        int upperBoundary = -1;
        ratioValueTotal = 0;
        chanceBoundariesList.Clear();
        T spawnbleObject = default(T);// 设置该类型的默认值

        // 获取可生成对象列表
        foreach (SpawnableObjectsByLevel<T> spawnableObjectsByLevel in spawnableObjectsByLevelList)
        {
			// 只处理当前地牢关卡对应的可生成对象列表
			if (spawnableObjectsByLevel.dungeonLevel == GameManager.Instance.GetCurrentDungeonLevel())
            {
				// 从可生成对象列表获取每个对象的权重值，并计算其对应的概率区间
				foreach (SpawnableObjectRatio<T> spawnableObjectRatio in spawnableObjectsByLevel.spawnableObjectRatioList)
                {
                    // 计算上下区间
                    int lowerBoundary = upperBoundary + 1;

                    upperBoundary = lowerBoundary + spawnableObjectRatio.ratio - 1;

                    ratioValueTotal += spawnableObjectRatio.ratio;

					chanceBoundariesList.Add(new chanceBoundaries()
                    {
                        spawnableObject = spawnableObjectRatio.dungeonObject,
                        lowBoundaryValue = lowerBoundary,
                        highBoundaryValue = upperBoundary
                    });
				}
            }
        }

        if (chanceBoundariesList.Count == 0)
        {
            return default(T);
        }

        int lookUpValue = Random.Range(0, ratioValueTotal);

        foreach (chanceBoundaries spawnChance in chanceBoundariesList)
        {
            if (lookUpValue >= spawnChance.lowBoundaryValue && lookUpValue <= spawnChance.highBoundaryValue)
            {
                spawnbleObject = spawnChance.spawnableObject;
                break;
			}
        }

        return spawnbleObject;
	}
}
