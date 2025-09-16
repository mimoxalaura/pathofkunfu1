public class MTaskActionInfo_Partner : MTaskActionInfo
{
	public int npcIndex;

	public int state;

	public MTaskActionInfo_Partner()
	{
		base.mTaskActionType = MTaskActionType.Partner;
	}

	public override void DoAction()
	{
		NPCData npcDataByIndex = MTaskManager.GetNpcDataByIndex(npcIndex);
		if (npcDataByIndex != null)
		{
			if (npcDataByIndex.love < 50)
			{
				npcDataByIndex.PlayerLoveToValue(50);
			}
			Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npcDataByIndex.id, state == 0, npcDataByIndex, null, isJqInTeam: true, donotChangeLove: true);
			UIManager.Instance.ShowGetItemAddToList(null, npcDataByIndex.name + "加入队伍", 0L);
		}
	}
}
