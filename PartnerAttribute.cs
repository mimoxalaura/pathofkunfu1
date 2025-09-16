using System;
using System.Collections.Generic;
using GProject.Data;

[Serializable]
public class PartnerAttribute
{
	private int trainingTotalSeconds;

	private PartnerDataNew partnerDataNew;

	private bool hasInitPartnerDataNew;

	private Dictionary<PartnerAttributeType, int> dicAttributeAdd;

	public int id { get; set; }

	public int level { get; set; }

	public int 武力 { get; set; }

	public int 身法 { get; set; }

	public int 筋骨 { get; set; }

	public int 内息 { get; set; }

	public int skillPoint { get; set; }

	public int hp { get; set; }

	public int mp { get; set; }

	public bool initHp { get; set; }

	public int EXP { get; set; }

	public List<int> listWuXue { get; set; }

	public List<MyWuxueData> listMyWuxueData { get; set; }

	public List<int> listWuXueTraining { get; set; }

	public List<int> listZaoYi { get; set; }

	public void SetSkillPoint(int maxLevel)
	{
		int num = (maxLevel - 1) * 3;
		num -= 武力;
		num -= 身法;
		num -= 筋骨;
		num -= 内息;
		skillPoint = num;
		if (skillPoint < 0)
		{
			skillPoint = 0;
		}
	}

	private void InitHPAndMP()
	{
		if (!initHp)
		{
			initHp = true;
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (playerData != null && playerData.GetPartner(id) != null)
			{
				MonsterData battlePartner = playerData.GetBattlePartner(id);
				hp = battlePartner.GetTotalHP();
				mp = battlePartner.GetTotalMP();
			}
		}
	}

	public int GetHP()
	{
		InitHPAndMP();
		return hp;
	}

	public int GetMP()
	{
		InitHPAndMP();
		return mp;
	}

	public void LevelUp(int levelLimit)
	{
		if (level < 1)
		{
			level = 1;
		}
		bool num = levelLimit < 1;
		LevelUPData levelUPDataById = Singleton<GDataManager>.Instance.GetLevelUPDataById(level);
		int num2 = 0;
		if (num)
		{
			while (levelUPDataById != null && levelUPDataById.EXP <= EXP)
			{
				num2++;
				EXP -= levelUPDataById.EXP;
				levelUPDataById = Singleton<GDataManager>.Instance.GetLevelUPDataById(level + num2);
			}
		}
		else
		{
			while (level < levelLimit && levelUPDataById != null && levelUPDataById.EXP2 <= EXP)
			{
				num2++;
				EXP -= levelUPDataById.EXP2;
				levelUPDataById = Singleton<GDataManager>.Instance.GetLevelUPDataById(level + num2);
			}
		}
		if (num2 > 0)
		{
			MonsterData partner = Singleton<GDataManager>.Instance.playerData.GetPartner(id);
			int num3 = 3 * num2;
			skillPoint += num3;
			UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>" + partner.name + "</color><color=red>等级</color>", num2);
			UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>" + partner.name + "</color><color=red>可分配属性点</color>", num3);
			Singleton<GDataManager>.Instance.playerData.Test_AddHPAndMP();
			level += num2;
		}
	}

	public List<int> GetListWuXue()
	{
		if (listWuXue == null)
		{
			listWuXue = new List<int>(3) { 0, 0, 0 };
			if (listMyWuxueData == null)
			{
				GetListMyWuxueData();
			}
		}
		return listWuXue;
	}

	public List<MyWuxueData> GetListMyWuxueData()
	{
		if (listMyWuxueData == null)
		{
			listMyWuxueData = new List<MyWuxueData>();
			MonsterData monsterDataById = Singleton<GDataManager>.Instance.GetMonsterDataById(id);
			if (monsterDataById != null)
			{
				List<(int, int)> listWuxue = monsterDataById.GetListWuxue();
				if (listWuxue != null && listWuxue.Count > 0)
				{
					MyWuxueData myWuxueData = null;
					WuxueData wuxueData = null;
					GetListWuXue();
					for (int i = 0; i < listWuxue.Count; i++)
					{
						wuxueData = Singleton<GDataManager>.Instance.GetWuxueData(listWuxue[i].Item1);
						if (wuxueData == null)
						{
							continue;
						}
						myWuxueData = new MyWuxueData();
						myWuxueData.id = listWuxue[i].Item1;
						myWuxueData.level = listWuxue[i].Item2;
						listMyWuxueData.Add(myWuxueData);
						int wuxueType = (int)wuxueData.GetWuxueType();
						if (wuxueType < listWuXue.Count)
						{
							listWuXue[wuxueType] = myWuxueData.id;
						}
						if (Singleton<GDataManager>.Instance.playerData != null && Singleton<GDataManager>.Instance.playerData.GetPartner(id) != null)
						{
							PartnerAttribute partnerAttribute = Singleton<GDataManager>.Instance.playerData.GetPartnerAttribute(id);
							if (partnerAttribute != null)
							{
								Singleton<GDataManager>.Instance.playerData.AddPointWuxueZaoYiOnInit(partnerAttribute, myWuxueData);
							}
						}
					}
				}
			}
		}
		return listMyWuxueData;
	}

	public MyWuxueData GetMyWuxueData(int wuxueId)
	{
		GetListMyWuxueData();
		if (listMyWuxueData != null)
		{
			for (int i = 0; i < listMyWuxueData.Count; i++)
			{
				if (listMyWuxueData[i].id == wuxueId)
				{
					return listMyWuxueData[i];
				}
			}
		}
		return null;
	}

	public List<int> GetListWuXueTraining()
	{
		return listWuXueTraining;
	}

	public void SetTrainingTotalSeconds(int seconds)
	{
		trainingTotalSeconds = seconds;
	}

	public int GetTrainingTotalSeconds()
	{
		if (trainingTotalSeconds < 1 && listWuXueTraining != null && listWuXueTraining.Count >= 4)
		{
			MyWuxueData myWuxueData = GetMyWuxueData(listWuXueTraining[0]);
			int num = myWuxueData.id * 100 + myWuxueData.level;
			WuxueLevelData wuxueLevelData = Singleton<GDataManager>.Instance.GetWuxueLevelData(num);
			if (wuxueLevelData == null)
			{
				return 0;
			}
			List<int> timeCooldown = wuxueLevelData.GetTimeCooldown();
			if (timeCooldown != null && timeCooldown.Count == 3)
			{
				trainingTotalSeconds = timeCooldown[0] * 3600 + timeCooldown[1] * 60 + timeCooldown[2];
			}
		}
		return trainingTotalSeconds;
	}

	public int GetTrainingCurrentSeconds()
	{
		int result = 0;
		if (listWuXueTraining != null && listWuXueTraining.Count >= 4)
		{
			result = listWuXueTraining[1] * 3600 + listWuXueTraining[2] * 60 + listWuXueTraining[3];
		}
		return result;
	}

	public bool AddSpeed(int m)
	{
		if (listWuXueTraining == null || listWuXueTraining.Count < 4)
		{
			return false;
		}
		if (listWuXueTraining[2] >= m)
		{
			listWuXueTraining[2] -= m;
		}
		else if (listWuXueTraining[1] * 60 + listWuXueTraining[2] >= m)
		{
			m -= listWuXueTraining[2];
			listWuXueTraining[2] = 0;
			int num = listWuXueTraining[1] * 60 - m;
			listWuXueTraining[1] = num / 60;
			listWuXueTraining[2] = num % 60;
		}
		else
		{
			listWuXueTraining[1] = 0;
			listWuXueTraining[2] = 0;
			listWuXueTraining[3] = 0;
		}
		return true;
	}

	public void UpdateSecond()
	{
		if (listWuXueTraining != null && listWuXueTraining.Count >= 4)
		{
			if (listWuXueTraining[3] > 0)
			{
				listWuXueTraining[3] = listWuXueTraining[3] - 1;
			}
			else if (listWuXueTraining[2] > 0)
			{
				listWuXueTraining[2] = listWuXueTraining[2] - 1;
				listWuXueTraining[3] = 59;
			}
			else if (listWuXueTraining[1] > 0)
			{
				listWuXueTraining[1] = listWuXueTraining[1] - 1;
				listWuXueTraining[2] = 59;
				listWuXueTraining[3] = 59;
			}
			else
			{
				listWuXueTraining.Clear();
				listWuXueTraining = null;
				trainingTotalSeconds = 0;
			}
		}
	}

	public List<int> GetListZaoYi()
	{
		if (listZaoYi == null)
		{
			listZaoYi = new List<int>(8) { 0, 0, 0, 0, 0, 0, 0, 0 };
		}
		return listZaoYi;
	}

	internal void AddZaoYi(WuxueZaoYiType wuxueZaoYiType, int point)
	{
		GetListZaoYi();
		int num = (int)(wuxueZaoYiType - 1);
		if (num > -1 && num < listZaoYi.Count)
		{
			listZaoYi[num] += point;
		}
	}

	public int GetWuXueZaoYi(int wuxueZaoYiType)
	{
		GetListZaoYi();
		if (!hasInitPartnerDataNew)
		{
			hasInitPartnerDataNew = true;
			partnerDataNew = Singleton<GDataManager>.Instance.GetPartnerDataNewById(id);
		}
		if (partnerDataNew != null)
		{
			switch ((WuxueZaoYiType)wuxueZaoYiType)
			{
			case WuxueZaoYiType.未知:
				return (int)(partnerDataNew.拳脚成长 * (float)listZaoYi[wuxueZaoYiType]);
			case WuxueZaoYiType.拳脚:
				return (int)(partnerDataNew.剑术成长 * (float)listZaoYi[wuxueZaoYiType]);
			case WuxueZaoYiType.剑术:
				return (int)(partnerDataNew.刀法成长 * (float)listZaoYi[wuxueZaoYiType]);
			case WuxueZaoYiType.刀法:
				return (int)(partnerDataNew.长兵成长 * (float)listZaoYi[wuxueZaoYiType]);
			case WuxueZaoYiType.长兵:
				return (int)(partnerDataNew.奇门成长 * (float)listZaoYi[wuxueZaoYiType]);
			case WuxueZaoYiType.奇门:
				return (int)(partnerDataNew.火器成长 * (float)listZaoYi[wuxueZaoYiType]);
			case WuxueZaoYiType.火器:
				return (int)(partnerDataNew.内功成长 * (float)listZaoYi[wuxueZaoYiType]);
			case WuxueZaoYiType.内功:
				return (int)(partnerDataNew.轻功成长 * (float)listZaoYi[wuxueZaoYiType]);
			}
		}
		return listZaoYi[wuxueZaoYiType];
	}

	public Dictionary<PartnerAttributeType, int> ResetAttributeCount()
	{
		if (dicAttributeAdd == null)
		{
			dicAttributeAdd = new Dictionary<PartnerAttributeType, int>();
		}
		dicAttributeAdd[PartnerAttributeType.武力] = 武力;
		dicAttributeAdd[PartnerAttributeType.筋骨] = 筋骨;
		dicAttributeAdd[PartnerAttributeType.身法] = 身法;
		dicAttributeAdd[PartnerAttributeType.内息] = 内息;
		skillPoint += 武力 + 筋骨 + 身法 + 内息;
		武力 = 0;
		筋骨 = 0;
		身法 = 0;
		内息 = 0;
		return dicAttributeAdd;
	}

	public void AddAttribute(Dictionary<PartnerAttributeType, int> dicAttributeAdd)
	{
		if (dicAttributeAdd == null)
		{
			return;
		}
		foreach (KeyValuePair<PartnerAttributeType, int> item in dicAttributeAdd)
		{
			switch (item.Key)
			{
			case PartnerAttributeType.武力:
				武力 += item.Value;
				break;
			case PartnerAttributeType.筋骨:
				筋骨 += item.Value;
				break;
			case PartnerAttributeType.身法:
				身法 += item.Value;
				break;
			case PartnerAttributeType.内息:
				内息 += item.Value;
				break;
			}
		}
	}

	public void MinusAttribute(Dictionary<PartnerAttributeType, int> dicAttributeAdd)
	{
		if (dicAttributeAdd == null)
		{
			return;
		}
		foreach (KeyValuePair<PartnerAttributeType, int> item in dicAttributeAdd)
		{
			switch (item.Key)
			{
			case PartnerAttributeType.武力:
				武力 -= item.Value;
				break;
			case PartnerAttributeType.筋骨:
				筋骨 -= item.Value;
				break;
			case PartnerAttributeType.身法:
				身法 -= item.Value;
				break;
			case PartnerAttributeType.内息:
				内息 -= item.Value;
				break;
			}
		}
	}

	internal void AddHP(int num, int max)
	{
		hp += num;
		if (hp < 0)
		{
			hp = 0;
		}
		else if (hp > max)
		{
			hp = max;
		}
	}

	internal void AddMP(int num, int max)
	{
		mp += num;
		if (mp < 0)
		{
			mp = 0;
		}
		else if (mp > max)
		{
			mp = max;
		}
	}
}
