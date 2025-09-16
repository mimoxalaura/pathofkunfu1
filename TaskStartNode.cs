using System;
using System.Runtime.CompilerServices;
using XNode;

[Serializable]
public class TaskStartNode : Node, IMTaskTriggerable
{
	[Input(ShowBackingValue.Unconnected, ConnectionType.Multiple, TypeConstraint.None, false)]
	public bool condition = true;

	[Input(ShowBackingValue.Always, ConnectionType.Multiple, TypeConstraint.None, false)]
	public bool open;

	[Input(ShowBackingValue.Always, ConnectionType.Multiple, TypeConstraint.None, false)]
	public bool close;

	public string title;

	public string desc;

	[Output(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.None, false)]
	public bool result;

	public bool isActive { get; set; } = true;

	public bool showTriggerTip { get; set; } = true;

	public MTaskTriggerInfo triggerInfo { get; set; }

	public override void OnCopy(Node original)
	{
		TaskStartNode taskStartNode = original as TaskStartNode;
		triggerInfo = taskStartNode.triggerInfo.Copy();
	}

	public override void OnSpawn()
	{
		triggerInfo = new MTaskTriggerInfo();
	}

	public override void OnDispose()
	{
	}

	public override string GetNodeName()
	{
		return "触发节点";
	}

	public override object GetValue(NodePort port)
	{
		bool inputValue = GetInputValue("condition", condition);
		if (port.fieldName == "result")
		{
			return inputValue;
		}
		return false;
	}

	public override void OnCreateConnection(NodePort from, NodePort to)
	{
	}

	public override void OnRemoveConnection(NodePort port)
	{
	}

	public bool CanTrigger()
	{
		if (!MTaskManager.IsMTaskNodeActive(base.guid))
		{
			return false;
		}
		if (MTaskManager.IsFinishMTaskNode(base.guid))
		{
			return false;
		}
		if (MTaskManager.IsEndMTask(base.guid))
		{
			return false;
		}
		return true;
	}

	public override void Evolut(string inportName = null)
	{
		if (inportName != null)
		{
			MTaskManager.FinishMTaskNode(GamePlaySingleton<MTaskManager>.Instance.evolutingStartNode.guid);
			MTaskManager.ClearMTaskTriggerState();
			UIManager.Instance.GetUI<UIMain>().m_npcTalk.CloseUI();
			if (inportName.Equals("open"))
			{
				MTaskManager.SetMTaskNodeActive(base.guid, state: true);
			}
			if (inportName.Equals("close"))
			{
				MTaskManager.SetMTaskNodeActive(base.guid, state: false);
			}
		}
		else if (!(GamePlaySingleton<MTaskManager>.Instance.evolutingStartNode != null))
		{
			GamePlaySingleton<MTaskManager>.Instance.evolutingStartNode = this;
			MTaskManager.blockNormalNpcClick = true;
			NodePort connection = GetPort("result").Connection;
			if (connection == null)
			{
				MTaskManager.FinishMTaskNode(base.guid);
				MTaskManager.ClearMTaskTriggerState();
			}
			else
			{
				connection.node?.Evolut();
			}
		}
	}

	[SpecialName]
	string IMTaskTriggerable.get_guid()
	{
		return base.guid;
	}

	[SpecialName]
	void IMTaskTriggerable.set_guid(string value)
	{
		base.guid = value;
	}
}
