using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;
using PlasticGui.WorkspaceWindow.CodeReview;
using System.Diagnostics;

//编辑器脚本必须放在 Editor 文件夹里，否则 Unity 无法识别它是一个编辑器脚本，也就无法正确编译和运行它。
public class RoomNodeGraphEditor : EditorWindow
{
	private GUIStyle roomNodeStyle;
	private GUIStyle roomNodeSelectedStyle;
	private static RoomNodeGraphSO currentRoomNodeGraph;//被OnOpenAsset标记的必须是静态方法

	private Vector2 graphOffset;//图形偏移量
	private Vector2 graphDrag;//图形拖动量

	private RoomNodeTypeListSO roomNodeTypeList;
	private RoomNodeSO currentRoomNode = null;
	

	private const float nodeWidth = 160f;	//节点高度
	private const float nodeHeight = 75f;   //节点宽度
	private const int nodePadding = 25;     //节点内边距，如果把这个值设大，文字就会往中间挤；设小，文字就会贴在节点边缘。
	private const int nodeBorder = 12;      //节点边框厚度，只会拉伸图片中间的部分。

	private const float connectingLineWidth = 3f; //连接线宽度
	private const float connectingLineArrowSize = 6f; //连接线箭头大小

	private const float gridLarge = 100f;//大网格尺寸，单位像素
	private const float gridSmall = 25f;//小网格尺寸，单位像素

	/// <summary>
	///1.在顶部菜单栏找到或创建一个叫 Window 的主菜单。
	///2.在它下面创建一个叫 Dungeon Editor 的子菜单。
	///3.在这个子菜单里创建一个叫 Room Node Graph Editor 的点击按钮。
	///当点击这个路径下的最终按钮时，它就会执行下面紧接着的 OpenWindow() 方法。
	/// </summary>
	[MenuItem("Window/Dungeon Editor/Room Node Graph Editor")]
	private static void OpenWindow()
	{
		//GetWindow为打开一个窗口实例，泛型限制我要打开哪个编辑器窗口，这里是 RoomNodeGraphEditor。
		GetWindow<RoomNodeGraphEditor>("房间节点图编辑器");
	}

	//GetWindow实例化编辑器窗口时调用该方法,加载房间节点样式
	private void OnEnable()
	{
		//加载样式
		roomNodeStyle = new GUIStyle();
		//去Unity内置资源里加载一张叫 node1 的图片，并把它当做这个 GUIStyle 的背景图。
		roomNodeStyle.normal.background = EditorGUIUtility.Load("node1") as Texture2D;
		roomNodeStyle.normal.textColor = Color.white;
		roomNodeStyle.padding = new RectOffset(nodePadding, nodePadding, nodePadding, nodePadding);
		roomNodeStyle.border = new RectOffset(nodeBorder, nodeBorder, nodeBorder, nodeBorder);

		roomNodeTypeList = GameResources.Instance.roomNodeTypeList;

		roomNodeSelectedStyle = new GUIStyle();
		roomNodeSelectedStyle.normal.background = EditorGUIUtility.Load("node1 on") as Texture2D;
		roomNodeSelectedStyle.normal.textColor = Color.white;
		roomNodeSelectedStyle.padding = new RectOffset(nodePadding, nodePadding, nodePadding, nodePadding);
		roomNodeSelectedStyle.border = new RectOffset(nodeBorder, nodeBorder, nodeBorder, nodeBorder);

	}

	/// <summary>
	/// 当在Asset窗口双击一个资源时，Unity会调用这个方法,数字为调用优先级
	/// instanceID是被双击资源的实例ID，line是被双击资源所在行数（如果有的话)
	/// </summary>
	/// <param name="instanceID"></param>
	/// <param name="line"></param>
	/// <returns></returns>

	[OnOpenAsset(0)]
	public static bool OnDoubleClickAsset(int instanceID, int line)
	{
		//点击的不是RoomNodeGraphSO类型，则为空
		//InstanceIDToObject返回的是asset
		RoomNodeGraphSO roomNodeGraph = EditorUtility.InstanceIDToObject(instanceID) as RoomNodeGraphSO;

		if (roomNodeGraph != null)
		{
			OpenWindow();
			//双击两个不同的RoomNodeGraphSO资源时，currentRoomNodeGraph会被赋值为最后一个被双击的资源，共用一个编辑器窗口
			currentRoomNodeGraph = roomNodeGraph;

			return true;
		}
		return false;
	}

	//OnGUI专门用来绘制和处理这个编辑器窗口里的所有界面元素（UI）。
	private void OnGUI()
	{
		if (currentRoomNodeGraph != null)
		{
			//绘制背景小网格
			DrawBackgroundGrid(gridSmall, 0.2f, Color.gray);

			//绘制背景大网格
			DrawBackgroundGrid(gridLarge, 0.3f, Color.gray);

			//写在DrawRoomNodes前面是为了让它在所有节点的下面绘制，避免被节点遮挡。
			DrawDraggedLine();

			//获取当前事件
			ProcessEvents(Event.current);

			//绘制房间节点之间的连接线
			DrawRoomConnections();

			//绘制房间节点
			DrawRoomNodes();
		}

		//有任何GUI元素发生了变化，就调用Repaint方法，Repaint会强制刷新并重新调用一次 OnGUI
		if (GUI.changed)
		{
			Repaint();
		}
	}

	/// <summary>
	/// gridOpacity为网格不透明度
	///绘制无限延伸的网格，并支持随鼠标拖拽而平移。
	/// </summary>
	private void DrawBackgroundGrid(float gridSize, float gridOpacity, Color gridColor)
	{
		//根据当前编辑器窗口的宽度和高度计算需要画多少条垂直线和水平线，Mathf.CeilToInt向上取整，保证网格线覆盖整个窗口
		int verticalLineCount = Mathf.CeilToInt((position.width + gridSize) / gridSize);
		int horizontalLineCount = Mathf.CeilToInt((position.height + gridSize) / gridSize);

		Handles.color = new Color(gridColor.r, gridColor.g, gridColor.b, gridOpacity);

		//将鼠标的拖拽量累加到总偏移中,乘以0.5f是为了让网格移动得更慢，产生一种视差效果，增强拖动的感觉。
		graphOffset += graphDrag * 0.5f;

		//不管你往哪个方向拖拽多远，偏移量都会被限制在 0 到 一个网格大小之间，
		//一旦移动超过一个格子，所有的线就会“跳”回原本的位置
		Vector3 gridOffset = new Vector3(graphOffset.x % gridSize, graphOffset.y % gridSize, 0);

		//绘制垂直线
		for(int i = 0; i < verticalLineCount; i++)
		{
			Handles.DrawLine(new Vector3(gridSize * i, -gridSize, 0) + gridOffset, 
				new Vector3(gridSize * i, position.height + gridSize, 0) + gridOffset);
		}

		//绘制水平线
		for (int i = 0; i < horizontalLineCount; i++)
		{
			Handles.DrawLine(new Vector3(-gridSize, gridSize * i, 0) + gridOffset,
				new Vector3(position.width + gridSize, gridSize * i, 0) + gridOffset);
		}

		//重置回默认颜色
		Handles.color = Color.white;
	}


	/// <summary>
	/// 这是用来处理用户在窗口内一切输入交互（鼠标、键盘等）的方法
	/// </summary>
	/// <param name="currentEvent"></param>
	private void ProcessEvents(Event currentEvent)
	{
		graphDrag = Vector2.zero;

		//节点为空和节点没有被左键拖动的情况才检测鼠标位置
		//重点是不在拖拽的时候才检测，在拖拽时若鼠标移动到另一个节点上，不能赋为另一个节点
		if (currentRoomNode == null || currentRoomNode.isLeftClickDragging == false)
		{
			currentRoomNode = IsMouseOverRoomNode(currentEvent);
		}

		//鼠标在空白处或者在拉线时，事件就传递给编辑器窗口自己处理，拉线时能处理其他逻辑
		//删除后面的条件，则拉线时若移动到另一个节点上，就不能继续拉线了，因为currentRoomNode不为null了，事件就传递给那个节点处理了
		if (currentRoomNode == null || currentRoomNodeGraph.roomNodeToDrawLineFrom != null)
		{
			ProcessRoomNodeGraphEvents(currentEvent);
		}
		else//如果鼠标在某个房间节点上，就把这个事件传递给那个房间节点，让它自己处理。
		{
			currentRoomNode.ProcessEvents(currentEvent);
		}
	}

	/// <summary>
	/// 判断鼠标是否在某个房间节点上，如果是，就返回那个房间节点，否则返回null
	/// </summary>
	/// <param name="currentEvent"></param>
	/// <returns></returns>
	private RoomNodeSO IsMouseOverRoomNode(Event currentEvent)
	{
		//遍历所有房间节点，判断鼠标位置是否在某个房间节点的矩形范围内，如果是，就返回那个房间节点。
		for (int i = currentRoomNodeGraph.roomNodeList.Count-1; i>= 0; i--)
		{ 
			if (currentRoomNodeGraph.roomNodeList[i].rect.Contains(currentEvent.mousePosition))
			{
				return currentRoomNodeGraph.roomNodeList[i];
			}
		}

		return null;
	}

	//负责对事件类型进行分类
	private void ProcessRoomNodeGraphEvents(Event currentEvent)
	{
		switch (currentEvent.type)
		{
			case EventType.MouseDown:
				ProcessMouseDownEvent(currentEvent);
				break;

			case EventType.MouseDrag:
				ProcessMouseDragEvent(currentEvent);
				break;

			case EventType.MouseUp:
				ProcessMouseUpEvent(currentEvent);
				break;

			default:
				break;
		}

	}

	/// <summary>
	/// 专门处理鼠标按下事件
	/// </summary>
	/// <param name="currentEvent"></param>
	private void ProcessMouseDownEvent(Event currentEvent)
	{
		if (currentEvent.button == 1) //右键
		{
			ShowContextMenu(currentEvent.mousePosition);
		}
		else if (currentEvent.button == 0) //左键
		{
			ClearLineDrag();
			ClearAllSelectedRoomNodes();
		}
	}

	/// <summary>
	/// 专门处理鼠标拖动事件
	/// </summary>
	/// <param name="currentEvent"></param>
	private void ProcessMouseDragEvent(Event currentEvent)
	{
		if (currentEvent.button == 1) //右键
		{
			ProcessRightMouseDragEvent(currentEvent);
		}
		else if(currentEvent.button == 0) //左键
		{
			ProcessLeftMouseDragEvent(currentEvent.delta);
		}
	}

	/// <summary>
	/// 当用户按下右键并拉线时触发，更新连线末端的位置
	/// </summary>
	/// <param name="currentEvent"></param>
	private void ProcessRightMouseDragEvent(Event currentEvent)
	{
		if (currentRoomNodeGraph.roomNodeToDrawLineFrom != null)
		{
			DragConnectingLine(currentEvent.delta);
			GUI.changed = true;
		}
	}

	/// <summary>
	/// 更新连线末端的位置
	/// </summary>
	/// <param name="delta"></param>
	public void DragConnectingLine(Vector2 delta)
	{
		currentRoomNodeGraph.linePosition += delta;
	}

	/// <summary>
	/// 处理左键拖动事件，更新图形的拖动量，并将所有房间节点的位置都加上这个拖动量，实现整体移动的效果。
	/// </summary>
	/// <param name="dragDelta"></param>
	private void ProcessLeftMouseDragEvent(Vector2 dragDelta)
	{
		graphDrag = dragDelta;

		for(int i = 0; i<currentRoomNodeGraph.roomNodeList.Count; i++)
		{
			currentRoomNodeGraph.roomNodeList[i].DragNode(dragDelta);
		}

		GUI.changed = true;
	}

	/// <summary>
	/// 专门处理鼠标松开事件
	/// </summary>
	/// <param name="currentEvent"></param>
	private void ProcessMouseUpEvent(Event currentEvent)
	{
		if (currentEvent.button == 1 && currentRoomNodeGraph.roomNodeToDrawLineFrom != null) //右键
		{
			//当用户松开右键时，判断鼠标位置是否在另一个房间节点上，如果是，就把这两个房间节点连接起来。
			RoomNodeSO roomNode = IsMouseOverRoomNode(currentEvent);

			if (roomNode != null)
			{
				//先判断roomNodeToDrawLineFrom能不能添加roomNode作为子节点，如果能，就设置为父子关系
				if (currentRoomNodeGraph.roomNodeToDrawLineFrom.AddChildRoomNodeIDToRoomNode(roomNode.id))
				{
					roomNode.AddParentRoomNodeIDToRoomNode(currentRoomNodeGraph.roomNodeToDrawLineFrom.id);
				}
			}

			ClearLineDrag();
		}
	}

	/// <summary>
	/// 当用户松开右键时触发，重置连线状态
	/// </summary>
	private void ClearLineDrag()
	{
		currentRoomNodeGraph.linePosition = Vector2.zero;
		currentRoomNodeGraph.roomNodeToDrawLineFrom = null;
		GUI.changed = true;
	}

	/// <summary>
	/// 当用户在空白处按下左键时触发，取消所有房间节点的选中状态
	/// </summary>
	private void ClearAllSelectedRoomNodes()
	{
		foreach (RoomNodeSO roomNode in currentRoomNodeGraph.roomNodeList)
		{
			if (roomNode.isSelected)
			{
				roomNode.isSelected = false;

				GUI.changed = true;
			}
		}
	}

	/// <summary>
	/// 选中所有房间节点
	/// </summary>
	private void SelectAllRoomNodes()
	{
		foreach(RoomNodeSO roomNode in currentRoomNodeGraph.roomNodeList)
		{
			roomNode.isSelected = true;
			GUI.changed = true;
		}
	}

	/// <summary>
	/// 当用户按下右键时触发
	/// </summary>
	/// <param name="mousePosition"></param>
	private void ShowContextMenu(Vector2 mousePosition)
	{
		GenericMenu menu = new GenericMenu();
		///<summary>
		///new GUIContent()：菜单项上显示的文字内容
		///false：表示这个菜单项左侧不需要显示勾选标记
		///CreateRoomNode：当用户点击了这个菜单项，程序就会去执行下面定义的 CreateRoomNode 方法
		///mousePosition：传递给回调函数的数据，就是传递给 CreateRoomNode 方法的实参
		///</summary>
		menu.AddItem(new GUIContent("创建新的房间节点"), false, CreateRoomNode, mousePosition);
		menu.AddSeparator("");
		menu.AddItem(new GUIContent("选中所有房间节点"), false, SelectAllRoomNodes);

		menu.AddSeparator("");
		menu.AddItem(new GUIContent("删除选中的房间节点连接"), false, DeleteSelectedRoomNodeLinks);
		menu.AddSeparator("");
		menu.AddItem(new GUIContent("删除选中的房间节点"), false, DeleteSelectedRoomNodes);

		//创建上下文菜单
		menu.ShowAsContext();
	}
	/// <summary>
	/// GenericMenu 规定，如果要在点击菜单时传递自定义数据，回调方法必须且只能接受一个 object 类型的参数
	/// 在鼠标位置创建一个房间节点，默认类型为 none
	/// </summary>
	private void CreateRoomNode(object mousePositionObject)
	{
		if(currentRoomNodeGraph.roomNodeList.Count == 0)
		{
			CreateRoomNode(new Vector2(200,200), roomNodeTypeList.list.Find(x => x.isEntrance));
		}

		//x代表列表中的元素，=>表示满足后面的条件，x.isNone是具体的判断条件，list.Find方法会返回列表中第一个满足条件的元素
		CreateRoomNode(mousePositionObject, roomNodeTypeList.list.Find(x => x.isNone));
	}

	/// <summary>
	/// 在目标位置创建一个房间节点，类型由参数指定，实际创建节点的方法
	/// </summary>
	/// <param name="mousePositionObject"></param>
	/// <param name="roomNodeType"></param>
	private void CreateRoomNode(object mousePositionObject, RoomNodeTypeSO roomNodeType)
	{
		Vector2 mousePosition = (Vector2)mousePositionObject;

		//内存中创建一个新的 RoomNodeSO 实例，并把它添加到当前 RoomNodeGraphSO 的 roomNodeList 中。
		RoomNodeSO roomNode = ScriptableObject.CreateInstance<RoomNodeSO>();
		currentRoomNodeGraph.roomNodeList.Add(roomNode);

		//初始化这个新的 RoomNodeSO 实例，设置它的显示位置、所属的 RoomNodeGraphSO 和它的类型。
		roomNode.Initialise(new Rect(mousePosition, new Vector2(nodeWidth, nodeHeight)), currentRoomNodeGraph, roomNodeType);

		//将新创建的房间节点作为子资产（Sub-asset）写入硬盘，保存到当前的房间节点图资产内部。
		AssetDatabase.AddObjectToAsset(roomNode, currentRoomNodeGraph);
		
		AssetDatabase.SaveAssets();

		currentRoomNodeGraph.OnValidate();
	}

	///移除选中的父节点和子节点的连接
	///不能删除正在遍历列表中的元素是防止索引错误，因为删除元素会导致列表中的元素前移，索引也会相应改变。
	///所以这里用了倒序遍历，这样即使删除元素，前面的元素和索引都不会受到影响。
	private void DeleteSelectedRoomNodeLinks()
	{
		foreach (RoomNodeSO roomNode in currentRoomNodeGraph.roomNodeList)
		{
			if (roomNode.isSelected && roomNode.childRoomNodeIDList.Count > 0)
			{
				//遍历当前房间节点的子节点ID列表，找到对应的子节点，并删除它们之间的父子
				for (int i = roomNode.childRoomNodeIDList.Count - 1; i >= 0; i--)
				{
					//通过子节点ID列表中的ID在房间图字典里找到对应的子节点
					RoomNodeSO childRoomNode = currentRoomNodeGraph.GetRoomNode(roomNode.childRoomNodeIDList[i]);

					if (childRoomNode != null && childRoomNode.isSelected)
					{
						roomNode.RemoveChildRoomNodeIDFromRoomNode(childRoomNode.id);

						childRoomNode.RemoveParentRoomNodeIDFromRoomNode(roomNode.id);
					}
				}
			}
		}

		//删除连接后取消所有房间节点的选中状态，避免用户误操作。
		ClearAllSelectedRoomNodes();
	}


	/// <summary>
	/// 删除选中的房间节点
	/// 不应该删除正在遍历的列表中的元素
	///	</summary>
	private void DeleteSelectedRoomNodes()
	{
		Queue<RoomNodeSO> roomNodeDeletionQueue = new Queue<RoomNodeSO>();

		//遍历当前房间节点图的房间节点列表，把所有选中的房间节点（除了入口节点）添加到一个待删除的队列里。
		foreach (RoomNodeSO roomNode in currentRoomNodeGraph.roomNodeList)
		{
			if (roomNode.isSelected && !roomNode.roomNodeType.isEntrance)
			{
				roomNodeDeletionQueue.Enqueue(roomNode);

				//遍历当前房间的子节点ID列表，子节点删除父节点ID（当前节点ID）
				foreach (string childRoomNodeID in roomNode.childRoomNodeIDList)
				{
					RoomNodeSO childRoomNode = currentRoomNodeGraph.GetRoomNode(childRoomNodeID);

					if (childRoomNode != null)
					{
						childRoomNode.RemoveParentRoomNodeIDFromRoomNode(roomNode.id);
					}
				}

				//遍历当前房间的父节点ID列表，父节点删除子节点ID（当前节点ID）
				foreach (string parentRoomNodeID in roomNode.parentRoomNodeIDList)
				{
					RoomNodeSO parentRoomNode = currentRoomNodeGraph.GetRoomNode(parentRoomNodeID);

					if (parentRoomNode != null)
					{
						parentRoomNode.RemoveChildRoomNodeIDFromRoomNode(roomNode.id);
					}
				}
			}
			//遍历完后为一个独立的节点
		}

		while(roomNodeDeletionQueue.Count > 0)
		{
			RoomNodeSO roomNodeToDelete = roomNodeDeletionQueue.Dequeue();

			//从房间图字典里删除这个房间节点的ID和它对应的房间节点对象的键值对。
			currentRoomNodeGraph.roomNodeDictionary.Remove(roomNodeToDelete.id);

			//从房间节点列表里删除这个房间节点对象。
			currentRoomNodeGraph.roomNodeList.Remove(roomNodeToDelete);

			//从硬盘上删除这个房间节点对象，true表示允许销毁资源，false表示只能销毁场景中的对象，不能销毁资源。
			DestroyImmediate(roomNodeToDelete, true);

			AssetDatabase.SaveAssets();
		}

	}

	/// <summary>
	/// 在OnGUI中调用，遍历所有房间节点，并调用Draw绘制
	/// </summary>
	private void DrawRoomNodes()
	{
		//遍历所有房间节点，并调用Draw绘制
		foreach (RoomNodeSO roomNode in currentRoomNodeGraph.roomNodeList)
		{
			if(roomNode.isSelected)
			{
				roomNode.Draw(roomNodeSelectedStyle);
			}
			else
			{
				roomNode.Draw(roomNodeStyle);
			}
		}

		GUI.changed = true;
	}

	/// <summary>
	/// 在OnGUI中调用，绘制原点到终点的连线
	/// </summary>
	private void DrawDraggedLine()
	{
		if (currentRoomNodeGraph.linePosition != Vector2.zero)
		{
			Handles.DrawBezier(currentRoomNodeGraph.roomNodeToDrawLineFrom.rect.center,
				currentRoomNodeGraph.linePosition, currentRoomNodeGraph.roomNodeToDrawLineFrom.rect.center,
				currentRoomNodeGraph.linePosition, Color.white, null, connectingLineWidth);
		}
	}

	/// <summary>
	/// 在OnGUI方法里调用这个方法，遍历所有房间节点，找到它们的子节点，并在它们之间绘制连接线
	/// </summary>
	private void DrawRoomConnections()
	{
		//遍历所有房间节点，找到它们的子节点，并在它们之间绘制连接线。
		foreach (RoomNodeSO roomNode in currentRoomNodeGraph.roomNodeList)
		{
			//如果当前房间节点有子节点，就遍历它的子节点ID列表
			if (roomNode.childRoomNodeIDList.Count > 0)
			{
				//遍历当前房间节点所有子节点ID，找到对应的子节点，并调用DrawConnectionLine方法绘制连接线。
				foreach (string childRoomNodeID in roomNode.childRoomNodeIDList)
				{
					//先判断这个子节点ID在房间图字典里是否存在
					if (currentRoomNodeGraph.roomNodeDictionary.ContainsKey(childRoomNodeID))
					{
						DrawConnectionLine(roomNode, currentRoomNodeGraph.roomNodeDictionary[childRoomNodeID]);

						GUI.changed = true;
					}
				}
			}
		}
	}

	/// <summary>
	/// 在父节点和子节点之间绘制一条连接线，连接线的起点是父节点的中心，终点是子节点的中心。
	/// </summary>
	/// <param name="parentRoomNode"></param>
	/// <param name="childRoomNode"></param>
	private void DrawConnectionLine(RoomNodeSO parentRoomNode, RoomNodeSO childRoomNode)
	{
		Vector2 startPosition = parentRoomNode.rect.center;
		Vector2 endPosition = childRoomNode.rect.center;

		//计算中点
		Vector2 midPosition = (endPosition + startPosition) / 2.0f;

		//计算方向
		Vector2 direction = endPosition - startPosition;

		//中点加减法向量的方向向量再乘箭头长度得到两个尾部点坐标
		Vector2 arrowTailPoint1 = midPosition - new Vector2(-direction.y, direction.x).normalized * connectingLineArrowSize;
		Vector2 arrowTailPoint2 = midPosition + new Vector2(-direction.y, direction.x).normalized * connectingLineArrowSize;

		//箭头的头部点在中点的基础上沿着连接线的方向偏移一个 connectingLineArrowSize 的距离。
		Vector2 arrowHeadPoint = midPosition + direction.normalized * connectingLineArrowSize;

		Handles.DrawBezier(arrowHeadPoint, arrowTailPoint1, arrowHeadPoint, arrowTailPoint1, Color.white, null, connectingLineWidth);
		Handles.DrawBezier(arrowHeadPoint, arrowTailPoint2, arrowHeadPoint, arrowTailPoint2, Color.white, null, connectingLineWidth);

		Handles.DrawBezier(startPosition, endPosition, startPosition, endPosition, Color.white, null, connectingLineWidth);

		GUI.changed = true;
	}

	private void OnDestroy()
	{
		ClearAllSelectedRoomNodes();
	}
}
