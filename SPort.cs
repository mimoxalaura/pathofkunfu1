using System;
using System.Collections.Generic;
using XNode;

[Serializable]
public class SPort
{
	public NodePort port;

	public List<(string guid, string fieldName)> connectProts = new List<(string, string)>();

	public static implicit operator SPort(NodePort xPort)
	{
		SPort sPort = new SPort();
		sPort.port = xPort;
		foreach (NodePort connection in xPort.GetConnections())
		{
			sPort.connectProts.Add((connection.node.guid, connection.fieldName));
		}
		return sPort;
	}

	public static implicit operator NodePort(SPort sPort)
	{
		return sPort.port;
	}
}
