using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_AI_Condition
{
	private static Data_AI_Condition instance;

	private int row = 7;

	public List<int> list0 = new List<int>();

	public List<string> list1 = new List<string>();

	public List<float> list2 = new List<float>();

	public List<float> list3 = new List<float>();

	public List<float> list4 = new List<float>();

	public List<float> list5 = new List<float>();

	public List<string> list6 = new List<string>();

	public static Data_AI_Condition Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_AI_Condition();
			}
			return instance;
		}
	}

	public Data_AI_Condition()
	{
		Onload();
	}

	public string GetName(int id)
	{
		return list1[id - 1];
	}

	public float GetC1_HpRateHigher(int id)
	{
		return list2[id - 1];
	}

	public float GetC2_HpRateLower(int id)
	{
		return list3[id - 1];
	}

	public float GetC3_TargetHpRateHigher(int id)
	{
		return list4[id - 1];
	}

	public float GetC4_TargetHpRateLower(int id)
	{
		return list5[id - 1];
	}

	public string GetC5_TargetCurBeHitSkill(int id)
	{
		return list6[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_AI_Condition.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_AI_Condition.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(array2[1]);
			list2.Add(float.Parse(array2[2]));
			list3.Add(float.Parse(array2[3]));
			list4.Add(float.Parse(array2[4]));
			list5.Add(float.Parse(array2[5]));
			list6.Add(array2[6]);
		}
	}
}
