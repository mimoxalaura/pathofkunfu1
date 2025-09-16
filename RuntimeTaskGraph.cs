using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XNode;

public class RuntimeTaskGraph : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public static Vector2 graphScaleLimit = new Vector2(0.15f, 2f);

	[Header("Default Graph")]
	public TaskGraph graph_empty;

	[Header("Graph")]
	public TaskGraph graph;

	[Header("Prefabs")]
	public Connection runtimeConnectionPrefab;

	public UGUITaskStartNode runtimeTaskStartPrefab;

	public UGUITaskEndNode runtimeTaskEndPrefab;

	public UGUITaskActionNode runtimeTaskActionPrefab;

	public UGUITaskBranchNode runtimeTaskBranchPrefab;

	[Header("References")]
	public UGUIContextMenu graphContextMenu;

	public UGUIContextMenu nodeContextMenu;

	public UGUITooltip tooltip;

	private List<UGUIBaseUnitNode> nodes;

	public Transform nodeRoot;

	public Transform connectionRoot;

	public ScrollRect scrollRect { get; private set; }

	private void Awake()
	{
		scrollRect = GetComponentInChildren<ScrollRect>();
		scrollRect.onValueChanged.AddListener(OnScrollValueChanged);
		UGUIContextMenu uGUIContextMenu = graphContextMenu;
		uGUIContextMenu.onClickSpawn = (Action<Type, Vector2>)Delegate.Remove(uGUIContextMenu.onClickSpawn, new Action<Type, Vector2>(SpawnNode));
		UGUIContextMenu uGUIContextMenu2 = graphContextMenu;
		uGUIContextMenu2.onClickSpawn = (Action<Type, Vector2>)Delegate.Combine(uGUIContextMenu2.onClickSpawn, new Action<Type, Vector2>(SpawnNode));
		nodeRoot = scrollRect.content.Find("NodeRoot");
		connectionRoot = scrollRect.content.Find("ConnectionRoot");
	}

	private void Start()
	{
		SpawnGraph();
	}

	public void Refresh()
	{
		if (nodes != null)
		{
			Clear();
			SpawnGraph();
		}
	}

	public void Clear()
	{
		for (int num = nodes.Count - 1; num >= 0; num--)
		{
			UnityEngine.Object.Destroy(nodes[num].gameObject);
		}
		nodes.Clear();
	}

	public void RePosConnects()
	{
		if (nodes == null)
		{
			return;
		}
		foreach (UGUIBaseUnitNode node in nodes)
		{
			node.RePosConnects();
		}
	}

	public void SpawnGraph()
	{
		if (nodes != null)
		{
			nodes.Clear();
		}
		else
		{
			nodes = new List<UGUIBaseUnitNode>();
		}
		for (int i = 0; i < graph.nodes.Count; i++)
		{
			Node node = graph.nodes[i];
			CreateNode(node);
		}
	}

	private void CreateNode(Node node)
	{
		UGUIBaseUnitNode uGUIBaseUnitNode = null;
		if (node is TaskStartNode)
		{
			uGUIBaseUnitNode = UnityEngine.Object.Instantiate(runtimeTaskStartPrefab);
		}
		else if (node is TaskEndNode)
		{
			uGUIBaseUnitNode = UnityEngine.Object.Instantiate(runtimeTaskEndPrefab);
		}
		else if (node is TaskActionNode)
		{
			uGUIBaseUnitNode = UnityEngine.Object.Instantiate(runtimeTaskActionPrefab);
		}
		else if (node is TaskBranchNode)
		{
			uGUIBaseUnitNode = UnityEngine.Object.Instantiate(runtimeTaskBranchPrefab);
		}
		uGUIBaseUnitNode.transform.SetParent(nodeRoot);
		uGUIBaseUnitNode.transform.localScale = Vector3.one;
		uGUIBaseUnitNode.node = node;
		uGUIBaseUnitNode.graph = this;
		nodes.Add(uGUIBaseUnitNode);
	}

	private void OnAddNode(Node node)
	{
		CreateNode(node);
	}

	public void OnRemoveNode(Node node)
	{
		UGUIBaseUnitNode runtimeNode = GetRuntimeNode(node);
		nodes.Remove(runtimeNode);
		UnityEngine.Object.Destroy(runtimeNode.gameObject);
	}

	public UGUIBaseUnitNode GetRuntimeNode(Node node)
	{
		for (int i = 0; i < nodes.Count; i++)
		{
			if (nodes[i].node == node)
			{
				return nodes[i];
			}
		}
		return null;
	}

	public void SpawnNode(Type type, Vector2 position)
	{
		Node node = graph.AddNode(type);
		node.name = type.Name;
		node.position = position / nodeRoot.localScale.x;
		OnAddNode(node);
	}

	public void CopyNode(Node original)
	{
		Node node = graph.CopyNode(original);
		node.position = original.position + new Vector2(50f, 50f);
		OnAddNode(node);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			graphContextMenu.OpenAt(eventData.position);
		}
	}

	private void OnScrollValueChanged(Vector2 value)
	{
		Vector3 localPosition = scrollRect.content.localPosition;
		Rect rect = scrollRect.content.rect;
		float x = nodeRoot.localScale.x;
		x = (x - graphScaleLimit.x) / graphScaleLimit.x;
		localPosition.Set(Mathf.Clamp(localPosition.x, (0f - rect.xMax) * x, rect.xMax * x), Mathf.Clamp(localPosition.y, (0f - rect.yMax) * x, rect.yMax * x), localPosition.z);
		scrollRect.content.localPosition = localPosition;
	}
}
