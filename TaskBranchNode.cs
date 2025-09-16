using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using XNode;

[Serializable]
public class TaskBranchNode : Node
{
	public enum BranchType
	{
		Conditions,
		Battle,
		Lips
	}

	[Input(ShowBackingValue.Unconnected, ConnectionType.Multiple, TypeConstraint.None, false)]
	public bool prev;

	[Output(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.None, false)]
	public bool pTrue;

	[Output(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.None, false)]
	public bool pFalse;

	public BranchType branchType;

	[JsonIgnore]
	public bool isTrue;

	public List<MTaskConditionInfo> mTaskConditionInfos = new List<MTaskConditionInfo>();

	public MTaskActionInfo_Battle mTaskActionInfo_battle = new MTaskActionInfo_Battle();

	public MTaskActionInfo_Dialog mTaskActionInfo_dialogWithLips = new MTaskActionInfo_Dialog();

	public override string GetNodeName()
	{
		return "分支节点";
	}

	public override void OnCopy(Node original)
	{
		TaskBranchNode taskBranchNode = original as TaskBranchNode;
		mTaskConditionInfos = taskBranchNode.mTaskConditionInfos.Copy();
		mTaskActionInfo_battle = taskBranchNode.mTaskActionInfo_battle.Copy();
		mTaskActionInfo_dialogWithLips = taskBranchNode.mTaskActionInfo_dialogWithLips.Copy();
	}

	public override void OnSpawn()
	{
		mTaskConditionInfos.Add(MTaskConditionInfo.New(MTaskConditionType.RoleSex));
	}

	public override void OnDispose()
	{
	}

	public override object GetValue(NodePort port)
	{
		return false;
	}

	public override void Evolut(string inportName = null)
	{
		switch (branchType)
		{
		case BranchType.Conditions:
			isTrue = true;
			foreach (MTaskConditionInfo mTaskConditionInfo in mTaskConditionInfos)
			{
				bool flag = mTaskConditionInfo.CheckCondition();
				isTrue &= flag;
				if (!flag)
				{
					break;
				}
			}
			CheckNextNode();
			break;
		case BranchType.Battle:
			mTaskActionInfo_battle.DoAction();
			mTaskActionInfo_battle.callback_battleResult = delegate(bool succ)
			{
				isTrue = succ;
				CheckNextNode();
			};
			break;
		case BranchType.Lips:
			isTrue = true;
			mTaskActionInfo_dialogWithLips.DoAction();
			break;
		default:
			isTrue = true;
			CheckNextNode();
			break;
		}
	}

	private void CheckNextNode()
	{
		NodePort connection = GetPort("pTrue").Connection;
		NodePort connection2 = GetPort("pFalse").Connection;
		NodePort nodePort = (isTrue ? connection : connection2);
		if (nodePort == null)
		{
			MTaskManager.FinishMTaskNode(GamePlaySingleton<MTaskManager>.Instance.evolutingStartNode.guid);
			MTaskManager.ClearMTaskTriggerState();
		}
		else
		{
			nodePort.node?.Evolut(nodePort.fieldName);
		}
	}
}
