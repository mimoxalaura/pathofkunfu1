using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_AI
{
	private static Data_AI instance;

	private int row = 19;

	public List<int> list0 = new List<int>();

	public List<string> list1 = new List<string>();

	public List<float> list2 = new List<float>();

	public List<float> list3 = new List<float>();

	public List<float> list4 = new List<float>();

	public List<float> list5 = new List<float>();

	public List<float> list6 = new List<float>();

	public List<float> list7 = new List<float>();

	public List<float> list8 = new List<float>();

	public List<float> list9 = new List<float>();

	public List<string> list10 = new List<string>();

	public List<float> list11 = new List<float>();

	public List<float> list12 = new List<float>();

	public List<float> list13 = new List<float>();

	public List<float> list14 = new List<float>();

	public List<float> list15 = new List<float>();

	public List<string> list16 = new List<string>();

	public List<int> list17 = new List<int>();

	public List<float> list18 = new List<float>();

	public static Data_AI Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_AI();
			}
			return instance;
		}
	}

	public Data_AI()
	{
		Onload();
	}

	public string GetName(int id)
	{
		return list1[id - 1];
	}

	public float GetMaxAlertRadius(int id)
	{
		return list2[id - 1];
	}

	public float GetMinAlertRadius(int id)
	{
		return list3[id - 1];
	}

	public float GetAtkTime(int id)
	{
		return list4[id - 1];
	}

	public float GetChaseSpeed(int id)
	{
		return list5[id - 1];
	}

	public float GetWandSpeed(int id)
	{
		return list6[id - 1];
	}

	public float GetAttackChaseSpeed(int id)
	{
		return list7[id - 1];
	}

	public float GetAttackDistance(int id)
	{
		return list8[id - 1];
	}

	public float GetAttackDistance2(int id)
	{
		return list9[id - 1];
	}

	public string GetAttackSequence2ID(int id)
	{
		return list10[id - 1];
	}

	public float GetDefendRate(int id)
	{
		return list11[id - 1];
	}

	public float GetDefendDurationTime(int id)
	{
		return list12[id - 1];
	}

	public float GetDefendDeclineRate(int id)
	{
		return list13[id - 1];
	}

	public float GetEvaRate(int id)
	{
		return list14[id - 1];
	}

	public float GetFightBackRate(int id)
	{
		return list15[id - 1];
	}

	public string GetAttackSequenceID(int id)
	{
		return list16[id - 1];
	}

	public int GetMinBoomComboCount(int id)
	{
		return list17[id - 1];
	}

	public float GetBoomRate(int id)
	{
		return list18[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_AI.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_AI.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(array2[1]);
			list2.Add(float.Parse(array2[2]));
			list3.Add(float.Parse(array2[3]));
			list4.Add(float.Parse(array2[4]));
			list5.Add(float.Parse(array2[5]));
			list6.Add(float.Parse(array2[6]));
			list7.Add(float.Parse(array2[7]));
			list8.Add(float.Parse(array2[8]));
			list9.Add(float.Parse(array2[9]));
			list10.Add(array2[10]);
			list11.Add(float.Parse(array2[11]));
			list12.Add(float.Parse(array2[12]));
			list13.Add(float.Parse(array2[13]));
			list14.Add(float.Parse(array2[14]));
			list15.Add(float.Parse(array2[15]));
			list16.Add(array2[16]);
			list17.Add(int.Parse(array2[17]));
			list18.Add(float.Parse(array2[18]));
		}
	}
}
