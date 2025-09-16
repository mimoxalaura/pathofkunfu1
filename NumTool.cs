using System;
using System.Text.RegularExpressions;
using UnityEngine;

public class NumTool
{
	public enum FixedType
	{
		Floor,
		Ceil,
		Round
	}

	public static double Random()
	{
		return UnityEngine.Random.Range(0f, 1f);
	}

	public static double GetDecimalPoint(float i, int j)
	{
		return Math.Round(i, j);
	}

	public static int RandomInt(int begin, int end)
	{
		return UnityEngine.Random.Range(begin, end + 1);
	}

	public static float RandomFloat(float begin, float end)
	{
		return UnityEngine.Random.Range(begin, end);
	}

	public static float GetFloatNum(float i, int j)
	{
		int num = (int)Math.Pow(10.0, j);
		int num2 = (int)((i + 0.05f) * (float)num);
		float num3 = (float)Math.Pow(0.10000000149011612, j);
		return (float)num2 * num3;
	}

	public static string TransferKMBT(long value, int digits = 0, FixedType type = FixedType.Ceil)
	{
		float num = 1000f;
		double num2 = Math.Pow(1000.0, 2.0);
		double num3 = Math.Pow(1000.0, 3.0);
		double num4 = Math.Pow(1000.0, 4.0);
		if ((double)value / num4 >= 1.0)
		{
			return ToFixed((double)value / num4, digits, type) + "T";
		}
		if ((double)value / num3 >= 1.0)
		{
			return ToFixed((double)value / num3, digits, type) + "B";
		}
		if ((double)value / num2 >= 1.0)
		{
			return ToFixed((double)value / num2, digits, type) + "M";
		}
		if ((float)value / num >= 1f)
		{
			return ToFixed((float)value / num, digits, type) + "K";
		}
		return value.ToString();
	}

	public static string TransferKMBTGold(long value, int digits = 0, FixedType type = FixedType.Ceil)
	{
		double num = Math.Pow(1000.0, 3.0);
		double num2 = Math.Pow(1000.0, 4.0);
		if ((double)value / num2 >= 1.0)
		{
			return ToFixed((double)value / num2, digits, type) + "T";
		}
		if ((double)value / num >= 1.0)
		{
			return ToFixed((double)value / num, digits, type) + "B";
		}
		return TransThousands(value);
	}

	public static double ToFixed(double value, int digits, FixedType type = FixedType.Round)
	{
		double num = Math.Pow(10.0, digits);
		value *= num;
		switch (type)
		{
		case FixedType.Ceil:
			value = Math.Ceiling(value);
			break;
		case FixedType.Round:
			value = Math.Round(value);
			break;
		case FixedType.Floor:
			value = Math.Floor(value);
			break;
		}
		return value / num;
	}

	public static double ToFixedCeiling(float value)
	{
		return Math.Ceiling(value);
	}

	public static double ToFixedFloor(float value)
	{
		return Math.Floor(value);
	}

	public static int CharacteristicName(int liChang)
	{
		if (liChang <= 15)
		{
			return 0;
		}
		if (liChang > 15 && liChang <= 45)
		{
			return 1;
		}
		if (liChang > 45 && liChang <= 55)
		{
			return 2;
		}
		if (liChang > 55 && liChang <= 84)
		{
			return 3;
		}
		return 4;
	}

	public static string TransThousands(long num, string separator = ",")
	{
		return Regex.Replace(num.ToString(), "(\\d{1,3})(?=(\\d{3})+(?:$|\\.))", "$1" + separator);
	}

	public static string GetGoldShow(long num)
	{
		if (WordManager.Singleton.Open)
		{
			long num2 = num / 1000;
			long num3 = num % 1000;
			return $"{num2} {num3}";
		}
		long num4 = num / 1000;
		long num5 = num % 1000;
		return $"{num4}两 {num5}文";
	}

	public static string GetGoldShow2(long num)
	{
		long num2 = num / 1000;
		long num3 = num % 1000;
		if (num2 == 0L)
		{
			return $"{num3}文";
		}
		if (num3 == 0L)
		{
			return $"{num2}两";
		}
		return $"{num2}两 {Math.Abs(num3)}文";
	}
}
