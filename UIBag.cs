using System;
using System.Collections.Generic;
using GProject;
using GProject.Data;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIBag : MonoBehaviour
{
	[SerializeField]
	private Transform transContent;

	[SerializeField]
	private Transform transContentList;

	[SerializeField]
	private Text[] texts;

	[SerializeField]
	public Button[] buttons;

	[SerializeField]
	private Image[] images;

	[SerializeField]
	private GameObject[] objs;

	private PlayerData playerData;

	[HideInInspector]
	public GProject.ItemType selectItemType = GProject.ItemType.装备;

	private bool isGiveItem;

	private int giveItemId;

	private int giveCount;

	private Action giveCallback;

	private string giveName;

	private GProject.ItemType giveItemType = GProject.ItemType.装备;

	private GProject.ItemType[] itemTypes = new GProject.ItemType[7]
	{
		GProject.ItemType.全部,
		GProject.ItemType.装备,
		GProject.ItemType.药品,
		GProject.ItemType.食物,
		GProject.ItemType.秘籍,
		GProject.ItemType.材料,
		GProject.ItemType.其他
	};

	private int selectItemIndex;

	private void Start()
	{
		InitButton();
		Singleton<GDataManager>.Instance.LoadInfoData();
	}

	public Button GetFirstItemButton()
	{
		int childCount = transContent.childCount;
		Transform transform = null;
		for (int i = 0; i < childCount; i++)
		{
			transform = transContent.GetChild(i);
			if (transform.gameObject.activeSelf)
			{
				return transform.Find("Button").GetComponent<Button>();
			}
		}
		return null;
	}

	private void OnEnable()
	{
		transContent.SimplePool(0, null);
		EventSystem.Bind<bool>(EventName.OnChangeEquip, OnChangeEquip);
		this.DelayDoSomething(0.03f, delegate
		{
			playerData = Singleton<GDataManager>.Instance.playerData;
			ShowItem(isGiveItem ? giveItemType : GProject.ItemType.全部);
		});
	}

	private void OnDisable()
	{
		EventSystem.UnBind<bool>(EventName.OnChangeEquip, OnChangeEquip);
		isGiveItem = false;
		giveCallback = null;
	}

	private void OnChangeEquip(bool isWeapon)
	{
		if (selectItemType == GProject.ItemType.装备 || selectItemType == GProject.ItemType.全部)
		{
			ShowItem(selectItemType);
		}
	}

	public void SetGiveItem(int _itemId, int _count, Action _callback)
	{
		isGiveItem = true;
		giveItemId = _itemId;
		giveCount = _count;
		giveCallback = _callback;
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(giveItemId);
		if (gEquipData != null)
		{
			giveName = gEquipData.道具名;
			giveItemType = GProject.ItemType.装备;
			return;
		}
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(giveItemId);
		if (gItemDataById != null)
		{
			giveName = gItemDataById.道具名;
			giveItemType = gItemDataById.GetItemType();
			if (giveItemType == GProject.ItemType.未知)
			{
				giveItemType = GProject.ItemType.任务;
			}
		}
		else
		{
			giveName = null;
			giveItemType = GProject.ItemType.任务;
		}
	}

	public Button GetOptionBtn(GProject.ItemType itemType)
	{
		int num = -1;
		for (int i = 0; i < itemTypes.Length; i++)
		{
			if (itemTypes[i] == itemType)
			{
				num = i;
				break;
			}
		}
		Button result = null;
		if (num != -1)
		{
			result = transContentList.GetChild(num).GetComponent<Button>();
		}
		return result;
	}

	private void InitButton()
	{
		transContentList.SimplePool(itemTypes.Length, delegate(Transform trans, int index)
		{
			Button button = trans.GetComponent<Button>();
			Button.ButtonClickedEvent onClick = button.onClick;
			GProject.ItemType itemType = itemTypes[index];
			if (selectItemType == itemType)
			{
				trans.localScale = Vector3.one * 1.1f;
			}
			else
			{
				trans.localScale = Vector3.one;
			}
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				button.enabled = false;
				ShowItem(itemType);
				button.enabled = true;
			});
		});
	}

	private void InitEquipList(GProject.ItemType itemType)
	{
		List<MyEuipData> listEquip = playerData.GetAllMyEuip();
		int num = 0;
		if (itemType == GProject.ItemType.全部)
		{
			List<MyItemData> listMyItemData = playerData.GetListMyItemData();
			num = listEquip.Count + listMyItemData.Count;
		}
		else
		{
			num = listEquip.Count;
		}
		if (selectItemIndex > num)
		{
			selectItemIndex = 0;
		}
		transContent.SimplePool(listEquip.Count, delegate(Transform trans, int index)
		{
			MyEuipData myEuipData = listEquip[index];
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData.quipId);
			if (gEquipData == null)
			{
				trans.gameObject.SetActive(value: false);
			}
			else
			{
				Transform transform = trans.FindChildByName("Button");
				Image component = trans.FindChildByName("ImageIcon").GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadIcon(component, gEquipData.icon);
				Button button = transform.GetComponent<Button>();
				Button.ButtonClickedEvent onClick = button.onClick;
				GameObject obj = trans.Find("Background").gameObject;
				GameObject gameObject = trans.Find("Checkmark").gameObject;
				obj.SetActive(selectItemIndex != index);
				gameObject.SetActive(selectItemIndex == index);
				trans.Find("TextNum").gameObject.SetActive(value: false);
				trans.FindChildByName("TextTitle").GetComponent<Text>().text = gEquipData.道具名;
				onClick.RemoveAllListeners();
				button.enabled = true;
				onClick.AddListener(delegate
				{
					button.enabled = false;
					ShowItem(selectItemType, index);
					button.enabled = true;
				});
				if (index == selectItemIndex)
				{
					ShowSelectData(gEquipData, myEuipData);
				}
			}
		});
	}

	private void ShowItem(GProject.ItemType itemType, int selectIndex = 0)
	{
		selectItemIndex = selectIndex;
		selectItemType = itemType;
		if (itemType == GProject.ItemType.装备)
		{
			InitEquipList(itemType);
		}
		else
		{
			ShowItemType(itemType);
		}
		InitButton();
	}

	public void ShowItemType(GProject.ItemType itemType)
	{
		List<MyItemData> listItemData = null;
		int startIndex = 0;
		int num = 0;
		if (itemType == GProject.ItemType.全部)
		{
			InitEquipList(itemType);
			List<MyEuipData> allMyEuip = playerData.GetAllMyEuip();
			startIndex = allMyEuip.Count;
			listItemData = playerData.GetListMyItemData();
			num = startIndex + listItemData.Count;
		}
		else
		{
			listItemData = playerData.GetListMyItemDataByType(itemType);
			num = listItemData.Count;
		}
		if (selectItemIndex > num)
		{
			selectItemIndex = 0;
		}
		transContent.SimplePool(num, delegate(Transform item, int index)
		{
			if (index >= startIndex)
			{
				MyItemData myItemData = listItemData[index - startIndex];
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
				if (gItemDataById == null)
				{
					item.gameObject.SetActive(value: false);
				}
				else
				{
					Transform transform = item.FindChildByName("Button");
					Image component = item.FindChildByName("ImageIcon").GetComponent<Image>();
					Singleton<GDataManager>.Instance.LoadIcon(component, gItemDataById.icon);
					Button button = transform.GetComponent<Button>();
					Button.ButtonClickedEvent onClick = button.onClick;
					GameObject obj = item.Find("Background").gameObject;
					GameObject gameObject = item.Find("Checkmark").gameObject;
					obj.SetActive(selectItemIndex != index);
					gameObject.SetActive(selectItemIndex == index);
					Transform transform2 = item.Find("TextNum");
					transform2.gameObject.SetActive(myItemData.count > 1);
					if (myItemData.count > 1)
					{
						transform2.GetComponent<Text>().text = myItemData.count.ToString();
					}
					item.FindChildByName("TextTitle").GetComponent<Text>().text = gItemDataById.道具名;
					onClick.RemoveAllListeners();
					button.enabled = true;
					onClick.AddListener(delegate
					{
						button.enabled = false;
						selectItemIndex = index;
						ShowItem(selectItemType, selectItemIndex);
						button.enabled = true;
					});
					if (index == selectItemIndex)
					{
						ShowSelectData(gItemDataById, myItemData);
					}
				}
			}
		});
	}

	public void ShowSelectData(object obj, object obj2)
	{
		if (obj == null)
		{
			objs[0].gameObject.SetActive(value: false);
			return;
		}
		objs[0].gameObject.SetActive(value: true);
		string audio = null;
		if (obj is GItemData)
		{
			_ = (MyItemData)obj2;
			GItemData gItemData = (GItemData)obj;
			texts[1].text = gItemData.道具名;
			texts[2].text = gItemData.text;
			if (isGiveItem)
			{
				texts[3].text = "给予";
			}
			else
			{
				texts[3].text = gItemData.按钮文本;
			}
			audio = gItemData.按钮音效;
			Image component = images[0].GetComponent<Image>();
			Singleton<GDataManager>.Instance.LoadIcon(component, gItemData.icon);
		}
		else if (obj is GEquipData)
		{
			_ = (MyEuipData)obj2;
			GEquipData gEquipData = (GEquipData)obj;
			texts[1].text = gEquipData.道具名;
			texts[2].text = gEquipData.text;
			if (isGiveItem)
			{
				texts[3].text = "给予";
			}
			else
			{
				texts[3].text = gEquipData.按钮文本;
			}
			audio = gEquipData.按钮音效;
			Image component2 = images[0].GetComponent<Image>();
			Singleton<GDataManager>.Instance.LoadIcon(component2, gEquipData.icon);
		}
		string text = texts[3].text;
		bool flag = true;
		if (string.IsNullOrWhiteSpace(text) || text.Equals("0"))
		{
			flag = false;
		}
		buttons[0].gameObject.SetActive(flag);
		buttons[0].onClick.RemoveAllListeners();
		if (!flag)
		{
			return;
		}
		buttons[0].onClick.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(buttons[0]);
			if (isGiveItem)
			{
				if (giveName == null)
				{
					UIManager.Instance.ShowGetItemAddToList(null, $"策划 配置的给予道具id:{giveItemId} 不存在", 0L);
				}
				else
				{
					if (obj is GEquipData)
					{
						GEquipData obj3 = (GEquipData)obj;
						MyEuipData data = (MyEuipData)obj2;
						if (obj3.id != giveItemId)
						{
							UIManager.Instance.ShowGetItemAddToList(null, $"请给我:<color=yellow>{giveName}</color> 数量:{giveCount}", 0L);
							return;
						}
						playerData.RemoveItem(data);
					}
					else if (obj is GItemData)
					{
						MyItemData myItemData = (MyItemData)obj2;
						if (((GItemData)obj).id != giveItemId)
						{
							UIManager.Instance.ShowGetItemAddToList(null, "我不需要这个", 0L);
							return;
						}
						if (myItemData.count < giveCount)
						{
							UIManager.Instance.ShowGetItemAddToList(null, $"选择的数量不足:{giveCount}", 0L);
							return;
						}
						playerData.RemoveItem(myItemData, giveCount);
					}
					Action action = giveCallback;
					OnClose();
					action?.Invoke();
				}
			}
			else
			{
				List<MonsterData> partners = playerData.GetPartners();
				if (obj is GItemData)
				{
					MyItemData myItemData2 = (MyItemData)obj2;
					GItemData gItemData2 = (GItemData)obj;
					int canReadId = gItemData2.GetCanReadId();
					if (canReadId > 0)
					{
						ReadData readDataById = Singleton<GDataManager>.Instance.GetReadDataById(canReadId);
						if (readDataById != null)
						{
							UIManager.Instance.ShowRead(readDataById);
							return;
						}
					}
					switch (gItemData2.GetItemUseType())
					{
					case ItemUseType.SP:
					case ItemUseType.YueLi:
					case ItemUseType.silver:
					case ItemUseType.Sectcoin:
					{
						MonsterData monsterData = partners[0];
						PartnerAttribute partnerAttribute = playerData.GetPartnerAttribute(monsterData.id);
						UseItem(gItemData2.GetItemUse(), myItemData2, partnerAttribute, monsterData, 0);
						SoundManager.Instance.PlaySound(audio);
						return;
					}
					}
				}
				Transform transform = UIManager.Instance.OpenUI("UITipSelectPartner");
				if (!(transform == null))
				{
					transform.GetComponent<UITipSelectPartner>().Show(partners, UITipSelectPartner.ShowTypeSelectPartner.武学, delegate(MonsterData partnerData)
					{
						if (obj is GEquipData)
						{
							_ = (GEquipData)obj;
							_ = (MyEuipData)obj2;
						}
						else if (obj is GItemData)
						{
							SoundManager.Instance.PlaySound(audio);
							MyItemData myItemData3 = (MyItemData)obj2;
							GItemData gItemData3 = (GItemData)obj;
							PartnerAttribute partnerAttribute2 = playerData.GetPartnerAttribute(partnerData.id);
							UseItem(gItemData3.GetItemUse(), myItemData3, partnerAttribute2, partnerData, 0);
						}
					});
				}
			}
		});
	}

	public void UseItem(List<string> listUseItem, MyItemData myItemData, PartnerAttribute partnerAttribute, MonsterData partnerData, int index)
	{
		if (listUseItem == null)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "<color=red>使用效果填写错误</color>", 0L);
		}
		else if (index < listUseItem.Count)
		{
			string text = listUseItem[index];
			index++;
			if (string.IsNullOrEmpty(text) || text.Equals("0"))
			{
				UseItem(listUseItem, myItemData, partnerAttribute, partnerData, index);
				return;
			}
			string[] array = text.ToStringArray();
			int num = 0;
			if (array.Length > 1)
			{
				bool flag = false;
				if (Enum.TryParse<ItemUseType>(array[0], ignoreCase: true, out var result))
				{
					num = array[1].ToInt();
					switch (result)
					{
					case ItemUseType.HP:
					{
						MonsterData battlePartner2 = playerData.GetBattlePartner(partnerAttribute.id);
						if (num == 0)
						{
							num = battlePartner2.GetTotalHP();
						}
						GItemData gItemDataById2 = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
						if (num > 0 && partnerAttribute.hp == battlePartner2.GetTotalHP() && gItemDataById2 != null && gItemDataById2.GetItemUse().Count <= 1)
						{
							flag = false;
							UIManager.Instance.ShowGetItemAddToList(null, "<color=red>满血</color>不需要用药", 0L);
						}
						else
						{
							partnerAttribute.AddHP(num, battlePartner2.GetTotalHP());
							flag = true;
							UIManager.Instance.ShowGetItemAddToList(null, "<color=red>气血</color>", num);
						}
						break;
					}
					case ItemUseType.MP:
					{
						MonsterData battlePartner = playerData.GetBattlePartner(partnerAttribute.id);
						if (num == 0)
						{
							num = battlePartner.GetTotalMP();
						}
						GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
						if (num >= 0 && partnerAttribute.mp == battlePartner.GetTotalMP() && gItemDataById != null && gItemDataById.GetItemUse().Count <= 1)
						{
							flag = false;
							UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>满内力</color>不需要用药", 0L);
						}
						else
						{
							partnerAttribute.AddMP(num, battlePartner.GetTotalMP());
							flag = true;
							UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>内力</color>", num);
						}
						break;
					}
					case ItemUseType.SP:
						playerData.SP += num;
						flag = true;
						UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>精力</color>", num);
						break;
					case ItemUseType.Exp:
					{
						flag = true;
						MonsterData monsterData = playerData.GetPartners()[0];
						PartnerAttribute partnerAttribute2 = playerData.GetPartnerAttribute(monsterData.id);
						LevelUPData levelUPDataById = Singleton<GDataManager>.Instance.GetLevelUPDataById(partnerAttribute2.level);
						partnerAttribute2.EXP += num;
						UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>经验值</color>", num);
						if (levelUPDataById.EXP <= partnerAttribute2.EXP)
						{
							partnerAttribute2.LevelUp(0);
						}
						break;
					}
					case ItemUseType.YueLi:
						playerData.YueLi += num;
						flag = true;
						UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>阅历</color>", num);
						break;
					case ItemUseType.time:
						num = array[1].ToInt();
						flag = partnerAttribute.AddSpeed(num);
						if (flag)
						{
							UIManager.Instance.ShowGetItemAddToList(null, $"<color=yellow>加速</color><color=red>{num}分钟</color>", 0L);
						}
						else
						{
							UIManager.Instance.ShowGetItemAddToList(null, " 该角色未处于修炼疲劳中，<color=red>无需使用</color>", 0L);
						}
						break;
					case ItemUseType.buff:
						flag = false;
						UIManager.Instance.ShowGetItemAddToList(null, $"<color=yellow>buff</color>:{num} 未实现", 0L);
						break;
					case ItemUseType.skill:
					{
						flag = false;
						WuxueData wuxueData = Singleton<GDataManager>.Instance.GetWuxueData(num);
						if (wuxueData == null)
						{
							break;
						}
						bool flag2 = true;
						List<int> listCondition = wuxueData.GetListCondition();
						if (listCondition != null && listCondition.Count > 1)
						{
							WuxueZaoYiType wuxueZaoYiType = (WuxueZaoYiType)listCondition[0];
							if (partnerAttribute.GetWuXueZaoYi(listCondition[0] - 1) < listCondition[1])
							{
								flag2 = false;
								UIManager.Instance.ShowGetItemAddToList(null, $"需要<color=yellow>{wuxueZaoYiType.ToString()}造诣</color>{listCondition[1]}才可以学习", 0L);
							}
						}
						if (flag2)
						{
							flag = playerData.StudyWuXue(num, partnerAttribute.id);
						}
						break;
					}
					case ItemUseType.silver:
						flag = true;
						num = array[1].ToInt();
						playerData.sliver += num;
						UIManager.Instance.ShowGetItemAddToList("item/silver", $"<color=yellow>银子</color> +{num}文", 0L);
						break;
					case ItemUseType.Sectcoin:
						flag = true;
						num = array[1].ToInt();
						playerData.sectcoin += num;
						UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>门派贡献</color>", num);
						break;
					}
					if (flag)
					{
						UseItem(listUseItem, myItemData, partnerAttribute, partnerData, index);
					}
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>未知类型:" + array[0] + "</color>,找程序实现", 0L);
					UseItem(listUseItem, myItemData, partnerAttribute, partnerData, index);
				}
			}
			else
			{
				UseItem(listUseItem, myItemData, partnerAttribute, partnerData, index);
			}
		}
		else
		{
			myItemData.count--;
			if (myItemData.count < 1)
			{
				playerData.GetListMyItemData().Remove(myItemData);
			}
			ShowItem(selectItemType, selectItemIndex);
			EventSystem.Fire(EventName.OnUseItem, myItemData.itemId);
		}
	}

	public void OnClose()
	{
		UIManager.Instance.CloseUI("UIBag");
	}
}
