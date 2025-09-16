using UnityEngine;

public static class LocalStorage
{
	public static bool HasKey(string key)
	{
		return PlayerPrefs.HasKey(key);
	}

	public static void DeleteKey(string key)
	{
		PlayerPrefs.DeleteKey(key);
	}

	public static bool SetBool(string key, bool value)
	{
		int value2 = (value ? 1 : 0);
		PlayerPrefs.SetInt(key, value2);
		return true;
	}

	public static bool GetBool(string key)
	{
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetInt(key) == 1;
		}
		return false;
	}

	public static bool SetFloat(string key, float value)
	{
		PlayerPrefs.SetFloat(key, value);
		return true;
	}

	public static float GetFloat(string key)
	{
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetFloat(key);
		}
		return 0f;
	}

	public static bool SetLong(string key, long value)
	{
		string value2 = value.ToString();
		PlayerPrefs.SetString(key, value2);
		return true;
	}

	public static long GetLong(string key)
	{
		long result = 0L;
		if (PlayerPrefs.HasKey(key))
		{
			long.TryParse(PlayerPrefs.GetString(key), out result);
		}
		return result;
	}

	public static void SetString(string key, string value)
	{
		PlayerPrefs.SetString(key, value);
	}

	public static string GetString(string key)
	{
		return PlayerPrefs.GetString(key, string.Empty);
	}
}
