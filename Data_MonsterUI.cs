using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_MonsterUI
{
	private static Data_MonsterUI instance;

	private int row = 5;

	public List<int> list0 = new List<int>();

	public List<string> list1 = new List<string>();

	public List<string> list2 = new List<string>();

	public List<float> list3 = new List<float>();

	public List<float> list4 = new List<float>();

	public static Data_MonsterUI Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_MonsterUI();
			}
			return instance;
		}
	}

	public Data_MonsterUI()
	{
		Onload();
	}

	public string GetName(int id)
	{
		return list1[id - 1];
	}

	public string GetSkinName(int id)
	{
		return list2[id - 1];
	}

	public float GetHpSliderOffsetX(int id)
	{
		return list3[id - 1];
	}

	public float GetHpSliderOffsetY(int id)
	{
		return list4[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_MonsterUI.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_MonsterUI.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(array2[1]);
			list2.Add(array2[2]);
			list3.Add(float.Parse(array2[3]));
			list4.Add(float.Parse(array2[4]));
		}
	}
}
