using System.Collections.Generic;
using MiniExcelLibs.Attributes;

public class EscortTaskLvData
{
	[ExcelIgnore(true)]
	public (int escortAgencyPrestige, int areaPrestige, int arrest) robWinValue;

	[ExcelIgnore(true)]
	public (int escortAgencyPrestige, int areaPrestige, int arrest) killChangePrestige;

	[ExcelIgnore(true)]
	public (int escortAgencyPrestige, int love) abandonKillChangePrestige;

	public int id { get; set; }

	public int lv { get; set; }

	public string itemListStr { get; set; }

	[ExcelIgnore(true)]
	public List<(int itemId, int num)> itemList { get; set; }

	public string awardItemListStr { get; set; }

	[ExcelIgnore(true)]
	public List<(int itemId, int num)> awardItemList { get; set; }

	public int baseGoldAward { get; set; }

	public int awardPrestige { get; set; }

	public int escortMonsterTeamId { get; set; }

	public int robNpcAttribute { get; set; }

	public int genRobNpcPercent { get; set; }

	public string robWinChangePrestigeStr { get; set; }

	public string killChangePrestigeStr { get; set; }

	public string abandonKillChangePrestigeStr { get; set; }

	public void OnInit()
	{
		itemList = new List<(int, int)>();
		awardItemList = new List<(int, int)>();
		List<int> list = null;
		foreach (string item in itemListStr.ToStringList(';'))
		{
			list = item.ToIntList();
			itemList.Add((list[0], list[1]));
		}
		foreach (string item2 in awardItemListStr.ToStringList(';'))
		{
			list = item2.ToIntList();
			awardItemList.Add((list[0], list[1]));
		}
		list = robWinChangePrestigeStr.ToIntList();
		robWinValue.escortAgencyPrestige = list[0];
		robWinValue.areaPrestige = list[1];
		robWinValue.arrest = list[2];
		list = killChangePrestigeStr.ToIntList();
		killChangePrestige.escortAgencyPrestige = list[0];
		killChangePrestige.areaPrestige = list[1];
		killChangePrestige.arrest = list[2];
		list = abandonKillChangePrestigeStr.ToIntList();
		abandonKillChangePrestige.escortAgencyPrestige = list[1];
		abandonKillChangePrestige.love = list[0];
	}
}
