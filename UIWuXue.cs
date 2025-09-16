using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using GProject;
using GProject.Data;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIWuXue : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	public GameObject WuXueInfo;

	private Transform _transform;

	private GameObject _gameObject;

	private PlayerData playerData;

	private Image selectImageWuXue;

	private int selectWuXueIndex;

	[HideInInspector]
	public int selectIndex;

	[HideInInspector]
	public WuxueType selectWuxueType;

	private MonsterData selectPartnerData;

	private PartnerAttribute partnerAttribute;

	private List<int> listTeam;

	private WuxueData selectWuXuedata;

	private int selectWuXueItemIndex;

	private Dictionary<int, string> StrTip = new Dictionary<int, string>
	{
		{ 1, "一" },
		{ 2, "二" },
		{ 3, "三" },
		{ 4, "四" },
		{ 5, "五" },
		{ 6, "六" },
		{ 7, "七" },
		{ 8, "八" },
		{ 9, "九" },
		{ 10, "十" }
	};

	private int tempNum;

	private GameObject selectWuXueItemObj;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		InitButton();
	}

	private void OnDestroy()
	{
		_transform = null;
		_gameObject = null;
	}

	public void OnEnable()
	{
		playerData = Singleton<GDataManager>.Instance.playerData;
		EventSystem.Bind(EventName.SecondUpdate, RefreshUI);
		this.DelayDoSomething(0.1f, delegate
		{
			Show();
		});
	}

	public void OnDisable()
	{
		EventSystem.UnBind(EventName.SecondUpdate, RefreshUI);
	}

	public void Show()
	{
		selectWuXueIndex = 0;
		RefreshUI();
	}

	public void RefreshUI()
	{
		InitParteners();
	}

	public void InitButton()
	{
		transforms[3].SimplePool(3, delegate(Transform trans, int index)
		{
			Button button = trans.GetComponent<Button>();
			Button.ButtonClickedEvent onClick4 = button.onClick;
			onClick4.RemoveAllListeners();
			onClick4.AddListener(delegate
			{
				UIManager.Instance.EnableButtonFalse(button);
				selectWuXueItemIndex = 0;
				selectWuxueType = (WuxueType)index;
				selectWuXueIndex = 0;
				InitWuXueList();
			});
		});
		Button.ButtonClickedEvent onClick = buttons[0].onClick;
		onClick.RemoveAllListeners();
		onClick.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(buttons[0]);
			partnerAttribute.GetListWuXue()[(int)selectWuxueType] = selectWuXuedata.id;
			UIManager.Instance.ShowGetItemAddToList(null, "运用<color=yellow>" + selectWuxueType.ToString() + "</color>:<color=red>" + selectWuXuedata.name + "</color>", 0L);
			if (selectWuxueType == WuxueType.武功)
			{
				MonsterData mainPartner = playerData.GetMainPartner();
				MonsterData monsterData = selectPartnerData;
				MyEuipData myEuipDataCurrent = playerData.GetMyEuipDataOnBody(monsterData.id, GProject.EquipType.武器);
				if (myEuipDataCurrent != null)
				{
					GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipDataCurrent.quipId);
					if (gEquipData.GetWeaponType() != selectWuXuedata.GetWeaponType() && gEquipData.GetWeaponTypeSmall() != selectWuXuedata.GetWeaponTypeSmall())
					{
						List<MyEuipData> myEuipByType = playerData.GetMyEuipByType(GProject.EquipType.武器);
						if (myEuipByType != null && myEuipByType.Count > 0)
						{
							MyEuipData myEuipData = null;
							GEquipData equipData = null;
							for (int i = 0; i < myEuipByType.Count; i++)
							{
								equipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipByType[i].quipId);
								if (equipData != null)
								{
									if (equipData.GetWeaponType() == selectWuXuedata.GetWeaponType() || equipData.GetWeaponTypeSmall() == selectWuXuedata.GetWeaponTypeSmall())
									{
										myEuipData = myEuipByType[i];
										break;
									}
									equipData = null;
								}
							}
							if (equipData != null)
							{
								UIManager.Instance.ShowUI<UITip>().ShowTip("提示", "当前武器与武学不符，战斗中无法释放招式，是否装备相应武器？", delegate
								{
									myEuipDataCurrent.wearId = 0;
									myEuipData.wearId = monsterData.id;
									if (mainPartner.id == monsterData.id)
									{
										EventSystem.Fire(EventName.OnChangeWeaponType, equipData.GetWeaponTypeSmall());
									}
									EventSystem.Fire(EventName.OnChangeEquip, arg1: true);
									SoundManager.Instance.PlaySound(equipData.按钮音效);
									UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>" + monsterData.name + "</color>装备了<color=yellow>" + equipData.道具名 + "</color>", 0L);
								}, null);
							}
							else
							{
								UIManager.Instance.ShowGetItem(null, "当前武器与武学不符，战斗中无法释放招式", 0L);
							}
						}
					}
				}
				else
				{
					List<MyEuipData> myEuipByType2 = playerData.GetMyEuipByType(GProject.EquipType.武器);
					if (myEuipByType2 != null && myEuipByType2.Count > 0)
					{
						MyEuipData myEuipData2 = null;
						GEquipData equipData2 = null;
						for (int num = 0; num < myEuipByType2.Count; num++)
						{
							equipData2 = Singleton<GDataManager>.Instance.GetGEquipData(myEuipByType2[num].quipId);
							if (equipData2 != null)
							{
								if (equipData2.GetWeaponType() == selectWuXuedata.GetWeaponType() || equipData2.GetWeaponTypeSmall() == selectWuXuedata.GetWeaponTypeSmall())
								{
									myEuipData2 = myEuipByType2[num];
									break;
								}
								equipData2 = null;
							}
						}
						if (equipData2 != null)
						{
							UIManager.Instance.ShowUI<UITip>().ShowTip("提示", "未装备相应武器，战斗中无法释放招式，是否装备相应武器？", delegate
							{
								myEuipData2.wearId = monsterData.id;
								if (mainPartner.id == monsterData.id)
								{
									EventSystem.Fire(EventName.OnChangeWeaponType, equipData2.GetWeaponTypeSmall());
								}
								EventSystem.Fire(EventName.OnChangeEquip, arg1: true);
								SoundManager.Instance.PlaySound(equipData2.按钮音效);
								UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>" + monsterData.name + "</color>装备了<color=yellow>" + equipData2.道具名 + "</color>", 0L);
							}, null);
						}
						else
						{
							UIManager.Instance.ShowGetItem(null, "未装备相应武器，战斗中无法释放招式", 0L);
						}
					}
				}
			}
		});
		Button.ButtonClickedEvent onClick2 = buttons[1].onClick;
		onClick2.RemoveAllListeners();
		onClick2.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(buttons[1]);
			if (selectWuXuedata != null)
			{
				List<int> list = partnerAttribute.GetListWuXueTraining();
				if (list != null && list.Count >= 4 && list[0] != 0)
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "No Energy" : "疲劳中", 0L);
				}
				else
				{
					MyWuxueData myWuxueData = partnerAttribute.GetMyWuxueData(selectWuXuedata.id);
					int id = selectWuXuedata.id * 100 + myWuxueData.level + 1;
					WuxueLevelData wuxueLevelData = Singleton<GDataManager>.Instance.GetWuxueLevelData(id);
					if (wuxueLevelData == null)
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "已是大圆满", 0L);
					}
					else
					{
						if (playerData.YueLi < 0)
						{
							playerData.YueLi = 0;
						}
						if (wuxueLevelData.lvUpNeed > playerData.YueLi)
						{
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "阅历不足", 0L);
						}
						else
						{
							playerData.YueLi -= wuxueLevelData.lvUpNeed;
							if (list == null)
							{
								list = new List<int>(4);
							}
							else
							{
								list.Clear();
							}
							List<int> timeCooldown = wuxueLevelData.GetTimeCooldown();
							if (timeCooldown != null && timeCooldown.Count == 3)
							{
								list.Add(selectWuXuedata.id);
								list.AddRange(timeCooldown);
							}
							else
							{
								list = null;
							}
							myWuxueData.UpLevel();
							partnerAttribute.listWuXueTraining = list;
							partnerAttribute.SetTrainingTotalSeconds(partnerAttribute.GetTrainingCurrentSeconds());
							RefreshUI();
							playerData.AddPointWuxueZaoYi(partnerAttribute, myWuxueData);
						}
					}
				}
			}
		});
		Button.ButtonClickedEvent onClick3 = buttons[2].onClick;
		onClick3.RemoveAllListeners();
		onClick3.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(buttons[2]);
			UIManager.Instance.ShowUseItemPanel(ItemUseType.time, selectPartnerData, partnerAttribute);
		});
	}

	public void InitWuXueList()
	{
		transforms[3].SimplePool(3, delegate(Transform trans, int index)
		{
			if (selectWuxueType == (WuxueType)index)
			{
				trans.localScale = Vector3.one * 1.1f;
			}
			else
			{
				trans.localScale = Vector3.one;
			}
		});
		_ = partnerAttribute.GetListWuXue()[(int)selectWuxueType];
		List<WuxueData> list = (from data in partnerAttribute.GetListMyWuxueData()
			select Singleton<GDataManager>.Instance.GetWuxueData(data.id) into data
			where data.GetWuxueType() == selectWuxueType
			select data).ToList();
		list.Reverse();
		if (selectWuXueIndex >= list.Count)
		{
			selectWuXueIndex = 0;
		}
		int levelId = 0;
		transforms[0].SimplePool(list.Count, delegate(Transform item, int index)
		{
			WuxueData data = list[index];
			MyWuxueData myWuxueData2 = partnerAttribute.GetMyWuxueData(data.id);
			levelId = data.id * 100 + myWuxueData2.level;
			item.Find("Image/TextName").GetComponent<Text>().text = data.name;
			GameObject gameObject = item.Find("Image/SelectImage").gameObject;
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			Image selectImage = gameObject.GetComponent<Image>();
			selectImage.enabled = selectWuXueIndex == index;
			if (selectWuXueIndex == index)
			{
				selectImageWuXue = selectImage;
			}
			Image component = item.Find("Image/Image/ImageIcon").GetComponent<Image>();
			WuxueLevelData levelData = Singleton<GDataManager>.Instance.GetWuxueLevelData(levelId);
			if (levelData == null)
			{
				Debug.LogError("null levelId:" + levelId);
			}
			else
			{
				Singleton<GDataManager>.Instance.LoadIcon(component, data.icon);
				string text = levelData.show;
				if (!string.IsNullOrEmpty(text))
				{
					levelId = text.IndexOf("/");
					if (levelId > 0)
					{
						text = text.Substring(0, levelId);
					}
					item.Find("Image/TextLv").GetComponent<Text>().text = text;
				}
				Button.ButtonClickedEvent onClick = item.GetComponent<Button>().onClick;
				onClick.RemoveAllListeners();
				onClick.AddListener(delegate
				{
					if (selectWuXueIndex != index)
					{
						selectWuXueIndex = index;
						if (selectImageWuXue != null)
						{
							selectImageWuXue.enabled = false;
						}
						selectImage.enabled = true;
						selectImageWuXue = selectImage;
						selectWuXueItemIndex = 0;
						SelectWuxueData(data, levelData);
					}
				});
			}
		});
		if (list.Count > 0)
		{
			WuXueInfo.SetActive(value: true);
			WuxueData wuxueData = list[selectWuXueIndex];
			MyWuxueData myWuxueData = partnerAttribute.GetMyWuxueData(wuxueData.id);
			levelId = wuxueData.id * 100 + myWuxueData.level;
			WuxueLevelData wuxueLevelData = Singleton<GDataManager>.Instance.GetWuxueLevelData(levelId);
			if (wuxueLevelData != null)
			{
				SelectWuxueData(wuxueData, wuxueLevelData);
			}
		}
		else
		{
			WuXueInfo.SetActive(value: false);
		}
	}

	public Button GetOptionBtn(string btnName)
	{
		return transforms[3].Find(btnName).GetComponent<Button>();
	}

	public void InitParteners()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<MonsterData> parterners = playerData.GetPartners();
		listTeam = playerData.GetListTeamByTeamId(playerData.teamId);
		transforms[2].SimplePool(parterners.Count, delegate(Transform item, int index)
		{
			MonsterData tempData = parterners[index];
			if (tempData != null)
			{
				PartnerAttribute partnerAttribute = playerData.GetPartnerAttribute(tempData.id);
				Transform transform = item.FindChildByName("Imagebar");
				List<int> listWuXueTraining = partnerAttribute.GetListWuXueTraining();
				if (listWuXueTraining == null || listWuXueTraining.Count == 0)
				{
					transform.gameObject.SetActive(value: false);
				}
				else
				{
					transform.gameObject.SetActive(value: true);
					int trainingTotalSeconds = partnerAttribute.GetTrainingTotalSeconds();
					int trainingCurrentSeconds = partnerAttribute.GetTrainingCurrentSeconds();
					transform.FindChildByName("Bar").GetComponent<Image>().fillAmount = (float)(trainingTotalSeconds - trainingCurrentSeconds) * 1f / (float)trainingTotalSeconds;
				}
				Image component = item.FindChildByName("Image").GetComponent<Image>();
				PartnerDataNew partnerDataNewById = Singleton<GDataManager>.Instance.GetPartnerDataNewById(tempData.id);
				if (partnerDataNewById != null)
				{
					Singleton<GDataManager>.Instance.LoadHeader(component, partnerDataNewById.icon);
				}
				if ((bool)item.Find("CommonRoleAvatar"))
				{
					SetRoleAvatar component2 = item.Find("CommonRoleAvatar").GetComponent<SetRoleAvatar>();
					if ((bool)component2)
					{
						component2.SetData(Singleton<GDataManager>.Instance.playerData.avatarData, RoleAvatarShowStrle.HeadFrame_4);
					}
				}
				item.FindChildByName("TextName").GetComponent<Text>().text = tempData.name;
				item.FindChildByName("TextOn").gameObject.SetActive(listTeam.Contains(tempData.id));
				item.FindChildByName("ImageSelect").gameObject.SetActive(selectIndex == index);
				Button.ButtonClickedEvent onClick = item.GetComponent<Button>().onClick;
				onClick.RemoveAllListeners();
				onClick.AddListener(delegate
				{
					if (selectIndex != index)
					{
						if (selectIndex >= 0 && selectIndex < parterners.Count)
						{
							transforms[2].GetChild(selectIndex).FindChildByName("ImageSelect").gameObject.SetActive(value: false);
						}
						selectIndex = index;
						item.FindChildByName("ImageSelect").gameObject.SetActive(value: true);
						ShowSelectPartnerData(tempData);
					}
				});
				if (selectIndex == index)
				{
					ShowSelectPartnerData(tempData);
				}
			}
		});
		ShowSelectPartnerData(parterners[selectIndex]);
	}

	public void ShowSelectPartnerData(MonsterData data)
	{
		selectPartnerData = playerData.GetBattlePartner(data.id);
		partnerAttribute = playerData.GetPartnerAttribute(selectPartnerData.id);
		List<int> listWuXueTraining = partnerAttribute.GetListWuXueTraining();
		if (listWuXueTraining == null || listWuXueTraining.Count == 0)
		{
			objs[0].SetActive(value: false);
		}
		else
		{
			objs[0].SetActive(value: true);
			int trainingTotalSeconds = partnerAttribute.GetTrainingTotalSeconds();
			int trainingCurrentSeconds = partnerAttribute.GetTrainingCurrentSeconds();
			images[0].fillAmount = (float)(trainingTotalSeconds - trainingCurrentSeconds) * 1f / (float)trainingTotalSeconds;
			texts[12].text = $"{listWuXueTraining[1]:D2}:{listWuXueTraining[2]:D2}:{listWuXueTraining[3]:D2}";
		}
		InitWuXueList();
	}

	public void SelectWuxueData(WuxueData data, WuxueLevelData levelData)
	{
		selectWuXuedata = data;
		InitWuXueItemList();
		List<int> listWuXue = partnerAttribute.GetListWuXue();
		int num = (int)selectWuxueType;
		if (listWuXue != null && num < listWuXue.Count)
		{
			buttons[0].interactable = listWuXue[num] != data.id;
			buttons[0].GetComponentInChildren<Text>(includeInactive: false).text = ((listWuXue[num] != data.id) ? "运用" : "已运用");
		}
		texts[0].text = data.name;
		texts[1].text = levelData.show;
		texts[2].text = data.level;
		texts[3].text = data.sect;
		Dictionary<PartnerBattleAttributeType, int> dicPartnerBattleAttributeType = levelData.GetDicPartnerBattleAttributeType();
		int count = dicPartnerBattleAttributeType.Count;
		texts[4].gameObject.SetActive(count >= 1);
		texts[5].gameObject.SetActive(count >= 2);
		count = 0;
		foreach (KeyValuePair<PartnerBattleAttributeType, int> item in dicPartnerBattleAttributeType)
		{
			switch (count)
			{
			case 0:
				texts[4].text = $"{item.Key.ToString()}  {item.Value.ToString()}";
				break;
			case 1:
				texts[5].text = $"{item.Key.ToString()}  {item.Value.ToString()}";
				break;
			}
			count++;
		}
		WuxueLevelData wuxueLevelData = Singleton<GDataManager>.Instance.GetWuxueLevelData(levelData.id + 1);
		if (wuxueLevelData != null)
		{
			texts[6].text = wuxueLevelData.lvUpNeed.ToString();
		}
		else
		{
			texts[6].text = string.Empty;
		}
		texts[8].text = data.des;
		texts[7].text = playerData.YueLi.ToString();
	}

	public void ShowWuXueItemData(WuxueItemData data)
	{
		texts[11].text = data.name;
		texts[9].text = data.type;
		Image image = images[1];
		Singleton<GDataManager>.Instance.LoadIcon(image, data.icon);
		string text = data.textParams;
		if (string.IsNullOrEmpty(text))
		{
			texts[10].text = data.text;
			return;
		}
		MatchCollection matchCollection = text.RegexMatchsZiMu();
		for (int i = 0; i < matchCollection.Count; i++)
		{
			PartnerBattleAttributeType partnerBattleAttributeTypeByText = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(matchCollection[i].Value);
			if (partnerBattleAttributeTypeByText != PartnerBattleAttributeType.未知)
			{
				tempNum = selectPartnerData.GetBattleAttributeType(partnerBattleAttributeTypeByText, isOnlyBaseAttribute: true);
				text = text.ReplaceTrueStr(matchCollection[i].Value, tempNum.ToString());
			}
		}
		tempNum = (int)text.ComputeFloat();
		texts[10].text = string.Format(data.text, tempNum);
	}

	public void InitWuXueItemList()
	{
		List<int> listChildIds = selectWuXuedata.GetChildIds();
		if (selectWuXueItemIndex >= listChildIds.Count)
		{
			selectWuXueItemIndex = 0;
		}
		MyWuxueData myWuxueData = partnerAttribute.GetMyWuxueData(selectWuXuedata.id);
		myWuxueData.GetOpenWuxueItem();
		transforms[1].SimplePool(listChildIds.Count, delegate(Transform item, int index)
		{
			GameObject select = item.Find("Select").gameObject;
			select.SetActive(index == selectWuXueItemIndex);
			if (selectWuXueItemIndex == index)
			{
				selectWuXueItemObj = select;
			}
			Image component = item.Find("Button").GetComponent<Image>();
			WuxueItemData wuxueItemData2 = Singleton<GDataManager>.Instance.GetWuxueItemData(listChildIds[index]);
			if (wuxueItemData2 == null)
			{
				item.gameObject.SetActive(value: false);
				Debug.LogErrorFormat("itemData == null id:{0} index:{1}", listChildIds[index], index);
			}
			else
			{
				if (!string.IsNullOrEmpty(wuxueItemData2.icon))
				{
					Singleton<GDataManager>.Instance.LoadIcon(component, wuxueItemData2.icon);
				}
				int openLevel = myWuxueData.GetOpenLevel(wuxueItemData2.id);
				component.color = ((myWuxueData.level >= openLevel) ? Color.white : Color.gray);
				Button button = component.GetComponent<Button>();
				Button.ButtonClickedEvent onClick = button.onClick;
				onClick.RemoveAllListeners();
				onClick.AddListener(delegate
				{
					UIManager.Instance.EnableButtonFalse(button);
					if (selectWuXueItemIndex != index)
					{
						if (myWuxueData.level < openLevel)
						{
							if (openLevel <= 10)
							{
								UIManager.Instance.ShowGetItemAddToList(null, $"{selectWuXuedata.name} {StrTip[openLevel]}重开放", 0L);
							}
							else
							{
								UIManager.Instance.ShowGetItemAddToList(null, $"{selectWuXuedata.name} {openLevel}重开放", 0L);
							}
						}
						if (selectWuXueItemObj != null)
						{
							selectWuXueItemObj.SetActive(value: false);
						}
						select.SetActive(value: true);
						selectWuXueItemObj = select;
						selectWuXueItemIndex = index;
						InitWuXueItemList();
					}
				});
			}
		});
		if (listChildIds.Count > 0)
		{
			WuxueItemData wuxueItemData = Singleton<GDataManager>.Instance.GetWuxueItemData(listChildIds[selectWuXueItemIndex]);
			if (wuxueItemData != null)
			{
				ShowWuXueItemData(wuxueItemData);
			}
		}
	}

	public void OnClose()
	{
		UIManager.Instance.CloseUI("UIWuXue");
	}
}
