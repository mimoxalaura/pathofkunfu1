using System;
using UnityEngine;
using XNode;

[Serializable]
public class STaskStartNode : SNode
{
	public bool open;

	public bool close;

	public bool condition;

	public string title;

	public string desc;

	public bool isActive;

	public bool showTriggerTip;

	public bool result;

	public MTaskTriggerInfo triggerInfo;

	public STaskStartNode()
	{
		nodeType = SNodeType.STaskStartNode;
		triggerInfo = new MTaskTriggerInfo();
	}

	public static implicit operator STaskStartNode(TaskStartNode xNode)
	{
		STaskStartNode sTaskStartNode = new STaskStartNode();
		sTaskStartNode.guid = xNode.guid;
		sTaskStartNode.indexOnGraph = xNode.indexOnGraph;
		sTaskStartNode.position = xNode.position;
		foreach (NodePort port in xNode.Ports)
		{
			SPort value = port;
			sTaskStartNode.ports.Add(port.fieldName, value);
		}
		sTaskStartNode.isActive = xNode.isActive;
		sTaskStartNode.showTriggerTip = xNode.showTriggerTip;
		sTaskStartNode.triggerInfo = xNode.triggerInfo;
		sTaskStartNode.condition = xNode.condition;
		sTaskStartNode.open = xNode.open;
		sTaskStartNode.close = xNode.close;
		sTaskStartNode.title = xNode.title;
		sTaskStartNode.desc = xNode.desc;
		sTaskStartNode.result = xNode.result;
		return sTaskStartNode;
	}

	public static implicit operator TaskStartNode(STaskStartNode sNode)
	{
		TaskStartNode xNode = ScriptableObject.CreateInstance(typeof(TaskStartNode)) as TaskStartNode;
		S2X(sNode, ref xNode);
		return xNode;
	}

	public static void S2X(STaskStartNode sNode, ref TaskStartNode xNode)
	{
		xNode.guid = sNode.guid;
		xNode.indexOnGraph = sNode.indexOnGraph;
		xNode.position = sNode.position;
		foreach (SPort value in sNode.ports.Values)
		{
			NodePort port = value;
			xNode.AddPort(port);
		}
		xNode.isActive = sNode.isActive;
		xNode.showTriggerTip = sNode.showTriggerTip;
		xNode.triggerInfo = sNode.triggerInfo;
		xNode.condition = sNode.condition;
		xNode.open = sNode.open;
		xNode.close = sNode.close;
		xNode.title = sNode.title;
		xNode.desc = sNode.desc;
		xNode.result = sNode.result;
	}
}
