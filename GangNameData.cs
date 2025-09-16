using System.Collections.Generic;

public class GangNameData
{
	public int id { get; set; }

	public string style { get; set; }

	public string name { get; set; }

	public string firstName { get; set; }

	public string sencondName { get; set; }

	public string thirdName { get; set; }

	public string fourthName { get; set; }

	public string fifthName { get; set; }

	public static string GetNameSuffix(string fullName)
	{
		return fullName.Substring(fullName.Length - 1, 1);
	}

	public static string GetNameWithoutSuffix(string fullName)
	{
		return fullName.Substring(0, fullName.Length - 1);
	}

	public static int GetSuffixStyle(string fullName)
	{
		string nameSuffix = GetNameSuffix(fullName);
		foreach (KeyValuePair<int, GangNameData> item in Singleton<GDataManager>.Instance.m_gangNameDataDic)
		{
			if (item.Value.style.Equals(nameSuffix))
			{
				return item.Key;
			}
		}
		return 0;
	}

	public static string GetSuffixNameByStyle(int style)
	{
		string result = null;
		foreach (KeyValuePair<int, GangNameData> item in Singleton<GDataManager>.Instance.m_gangNameDataDic)
		{
			result = item.Value.style;
			if (item.Key == style)
			{
				return result;
			}
		}
		return result;
	}

	public static string GetGroupGangTypeTitle(GroupGangType typeOnGroup)
	{
		return typeOnGroup switch
		{
			GroupGangType.MainGang => Singleton<LanguageManager>.Instance.GetTextByKey("GangTypeOnGroup_MainGang"), 
			GroupGangType.SubGang => Singleton<LanguageManager>.Instance.GetTextByKey("GangTypeOnGroup_SubGang"), 
			GroupGangType.SuzerainGang => Singleton<LanguageManager>.Instance.GetTextByKey("GangTypeOnGroup_SuzerainGang"), 
			GroupGangType.DependcyGang => Singleton<LanguageManager>.Instance.GetTextByKey("GangTypeOnGroup_DependcyGang"), 
			_ => string.Empty, 
		};
	}
}
