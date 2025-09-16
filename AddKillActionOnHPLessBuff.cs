using System.Collections.Generic;
using ActionFrame.Runtime;
using GProject.Data;
using UnityEngine;

public class AddKillActionOnHPLessBuff : BattleBuffBase
{
	public string skillId;

	public string nextSkillId;

	public string hpStr;

	public string rateStr;

	public AddKillActionOnHPLessBuff()
	{
		ResetBuff();
		showName = "斩";
		IsAliveAllTime = true;
	}

	public string GetAddActionStateName(ESkeletonAnimation hero)
	{
		if (hero == null)
		{
			return null;
		}
		if (hero.currentAttackStateName == null)
		{
			return null;
		}
		BattleSkillData battleSkillDataByStateName = Singleton<GDataManager>.Instance.GetBattleSkillDataByStateName(hero.currentAttackStateName);
		if (battleSkillDataByStateName == null || !skillId.Equals(battleSkillDataByStateName.name))
		{
			return null;
		}
		if (!string.IsNullOrEmpty(hpStr))
		{
			if (hero.monsterLatest == null || hero.monsterLatest.battleDataBehaviour == null)
			{
				return null;
			}
			if (hero.monsterLatest.battleDataBehaviour.HP >= (int)hero.battleDataBehaviour.battleData.GetValueFloat(hpStr))
			{
				return null;
			}
		}
		if (!string.IsNullOrEmpty(rateStr))
		{
			float num = hero.battleDataBehaviour.battleData.GetValueFloat(rateStr) * 0.01f;
			List<ShanBiAddRateKillActionBuff> buffs = hero.GetBuffs<ShanBiAddRateKillActionBuff>();
			if (buffs != null)
			{
				foreach (ShanBiAddRateKillActionBuff item in buffs)
				{
					if (item.skillId != null && item.skillId.Equals(nextSkillId))
					{
						num += item.totalAddRate;
					}
				}
			}
			if (num < Random.Range(0f, 1f))
			{
				return null;
			}
		}
		return Singleton<GDataManager>.Instance.GetBattleSkillDataByName(nextSkillId)?.stateName;
	}
}
