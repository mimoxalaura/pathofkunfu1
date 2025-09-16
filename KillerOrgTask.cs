using System.Collections.Generic;
using GProject;
using GProject.Data;
using Newtonsoft.Json;

public class KillerOrgTask
{
	public enum Type
	{
		KillNpc = 1,
		CollectItem
	}

	public struct Param
	{
		public int npcId;

		public int itemId;

		public int itemNum;
	}

	public int dataId;

	public Type type;

	public Param param;

	[JsonIgnore]
	public KillerOrgTaskData Data => Singleton<GDataManager>.Instance.killerOrgTaskDataDict[dataId];

	public void OnCreate(int id, Dictionary<int, NPCData> npcDict = null)
	{
		dataId = id;
		List<int> paramList = Data.GetParamList();
		type = (Type)paramList[0];
		switch (type)
		{
		case Type.KillNpc:
		{
			param.npcId = MonoSingleton<KillerOrgManager>.Instance.GetValidNpc(npcDict);
			NPCData npcData = FunTool.GetNpcData(param.npcId);
			MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[npcData.birthplace];
			PigeonMsgHelper.SendPigeonMsgWithKillerOrgTask(this, (Data.title ?? "").Replace("npcName", npcData.name), (Data.desc ?? "").Replace("npcName", $"{npcData.name}({mapConfig.地图名称}: {npcData.point.X},{npcData.point.Y})"), MonoSingleton<KillerOrgManager>.Instance.GetRandomKillOrgNpc());
			break;
		}
		case Type.CollectItem:
		{
			param.itemId = paramList[1];
			param.itemNum = paramList[2];
			GItemData gItemData = Singleton<GDataManager>.Instance.dicItemDataAll[param.itemId];
			PigeonMsgHelper.SendPigeonMsgWithKillerOrgTask(this, (Data.title ?? "").Replace("itemName", gItemData.道具名), (Data.desc ?? "").Replace("itemName", gItemData.道具名), MonoSingleton<KillerOrgManager>.Instance.GetRandomKillOrgNpc());
			break;
		}
		}
	}

	public void OnGet()
	{
		CheckItem();
	}

	public void OnRefuse()
	{
		MonoSingleton<KillerOrgManager>.Instance.ChangePrestige(-Data.prestige);
		Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, -Data.coin);
	}

	public void OnKillNpc(NPCData npcData)
	{
		if (type == Type.KillNpc && npcData.id == param.npcId)
		{
			Success();
		}
	}

	public void OnAddItem(int itemId)
	{
		CheckItem();
	}

	private bool CheckItem()
	{
		if (type != Type.CollectItem)
		{
			return false;
		}
		int itemId = param.itemId;
		int itemNum = param.itemNum;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.HaveItem(itemId, itemNum))
		{
			MyItemData myItemData = playerData.GetMyItemData(itemId);
			playerData.RemoveItem(myItemData, itemNum);
			Success();
			return true;
		}
		return false;
	}

	public void Success()
	{
		MonoSingleton<KillerOrgManager>.Instance.ChangePrestige(Data.prestige);
		Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, Data.coin);
		PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, "探花任务完成", "你出色的完成了组织交给你的任务", MonoSingleton<KillerOrgManager>.Instance.GetRandomKillOrgNpc());
	}
}
