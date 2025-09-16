using System.Collections.Generic;

public class WuxueLevelData
{
	private List<int> timeCooldown;

	private Dictionary<PartnerBattleAttributeType, int> dicPartnerBattleAttributeType;

	private List<int> listAddPoint;

	public int id { get; set; }

	public int parentId => id / 100;

	public int level => id % 100;

	public string show { get; set; }

	public int lvUpNeed { get; set; }

	public string cooldown { get; set; }

	public string effect { get; set; }

	public int open { get; set; }

	public string addPoint { get; set; }

	public List<int> GetTimeCooldown()
	{
		if (timeCooldown == null)
		{
			timeCooldown = cooldown.Replace("*", string.Empty).Replace("：", ":").Trim()
				.ToIntList(':');
		}
		return timeCooldown;
	}

	public Dictionary<PartnerBattleAttributeType, int> GetDicPartnerBattleAttributeType()
	{
		if (dicPartnerBattleAttributeType == null)
		{
			dicPartnerBattleAttributeType = new Dictionary<PartnerBattleAttributeType, int>();
			effect = effect.ReplaceChineseStr();
			string[] array = effect.Split(';');
			string[] array2 = null;
			PartnerBattleAttributeType partnerBattleAttributeType = PartnerBattleAttributeType.未知;
			for (int i = 0; i < array.Length; i++)
			{
				array2 = array[i].Split(',');
				if (array2.Length > 1)
				{
					partnerBattleAttributeType = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(array2[0]);
					dicPartnerBattleAttributeType[partnerBattleAttributeType] = array2[1].ToInt();
				}
			}
		}
		return dicPartnerBattleAttributeType;
	}

	public List<int> GetAddPoint()
	{
		if (listAddPoint == null)
		{
			listAddPoint = new List<int>(2) { 0, 0 };
			addPoint = addPoint.ReplaceChineseStr();
			if (!string.IsNullOrEmpty(addPoint) && !addPoint.Equals("0"))
			{
				string[] array = addPoint.ToStringArray();
				if (array.Length > 2)
				{
					listAddPoint[0] = array[1].ToInt();
					listAddPoint[1] = array[2].ToInt();
				}
			}
		}
		return listAddPoint;
	}
}
