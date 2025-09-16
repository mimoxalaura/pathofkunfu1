using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GangLvData
{
	public int lv { get; set; }

	public int battleCD_win { get; set; }

	public int battleCD_lose { get; set; }

	public int beAttackCD { get; set; }

	public int beAttackLimit { get; set; }

	public int attackRelation { get; set; }

	public string recruitDays { get; set; }

	public int recruitAheadCost { get; set; }

	public int tributeFactor { get; set; }

	public string initMoney { get; set; }

	public int reqGangMoney { get; set; }

	public int reqMemberNum { get; set; }

	public string reqMemberAttrbute { get; set; }

	public int firstNum { get; set; }

	public int firstLv { get; set; }

	public int sencondNum { get; set; }

	public int sencondLv { get; set; }

	public int thirdNum { get; set; }

	public int thirdLv { get; set; }

	public int fourthNum { get; set; }

	public int fourthLv { get; set; }

	public int fifthNum { get; set; }

	public int fifthLv { get; set; }

	public static int GetGangLvMax()
	{
		return Singleton<GDataManager>.Instance.m_gangLvDataDic.Keys.DefaultIfEmpty().Max();
	}

	public static GangLvData GetData(int lv)
	{
		Singleton<GDataManager>.Instance.m_gangLvDataDic.TryGetValue(lv, out var value);
		return value;
	}

	public static bool IsGangLvUpConditionAllMatch(RuntimeGangData gang)
	{
		int gangLv = gang.gangLv;
		if (gangLv >= GetGangLvMax())
		{
			return false;
		}
		GangLvData data = GetData(gangLv);
		(int, int) lvUpReqMemberAttr = GetLvUpReqMemberAttr(gangLv);
		if (gang.GetMemberCountGreaterEqualAttribute(lvUpReqMemberAttr.Item1) < lvUpReqMemberAttr.Item2)
		{
			return false;
		}
		if (gang.Money < data.reqGangMoney)
		{
			return false;
		}
		if (gang.GetMemberNum() < data.reqMemberNum)
		{
			return false;
		}
		return true;
	}

	public static (int attr, int count) GetLvUpReqMemberAttr(int currLv)
	{
		if (currLv > GetGangLvMax())
		{
			return (attr: 1, count: 1);
		}
		return GetData(currLv)?.reqMemberAttrbute.ToIntValueTuple('_') ?? (1, 1);
	}

	public static int GetRankMemberCountLimit(int lv, int rank)
	{
		GangLvData data = GetData(lv);
		if (data == null)
		{
			data = GetData(1);
		}
		if (data == null)
		{
			return 0;
		}
		return rank switch
		{
			1 => data.firstNum, 
			2 => data.sencondNum, 
			3 => data.thirdNum, 
			4 => data.fourthNum, 
			5 => data.fifthNum, 
			_ => 0, 
		};
	}

	public static int GetRecruitTimeNeed(int lv, bool IsPlayerOwnGroup)
	{
		GangLvData data = GetData(lv);
		if (data == null)
		{
			if (!IsPlayerOwnGroup)
			{
				return 10;
			}
			return 5;
		}
		List<int> list = data.recruitDays.ToIntList('_');
		int num = UnityEngine.Random.Range(list[0], list[1] + 1);
		if (!IsPlayerOwnGroup)
		{
			num *= 2;
		}
		return num * WorldTime.Standard_day;
	}

	public static long GetRecruitAheadTime(int lv, int cost)
	{
		GangLvData data = GetData(lv);
		if (data == null)
		{
			return 0L;
		}
		float num = data.recruitAheadCost;
		return (long)Math.Ceiling((double)((float)cost / num) * 120.0);
	}

	public static int GetBattleCdDay(int lv, bool win)
	{
		GangLvData data = GetData(lv);
		if (data == null)
		{
			return 0;
		}
		if (win)
		{
			return data.battleCD_win;
		}
		return data.battleCD_lose;
	}

	public static int GetbeAttackCdDay(int lv)
	{
		return GetData(lv)?.beAttackCD ?? 0;
	}

	public static int GetbeAttackLimitCount(int lv)
	{
		return GetData(lv)?.beAttackLimit ?? 9;
	}

	public static int GetAttackRelation(int lv)
	{
		return GetData(lv)?.attackRelation ?? (-50);
	}
}
