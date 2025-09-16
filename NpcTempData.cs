using System.Collections.Generic;
using System.Drawing;

public class NpcTempData
{
	public int id;

	public string name = string.Empty;

	public int sex = 1;

	public int attribute = 1;

	public int map = 12000;

	public Point point = new Point(10, 10);

	public Dictionary<CreateRoleBodyDataStyle, int> outfitValue;
}
