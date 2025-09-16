public class PregnancyData
{
	public long pregnancyStartTime { get; set; }

	public int fatherId { get; set; }

	public int motherId { get; set; }

	public bool IsTimeToChildbirth(long nowTime)
	{
		if (pregnancyStartTime == 0L)
		{
			return false;
		}
		long num = pregnancyStartTime + GamePlaySingleton<NpcSpawnManager>.Instance.GetPregnancyTime();
		return nowTime >= num;
	}
}
