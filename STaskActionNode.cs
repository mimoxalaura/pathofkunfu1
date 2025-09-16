using System;
using System.Collections.Generic;
using UnityEngine;
using XNode;

[Serializable]
public class STaskActionNode : SNode
{
	public List<MTaskActionInfoHandle> mTaskActionInfoHandles;

	public STaskActionNode()
	{
		nodeType = SNodeType.STaskActionNode;
	}

	public static implicit operator STaskActionNode(TaskActionNode xNode)
	{
		STaskActionNode sTaskActionNode = new STaskActionNode();
		sTaskActionNode.guid = xNode.guid;
		sTaskActionNode.indexOnGraph = xNode.indexOnGraph;
		sTaskActionNode.position = xNode.position;
		foreach (NodePort port in xNode.Ports)
		{
			SPort value = port;
			sTaskActionNode.ports.Add(port.fieldName, value);
		}
		sTaskActionNode.mTaskActionInfoHandles = xNode.mTaskActionInfoHandles;
		return sTaskActionNode;
	}

	public static implicit operator TaskActionNode(STaskActionNode sNode)
	{
		TaskActionNode xNode = ScriptableObject.CreateInstance(typeof(TaskActionNode)) as TaskActionNode;
		S2X(sNode, ref xNode);
		return xNode;
	}

	public static void S2X(STaskActionNode sNode, ref TaskActionNode xNode)
	{
		xNode.guid = sNode.guid;
		xNode.indexOnGraph = sNode.indexOnGraph;
		xNode.position = sNode.position;
		foreach (SPort value in sNode.ports.Values)
		{
			NodePort port = value;
			xNode.AddPort(port);
		}
		xNode.mTaskActionInfoHandles = sNode.mTaskActionInfoHandles;
	}
}
