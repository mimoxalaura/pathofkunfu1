using System;
using System.Collections;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

public static class LogTool
{
	private static StringBuilder sb = new StringBuilder();

	public static void TLog(object message)
	{
		string arg = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
		Debug.Log($"[{arg}] {message}");
	}

	public static void TLog(string message, params object[] args)
	{
		string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
		Debug.Log("[" + text + "] " + ((args.Length != 0) ? string.Format(message, args) : message));
	}

	public static void TLog_E(object message)
	{
	}

	public static void TLog_E(string message, params object[] args)
	{
	}

	public static void Info(object message)
	{
		message = $"({Time.frameCount}){message}";
		Debug.Log(message);
	}

	public static void Info(string message, params object[] args)
	{
		message = $"({Time.frameCount}){((args.Length != 0) ? string.Format(message, args) : message)}";
		Debug.Log(message);
	}

	public static void Log(object message)
	{
		message = $"({Time.frameCount}){message}";
		Debug.Log(message);
	}

	public static void Log(string message, params object[] args)
	{
		message = $"({Time.frameCount}){((args.Length != 0) ? string.Format(message, args) : message)}";
		Debug.Log(message);
	}

	public static void Warn(object message)
	{
		message = $"({Time.frameCount}){message}";
		Debug.LogWarning(message);
	}

	public static void Warn(string message, params object[] args)
	{
		message = $"({Time.frameCount}){((args.Length != 0) ? string.Format(message, args) : message)}";
		Debug.LogWarning(message);
	}

	public static void Error(object message)
	{
		message = $"({Time.frameCount}){message}";
		Debug.LogError(message);
	}

	public static void Error(string message, params object[] args)
	{
		message = $"({Time.frameCount}){((args.Length != 0) ? string.Format(message, args) : message)}";
		Debug.LogError(message);
	}

	public static void LogAssert(object message)
	{
		message = $"({Time.frameCount}){message}";
	}

	public static void LogAssert(string message, params object[] args)
	{
		message = $"({Time.frameCount}){((args.Length != 0) ? string.Format(message, args) : message)}";
	}

	public static void Editor(object message)
	{
	}

	public static void Editor(string message, params object[] args)
	{
	}

	public static void lsm_log(object message)
	{
		message = $"<color=#008080>{message}</color>";
		Debug.Log(message);
	}

	public static void lsm_log(object item1, object item2)
	{
		lsm_log((object)(item1, item2));
	}

	public static void lsm_log(object item1, object item2, object item3)
	{
		lsm_log((object)(item1, item2, item3));
	}

	public static void lsm_log<T>(T data) where T : IEnumerable, ICollection
	{
		sb.Clear();
		foreach (object item in data)
		{
			if (sb.ToString() != string.Empty)
			{
				sb.Append(",");
			}
			sb.Append(item);
		}
		lsm_log((object)sb);
	}

	public static void lsm_log<T>(object message, T data) where T : IEnumerable, ICollection
	{
		sb.Clear();
		sb.Append(message);
		foreach (object item in data)
		{
			sb.Append(",");
			sb.Append(item);
		}
		lsm_log((object)sb);
	}

	public static void lsm_logFormat(string message, params object[] args)
	{
		message = ((args.Length != 0) ? string.Format(message, args) : message);
		lsm_log((object)message);
	}

	public static void lsm_logObject(object obj)
	{
		string content = obj.ToJsonString(Formatting.Indented);
		lsm_logLongStr(string.Empty, content);
	}

	public static void lsm_logObject(string message, object obj)
	{
		string content = obj.ToJsonString(Formatting.Indented);
		lsm_logLongStr(message, content);
	}

	public static void lsm_logLongStr(string message, string content)
	{
		int num = 10000;
		int num2 = Mathf.CeilToInt((float)content.Length / (float)num);
		if (num2 <= 1)
		{
			lsm_log((object)message, (object)content);
			return;
		}
		if (!string.IsNullOrEmpty(message))
		{
			lsm_log((object)message, (object)"#longstr:");
		}
		for (int i = 0; i < num2; i++)
		{
			int length = num;
			if (i == num2 - 1)
			{
				length = content.Length % num;
			}
			string item = content.Substring(i * num, length);
			lsm_log((object)$"#pieces:{i + 1}#", (object)item);
		}
	}
}
