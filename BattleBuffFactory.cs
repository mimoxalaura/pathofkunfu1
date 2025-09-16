using System;
using System.Collections.Generic;
using ActionFrame.Runtime;
using GProject.Data;
using UnityEngine;

public static class BattleBuffFactory
{
	public static List<BattleBuffBase> listPoolBattleBuff;

	public static T CreateBattleBuff<T>()
	{
		if (listPoolBattleBuff != null)
		{
			for (int i = 0; i < listPoolBattleBuff.Count; i++)
			{
				if (listPoolBattleBuff[i] is T)
				{
					T result = listPoolBattleBuff[i].ConvertTo<T>();
					listPoolBattleBuff.RemoveAt(i);
					return result;
				}
			}
		}
		return Activator.CreateInstance<T>();
	}

	public static void PushBackBattleBuff(BattleBuffBase buffBase, ESkeletonAnimation hero)
	{
		if (buffBase != null)
		{
			buffBase.OnRemoveBuff(hero);
			if (listPoolBattleBuff == null)
			{
				listPoolBattleBuff = new List<BattleBuffBase>();
			}
			if (!listPoolBattleBuff.Contains(buffBase))
			{
				listPoolBattleBuff.Add(buffBase);
			}
		}
	}

	public static void ClearBattleBuff()
	{
		if (listPoolBattleBuff != null)
		{
			listPoolBattleBuff.Clear();
		}
	}

	public static BattleBuffBase CreateBuffByStringList(string str, ESkeletonAnimation hero)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		return CreateBuffByStringList(str.ToStringList(), hero);
	}

	public static BattleBuffBase CreateBuffByStringList(List<string> listStr, ESkeletonAnimation hero)
	{
		if (listStr == null || listStr.Count == 0)
		{
			return null;
		}
		if (listStr != null && listStr.Count > 0)
		{
			BattleBuffType result = BattleBuffType.None;
			if (Enum.TryParse<BattleBuffType>(listStr[0], out result))
			{
				int count = listStr.Count;
				switch (result)
				{
				case BattleBuffType.无敌:
				{
					WuDiBuff wuDiBuff = CreateBattleBuff<WuDiBuff>();
					if (count > 1)
					{
						float aliveTime3 = listStr[1].ToFloat();
						wuDiBuff.aliveTime = aliveTime3;
						wuDiBuff.IsAliveAllTime = false;
					}
					else
					{
						wuDiBuff.IsAliveAllTime = true;
					}
					return wuDiBuff;
				}
				case BattleBuffType.难觅:
					if (count > 2)
					{
						BattleSkillData battleSkillDataByName = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(listStr[1]);
						if (battleSkillDataByName != null)
						{
							float aliveTime6 = listStr[2].ToFloat();
							NanMiBuff nanMiBuff = CreateBattleBuff<NanMiBuff>();
							nanMiBuff.aliveTime = aliveTime6;
							nanMiBuff.stateName = battleSkillDataByName.stateName;
							return nanMiBuff;
						}
						Debug.LogError("添加难觅Buff错误：SkillId");
					}
					break;
				case BattleBuffType.重击攻击命中增加buff:
					if (count > 1)
					{
						BigAttackOnHurtBuff bigAttackOnHurtBuff = CreateBattleBuff<BigAttackOnHurtBuff>();
						List<string> list2 = new List<string>();
						for (int j = 1; j < count; j++)
						{
							list2.Add(listStr[j]);
						}
						bigAttackOnHurtBuff.buffAdd = CreateBuffByStringList(list2, hero);
						return bigAttackOnHurtBuff;
					}
					break;
				case BattleBuffType.攻击力:
					if (count > 1)
					{
						AttackRateBuff attackRateBuff = CreateBattleBuff<AttackRateBuff>();
						attackRateBuff.rate = listStr[1].ToFloat();
						if (count > 2)
						{
							attackRateBuff.aliveTime = listStr[2].ToFloat();
							attackRateBuff.IsAliveAllTime = false;
						}
						else
						{
							attackRateBuff.IsAliveAllTime = true;
							attackRateBuff.aliveTime = 1f;
						}
						return attackRateBuff;
					}
					break;
				case BattleBuffType.防御力:
					if (count > 1)
					{
						DefenseRateBuff defenseRateBuff = CreateBattleBuff<DefenseRateBuff>();
						defenseRateBuff.rate = listStr[1].ToFloat();
						if (count > 2)
						{
							defenseRateBuff.aliveTime = listStr[2].ToFloat();
							defenseRateBuff.IsAliveAllTime = false;
						}
						else
						{
							defenseRateBuff.IsAliveAllTime = true;
							defenseRateBuff.aliveTime = 1f;
						}
						return defenseRateBuff;
					}
					break;
				case BattleBuffType.攻击增加:
					if (count > 1)
					{
						AttackBuff attackBuff = CreateBattleBuff<AttackBuff>();
						attackBuff.value = listStr[1].ToInt();
						if (count > 2)
						{
							attackBuff.aliveTime = listStr[2].ToFloat();
							attackBuff.IsAliveAllTime = false;
						}
						else
						{
							attackBuff.IsAliveAllTime = true;
							attackBuff.aliveTime = 1f;
						}
						return attackBuff;
					}
					break;
				case BattleBuffType.防御增加:
					if (count > 1)
					{
						DefenseBuff defenseBuff = CreateBattleBuff<DefenseBuff>();
						defenseBuff.value = listStr[1].ToInt();
						if (count > 2)
						{
							defenseBuff.aliveTime = listStr[2].ToFloat();
							defenseBuff.IsAliveAllTime = false;
						}
						else
						{
							defenseBuff.IsAliveAllTime = true;
							defenseBuff.aliveTime = 1f;
						}
						return defenseBuff;
					}
					break;
				case BattleBuffType.气血值增加:
					if (count > 1)
					{
						QiXueZhiBuff qiXueZhiBuff = CreateBattleBuff<QiXueZhiBuff>();
						qiXueZhiBuff.value = listStr[1].ToInt();
						return qiXueZhiBuff;
					}
					break;
				case BattleBuffType.气血值设置为最大值百分比:
					if (count > 1)
					{
						QiXueZhiSetRateBuff qiXueZhiSetRateBuff = CreateBattleBuff<QiXueZhiSetRateBuff>();
						qiXueZhiSetRateBuff.Rate = listStr[1].ToFloat();
						return qiXueZhiSetRateBuff;
					}
					break;
				case BattleBuffType.闪避率设置为:
					if (count > 1)
					{
						SetShanBiRateBuff setShanBiRateBuff = CreateBattleBuff<SetShanBiRateBuff>();
						setShanBiRateBuff.rate = listStr[1].ToFloat();
						return setShanBiRateBuff;
					}
					break;
				case BattleBuffType.致盲:
				{
					ZhiMangBuff zhiMangBuff = CreateBattleBuff<ZhiMangBuff>();
					if (count > 1)
					{
						float aliveTime2 = listStr[1].ToFloat();
						zhiMangBuff.aliveTime = aliveTime2;
						zhiMangBuff.IsAliveAllTime = false;
					}
					else
					{
						zhiMangBuff.IsAliveAllTime = true;
						zhiMangBuff.aliveTime = 1f;
					}
					return zhiMangBuff;
				}
				case BattleBuffType.移动速度:
					if (count > 1)
					{
						MoveSpeedBuff moveSpeedBuff = CreateBattleBuff<MoveSpeedBuff>();
						moveSpeedBuff.rate = listStr[1].ToFloat();
						if (count > 2)
						{
							moveSpeedBuff.aliveTime = listStr[2].ToFloat();
							moveSpeedBuff.IsAliveAllTime = false;
						}
						else
						{
							moveSpeedBuff.IsAliveAllTime = true;
							moveSpeedBuff.aliveTime = 1f;
						}
						return moveSpeedBuff;
					}
					break;
				case BattleBuffType.敌方负面状态额外伤害:
				{
					if (count <= 2)
					{
						break;
					}
					int num7 = listStr[2].ToInt();
					if (num7 > 0 && hero != null)
					{
						List<DebuffHurtBuff> buffs2 = hero.GetBuffs<DebuffHurtBuff>();
						if (buffs2 != null && buffs2.Count >= num7)
						{
							return null;
						}
					}
					int hurt = listStr[1].ToInt();
					DebuffHurtBuff debuffHurtBuff = CreateBattleBuff<DebuffHurtBuff>();
					if (count > 3)
					{
						debuffHurtBuff.IsAliveAllTime = false;
						if (Mathf.Abs(debuffHurtBuff.aliveTime = listStr[3].ToFloat()) < float.Epsilon)
						{
							debuffHurtBuff.IsAliveAllTime = true;
							debuffHurtBuff.aliveTime = 1f;
						}
					}
					else
					{
						debuffHurtBuff.IsAliveAllTime = true;
						debuffHurtBuff.aliveTime = 1f;
					}
					debuffHurtBuff.hurt = hurt;
					return debuffHurtBuff;
				}
				case BattleBuffType.Boss观战:
					return CreateBattleBuff<BossLookBuff>();
				case BattleBuffType.暴击:
				{
					if (count <= 1)
					{
						break;
					}
					BaoJiBuff baoJiBuff = CreateBattleBuff<BaoJiBuff>();
					baoJiBuff.strValue = listStr[1];
					if (count > 2)
					{
						float num3 = listStr[2].ToFloat();
						baoJiBuff.IsAliveAllTime = false;
						baoJiBuff.aliveTime = num3;
						if (Mathf.Abs(num3) < float.Epsilon)
						{
							baoJiBuff.IsAliveAllTime = true;
							baoJiBuff.aliveTime = 1f;
						}
					}
					else
					{
						baoJiBuff.IsAliveAllTime = true;
						baoJiBuff.aliveTime = 1f;
					}
					return baoJiBuff;
				}
				case BattleBuffType.暴击招式段数:
				{
					if (count <= 3)
					{
						break;
					}
					BaoJiSkillAttackNumBuff baoJiSkillAttackNumBuff = CreateBattleBuff<BaoJiSkillAttackNumBuff>();
					baoJiSkillAttackNumBuff.InitBuff(listStr[1], listStr[2], listStr[3]);
					if (count > 4)
					{
						float num9 = listStr[4].ToFloat();
						baoJiSkillAttackNumBuff.IsAliveAllTime = false;
						baoJiSkillAttackNumBuff.aliveTime = num9;
						if (Mathf.Abs(num9) < float.Epsilon)
						{
							baoJiSkillAttackNumBuff.IsAliveAllTime = true;
							baoJiSkillAttackNumBuff.aliveTime = 1f;
						}
					}
					else
					{
						baoJiSkillAttackNumBuff.IsAliveAllTime = true;
						baoJiSkillAttackNumBuff.aliveTime = 1f;
					}
					return baoJiSkillAttackNumBuff;
				}
				case BattleBuffType.闪避:
				{
					if (count <= 1)
					{
						break;
					}
					ShanbiBuff shanbiBuff = CreateBattleBuff<ShanbiBuff>();
					shanbiBuff.strValue = listStr[1];
					if (count > 2)
					{
						float num6 = listStr[2].ToFloat();
						shanbiBuff.IsAliveAllTime = false;
						shanbiBuff.aliveTime = num6;
						if (Mathf.Abs(num6) < float.Epsilon)
						{
							shanbiBuff.IsAliveAllTime = true;
							shanbiBuff.aliveTime = 1f;
						}
					}
					else
					{
						shanbiBuff.IsAliveAllTime = true;
						shanbiBuff.aliveTime = 1f;
					}
					return shanbiBuff;
				}
				case BattleBuffType.命中:
				{
					if (count <= 1)
					{
						break;
					}
					MingZhongBuff mingZhongBuff = CreateBattleBuff<MingZhongBuff>();
					mingZhongBuff.strValue = listStr[1];
					if (count > 2)
					{
						float num4 = listStr[2].ToFloat();
						mingZhongBuff.IsAliveAllTime = false;
						mingZhongBuff.aliveTime = num4;
						if (Mathf.Abs(num4) < float.Epsilon)
						{
							mingZhongBuff.IsAliveAllTime = true;
							mingZhongBuff.aliveTime = 1f;
						}
					}
					else
					{
						mingZhongBuff.IsAliveAllTime = true;
						mingZhongBuff.aliveTime = 1f;
					}
					return mingZhongBuff;
				}
				case BattleBuffType.回血:
				{
					if (count <= 1)
					{
						break;
					}
					HuiXueRateBuff huiXueRateBuff = CreateBattleBuff<HuiXueRateBuff>();
					huiXueRateBuff.strValue = listStr[1];
					if (count > 2)
					{
						float num = listStr[2].ToFloat();
						huiXueRateBuff.IsAliveAllTime = false;
						huiXueRateBuff.aliveTime = num;
						if (Mathf.Abs(num) < float.Epsilon)
						{
							huiXueRateBuff.IsAliveAllTime = true;
							huiXueRateBuff.aliveTime = 1f;
						}
					}
					else
					{
						huiXueRateBuff.IsAliveAllTime = true;
						huiXueRateBuff.aliveTime = 1f;
					}
					return huiXueRateBuff;
				}
				case BattleBuffType.气血值:
				{
					if (count <= 1)
					{
						break;
					}
					HuiXuePerSecondBuff huiXuePerSecondBuff = CreateBattleBuff<HuiXuePerSecondBuff>();
					huiXuePerSecondBuff.strValue = listStr[1];
					if (count > 2)
					{
						float num8 = listStr[2].ToFloat();
						huiXuePerSecondBuff.IsAliveAllTime = false;
						huiXuePerSecondBuff.aliveTime = num8;
						if (Mathf.Abs(num8) < float.Epsilon)
						{
							huiXuePerSecondBuff.IsAliveAllTime = true;
							huiXuePerSecondBuff.aliveTime = 1f;
						}
					}
					else
					{
						huiXuePerSecondBuff.IsAliveAllTime = true;
						huiXuePerSecondBuff.aliveTime = 1f;
					}
					return huiXuePerSecondBuff;
				}
				case BattleBuffType.不消耗体力:
					if (count > 1)
					{
						NoCostTiliBuff noCostTiliBuff = CreateBattleBuff<NoCostTiliBuff>();
						float aliveTime8 = listStr[1].ToFloat();
						noCostTiliBuff.IsAliveAllTime = false;
						noCostTiliBuff.aliveTime = aliveTime8;
						return noCostTiliBuff;
					}
					break;
				case BattleBuffType.内劲增加比例:
				{
					if (count <= 1)
					{
						break;
					}
					AddRateMPBuff addRateMPBuff = CreateBattleBuff<AddRateMPBuff>();
					addRateMPBuff.strValue = listStr[1];
					if (count > 2)
					{
						float num5 = listStr[2].ToFloat();
						addRateMPBuff.IsAliveAllTime = false;
						addRateMPBuff.aliveTime = num5;
						if (Mathf.Abs(num5) < float.Epsilon)
						{
							addRateMPBuff.IsAliveAllTime = true;
							addRateMPBuff.aliveTime = 1f;
						}
					}
					else
					{
						addRateMPBuff.IsAliveAllTime = true;
						addRateMPBuff.aliveTime = 1f;
					}
					return addRateMPBuff;
				}
				case BattleBuffType.内劲产生速度:
				{
					if (count <= 1)
					{
						break;
					}
					AddRateOtherMPBuff addRateOtherMPBuff = CreateBattleBuff<AddRateOtherMPBuff>();
					addRateOtherMPBuff.strValue = listStr[1];
					if (count > 2)
					{
						float num2 = listStr[2].ToFloat();
						addRateOtherMPBuff.IsAliveAllTime = false;
						addRateOtherMPBuff.aliveTime = num2;
						if (Mathf.Abs(num2) < float.Epsilon)
						{
							addRateOtherMPBuff.IsAliveAllTime = true;
							addRateOtherMPBuff.aliveTime = 1f;
						}
					}
					else
					{
						addRateOtherMPBuff.IsAliveAllTime = true;
						addRateOtherMPBuff.aliveTime = 1f;
					}
					return addRateOtherMPBuff;
				}
				case BattleBuffType.释放技能增加buff:
					if (count > 2)
					{
						AddBuffOnSkill addBuffOnSkill = CreateBattleBuff<AddBuffOnSkill>();
						addBuffOnSkill.IsAliveAllTime = true;
						addBuffOnSkill.skillId = listStr[1];
						List<string> list = new List<string>(count - 2);
						for (int i = 2; i < count; i++)
						{
							list.Add(listStr[i]);
						}
						addBuffOnSkill.SetListStrAddBuff(list);
						return addBuffOnSkill;
					}
					break;
				case BattleBuffType.攻击增加buff:
					if (count > 2)
					{
						AddBuffOnAttack addBuffOnAttack = CreateBattleBuff<AddBuffOnAttack>();
						addBuffOnAttack.IsAliveAllTime = true;
						addBuffOnAttack.skillId = listStr[1];
						List<string> list3 = new List<string>(count - 2);
						for (int k = 2; k < count; k++)
						{
							list3.Add(listStr[k]);
						}
						addBuffOnAttack.SetListStrAddBuff(list3);
						return addBuffOnAttack;
					}
					break;
				case BattleBuffType.技能真气消耗:
				{
					if (count <= 2)
					{
						break;
					}
					if (hero != null)
					{
						List<SkillCostBuff> buffs = hero.GetBuffs<SkillCostBuff>();
						if (buffs != null)
						{
							foreach (SkillCostBuff item in buffs)
							{
								if (item.skillId.Equals(listStr[1]))
								{
									item.cost += listStr[2].ToInt();
									return null;
								}
							}
						}
					}
					SkillCostBuff skillCostBuff = CreateBattleBuff<SkillCostBuff>();
					skillCostBuff.IsAliveAllTime = true;
					skillCostBuff.skillId = listStr[1];
					skillCostBuff.cost = listStr[2].ToInt();
					return skillCostBuff;
				}
				case BattleBuffType.技能结束血量斩杀:
					if (count > 4)
					{
						AddKillActionOnHPLessBuff addKillActionOnHPLessBuff = CreateBattleBuff<AddKillActionOnHPLessBuff>();
						addKillActionOnHPLessBuff.skillId = listStr[1];
						addKillActionOnHPLessBuff.hpStr = listStr[2];
						addKillActionOnHPLessBuff.rateStr = listStr[3];
						addKillActionOnHPLessBuff.nextSkillId = listStr[4];
						return addKillActionOnHPLessBuff;
					}
					break;
				case BattleBuffType.被敌人闪避增加斩杀几率:
					if (count > 3)
					{
						ShanBiAddRateKillActionBuff shanBiAddRateKillActionBuff = CreateBattleBuff<ShanBiAddRateKillActionBuff>();
						shanBiAddRateKillActionBuff.skillId = listStr[1];
						shanBiAddRateKillActionBuff.rateStr = listStr[2];
						shanBiAddRateKillActionBuff.maxAddCount = listStr[3].ToInt();
						return shanBiAddRateKillActionBuff;
					}
					break;
				case BattleBuffType.招式无消耗:
				{
					NoCostBuff noCostBuff = CreateBattleBuff<NoCostBuff>();
					if (count > 1)
					{
						float aliveTime7 = listStr[1].ToFloat();
						noCostBuff.aliveTime = aliveTime7;
						noCostBuff.IsAliveAllTime = false;
					}
					else
					{
						noCostBuff.IsAliveAllTime = true;
					}
					return noCostBuff;
				}
				case BattleBuffType.招式无冷却:
				{
					NoCDBuff noCDBuff = CreateBattleBuff<NoCDBuff>();
					if (count > 1)
					{
						float aliveTime5 = listStr[1].ToFloat();
						noCDBuff.aliveTime = aliveTime5;
						noCDBuff.IsAliveAllTime = false;
					}
					else
					{
						noCDBuff.IsAliveAllTime = true;
					}
					return noCDBuff;
				}
				case BattleBuffType.霸体:
				{
					BaTiBuff baTiBuff = CreateBattleBuff<BaTiBuff>();
					if (count > 1)
					{
						float aliveTime4 = listStr[1].ToFloat();
						baTiBuff.aliveTime = aliveTime4;
						baTiBuff.IsAliveAllTime = false;
					}
					else
					{
						baTiBuff.IsAliveAllTime = true;
					}
					return baTiBuff;
				}
				case BattleBuffType.护佑:
				{
					HuYouBuff huYouBuff = CreateBattleBuff<HuYouBuff>();
					huYouBuff.IsAliveAllTime = true;
					return huYouBuff;
				}
				case BattleBuffType.伤害保护:
					if (count > 2)
					{
						KeepSafeBuff keepSafeBuff = CreateBattleBuff<KeepSafeBuff>();
						keepSafeBuff.attackTime = listStr[1].ToFloat();
						keepSafeBuff.hpRate = listStr[2].ToFloat();
						return keepSafeBuff;
					}
					break;
				case BattleBuffType.受击动画保护:
					if (count > 2)
					{
						KeepSafePlayHurtAnimationCountBuff keepSafePlayHurtAnimationCountBuff = CreateBattleBuff<KeepSafePlayHurtAnimationCountBuff>();
						keepSafePlayHurtAnimationCountBuff.attackTime = listStr[1].ToFloat();
						keepSafePlayHurtAnimationCountBuff.hurtCount = listStr[2].ToInt();
						return keepSafePlayHurtAnimationCountBuff;
					}
					break;
				case BattleBuffType.增加B招移动距离:
					if (count > 1)
					{
						AddAttackSpeedBZhaoBuff addAttackSpeedBZhaoBuff = CreateBattleBuff<AddAttackSpeedBZhaoBuff>();
						addAttackSpeedBZhaoBuff.rate = listStr[1].ToFloat();
						if (count > 2)
						{
							float aliveTime = listStr[2].ToFloat();
							addAttackSpeedBZhaoBuff.aliveTime = aliveTime;
							addAttackSpeedBZhaoBuff.IsAliveAllTime = false;
						}
						else
						{
							addAttackSpeedBZhaoBuff.aliveTime = 1f;
							addAttackSpeedBZhaoBuff.IsAliveAllTime = true;
						}
						return addAttackSpeedBZhaoBuff;
					}
					break;
				case BattleBuffType.储能伤害:
					if (count > 3)
					{
						SaveAttackValueBuff saveAttackValueBuff = CreateBattleBuff<SaveAttackValueBuff>();
						saveAttackValueBuff.skillId = listStr[1];
						saveAttackValueBuff.useSkillId = listStr[2];
						saveAttackValueBuff.maxAtkStr = listStr[3];
						return saveAttackValueBuff;
					}
					break;
				}
			}
		}
		return null;
	}

	public static BattleBuffBase CreateBuffBossByStringList(string str, ESkeletonAnimation hero, string conditions, BattleData battleData)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		return CreateBuffBossByStringList(str.ToStringList(), hero, conditions, battleData);
	}

	public static BattleBuffBase CreateBuffBossByStringList(List<string> listStr, ESkeletonAnimation hero, string conditions, BattleData battleData)
	{
		if (listStr == null || listStr.Count < 3)
		{
			return null;
		}
		int.TryParse(listStr[0], out var result);
		float.TryParse(listStr[1], out var _);
		float.TryParse(listStr[2], out var result3);
		List<string> list = conditions.ToStringList();
		float result4 = 0f;
		int result5 = 1;
		if (list.Count >= 3)
		{
			float.TryParse(list[1], out result4);
			int.TryParse(list[2], out result5);
		}
		switch (result)
		{
		case 0:
			return null;
		case 1:
		{
			BossLookBuff bossLookBuff = CreateBattleBuff<BossLookBuff>();
			if (result3 != 0f)
			{
				float aliveTime = listStr[2].ToFloat();
				bossLookBuff.aliveTime = aliveTime;
				bossLookBuff.IsAliveAllTime = false;
			}
			else
			{
				bossLookBuff.IsAliveAllTime = true;
			}
			return bossLookBuff;
		}
		case 2:
		{
			BossAddBuff bossAddBuff15 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff15.bossBuffType = (BossBuffType)result;
			bossAddBuff15.bloodShowBuffer = result4;
			bossAddBuff15.chuFaTimes = result5;
			bossAddBuff15.myShowName = "霸";
			if (result3 != 0f)
			{
				float aliveMyTime15 = listStr[2].ToFloat();
				bossAddBuff15.aliveMyTime = aliveMyTime15;
			}
			bossAddBuff15.IsAliveAllTime = true;
			return bossAddBuff15;
		}
		case 3:
		{
			BossAddBuff bossAddBuff12 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff12.bossBuffType = (BossBuffType)result;
			bossAddBuff12.bloodShowBuffer = result4;
			bossAddBuff12.chuFaTimes = result5;
			bossAddBuff12.myShowName = "敌";
			if (result3 != 0f)
			{
				float aliveMyTime12 = listStr[2].ToFloat();
				bossAddBuff12.aliveMyTime = aliveMyTime12;
			}
			bossAddBuff12.IsAliveAllTime = true;
			return bossAddBuff12;
		}
		case 4:
		{
			BossAddBuff bossAddBuff6 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff6.bossBuffType = (BossBuffType)result;
			bossAddBuff6.bloodShowBuffer = result4;
			bossAddBuff6.chuFaTimes = result5;
			bossAddBuff6.value = (int)((float)battleData.气血值 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime6 = listStr[2].ToFloat();
				bossAddBuff6.aliveMyTime = aliveMyTime6;
			}
			bossAddBuff6.IsAliveAllTime = true;
			return bossAddBuff6;
		}
		case 5:
		{
			BossAddBuff bossAddBuff4 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff4.bossBuffType = (BossBuffType)result;
			bossAddBuff4.bloodShowBuffer = result4;
			bossAddBuff4.chuFaTimes = result5;
			bossAddBuff4.value = (int)((float)battleData.真气 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime4 = listStr[2].ToFloat();
				bossAddBuff4.aliveMyTime = aliveMyTime4;
			}
			bossAddBuff4.IsAliveAllTime = true;
			return bossAddBuff4;
		}
		case 6:
		{
			BossAddBuff bossAddBuff13 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff13.bossBuffType = (BossBuffType)result;
			bossAddBuff13.bloodShowBuffer = result4;
			bossAddBuff13.chuFaTimes = result5;
			bossAddBuff13.value = (int)((float)battleData.闪避 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime13 = listStr[2].ToFloat();
				bossAddBuff13.aliveMyTime = aliveMyTime13;
			}
			bossAddBuff13.IsAliveAllTime = true;
			return bossAddBuff13;
		}
		case 7:
		{
			BossAddBuff bossAddBuff10 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff10.bossBuffType = (BossBuffType)result;
			bossAddBuff10.bloodShowBuffer = result4;
			bossAddBuff10.chuFaTimes = result5;
			bossAddBuff10.value = (int)((float)battleData.外功攻击 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime10 = listStr[2].ToFloat();
				bossAddBuff10.aliveMyTime = aliveMyTime10;
			}
			bossAddBuff10.IsAliveAllTime = true;
			return bossAddBuff10;
		}
		case 8:
		{
			BossAddBuff bossAddBuff18 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff18.bossBuffType = (BossBuffType)result;
			bossAddBuff18.bloodShowBuffer = result4;
			bossAddBuff18.chuFaTimes = result5;
			bossAddBuff18.value = (int)((float)battleData.气血恢复 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime18 = listStr[2].ToFloat();
				bossAddBuff18.aliveMyTime = aliveMyTime18;
			}
			bossAddBuff18.IsAliveAllTime = true;
			return bossAddBuff18;
		}
		case 10:
		{
			BossAddBuff bossAddBuff16 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff16.bossBuffType = (BossBuffType)result;
			bossAddBuff16.bloodShowBuffer = result4;
			bossAddBuff16.chuFaTimes = result5;
			bossAddBuff16.value = (int)((float)battleData.命中 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime16 = listStr[2].ToFloat();
				bossAddBuff16.aliveMyTime = aliveMyTime16;
			}
			bossAddBuff16.IsAliveAllTime = true;
			return bossAddBuff16;
		}
		case 11:
		{
			BossAddBuff bossAddBuff9 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff9.bossBuffType = (BossBuffType)result;
			bossAddBuff9.bloodShowBuffer = result4;
			bossAddBuff9.chuFaTimes = result5;
			bossAddBuff9.value = (int)((float)battleData.闪避 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime9 = listStr[2].ToFloat();
				bossAddBuff9.aliveMyTime = aliveMyTime9;
			}
			bossAddBuff9.IsAliveAllTime = true;
			return bossAddBuff9;
		}
		case 12:
		{
			BossAddBuff bossAddBuff7 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff7.bossBuffType = (BossBuffType)result;
			bossAddBuff7.bloodShowBuffer = result4;
			bossAddBuff7.chuFaTimes = result5;
			bossAddBuff7.value = (int)((float)battleData.移动速度 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime7 = listStr[2].ToFloat();
				bossAddBuff7.aliveMyTime = aliveMyTime7;
			}
			bossAddBuff7.IsAliveAllTime = true;
			return bossAddBuff7;
		}
		case 18:
		{
			BossAddBuff bossAddBuff2 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff2.bossBuffType = (BossBuffType)result;
			bossAddBuff2.bloodShowBuffer = result4;
			bossAddBuff2.chuFaTimes = result5;
			bossAddBuff2.value = (int)((float)battleData.武力 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime2 = listStr[2].ToFloat();
				bossAddBuff2.aliveMyTime = aliveMyTime2;
			}
			bossAddBuff2.IsAliveAllTime = true;
			return bossAddBuff2;
		}
		case 19:
		{
			BossAddBuff bossAddBuff17 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff17.bossBuffType = (BossBuffType)result;
			bossAddBuff17.bloodShowBuffer = result4;
			bossAddBuff17.chuFaTimes = result5;
			bossAddBuff17.value = (int)((float)battleData.筋骨 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime17 = listStr[2].ToFloat();
				bossAddBuff17.aliveMyTime = aliveMyTime17;
			}
			bossAddBuff17.IsAliveAllTime = true;
			return bossAddBuff17;
		}
		case 20:
		{
			BossAddBuff bossAddBuff14 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff14.bossBuffType = (BossBuffType)result;
			bossAddBuff14.bloodShowBuffer = result4;
			bossAddBuff14.chuFaTimes = result5;
			bossAddBuff14.value = (int)((float)battleData.身法 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime14 = listStr[2].ToFloat();
				bossAddBuff14.aliveMyTime = aliveMyTime14;
			}
			bossAddBuff14.IsAliveAllTime = true;
			return bossAddBuff14;
		}
		case 21:
		{
			BossAddBuff bossAddBuff11 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff11.bossBuffType = (BossBuffType)result;
			bossAddBuff11.bloodShowBuffer = result4;
			bossAddBuff11.chuFaTimes = result5;
			bossAddBuff11.value = (int)((float)battleData.内息 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime11 = listStr[2].ToFloat();
				bossAddBuff11.aliveMyTime = aliveMyTime11;
			}
			bossAddBuff11.IsAliveAllTime = true;
			return bossAddBuff11;
		}
		case 22:
		{
			BossAddBuff bossAddBuff8 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff8.bossBuffType = (BossBuffType)result;
			bossAddBuff8.bloodShowBuffer = result4;
			bossAddBuff8.chuFaTimes = result5;
			bossAddBuff8.value = (int)((float)battleData.悟性 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime8 = listStr[2].ToFloat();
				bossAddBuff8.aliveMyTime = aliveMyTime8;
			}
			bossAddBuff8.IsAliveAllTime = true;
			return bossAddBuff8;
		}
		case 23:
		{
			BossAddBuff bossAddBuff5 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff5.bossBuffType = (BossBuffType)result;
			bossAddBuff5.bloodShowBuffer = result4;
			bossAddBuff5.chuFaTimes = result5;
			bossAddBuff5.value = (int)((float)battleData.体力恢复 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime5 = listStr[2].ToFloat();
				bossAddBuff5.aliveMyTime = aliveMyTime5;
			}
			bossAddBuff5.IsAliveAllTime = true;
			return bossAddBuff5;
		}
		case 24:
		{
			BossAddBuff bossAddBuff3 = CreateBattleBuff<BossAddBuff>();
			bossAddBuff3.bossBuffType = (BossBuffType)result;
			bossAddBuff3.bloodShowBuffer = result4;
			bossAddBuff3.chuFaTimes = result5;
			bossAddBuff3.value = (int)((float)battleData.体力上限 * (listStr[1].ToFloat() - 1f));
			if (result3 != 0f)
			{
				float aliveMyTime3 = listStr[2].ToFloat();
				bossAddBuff3.aliveMyTime = aliveMyTime3;
			}
			bossAddBuff3.IsAliveAllTime = true;
			return bossAddBuff3;
		}
		case 9:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		{
			BossAddBuff bossAddBuff = CreateBattleBuff<BossAddBuff>();
			bossAddBuff.bossBuffType = (BossBuffType)result;
			bossAddBuff.bloodShowBuffer = result4;
			bossAddBuff.chuFaTimes = result5;
			bossAddBuff.value_f = listStr[1].ToFloat();
			if (result3 != 0f)
			{
				float aliveMyTime = listStr[2].ToFloat();
				bossAddBuff.aliveMyTime = aliveMyTime;
			}
			bossAddBuff.IsAliveAllTime = true;
			return bossAddBuff;
		}
		default:
			return null;
		}
	}
}
