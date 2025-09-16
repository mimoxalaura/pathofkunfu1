using System;

public static class TimeTool
{
	private static DateTime mTime1970 = new DateTime(1970, 1, 1, 0, 0, 0, 0);

	public static long Now()
	{
		return (DateTime.UtcNow.Ticks - mTime1970.Ticks) / 10000;
	}

	public static long NowSec()
	{
		return (DateTime.UtcNow.Ticks - mTime1970.Ticks) / 10000000;
	}

	private static string PadLeftZero(long num)
	{
		if (num < 10)
		{
			return "0" + num;
		}
		return num.ToString();
	}

	public static string FormatHHMMSS(long sec)
	{
		int num = (int)(sec / 3600);
		sec %= 3600;
		long num2 = (int)(sec / 60);
		sec %= 60;
		long num3 = sec;
		return $"{PadLeftZero(num)}:{PadLeftZero(num2)}:{PadLeftZero(num3)}";
	}

	public static string FormatMMSS(long sec)
	{
		sec %= 3600;
		long num = (int)(sec / 60);
		sec %= 60;
		long num2 = sec;
		return $"{PadLeftZero(num)}:{PadLeftZero(num2)}";
	}

	private static DateTime GetUTCDataTime(long timeStamp)
	{
		if (timeStamp % 10000000000L == timeStamp)
		{
			return mTime1970.AddTicks(timeStamp * 10000000);
		}
		return mTime1970.AddTicks(timeStamp * 10000);
	}

	private static DateTime GetLocalDataTime(long TimeStamp)
	{
		return TimeZoneInfo.ConvertTimeFromUtc(GetUTCDataTime(TimeStamp), TimeZoneInfo.Local);
	}

	public static string GetTimeByShort(long timestamp)
	{
		return GetLocalDataTime(timestamp).ToShortDateString();
	}

	public static string GetTimeByDays(long timestamp)
	{
		DateTime uTCDataTime = GetUTCDataTime(timestamp);
		return (DateTime.UtcNow.Subtract(uTCDataTime).Days + 1).ToString();
	}

	public static bool GetTimeIsOver(long timestamp)
	{
		DateTime uTCDataTime = GetUTCDataTime(timestamp);
		return (DateTime.UtcNow - uTCDataTime).TotalSeconds > 0.0;
	}

	public static double GetTimeToNowAllSeconds(long timestamp)
	{
		DateTime uTCDataTime = GetUTCDataTime(timestamp);
		DateTime utcNow = DateTime.UtcNow;
		return (uTCDataTime - utcNow).TotalSeconds;
	}

	public static bool GetTimeIsInterval(long startTime, long endTime)
	{
		DateTime uTCDataTime = GetUTCDataTime(startTime);
		DateTime uTCDataTime2 = GetUTCDataTime(endTime);
		DateTime utcNow = DateTime.UtcNow;
		if (utcNow >= uTCDataTime)
		{
			return utcNow <= uTCDataTime2;
		}
		return false;
	}

	public static string GetLocalTime()
	{
		int year = DateTime.Now.Year;
		int month = DateTime.Now.Month;
		int day = DateTime.Now.Day;
		return $"{year:D4}年{month:D2}月{day:D2}日";
	}

	public static string GetLocalTime_1()
	{
		int hour = DateTime.Now.Hour;
		int minute = DateTime.Now.Minute;
		int second = DateTime.Now.Second;
		string text = $"{hour:D2}";
		string text2 = $"{minute:D2}";
		string text3 = $"{second:D2}";
		return text + "-" + text2 + "-" + text3;
	}

	public static string GetLocalTime_2()
	{
		int month = DateTime.Now.Month;
		int day = DateTime.Now.Day;
		int hour = DateTime.Now.Hour;
		int minute = DateTime.Now.Minute;
		int second = DateTime.Now.Second;
		return $"{month:D2}{day:D2}{hour:D2}{minute:D2}{second:D2}";
	}
}
