using System.Collections.Generic;
using System.Linq;
using ECA;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

public class UI_BuffItem : MonoBehaviour
{
	[SerializeField]
	[Header("遮罩层")]
	private Image m_Mask_M;

	[SerializeField]
	[Header("等级文本")]
	private Text m_Level;

	[SerializeField]
	[Header("边框")]
	private Image m_Frame;

	[SerializeField]
	[Header("图标")]
	private Image m_Icon;

	[Space]
	[Header("Buff详情")]
	[SerializeField]
	[Header("详情弹窗")]
	public GameObject m_BuffInfo;

	[SerializeField]
	[Header("Buff名称文本")]
	private Text m_BuffName;

	[SerializeField]
	[Header("Buff描述文本")]
	private Text m_Description;

	[SerializeField]
	[Header("Buff来源文本")]
	private Text m_Provider;

	private ObjectPool<UI_BuffItem> m_RecyclePool;

	private bool m_Initialized;

	private bool m_NeedNumber;

	private bool m_NeedLine;

	private BaseBuff m_TargetBuff;

	public void OnPointerEnter()
	{
		m_BuffInfo.gameObject.SetActive(value: true);
		ShowInfo(m_TargetBuff);
	}

	public void ShowInfo(BaseBuff buff)
	{
		m_BuffName.text = buff.Data.name;
		m_Description.text = buff.Data.desc;
		m_Provider.text = buff.BuffTips;
		if (WordManager.Singleton.Open)
		{
			m_Provider.text = useEnglish(m_Provider.text);
		}
	}

	public string useEnglish(string sourceStr)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "武力", "STR" },
			{ "筋骨", "CON" },
			{ "身法", "AGI" },
			{ "内息", "INT" },
			{ "悟性", "INS" },
			{ "攻击", "ATK" },
			{ "气血恢复", "HP Regen" },
			{ "防御", "DEF" },
			{ "命中", "Accuracy" },
			{ "闪避", "Evasion" },
			{ "移动速度", "Movement Speed" },
			{ "最大气血", "Max HP" },
			{ "内劲增长", "MP Growth" },
			{ "暴伤", "Crit DMG" },
			{ "免暴", "Crit Resist" },
			{ "暴击", "Crit Rate" },
			{ "减暴", "Crit Reduction" },
			{ "真气上限", "Max MP" },
			{ "真气", "MP" },
			{ "体力上限", "Max Stamina" },
			{ "吸血", "Life Steal" },
			{ "反伤", "Thorns" },
			{ "免伤", "DMG Reduction" },
			{ "破甲", "Armor Penetration" },
			{ "外功攻击", "Physical ATK" },
			{ "内功攻击", "Magic ATK" },
			{ "外功防御", "Physical DEF" },
			{ "内功防御", "Magic DEF" },
			{ "普攻额外吸血", "Basic ATK Lifesteal" },
			{ "体力恢复", "Stamina Regen" },
			{ "最终伤害增加", "Final DMG Bonus" },
			{ "最终伤害减免", "Final DMG Reduction" },
			{ "治疗加成", "Healing Bonus" },
			{ "普攻额外伤害", "Basic ATK Bonus" },
			{ "重击额外伤害", "Crit ATK Bonus" },
			{ "破格挡概率", "Block Break Chance" }
		};
		foreach (string item in dictionary.Keys.OrderByDescending((string k) => k.Length))
		{
			if (sourceStr.Contains(item))
			{
				sourceStr = sourceStr.Replace(item, dictionary[item]);
			}
		}
		return sourceStr;
	}

	public void OnPointerExit()
	{
		m_BuffInfo.gameObject.SetActive(value: false);
	}

	public void Initialize(BaseBuff buff, ObjectPool<UI_BuffItem> recyclePool)
	{
		Singleton<GDataManager>.Instance.LoadIcon(m_Icon, buff.Data.icon);
		m_TargetBuff = buff;
		m_RecyclePool = recyclePool;
		if (m_TargetBuff.Data.maxLayer > 1)
		{
			m_NeedNumber = true;
			m_Level.gameObject.SetActive(value: true);
		}
		else
		{
			m_NeedNumber = false;
			m_Level.gameObject.SetActive(value: false);
		}
		if (m_TargetBuff.TimeScale > 0f && !m_TargetBuff.IsPermanent)
		{
			m_NeedLine = true;
			m_Mask_M.gameObject.SetActive(value: true);
		}
		else
		{
			m_NeedLine = false;
			m_Mask_M.gameObject.SetActive(value: false);
		}
		m_Initialized = true;
	}

	private void Update()
	{
		if (m_Initialized)
		{
			if (m_NeedLine)
			{
				m_Mask_M.fillAmount = 1f - m_TargetBuff.RemainDuration / m_TargetBuff.Duration;
			}
			if (m_NeedNumber)
			{
				m_Level.text = m_TargetBuff.CurLayer.ToString();
			}
			if (m_TargetBuff.CurLayer == 0)
			{
				m_RecyclePool.Release(this);
			}
		}
	}
}
