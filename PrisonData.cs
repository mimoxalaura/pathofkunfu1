using System.Drawing;
using MiniExcelLibs.Attributes;

public class PrisonData
{
	public int id { get; set; }

	public string entryPosStr { get; set; }

	public Point entryPos { get; set; }

	public string boxTouchName { get; set; }

	public string boxTouchId { get; set; }

	public string boxPosStr { get; set; }

	[ExcelIgnore(true)]
	public Point boxPos { get; set; }

	public string exitPosStr { get; set; }

	[ExcelIgnore(true)]
	public Point exitPos { get; set; }

	public string executionGroundPosStr { get; set; }

	public Point executionGroundPos { get; set; }

	public void OnInit()
	{
		boxPos = FunTool.GetPoint(boxPosStr);
		exitPos = FunTool.GetPoint(exitPosStr);
		entryPos = FunTool.GetPoint(entryPosStr);
		executionGroundPos = FunTool.GetPoint(executionGroundPosStr);
	}
}
