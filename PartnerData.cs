using System;
using System.Collections.Generic;
using MiniExcelLibs.Attributes;
using UnityEngine;

public class PartnerData
{
	[ExcelIgnore(true)]
	public string _attributeValue;

	[ExcelIgnore(true)]
	public Dictionary<PartnerAttributeType, int> dicAttribute;

	public int id { get; set; }

	public string name { get; set; }

	public int level { get; set; }

	public string des { get; set; }

	public string imageName { get; set; }

	public int age { get; set; }

	public int gender { get; set; }

	[ExcelColumnWidth(30.0)]
	public string attributeValue
	{
		get
		{
			return _attributeValue;
		}
		set
		{
			_attributeValue = value.Trim();
		}
	}

	[ExcelIgnore(true)]
	public Dictionary<PartnerAttributeType, int> DicAttribute
	{
		get
		{
			if (dicAttribute == null)
			{
				SetDicAttribute();
			}
			return dicAttribute;
		}
		set
		{
			dicAttribute = value;
			_attributeValue = string.Empty;
			foreach (KeyValuePair<PartnerAttributeType, int> item in dicAttribute)
			{
				_attributeValue += $"{(int)item.Key}:{item.Value};";
			}
		}
	}

	public string itemDatas { get; set; }

	public string itemLevels { get; set; }

	public string otherData { get; set; }

	public void SetDicAttribute()
	{
		if (dicAttribute == null)
		{
			dicAttribute = new Dictionary<PartnerAttributeType, int>();
		}
		else
		{
			dicAttribute.Clear();
		}
		if (!string.IsNullOrEmpty(attributeValue))
		{
			string[] array = attributeValue.Split(';', StringSplitOptions.RemoveEmptyEntries);
			List<int> list = null;
			for (int i = 0; i < array.Length; i++)
			{
				list = array[i].ToIntList(':');
				if (list.Count >= 2)
				{
					dicAttribute[(PartnerAttributeType)list[0]] = list[1];
				}
			}
			return;
		}
		foreach (PartnerAttributeType value in Enum.GetValues(typeof(PartnerAttributeType)))
		{
			dicAttribute[value] = 0;
		}
	}

	public string GetAddAttribute(Dictionary<PartnerAttributeType, int> dic)
	{
		string text = string.Empty;
		foreach (KeyValuePair<PartnerAttributeType, int> item in dic)
		{
			text += $"{(int)item.Key}:{item.Value};";
		}
		return text;
	}

	public void SetAddAttribute(string addAttribute)
	{
		SetDicAttribute();
		if (string.IsNullOrEmpty(addAttribute))
		{
			return;
		}
		string[] array = addAttribute.Split(';', StringSplitOptions.RemoveEmptyEntries);
		List<int> list = null;
		for (int i = 0; i < array.Length; i++)
		{
			list = array[i].ToIntList(':');
			if (list.Count > 0)
			{
				dicAttribute[(PartnerAttributeType)list[0]] = dicAttribute[(PartnerAttributeType)list[0]] + list[1];
			}
		}
	}

	public void SetAddAttribute(Dictionary<PartnerAttributeType, int> dic)
	{
		SetDicAttribute();
		foreach (KeyValuePair<PartnerAttributeType, int> item in dic)
		{
			dicAttribute[item.Key] = dicAttribute[item.Key] + item.Value;
		}
	}

	public int GetPartnerAttribute(PartnerAttributeType attribute)
	{
		int value = 0;
		DicAttribute.TryGetValue(attribute, out value);
		return value;
	}

	public int GetPartnerBattleAttributeType(PartnerBattleAttributeType attribute)
	{
		return attribute switch
		{
			PartnerBattleAttributeType.最小攻击力 => (int)((float)GetPartnerAttribute(PartnerAttributeType.武力) * 3.5f), 
			PartnerBattleAttributeType.最大攻击力 => GetPartnerAttribute(PartnerAttributeType.武力) * 5, 
			PartnerBattleAttributeType.防御 => GetPartnerAttribute(PartnerAttributeType.筋骨) * 3, 
			PartnerBattleAttributeType.气血 => GetPartnerAttribute(PartnerAttributeType.筋骨) * 10, 
			PartnerBattleAttributeType.内力 => GetPartnerAttribute(PartnerAttributeType.内息) * 6, 
			PartnerBattleAttributeType.命中 => GetPartnerAttribute(PartnerAttributeType.身法) * 4, 
			PartnerBattleAttributeType.闪避 => GetPartnerAttribute(PartnerAttributeType.身法), 
			PartnerBattleAttributeType.格挡 => GetPartnerAttribute(PartnerAttributeType.身法) * 2, 
			PartnerBattleAttributeType.气血回复 => GetPartnerAttribute(PartnerAttributeType.内息) * 2, 
			PartnerBattleAttributeType.调息 => (int)((float)GetPartnerAttribute(PartnerAttributeType.内息) * 1.5f), 
			PartnerBattleAttributeType.破甲 => (int)((float)GetPartnerAttribute(PartnerAttributeType.身法) * 0.1f), 
			PartnerBattleAttributeType.出手次序 => GetPartnerAttribute(PartnerAttributeType.身法), 
			PartnerBattleAttributeType.暴击 => (int)((float)GetPartnerAttribute(PartnerAttributeType.武力) * 0.2f), 
			PartnerBattleAttributeType.暴伤 => (int)((float)GetPartnerAttribute(PartnerAttributeType.武力) * 0.2f), 
			PartnerBattleAttributeType.免暴率 => GetPartnerAttribute(PartnerAttributeType.筋骨), 
			PartnerBattleAttributeType.护体 => GetPartnerAttribute(PartnerAttributeType.内息) * 4, 
			_ => 0, 
		};
	}

	public bool CanShanBi(PartnerData other)
	{
		int partnerBattleAttributeType = other.GetPartnerBattleAttributeType(PartnerBattleAttributeType.命中);
		int partnerBattleAttributeType2 = GetPartnerBattleAttributeType(PartnerBattleAttributeType.闪避);
		float num = (float)partnerBattleAttributeType2 * 1f / (float)(partnerBattleAttributeType2 + partnerBattleAttributeType);
		float num2 = UnityEngine.Random.Range(0f, 1f);
		Debug.LogError($"闪避：{partnerBattleAttributeType2} 攻方命中:{partnerBattleAttributeType} 闪避率:{num} 随机值:{num2} ");
		return num >= num2;
	}

	public bool CanBaoJi(PartnerData other)
	{
		int partnerBattleAttributeType = GetPartnerBattleAttributeType(PartnerBattleAttributeType.暴击);
		int partnerBattleAttributeType2 = other.GetPartnerBattleAttributeType(PartnerBattleAttributeType.防御);
		float num = (float)partnerBattleAttributeType2 * 1f / (float)(partnerBattleAttributeType2 + partnerBattleAttributeType);
		float num2 = UnityEngine.Random.Range(0f, 1f);
		Debug.LogError($"闪避：{partnerBattleAttributeType2} 攻方命中:{partnerBattleAttributeType} 闪避率:{num} 随机值:{num2} ");
		return num >= num2;
	}

	public int GetAttackValue()
	{
		return UnityEngine.Random.Range(GetPartnerBattleAttributeType(PartnerBattleAttributeType.最小攻击力), GetPartnerBattleAttributeType(PartnerBattleAttributeType.最大攻击力));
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
		int partnerBattleAttributeType = GetPartnerBattleAttributeType(PartnerBattleAttributeType.破甲);
		int partnerBattleAttributeType2 = GetPartnerBattleAttributeType(PartnerBattleAttributeType.闪避);
		float num = (float)partnerBattleAttributeType2 * 1f / (float)(partnerBattleAttributeType2 + partnerBattleAttributeType);
		float num2 = UnityEngine.Random.Range(0f, 1f);
		Debug.LogError($"闪避：{partnerBattleAttributeType2} 攻方命中:{partnerBattleAttributeType} 闪避率:{num} 随机值:{num2} ");
		return num >= num2;
	}

	public bool CanGeDang(PartnerData other)
	{
		int partnerBattleAttributeType = other.GetPartnerBattleAttributeType(PartnerBattleAttributeType.命中);
		int partnerBattleAttributeType2 = GetPartnerBattleAttributeType(PartnerBattleAttributeType.格挡);
		float num = (float)partnerBattleAttributeType2 * 1f / (float)(partnerBattleAttributeType2 + partnerBattleAttributeType);
		float num2 = UnityEngine.Random.Range(0f, 1f);
		Debug.LogError($"格挡：{partnerBattleAttributeType2} 攻方命中:{partnerBattleAttributeType}格挡:{num} 随机值:{num2} ");
		return num >= num2;
	}
}
