using System;
using System.Collections.Generic;
using GProject;
using UnityEngine;

[Serializable]
public class AwardData
{
	private List<(ItemUseType, int, int)> awards;

	public int id { get; set; }

	public string award { get; set; }

	public List<(ItemUseType, int, int)> GetAwards()
	{
		if (awards != null)
		{
			return awards;
		}
		if (string.IsNullOrEmpty(award) || award.Equals("0") || award.Equals("null"))
		{
			return null;
		}
		awards = new List<(ItemUseType, int, int)>();
		string[] array = award.ReplaceChineseStr().ToStringArray(';');
		string[] array2 = null;
		bool flag = false;
		int num = 0;
		int num2 = 1;
		for (int i = 0; i < array.Length; i++)
		{
			array2 = array[i].Trim().ToStringArray();
			if (array2.Length <= 1)
			{
				continue;
			}
			num2 = 1;
			flag = true;
			if (array2.Length >= 3)
			{
				num2 = array2[2].ToInt();
				if (array2.Length > 3 && array2[3].Contains('%'))
				{
					array2[3] = array2[3].Replace("%", string.Empty);
					int num3 = array2[3].ToInt();
					if (num3 > 0)
					{
						if (UnityEngine.Random.Range(0, 100) >= num3)
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
				}
				else if (array2[2].Contains('%'))
				{
					array2[2] = array2[2].Replace("%", string.Empty);
					int num4 = array2[2].ToInt();
					if (num4 > 0)
					{
						if (UnityEngine.Random.Range(0, 100) >= num4)
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
					num2 = 1;
				}
			}
			if (!flag)
			{
				continue;
			}
			num = 0;
			if (array2[1].Contains('~'))
			{
				(int, int) tuple = array2[1].ToIntValueTuple('~');
				num = UnityEngine.Random.Range(tuple.Item1, tuple.Item2 + 1);
			}
			else
			{
				num = array2[1].ToInt();
			}
			if (num > 0)
			{
				if (!Enum.TryParse<ItemUseType>(array2[0], ignoreCase: true, out var result))
				{
					result = ItemUseType.NULL;
				}
				awards.Add((result, num, num2));
			}
		}
		return awards;
	}
}
