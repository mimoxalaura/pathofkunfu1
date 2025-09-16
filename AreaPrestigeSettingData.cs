using System.Collections.Generic;
using MiniExcelLibs.Attributes;

public class AreaPrestigeSettingData
{
	public int min { get; set; }

	public int max { get; set; }

	public string rangeListStr { get; set; }

	public string descListStr { get; set; }

	public int npcLove { get; set; }

	public int loveAddAreaPrestige { get; set; }

	[ExcelIgnore(true)]
	public List<int> rangeList { get; set; }

	[ExcelIgnore(true)]
	public List<string> descList { get; set; }

	public void OnInit()
	{
		rangeList = rangeListStr.ToIntList();
		descList = descListStr.ToStringList();
	}
}
