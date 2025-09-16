using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_Wulin
{
	private static Data_Wulin instance;

	private int row = 7;

	public List<int> list0 = new List<int>();

	public List<string> list1 = new List<string>();

	public List<int> list2 = new List<int>();

	public List<string> list3 = new List<string>();

	public List<int> list4 = new List<int>();

	public List<int> list5 = new List<int>();

	public List<string> list6 = new List<string>();

	public static Data_Wulin Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_Wulin();
			}
			return instance;
		}
	}

	public Data_Wulin()
	{
		Onload();
	}

	public string GetName(int id)
	{
		return list1[id - 1];
	}

	public int GetTimes(int id)
	{
		return list2[id - 1];
	}

	public string GetItem1(int id)
	{
		return list3[id - 1];
	}

	public int GetItem1_Count_Min(int id)
	{
		return list4[id - 1];
	}

	public int GetItem1_Count_Max(int id)
	{
		return list5[id - 1];
	}

	public string GetConstDrop(int id)
	{
		return list6[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_Wulin.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_Wulin.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(array2[1]);
			list2.Add(int.Parse(array2[2]));
			list3.Add(array2[3]);
			list4.Add(int.Parse(array2[4]));
			list5.Add(int.Parse(array2[5]));
			list6.Add(array2[6]);
		}
	}
}
