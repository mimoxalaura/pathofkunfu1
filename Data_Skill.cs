using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_Skill
{
	private static Data_Skill instance;

	private int row = 3;

	public List<int> list0 = new List<int>();

	public List<string> list1 = new List<string>();

	public List<string> list2 = new List<string>();

	public static Data_Skill Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_Skill();
			}
			return instance;
		}
	}

	public Data_Skill()
	{
		Onload();
	}

	public string GetName(int id)
	{
		return list1[id - 1];
	}

	public string GetDes(int id)
	{
		return list2[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_Skill.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_Skill.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(array2[1]);
			list2.Add(array2[2]);
		}
	}
}
