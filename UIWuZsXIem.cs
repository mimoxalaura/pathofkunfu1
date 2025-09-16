using System.Collections.Generic;
using GProject.Data;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIWuZsXIem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("icon")]
	private Image m_icon;

	[SerializeField]
	[BindField("zhu")]
	private GameObject m_zhu;

	[SerializeField]
	[BindField("name")]
	private Text m_itemText;

	[SerializeField]
	[BindField("GoBtn")]
	private Button m_button;

	private BattleSkillData m_wuxueItemData = new BattleSkillData();

	private NPCData m_npcData;

	private bool m_isPlayer;

	public void SetUiData(BattleSkillData data)
	{
		if (data == null)
		{
			SetIconClose();
			m_itemText.text = "";
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_wuxueItemData = data;
		Singleton<GDataManager>.Instance.LoadIcon(m_icon, data.Icon);
		m_icon.gameObject.SetActive(value: true);
		m_icon.name = data.name;
		m_itemText.text = data.SkillName;
		ItemDrag component = m_button.GetComponent<ItemDrag>();
		if (component != null)
		{
			component.enabled = false;
		}
		if (playerData.attribute >= data.attribute || data.ActiveType == BattleSkillActiveType.主动)
		{
			Singleton<NpcManager>.Instance.AllImageNoHui(base.transform);
			if (data.ActiveType == BattleSkillActiveType.主动)
			{
				if (m_zhu != null)
				{
					m_zhu.SetActive(value: true);
					if (component != null)
					{
						component.enabled = true;
					}
				}
			}
			else if (m_zhu != null)
			{
				m_zhu.SetActive(value: false);
				if (component != null)
				{
					component.enabled = false;
				}
			}
		}
		if (WordManager.Singleton.Open && SteamHelper.GetCurrentGameLanguage().Contains("eng") && (bool)base.transform.Find("UnLearned/UnLearned"))
		{
			base.transform.Find("UnLearned/UnLearned").GetComponent<Text>().text = "UnLearn";
		}
	}

	public void SetNpcData(bool isPlayer, NPCData npcData)
	{
		m_isPlayer = isPlayer;
		m_npcData = npcData;
	}

	public void UnlearendZD()
	{
		m_itemText.text = "<color=red>???°??</color>";
	}

	public void SetIconClose()
	{
		m_icon.gameObject.SetActive(value: false);
	}

	public void OnSubmit()
	{
		List<string> list = new List<string>();
		int num = 0;
		if (m_isPlayer)
		{
			list = Singleton<GDataManager>.Instance.playerData.m_allOnSkillList;
			num = Singleton<GDataManager>.Instance.playerData.attribute;
		}
		else
		{
			if (m_npcData.m_allOnSkillList != null)
			{
				list = m_npcData.m_allOnSkillList;
			}
			num = m_npcData.attribute;
		}
		if (list == null)
		{
			list = new List<string>();
		}
		if (num >= m_wuxueItemData.attribute && !list.Contains(m_wuxueItemData.name) && Singleton<GDataManager>.Instance.dicSkillGrowData.ContainsKey(m_wuxueItemData.name))
		{
			Button component = base.transform.FindChildByName("CanOpen").GetComponent<Button>();
			if (component != null && component.gameObject.activeInHierarchy)
			{
				component.onClick?.Invoke();
			}
		}
	}

	public void LockSkill(SkillGrowData data)
	{
		Button component = base.transform.FindChildByName("CanOpen").GetComponent<Button>();
		if (!(component != null))
		{
			return;
		}
		component.gameObject.SetActive(value: true);
		component.onClick.RemoveAllListeners();
		component.onClick.AddListener(delegate
		{
			if (m_npcData == null || m_npcData.IsOnPlayerTeam())
			{
				int needXiuWei = (int)Singleton<PlayerDataManager>.Instance.CalcXiuweiNeed(data.lvUpNeed);
				string content = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("StudyZSTipTxt"), needXiuWei, m_wuxueItemData.SkillName);
				UIManager.Instance.OpenTwoTipWin(null, content, delegate
				{
					if (Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_XiuWei, needXiuWei * -1))
					{
						PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
						base.transform.FindChildByName("CanOpen").gameObject.SetActive(value: false);
						if (m_npcData == null)
						{
							if (playerData.m_allOnSkillList == null)
							{
								playerData.m_allOnSkillList = new List<string>();
							}
							playerData.m_allOnSkillList.Add(data.id);
						}
						else
						{
							m_npcData.m_allOnSkillList.Add(data.id);
							m_npcData.m_allOpenSkillList.Add(data.id);
							m_npcData.m_allOnSkillList.Add(data.id);
						}
						EventSystem.Fire(EventName.UpDataWuXueXiuWei);
					}
				}, null, base.gameObject, base.gameObject);
			}
		});
	}

	public void SetSelect(bool bSelect)
	{
		if (m_zhu != null)
		{
			m_zhu.SetActive(bSelect);
		}
	}

	public bool IsSelect()
	{
		if (m_zhu == null)
		{
			return false;
		}
		return m_zhu.activeInHierarchy;
	}
}
