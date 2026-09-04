using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelperUtilities
{
	public static Camera mainCamera;

	/// <summary>
	/// 检查某个字符串变量是否为空
	/// </summary>
	/// <param name="thisObject"></param>
	/// <param name="fieldName"></param>
	/// <param name="stringToCheck"></param>
	/// <returns></returns>
	public static bool ValidateCheckEmptyString(Object thisObject,string fieldName, string stringToCheck)
    {
        if (stringToCheck == "")
        {
            Debug.LogError($"{fieldName}为空，{thisObject.name.ToString()}必须包含一个值");
            return true;
        }
        return false;
	}

	/// <summary>
	/// 检查某个对象变量是否为 null
	/// </summary>
	/// <param name="thisObject"></param>
	/// <param name="fieldName"></param>
	/// <param name="objectToCheck"></param>
	/// <returns></returns>
	public static bool ValidateCheckNullValue(Object thisObject, string fieldName, Object objectToCheck)
	{
		if (objectToCheck == null)
		{
			Debug.LogError($"{fieldName}为空，{thisObject.name.ToString()}必须包含一个值");
			return true;
		}
		return false;
	}

	/// <summary>
	/// ValidateCheckNullValue方法专门用于检查集合（如 List 或 数组）数据是否配置正确。
	/// </summary>
	public static bool ValidateCheckEnumerableValues(Object thisObject, string fieldName, IEnumerable enumerableObjectToCheck)
    {
        bool error = false;
        int count = 0;

		if (enumerableObjectToCheck == null)
		{
			Debug.Log($"{fieldName}为空， {thisObject.name.ToString()}必须包含一个值");
			return true;
		}

		//遍历检查 null 值，在集合中删除一个值但没有删除整个对象，会出现一个null值
		foreach (var item in enumerableObjectToCheck)
        {
            if (item == null)
            {
                Debug.Log($"{fieldName}为空， {thisObject.name.ToString()}必须包含一个值");
                error = true;
            }
            else
            {
                count++;
			}
		}

		if (count == 0)
		{
			Debug.Log($"{fieldName}完全为空，必须包含一个值 {thisObject.name.ToString()}");
			error = true;
		}

        return error;
	}

	/// <summary>
	/// 检查一个值是否为正数，isZeroAllowed参数决定是否允许值为零
	/// </summary>
	/// <param name="thisObject"></param>
	/// <param name="fieldName"></param>
	/// <param name="valueToCheck"></param>
	/// <param name="isZeroAllowed"></param>
	/// <returns></returns>
	public static bool ValidateCheckPositiveValue(Object thisObject, string fieldName, int valueToCheck, bool isZeroAllowed)
	{
		bool error = false;

		//是否允许值为零，如果允许值为零，则检查值是否小于零；如果不允许值为零，则检查值是否小于或等于零
		if (isZeroAllowed)
		{
			if (valueToCheck < 0)
			{
				Debug.Log($"{fieldName}必须是正数或零，{thisObject.name.ToString()}的值为 {valueToCheck}"); 
				error = true;
			}
		}
		else
		{
			if (valueToCheck <= 0)
			{
				Debug.Log($"{fieldName}必须是正数，{thisObject.name.ToString()}的值为 {valueToCheck}"); 
				error = true;
			}
		}

        return error;
	}

	/// <summary>
	/// 检查一个值是否为正数，isZeroAllowed参数决定是否允许值为零
	/// </summary>
	/// <param name="thisObject"></param>
	/// <param name="fieldName"></param>
	/// <param name="valueToCheck"></param>
	/// <param name="isZeroAllowed"></param>
	/// <returns></returns>
	public static bool ValidateCheckPositiveValue(Object thisObject, string fieldName, float valueToCheck, bool isZeroAllowed)
	{
		bool error = false;

		//是否允许值为零，如果允许值为零，则检查值是否小于零；如果不允许值为零，则检查值是否小于或等于零
		if (isZeroAllowed)
		{
			if (valueToCheck < 0)
			{
				Debug.LogError($"{fieldName}必须是正数或零，{thisObject.name.ToString()}的值为 {valueToCheck}");
				error = true;
			}
		}
		else
		{
			if (valueToCheck <= 0)
			{
				Debug.LogError($"{fieldName}必须是正数，{thisObject.name.ToString()}的值为 {valueToCheck}");
				error = true;
			}
		}

		return error;
	}

	/// <summary>
	/// 检查一个值是否在一个正数范围内
	/// </summary>
	/// <param name="thisObject"></param>
	/// <param name="fieldNameMinimum"></param>
	/// <param name="valueToCheckMinimum"></param>
	/// <param name="fieldNameMaximum"></param>
	/// <param name="valueToCheckMaximum"></param>
	/// <param name="isZeroAllowed"></param>
	/// <returns></returns>
	public static bool ValidateCheckPositiveRange(Object thisObject, string fieldNameMinimum, float valueToCheckMinimum,
		string fieldNameMaximum, float valueToCheckMaximum, bool isZeroAllowed)
	{
		bool error = false;

		if (valueToCheckMinimum > valueToCheckMaximum)
		{
			Debug.LogError($"{fieldNameMinimum}的值 {valueToCheckMinimum} 必须小于或等于 {fieldNameMaximum}的值 {valueToCheckMaximum}，{thisObject.name.ToString()}");
			error = true;
		}

		if (ValidateCheckPositiveValue(thisObject, fieldNameMinimum, valueToCheckMinimum, isZeroAllowed))
		{
			error = true;
		}

		if (ValidateCheckPositiveValue(thisObject, fieldNameMaximum, valueToCheckMaximum, isZeroAllowed))
		{
			error = true;
		}

		return error;
	}

	public static bool ValidateCheckPositiveRange(Object thisObject, string fieldNameMinimum, int valueToCheckMinimum,
		string fieldNameMaximum, int valueToCheckMaximum, bool isZeroAllowed)
	{
		bool error = false;

		if (valueToCheckMinimum > valueToCheckMaximum)
		{
			Debug.LogError($"{fieldNameMinimum}的值 {valueToCheckMinimum} 必须小于或等于 {fieldNameMaximum}的值 {valueToCheckMaximum}，{thisObject.name.ToString()}");
			error = true;
		}

		if (ValidateCheckPositiveValue(thisObject, fieldNameMinimum, valueToCheckMinimum, isZeroAllowed))
		{
			error = true;
		}

		if (ValidateCheckPositiveValue(thisObject, fieldNameMaximum, valueToCheckMaximum, isZeroAllowed))
		{
			error = true;
		}

		return error;
	}

	/// <summary>
	/// 获取离传入位置最近的生成位置
	/// </summary>
	public static Vector3 GetSpawnPositionNearestToPlayer(Vector3 playerPosition)
	{
		//获取当前房间信息
		Room currentRoom = GameManager.Instance.GetCurrentRoom();

		Grid grid = currentRoom.instantiatedRoom.grid;

		//初始化最远参考距离
		Vector3 nearestSpawnPosition = new Vector3(10000f, 10000f, 0f);

		foreach (Vector2Int spawnPositionGrid in currentRoom.spawnPositionArray)
		{
			//将网格坐标转换为真实世界坐标（实际的三维位置），得到目标房间格子坐标对应的世界坐标位置，传入格子的坐标
			Vector3 spawnPosition = grid.CellToWorld((Vector3Int)spawnPositionGrid);

			//比较当前点离玩家的距离，是否小于已记录的最近距离
			if (Vector3.Distance(playerPosition, spawnPosition) < Vector3.Distance(playerPosition, nearestSpawnPosition))
			{
				nearestSpawnPosition = spawnPosition;
			}
			else
			{
				continue;
			}
		}

		return nearestSpawnPosition;
	}

	/// <summary>
	/// 获取鼠标世界坐标
	/// </summary>
	/// <returns></returns>
	public static Vector3 GetMouseWorldPosition()
	{
		if (mainCamera == null)
		{
			mainCamera = Camera.main;
		}

		Vector3 mouseScreenPosition = Input.mousePosition;

		mouseScreenPosition.x = Mathf.Clamp(mouseScreenPosition.x, 0f, Screen.width);
		mouseScreenPosition.y = Mathf.Clamp(mouseScreenPosition.y, 0f, Screen.height);

		Vector3 worldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);

		//将世界坐标的 z 分量设置为 0，以确保鼠标位置在二维平面上
		worldPosition.z = 0f;

		return worldPosition;
	}

	/// <summary>
	/// 根据一个二维向量，计算出这个向量与 X 轴正方向之间的夹角，并将其转换为度数
	/// </summary>
	/// <param name="vector"></param>
	/// <returns></returns>
	public static float GetAngleFromVector(Vector3 vector)
	{
		//根据一个二维向量的 Y 和 X 分量，求出这个向量与 X 轴正方向之间的夹角
		//Atan2会自动处理分母为零的情况，并且根据向量所在的象限返回正确的角度值
		float radians = Mathf.Atan2(vector.y, vector.x);

		float degress = radians * Mathf.Rad2Deg;

		return degress;
	}

	/// <summary>
	/// 根据相对于正x轴的角度，获取该角度的单位向量
	/// </summary>
	/// <param name="angle"></param>
	/// <returns></returns>
	public static Vector3 GetDirectionVectorFromAngle(float angle)
	{
		return new Vector3(Mathf.Cos(Mathf.Deg2Rad * angle), Mathf.Sin(Mathf.Deg2Rad * angle), 0f).normalized;
	}

	/// <summary>
	/// 根据输入的角度值，返回对应的 AimDirection 枚举值
	/// </summary>
	/// <param name="angleDegrees"></param>
	/// <returns></returns>
	public static AimDirection GetAimDirection(float angleDegrees)
	{
		AimDirection aimDirection;

		if (angleDegrees >= 22f && angleDegrees <= 67f)
		{
			aimDirection = AimDirection.UpRight;
		}
		else if (angleDegrees > 67f && angleDegrees <= 112f)
		{
			aimDirection = AimDirection.Up;
		}
		else if (angleDegrees > 112f && angleDegrees <= 158f)
		{
			aimDirection = AimDirection.UpLeft;
		}
		else if ((angleDegrees <= 180f && angleDegrees > 158f) || (angleDegrees > -180 && angleDegrees <= -135f))
		{
			aimDirection = AimDirection.Left;
		}
		else if (angleDegrees > -135f && angleDegrees <= -45f)
		{
			aimDirection = AimDirection.Down;
		}
		else if ((angleDegrees > -45f && angleDegrees <= 0f) || (angleDegrees > 0f && angleDegrees < 22f))
		{
			aimDirection = AimDirection.Right;
		}
		else
		{
			aimDirection = AimDirection.Right;
		}
		
		return aimDirection;

	}

	/// <summary>
	/// 将线性音量值转换为分贝值
	/// </summary>
	/// <param name="linear"></param>
	/// <returns></returns>
	public static float LinearToDecibels(int linear)
	{
		float linearScaleRange = 20f;

		// 声学中将振幅比转换为分贝的标准物理公式
		return Mathf.Log10(linear / linearScaleRange) * 20f;
	}

	/// <summary>
	/// 获取摄像机视口在世界坐标中的边界
	/// </summary>
	/// <param name="cameraWorldPositionLowerBounds">摄像机视口在世界坐标中的下边界</param>
	/// <param name="cameraWoeldPositionUpperBounds">摄像机视口在世界坐标中的上边界</param>
	/// <param name="camera">摄像机对象</param>
	public static void CameraWorldPositionBounds(out Vector2Int cameraWorldPositionLowerBounds, out Vector2Int cameraWoeldPositionUpperBounds, Camera camera)
	{
		Vector3 worldPositionViewportBottomLeft = camera.ViewportToWorldPoint(new Vector3(0f, 0f, 0));
		Vector3 worldPositionViewportToRight = camera.ViewportToWorldPoint(new Vector3(1f, 1f, 0));

		cameraWorldPositionLowerBounds = new Vector2Int(Mathf.FloorToInt(worldPositionViewportBottomLeft.x), Mathf.FloorToInt(worldPositionViewportBottomLeft.y));
		cameraWoeldPositionUpperBounds = new Vector2Int(Mathf.FloorToInt(worldPositionViewportToRight.x), Mathf.FloorToInt(worldPositionViewportToRight.y));
	
	}
}
