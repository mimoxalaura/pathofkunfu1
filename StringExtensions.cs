using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using ActionFrame.Runtime;
using ECA;
using UnityEngine;
using UnityEngine.Pool;

public static class StringExtensions
{
	public static DataTable DataTable;

	private static string patternChinese = "[\\u4e00-\\u9fa5]+";

	private static string patternZiMu = "[a-zA-Z]+";

	private static string patternYunSuanFuHao = "[+\\-*/]";

	private static string patternNumber = "\\d+";

	public static string ReplacePatternStr = "(?<![a-zA-Z]){0}(?![a-zA-Z])";

	public static string TranslateAttribute(this string original)
	{
		if (!WordManager.Singleton.Open)
		{
			return original;
		}
		return original.Replace("武器基础值", "Normal").Replace("武力", "Strength").Replace("筋骨", "Constitution")
			.Replace("身法", "Agility")
			.Replace("内息", "Energy")
			.Replace("悟性", "Intelligence")
			.Replace("气血", "HP")
			.Replace("命中", "Hit")
			.Replace("闪避", "Dodge")
			.Replace("暴击", "Critical")
			.Replace("免暴", "CriticalResistance")
			.Replace("气血恢复", "HPRecovery")
			.Replace("内劲增长", "Power Up")
			.Replace("移动", "Movement")
			.Replace("吸血", "LifeSteal")
			.Replace("反伤", "Thorns")
			.Replace("外功攻击", "PhysicalAttack")
			.Replace("外功防御", "PhysicalDefense")
			.Replace("内功攻击", "MagicAttack")
			.Replace("内功防御", "MagicDefense")
			.Replace("体力恢复", "StaminaRecovery")
			.Replace("HP上限", "HPMAX")
			.Replace("MP上限", "MPMAX")
			.Replace("HP恢复", "HPRecover")
			.Replace("MP恢复", "MPRecover");
	}

	public static bool IsChinese(this string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (WordManager.Singleton.Open)
		{
			return true;
		}
		string pattern = "^[一-龥]+$";
		return Regex.IsMatch(text, pattern);
	}

	public static bool ContainsChinese(this string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		string pattern = "[一-龥]+";
		return Regex.IsMatch(text, pattern);
	}

	public static bool IsNullOrZero(this string text)
	{
		switch (text)
		{
		case null:
		case "0":
		case "":
			return true;
		default:
			return false;
		}
	}

	public static object ComputeString(this string str)
	{
		if (DataTable == null)
		{
			DataTable = new DataTable();
		}
		object obj = null;
		try
		{
			return DataTable.Compute(str, null);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static int ComputeInt(this string str)
	{
		object obj = str.ComputeString();
		if (obj == null)
		{
			return 0;
		}
		if (obj is int)
		{
			return (int)obj;
		}
		return obj.ConvertTo<int>();
	}

	public static float ComputeFloat(this string str)
	{
		object obj = str.ComputeString();
		if (obj == null)
		{
			return 0f;
		}
		if (obj is float)
		{
			return (float)obj;
		}
		return obj.ConvertTo<float>();
	}

	public static bool ComputeBool(this string str)
	{
		object obj = str.ComputeString();
		if (obj == null)
		{
			return false;
		}
		if (obj is bool)
		{
			return (bool)obj;
		}
		return obj.ConvertTo<bool>();
	}

	public static double ComputeDouble(this string str)
	{
		object obj = str.ComputeString();
		if (obj == null)
		{
			return 0.0;
		}
		if (obj is double)
		{
			return (double)obj;
		}
		return obj.ConvertTo<double>();
	}

	public static string ReplaceBattlePropFormulaVar(this string str, BattleDataBehaviour battleDataBehaviour)
	{
		if (str.Contains("hp"))
		{
			str = str.Replace("hp", battleDataBehaviour.HP.ToString());
		}
		if (str.Contains("当前体力"))
		{
			str = str.Replace("当前体力", battleDataBehaviour.Energy.ToString());
		}
		return str;
	}

	public static string ReplaceEffectFormulaVar(this string str, ESkeletonAnimation actor, int effectId)
	{
		if (str.Contains("公式变量1"))
		{
			ReplaceFormulaVar("公式变量1", EffectStoreValueBuff.Type.FormulaVar1);
		}
		if (str.Contains("公式变量2"))
		{
			ReplaceFormulaVar("公式变量2", EffectStoreValueBuff.Type.FormulaVar2);
		}
		return str;
		void ReplaceFormulaVar(string oldValue, EffectStoreValueBuff.Type type)
		{
			List<EffectStoreValueBuff> list = CollectionPool<List<EffectStoreValueBuff>, EffectStoreValueBuff>.Get();
			GamePlaySingleton<BuffManager>.Instance.GetEffectStoreValueBuffList(actor, effectId, type, list);
			double num = 0.0;
			foreach (EffectStoreValueBuff item in list)
			{
				num += item.EffectValue;
			}
			CollectionPool<List<EffectStoreValueBuff>, EffectStoreValueBuff>.Release(list);
			str = str.Replace(oldValue, num.ToString());
		}
	}

	public static string ReplaceBuffFormulaVar(this string str, ESkeletonAnimation actor)
	{
		if (str.Contains("debuff数量"))
		{
			str = str.Replace("debuff数量", GamePlaySingleton<BuffManager>.Instance.GetDebuffNum(actor).ToString());
		}
		return str;
	}

	public static string ReplaceActorFormulaVar(this string str)
	{
		if (str.Contains("友方数量"))
		{
			int num = 0;
			foreach (ESkeletonAnimation actor in BattleARPG.Instance.Dungeon.DungeonRuntimeData.actors)
			{
				if (actor.IsPlayerSide)
				{
					num++;
				}
			}
			str = str.Replace("友方数量", num.ToString());
		}
		if (str.Contains("敌人数量"))
		{
			int num2 = 0;
			foreach (ESkeletonAnimation actor2 in BattleARPG.Instance.Dungeon.DungeonRuntimeData.actors)
			{
				if (actor2.battleDataBehaviour.battleData.IsEnemy)
				{
					num2++;
				}
			}
			str = str.Replace("敌人数量", num2.ToString());
		}
		if (str.Contains("同伴数量"))
		{
			str = str.Replace("同伴数量", Singleton<GDataManager>.Instance.playerData.m_allBattle.Count.ToString());
		}
		return str;
	}

	public static string RegexMatchZiMu(this string value)
	{
		return value.RegexMatch(patternZiMu);
	}

	public static string RegexMatchChinese(this string value)
	{
		return value.RegexMatch(patternChinese);
	}

	public static string RegexMatchYunSuanFuHao(this string value)
	{
		return value.RegexMatch(patternYunSuanFuHao);
	}

	public static MatchCollection RegexMatchs(this string value, string pattern)
	{
		MatchCollection matchCollection = Regex.Matches(value, pattern, RegexOptions.IgnoreCase);
		if (matchCollection == null || matchCollection.Count == 0)
		{
			return null;
		}
		return matchCollection;
	}

	public static MatchCollection RegexMatchsZiMu(this string value)
	{
		return value.RegexMatchs(patternZiMu);
	}

	public static MatchCollection RegexMatchsChinese(this string value)
	{
		return value.RegexMatchs(patternChinese);
	}

	public static MatchCollection RegexMatchChineseAndLetter(this string value)
	{
		return value.RegexMatchs(patternChinese + "|" + patternZiMu);
	}

	public static MatchCollection RegexMatchsNumber(this string value)
	{
		return value.RegexMatchs(patternNumber);
	}

	public static MatchCollection RegexMatchsYunSuanFuHao(this string value)
	{
		return value.RegexMatchs(patternYunSuanFuHao);
	}

	public static string RegexMatch(this string value, string pattern)
	{
		if (value == null || pattern == null)
		{
			return null;
		}
		value = value.Trim();
		return Regex.Match(value, pattern, RegexOptions.IgnoreCase)?.Value;
	}

	public static void TestMatch()
	{
		Debug.LogErrorFormat("TestMatch Start");
		float num = "iif(50=50,50,100)".ComputeFloat();
		Debug.LogErrorFormat("-2 ComputeInt {0}", num);
		num = "iif(1000>=5,1000,iif(100>100,4001,20))".ComputeFloat();
		Debug.LogErrorFormat("-1 ComputeInt {0}", num);
		num = "(10*2)*0.1+2+(2*2.1)".ComputeFloat();
		Debug.LogErrorFormat("0 ComputeInt {0}", num);
		num = "2+0.01".ComputeFloat();
		Debug.LogErrorFormat("2 ComputeInt {0}", num);
		num = "2+14/2".ComputeFloat();
		Debug.LogErrorFormat("1 ComputeInt {0}", num);
		float num2 = "2+1/100".ComputeFloat();
		Debug.LogErrorFormat("3 ComputeFloat {0}", num2);
		string value = "hurt,force*2+14;".ReplaceChineseStr();
		string text = "[/+/-/*//]";
		text = "[+\\-*/]";
		string pattern = "[a-zA-Z]+";
		string[] array = value.RegexMatchsStr(text);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				Debug.LogErrorFormat("11 match {0}", array[i]);
			}
		}
		array = value.RegexMatchsStr(pattern);
		if (array != null)
		{
			for (int j = 0; j < array.Length; j++)
			{
				Debug.LogErrorFormat("22 match {0}", array[j]);
			}
		}
		Debug.LogErrorFormat("TestMatch End");
	}

	public static string[] RegexMatchsStr(this string value, string pattern)
	{
		if (value == null || pattern == null)
		{
			return null;
		}
		value = value.Trim();
		MatchCollection matchCollection = Regex.Matches(value, pattern, RegexOptions.IgnoreCase);
		if (matchCollection == null || matchCollection.Count == 0)
		{
			return null;
		}
		string[] array = new string[matchCollection.Count];
		for (int i = 0; i < matchCollection.Count; i++)
		{
			array[i] = matchCollection[i].Value;
		}
		return array;
	}

	public static int ToInt(this string str)
	{
		int result = 0;
		int.TryParse(str, out result);
		return result;
	}

	public static string ReplaceTrueStr(this string str, string oldStr, string newStr)
	{
		if (str == null)
		{
			return string.Empty;
		}
		oldStr = string.Format(ReplacePatternStr, oldStr);
		return str.ReplaceRegex(oldStr, newStr);
	}

	public static void TestStringReplaceRegex()
	{
		string text = "levellevel00level00fflevel00";
		MatchCollection matchCollection = text.RegexMatchs("(?<![a-zA-Z])level(?![a-zA-Z])");
		string regexStr = "(?<![a-zA-Z])level(?![a-zA-Z])";
		if (matchCollection != null)
		{
			for (int i = 0; i < matchCollection.Count; i++)
			{
				Debug.LogErrorFormat("matchLevel {0}", matchCollection[i].Value);
			}
			Debug.LogErrorFormat("tempStr {0}", text);
			text = text.ReplaceRegex(regexStr, "666");
			Debug.LogErrorFormat("tempStr ReplaceRegex {0}", text);
		}
	}

	public static float ToFloat(this string str)
	{
		float result = 0f;
		float.TryParse(str, out result);
		return result;
	}

	public static string ReplaceRegex(this string str, string regexStr, string replaceRegex)
	{
		RegexOptions options = RegexOptions.Multiline;
		Regex regex = new Regex(regexStr, options);
		if (regex.IsMatch(str))
		{
			str = regex.Replace(str, replaceRegex);
		}
		return str;
	}

	public static string ReplaceRegexOnece(this string str, string regexStr, string replaceRegex)
	{
		RegexOptions options = RegexOptions.Multiline;
		Regex regex = new Regex(regexStr, options);
		if (regex.IsMatch(str))
		{
			str = regex.Replace(str, replaceRegex, 1);
		}
		return str;
	}

	public static string ReplaceChineseStr(this string str)
	{
		if (str == null)
		{
			return string.Empty;
		}
		return str.Replace('；', ';').Replace('，', ',').Trim();
	}

	public static string ReplaceChineseStrKuoHao(this string str)
	{
		if (str == null)
		{
			return string.Empty;
		}
		return str.Replace("（", "(", StringComparison.Ordinal).Replace("）", ")", StringComparison.Ordinal).Trim();
	}

	public static string ReplaceChineseStrMaoHao(this string str)
	{
		if (str == null)
		{
			return string.Empty;
		}
		return str.Replace("：", ":", StringComparison.Ordinal);
	}

	public static string Replace(this string str, char old, char @new)
	{
		return str.Replace(old, @new);
	}

	public static string Replace(this string str, string oldValue, string newValue)
	{
		return str.Replace(oldValue, newValue);
	}

	public static string ReplaceLineBreaks(this string str)
	{
		return str.Replace("\n", "", StringComparison.Ordinal).Replace("\\n", "", StringComparison.Ordinal);
	}

	public static long ToLong(this string str)
	{
		long result = 0L;
		long.TryParse(str, out result);
		return result;
	}

	public static ulong ToUlong(this string str)
	{
		ulong result = 0uL;
		ulong.TryParse(str, out result);
		return result;
	}

	public static string JoinToString(this List<int> list, char splite = ',')
	{
		return string.Join(splite, list);
	}

	public static string JoinToString(this List<(int, int)> listValueTuple, char splite = ',', char splite2 = ';')
	{
		if (listValueTuple == null || listValueTuple.Count == 0)
		{
			return string.Empty;
		}
		string text = string.Empty;
		for (int i = 0; i < listValueTuple.Count; i++)
		{
			text += $"{listValueTuple[i].Item1}{splite}{listValueTuple[i].Item2}{splite2}";
		}
		return text;
	}

	public static (int, int) ToIntValueTuple(this string str, char splite = ',')
	{
		if (string.IsNullOrEmpty(str))
		{
			return (0, 0);
		}
		string[] array = str.ToStringArray(splite);
		if (array != null)
		{
			return ((array.Length != 0) ? array[0].ToInt() : 0, (array.Length > 1) ? array[1].ToInt() : 0);
		}
		return (0, 0);
	}

	public static (int, int, int) ToIntValueTuple3(this string str, char splite = ',')
	{
		if (string.IsNullOrEmpty(str))
		{
			return (-1, -1, -1);
		}
		string[] array = str.ToStringArray(splite);
		if (array != null && array.Length > 2)
		{
			return (array[0].ToInt(), array[1].ToInt(), array[2].ToInt());
		}
		return (-1, -1, -1);
	}

	public static (int, int, int, int) ToIntValueTuple4(this string str, char splite = ',')
	{
		if (string.IsNullOrEmpty(str))
		{
			return (-1, -1, -1, -1);
		}
		string[] array = str.ToStringArray(splite);
		if (array != null && array.Length > 1)
		{
			return (array[0].ToInt(), array[1].ToInt(), array[2].ToInt(), array[3].ToInt());
		}
		return (-1, -1, -1, -1);
	}

	public static string[] ToStringArray(this string str, char splite = ',')
	{
		if (string.IsNullOrEmpty(str))
		{
			return new string[0];
		}
		return str.Split(splite, StringSplitOptions.RemoveEmptyEntries);
	}

	public static string[] ToStringArray(this string str, string splite)
	{
		if (string.IsNullOrEmpty(str))
		{
			return new string[0];
		}
		return str.Split(splite, StringSplitOptions.RemoveEmptyEntries);
	}

	public static List<string> ToStringList(this string str, char splite = ',', StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries)
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<string>();
		}
		return new List<string>(str.Split(splite, options));
	}

	public static List<string> ToStringList_1(this string str, char splite = ';', StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries)
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<string>();
		}
		return new List<string>(str.Split(splite, options));
	}

	public static List<string> ToStringList_2(this string str, char splite = '_', StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries)
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<string>();
		}
		return new List<string>(str.Split(splite, options));
	}

	public static List<string> ToStringList(this string str, string splite, StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries)
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<string>();
		}
		return new List<string>(str.Split(splite, options));
	}

	public static List<int> ToIntList(this string str, char splite = ',')
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<int>();
		}
		return str.Trim().Split(splite, StringSplitOptions.RemoveEmptyEntries).ToList()
			.ConvertAll((string s) => s.ToInt());
	}

	public static List<int> ToIntList_1(this string str, char splite = ';')
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<int>();
		}
		return str.Trim().Split(splite, StringSplitOptions.RemoveEmptyEntries).ToList()
			.ConvertAll((string s) => s.ToInt());
	}

	public static List<int> ToIntList_2(this string str, char splite = '_')
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<int>();
		}
		return str.Trim().Split(splite, StringSplitOptions.RemoveEmptyEntries).ToList()
			.ConvertAll((string s) => s.ToInt());
	}

	public static List<long> ToLongList(this string str, char splite = ',')
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<long>();
		}
		return str.Trim().Split(new char[1] { splite }).ToList()
			.ConvertAll((string s) => s.ToLong());
	}

	public static List<long> ToLongList_1(this string str, char splite = ';')
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<long>();
		}
		return str.Trim().Split(new char[1] { splite }).ToList()
			.ConvertAll((string s) => s.ToLong());
	}

	public static List<long> ToLongList_2(this string str, char splite = '_')
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<long>();
		}
		return str.Trim().Split(new char[1] { splite }).ToList()
			.ConvertAll((string s) => s.ToLong());
	}

	public static string ConvertToString(this List<int> intList, char splite = ',')
	{
		return string.Join(splite, intList);
	}

	public static IEnumerable<T> SplitTo<T>(this string str, params char[] separator) where T : IConvertible
	{
		return from s in str.Split(separator, StringSplitOptions.RemoveEmptyEntries)
			select (T)Convert.ChangeType(s, typeof(T));
	}

	public static List<List<int>> ToIntList2(this string str, char splite1 = '_', char splite2 = '|')
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<List<int>>();
		}
		List<List<int>> list = new List<List<int>>();
		List<string> list2 = str.ToStringList(splite2);
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2[i].ToIntList(splite1));
		}
		return list;
	}

	public static List<List<List<int>>> ToIntList3(this string str, char splite1 = '_', char splite2 = '|', char splite3 = '#')
	{
		if (string.IsNullOrEmpty(str))
		{
			return new List<List<List<int>>>();
		}
		List<List<List<int>>> list = new List<List<List<int>>>();
		List<string> list2 = str.ToStringList(splite3);
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2[i].ToIntList2(splite1, splite2));
		}
		return list;
	}

	public static void PrintCharArray(this string str)
	{
		if (str != null)
		{
			char[] array = str.ToCharArray();
			Debug.LogError($"str Length {array.Length}");
			for (int i = 0; i < array.Length; i++)
			{
				Debug.LogError($"char {array[i]}");
			}
		}
	}

	public static int GetCharLength(this char _char)
	{
		if (_char > 'ð')
		{
			return 4;
		}
		if (_char > 'á')
		{
			return 3;
		}
		if (_char > 'À')
		{
			return 2;
		}
		return 1;
	}
}
