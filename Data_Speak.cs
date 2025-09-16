using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_Speak
{
	private static Data_Speak instance;

	private int row = 12;

	public List<int> list0 = new List<int>();

	public List<string> list1 = new List<string>();

	public List<string> list2 = new List<string>();

	public List<string> list3 = new List<string>();

	public List<string> list4 = new List<string>();

	public List<string> list5 = new List<string>();

	public List<string> list6 = new List<string>();

	public List<string> list7 = new List<string>();

	public List<string> list8 = new List<string>();

	public List<string> list9 = new List<string>();

	public List<string> list10 = new List<string>();

	public List<string> list11 = new List<string>();

	public static Data_Speak Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_Speak();
			}
			return instance;
		}
	}

	public Data_Speak()
	{
		Onload();
	}

	public string GetHpLower0(int id)
	{
		return list1[id - 1];
	}

	public string GetHpLower10(int id)
	{
		return list2[id - 1];
	}

	public string GetHpLower20(int id)
	{
		return list3[id - 1];
	}

	public string GetHpLower30(int id)
	{
		return list4[id - 1];
	}

	public string GetHpLower40(int id)
	{
		return list5[id - 1];
	}

	public string GetHpLower50(int id)
	{
		return list6[id - 1];
	}

	public string GetHpLower60(int id)
	{
		return list7[id - 1];
	}

	public string GetHpLower70(int id)
	{
		return list8[id - 1];
	}

	public string GetHpLower80(int id)
	{
		return list9[id - 1];
	}

	public string GetHpLower90(int id)
	{
		return list10[id - 1];
	}

	public string GetHpLower100(int id)
	{
		return list11[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_Speak.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_Speak.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(array2[1]);
			list2.Add(array2[2]);
			list3.Add(array2[3]);
			list4.Add(array2[4]);
			list5.Add(array2[5]);
			list6.Add(array2[6]);
			list7.Add(array2[7]);
			list8.Add(array2[8]);
			list9.Add(array2[9]);
			list10.Add(array2[10]);
			list11.Add(array2[11]);
		}
	}
}
