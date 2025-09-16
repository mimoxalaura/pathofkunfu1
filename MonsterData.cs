using System;
using System.Collections.Generic;
using GProject;
using GProject.Data;
using UnityEngine;

[Serializable]
public class MonsterData
{
	public static readonly Dictionary<WeaponType, string> dicSpineUIAnimationName = new Dictionary<WeaponType, string>
	{
		{
			WeaponType.拳,
			"quan_zhandoudaiji"
		},
		{
			WeaponType.剑,
			"jian_zhandoudaiji"
		},
		{
			WeaponType.刀,
			"dao_zhandoudaiji"
		},
		{
			WeaponType.棍,
			"gun_zhandoudaiji"
		},
		{
			WeaponType.枪,
			"qiang_zhandoudaiji"
		}
	};

	private string animationName;

	private Dictionary<PartnerBattleAttributeType, int> addBattleAttribute;

	private PartnerDataNew partnerDataNew;

	private bool hasInitPartnerDataNew;

	private int tempValue;

	private int attackValue;

	public int id { get; set; }

	public string name { get; set; }

	public string model { get; set; }

	public string icon { get; set; }

	public string modelUI { get; set; }

	public string 角色模组 { get; set; }

	public string 战斗头像 { get; set; }

	public string 动物皮肤 { get; set; }

	public int 境界 { get; set; }

	public int AiId { get; set; }

	public int ExtraProperty { get; set; }

	public string Isendure { get; set; }

	public int ZY { get; set; }

	public int Speak { get; set; }

	public string buff组 { get; set; }

	public string PassiveSkillId { get; set; }

	public int 加点方向 { get; set; }

	public string 装备 { get; set; }

	public string 装备掉落概率 { get; set; }

	public string 武学造诣 { get; set; }

	public int 更换装备规则 { get; set; }

	public int 战斗智力 { get; set; }

	public int mutexGroup { get; set; }

	public int mutexPriority { get; set; }

	public string ReplaceDes { get; set; }

	public int 攻击欲望 { get; set; }

	public int 游走时间 { get; set; }

	public int 格挡欲望 { get; set; }

	public int 闪避欲望 { get; set; }

	public int 弹反欲望 { get; set; }

	public string 是否固定装备 { get; set; }

	public int 特殊战斗等级 { get; set; }

	public int Boss { get; set; }

	public int 动态境界上限 { get; set; }

	public int 装备品质范围 { get; set; }

	public int 武力 { get; set; }

	public int 身法 { get; set; }

	public int 筋骨 { get; set; }

	public int 内息 { get; set; }

	public int 悟性 { get; set; }

	public int 攻击力 { get; set; }

	public int 最小攻击力 { get; set; }

	public int 最大攻击力 { get; set; }

	public int 防御 { get; set; }

	public int 气血初始值 { get; set; }

	public int 气血最大值 { get; set; }

	public int 内力初始值 { get; set; }

	public int 内力最大值 { get; set; }

	public int 命中 { get; set; }

	public int 闪避 { get; set; }

	public int 格挡 { get; set; }

	public int 暴击率 { get; set; }

	public int 暴击伤害 { get; set; }

	public int 免暴率 { get; set; }

	public int 穿甲 { get; set; }

	public int 免伤 { get; set; }

	public int 气血回复 { get; set; }

	public int 内力回复 { get; set; }

	public int 反伤 { get; set; }

	public int 反击 { get; set; }

	public int 速度 { get; set; }

	public int 破招架 { get; set; }

	public int 破闪避 { get; set; }

	public string 应用武功 { get; set; }

	public string 应用武学招式 { get; set; }

	public string 应用通用招式 { get; set; }

	public string 应用内功 { get; set; }

	public string 应用内功招式 { get; set; }

	public string 应用轻功 { get; set; }

	public string 应用轻功招式 { get; set; }

	public string 应用心决 { get; set; }

	public string 应用轻击 { get; set; }

	public string 应用重击 { get; set; }

	public string 应用格挡 { get; set; }

	public string 应用闪避 { get; set; }

	public string 应用纵跃 { get; set; }

	public void SetMode()
	{
		if (modelUI != null)
		{
			return;
		}
		if (id == 1)
		{
			model = GDataManager.ModeZhuJue;
			modelUI = GDataManager.ModeZhuJue_UI;
			return;
		}
		if (id == 800001)
		{
			model = "chulinling";
		}
		modelUI = $"{model}_ui";
	}

	public string GetModelUI()
	{
		SetMode();
		return modelUI;
	}

	public string GetSpineName()
	{
		if (id == 1)
		{
			model = GDataManager.ModeZhuJue;
		}
		if (Singleton<GDataManager>.Instance.GetPartnerDataNewById(id) != null)
		{
			MyEuipData myEuipDataOnBody = Singleton<GDataManager>.Instance.playerData.GetMyEuipDataOnBody(id, GProject.EquipType.武器);
			if (myEuipDataOnBody != null)
			{
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipDataOnBody.quipId);
				if (gEquipData != null)
				{
					switch (gEquipData.GetWeaponTypeSmall())
					{
					case WeaponType.拳:
						return $"{model}_Quan";
					case WeaponType.剑:
						return $"{model}_Jian";
					case WeaponType.刀:
						return $"{model}_Dao";
					case WeaponType.棍:
						return $"{model}_Gun";
					case WeaponType.枪:
						return $"{model}_Qiang";
					}
				}
			}
			return $"{model}_Quan";
		}
		return model;
	}

	public string GetSpineUIAnimationName()
	{
		animationName = null;
		if (Singleton<GDataManager>.Instance.GetPartnerDataNewById(id) != null)
		{
			MyEuipData myEuipDataOnBody = Singleton<GDataManager>.Instance.playerData.GetMyEuipDataOnBody(id, GProject.EquipType.武器);
			if (myEuipDataOnBody != null)
			{
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipDataOnBody.quipId);
				if (gEquipData != null)
				{
					WeaponType weaponTypeSmall = gEquipData.GetWeaponTypeSmall();
					dicSpineUIAnimationName.TryGetValue(weaponTypeSmall, out animationName);
				}
			}
		}
		if (animationName == null)
		{
			animationName = dicSpineUIAnimationName[WeaponType.拳];
		}
		return animationName;
	}

	public Dictionary<PartnerBattleAttributeType, int> GetDictionaryAddBattleAttribute()
	{
		if (addBattleAttribute == null)
		{
			addBattleAttribute = new Dictionary<PartnerBattleAttributeType, int>();
		}
		return addBattleAttribute;
	}

	public void SetDictionaryAddBattleAttribute(Dictionary<PartnerBattleAttributeType, int> _addBattleAttribute)
	{
		addBattleAttribute = _addBattleAttribute;
	}

	public int GetAddBattleAttribute(PartnerBattleAttributeType partnerBattleAttributeType)
	{
		int value = 0;
		if (addBattleAttribute != null)
		{
			addBattleAttribute.TryGetValue(partnerBattleAttributeType, out value);
		}
		if (partnerBattleAttributeType == PartnerBattleAttributeType.最小攻击力 || partnerBattleAttributeType == PartnerBattleAttributeType.最大攻击力)
		{
			int value2 = 0;
			addBattleAttribute.TryGetValue(PartnerBattleAttributeType.攻击力, out value2);
			value += value2;
		}
		return value;
	}

	public List<(int, int)> GetListWuxue()
	{
		List<(int, int)> list = new List<(int, int)>();
		if (!string.IsNullOrEmpty(应用武功) && !"null".Equals(应用武功) && !"0".Equals(应用武功))
		{
			应用武功 = 应用武功.ReplaceChineseStr().Replace("skill,", string.Empty);
			(int, int) item = 应用武功.ToIntValueTuple();
			list.Add(item);
		}
		if (!string.IsNullOrEmpty(应用内功) && !"null".Equals(应用内功) && !"0".Equals(应用内功))
		{
			应用内功 = 应用内功.ReplaceChineseStr().Replace("skill,", string.Empty);
			(int, int) item2 = 应用内功.ToIntValueTuple();
			list.Add(item2);
		}
		if (!string.IsNullOrEmpty(应用轻功) && !"null".Equals(应用轻功) && !"0".Equals(应用轻功))
		{
			应用轻功 = 应用轻功.ReplaceChineseStr().Replace("skill,", string.Empty);
			(int, int) item3 = 应用轻功.ToIntValueTuple();
			list.Add(item3);
		}
		return list;
	}

	public void ResetValue()
	{
		武力 = 0;
		身法 = 0;
		筋骨 = 0;
		内息 = 0;
		攻击力 = 0;
		最小攻击力 = 0;
		最大攻击力 = 0;
		防御 = 0;
		气血初始值 = 0;
		气血最大值 = 0;
		内力初始值 = 0;
		内力最大值 = 0;
		命中 = 0;
		闪避 = 0;
		格挡 = 0;
		暴击率 = 0;
		暴击伤害 = 0;
		免暴率 = 0;
		穿甲 = 0;
		免伤 = 0;
		气血回复 = 0;
		内力回复 = 0;
		反伤 = 0;
		反击 = 0;
		速度 = 0;
		破招架 = 0;
		破闪避 = 0;
	}

	public void AddMonsterData(MonsterData data)
	{
		武力 += data.武力;
		身法 += data.身法;
		筋骨 += data.筋骨;
		内息 += data.内息;
		最小攻击力 += data.最小攻击力;
		最大攻击力 += data.最大攻击力;
		防御 += data.防御;
		气血初始值 += data.气血初始值;
		气血最大值 += data.气血最大值;
		内力初始值 += data.内力初始值;
		内力最大值 += data.内力最大值;
		命中 += data.命中;
		闪避 += data.闪避;
		格挡 += data.格挡;
		暴击率 += data.暴击率;
		暴击伤害 += data.暴击伤害;
		免暴率 += data.免暴率;
		穿甲 += data.穿甲;
		免伤 += data.免伤;
		气血回复 += data.气血回复;
		内力回复 += data.内力回复;
		反伤 += data.反伤;
		反击 += data.反击;
		速度 += data.速度;
		破招架 += data.破招架;
		破闪避 += data.破闪避;
	}

	public void AddPartnerAttribute(PartnerAttribute data)
	{
		武力 += data.武力;
		身法 += data.身法;
		筋骨 += data.筋骨;
		内息 += data.内息;
	}

	public void AddAttribute(PartnerAttributeType attribute, int value)
	{
		switch (attribute)
		{
		case PartnerAttributeType.武力:
			武力 += value;
			break;
		case PartnerAttributeType.筋骨:
			筋骨 += value;
			break;
		case PartnerAttributeType.身法:
			身法 += value;
			break;
		case PartnerAttributeType.内息:
			内息 += value;
			break;
		}
	}

	public void MinusAttribute(PartnerAttributeType attribute, int value)
	{
		switch (attribute)
		{
		case PartnerAttributeType.武力:
			武力 -= value;
			break;
		case PartnerAttributeType.筋骨:
			筋骨 -= value;
			break;
		case PartnerAttributeType.身法:
			身法 -= value;
			break;
		case PartnerAttributeType.内息:
			内息 -= value;
			break;
		}
	}

	public void AddAttribute(Dictionary<PartnerAttributeType, int> dicAttributeAdd)
	{
		if (dicAttributeAdd == null)
		{
			return;
		}
		foreach (KeyValuePair<PartnerAttributeType, int> item in dicAttributeAdd)
		{
			AddAttribute(item.Key, item.Value);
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
			MinusAttribute(item.Key, item.Value);
		}
	}

	public void AddPartnerBattleAttributeType(Dictionary<PartnerBattleAttributeType, int> dicAttribute)
	{
		if (dicAttribute == null)
		{
			return;
		}
		foreach (KeyValuePair<PartnerBattleAttributeType, int> item in dicAttribute)
		{
			AddBattleAttributeType(item.Key, item.Value);
		}
	}

	public void MinusPartnerBattleAttributeType(Dictionary<PartnerBattleAttributeType, int> dicAttribute)
	{
		if (dicAttribute == null)
		{
			return;
		}
		foreach (KeyValuePair<PartnerBattleAttributeType, int> item in dicAttribute)
		{
			AddBattleAttributeType(item.Key, -item.Value);
		}
	}

	public void AddBattleAttributeType(PartnerBattleAttributeType attribute, int value)
	{
		switch (attribute)
		{
		case PartnerBattleAttributeType.武力:
			武力 += value;
			break;
		case PartnerBattleAttributeType.筋骨:
			筋骨 += value;
			break;
		case PartnerBattleAttributeType.身法:
			身法 += value;
			break;
		case PartnerBattleAttributeType.内息:
			内息 += value;
			break;
		case PartnerBattleAttributeType.攻击力:
			攻击力 += value;
			break;
		case PartnerBattleAttributeType.最小攻击力:
			最小攻击力 += value;
			break;
		case PartnerBattleAttributeType.最大攻击力:
			最大攻击力 += value;
			break;
		case PartnerBattleAttributeType.防御:
			防御 += value;
			break;
		case PartnerBattleAttributeType.气血:
			气血初始值 += value;
			break;
		case PartnerBattleAttributeType.气血最大值:
			气血最大值 += value;
			break;
		case PartnerBattleAttributeType.内力:
			内力初始值 += value;
			break;
		case PartnerBattleAttributeType.内力最大值:
			内力最大值 += value;
			break;
		case PartnerBattleAttributeType.命中:
			命中 += value;
			break;
		case PartnerBattleAttributeType.闪避:
			闪避 += value;
			break;
		case PartnerBattleAttributeType.格挡:
			格挡 += value;
			break;
		case PartnerBattleAttributeType.气血回复:
			气血回复 += value;
			break;
		case PartnerBattleAttributeType.内力回复:
			内力回复 += value;
			break;
		case PartnerBattleAttributeType.免伤:
			免伤 += value;
			break;
		case PartnerBattleAttributeType.破甲:
			穿甲 += value;
			break;
		case PartnerBattleAttributeType.暴击:
			暴击率 += value;
			break;
		case PartnerBattleAttributeType.暴伤:
			暴击伤害 += value;
			break;
		case PartnerBattleAttributeType.反击伤害:
			反伤 += value;
			break;
		case PartnerBattleAttributeType.速度:
			速度 += value;
			break;
		case PartnerBattleAttributeType.反击率:
			反击 += value;
			break;
		case PartnerBattleAttributeType.破格挡:
			破招架 += value;
			break;
		case PartnerBattleAttributeType.破闪避:
			破闪避 += value;
			break;
		case PartnerBattleAttributeType.悟性:
		case PartnerBattleAttributeType.内力攻击:
		case PartnerBattleAttributeType.内力防御:
		case PartnerBattleAttributeType.调息:
		case PartnerBattleAttributeType.护体:
		case PartnerBattleAttributeType.出手次序:
		case PartnerBattleAttributeType.暴击率:
		case PartnerBattleAttributeType.暴击防御:
		case PartnerBattleAttributeType.免暴率:
		case PartnerBattleAttributeType.合击概率:
		case PartnerBattleAttributeType.Hit概率:
		case PartnerBattleAttributeType.combo概率:
			break;
		}
	}

	public int GetAttribute(PartnerAttributeType attribute)
	{
		return attribute switch
		{
			PartnerAttributeType.武力 => GetBattleAttributeType(PartnerBattleAttributeType.武力), 
			PartnerAttributeType.筋骨 => GetBattleAttributeType(PartnerBattleAttributeType.筋骨), 
			PartnerAttributeType.身法 => GetBattleAttributeType(PartnerBattleAttributeType.身法), 
			PartnerAttributeType.内息 => GetBattleAttributeType(PartnerBattleAttributeType.内息), 
			_ => 0, 
		};
	}

	public int GetBattleAttributeType(PartnerBattleAttributeType attribute, bool isOnlyBaseAttribute = false)
	{
		if (!hasInitPartnerDataNew)
		{
			hasInitPartnerDataNew = true;
			partnerDataNew = Singleton<GDataManager>.Instance.GetPartnerDataNewById(id);
		}
		tempValue = 0;
		switch (attribute)
		{
		case PartnerBattleAttributeType.武力:
			if (partnerDataNew != null)
			{
				tempValue = (int)((float)武力 * partnerDataNew.武力成长);
			}
			else
			{
				tempValue = 武力;
			}
			break;
		case PartnerBattleAttributeType.筋骨:
			if (partnerDataNew != null)
			{
				tempValue = (int)((float)筋骨 * partnerDataNew.筋骨成长);
			}
			else
			{
				tempValue = 筋骨;
			}
			break;
		case PartnerBattleAttributeType.身法:
			if (partnerDataNew != null)
			{
				tempValue = (int)((float)身法 * partnerDataNew.身法成长);
			}
			else
			{
				tempValue = 身法;
			}
			break;
		case PartnerBattleAttributeType.内息:
			if (partnerDataNew != null)
			{
				tempValue = (int)((float)内息 * partnerDataNew.内息成长);
			}
			else
			{
				tempValue = 内息;
			}
			break;
		case PartnerBattleAttributeType.悟性:
			if (partnerDataNew != null)
			{
				tempValue = (int)((float)悟性 * partnerDataNew.悟性成长);
			}
			else
			{
				tempValue = 悟性;
			}
			break;
		case PartnerBattleAttributeType.攻击力:
			tempValue = 攻击力;
			break;
		case PartnerBattleAttributeType.最小攻击力:
			tempValue = (int)((float)武力 * 1.2f) + 最小攻击力 + 攻击力;
			break;
		case PartnerBattleAttributeType.最大攻击力:
			tempValue = (int)((float)武力 * 2f) + 最大攻击力 + 攻击力;
			break;
		case PartnerBattleAttributeType.防御:
			tempValue = 筋骨 * 2 + 防御;
			break;
		case PartnerBattleAttributeType.气血:
			tempValue = 筋骨 * 5 + 气血初始值;
			break;
		case PartnerBattleAttributeType.气血最大值:
			tempValue = 筋骨 * 5 + 气血最大值;
			break;
		case PartnerBattleAttributeType.内力:
			tempValue = 内息 * 4 + 内力初始值;
			break;
		case PartnerBattleAttributeType.内力最大值:
			tempValue = 内息 * 4 + 内力最大值;
			break;
		case PartnerBattleAttributeType.内力攻击:
			return 0;
		case PartnerBattleAttributeType.内力防御:
			tempValue = 内息 * 4;
			break;
		case PartnerBattleAttributeType.命中:
			tempValue = 身法 * 4 + 命中;
			break;
		case PartnerBattleAttributeType.闪避:
			tempValue = 身法 + 闪避;
			break;
		case PartnerBattleAttributeType.格挡:
			tempValue = 身法 * 2 + 格挡;
			break;
		case PartnerBattleAttributeType.气血回复:
			tempValue = (int)((float)筋骨 * 0.25f) + 气血回复;
			break;
		case PartnerBattleAttributeType.内力回复:
			tempValue = (int)((float)内息 * 0.2f) + 内力回复;
			break;
		case PartnerBattleAttributeType.调息:
			tempValue = (int)((float)GetAttribute(PartnerAttributeType.内息) * 1.5f);
			break;
		case PartnerBattleAttributeType.破甲:
			tempValue = (int)((float)GetAttribute(PartnerAttributeType.身法) * 0.1f);
			break;
		case PartnerBattleAttributeType.出手次序:
			tempValue = GetAttribute(PartnerAttributeType.身法);
			break;
		case PartnerBattleAttributeType.暴击:
			GetAttribute(PartnerAttributeType.武力);
			tempValue = 0 + 暴击率;
			break;
		case PartnerBattleAttributeType.暴伤:
			GetAttribute(PartnerAttributeType.武力);
			tempValue = 0 + 暴击伤害;
			break;
		case PartnerBattleAttributeType.免暴率:
			GetAttribute(PartnerAttributeType.筋骨);
			tempValue = 0;
			break;
		case PartnerBattleAttributeType.护体:
			tempValue = GetAttribute(PartnerAttributeType.内息) * 4;
			break;
		case PartnerBattleAttributeType.速度:
			tempValue = GetAttribute(PartnerAttributeType.身法) * 3 + 速度;
			break;
		case PartnerBattleAttributeType.破格挡:
			tempValue = 破招架;
			break;
		case PartnerBattleAttributeType.破闪避:
			tempValue = 破闪避;
			break;
		case PartnerBattleAttributeType.伤害:
			return attackValue;
		}
		if (!isOnlyBaseAttribute)
		{
			tempValue += GetAddBattleAttribute(attribute);
		}
		return tempValue;
	}

	internal int GetTotalHP()
	{
		return GetBattleAttributeType(PartnerBattleAttributeType.气血最大值);
	}

	internal int GetTotalMP()
	{
		return GetBattleAttributeType(PartnerBattleAttributeType.内力最大值);
	}

	public bool CanBreakShanBi()
	{
		int battleAttributeType = GetBattleAttributeType(PartnerBattleAttributeType.破闪避);
		return UnityEngine.Random.Range(0, 10000) < battleAttributeType;
	}

	public bool CanBreakGeDang()
	{
		int battleAttributeType = GetBattleAttributeType(PartnerBattleAttributeType.破格挡);
		return UnityEngine.Random.Range(0, 10000) < battleAttributeType;
	}

	public int GetBattleValue()
	{
		return 0 + GetBattleAttributeType(PartnerBattleAttributeType.最小攻击力) * 6 + GetBattleAttributeType(PartnerBattleAttributeType.最大攻击力) * 12 + GetBattleAttributeType(PartnerBattleAttributeType.防御) * 8 + GetBattleAttributeType(PartnerBattleAttributeType.命中) * 6 + GetBattleAttributeType(PartnerBattleAttributeType.闪避) * 3 + GetBattleAttributeType(PartnerBattleAttributeType.格挡) * 6 + GetBattleAttributeType(PartnerBattleAttributeType.气血最大值) * 2 + GetBattleAttributeType(PartnerBattleAttributeType.内力) + GetBattleAttributeType(PartnerBattleAttributeType.内力防御) * 6 + (int)((float)GetBattleAttributeType(PartnerBattleAttributeType.内力攻击) * 10f) + (int)((float)GetBattleAttributeType(PartnerBattleAttributeType.气血回复) * 0.1f) + (int)((float)GetBattleAttributeType(PartnerBattleAttributeType.内力回复) * 0.1f) + GetAttribute(PartnerAttributeType.身法) * 8;
	}

	public bool CanShanBi(MonsterData other)
	{
		int battleAttributeType = other.GetBattleAttributeType(PartnerBattleAttributeType.命中);
		int battleAttributeType2 = GetBattleAttributeType(PartnerBattleAttributeType.闪避);
		float num = (float)battleAttributeType2 * 0.25f / (float)(battleAttributeType2 + battleAttributeType);
		float num2 = UnityEngine.Random.Range(0f, 1f);
		return num >= num2;
	}

	public bool CanBaoJi(MonsterData other)
	{
		int battleAttributeType = GetBattleAttributeType(PartnerBattleAttributeType.暴击);
		int num = UnityEngine.Random.Range(0, 10000);
		return battleAttributeType > num;
	}

	public int GetAttackValue()
	{
		attackValue = UnityEngine.Random.Range(GetBattleAttributeType(PartnerBattleAttributeType.最小攻击力), GetBattleAttributeType(PartnerBattleAttributeType.最大攻击力));
		return attackValue;
	}

	public int GetBaoJi(int attkValue)
	{
		return (int)UnityEngine.Random.Range((float)attkValue * 1.1f, (float)attkValue * 1.6f);
	}

	public int GetBaoJiRate()
	{
		return UnityEngine.Random.Range(10, 60);
	}

	public bool CanPoFang(PartnerData other)
	{
		int battleAttributeType = GetBattleAttributeType(PartnerBattleAttributeType.破甲);
		int battleAttributeType2 = GetBattleAttributeType(PartnerBattleAttributeType.闪避);
		float num = (float)battleAttributeType * 1f / (float)(battleAttributeType2 + battleAttributeType);
		float num2 = UnityEngine.Random.Range(0f, 1f);
		return num >= num2;
	}

	public bool CanGeDang(MonsterData other)
	{
		int battleAttributeType = other.GetBattleAttributeType(PartnerBattleAttributeType.速度);
		int battleAttributeType2 = GetBattleAttributeType(PartnerBattleAttributeType.格挡);
		float num = (float)battleAttributeType2 * 0.3f / (float)(battleAttributeType2 + battleAttributeType);
		float num2 = UnityEngine.Random.Range(0f, 1f);
		return num >= num2;
	}
}
