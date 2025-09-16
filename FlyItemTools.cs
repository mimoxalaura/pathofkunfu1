using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class FlyItemTools
{
	private static volatile FlyItemTools singleton;

	public string HUOQIANG_TIPS_0 = "子弹数量不足!";

	public string HUOQIANG_TIPS_1 = "子弹数量已满!";

	public static FlyItemTools Singleton => singleton ?? (singleton = new FlyItemTools());

	private FlyItemTools()
	{
	}

	public List<int> SplitStringToIntList(string input, char separator)
	{
		List<int> list = new List<int>();
		string[] array = input.Split(separator);
		foreach (string text in array)
		{
			if (int.TryParse(text, out var result))
			{
				list.Add(result);
			}
			else
			{
				Debug.LogWarning("Failed to parse: " + text + " to int.");
			}
		}
		return list;
	}

	public List<int> AnalyseCallID(string input)
	{
		string text = "";
		text = ((input != null) ? input : "0");
		if (!text.Contains("|"))
		{
			return new List<int> { int.Parse(text) };
		}
		return SplitStringToIntList(text, '|');
	}

	public bool CalcSuccess(int successRate)
	{
		return Random.Range(0, 101) <= successRate;
	}

	public bool CalcSuccess(float successRate)
	{
		return Random.Range(0f, 1f) <= successRate;
	}

	public static List<string> SplitString(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return new List<string>();
		}
		return new List<string>(input.Split('|'));
	}

	public float FindFirstNumber(string input)
	{
		string pattern = "\\d+(\\.\\d+)?";
		Match match = Regex.Match(input, pattern);
		if (match.Success)
		{
			return float.Parse(match.Value);
		}
		return 0f;
	}
}
