using System.Collections.Generic;

public class MTaskData
{
	public string modGuid { get; set; } = string.Empty;

	public long updatedTime { get; set; }

	public bool finishNpcDataInit { get; set; }

	public Dictionary<string, MTaskNodeData> MTaskNodeDataDic { get; set; } = new Dictionary<string, MTaskNodeData>();

	public List<NPCData> NPCDataList { get; set; } = new List<NPCData>();

	public void AddMTaskNodeData(ModTaskUnitInfo taskInfo, TaskStartNode taskStartNode)
	{
		if (taskStartNode.guid != null && !MTaskNodeDataDic.ContainsKey(taskStartNode.guid))
		{
			MTaskNodeData mTaskNodeData = new MTaskNodeData();
			mTaskNodeData.taskGuid = taskInfo.guid;
			mTaskNodeData.startNodeGuid = taskStartNode.guid;
			mTaskNodeData.indexOnGraph = taskStartNode.indexOnGraph;
			mTaskNodeData.isActive = taskStartNode.isActive;
			MTaskNodeDataDic.Add(taskStartNode.guid, mTaskNodeData);
		}
	}
}
