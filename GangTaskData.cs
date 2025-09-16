using System.Collections.Generic;
using MiniExcelLibs.Attributes;

public class GangTaskData
{
	public int id { get; set; }

	public string name { get; set; }

	public string desc { get; set; }

	public int award { get; set; }

	public int award_xiuwei { get; set; }

	public int time { get; set; }

	public int rank { get; set; }

	public string paramStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> paramList { get; set; }

	public void OnInit()
	{
		paramList = paramStr.ToIntList();
	}
}
