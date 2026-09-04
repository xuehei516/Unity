using System;
using UnityEngine;

public class Node : IComparable<Node>
{
	/// <summary>
	/// 节点的网格位置
	/// </summary>
	public Vector2Int gridPosition;
	/// <summary>
	/// 从“当前节点”移动到“终点”的预估最短距离
	/// </summary>
	public int gCost = 0;
	/// <summary>
	/// 从“起点”移动到“当前节点”实际花费的总移动步数或距离
	/// </summary>
	public int hCost = 0;
	/// <summary>
	/// 父节点
	/// </summary>
	public Node parentNode;

	/// <summary>
	/// gCost 和 hCost 的总和
	/// </summary>
	public int FCost => gCost + hCost;

	public Node(Vector2Int gridPosition)
	{
		this.gridPosition = gridPosition;

		parentNode = null;
	}

	public int CompareTo(Node nodeToCompare)
	{
		// CompareTo返回值小时，当前对象排在前面，返回值大时当前对象排在后面
		int compare = FCost.CompareTo(nodeToCompare.FCost);

		if (compare == 0)
		{
			compare = hCost.CompareTo(nodeToCompare.hCost);
		}

		return compare;
	}
}
