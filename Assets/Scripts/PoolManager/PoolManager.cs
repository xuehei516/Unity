 using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PoolManager : SingletonMonbehaviour<PoolManager>
{
    [Tooltip("请在此数组中填入你想添加的预制体")]
    [SerializeField] private Pool[] poolArrays = null;

	/// <summary>
	/// 用于存储所有对象池的父级
	/// </summary>
	private Transform objectPoolTransform;

	/// <summary>
	/// 键（int）是预制体的唯一 ID，值（Queue<Component>）是保存实例化对象的队列
	/// </summary>
	private Dictionary<int, Queue<Component>> poolDictionary = new Dictionary<int, Queue<Component>>();

	///<summary>
	///存储对象池信息的结构体
	///</summary>
	[System.Serializable]
	public struct Pool
    {
        public int poolSize;
        public GameObject prefab;
        public string componentType;
	}

	private void Start()
	{
		//将当前挂载的 Transform 作为对象池总父节点
		objectPoolTransform = this.gameObject.transform;

        for (int i = 0; i < poolArrays.Length; i++)
        {
            CreatePool(poolArrays[i].prefab, poolArrays[i].poolSize, poolArrays[i].componentType);
        }
	}

	/// <summary>
	/// 根据 Pool 结构体中的信息创建对象池，并将实例化的对象存储在队列中
	/// </summary>
	/// <param name="prefab"></param>
	/// <param name="poolSize"></param>
	/// <param name="componentType"></param>
	private void CreatePool(GameObject prefab, int poolSize, string componentType)
    {
		// 获取预制体的唯一 ID 作为字典的 Key
		int poolKey = prefab.GetInstanceID();

        string prefabName = prefab.name;

		// 创建每个池子的专属父节点分类存放
		GameObject parentGameObject = new GameObject(prefabName + "Anchor");
        parentGameObject.transform.SetParent(objectPoolTransform);

		// 确保字典中没有重复创建该池子
		if (!poolDictionary.ContainsKey(poolKey))
        {
            poolDictionary.Add(poolKey, new Queue<Component>());

			// 根据指定的池子大小实例化多少个对象，并将其添加到队列中
			for (int i = 0; i < poolSize; i++)
            {
                GameObject newObject = Instantiate(prefab, parentGameObject.transform) as GameObject;
                newObject.SetActive(false);

				// 将新实例化的对象的指定组件类型添加到队列中
				poolDictionary[poolKey].Enqueue(newObject.GetComponent(Type.GetType(componentType)));
            }
        }
    }

	/// <summary>
	/// 请求复用一个对象池里的组件。传入需要的预制体参考、初始化位置和旋转，返回一个可复用的组件实例
	/// </summary>
	/// <param name="prefab"></param>
	/// <param name="position"></param>
	/// <param name="rotation"></param>
	/// <returns></returns>
	public Component ReuseComponent(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        int poolKey = prefab.GetInstanceID();

		// 先判断是否有该预制体的对象池
        if(poolDictionary.ContainsKey(poolKey))
        {
			// 从对象池中获取一个可复用的组件
			Component componentToReuse = GetComponentFromPool(poolKey);

            ResetObject(position, rotation, componentToReuse, prefab);

            return componentToReuse;
        }
        else
        {
            print($"该预制体{prefab.name}没有对应的对象池:");
            return null;
        }
    }

	/// <summary>
    /// 出队并将对象重新入队并保证入队非激活状态，确保对象池的循环使用
    /// </summary>
    /// <param name="poolKey"></param>
    /// <returns></returns>
	private Component GetComponentFromPool(int poolKey)
    {
        Component componentToReuse = poolDictionary[poolKey].Dequeue();
        poolDictionary[poolKey].Enqueue(componentToReuse);

        if (componentToReuse.gameObject.activeSelf == true)
        {
            componentToReuse.gameObject.SetActive(false);
        }

        return componentToReuse;
    }

	/// <summary>
	/// 重置对象的生成位置、旋转和缩放，以便在复用时保持一致性
	/// </summary>
	/// <param name="position"></param>
	/// <param name="rotation"></param>
	/// <param name="componentToReuse"></param>
	/// <param name="prefab"></param>
	private void ResetObject(Vector3 position, Quaternion rotation, Component componentToReuse, GameObject prefab)
    {
        componentToReuse.transform.position = position;
        componentToReuse.transform.rotation = rotation;
        componentToReuse.gameObject.transform.localScale = prefab.transform.localScale;
    }

#if UNITY_EDITOR
	private void OnValidate()
	{
        HelperUtilities.ValidateCheckEnumerableValues(this, nameof(poolArrays), poolArrays);
	}
#endif
}
