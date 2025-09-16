using System.Collections.Generic;
using Gamepad.GamepadEventSystem;
using Gamepad.Selectable;
using GProject.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIWuXueNew2 : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("PopupView")]
	public GameObject objPopupView;

	[SerializeField]
	[BindField("PopupView/AddSkill")]
	public GameObject UiAddSkill;

	[SerializeField]
	[BindField("PopupView/AddSkill/BgImage")]
	public GameObject UiAddSkillBgImage;

	[SerializeField]
	[BindField("PopupView/AddSkillSelect")]
	public GameObject UiAddSkillSelect;

	[SerializeField]
	[BindField("PopupView/AddSkillSelect/BgImage")]
	public GameObject UiAddSkillSelectBgImage;

	[SerializeField]
	[BindField("PopupView/AddSkillSelect/BgImage/btn_look/Text")]
	public Text UiAddSkillSelectLookText;

	[SerializeField]
	[BindField("PopupView/AddSkillSelect/BgImage/btn_change/Text")]
	public Text UiAddSkillSelectChangeText;

	[SerializeField]
	[BindField("PopupView")]
	public Button btn_addSkillClose;

	[SerializeField]
	[BindField("PopupView/AddSkillSelect/BgImage/btn_look")]
	public Button btn_look;

	[SerializeField]
	[BindField("PopupView/AddSkillSelect/BgImage/btn_change")]
	public Button btn_change;

	[SerializeField]
	[BindField("WuXue/Btn_WuGong/Btn_Add")]
	public Button btn_UiAddSkill;

	[SerializeField]
	[BindField("WuXue/Btn_WuGong/Btn_Add/Add")]
	public Image btn_UiAddSkillAdd;

	[SerializeField]
	[BindField("WuXue/Btn_NeiGong/Btn_Add")]
	public Button btn_UiAddSkil2;

	[SerializeField]
	[BindField("WuXue/Btn_NeiGong/Btn_Add/Add")]
	public Image btn_UiAddSkil2Add;

	[SerializeField]
	[BindField("WuXue/Btn_QingGong/Btn_Add")]
	public Button btn_UiAddSkil3;

	[SerializeField]
	[BindField("WuXue/Btn_QingGong/Btn_Add/Add")]
	public Image btn_UiAddSkil3Add;

	[SerializeField]
	[BindField("AddSkill/BgImage/SkillList/scrollView1/Viewport/content_KeyMouse")]
	public Transform contentTran;

	[HideInInspector]
	public int m_addSkillStyle = 1;

	private UIWuXueNew uIWuX;

	public Button btn_addAllBeiDpngSkill;

	private void Awake()
	{
		uIWuX = base.transform.GetComponent<UIWuXueNew>();
	}

	private void Start()
	{
		Dictionary<int, BattleWuxueToSkillData> dataList = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		if (!uIWuX.isPlayer && (uIWuX.npcData == null || !uIWuX.npcData.IsOnPlayerTeam()))
		{
			return;
		}
		btn_UiAddSkill.onClick.RemoveAllListeners();
		btn_UiAddSkill.onClick.AddListener(delegate
		{
			m_addSkillStyle = 1;
			if (GetWxHoldData(Singleton<GDataManager>.Instance.playerData, dataList).Count == 0)
			{
				ShowUnHoldWxTips();
			}
			else
			{
				SetShowaddSkill(1);
			}
			uIWuX._selectableItem = btn_UiAddSkill.GetComponentInChildren<SubmitBySelectable>();
		});
		btn_UiAddSkil2.onClick.RemoveAllListeners();
		btn_UiAddSkil2.onClick.AddListener(delegate
		{
			m_addSkillStyle = 2;
			if (GetWxHoldData(Singleton<GDataManager>.Instance.playerData, dataList).Count == 0)
			{
				ShowUnHoldWxTips();
			}
			else
			{
				SetShowaddSkill(2);
			}
			uIWuX._selectableItem = btn_UiAddSkil2.GetComponentInChildren<SubmitBySelectable>();
		});
		btn_UiAddSkil3.onClick.RemoveAllListeners();
		btn_UiAddSkil3.onClick.AddListener(delegate
		{
			m_addSkillStyle = 3;
			if (GetWxHoldData(Singleton<GDataManager>.Instance.playerData, dataList).Count == 0)
			{
				ShowUnHoldWxTips();
			}
			else
			{
				SetShowaddSkill(3);
			}
			uIWuX._selectableItem = btn_UiAddSkil3.GetComponentInChildren<SubmitBySelectable>();
		});
		btn_look.onClick.RemoveAllListeners();
		btn_look.onClick.AddListener(delegate
		{
			switch (m_addSkillStyle)
			{
			case 1:
				uIWuX.GoWxUI();
				break;
			case 2:
				uIWuX.ShowWuxuepanel(6);
				break;
			case 3:
				uIWuX.ShowWuxuepanel(7);
				break;
			}
			ShowAddSkillSelect(show: false);
		});
		btn_change.onClick.RemoveAllListeners();
		btn_change.onClick.AddListener(delegate
		{
			SetAddSkllData();
		});
		btn_addSkillClose.onClick.RemoveAllListeners();
		btn_addSkillClose.onClick.AddListener(delegate
		{
			ShowAddSkill(show: false);
			GameEventManager.Instance.SetSelectGameObject(uIWuX._selectableItem);
		});
		btn_addAllBeiDpngSkill.gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		UIManager.Instance.GetUI<UIRoleAttributeNpc>();
		btn_addAllBeiDpngSkill.gameObject.SetActive(value: false);
	}

	public void SetSkillStyle(int style)
	{
		m_addSkillStyle = style;
	}

	public void SetShowaddSkill(int styleNum)
	{
		ShowAddSkillSelect(show: true);
		m_addSkillStyle = styleNum;
		switch (styleNum)
		{
		case 1:
			UiAddSkillSelectLookText.text = (WordManager.Singleton.Open ? "Look" : "查看武学");
			UiAddSkillSelectChangeText.text = (WordManager.Singleton.Open ? "Change" : "切换武学");
			UiAddSkillSelectBgImage.transform.localPosition = new Vector3(134f, -340f, 0f);
			break;
		case 2:
			UiAddSkillSelectLookText.text = (WordManager.Singleton.Open ? "Look" : "查看内功");
			UiAddSkillSelectChangeText.text = (WordManager.Singleton.Open ? "Change" : "切换内功");
			UiAddSkillSelectBgImage.transform.localPosition = new Vector3(320f, -340f, 0f);
			break;
		case 3:
			UiAddSkillSelectLookText.text = (WordManager.Singleton.Open ? "Look" : "查看轻功");
			UiAddSkillSelectChangeText.text = (WordManager.Singleton.Open ? "Change" : "切换轻功");
			UiAddSkillSelectBgImage.transform.localPosition = new Vector3(450f, -340f, 0f);
			break;
		}
	}

	public void SetAddSelectAvative(int style, bool isShow)
	{
		if (isShow)
		{
			switch (style)
			{
			case 1:
				btn_UiAddSkillAdd.color = new Color(1f, 1f, 1f, 1f);
				break;
			case 2:
				btn_UiAddSkil2Add.color = new Color(1f, 1f, 1f, 1f);
				break;
			case 3:
				btn_UiAddSkil3Add.color = new Color(1f, 1f, 1f, 1f);
				break;
			}
		}
		else
		{
			switch (style)
			{
			case 1:
				btn_UiAddSkillAdd.color = new Color(1f, 1f, 1f, 0f);
				break;
			case 2:
				btn_UiAddSkil2Add.color = new Color(1f, 1f, 1f, 0f);
				break;
			case 3:
				btn_UiAddSkil3Add.color = new Color(1f, 1f, 1f, 0f);
				break;
			}
		}
	}

	public List<int> GetWxHoldData(PlayerData playerData, Dictionary<int, BattleWuxueToSkillData> dataList)
	{
		List<int> list = new List<int>();
		if (uIWuX.isPlayer)
		{
			if (playerData.m_allSkillList == null)
			{
				playerData.m_allSkillList = new Dictionary<int, List<string>>();
			}
		}
		else
		{
			if (uIWuX.npcData == null)
			{
				return null;
			}
			if (uIWuX.npcData.m_allSkillList == null)
			{
				uIWuX.npcData.m_allSkillList = new Dictionary<int, List<string>>();
			}
		}
		foreach (KeyValuePair<int, List<string>> item in uIWuX.isPlayer ? playerData.m_allSkillList : uIWuX.npcData.m_allSkillList)
		{
			int key = item.Key;
			if (!dataList.ContainsKey(key))
			{
				continue;
			}
			switch (m_addSkillStyle)
			{
			case 1:
				if (!dataList[key].tipType.Contains("内功") && !dataList[key].tipType.Contains("轻功") && (!uIWuX.isPlayer || dataList[key].GetWeaponId() == playerData.GetWeaponId()))
				{
					list.Add(item.Key);
				}
				break;
			case 2:
				if (dataList[key].weapon == "7")
				{
					list.Add(item.Key);
				}
				break;
			case 3:
				if (dataList[key].weapon == "8")
				{
					list.Add(item.Key);
				}
				break;
			}
		}
		return list;
	}

	private void SetAddSkllData()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, BattleWuxueToSkillData> dataList = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<string, BattleSkillData> dataList2 = Singleton<GDataManager>.Instance.dicBattleSkillData;
		List<int> wuXueIdList = GetWxHoldData(playerData, dataList);
		Dictionary<int, List<string>> allSkillList;
		if (uIWuX.isPlayer)
		{
			new Dictionary<int, Dictionary<int, string>>();
			if (UIAttributeExtra.Instance != null && UIAttributeExtra.Instance.SkillList != null && UIAttributeExtra.Instance.SkillList.Count != 0)
			{
				Debug.LogError("缓存替换");
				foreach (KeyValuePair<int, Dictionary<int, string>> skill in UIAttributeExtra.Instance.SkillList)
				{
					Singleton<GDataManager>.Instance.playerData.m_myWxSkillList[skill.Key] = new Dictionary<int, string>(skill.Value);
				}
			}
			_ = playerData.m_myWxSkillList;
			allSkillList = playerData.m_allSkillList;
			UIAttributeExtra.Instance.SkillList = new Dictionary<int, Dictionary<int, string>>();
			foreach (KeyValuePair<int, Dictionary<int, string>> myWxSkill in Singleton<GDataManager>.Instance.playerData.m_myWxSkillList)
			{
				UIAttributeExtra.Instance.SkillList[myWxSkill.Key] = new Dictionary<int, string>(myWxSkill.Value);
			}
		}
		else
		{
			allSkillList = uIWuX.npcData.m_allSkillList;
		}
		if (wuXueIdList.Count > 0)
		{
			contentTran.SimplePool(wuXueIdList.Count, delegate(Transform item, int index)
			{
				int skiiId = wuXueIdList[index];
				item.transform.Find("Text").GetComponent<Text>().text = dataList[skiiId].name;
				item.GetComponent<Button>().onClick.RemoveAllListeners();
				item.GetComponent<Button>().onClick.AddListener(delegate
				{
					switch (m_addSkillStyle)
					{
					case 1:
					{
						if (uIWuX.isPlayer)
						{
							if (playerData.m_myWxSkillList == null)
							{
								playerData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
							}
							else
							{
								playerData.m_myWxSkillList.Clear();
							}
							UIAttributeExtra.Instance.SkillList = new Dictionary<int, Dictionary<int, string>>();
							foreach (KeyValuePair<int, Dictionary<int, string>> myWxSkill2 in Singleton<GDataManager>.Instance.playerData.m_myWxSkillList)
							{
								UIAttributeExtra.Instance.SkillList[myWxSkill2.Key] = new Dictionary<int, string>(myWxSkill2.Value);
							}
						}
						else
						{
							if (uIWuX.npcData == null)
							{
								return;
							}
							if (uIWuX.npcData.m_myWxSkillList == null)
							{
								uIWuX.npcData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
							}
							else
							{
								uIWuX.npcData.m_myWxSkillList.Clear();
							}
						}
						Dictionary<int, string> value = new Dictionary<int, string>();
						Dictionary<int, Dictionary<int, string>> dictionary3 = (uIWuX.isPlayer ? playerData.m_myWxSkillList : uIWuX.npcData.m_myWxSkillList);
						dictionary3[skiiId] = value;
						List<string> listSkill3 = dataList[skiiId].GetListSkill();
						int num = 1;
						foreach (string item in listSkill3)
						{
							if (allSkillList[skiiId].Contains(item) && dataList2.ContainsKey(item) && dataList2[item].ActiveType == BattleSkillActiveType.主动)
							{
								dictionary3[skiiId][num] = item;
								num++;
							}
						}
						Dictionary<int, int> dictionary4 = (uIWuX.isPlayer ? playerData.m_myXinJue : uIWuX.npcData.m_myXinJue);
						Dictionary<int, Dictionary<int, int>> dictionary5 = (uIWuX.isPlayer ? playerData.m_equipXJOfWuxue : uIWuX.npcData.m_equipXJOfWuxue);
						if (dictionary5 == null)
						{
							dictionary5 = new Dictionary<int, Dictionary<int, int>>();
						}
						if (dictionary5.ContainsKey(skiiId))
						{
							foreach (int key in dictionary5[skiiId].Keys)
							{
								dictionary4[key] = dictionary5[skiiId][key];
							}
						}
						uIWuX.SetPlayerDataMyWx(playerData, uIWuX.npcData);
						uIWuX.ClearWuXuwImageData();
						uIWuX.SetWxLeft(skiiId, dictionary3);
						uIWuX.SetNowWxId(skiiId);
						SetAddSelectAvative(1, isShow: false);
						break;
					}
					case 2:
					{
						if (uIWuX.isPlayer)
						{
							if (playerData.m_myNxSkillList == null)
							{
								playerData.m_myNxSkillList = new Dictionary<int, string>();
							}
							else
							{
								playerData.m_myNxSkillList.Clear();
							}
						}
						else
						{
							if (uIWuX.npcData == null)
							{
								return;
							}
							if (uIWuX.npcData.m_myNxSkillList == null)
							{
								uIWuX.npcData.m_myNxSkillList = new Dictionary<int, string>();
							}
							else
							{
								uIWuX.npcData.m_myNxSkillList.Clear();
							}
						}
						List<string> listSkill2 = dataList[skiiId].GetListSkill();
						Dictionary<int, string> dictionary2 = (uIWuX.isPlayer ? playerData.m_myNxSkillList : uIWuX.npcData.m_myNxSkillList);
						foreach (string item2 in listSkill2)
						{
							if (allSkillList[skiiId].Contains(item2) && dataList2.ContainsKey(item2) && dataList2[item2].ActiveType == BattleSkillActiveType.主动)
							{
								dictionary2[skiiId] = item2;
							}
						}
						uIWuX.SetPlayerDataMyNg(playerData, uIWuX.npcData);
						uIWuX.SetNeiGongData(dictionary2);
						SetAddSelectAvative(2, isShow: false);
						break;
					}
					case 3:
					{
						if (uIWuX.isPlayer)
						{
							if (playerData.m_myQgSkillList == null)
							{
								playerData.m_myQgSkillList = new Dictionary<int, string>();
							}
							else
							{
								playerData.m_myQgSkillList.Clear();
							}
						}
						else
						{
							if (uIWuX.npcData == null)
							{
								return;
							}
							if (uIWuX.npcData.m_myQgSkillList == null)
							{
								uIWuX.npcData.m_myQgSkillList = new Dictionary<int, string>();
							}
							else
							{
								uIWuX.npcData.m_myQgSkillList.Clear();
							}
						}
						List<string> listSkill = dataList[skiiId].GetListSkill();
						Dictionary<int, string> dictionary = (uIWuX.isPlayer ? playerData.m_myQgSkillList : uIWuX.npcData.m_myQgSkillList);
						foreach (string item3 in listSkill)
						{
							if (allSkillList[skiiId].Contains(item3) && dataList2.ContainsKey(item3) && dataList2[item3].ActiveType == BattleSkillActiveType.主动)
							{
								dictionary[skiiId] = item3;
							}
						}
						uIWuX.SetPlayerDataMyQg(playerData, uIWuX.npcData);
						uIWuX.SetNeiQinggong(dictionary);
						SetAddSelectAvative(3, isShow: false);
						break;
					}
					}
					ShowAddSkill(show: false);
					GameEventManager.Instance.SetSelectGameObject(uIWuX._selectableItem);
				});
			});
			ShowAddSkill(show: true);
			switch (m_addSkillStyle)
			{
			case 1:
				UiAddSkillBgImage.transform.localPosition = new Vector3(134f, -340f, 0f);
				break;
			case 2:
				UiAddSkillBgImage.transform.localPosition = new Vector3(320f, -340f, 0f);
				break;
			case 3:
				UiAddSkillBgImage.transform.localPosition = new Vector3(450f, -340f, 0f);
				break;
			}
		}
		else
		{
			ShowUnHoldWxTips();
		}
	}

	public void ShowUnHoldWxTips()
	{
		switch (m_addSkillStyle)
		{
		case 1:
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "没有可用的武学进行切换", 0L);
			break;
		case 2:
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "没有可用的内功进行切换", 0L);
			break;
		case 3:
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "没有可用的轻功进行切换", 0L);
			break;
		}
	}

	private void OnDisable()
	{
		objPopupView.SetActive(value: false);
	}

	public void ShowPopupView(bool show)
	{
		objPopupView.SetActive(show);
	}

	public void ShowAddSkill(bool show)
	{
		objPopupView.SetActive(show);
		UiAddSkill.SetActive(show);
		UiAddSkillSelect.SetActive(value: false);
	}

	public void ShowAddSkillSelect(bool show)
	{
		objPopupView.SetActive(show);
		UiAddSkillSelect.SetActive(show);
		UiAddSkill.SetActive(value: false);
	}
}
