using System.Collections.Generic;

public class MTaskActionInfo_Dialog : MTaskActionInfo
{
	public int npcIndex;

	public string dialogContent = "对白内容";

	public List<MTaskLipsInfo> lips = new List<MTaskLipsInfo>();

	public MTaskActionInfo_Dialog()
	{
		base.mTaskActionType = MTaskActionType.Dialog;
	}

	public override void DoAction()
	{
		NPCData npcDataByIndex = MTaskManager.GetNpcDataByIndex(npcIndex);
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (!(uI == null))
		{
			uI.m_npcTalk.SetUiData(npcDataByIndex, npcDataByIndex?.entity);
			uI.m_npcTalk.ShowMTaskDialog(npcDataByIndex, dialogContent, lips);
		}
	}
}
