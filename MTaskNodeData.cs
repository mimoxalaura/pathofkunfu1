using XNode;

public class MTaskNodeData
{
	public int indexOnGraph { get; set; }

	public string taskGuid { get; set; }

	public string startNodeGuid { get; set; }

	public bool isActive { get; set; }

	public bool isFinish { get; set; }

	public bool isTaskEnd { get; set; }

	public TaskGraph GetTaskGraph()
	{
		Mod_Task currActiveMainTaskMod = Mod_Task.CurrActiveMainTaskMod;
		if (currActiveMainTaskMod == null)
		{
			return null;
		}
		foreach (ModTaskUnitInfo taskUnitInfo in currActiveMainTaskMod.TaskUnitInfos)
		{
			if (taskUnitInfo.guid == taskGuid)
			{
				return taskUnitInfo.taskGraph;
			}
		}
		return null;
	}

	public TaskStartNode GetTaskStartNode()
	{
		TaskGraph taskGraph = GetTaskGraph();
		if (taskGraph == null)
		{
			return null;
		}
		foreach (Node node in taskGraph.nodes)
		{
			if (node.guid == startNodeGuid)
			{
				return node as TaskStartNode;
			}
		}
		return null;
	}
}
