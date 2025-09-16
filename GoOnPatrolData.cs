using System.Collections.Generic;
using System.Drawing;

public class GoOnPatrolData
{
	public Dictionary<int, Point> gotoLinePoint = new Dictionary<int, Point>();

	public Dictionary<string, CaptorsData> allCaptors = new Dictionary<string, CaptorsData>();

	public Dictionary<string, bool> allFixedTimeToDie = new Dictionary<string, bool>();

	public int id { get; set; }

	public int mapID { get; set; }

	public void UpdateAllCaptorDieTime()
	{
	}

	public void UpdateCaptorsDieTime(string guid, bool isDie)
	{
	}

	public bool GetCaptorsDieState(string guid)
	{
		return false;
	}

	public void Clear()
	{
		id = 0;
		mapID = 0;
		if (gotoLinePoint != null)
		{
			gotoLinePoint.Clear();
		}
		if (allCaptors != null)
		{
			allCaptors.Clear();
		}
	}
}
