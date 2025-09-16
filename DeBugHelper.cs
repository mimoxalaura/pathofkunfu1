using System.Collections.Generic;
using UnityEngine;

public class DeBugHelper
{
	public static void Log(string str, string color = "white")
	{
	}

	public static void LogList<T>(string tipName, List<T> list, string color = "white")
	{
	}

	public static void LogErrorList<T>(string tipName, List<T> list)
	{
	}

	public static void LogErrorArrty(string tipName, string[] list)
	{
	}

	public static void LogError(string str)
	{
	}

	public static void T(string str)
	{
		if (TestManager.Singleton.BattleUITest)
		{
			Debug.LogError(str);
		}
	}
}
