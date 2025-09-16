using System.Collections.Generic;

public class WulinModel
{
	public bool StartThisYear;

	public bool HasJoin;

	public Dictionary<int, NPCData> BiwuList;

	public Dictionary<int, NPCData> LastBiwuList;

	public Dictionary<int, int> LastBiwuListRank;

	public Dictionary<int, NPCData> ThisBiwuList;

	public Dictionary<int, int> ThisBiwuListRank;
}
