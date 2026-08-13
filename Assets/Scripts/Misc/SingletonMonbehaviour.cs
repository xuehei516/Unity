using System.Collections;
using System.Collections.Generic;
using UnityEngine;

///饿汉写法
/// <summary>
/// 饿汉写法
/// 抽象类，并且要求泛型参数T必须是MonoBehaviour的子类
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class SingletonMonbehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T instance;

	public static T Instance
	{
		get 
		{ 
			return instance; 
		} 
	}

	//这个类的子类第一次实例化时，Awake方法会被调用
	protected virtual void Awake()
	{
		if (instance == null)
		{
			instance = this as T;
		}
		else
		{
			Destroy(gameObject);
		}
	}

}
