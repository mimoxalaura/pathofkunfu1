using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_AI_NGQG
{
	private static Data_AI_NGQG instance;

	private int row = 13;

	public List<int> list0 = new List<int>();

	public List<int> list1 = new List<int>();

	public List<int> list2 = new List<int>();

	public List<string> list3 = new List<string>();

	public List<int> list4 = new List<int>();

	public List<string> list5 = new List<string>();

	public List<int> list6 = new List<int>();

	public List<int> list7 = new List<int>();

	public List<int> list8 = new List<int>();

	public List<int> list9 = new List<int>();

	public List<int> list10 = new List<int>();

	public List<float> list11 = new List<float>();

	public List<float> list12 = new List<float>();

	public static Data_AI_NGQG Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_AI_NGQG();
			}
			return instance;
		}
	}

	public Data_AI_NGQG()
	{
		Onload();
	}

	public int GetOID(int id)
	{
		return list1[id - 1];
	}

	public int GetCardID(int id)
	{
		return list2[id - 1];
	}

	public string GetName(int id)
	{
		return list3[id - 1];
	}

	public int GetSection(int id)
	{
		return list4[id - 1];
	}

	public string GetAnimationName(int id)
	{
		return list5[id - 1];
	}

	public int GetType(int id)
	{
		return list6[id - 1];
	}

	public int GetReleaseCDNeed(int id)
	{
		return list7[id - 1];
	}

	public int GetReleaseStateNeed(int id)
	{
		return list8[id - 1];
	}

	public int GetEndToState(int id)
	{
		return list9[id - 1];
	}

	public int GetNextToStateFrame(int id)
	{
		return list10[id - 1];
	}

	public float GetReleaseHpNeed(int id)
	{
		return list11[id - 1];
	}

	public float GetGroupReleaseHpNeed(int id)
	{
		return list12[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_AI_NGQG.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_AI_NGQG.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(int.Parse(array2[1]));
			list2.Add(int.Parse(array2[2]));
			list3.Add(array2[3]);
			list4.Add(int.Parse(array2[4]));
			list5.Add(array2[5]);
			list6.Add(int.Parse(array2[6]));
			list7.Add(int.Parse(array2[7]));
			list8.Add(int.Parse(array2[8]));
			list9.Add(int.Parse(array2[9]));
			list10.Add(int.Parse(array2[10]));
			list11.Add(float.Parse(array2[11]));
			list12.Add(float.Parse(array2[12]));
		}
	}
}
