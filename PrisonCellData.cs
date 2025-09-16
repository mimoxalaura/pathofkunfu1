using System.Drawing;
using MiniExcelLibs.Attributes;

public class PrisonCellData
{
	public int id { get; set; }

	public int prisonId { get; set; }

	public string touchName { get; set; }

	public string touchIconId { get; set; }

	public string posStr { get; set; }

	[ExcelIgnore(true)]
	public Point pos { get; set; }

	public void OnInit()
	{
		pos = FunTool.GetPoint(posStr);
	}
}
