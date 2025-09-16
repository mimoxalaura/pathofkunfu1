using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using XNode;

public class MTaskLipsInfo
{
	public string name = "选项";

	public List<MTaskConditionInfo> conditionList_show = new List<MTaskConditionInfo>();

	public List<MTaskConditionInfo> conditionList_do = new List<MTaskConditionInfo>();

	[JsonIgnore]
	public NodePort port;

	public string guid { get; set; }

	public MTaskLipsInfo()
	{
		if (guid == null)
		{
			guid = Guid.NewGuid().ToString("N");
		}
	}

	public NodePort BindPort(Node node)
	{
		if (port != null)
		{
			return port;
		}
		port = node.GetPort(guid);
		if (port == null)
		{
			port = node.AddDynamicOutput(typeof(bool), Node.ConnectionType.Override, Node.TypeConstraint.None, guid);
		}
		return port;
	}

	public bool CheckLipsConditon_Show()
	{
		foreach (MTaskConditionInfo item in conditionList_show)
		{
			if (!item.CheckCondition())
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckLipsConditon_Do(out string falseTip)
	{
		falseTip = string.Empty;
		foreach (MTaskConditionInfo item in conditionList_do)
		{
			if (!item.CheckCondition())
			{
				falseTip = item.falseTip;
				return false;
			}
		}
		return true;
	}

	public Action GetAction()
	{
		return CheckNextNode;
	}

	private void CheckNextNode()
	{
		NodePort nodePort = port?.Connection;
		if (nodePort == null)
		{
			MTaskManager.FinishMTaskNode(GamePlaySingleton<MTaskManager>.Instance.evolutingStartNode.guid);
			MTaskManager.ClearMTaskTriggerState();
		}
		else
		{
			UIManager.Instance.GetUI<UIMain>().m_npcTalk.CloseUI();
			UIManager.Instance.GetUI<UIMain>().m_npcTalk.NextMTaskDialog();
			nodePort.node?.Evolut(nodePort.fieldName);
		}
	}
}
