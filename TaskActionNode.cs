using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using XNode;

[Serializable]
public class TaskActionNode : Node
{
	[Input(ShowBackingValue.Unconnected, ConnectionType.Multiple, TypeConstraint.None, false)]
	public bool prev;

	[Output(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.None, false)]
	public bool next;

	public List<MTaskActionInfoHandle> mTaskActionInfoHandles = new List<MTaskActionInfoHandle>();

	public override string GetNodeName()
	{
		return "动作节点";
	}

	public override void OnCopy(Node original)
	{
		TaskActionNode taskActionNode = original as TaskActionNode;
		mTaskActionInfoHandles = taskActionNode.mTaskActionInfoHandles.Copy();
	}

	public override void OnSpawn()
	{
		MTaskActionInfoHandle item = new MTaskActionInfoHandle();
		mTaskActionInfoHandles.Add(item);
	}

	public override void OnDispose()
	{
	}

	public override object GetValue(NodePort port)
	{
		bool inputValue = GetInputValue("prev", prev);
		if (port.fieldName == "next")
		{
			return inputValue;
		}
		return false;
	}

	public override void Evolut(string inportName = null)
	{
		DoActions().Forget();
	}

	private async UniTask DoActions()
	{
		foreach (MTaskActionInfoHandle handle in mTaskActionInfoHandles)
		{
			if (handle.mTaskActionType == MTaskActionType.Dialog)
			{
				await WaitDialogContinue();
			}
			if (UIManager.Instance?.GetUI<UIMain>() == null)
			{
				return;
			}
			if (handle.timming == MActionTimming.Immediately)
			{
				handle.mTaskActionInfo.DoAction();
			}
			else if (handle.timming == MActionTimming.DialogPlayEnd)
			{
				WaitDialogContentPlayEndDo(delegate
				{
					handle.mTaskActionInfo.DoAction();
				}).Forget();
			}
		}
		await WaitDialogContinue();
		CheckNextNode();
	}

	private async UniTask WaitDialogContinue()
	{
		await UniTask.WaitUntil(delegate
		{
			UIMain uIMain = UIManager.Instance?.GetUI<UIMain>();
			return uIMain == null || uIMain.m_npcTalk == null || uIMain.m_npcTalk.CanPlayNextMTaskDialog();
		});
	}

	private async UniTask WaitDialogContentPlayEnd()
	{
		await UniTask.WaitUntil(delegate
		{
			UIMain uIMain = UIManager.Instance?.GetUI<UIMain>();
			return uIMain == null || uIMain.m_npcTalk == null || uIMain.m_npcTalk.IsContentPlayEnd();
		});
	}

	private async UniTask WaitDialogContentPlayEndDo(Action action)
	{
		await WaitDialogContentPlayEnd();
		action?.Invoke();
	}

	private void CheckNextNode()
	{
		NodePort connection = GetPort("next").Connection;
		if (connection == null)
		{
			MTaskManager.FinishMTaskNode(GamePlaySingleton<MTaskManager>.Instance.evolutingStartNode.guid);
			UIManager.Instance.GetUI<UIMain>().m_npcTalk.CloseUI();
			MTaskManager.ClearMTaskTriggerState();
		}
		else
		{
			connection.node?.Evolut(connection.fieldName);
		}
	}
}
