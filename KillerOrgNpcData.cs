using System.Drawing;
using MiniExcelLibs.Attributes;

public class KillerOrgNpcData
{
	public int id { get; set; }

	public int mapId { get; set; }

	public string posStr { get; set; }

	[ExcelIgnore(true)]
	public Point pos { get; set; }

	public void OnInit()
	{
		pos = FunTool.GetPoint(posStr);
	}
}
