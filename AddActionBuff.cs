using System.Collections.Generic;
using ActionFrame.Runtime;
using UnityEngine;

public class AddActionBuff : BattleBuffBase
{
	public TypeAddActionBuff typeAddActionBuff;

	public string rateStr;

	public string stateName;

	public string nextStateName;

	public AddActionBuff()
	{
		ResetBuff();
		showName = null;
	}

	public string GetAddActionStateName(ESkeletonAnimation hero)
	{
		if (hero == null)
		{
			return null;
		}
		if (hero.currentAttackStateName == null || hero.currentAttackStateName != stateName)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(rateStr))
		{
			switch (typeAddActionBuff)
			{
			case TypeAddActionBuff.None:
			{
				List<NanMiBuff> buffs = hero.GetBuffs<NanMiBuff>();
				if (buffs != null)
				{
					foreach (NanMiBuff item in buffs)
					{
						if (item.stateName == hero.currentAttackStateName)
						{
							return nextStateName;
						}
					}
				}
				if ((int)hero.battleDataBehaviour.battleData.GetValueFloat(rateStr) - 1 < Random.Range(0, 100))
				{
					return null;
				}
				break;
			}
			case TypeAddActionBuff.血量低于比例:
			{
				float valueFloat = hero.battleDataBehaviour.battleData.GetValueFloat(rateStr);
				if (hero.battleDataBehaviour.GetHpRate() * 100f > valueFloat)
				{
					return null;
				}
				break;
			}
			}
		}
		return nextStateName;
	}
}
