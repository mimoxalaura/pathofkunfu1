using System;
using UnityEngine;

public static class TimeUtil
{
	public const long SecondsPerDay = 86400L;

	public const long SecondsPerHour = 3600L;

	public const long SecondsPerMinute = 60L;

	public const long MillisecondPerSecond = 1000L;

	public const long worldDay_1 = 5L;

	public const long worldDay_2 = 15L;

	public const long worldDay_3 = 30L;

	public const long MillisecondPerDay = 86400000L;

	public static DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));

	public static DateTime GetLocalTime()
	{
		return DateTime.Now.ToLocalTime();
	}

	public static long GetLocalTimeStamp()
	{
		return GetTotalSecondsByDateTime(GetLocalTime());
	}

	public static long GetTotalSecondsByDateTime(DateTime dateTime)
	{
		return (long)(dateTime - startTime).TotalSeconds;
	}

	public static long GetTotalMillisecondsByDateTime(DateTime dateTime)
	{
		return (long)(dateTime - startTime).TotalMilliseconds;
	}

	public static DateTime GetDateTimeBySeconds(float timestamp)
	{
		return startTime.AddSeconds(timestamp);
	}

	public static DateTime GetDateTimeBySeconds(long timestamp)
	{
		return startTime.AddSeconds(timestamp);
	}

	public static DateTime GetDateTimeByMilliseconds(long timestamp)
	{
		return startTime.AddMilliseconds(timestamp);
	}

	public static void PrintTime(long timestamp)
	{
		Debug.LogErrorFormat(GetDateTimeByMilliseconds(timestamp).ToString("yyyy/MM/dd HH:mm:ss:ffff"));
	}

	public static DateTime GetDateTimeNextDay(DateTime _startTime)
	{
		DateTime dateTime = _startTime.AddSeconds(86400.0);
		return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, DateTimeKind.Local);
	}

	public static DateTime GetDateTimeByHour(DateTime dt, int hour)
	{
		return new DateTime(dt.Year, dt.Month, dt.Day, hour, 0, 0, DateTimeKind.Local);
	}

	public static DateTime GetDateTimeByHourMinuteSecond(DateTime dt, int hour, int minute, int second)
	{
		return new DateTime(dt.Year, dt.Month, dt.Day, hour, minute, second, DateTimeKind.Local);
	}

	public static string GetGameTime(long time)
	{
		long num = 0L;
		num = Singleton<GDataManager>.Instance.playerData.day switch
		{
			0 => 5L, 
			1 => 15L, 
			_ => 30L, 
		};
		int num2 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[15].c1;
		long num3 = time / num2 % num + 1;
		num3 = ((num3 > num) ? 1 : num3);
		long num4 = time / (12 * num * num2) + 1;
		long num5 = time / (num * num2) % 12 + 1;
		num5 = ((num5 > 12) ? 1 : num5);
		string arg = StringTool.NumChangeChinese(num4.ToString());
		string arg2 = StringTool.NumChangeChineseMouth(num5);
		string arg3 = StringTool.NumChangeChineseDay(num3);
		return $"第{arg}年{arg2}月 {arg3} ";
	}

	public static string GetGameTimeByHour(long time)
	{
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[15].c1;
		long num2 = time % num / 3600;
		long num3 = time % num / 60;
		long num4 = time % num % 3600 % 60;
		return $"{num2}:{num3}:{num4}";
	}

	public static long GetGameTimeDayByMiao(long sTartTime, long endTime)
	{
		if (sTartTime >= endTime)
		{
			return 0L;
		}
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[15].c1;
		return (endTime - sTartTime) / num;
	}

	public static long GetGameTimeStampByMiao(int time)
	{
		return Singleton<GDataManager>.Instance.playerData.gameTime + time;
	}

	public static void AddGameTimeStampByShiCheng(int shiCheng)
	{
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[15].c1 / 12;
		Singleton<GDataManager>.Instance.playerData.gameTime += shiCheng * num;
	}

	public static long GetGameTimeStampByDay(int years, int month, int day, int hour)
	{
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[15].c1;
		long num2 = 0L;
		num2 = Singleton<GDataManager>.Instance.playerData.day switch
		{
			0 => 5L, 
			1 => 15L, 
			_ => 30L, 
		};
		return (years - 1) * 12 * num2 * num + (month - 1) * num2 * num + (day - 1) * num + hour * 2 * (num / 12);
	}

	public static long GetGameTimeStampByShiCheng()
	{
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[15].c1;
		return (int)(Singleton<GDataManager>.Instance.playerData.gameTime % num / (num / 24)) / 2 + 1;
	}

	public static long GetGameTimeStampByHour()
	{
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[15].c1;
		return (int)(Singleton<GDataManager>.Instance.playerData.gameTime % num / (num / 48));
	}

	public static long GetMiaoNextShiCheng(int sC)
	{
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[15].c1;
		long gameTime = Singleton<GDataManager>.Instance.playerData.gameTime;
		long num2 = num / 12;
		long num3 = num2 - gameTime % num2;
		int num4 = (int)(gameTime / num2 % 12) + 1;
		if (num4 < sC)
		{
			return (sC - num4 - 1) * num2 + num3;
		}
		return num - ((num4 - sC) * num2 + (num2 - num3));
	}

	public static long GetGameTimeIsOver(long time)
	{
		long gameTime = Singleton<GDataManager>.Instance.playerData.gameTime;
		return time - gameTime;
	}

	public static int GetGameDayMiaoNum()
	{
		return (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[15].c1;
	}

	public static string GetCountdown(long time)
	{
		long num = time / 3600;
		string arg = ((num >= 10) ? num.ToString() : ("0" + num));
		long num2 = time % 3600 / 60;
		string arg2 = ((num2 >= 10) ? num2.ToString() : ("0" + num2));
		long num3 = time % 3600 % 60;
		string arg3 = ((num3 >= 10) ? num3.ToString() : ("0" + num3));
		return $"{arg}:{arg2}:{arg3}";
	}

	public static string GetCountdownZ(long time)
	{
		if (time / 86400 > 0)
		{
			long num = time / 86400;
			string arg = ((num >= 10) ? num.ToString() : ("0" + num));
			long num2 = time % 86400 / 3600;
			string arg2 = ((num2 >= 10) ? num2.ToString() : ("0" + num2));
			return $"{arg}天{arg2}时";
		}
		long num3 = time / 3600;
		string arg3 = ((num3 >= 10) ? num3.ToString() : ("0" + num3));
		long num4 = time % 3600 / 60;
		string arg4 = ((num4 >= 10) ? num4.ToString() : ("0" + num4));
		long num5 = time % 3600 % 60;
		string arg5 = ((num5 >= 10) ? num5.ToString() : ("0" + num5));
		return $"{arg3}时{arg4}分{arg5}秒";
	}
}
