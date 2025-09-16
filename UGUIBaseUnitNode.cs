using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XNode;

public class UGUIBaseUnitNode : MonoBehaviour, IDragHandler, IEventSystemHandler
{
	[HideInInspector]
	public Node node;

	[HideInInspector]
	public RuntimeTaskGraph graph;

	public Text header;

	private List<UGUIPort> ports = new List<UGUIPort>();

	private void Awake()
	{
		ports.AddRange(GetComponentsInChildren<UGUIPort>());
	}

	public virtual void Start()
	{
		foreach (UGUIPort port in ports)
		{
			port.node = node;
		}
		if (node.indexOnGraph == 0)
		{
			header.text = "起始触发节点";
		}
		else
		{
			header.text = node.GetNodeName() + $"({node.indexOnGraph})";
		}
		SetPosition(node.position);
	}

	public virtual void UpdateGUI()
	{
	}

	private void LateUpdate()
	{
		foreach (UGUIPort port in ports)
		{
			if (port.activeConnection)
			{
				port.UpdateConnectionTransforms();
			}
		}
	}

	public UGUIPort GetPort(string name)
	{
		foreach (UGUIPort port in ports)
		{
			if (port.name == name)
			{
				return port;
			}
		}
		return null;
	}

	public void AddPort(UGUIPort uPort)
	{
		ports.Add(uPort);
	}

	public void RePosConnects()
	{
		foreach (UGUIPort port in ports)
		{
			_ = port;
		}
	}

	public void SetPosition(Vector2 pos)
	{
		pos.y = 0f - pos.y;
		base.transform.localPosition = pos;
	}

	public void SetName(string name)
	{
		header.text = name;
	}

	public void OnDrag(PointerEventData eventData)
	{
	}
}
