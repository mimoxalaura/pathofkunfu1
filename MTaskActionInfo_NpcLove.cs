public class MTaskActionInfo_NpcLove : MTaskActionInfo
{
	public int npcIndex;

	public int value = 5;

	public MAssignLogical assignLogical;

	public MTaskActionInfo_NpcLove()
	{
		base.mTaskActionType = MTaskActionType.NpcLove;
	}

	public override void DoAction()
	{
		NPCData npcDataByIndex = MTaskManager.GetNpcDataByIndex(npcIndex);
		if (npcDataByIndex == null)
		{
			return;
		}
		switch (assignLogical)
		{
		case MAssignLogical.Change:
			npcDataByIndex.PlayerLove(value);
			break;
		case MAssignLogical.SetTo:
			npcDataByIndex.PlayerLove(value - npcDataByIndex.love);
			break;
		case MAssignLogical.LessThenSetTo:
			if (npcDataByIndex.love < value)
			{
				npcDataByIndex.PlayerLove(value - npcDataByIndex.love);
			}
			break;
		case MAssignLogical.GreaterThenSetTo:
			if (npcDataByIndex.love > value)
			{
				npcDataByIndex.PlayerLove(value - npcDataByIndex.love);
			}
			break;
		}
	}
}
