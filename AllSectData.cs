using System.Collections.Generic;

public class AllSectData
{
	public int id = 1;

	public int SectStyle = 1;

	public string SectName = "";

	public int City;

	public int CityKongId;

	public int skill;

	public int married;

	public int sex;

	public List<string> lichang = new List<string>();

	public List<int> rolesLvNum = new List<int>();

	public List<string> rolesLvName = new List<string>();

	public List<string> rolesLvAttributeLv = new List<string>();

	public Dictionary<int, List<int>> SectAllNpc = new Dictionary<int, List<int>>();
}
