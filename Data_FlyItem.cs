using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Data_FlyItem
{
	private static Data_FlyItem instance;

	private int row = 69;

	public List<int> list0 = new List<int>();

	public List<string> list1 = new List<string>();

	public List<string> list2 = new List<string>();

	public List<float> list3 = new List<float>();

	public List<int> list4 = new List<int>();

	public List<int> list5 = new List<int>();

	public List<int> list6 = new List<int>();

	public List<int> list7 = new List<int>();

	public List<int> list8 = new List<int>();

	public List<float> list9 = new List<float>();

	public List<int> list10 = new List<int>();

	public List<float> list11 = new List<float>();

	public List<int> list12 = new List<int>();

	public List<float> list13 = new List<float>();

	public List<float> list14 = new List<float>();

	public List<float> list15 = new List<float>();

	public List<float> list16 = new List<float>();

	public List<int> list17 = new List<int>();

	public List<int> list18 = new List<int>();

	public List<float> list19 = new List<float>();

	public List<float> list20 = new List<float>();

	public List<float> list21 = new List<float>();

	public List<float> list22 = new List<float>();

	public List<float> list23 = new List<float>();

	public List<float> list24 = new List<float>();

	public List<int> list25 = new List<int>();

	public List<float> list26 = new List<float>();

	public List<float> list27 = new List<float>();

	public List<float> list28 = new List<float>();

	public List<float> list29 = new List<float>();

	public List<float> list30 = new List<float>();

	public List<float> list31 = new List<float>();

	public List<float> list32 = new List<float>();

	public List<float> list33 = new List<float>();

	public List<float> list34 = new List<float>();

	public List<int> list35 = new List<int>();

	public List<float> list36 = new List<float>();

	public List<float> list37 = new List<float>();

	public List<float> list38 = new List<float>();

	public List<float> list39 = new List<float>();

	public List<float> list40 = new List<float>();

	public List<float> list41 = new List<float>();

	public List<int> list42 = new List<int>();

	public List<float> list43 = new List<float>();

	public List<float> list44 = new List<float>();

	public List<int> list45 = new List<int>();

	public List<float> list46 = new List<float>();

	public List<int> list47 = new List<int>();

	public List<int> list48 = new List<int>();

	public List<int> list49 = new List<int>();

	public List<int> list50 = new List<int>();

	public List<int> list51 = new List<int>();

	public List<int> list52 = new List<int>();

	public List<int> list53 = new List<int>();

	public List<int> list54 = new List<int>();

	public List<float> list55 = new List<float>();

	public List<float> list56 = new List<float>();

	public List<float> list57 = new List<float>();

	public List<int> list58 = new List<int>();

	public List<float> list59 = new List<float>();

	public List<float> list60 = new List<float>();

	public List<float> list61 = new List<float>();

	public List<int> list62 = new List<int>();

	public List<float> list63 = new List<float>();

	public List<float> list64 = new List<float>();

	public List<float> list65 = new List<float>();

	public List<int> list66 = new List<int>();

	public List<string> list67 = new List<string>();

	public List<string> list68 = new List<string>();

	public static Data_FlyItem Singleton
	{
		get
		{
			if (instance == null)
			{
				instance = new Data_FlyItem();
			}
			return instance;
		}
	}

	public Data_FlyItem()
	{
		Onload();
	}

	public string GetName(int id)
	{
		return list1[id - 1];
	}

	public string GetPrefabName(int id)
	{
		return list2[id - 1];
	}

	public float GetShadowScale(int id)
	{
		return list3[id - 1];
	}

	public int GetCouldBlocked(int id)
	{
		return list4[id - 1];
	}

	public int GetAttackType(int id)
	{
		return list5[id - 1];
	}

	public int GetEachBeHitCounts(int id)
	{
		return list6[id - 1];
	}

	public int GetSE(int id)
	{
		return list7[id - 1];
	}

	public int GetSoundHit(int id)
	{
		return list8[id - 1];
	}

	public float GetSoundHitVolume(int id)
	{
		return list9[id - 1];
	}

	public int GetSoundBlock(int id)
	{
		return list10[id - 1];
	}

	public float GetSoundBlockVolume(int id)
	{
		return list11[id - 1];
	}

	public int GetSoundDead(int id)
	{
		return list12[id - 1];
	}

	public float GetSoundDeadVolume(int id)
	{
		return list13[id - 1];
	}

	public float GetZNonUseDistance(int id)
	{
		return list14[id - 1];
	}

	public float GetZup(int id)
	{
		return list15[id - 1];
	}

	public float GetZDown(int id)
	{
		return list16[id - 1];
	}

	public int GetSource(int id)
	{
		return list17[id - 1];
	}

	public int GetInitRotate(int id)
	{
		return list18[id - 1];
	}

	public float GetInitScale(int id)
	{
		return list19[id - 1];
	}

	public float GetInitOffsetX(int id)
	{
		return list20[id - 1];
	}

	public float GetInitOffsetY(int id)
	{
		return list21[id - 1];
	}

	public float GetInitOffsetZ(int id)
	{
		return list22[id - 1];
	}

	public float GetInitDirX(int id)
	{
		return list23[id - 1];
	}

	public float GetInitDirY(int id)
	{
		return list24[id - 1];
	}

	public int GetCouldMove(int id)
	{
		return list25[id - 1];
	}

	public float GetInitSpeed_X(int id)
	{
		return list26[id - 1];
	}

	public float GetInitTime_X(int id)
	{
		return list27[id - 1];
	}

	public float GetInitAccSpeed_X(int id)
	{
		return list28[id - 1];
	}

	public float GetInitSpeed_Y(int id)
	{
		return list29[id - 1];
	}

	public float GetInitTime_Y(int id)
	{
		return list30[id - 1];
	}

	public float GetInitAccSpeed_Y(int id)
	{
		return list31[id - 1];
	}

	public float GetInitSpeed_Z(int id)
	{
		return list32[id - 1];
	}

	public float GetInitTime_Z(int id)
	{
		return list33[id - 1];
	}

	public float GetInitAccSpeed_Z(int id)
	{
		return list34[id - 1];
	}

	public int GetInitMoveCurveType(int id)
	{
		return list35[id - 1];
	}

	public float GetLifeTime(int id)
	{
		return list36[id - 1];
	}

	public float GetCollider_Offset_X(int id)
	{
		return list37[id - 1];
	}

	public float GetCollider_Offset_Y(int id)
	{
		return list38[id - 1];
	}

	public float GetCollider_Size_X(int id)
	{
		return list39[id - 1];
	}

	public float GetCollider_Size_Y(int id)
	{
		return list40[id - 1];
	}

	public float GetCollider_Size_Z(int id)
	{
		return list41[id - 1];
	}

	public int GetColliderJumpAttack(int id)
	{
		return list42[id - 1];
	}

	public float GetShadowOffsetX(int id)
	{
		return list43[id - 1];
	}

	public float GetShadowOffsetY(int id)
	{
		return list44[id - 1];
	}

	public int GetColliderMaxCheckCount(int id)
	{
		return list45[id - 1];
	}

	public float GetCollider_Enable_Intervial(int id)
	{
		return list46[id - 1];
	}

	public int GetCollider_Enable_FrameStart(int id)
	{
		return list47[id - 1];
	}

	public int GetCouldBeHitSource(int id)
	{
		return list48[id - 1];
	}

	public int GetHitID(int id)
	{
		return list49[id - 1];
	}

	public int GetHp(int id)
	{
		return list50[id - 1];
	}

	public int GetHitHurtHp(int id)
	{
		return list51[id - 1];
	}

	public int GetAttack(int id)
	{
		return list52[id - 1];
	}

	public int GetDeadCondition(int id)
	{
		return list53[id - 1];
	}

	public int GetHitEnemyEffect(int id)
	{
		return list54[id - 1];
	}

	public float GetHitEnemyEffectScale(int id)
	{
		return list55[id - 1];
	}

	public float GetHitEnemyEffectOffsetX(int id)
	{
		return list56[id - 1];
	}

	public float GetHitEnemyEffectOffsetY(int id)
	{
		return list57[id - 1];
	}

	public int GetHitGroundEffect(int id)
	{
		return list58[id - 1];
	}

	public float GetHitGroundEffectScale(int id)
	{
		return list59[id - 1];
	}

	public float GetHitGroundEffectOffsetX(int id)
	{
		return list60[id - 1];
	}

	public float GetHitGroundEffectOffsetY(int id)
	{
		return list61[id - 1];
	}

	public int GetVanishEffect(int id)
	{
		return list62[id - 1];
	}

	public float GetVanishEffectScale(int id)
	{
		return list63[id - 1];
	}

	public float GetVanishEffectOffsetX(int id)
	{
		return list64[id - 1];
	}

	public float GetVanishEffectOffsetY(int id)
	{
		return list65[id - 1];
	}

	public int GetCallCondition(int id)
	{
		return list66[id - 1];
	}

	public string GetCallID(int id)
	{
		return list67[id - 1];
	}

	public string GetBuffID(int id)
	{
		return list68[id - 1];
	}

	public void Onload()
	{
		File.OpenText(Application.dataPath + "/StreamingAssets/TornData/Data_FlyItem.txt").ReadLine();
		string[] array = File.ReadAllLines(Application.dataPath + "/StreamingAssets/TornData/Data_FlyItem.txt");
		for (int i = 2; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			list0.Add(int.Parse(array2[0]));
			list1.Add(array2[1]);
			list2.Add(array2[2]);
			list3.Add(float.Parse(array2[3]));
			list4.Add(int.Parse(array2[4]));
			list5.Add(int.Parse(array2[5]));
			list6.Add(int.Parse(array2[6]));
			list7.Add(int.Parse(array2[7]));
			list8.Add(int.Parse(array2[8]));
			list9.Add(float.Parse(array2[9]));
			list10.Add(int.Parse(array2[10]));
			list11.Add(float.Parse(array2[11]));
			list12.Add(int.Parse(array2[12]));
			list13.Add(float.Parse(array2[13]));
			list14.Add(float.Parse(array2[14]));
			list15.Add(float.Parse(array2[15]));
			list16.Add(float.Parse(array2[16]));
			list17.Add(int.Parse(array2[17]));
			list18.Add(int.Parse(array2[18]));
			list19.Add(float.Parse(array2[19]));
			list20.Add(float.Parse(array2[20]));
			list21.Add(float.Parse(array2[21]));
			list22.Add(float.Parse(array2[22]));
			list23.Add(float.Parse(array2[23]));
			list24.Add(float.Parse(array2[24]));
			list25.Add(int.Parse(array2[25]));
			list26.Add(float.Parse(array2[26]));
			list27.Add(float.Parse(array2[27]));
			list28.Add(float.Parse(array2[28]));
			list29.Add(float.Parse(array2[29]));
			list30.Add(float.Parse(array2[30]));
			list31.Add(float.Parse(array2[31]));
			list32.Add(float.Parse(array2[32]));
			list33.Add(float.Parse(array2[33]));
			list34.Add(float.Parse(array2[34]));
			list35.Add(int.Parse(array2[35]));
			list36.Add(float.Parse(array2[36]));
			list37.Add(float.Parse(array2[37]));
			list38.Add(float.Parse(array2[38]));
			list39.Add(float.Parse(array2[39]));
			list40.Add(float.Parse(array2[40]));
			list41.Add(float.Parse(array2[41]));
			list42.Add(int.Parse(array2[42]));
			list43.Add(float.Parse(array2[43]));
			list44.Add(float.Parse(array2[44]));
			list45.Add(int.Parse(array2[45]));
			list46.Add(float.Parse(array2[46]));
			list47.Add(int.Parse(array2[47]));
			list48.Add(int.Parse(array2[48]));
			list49.Add(int.Parse(array2[49]));
			list50.Add(int.Parse(array2[50]));
			list51.Add(int.Parse(array2[51]));
			list52.Add(int.Parse(array2[52]));
			list53.Add(int.Parse(array2[53]));
			list54.Add(int.Parse(array2[54]));
			list55.Add(float.Parse(array2[55]));
			list56.Add(float.Parse(array2[56]));
			list57.Add(float.Parse(array2[57]));
			list58.Add(int.Parse(array2[58]));
			list59.Add(float.Parse(array2[59]));
			list60.Add(float.Parse(array2[60]));
			list61.Add(float.Parse(array2[61]));
			list62.Add(int.Parse(array2[62]));
			list63.Add(float.Parse(array2[63]));
			list64.Add(float.Parse(array2[64]));
			list65.Add(float.Parse(array2[65]));
			list66.Add(int.Parse(array2[66]));
			list67.Add(array2[67]);
			list68.Add(array2[68]);
		}
	}
}
