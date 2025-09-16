using System.Collections.Generic;
using MiniExcelLibs.Attributes;

public class KillerOrgSettingData
{
	public string findNpcTimeListStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> findNpcTimeList { get; set; }

	public string findNpcPriceListStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> findNpcPriceList { get; set; }

	public int prestige { get; set; }

	public string rangeListStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> rangeList { get; set; }

	public string descListStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> descList { get; set; }

	public void OnInit()
	{
		findNpcTimeList = findNpcTimeListStr.ToIntList();
		findNpcPriceList = findNpcPriceListStr.ToIntList();
		rangeList = rangeListStr.ToIntList();
		descList = descListStr.ToIntList();
	}
}
