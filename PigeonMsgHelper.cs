using System.Collections.Generic;

public static class PigeonMsgHelper
{
	public static PigeonMsg SendPigeonMsg(PigeonMsg.Type type, string title, string content, NPCData senderNpcData = null)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		PigeonMsg pigeonMsg = new PigeonMsg
		{
			type = type,
			timeStamp = playerData.gameTime,
			isAlreadyRead = false,
			isShowInAlreadyReadTab = false,
			title = title,
			content = content
		};
		if (senderNpcData != null)
		{
			string text = null;
			Dictionary<string, List<int>> jiaoQing = Singleton<GDataManager>.Instance.playerData.JiaoQing;
			if (jiaoQing != null)
			{
				foreach (KeyValuePair<string, List<int>> item in jiaoQing)
				{
					foreach (int item2 in item.Value)
					{
						if (senderNpcData.jiaoQingId == item2)
						{
							text = Singleton<GDataManager>.Instance.dicFriendship[item.Key].txt;
							break;
						}
					}
					if (text != null)
					{
						break;
					}
				}
			}
			pigeonMsg.senderNpcData = new PigeonMsg.SenderNpcData(senderNpcData.jiaoQingId, senderNpcData.name, senderNpcData.avatarName, text, senderNpcData.love);
		}
		pigeonMsg.id = 0;
		do
		{
			pigeonMsg.id++;
		}
		while (playerData.pigeonMsgDict.ContainsKey(pigeonMsg.id));
		playerData.pigeonMsgDict.Add(pigeonMsg.id, pigeonMsg);
		UIWorldTime uI = UIManager.Instance.GetUI<UIWorldTime>();
		if (uI != null)
		{
			uI.PlayPigeonMsgAnim();
		}
		SoundManager.Instance.PlaySound("12062");
		return pigeonMsg;
	}

	public static void RemovePigeonMsg(PigeonMsg msg)
	{
		Singleton<GDataManager>.Instance.playerData.pigeonMsgDict.Remove(msg.id);
		GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.PigeonMsg);
	}

	public static PigeonMsg SendPigeonMsg(int dataId, NPCData npcData = null)
	{
		PigeonMsgData pigeonMsgData = Singleton<GDataManager>.Instance.pigeonMsgDataDict[dataId];
		npcData = npcData ?? FunTool.GetNpcData(pigeonMsgData.npcId);
		PigeonMsg.Type type = (PigeonMsg.Type)pigeonMsgData.type;
		List<(int, int)> awards = pigeonMsgData.GetAwards();
		PigeonMsg pigeonMsg = ((awards.Count != 0) ? SendPigeonMsgWithAwards(awards, pigeonMsgData.title, pigeonMsgData.content, npcData) : SendPigeonMsg(type, pigeonMsgData.title, pigeonMsgData.content, npcData));
		pigeonMsg.taskId = pigeonMsgData.taskId;
		return pigeonMsg;
	}

	public static PigeonMsg SendPigeonMsgWithAwards(List<(int itemId, int amount)> awards, string title, string content, NPCData senderNpcData = null)
	{
		PigeonMsg pigeonMsg = SendPigeonMsg(PigeonMsg.Type.GetAward, title, content, senderNpcData);
		pigeonMsg.getAwardParam = new GetAwardPigeonMsgParams
		{
			awardList = new List<GetAwardPigeonMsgParams.ItemPair>()
		};
		foreach (var award in awards)
		{
			pigeonMsg.getAwardParam.awardList.Add(new GetAwardPigeonMsgParams.ItemPair(award.itemId, award.amount));
		}
		return pigeonMsg;
	}

	public static PigeonMsg SendPigeonMsgWithKillerOrgTask(KillerOrgTask task, string title, string content, NPCData senderNpcData = null)
	{
		PigeonMsg pigeonMsg = SendPigeonMsg(PigeonMsg.Type.KillerOrgTask, title, content, senderNpcData);
		pigeonMsg.killerOrgTaskParam = new KillerOrgTaskPigeonMsgParams();
		pigeonMsg.killerOrgTaskParam.task = task;
		return pigeonMsg;
	}
}
