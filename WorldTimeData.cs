public class WorldTimeData
{
	public int id { get; set; }

	public string interval { get; set; }

	public int apcd { get; set; }

	public int cdSandBoxFactor { get; set; }

	public string fullnessReduce { get; set; }

	public string hungerReduceSP { get; set; }

	public int hungerThreshold { get; set; }

	public int loopCount { get; set; }

	public int order { get; set; }

	public int mapProb { get; set; }

	public int disappearTime { get; set; }

	public float spacing { get; set; }

	public int hotelActionTime { get; set; }

	public int hotelExitTime { get; set; }

	public int hotelAutoExitTime { get; set; }

	public string hotelDialogName { get; set; }

	public int sitOffset { get; set; }

	public int speed1 { get; set; }

	public int speed2 { get; set; }

	public int speed3 { get; set; }

	public int npcLimit { get; set; }

	public int selfLimit { get; set; }

	public string worldMsgRange { get; set; }

	public int npcStartFollowDis { get; set; } = 1;

	public float npcFollowDelayTime { get; set; } = 0.5f;

	public int npcMaxFollowCount { get; set; } = 5;

	public int attributeHideDis { get; set; } = 2;

	public string npcGiftLoveOffset { get; set; }

	public int arrestAlertDis { get; set; } = 5;

	public int arrestAlertDisAtNight { get; set; } = 2;

	public int gangJoinCD { get; set; } = 30;

	public int sectJoinCD { get; set; } = 30;

	public int GetGlobalAPCD()
	{
		if (Singleton<GDataManager>.Instance.playerData.isSandBoxMode)
		{
			return apcd * cdSandBoxFactor / 100;
		}
		return apcd;
	}

	public (int interval, int value) GetFullnessReduceConf()
	{
		return fullnessReduce.ToIntValueTuple('_');
	}

	public (int interval, int value) GethungerReduceSPConf()
	{
		return hungerReduceSP.ToIntValueTuple('_');
	}
}
