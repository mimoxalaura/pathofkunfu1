using System;
using System.Collections.Generic;
using UnityEngine;

public class WuxueItemData
{
	private WuxueItemActiveType _ActiveType;

	private Dictionary<PartnerBattleAttributeType, string> dicAttributeEffect;

	private string skillHurt;

	private bool hasInitSkillEffect;

	private int backCD;

	private int forwardCD;

	private List<string> arrayOnHurt;

	private List<string> arrayOnSkill;

	private List<string> OnAfterBeGeDang;

	private int costValue = -1;

	private List<int> timeCooldown;

	public int id { get; set; }

	public string ID { get; set; }

	public string name { get; set; }

	public string ActiveType { get; set; }

	public string type { get; set; }

	public int attribute { get; set; }

	public int parentId { get; set; }

	public string effect { get; set; }

	public bool Whirlwind { get; set; }

	public string cost { get; set; }

	public string cooldown { get; set; }

	public string tips { get; set; }

	public string line { get; set; }

	public string text { get; set; }

	public string textParams { get; set; }

	public string icon { get; set; }

	public string image { get; set; }

	public string jineng { get; set; }

	public WuxueItemActiveType GetWuxueItemActiveType()
	{
		if (_ActiveType == WuxueItemActiveType.Null && !Enum.TryParse<WuxueItemActiveType>(type, out _ActiveType))
		{
			_ActiveType = WuxueItemActiveType.未知;
		}
		return _ActiveType;
	}

	public bool IsActiveType()
	{
		if (GetWuxueItemActiveType() == WuxueItemActiveType.主动)
		{
			return true;
		}
		return false;
	}

	public bool HasCD()
	{
		InitSkillEffect();
		if (backCD == 0)
		{
			return forwardCD != 0;
		}
		return true;
	}

	public (int forwardCD, int backCD) GetEffectCD()
	{
		return (forwardCD: forwardCD, backCD: backCD);
	}

	public string GetSkillHurt()
	{
		InitSkillEffect();
		return skillHurt;
	}

	public List<string> GetOnHurt()
	{
		InitSkillEffect();
		return arrayOnHurt;
	}

	public List<string> GetOnSkill()
	{
		InitSkillEffect();
		if (id == 10200102)
		{
			Debug.LogErrorFormat("GetOnSkill {0} {1} {2}", name, id, effect);
		}
		return arrayOnSkill;
	}

	private void InitSkillEffect()
	{
		if (hasInitSkillEffect)
		{
			return;
		}
		hasInitSkillEffect = true;
		effect = effect.ReplaceChineseStr();
		effect = effect.Replace('（', '(').Replace('）', ')');
		string[] array = effect.ToStringArray(';');
		string[] array2 = null;
		if (array.Length == 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			array2 = array[i].ToStringArray('|');
			if (array2 == null || array2.Length == 0)
			{
				continue;
			}
			if (array2.Length == 2)
			{
				if (IsActiveType())
				{
					if (array2[0].Equals("hurt", StringComparison.CurrentCultureIgnoreCase))
					{
						skillHurt = array2[1];
						continue;
					}
				}
				else
				{
					if (array2[0].Equals("hurt", StringComparison.CurrentCultureIgnoreCase))
					{
						skillHurt = array2[1];
						continue;
					}
					PartnerBattleAttributeType partnerBattleAttributeTypeByText = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(array2[0]);
					if (partnerBattleAttributeTypeByText != PartnerBattleAttributeType.未知)
					{
						if (dicAttributeEffect == null)
						{
							dicAttributeEffect = new Dictionary<PartnerBattleAttributeType, string>();
						}
						dicAttributeEffect.Add(partnerBattleAttributeTypeByText, array2[1]);
						continue;
					}
					if (array2[0].Equals("backCD", StringComparison.CurrentCultureIgnoreCase))
					{
						backCD = array2[1].ToInt();
						continue;
					}
					if (array2[0].Equals("forwardCD", StringComparison.CurrentCultureIgnoreCase))
					{
						forwardCD = array2[1].ToInt();
						continue;
					}
				}
			}
			if (array2[0].Equals("onHurt", StringComparison.CurrentCultureIgnoreCase))
			{
				if (arrayOnHurt == null)
				{
					arrayOnHurt = new List<string>();
					arrayOnHurt.AddRange(array2);
					arrayOnHurt.Add(name);
				}
			}
			else if (array2[0].Equals("onSkill", StringComparison.CurrentCultureIgnoreCase))
			{
				Debug.LogErrorFormat("onSkill {0} {1} {2}", name, id, effect);
				if (arrayOnSkill == null)
				{
					arrayOnSkill = new List<string>();
					arrayOnSkill.AddRange(array2);
					arrayOnSkill.Add(name);
				}
			}
		}
	}

	public Dictionary<PartnerBattleAttributeType, string> GetDictionaryBattleAttributeEffect()
	{
		InitSkillEffect();
		return dicAttributeEffect;
	}

	public int GetCost()
	{
		if (costValue == -1)
		{
			cost = cost.ReplaceChineseStr().Replace("mp,", string.Empty);
			costValue = cost.ToInt();
		}
		return costValue;
	}

	public List<int> GetTimeCooldown()
	{
		if (timeCooldown == null)
		{
			if (string.IsNullOrEmpty(cooldown) || cooldown.Equals("0"))
			{
				timeCooldown = new List<int>(2) { 0, 0 };
			}
			else
			{
				timeCooldown = new List<int>(2) { 0, 0 };
				string[] array = cooldown.ReplaceChineseStr().ToStringArray(';');
				string[] array2 = null;
				for (int i = 0; i < array.Length; i++)
				{
					array2 = array[i].ToStringArray();
					if (array2 != null && array2.Length > 1)
					{
						if (array2[0].Equals("F", StringComparison.CurrentCultureIgnoreCase))
						{
							timeCooldown[0] = array2[1].ToInt();
						}
						else if (array2[0].Equals("B", StringComparison.CurrentCultureIgnoreCase))
						{
							timeCooldown[1] = array2[1].ToInt();
						}
					}
				}
			}
		}
		return timeCooldown;
	}
}
