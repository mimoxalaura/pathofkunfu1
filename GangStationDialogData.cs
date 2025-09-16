using System.Collections.Generic;
using MiniExcelLibs.Attributes;

public class GangStationDialogData
{
	public string deaconDialogIdListStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> deaconDialogIdList { get; set; }

	public string ManagerDialogIdListStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> ManagerDialogIdList { get; set; }

	public string adviserDialogIdListStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> adviserDialogIdList { get; set; }

	public string depotManagerDialogIdListStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> depotManagerDialogIdList { get; set; }

	public int guardDialogId { get; set; }

	public void OnInit()
	{
		deaconDialogIdList = deaconDialogIdListStr.ToIntList();
		ManagerDialogIdList = ManagerDialogIdListStr.ToIntList();
		adviserDialogIdList = adviserDialogIdListStr.ToIntList();
		depotManagerDialogIdList = depotManagerDialogIdListStr.ToIntList();
	}
}
