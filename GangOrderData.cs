public class GangOrderData
{
	public int lv { get; set; }

	public int reqAttribute { get; set; }

	public int gxNum { get; set; }

	public int taskCount { get; set; }

	public int salary { get; set; }

	public static GangOrderData Get(int rank)
	{
		Singleton<GDataManager>.Instance.m_gangOrderDataDic.TryGetValue(rank, out var value);
		return value;
	}

	public static int GetGangMemberSalary(IJiaoQingable member)
	{
		if (member.gang == 0)
		{
			return 0;
		}
		if (GangGroup.IsSameGangGroup(member.chaseGang, member.gang) || member.IsCaptureOnGang())
		{
			return 0;
		}
		return GetGangMemberSalary(GamePlaySingleton<GangManager>.Instance.GetGangById(member.gang), member.gangLv);
	}

	public static int GetGangMemberSalary(RuntimeGangData gang, int rank)
	{
		GangOrderData gangOrderData = Get(rank);
		if (gangOrderData == null)
		{
			return 0;
		}
		return (int)((float)gangOrderData.salary * (1f + (float)gang.gangLv / 10f));
	}

	public void OnInit()
	{
	}
}
