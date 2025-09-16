using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GProject.Data;
using UnityEngine;

public class BuffComponent
{
	public BuffData buffData;

	public int level;

	public int round;

	public RoundType roundType;

	public int levelAddRound;

	private string levelStr;

	private static string StrOnRoundEnd = "OnRoundEnd";

	private static string StrOnBattleRoundEnd = "OnBattleRoundEnd";

	private static string StrHurt = "hurt";

	private static string StrLevel = "level";

	private static string StrHP = "hp";

	private static string StrTargetHP = "targetHP";

	private PartnerBattleAttributeType partnerBattleAttributeType;

	private int tempNum;

	public void OnRegisterEvent()
	{
		if (roundType != RoundType.round)
		{
			_ = 1;
		}
	}

	public void OnDeleteEvent()
	{
	}

	public void OnExit()
	{
		buffData = null;
		levelStr = null;
	}

	public void InitData(BuffData _buffData, int _level)
	{
		buffData = _buffData;
		level = _level;
		levelStr = level.ToString();
		string roundStr = buffData.RoundStr;
		if (roundStr != null)
		{
			levelAddRound = roundStr.ReplaceTrueStr(StrLevel, levelStr).ComputeInt();
		}
		else
		{
			levelAddRound = 1;
		}
		Debug.LogError($"levelAddRound:{levelAddRound}");
		round = levelAddRound;
		roundType = buffData.RoundType;
	}

	public bool IsBuff(BuffData _buffData, int _level)
	{
		if (buffData == _buffData)
		{
			return level == _level;
		}
		return false;
	}

	public void AddBuff()
	{
		round += levelAddRound;
	}

	public int GetHurtOnRoundEnd(Monster role)
	{
		int num = 0;
		if (buffData != null && roundType == RoundType.round)
		{
			List<string[]> listEffectArray = buffData.ListEffectArray;
			if (listEffectArray != null)
			{
				string[] array = null;
				for (int i = 0; i < listEffectArray.Count; i++)
				{
					array = listEffectArray[i];
					if (array.Length > 2 && array[0].Equals(StrOnRoundEnd, StringComparison.CurrentCultureIgnoreCase) && array[1].Equals(StrHurt, StringComparison.CurrentCultureIgnoreCase))
					{
						num += (int)ComputeValue(array[2], role, null);
					}
				}
			}
		}
		return num;
	}

	public int GetHurtOnBattleRoundEnd(Monster role)
	{
		int num = 0;
		if (buffData != null && roundType == RoundType.battleRound)
		{
			List<string[]> listEffectArray = buffData.ListEffectArray;
			if (listEffectArray != null)
			{
				string[] array = null;
				for (int i = 0; i < listEffectArray.Count; i++)
				{
					array = listEffectArray[i];
					if (array.Length > 2 && array[0].Equals(StrOnBattleRoundEnd, StringComparison.CurrentCultureIgnoreCase) && array[1].Equals(StrHurt, StringComparison.CurrentCultureIgnoreCase))
					{
						num += (int)ComputeValue(array[2], role, null);
					}
				}
			}
		}
		return num;
	}

	public bool IsBattleRound()
	{
		return roundType == RoundType.battleRound;
	}

	public bool IsActionRound()
	{
		return roundType == RoundType.round;
	}

	public bool OnRoundEnd()
	{
		if (roundType == RoundType.round)
		{
			round--;
			Debug.LogError($"OnRoundEnd:{round}");
			_ = round;
			_ = 0;
		}
		return round > 0;
	}

	public bool OnBattleRoundEnd()
	{
		if (roundType == RoundType.battleRound)
		{
			Debug.LogError($"OnBattleRoundEnd round:{round}");
			round--;
			_ = round;
			_ = 0;
		}
		return round > 0;
	}

	private float ComputeValue(string tempStr, Monster monster, Monster target)
	{
		if (string.IsNullOrEmpty(tempStr))
		{
			return 0f;
		}
		tempStr = tempStr.ReplaceTrueStr(StrLevel, levelStr);
		tempStr = tempStr.ReplaceTrueStr(StrHP, monster.hp.ToString());
		if (target != null)
		{
			tempStr = tempStr.ReplaceTrueStr(StrTargetHP, monster.hp.ToString());
		}
		if (target != null)
		{
			MatchCollection matchCollection = tempStr.RegexMatchs("(?<![a-zA-Z])target[a-zA-Z]+");
			if (matchCollection != null)
			{
				for (int i = 0; i < matchCollection.Count; i++)
				{
					partnerBattleAttributeType = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(matchCollection[i].Value.Substring(6));
					if (partnerBattleAttributeType != PartnerBattleAttributeType.未知)
					{
						tempNum = target.data.GetBattleAttributeType(partnerBattleAttributeType);
						tempStr = tempStr.ReplaceTrueStr(matchCollection[i].Value, tempNum.ToString());
					}
				}
			}
		}
		if (monster != null)
		{
			MatchCollection matchCollection2 = tempStr.RegexMatchsZiMu();
			if (matchCollection2 != null)
			{
				for (int j = 0; j < matchCollection2.Count; j++)
				{
					partnerBattleAttributeType = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(matchCollection2[j].Value);
					if (partnerBattleAttributeType != PartnerBattleAttributeType.未知)
					{
						tempNum = monster.data.GetBattleAttributeType(partnerBattleAttributeType);
						tempStr = tempStr.ReplaceTrueStr(matchCollection2[j].Value, tempNum.ToString());
					}
				}
			}
		}
		return tempStr.ComputeFloat();
	}
}
