using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_AI_AttackSequence
{
	private static Data_AI_AttackSequence instance;

	private int row = 18;

	public List<int> list0 = new List<int>();

	public List<string> list1 = new List<string>();

	public List<string> list2 = new List<string>();

	public List<string> list3 = new List<string>();

	public List<string> list4 = new List<string>();

	public List<string> list5 = new List<string>();

	public List<int> list6 = new List<int>();

	public List<int> list7 = new List<int>();

	public List<string> list8 = new List<string>();

	public List<int> list9 = new List<int>();

	public List<string> list10 = new List<string>();

	public List<string> list11 = new List<string>();

	public List<int> list12 = new List<int>();

	public List<int> list13 = new List<int>();

	public List<int> list14 = new List<int>();

	public List<int> list15 = new List<int>();

	public List<int> list16 = new List<int>();

	public List<int> list17 = new List<int>();

	public static Data_AI_AttackSequence Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_AI_AttackSequence();
			}
			return instance;
		}
	}

	public Data_AI_AttackSequence()
	{
		Onload();
	}

	public string GetName(int id)
	{
		return list1[id - 1];
	}

	public string GetAnimationName(int id)
	{
		return list2[id - 1];
	}

	public string GetSkillType(int id)
	{
		return list3[id - 1];
	}

	public string GetAnimationDescription(int id)
	{
		return list4[id - 1];
	}

	public string GetDurationTime(int id)
	{
		return list5[id - 1];
	}

	public int GetCD(int id)
	{
		return list6[id - 1];
	}

	public int GetIsCheckCost(int id)
	{
		return list7[id - 1];
	}

	public string GetCheckAnimationName(int id)
	{
		return list8[id - 1];
	}

	public int GetChangeConditionID(int id)
	{
		return list9[id - 1];
	}

	public string GetAttackSequeceID_Miss(int id)
	{
		return list10[id - 1];
	}

	public string GetAttackSequeceID(int id)
	{
		return list11[id - 1];
	}

	public int GetChangeConditionID2(int id)
	{
		return list12[id - 1];
	}

	public int GetChangeConditionFrame2(int id)
	{
		return list13[id - 1];
	}

	public int GetAttackSequeceID2(int id)
	{
		return list14[id - 1];
	}

	public int GetChangeConditionID3(int id)
	{
		return list15[id - 1];
	}

	public int GetChangeConditionFrame3(int id)
	{
		return list16[id - 1];
	}

	public int GetAttackSequeceID3(int id)
	{
		return list17[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_AI_AttackSequence.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_AI_AttackSequence.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(array2[1]);
			list2.Add(array2[2]);
			list3.Add(array2[3]);
			list4.Add(array2[4]);
			list5.Add(array2[5]);
			list6.Add(int.Parse(array2[6]));
			list7.Add(int.Parse(array2[7]));
			list8.Add(array2[8]);
			list9.Add(int.Parse(array2[9]));
			list10.Add(array2[10]);
			list11.Add(array2[11]);
			list12.Add(int.Parse(array2[12]));
			list13.Add(int.Parse(array2[13]));
			list14.Add(int.Parse(array2[14]));
			list15.Add(int.Parse(array2[15]));
			list16.Add(int.Parse(array2[16]));
			list17.Add(int.Parse(array2[17]));
		}
	}
}
