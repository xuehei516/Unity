using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AStar
{
    public static Stack<Vector3> BuildPath(Room room, Vector3Int startGridPosition, Vector3Int endGridPosition)
    {
        // 计算目标网格位置：
        startGridPosition -= (Vector3Int)room.templateLowerBounds;
        endGridPosition -= (Vector3Int)room.templateLowerBounds;

		// Open List（待判断列表）和 Closed List（已判断列表）
		List<Node> openNodeList = new List<Node>();
        HashSet<Node> closeNodeHashSet = new HashSet<Node>();

		// 当前寻路区域
		GridNodes gridNodes = new GridNodes(room.templateUpperBounds.x - room.templateLowerBounds.x + 1, 
            room.templateUpperBounds.y - room.templateLowerBounds.y + 1);

        Node startNode = gridNodes.GetGridNode(startGridPosition.x, startGridPosition.y);
        Node targetNode = gridNodes.GetGridNode(endGridPosition.x, endGridPosition.y);

        Node endPathNode = FindShortesPath(startNode, targetNode, gridNodes, openNodeList, closeNodeHashSet, room.instantiatedRoom);

        if (endPathNode != null)
        {
            return CreatePathStack(endPathNode, room);
        }

        return null;
    }

	/// <summary>
    /// 创建路径栈，从目标节点回溯到起始节点，形成移动路径
    /// </summary>
    /// <param name="targetNode"></param>
    /// <param name="room"></param>
    /// <returns></returns>
	private static Stack<Vector3> CreatePathStack(Node targetNode, Room room)
    {
        Stack<Vector3> movementPathStack = new Stack<Vector3>();

        Node nextNode = targetNode;

        Vector3 cellMidPoint = room.instantiatedRoom.grid.cellSize * 0.5f;
        cellMidPoint.z = 0f;

        while (nextNode != null)
        {
            Vector3 worldPosition = room.instantiatedRoom.grid.CellToWorld(new Vector3Int(nextNode.gridPosition.x + room.templateLowerBounds.x,
                nextNode.gridPosition.y + room.templateLowerBounds.y, 0));

            worldPosition += cellMidPoint;

            movementPathStack.Push(worldPosition);

            nextNode = nextNode.parentNode;
		}

        return movementPathStack;
	}

	/// <summary>
    /// 返回最短路径的终点节点，如果没有路径则返回null
    /// </summary>
    /// <param name="startNode"></param>
    /// <param name="targetNode"></param>
    /// <param name="gridNodes"></param>
    /// <param name="openNodeList"></param>
    /// <param name="closeNodeHashSet"></param>
    /// <param name="instantiatedRoom"></param>
    /// <returns></returns>
	private static Node FindShortesPath(Node startNode,Node targetNode, GridNodes gridNodes, 
        List<Node> openNodeList, HashSet<Node> closeNodeHashSet, InstantiatedRoom instantiatedRoom)
    {
        openNodeList.Add(startNode);

		// 当Open List不为空时，继续寻找路径，每次拿到的节点为FCost（相同时判断GCost）最小的节点
		while (openNodeList.Count > 0)
        {
            openNodeList.Sort();

            Node currentNode = openNodeList[0];
			openNodeList.RemoveAt(0);

            if (currentNode == targetNode)
            {
                return currentNode;
            }

			closeNodeHashSet.Add(currentNode);

			EvaluateCurrentNodeNeighbours(currentNode, targetNode, gridNodes, openNodeList, closeNodeHashSet, instantiatedRoom);

		}

        return null;
    }

	/// <summary>
    /// 评估当前节点的邻居节点，计算GCost和HCost，并将有效的邻居节点添加到Open List中
    /// </summary>
    /// <param name="currentNode"></param>
    /// <param name="targetNode"></param>
    /// <param name="gridNodes"></param>
    /// <param name="openNodeList"></param>
    /// <param name="closeNodeHashSet"></param>
    /// <param name="instantiatedRoom"></param>
	private static void EvaluateCurrentNodeNeighbours(Node currentNode,Node targetNode,GridNodes gridNodes,
        List<Node> openNodeList, HashSet<Node> closeNodeHashSet, InstantiatedRoom instantiatedRoom)
    {
        // 当前节点所在网格
        Vector2Int currentNodeGridPosition = currentNode.gridPosition;

        Node validNeighbourNode;

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                if (i == 0 && j == 0)
                    continue;

                // 获取有效邻居节点
                validNeighbourNode = GetValidNodeNeighbour(currentNodeGridPosition.x + i, currentNodeGridPosition.y + j,
                    gridNodes, closeNodeHashSet, instantiatedRoom);

                if (validNeighbourNode != null)
                {
                    // 获取该邻居节点的移动代价
					int movementPenaltyForGridSpace = instantiatedRoom.aStarMovementPenaltyArray[validNeighbourNode.gridPosition.x,
						validNeighbourNode.gridPosition.y];

					// 计算新的GCost：当前节点的GCost（当前路径） + 当前节点到邻居的GCost + 邻居节点的移动代价
					int newCostToNeighbour = currentNode.gCost + GetDistance(currentNode, validNeighbourNode) + movementPenaltyForGridSpace;

					bool isValidNeighbourNodeInOpenList = openNodeList.Contains(validNeighbourNode);

					// 不在Open List中，或者新的GCost小于邻居节点的GCost（找到更短路径），则更新成本和父节点
					if (newCostToNeighbour < validNeighbourNode.gCost || !isValidNeighbourNodeInOpenList)
                    {
                        validNeighbourNode.gCost = newCostToNeighbour;
                        validNeighbourNode.hCost = GetDistance(validNeighbourNode, targetNode);
                        validNeighbourNode.parentNode = currentNode;

                        if(!isValidNeighbourNodeInOpenList)
                        {
                            openNodeList.Add(validNeighbourNode);
                        }
					}
				}
            }
        }
    }

	/// <summary>
    /// 获取两个节点之间的距离，使用对角线距离计算
    /// </summary>
    /// <param name="nodeA"></param>
    /// <param name="nodeB"></param>
    /// <returns></returns>
	private static int GetDistance(Node nodeA,Node nodeB)
    {
        int dstX = Mathf.Abs(nodeA.gridPosition.x - nodeB.gridPosition.x);
        int dstY = Mathf.Abs(nodeA.gridPosition.y - nodeB.gridPosition.y);

        if (dstX > dstY)
        {
            return 14 * dstY + 10 * (dstX - dstY);
		}

        return 14 * dstX + 10 * (dstY - dstX);
	}

	/// <summary>
    /// 获取有效的邻居节点，如果邻居节点在已评估列表中或为障碍物或者超出房间边界，则返回null
    /// </summary>
    /// <param name="neighbourNodeXposition"></param>
    /// <param name="neighbourNodeYposition"></param>
    /// <param name="gridNodes"></param>
    /// <param name="closeNodeHashSet"></param>
    /// <param name="instantiatedRoom"></param>
    /// <returns></returns>
	private static Node GetValidNodeNeighbour(int neighbourNodeXposition, int neighbourNodeYposition,
        GridNodes gridNodes, HashSet<Node> closeNodeHashSet, InstantiatedRoom instantiatedRoom)
    {
        // 越界返回null
        if (neighbourNodeXposition > instantiatedRoom.room.templateUpperBounds.x - instantiatedRoom.room.templateLowerBounds.x + 1
            || neighbourNodeXposition < 0
            || neighbourNodeYposition > instantiatedRoom.room.templateUpperBounds.y - instantiatedRoom.room.templateLowerBounds.y + 1
            || neighbourNodeYposition < 0)
        {
            return null;
        }

        Node neighbourNode = gridNodes.GetGridNode(neighbourNodeXposition, neighbourNodeYposition);

		// 获取该邻居节点的移动代价
		int movementPenaltyForGridSpace = instantiatedRoom.aStarMovementPenaltyArray[neighbourNodeXposition, neighbourNodeYposition];
        
        int itemObstaclePenaltyForGridSpace = instantiatedRoom.aStarItemObstaclesArray[neighbourNodeXposition, neighbourNodeYposition];

		// 如果邻居节点在已评估列表中，或为静态障碍物和动态障碍物，则返回null
		if (closeNodeHashSet.Contains(neighbourNode) || movementPenaltyForGridSpace == 0 || itemObstaclePenaltyForGridSpace == 0)
        {
            return null;
        }
        else
        {
            return neighbourNode;
        }
    }
}
