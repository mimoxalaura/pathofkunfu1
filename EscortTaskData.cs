using System.Collections.Generic;
using System.Drawing;

public class EscortTaskData
{
	public int id { get; set; }

	public int endMapId { get; set; }

	public string endPointListStr { get; set; }

	public List<Point> endPointList { get; set; }

	public void OnInit()
	{
		endPointList = new List<Point>();
		foreach (string item in endPointListStr.ToStringList(';'))
		{
			Point point = FunTool.GetPoint(item);
			endPointList.Add(point);
		}
	}
}
