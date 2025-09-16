using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_Effect
{
	private static Data_Effect instance;

	private int row = 16;

	public List<int> list0 = new List<int>();

	public List<string> list1 = new List<string>();

	public List<int> list2 = new List<int>();

	public List<string> list3 = new List<string>();

	public List<int> list4 = new List<int>();

	public List<int> list5 = new List<int>();

	public List<int> list6 = new List<int>();

	public List<int> list7 = new List<int>();

	public List<float> list8 = new List<float>();

	public List<int> list9 = new List<int>();

	public List<float> list10 = new List<float>();

	public List<float> list11 = new List<float>();

	public List<float> list12 = new List<float>();

	public List<int> list13 = new List<int>();

	public List<float> list14 = new List<float>();

	public List<float> list15 = new List<float>();

	public static Data_Effect Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_Effect();
			}
			return instance;
		}
	}

	public Data_Effect()
	{
		Onload();
	}

	public string GetName(int id)
	{
		return list1[id - 1];
	}

	public int GetPrefabID(int id)
	{
		return list2[id - 1];
	}

	public string GetClipName(int id)
	{
		return list3[id - 1];
	}

	public int GetPlayEffect(int id)
	{
		return list4[id - 1];
	}

	public int GetOrderForward(int id)
	{
		return list5[id - 1];
	}

	public int GetAnimInterrupt(int id)
	{
		return list6[id - 1];
	}

	public int GetFollowHero(int id)
	{
		return list7[id - 1];
	}

	public float GetScale_Male(int id)
	{
		return list8[id - 1];
	}

	public int GetRotation_Male(int id)
	{
		return list9[id - 1];
	}

	public float GetOffsetX_Male(int id)
	{
		return list10[id - 1];
	}

	public float GetOffsetY_Male(int id)
	{
		return list11[id - 1];
	}

	public float GetScale_Female(int id)
	{
		return list12[id - 1];
	}

	public int GetRotation_Female(int id)
	{
		return list13[id - 1];
	}

	public float GetOffsetX_Female(int id)
	{
		return list14[id - 1];
	}

	public float GetOffsetY_Female(int id)
	{
		return list15[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_Effect.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_Effect.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(array2[1]);
			list2.Add(int.Parse(array2[2]));
			list3.Add(array2[3]);
			list4.Add(int.Parse(array2[4]));
			list5.Add(int.Parse(array2[5]));
			list6.Add(int.Parse(array2[6]));
			list7.Add(int.Parse(array2[7]));
			list8.Add(float.Parse(array2[8]));
			list9.Add(int.Parse(array2[9]));
			list10.Add(float.Parse(array2[10]));
			list11.Add(float.Parse(array2[11]));
			list12.Add(float.Parse(array2[12]));
			list13.Add(int.Parse(array2[13]));
			list14.Add(float.Parse(array2[14]));
			list15.Add(float.Parse(array2[15]));
		}
	}
}
