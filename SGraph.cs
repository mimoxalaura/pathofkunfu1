using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using XNode;

[Serializable]
public class SGraph
{
	[JsonConverter(typeof(PolyListJsonConverter<SNode>))]
	public List<SNode> nodes = new List<SNode>();

	public SGraph()
	{
		nodes = new List<SNode>();
	}

	public static implicit operator SGraph(TaskGraph xGraph)
	{
		SGraph sGraph = new SGraph();
		for (int i = 0; i < xGraph.nodes.Count; i++)
		{
			Node node = xGraph.nodes[i];
			if (node is TaskStartNode)
			{
				STaskStartNode item = node as TaskStartNode;
				sGraph.nodes.Add(item);
			}
			else if (node is TaskActionNode)
			{
				STaskActionNode item2 = node as TaskActionNode;
				sGraph.nodes.Add(item2);
			}
			else if (node is TaskBranchNode)
			{
				STaskBranchNode item3 = node as TaskBranchNode;
				sGraph.nodes.Add(item3);
			}
			else if (node is TaskEndNode)
			{
				STaskEndNode item4 = node as TaskEndNode;
				sGraph.nodes.Add(item4);
			}
		}
		return sGraph;
	}

	public static implicit operator TaskGraph(SGraph sGraph)
	{
		TaskGraph xGraph = ScriptableObject.CreateInstance(typeof(TaskGraph)) as TaskGraph;
		S2X(sGraph, ref xGraph);
		return xGraph;
	}

	public static void S2X(SGraph sGraph, ref TaskGraph xGraph)
	{
		xGraph.nodes.Clear();
		for (int i = 0; i < sGraph.nodes.Count; i++)
		{
			SNode sNode = sGraph.nodes[i];
			if (sNode is STaskStartNode)
			{
				TaskStartNode xNode = xGraph.AddNode<TaskStartNode>();
				STaskStartNode.S2X(sNode as STaskStartNode, ref xNode);
			}
			else if (sNode is STaskActionNode)
			{
				TaskActionNode xNode2 = xGraph.AddNode<TaskActionNode>();
				STaskActionNode.S2X(sNode as STaskActionNode, ref xNode2);
			}
			else if (sNode is STaskBranchNode)
			{
				TaskBranchNode xNode3 = xGraph.AddNode<TaskBranchNode>();
				STaskBranchNode.S2X(sNode as STaskBranchNode, ref xNode3);
			}
			else if (sNode is STaskEndNode)
			{
				TaskEndNode xNode4 = xGraph.AddNode<TaskEndNode>();
				STaskEndNode.S2X(sNode as STaskEndNode, ref xNode4);
			}
		}
		for (int j = 0; j < sGraph.nodes.Count; j++)
		{
			SNode sNode2 = sGraph.nodes[j];
			Node node = xGraph.nodes[j];
			foreach (NodePort port2 in node.Ports)
			{
				port2.ReBindNode(node);
				if (!sNode2.ports.TryGetValue(port2.fieldName, out var value))
				{
					continue;
				}
				foreach (var item in value.connectProts)
				{
					Node node2 = xGraph.nodes.Find((Node d) => d.guid == item.guid);
					if (!(node2 == null))
					{
						NodePort port = node2.GetPort(item.fieldName);
						if (port != null && port != port2 && !port2.IsConnectedTo(port))
						{
							port2.Connect(port);
						}
					}
				}
			}
		}
	}
}
