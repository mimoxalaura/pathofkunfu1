using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using MiniExcelLibs.Attributes;

public class GangStationTypeData
{
	public int type { get; set; }

	public string deaconPosStr { get; set; }

	[ExcelIgnore(true)]
	public Point deaconPos { get; set; }

	public string managerPosStr { get; set; }

	[ExcelIgnore(true)]
	public Point managerPos { get; set; }

	public string adviserPosStr { get; set; }

	[ExcelIgnore(true)]
	public Point adviserPos { get; set; }

	public string depotManagerPosStr { get; set; }

	public Point depotManagerPos { get; set; }

	public string stationGuardPosListStr { get; set; }

	[ExcelIgnore(true)]
	public List<Point> stationGuardPosList { get; set; }

	public string depotGuardPosListStr { get; set; }

	[ExcelIgnore(true)]
	public List<Point> depotGuardPosList { get; set; }

	public string backRoomGuardPosListStr { get; set; }

	[ExcelIgnore(true)]
	public List<Point> backRoomGuardPosList { get; set; }

	public static GangStationTypeData Get(int type)
	{
		Singleton<GDataManager>.Instance.gangStationTypeDict.TryGetValue(type, out var value);
		if (value == null)
		{
			Singleton<GDataManager>.Instance.gangStationTypeDict.TryGetValue(1, out value);
		}
		return value;
	}

	public void OnInit()
	{
		deaconPos = FunTool.GetPoint(deaconPosStr);
		managerPos = FunTool.GetPoint(managerPosStr);
		adviserPos = FunTool.GetPoint(adviserPosStr);
		depotManagerPos = FunTool.GetPoint(depotManagerPosStr);
		stationGuardPosList = FunTool.GetPoints(stationGuardPosListStr).ToList();
		depotGuardPosList = FunTool.GetPoints(depotGuardPosListStr).ToList();
		backRoomGuardPosList = FunTool.GetPoints(backRoomGuardPosListStr).ToList();
	}
}
