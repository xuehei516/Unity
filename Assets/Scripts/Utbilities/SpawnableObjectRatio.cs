using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 生成对象的比例类，用于在地牢生成过程中根据权重随机选择对象
/// </summary>
/// <typeparam name="T"></typeparam>
[System.Serializable]
public class SpawnableObjectRatio<T>
{
    public T dungeonObject;
    public int ratio;
}
