using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using XNode;

public class UGUIPort : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
	public string fieldName;

	[HideInInspector]
	public Node node;

	private Connection tempConnection;

	private NodePort startPort;

	private RuntimeTaskGraph graph;

	private Vector2 startPos;

	private GameObject g_select;

	[SerializeField]
	private List<Connection> connections = new List<Connection>();

	public bool activeConnection = true;

	private NodePort port => node.GetPort(fieldName);

	private void Awake()
	{
		g_select = base.transform.Find("select")?.gameObject;
	}

	private void Start()
	{
		port.activeConnection = activeConnection;
		graph = GetComponentInParent<RuntimeTaskGraph>();
		if (port.IsOutput && port.IsConnected)
		{
			for (int i = 0; i < port.ConnectionCount; i++)
			{
				AddConnection();
			}
		}
	}

	private void Reset()
	{
		fieldName = base.name;
	}

	private void OnDestroy()
	{
		for (int num = connections.Count - 1; num >= 0; num--)
		{
			Object.Destroy(connections[num].gameObject);
		}
		connections.Clear();
	}

	public void SetOnSelect(bool state)
	{
		if (g_select != null)
		{
			g_select.SetActive(state);
		}
	}

	public void SetActiveConnection(bool state)
	{
		port.activeConnection = (activeConnection = state);
		for (int num = connections.Count - 1; num >= 0; num--)
		{
			connections[num].gameObject.SetActive(state);
		}
	}

	public void UpdateConnectionTransforms()
	{
		if (graph == null || port == null || port.IsInput)
		{
			return;
		}
		while (connections.Count < port.ConnectionCount)
		{
			AddConnection();
		}
		while (connections.Count > port.ConnectionCount)
		{
			Object.Destroy(connections[0].gameObject);
			connections.RemoveAt(0);
		}
		for (int i = 0; i < port.ConnectionCount; i++)
		{
			NodePort connection = port.GetConnection(i);
			UGUIBaseUnitNode runtimeNode = graph.GetRuntimeNode(connection.node);
			if (!runtimeNode)
			{
				Debug.LogWarning(connection.node.name + " node not found", this);
			}
			UGUIPort uGUIPort = runtimeNode.GetPort(connection.fieldName);
			if (!uGUIPort)
			{
				Debug.LogWarning(connection.fieldName + " not found", this);
			}
			else if (!connections[i].IsDraging)
			{
				connections[i].SetPosition(base.transform.position, uGUIPort.transform.position);
			}
		}
	}

	private void AddConnection()
	{
		Connection connection = Object.Instantiate(graph.runtimeConnectionPrefab);
		connection.transform.SetParent(graph.connectionRoot);
		connections.Add(connection);
		connection.uGUIPort_src = this;
		NodePort connection2 = port.GetConnection(connections.Count - 1);
		UGUIPort uGUIPort_dest = graph.GetRuntimeNode(connection2.node)?.GetPort(connection2.fieldName);
		connection.uGUIPort_dest = uGUIPort_dest;
	}

	public NodePort GetPort()
	{
		return port;
	}

	public RuntimeTaskGraph GetGraph()
	{
		return graph;
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (port.IsOutput)
		{
			tempConnection = Object.Instantiate(graph.runtimeConnectionPrefab);
			tempConnection.transform.SetParent(graph.scrollRect.content);
			tempConnection.SetPosition(base.transform.position, eventData.position);
			startPos = base.transform.position;
			startPort = port;
		}
		else if (port.IsConnected)
		{
			NodePort nodePort = port.ActiveConnection;
			Debug.Log("has " + port.ConnectionCount + " connections");
			UGUIPort uGUIPort = graph.GetRuntimeNode(nodePort.node).GetPort(nodePort.fieldName);
			nodePort.Disconnect(port);
			tempConnection = Object.Instantiate(graph.runtimeConnectionPrefab);
			tempConnection.transform.SetParent(graph.scrollRect.content);
			tempConnection.SetPosition(uGUIPort.transform.position, eventData.position);
			startPos = uGUIPort.transform.position;
			startPort = uGUIPort.port;
			graph.GetRuntimeNode(node)?.UpdateGUI();
		}
		if (tempConnection != null)
		{
			tempConnection.SetIsTemp(state: true);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!(tempConnection == null))
		{
			tempConnection.SetPosition(startPos, eventData.position);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (!(tempConnection == null))
		{
			UGUIPort uGUIPort = FindPortInStack(eventData.hovered);
			if ((bool)uGUIPort)
			{
				startPort.Connect(uGUIPort.port);
				graph.GetRuntimeNode(uGUIPort.node)?.UpdateGUI();
			}
			else
			{
				Debug.LogWarning("no tempHovered");
			}
			if (tempConnection != null)
			{
				tempConnection.SetIsTemp(state: false);
			}
			Object.Destroy(tempConnection.gameObject);
		}
	}

	public static UGUIPort FindPortInStack(List<GameObject> stack)
	{
		for (int i = 0; i < stack.Count; i++)
		{
			UGUIPort component = stack[i].GetComponent<UGUIPort>();
			if ((bool)component)
			{
				return component;
			}
		}
		return null;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		SetOnSelect(state: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		SetOnSelect(state: false);
	}
}
