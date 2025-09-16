using System.Collections.Generic;
using MiniExcelLibs.Attributes;

public class GangData
{
	public int id { get; set; }

	public int lv { get; set; }

	public string lichang { get; set; }

	[ExcelIgnore(true)]
	public List<int> lichangList { get; private set; }

	public void OnInit()
	{
		List<List<int>> list = lichang.ToIntList2();
		lichangList = new List<int>();
		foreach (List<int> item in list)
		{
			if (item.Count == 2 && item[1] > 0)
			{
				lichangList.Add(item[0]);
			}
		}
	}
}
