using System.Collections.Generic;

public class NpcTalkGlobalData
{
	public Dictionary<string, NpcTalkLimitData> dialogLimit { get; set; } = new Dictionary<string, NpcTalkLimitData>();

	public Dictionary<string, long> dialogOnCD { get; set; } = new Dictionary<string, long>();
}
