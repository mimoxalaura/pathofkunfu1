using System.Collections.Generic;

public class KillerOrgInfo
{
	public struct FindNpcInfo
	{
		public int npcId;

		public long timeStamp;
	}

	public struct KillNpcInfo
	{
		public int npcId;

		public long timeStamp;
	}

	public Dictionary<int, NPCData> npcDict = new Dictionary<int, NPCData>();

	public Dictionary<int, FindNpcInfo> findNpcDict = new Dictionary<int, FindNpcInfo>();

	public Dictionary<int, KillNpcInfo> killNpcDict = new Dictionary<int, KillNpcInfo>();

	public bool isJoinKillerOrg;

	public int prestige;

	public int prestigeLv;

	public long nextGetTaskTimeStamp;

	public KillerOrgTask task;
}
