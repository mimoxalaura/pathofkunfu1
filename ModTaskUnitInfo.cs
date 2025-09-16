using Newtonsoft.Json;

public class ModTaskUnitInfo
{
	[JsonIgnore]
	public TaskGraph taskGraph;

	public string guid { get; set; }

	public int id { get; set; }

	public string name { get; set; }

	public bool isActive { get; set; }
}
