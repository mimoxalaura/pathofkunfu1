using System;
using XNode;

[Serializable]
public class TaskEndNode : Node
{
	[Input(ShowBackingValue.Unconnected, ConnectionType.Multiple, TypeConstraint.None, false)]
	public bool prev = true;

	public string desc;

	public override void OnCopy(Node original)
	{
	}

	public override void OnSpawn()
	{
	}

	public override void OnDispose()
	{
	}

	public override string GetNodeName()
	{
		return "终止节点";
	}

	public override object GetValue(NodePort port)
	{
		bool inputValue = GetInputValue("prev", prev);
		if (port.fieldName == "prev")
		{
			return inputValue;
		}
		return false;
	}

	public override void Evolut(string inportName = null)
	{
		MTaskManager.EndMTask(GamePlaySingleton<MTaskManager>.Instance.evolutingStartNode.guid);
		MTaskManager.ClearMTaskTriggerState();
		UIManager.Instance.GetUI<UIMain>().m_npcTalk.CloseUI();
	}
}
