using System.Collections.Generic;
using GProject;
using Newtonsoft.Json;

public class GangTask
{
	public enum State
	{
		NotGet,
		Doing,
		Success,
		Failed
	}

	public enum Type
	{
		KillNpc = 1,
		DefeatNpc,
		KidnapNpc,
		CollectItem,
		GivePresentNpc
	}

	public struct Param
	{
		public int npcId;

		public int itemId;

		public int itemNum;
	}

	public int id;

	public int gangId;

	public int dataId;

	public string name;

	public string desc;

	public long faildTimeStamp;

	public State state;

	public Type type;

	public Param param;

	public bool isRankUp;

	[JsonIgnore]
	public GangTaskData Data
	{
		get
		{
			Singleton<GDataManager>.Instance.m_gangTaskDataDic.TryGetValue(dataId, out var value);
			return value;
		}
	}

	public override string ToString()
	{
		return name;
	}

	public void OnGet()
	{
		state = State.Doing;
		if (Data.time != 0)
		{
			faildTimeStamp = WorldTime.GetGameTimeStampByAddTime(0, 0, 0, Data.time);
		}
		switch (type)
		{
		case Type.KidnapNpc:
			Singleton<GDataManager>.Instance.playerData.AddItem(908175, 1L);
			break;
		case Type.CollectItem:
			CheckItem();
			break;
		}
	}

	public bool CheckItem()
	{
		int itemId = param.itemId;
		int itemNum = param.itemNum;
		bool num = Singleton<GDataManager>.Instance.playerData.HaveItem(itemId, itemNum);
		if (num)
		{
			Success();
			return num;
		}
		state = State.Doing;
		return num;
	}

	public void OnNpcDestroy(NPCData npcData, out bool needRemove)
	{
		needRemove = false;
		if (npcData.jiaoQingId != param.npcId)
		{
			return;
		}
		if (state == State.NotGet)
		{
			int taskTargetNpcId = GamePlaySingleton<GangManager>.Instance.GetTaskTargetNpcId(gangId, type, Data.rank);
			if (taskTargetNpcId != 0 && FunTool.GetNpcData(taskTargetNpcId) != null)
			{
				param.npcId = taskTargetNpcId;
			}
			else
			{
				needRemove = true;
			}
		}
		else if (state == State.Doing)
		{
			switch (type)
			{
			case Type.KillNpc:
				Success();
				break;
			case Type.DefeatNpc:
			case Type.KidnapNpc:
				Failed();
				break;
			}
		}
	}

	public void OnRebelBattleEnd(NPCData npcData, bool isWin)
	{
		if (state == State.Doing && type == Type.DefeatNpc && npcData.jiaoQingId == param.npcId && isWin)
		{
			Success();
		}
	}

	public void OnAddItem(int itemId)
	{
		if (state == State.Doing && type == Type.CollectItem && itemId == param.itemId)
		{
			CheckItem();
		}
	}

	public void OnGiveRoleItem(List<IStealble> items, NPCData npcData)
	{
		if (state == State.Doing && type == Type.GivePresentNpc && npcData.jiaoQingId == param.npcId)
		{
			Success();
		}
	}

	public void OnStealWuXueOrJiYiSuccess(NPCData npcData)
	{
		if (state == State.Doing && type == Type.KidnapNpc && npcData.jiaoQingId == param.npcId)
		{
			Success();
		}
	}

	private void Success()
	{
		state = State.Success;
		GetAward();
	}

	public void Failed()
	{
		state = State.Failed;
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GangTaskFailedTips");
		UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
		GetAward();
	}

	public void GetAward()
	{
		if (state == State.Success)
		{
			Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_BangGx, Data.award);
			Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_XiuWei, Data.award_xiuwei);
		}
		else
		{
			_ = state;
			_ = 3;
		}
		if (type == Type.CollectItem)
		{
			MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.GetMyItemData(param.itemId);
			if (myItemData != null)
			{
				Singleton<GDataManager>.Instance.playerData.RemoveItemNew(myItemData, param.itemNum);
			}
			else
			{
				for (int i = 0; i < param.itemNum; i++)
				{
					MyEuipData myEuipData = Singleton<GDataManager>.Instance.playerData.GetMyEuipData(param.itemId);
					Singleton<GDataManager>.Instance.playerData.RemoveItemNew(myEuipData);
				}
			}
		}
		if (isRankUp)
		{
			GamePlaySingleton<GangManager>.Instance.PlayerRankUp();
		}
	}
}
