public class MTaskActionInfo_JiaoQing : MTaskActionInfo
{
	public int index_src = 1;

	public int index_dest;

	public int jiaoQing = 10;

	public MRelationLogical relationLogical;

	public bool both;

	public MTaskActionInfo_JiaoQing()
	{
		base.mTaskActionType = MTaskActionType.JiaoQing;
	}

	public override void DoAction()
	{
		if (index_src == index_dest)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		IJiaoQingable jiaoQingable;
		if (index_src != 0)
		{
			IJiaoQingable npcDataByIndex = MTaskManager.GetNpcDataByIndex(index_src - 1);
			jiaoQingable = npcDataByIndex;
		}
		else
		{
			IJiaoQingable npcDataByIndex = playerData;
			jiaoQingable = npcDataByIndex;
		}
		IJiaoQingable jiaoQingable2 = jiaoQingable;
		IJiaoQingable jiaoQingable3;
		if (index_dest != 0)
		{
			IJiaoQingable npcDataByIndex = MTaskManager.GetNpcDataByIndex(index_dest - 1);
			jiaoQingable3 = npcDataByIndex;
		}
		else
		{
			IJiaoQingable npcDataByIndex = playerData;
			jiaoQingable3 = npcDataByIndex;
		}
		IJiaoQingable jiaoQingable4 = jiaoQingable3;
		if (jiaoQingable2 == null || jiaoQingable4 == null)
		{
			return;
		}
		if (relationLogical == MRelationLogical.Add)
		{
			jiaoQingable2.AddJiaoQing((JiaoQinType)jiaoQing, jiaoQingable4.jiaoQingId);
			if (both)
			{
				jiaoQingable4.AddJiaoQing((JiaoQinType)jiaoQing, jiaoQingable2.jiaoQingId);
			}
		}
		else
		{
			jiaoQingable2.RemoveJiaoQing((JiaoQinType)jiaoQing, jiaoQingable4.jiaoQingId);
			if (both)
			{
				jiaoQingable4.RemoveJiaoQing((JiaoQinType)jiaoQing, jiaoQingable2.jiaoQingId);
			}
		}
	}
}
