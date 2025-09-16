public class AttributeData
{
	public int index { get; set; }

	public int id { get; set; }

	public int open { get; set; }

	public string name { get; set; }

	public string tip { get; set; }

	public string name2 { get; set; }

	public string tip2 { get; set; }

	public int energy { get; set; }

	public int attribute { get; set; }

	public int battlePower { get; set; }

	public string items { get; set; }

	public int goldCoinMin { get; set; }

	public int goldCoinMax { get; set; }

	public int gj { get; set; }

	public int fy { get; set; }

	public int yd { get; set; }

	public int qx { get; set; }

	public int mz { get; set; }

	public int sb { get; set; }

	public string getTip { get; set; }

	public string getTip2 { get; set; }

	public string getTipDes { get; set; }

	public string getItem { get; set; }

	public string getPtTask { get; set; }

	public string getCjTask { get; set; }

	public int getAttribute { get; set; }

	public string GiftAddLove { get; set; }

	public int GiftAddLoveFromAttr { get; set; }

	public int PartnerWage { get; set; }

	public int getLeveExp { get; set; }

	public string breakTask { get; set; }

	public static AttributeData Get(int attr)
	{
		Singleton<GDataManager>.Instance.m_attributeDataDic.TryGetValue(attr, out var value);
		return value;
	}

	public static int GetBattlePower(int attr)
	{
		return Get(attr)?.battlePower ?? 1;
	}

	public string[] GetPtTasks()
	{
		if (Singleton<GDataManager>.Instance.playerData.isSandBoxMode)
		{
			return new string[0];
		}
		if (getPtTask == "0")
		{
			return new string[0];
		}
		return getPtTask.Split(";");
	}
}
