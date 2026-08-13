using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 记录地牢关卡和对应的可生成对象列表
/// </summary>
/// <typeparam name="T"></typeparam>
[System.Serializable]
public class SpawnableObjectsByLevel<T>
{
    public DungeonLevelSO dungeonLevel;
    public List<SpawnableObjectRatio<T>> spawnableObjectRatioList;
}
