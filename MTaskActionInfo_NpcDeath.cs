using GProject.Data;

public class MTaskActionInfo_NpcDeath : MTaskActionInfo
{
	public int npcIndex;

	public MTaskActionInfo_NpcDeath()
	{
		base.mTaskActionType = MTaskActionType.NpcDeath;
	}

	public override void DoAction()
	{
		NPCData npcDataByIndex = MTaskManager.GetNpcDataByIndex(npcIndex);
		if (npcDataByIndex != null)
		{
			npcDataByIndex.Kill();
			TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(npcDataByIndex.touchId);
			if (touchDataById != null)
			{
				touchDataById.status = NPCStatus.死亡状态;
			}
		}
	}
}
