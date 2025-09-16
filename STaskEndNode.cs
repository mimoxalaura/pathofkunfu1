using System;
using UnityEngine;
using XNode;

[Serializable]
public class STaskEndNode : SNode
{
	public bool condition;

	public string title;

	public string desc;

	public bool isActive;

	public bool result;

	public MTaskTriggerInfo triggerInfo;

	public STaskEndNode()
	{
		nodeType = SNodeType.STaskEndNode;
	}

	public static implicit operator STaskEndNode(TaskEndNode xNode)
	{
		STaskEndNode sTaskEndNode = new STaskEndNode();
		sTaskEndNode.guid = xNode.guid;
		sTaskEndNode.indexOnGraph = xNode.indexOnGraph;
		sTaskEndNode.position = xNode.position;
		foreach (NodePort port in xNode.Ports)
		{
			SPort value = port;
			sTaskEndNode.ports.Add(port.fieldName, value);
		}
		sTaskEndNode.desc = xNode.desc;
		return sTaskEndNode;
	}

	public static implicit operator TaskEndNode(STaskEndNode sNode)
	{
		TaskEndNode xNode = ScriptableObject.CreateInstance(typeof(TaskEndNode)) as TaskEndNode;
		S2X(sNode, ref xNode);
		return xNode;
	}

	public static void S2X(STaskEndNode sNode, ref TaskEndNode xNode)
	{
		xNode.guid = sNode.guid;
		xNode.indexOnGraph = sNode.indexOnGraph;
		xNode.position = sNode.position;
		foreach (SPort value in sNode.ports.Values)
		{
			NodePort port = value;
			xNode.AddPort(port);
		}
		xNode.desc = sNode.desc;
	}
}
