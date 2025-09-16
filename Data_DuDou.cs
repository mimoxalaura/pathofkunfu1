using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_DuDou
{
	private static Data_DuDou instance;

	private int row = 9;

	public List<int> list0 = new List<int>();

	public List<int> list1 = new List<int>();

	public List<int> list2 = new List<int>();

	public List<float> list3 = new List<float>();

	public List<int> list4 = new List<int>();

	public List<int> list5 = new List<int>();

	public List<int> list6 = new List<int>();

	public List<int> list7 = new List<int>();

	public List<int> list8 = new List<int>();

	public static Data_DuDou Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_DuDou();
			}
			return instance;
		}
	}

	public Data_DuDou()
	{
		Onload();
	}

	public int GetMinPrice(int id)
	{
		return list1[id - 1];
	}

	public int GetMaxPrice(int id)
	{
		return list2[id - 1];
	}

	public float GetPower(int id)
	{
		return list3[id - 1];
	}

	public int GetBuff0_Price(int id)
	{
		return list4[id - 1];
	}

	public int GetBuff1_Price(int id)
	{
		return list5[id - 1];
	}

	public int GetBuff2_Price(int id)
	{
		return list6[id - 1];
	}

	public int GetBuff3_Price(int id)
	{
		return list7[id - 1];
	}

	public int GetBuff4_Price(int id)
	{
		return list8[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_DuDou.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_DuDou.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(int.Parse(array2[1]));
			list2.Add(int.Parse(array2[2]));
			list3.Add(float.Parse(array2[3]));
			list4.Add(int.Parse(array2[4]));
			list5.Add(int.Parse(array2[5]));
			list6.Add(int.Parse(array2[6]));
			list7.Add(int.Parse(array2[7]));
			list8.Add(int.Parse(array2[8]));
		}
	}
}
