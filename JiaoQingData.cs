using System.Collections.Generic;

public class JiaoQingData
{
	public int father { get; set; }

	public int mother { get; set; }

	public int peiO { get; set; }

	public int ShiF { get; set; }

	public List<int> JinL { get; set; }

	public List<int> TongB { get; set; }

	public List<int> JuanL { get; set; }

	public List<int> Zin { get; set; }

	public List<int> TuD { get; set; }

	public List<int> ChouD { get; set; }

	public static bool IsBothJiaoQing(JiaoQinType jiaoQing)
	{
		if (jiaoQing != JiaoQinType.PeiOu && jiaoQing != JiaoQinType.JinLan && jiaoQing != JiaoQinType.JuanLv && jiaoQing != JiaoQinType.ZhiJiao && jiaoQing != JiaoQinType.TongHuai)
		{
			return jiaoQing == JiaoQinType.YiQin;
		}
		return true;
	}

	public static bool IsUnBothJiaoQing(JiaoQinType jiaoQing)
	{
		if (jiaoQing != JiaoQinType.FuMu && jiaoQing != JiaoQinType.ZiNv && jiaoQing != JiaoQinType.ShiFu)
		{
			return jiaoQing == JiaoQinType.TuDi;
		}
		return true;
	}
}
