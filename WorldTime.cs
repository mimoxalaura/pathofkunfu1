using System;
using System.Collections.Generic;
using System.Text;
using IEvent;
using UnityEngine;

public class WorldTime
{
	public static bool isRun = true;

	public const int BoostEvolveLimit = 360;

	public static bool IsInstantBoost = false;

	public const int Standard = 120;

	public static int Sc_DawnStart = 3;

	public static int Sc_DayTimeStart = 4;

	public static int Sc_DuskStart = 9;

	public static int Sc_NightStart = 11;

	private static int[] months = new int[3] { 5, 15, 30 };

	private static List<TimeTrigger> timeTrigger;

	private static StringBuilder sb_temp = new StringBuilder();

	private static long cutTime = 0L;

	public static AccelType accelType = AccelType.Null;

	private static Action accelAction;

	public static long MeditationStartTime = 0L;

	public static long lastMeditationAddSpTime = 0L;

	private static long recordF = 0L;

	private static long recordS = 0L;

	private static int oS = 0;

	private static int oD = 0;

	private static int oM = 0;

	private static int oY = 0;

	public static long CurrTime => Singleton<GDataManager>.Instance.playerData.gameTime;

	public static int Standard_day => 1440;

	public static int Standard_month => Standard_day * daysaMonth;

	public static int Standard_year => Standard_month * 12;

	public static int daysaMonth => months[Singleton<GDataManager>.Instance.playerData.day];

	public static bool IsMeditation => MeditationStartTime != 0;

	public static TimeTrigger OnTimeTrigger(long time, Action action)
	{
		if (WorldTime.timeTrigger == null)
		{
			WorldTime.timeTrigger = new List<TimeTrigger>();
		}
		TimeTrigger timeTrigger = new TimeTrigger
		{
			time = time,
			action = action
		};
		WorldTime.timeTrigger.Add(timeTrigger);
		return timeTrigger;
	}

	public static TimeTrigger OnTimeLaterTrigger(int time, Action action)
	{
		return OnTimeTrigger(Singleton<GDataManager>.Instance.playerData.gameTime + time, action);
	}

	public static void RemoveTimeTrigger(TimeTrigger timer)
	{
		timeTrigger?.Remove(timer);
	}

	public static void RemoveTimeTriggerOnObject(object obj)
	{
		if (WorldTime.timeTrigger == null)
		{
			return;
		}
		for (int num = WorldTime.timeTrigger.Count - 1; num >= 0; num--)
		{
			TimeTrigger timeTrigger = WorldTime.timeTrigger[num];
			if (timeTrigger.bindObj != null && timeTrigger.bindObj.Equals(obj))
			{
				WorldTime.timeTrigger.Remove(timeTrigger);
			}
		}
	}

	public static bool IsDayStage(DayStage stage)
	{
		return GetDayStage() == stage;
	}

	public static DayStage GetDayStage()
	{
		int time = GetTime(TimeUnit.S);
		if (time >= Sc_DawnStart && time < Sc_DayTimeStart)
		{
			return DayStage.Dawn;
		}
		if (time >= Sc_DayTimeStart && time < Sc_DuskStart)
		{
			return DayStage.DayTime;
		}
		if (time >= Sc_DuskStart && time < Sc_NightStart)
		{
			return DayStage.Dusk;
		}
		return DayStage.Night;
	}

	public static bool TimeTerm(string time)
	{
		if (time == null)
		{
			return false;
		}
		if (time.Contains(","))
		{
			string[] array = time.Split(",");
			int time2 = GetTime(TimeUnit.S);
			int num = int.Parse(array[0]);
			int num2 = int.Parse(array[1]);
			if (num < num2)
			{
				if (num <= time2)
				{
					return time2 <= num2;
				}
				return false;
			}
			if (num > num2)
			{
				if (num > time2)
				{
					return time2 <= num2;
				}
				return true;
			}
		}
		else if (time != "0")
		{
			return GetTime(TimeUnit.S) == int.Parse(time);
		}
		return true;
	}

	public static int GetTimeAtRatio(int ratio)
	{
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[15].c1;
		return (int)Singleton<GDataManager>.Instance.playerData.gameTime % num / (num / (12 * ratio));
	}

	public static int GetTimeAtTime(long time, TimeUnit unit)
	{
		return unit switch
		{
			TimeUnit.S => (int)(time / 120 % 12) + 1, 
			TimeUnit.D => (int)(time / Standard_day % daysaMonth) + 1, 
			TimeUnit.M => (int)(time / Standard_month % 12) + 1, 
			TimeUnit.Y => (int)(time / Standard_year) + 1, 
			_ => 0, 
		};
	}

	public static int GetTime(TimeUnit unit)
	{
		GetTime(out var paramY, out var paramM, out var paramD, out var paramS);
		return unit switch
		{
			TimeUnit.S => paramS, 
			TimeUnit.D => paramD, 
			TimeUnit.M => paramM, 
			TimeUnit.Y => paramY, 
			_ => 0, 
		};
	}

	public static int GetTimeUnitByTime(long time, TimeUnit unit)
	{
		return unit switch
		{
			TimeUnit.S => Mathf.CeilToInt(1f * (float)time / 120f), 
			TimeUnit.D => Mathf.CeilToInt(1f * (float)time / (float)Standard_day), 
			TimeUnit.M => Mathf.CeilToInt(1f * (float)time / (float)Standard_month), 
			TimeUnit.Y => Mathf.CeilToInt(1f * (float)time / (float)Standard_year), 
			_ => -1, 
		};
	}

	public static string GetTimeString()
	{
		GetTime(out var paramY, out var paramM, out var paramD, out var _);
		string arg = StringTool.NumChangeChinese(paramY.ToString());
		string arg2 = StringTool.NumChangeChineseMouth(paramM);
		string arg3 = StringTool.NumChangeChineseDay(paramD);
		if (!WordManager.Singleton.Open)
		{
			return $"第{arg}年{arg2}月 {arg3} ";
		}
		return $"{arg}.{arg2}.{arg3} ";
	}

	public static string GetTimeString(long time)
	{
		GetTime(time, out var paramY, out var paramM, out var paramD, out var _);
		string arg = StringTool.NumChangeChinese(paramY.ToString());
		string arg2 = StringTool.NumChangeChineseMouth(paramM);
		string arg3 = StringTool.NumChangeChineseDay(paramD);
		return $"第{arg}年{arg2}月    {arg3} ";
	}

	public static string GetSpendTimeString(long time)
	{
		if (WordManager.Singleton.Open)
		{
			if (time < 120)
			{
				return "moment";
			}
			GetSpendTime(time, out var paramY, out var paramM, out var paramD, out var paramS);
			sb_temp.Clear();
			if (paramY > 0)
			{
				sb_temp.AppendFormat("{0}year", StringTool.NumChangeChinese(paramY.ToString()));
			}
			if (paramM > 0)
			{
				sb_temp.AppendFormat("{0}month", StringTool.NumChangeChinese(paramM.ToString()));
			}
			if (paramD > 0)
			{
				sb_temp.AppendFormat("{0}day", StringTool.NumChangeChinese(paramD.ToString()));
			}
			if (paramS > 0)
			{
				sb_temp.AppendFormat("{0}hour", StringTool.NumChangeChinese(paramS.ToString()));
			}
			return sb_temp.ToString();
		}
		if (time < 120)
		{
			return "片刻";
		}
		GetSpendTime(time, out var paramY2, out var paramM2, out var paramD2, out var paramS2);
		sb_temp.Clear();
		if (paramY2 > 0)
		{
			sb_temp.AppendFormat("{0}年", StringTool.NumChangeChinese(paramY2.ToString()));
		}
		if (paramM2 > 0)
		{
			sb_temp.AppendFormat("{0}个月", StringTool.NumChangeChinese(paramM2.ToString()));
		}
		if (paramD2 > 0)
		{
			sb_temp.AppendFormat("{0}日", StringTool.NumChangeChinese(paramD2.ToString()));
		}
		if (paramS2 > 0)
		{
			sb_temp.AppendFormat("{0}个时辰", StringTool.NumChangeChinese(paramS2.ToString()));
		}
		return sb_temp.ToString();
	}

	public static string GetSpendTimeString_2(long time)
	{
		GetSpendTime(time, out var _, out var paramM, out var paramD, out var paramS);
		sb_temp.Clear();
		if (paramD > 0)
		{
			sb_temp.AppendFormat("{0}月", paramM);
		}
		if (paramD > 0)
		{
			sb_temp.AppendFormat("{0}日", paramD);
		}
		if (paramS > 0)
		{
			sb_temp.AppendFormat("{0}个时辰", paramS);
		}
		return sb_temp.ToString();
	}

	public static string GetSpendTimeString_3(long time)
	{
		GetSpendTime(time, out var paramY, out var paramM, out var paramD, out var paramS);
		sb_temp.Clear();
		if (time > Standard_year)
		{
			sb_temp.AppendFormat("余{0}年", paramY);
			if (paramM > 0)
			{
				sb_temp.AppendFormat("{0}月", paramM);
			}
		}
		else if (time > Standard_month)
		{
			sb_temp.AppendFormat("余{0}月", paramM);
			if (paramD > 0)
			{
				sb_temp.AppendFormat("{0}日", paramD);
			}
		}
		else if (time > Standard_day)
		{
			sb_temp.AppendFormat("余{0}日", paramD);
			if (paramS > 0)
			{
				sb_temp.AppendFormat("{0}时辰", paramS);
			}
		}
		else
		{
			float num = (float)time / 120f;
			sb_temp.AppendFormat("余{0}时辰", Math.Round(num, 1));
		}
		return sb_temp.ToString();
	}

	public static string GetSpendTimeString_4(long time)
	{
		if (time < 120)
		{
			return "不到1个时辰";
		}
		GetSpendTime(time, out var _, out var paramM, out var paramD, out var paramS);
		sb_temp.Clear();
		if (paramD > 0 || paramM > 0)
		{
			sb_temp.AppendFormat("{0}日", paramD + paramM * daysaMonth);
		}
		if (paramS > 0)
		{
			sb_temp.AppendFormat("{0}个时辰", paramS);
		}
		return sb_temp.ToString();
	}

	public static void GetTime(out int paramY, out int paramM, out int paramD, out int paramS)
	{
		GetTime(Singleton<GDataManager>.Instance.playerData.gameTime, out paramY, out paramM, out paramD, out paramS);
	}

	public static void GetTime(long time, out int paramY, out int paramM, out int paramD, out int paramS)
	{
		paramY = (int)(time / Standard_year) + 1;
		paramM = (int)(time / Standard_month % 12) + 1;
		paramD = (int)(time / Standard_day % daysaMonth) + 1;
		paramS = (int)(time / 120 % 12) + 1;
	}

	public static void GetSpendTime(long time, out int paramY, out int paramM, out int paramD, out int paramS)
	{
		paramY = (int)(time / Standard_year);
		paramM = (int)(time / Standard_month % 12);
		paramD = (int)(time / Standard_day % daysaMonth);
		paramS = (int)(time / 120 % 12);
	}

	public static long GetGameTimeStamp(int paramY, int paramM, int paramD, int paramS)
	{
		return (paramS - 1) * 120 + (paramD - 1) * Standard_day + (paramM - 1) * Standard_month + (paramY - 1) * Standard_year;
	}

	public static long GetGameTimeStampByAddTime2(int y, int m, int d, int hour)
	{
		return hour * 120 + d * Standard_day + m * Standard_month + y * Standard_year + CurrTime;
	}

	public static long GetGameTimeStampByAddTime(int y, int m, int d, int hour)
	{
		int day = Singleton<GDataManager>.Instance.playerData.day;
		GetTime(out var paramY, out var paramM, out var paramD, out var paramS);
		paramY += y - 1;
		paramM += m - 1;
		paramD += d - 1;
		paramS += hour - 1;
		int num = paramS / 12;
		paramD += num;
		paramS = paramS % 12 + 1;
		num = paramD / months[day];
		paramM += num;
		paramD = paramD % months[day] + 1;
		if (paramD < 1)
		{
			paramD = 1;
		}
		num = paramM / 12;
		paramY += num + 1;
		paramM = paramM % 12 + 1;
		if (paramM < 1)
		{
			paramM = 1;
		}
		return GetGameTimeStamp(paramY, paramM, paramD, paramS);
	}

	public static void BoostEvolveAtSecond(int second)
	{
		Singleton<GDataManager>.Instance.playerData.gameTime += second;
		IsInstantBoost = true;
		Evolve();
		IsInstantBoost = false;
	}

	public static void BoostEvolve(int shiCheng, bool isInteger = false)
	{
		Singleton<GDataManager>.Instance.playerData.gameTime += shiCheng * 120;
		if (isInteger)
		{
			Singleton<GDataManager>.Instance.playerData.gameTime -= Singleton<GDataManager>.Instance.playerData.gameTime % 120;
		}
		IsInstantBoost = true;
		Evolve();
		IsInstantBoost = false;
	}

	public static void TimeAccel(int shiCheng, AccelType type = AccelType.Meditation, bool isInteger = false, Action cb = null)
	{
		TimeAccel(Singleton<GDataManager>.Instance.playerData.gameTime + shiCheng * 120, type, isInteger, cb);
	}

	public static void TimeAccel(long timestamp, AccelType type = AccelType.Meditation, bool isInteger = false, Action cb = null)
	{
		if (Time.timeScale == 1f)
		{
			accelType = type;
			cutTime = timestamp;
			if (isInteger)
			{
				cutTime -= Singleton<GDataManager>.Instance.playerData.gameTime % 120;
			}
			if (cb != null)
			{
				accelAction = cb;
			}
			Time.timeScale = Singleton<GDataManager>.Instance.dicWorldTime[1].speed3;
			EventSystem.Fire(EventName.TimeAccel, arg1: true, type);
		}
	}

	public static long GetCutTime()
	{
		return cutTime;
	}

	public static void SetMeditation(bool state)
	{
		if (state)
		{
			MeditationStartTime = CurrTime;
			lastMeditationAddSpTime = CurrTime;
		}
		else
		{
			MeditationStartTime = 0L;
		}
	}

	public static void StopAccel()
	{
		if (Time.timeScale != 1f)
		{
			accelType = AccelType.Null;
			cutTime = 0L;
			Time.timeScale = 1f;
			EventSystem.Fire(EventName.TimeAccel, arg1: false, AccelType.Meditation);
			if (accelAction != null)
			{
				accelAction();
				accelAction = null;
			}
		}
	}

	public static bool CanStartTime()
	{
		if (UIManager.Instance.HaveOpenOtherUI(IgnoreTimeOperate: true))
		{
			return false;
		}
		return true;
	}

	public static bool CanStopTime()
	{
		if (UIManager.Instance.HaveOpenOtherUI(IgnoreTimeOperate: true))
		{
			return true;
		}
		return false;
	}

	public static void StartTime(bool unconditional = false)
	{
		if (GameManager.IsOnGamePlay && (unconditional || CanStartTime()))
		{
			if (DebugConfig.b_timePauseLog)
			{
				LogTool.lsm_log((object)"~恢复时间");
			}
			GamePlaySingleton<WorldEvolutionManager>.Instance.OpenWorldTime(isStart: true);
			EventSystem.Fire(EventName.WorldTimePause, arg1: false);
		}
	}

	public static void StopTime(bool unconditional = false)
	{
		if (GameManager.IsOnGamePlay && (unconditional || CanStopTime()))
		{
			if (DebugConfig.b_timePauseLog)
			{
				LogTool.lsm_log((object)"~暂停时间");
			}
			GamePlaySingleton<WorldEvolutionManager>.Instance.OpenWorldTime(isStart: false);
			EventSystem.Fire(EventName.WorldTimePause, arg1: true);
		}
	}

	public static void ResetTime()
	{
		recordF = 0L;
		recordS = 0L;
		oS = 0;
		oD = 0;
		oM = 0;
		oY = 0;
		timeTrigger = null;
	}

	public static void Evolve()
	{
		long gameTime = Singleton<GDataManager>.Instance.playerData.gameTime;
		GetTime(out var paramY, out var paramM, out var paramD, out var paramS);
		if (paramS != oS || paramD != oD || paramM != oM || paramY != oY)
		{
			int num = 120;
			int arg = 0;
			if (oS != 0)
			{
				arg = (int)(gameTime - recordS / num * num) / num;
			}
			EventSystem.Fire(EventName.WorldTimeS, arg);
		}
		if (paramD != oD || paramM != oM || paramY != oY)
		{
			int standard_day = Standard_day;
			int arg2 = (int)(gameTime - recordS / standard_day * standard_day) / standard_day;
			if (oD != 0)
			{
				EventSystem.Fire(EventName.WorldTimeD, arg2);
			}
		}
		if (paramM != oM || paramY != oY)
		{
			int standard_month = Standard_month;
			int arg3 = (int)(gameTime - recordS / standard_month * standard_month) / standard_month;
			if (oM != 0)
			{
				EventSystem.Fire(EventName.WorldTimeM, arg3);
			}
		}
		if (paramY != oY && oY != 0)
		{
			EventSystem.Fire(EventName.WorldTimeY, paramY - oY);
		}
		recordS = gameTime;
		GetTime(recordS, out oY, out oM, out oD, out oS);
		if (recordF <= gameTime)
		{
			if (recordF != 0L)
			{
				EventSystem.Fire(EventName.WorldTimeFrame);
			}
			recordF = gameTime + 1;
		}
		if (gameTime >= cutTime && cutTime != 0L)
		{
			StopAccel();
		}
		try
		{
			if (WorldTime.timeTrigger == null)
			{
				return;
			}
			for (int num2 = WorldTime.timeTrigger.Count - 1; num2 >= 0; num2--)
			{
				TimeTrigger timeTrigger = WorldTime.timeTrigger[num2];
				if (timeTrigger.time <= gameTime)
				{
					timeTrigger.action?.Invoke();
					WorldTime.timeTrigger.Remove(timeTrigger);
				}
			}
		}
		catch (Exception)
		{
			WorldTime.timeTrigger.RemoveAt(0);
			Debug.Log("跳过本次执行");
		}
	}
}
