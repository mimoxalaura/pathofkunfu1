using System.Collections.Generic;

public class NpcActionGlobalData
{
	public List<NpcActionCDData> actionOnCD { get; set; } = new List<NpcActionCDData>();

	public long playerActionEndTime { get; set; }

	public Dictionary<string, int> pointOccupys { get; set; } = new Dictionary<string, int>();
}
