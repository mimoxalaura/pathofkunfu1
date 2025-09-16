using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_BattleProperty
{
	private static Data_BattleProperty instance;

	private int row = 9;

	public List<int> list0 = new List<int>();

	public List<string> list1 = new List<string>();

	public List<float> list2 = new List<float>();

	public List<int> list3 = new List<int>();

	public List<float> list4 = new List<float>();

	public List<float> list5 = new List<float>();

	public List<float> list6 = new List<float>();

	public List<float> list7 = new List<float>();

	public List<float> list8 = new List<float>();

	public static Data_BattleProperty Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_BattleProperty();
			}
			return instance;
		}
	}

	public Data_BattleProperty()
	{
		Onload();
	}

	public string GetName(int id)
	{
		return list1[id - 1];
	}

	public float GetMorMax(int id)
	{
		return list2[id - 1];
	}

	public int GetMorRecoveryDelay(int id)
	{
		return list3[id - 1];
	}

	public float GetMorRecoverySpeed(int id)
	{
		return list4[id - 1];
	}

	public float GetResetMorMaxCnt(int id)
	{
		return list5[id - 1];
	}

	public float GetMorRate(int id)
	{
		return list6[id - 1];
	}

	public float GetEvaRate(int id)
	{
		return list7[id - 1];
	}

	public float GetFightBackRate(int id)
	{
		return list8[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_BattleProperty.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_BattleProperty.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(array2[1]);
			list2.Add(float.Parse(array2[2]));
			list3.Add(int.Parse(array2[3]));
			list4.Add(float.Parse(array2[4]));
			list5.Add(float.Parse(array2[5]));
			list6.Add(float.Parse(array2[6]));
			list7.Add(float.Parse(array2[7]));
			list8.Add(float.Parse(array2[8]));
		}
	}
}
