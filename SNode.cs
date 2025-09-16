using System;
using System.Collections.Generic;

[Serializable]
public class SNode
{
	public enum SNodeType
	{
		STaskStartNode,
		STaskActionNode,
		STaskBranchNode,
		STaskEndNode
	}

	public string guid;

	public SNodeType nodeType;

	public int indexOnGraph;

	public SVector2 position;

	public Dictionary<string, SPort> ports = new Dictionary<string, SPort>();
}
