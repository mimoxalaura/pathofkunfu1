using System;
using System.Collections.Generic;
using GProject;
using MiniExcelLibs.Attributes;
using UnityEngine;

public class MonsterTeamData
{
	private int[] monsterArray;

	private int[] monsterPos;

	private int[] monsterArray2;

	private int[] monsterPos2;

	private List<(ItemUseType, int, int)> awards;

	public int id { get; set; }

	public string name { get; set; }

	public string monster { get; set; }

	public string monster1 { get; set; }

	public string monster2 { get; set; }

	public string 助战 { get; set; }

	public int 脚本战斗 { get; set; }

	public string battleMap { get; set; }

	public int updateTime { get; set; }

	public int ZY { get; set; }

	public string award { get; set; }

	public int cost { get; set; }

	public string 胜利条件 { get; set; }

	public string 失败条件 { get; set; }

	public string 剧情杀 { get; set; }

	public float 角色初始位置X { get; set; }

	public float 角色初始位置Y { get; set; }

	public string 怪物出现条件 { get; set; }

	public string 怪物出现位置 { get; set; }

	public string 助战出现位置 { get; set; }

	public string 战斗脚本 { get; set; }

	public string 随机掉落 { get; set; }

	public string isHelp { get; set; }

	[ExcelIgnore(true)]
	public bool isRefreshBoss { get; set; }

	public (int[], int[]) GetMonster()
	{
		if (monsterArray != null)
		{
			return (monsterArray, monsterPos);
		}
		if (!string.IsNullOrWhiteSpace(monster))
		{
			monster = monster.Trim();
			monster = monster.Replace('；', ';');
			monster = monster.Replace('，', ',');
			string[] array = monster.ToStringArray(';');
			monsterArray = new int[array.Length];
			monsterPos = new int[array.Length];
			string[] array2 = null;
			for (int i = 0; i < array.Length; i++)
			{
				array2 = array[i].ToStringArray();
				if (array2.Length > 2)
				{
					monsterArray[i] = array2[1].ToInt();
					monsterPos[i] = array2[2].ToInt();
				}
			}
		}
		return (monsterArray, monsterPos);
	}

	public (int[], int[]) GetPartner()
	{
		if (monsterArray2 != null)
		{
			return (monsterArray2, monsterPos2);
		}
		if (!string.IsNullOrWhiteSpace(助战) && !助战.Equals("0"))
		{
			助战 = 助战.Trim();
			助战 = 助战.Replace('；', ';');
			助战 = 助战.Replace('，', ',');
			string[] array = 助战.ToStringArray(';');
			monsterArray2 = new int[array.Length];
			monsterPos2 = new int[array.Length];
			string[] array2 = null;
			for (int i = 0; i < array.Length; i++)
			{
				array2 = array[i].ToStringArray();
				if (array2.Length > 2)
				{
					monsterArray2[i] = array2[1].ToInt();
					monsterPos2[i] = array2[2].ToInt();
				}
			}
		}
		return (monsterArray2, monsterPos2);
	}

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
			array2 = array[i].Trim().ToStringArray('+');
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
