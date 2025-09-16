using System;
using System.Collections.Generic;
using UnityEngine;
using XNode;

[Serializable]
public class STaskBranchNode : SNode
{
	public TaskBranchNode.BranchType branchType { get; set; }

	public List<MTaskConditionInfo> mTaskConditionInfos { get; set; }

	public MTaskActionInfo_Battle mTaskActionInfo_battle { get; set; }

	public MTaskActionInfo_Dialog mTaskActionInfo_dialogWithLips { get; set; }

	public STaskBranchNode()
	{
		nodeType = SNodeType.STaskBranchNode;
	}

	public static implicit operator STaskBranchNode(TaskBranchNode xNode)
	{
		STaskBranchNode sTaskBranchNode = new STaskBranchNode();
		sTaskBranchNode.guid = xNode.guid;
		sTaskBranchNode.indexOnGraph = xNode.indexOnGraph;
		sTaskBranchNode.position = xNode.position;
		foreach (NodePort port in xNode.Ports)
		{
			SPort value = port;
			sTaskBranchNode.ports.Add(port.fieldName, value);
		}
		sTaskBranchNode.branchType = xNode.branchType;
		sTaskBranchNode.mTaskConditionInfos = xNode.mTaskConditionInfos;
		sTaskBranchNode.mTaskActionInfo_battle = xNode.mTaskActionInfo_battle;
		sTaskBranchNode.mTaskActionInfo_dialogWithLips = xNode.mTaskActionInfo_dialogWithLips;
		return sTaskBranchNode;
	}

	public static implicit operator TaskBranchNode(STaskBranchNode sNode)
	{
		TaskBranchNode xNode = ScriptableObject.CreateInstance(typeof(TaskBranchNode)) as TaskBranchNode;
		S2X(sNode, ref xNode);
		return xNode;
	}

	public static void S2X(STaskBranchNode sNode, ref TaskBranchNode xNode)
	{
		xNode.guid = sNode.guid;
		xNode.indexOnGraph = sNode.indexOnGraph;
		xNode.position = sNode.position;
		foreach (SPort value in sNode.ports.Values)
		{
			NodePort port = value;
			xNode.AddPort(port);
		}
		xNode.branchType = sNode.branchType;
		xNode.mTaskConditionInfos = sNode.mTaskConditionInfos;
		xNode.mTaskActionInfo_battle = sNode.mTaskActionInfo_battle ?? new MTaskActionInfo_Battle();
		xNode.mTaskActionInfo_dialogWithLips = sNode.mTaskActionInfo_dialogWithLips ?? new MTaskActionInfo_Dialog();
		foreach (MTaskLipsInfo lip in xNode.mTaskActionInfo_dialogWithLips.lips)
		{
			lip.BindPort(xNode);
		}
	}
}
