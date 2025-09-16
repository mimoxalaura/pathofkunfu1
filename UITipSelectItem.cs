using System;
using System.Collections.Generic;
using System.Linq;
using GProject;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UITipSelectItem : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	private Transform _transform;

	private MonsterData monsterData;

	private PartnerAttribute partnerAttribute;

	private PlayerData playerData;

	private Toggle toggleSelect;

	private void Awake()
	{
		_transform = base.transform;
	}

	private void OnDestroy()
	{
	}

	public void ShowItemType(GProject.ItemType itemType)
	{
		switch (itemType)
		{
		}
	}

	public void ShowByItemUseType(ItemUseType itemUseType, MonsterData monsterData, PartnerAttribute partnerAttribute)
	{
		string strUseType = itemUseType.ToString();
		ShowByString(strUseType, monsterData, partnerAttribute);
	}

	public void ShowByString(string strUseType, MonsterData _monsterData, PartnerAttribute _partnerAttribute)
	{
		toggleSelect = null;
		monsterData = _monsterData;
		partnerAttribute = _partnerAttribute;
		playerData = Singleton<GDataManager>.Instance.playerData;
		GItemData tempItemData = null;
		List<MyItemData> listItemData = playerData.GetListMyItemData().Where(delegate(MyItemData itemData)
		{
			tempItemData = Singleton<GDataManager>.Instance.GetGItemDataById(itemData.itemId);
			return tempItemData != null && !string.IsNullOrEmpty(tempItemData.使用效果) && tempItemData.使用效果.Contains(strUseType, StringComparison.CurrentCultureIgnoreCase);
		}).ToList();
		transforms[0].SimplePool(listItemData.Count, delegate(Transform trans, int index)
		{
			MyItemData myItemData2 = listItemData[index];
			GItemData itemData = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData2.itemId);
			Transform transform = trans.Find("Button");
			Image component = trans.Find("ImageIcon").GetComponent<Image>();
			Singleton<GDataManager>.Instance.LoadIcon(component, itemData.icon);
			Toggle toggle = trans.Find("Toggle").GetComponent<Toggle>();
			toggle.isOn = false;
			if (toggleSelect == null)
			{
				toggleSelect = toggle;
				toggleSelect.isOn = true;
			}
			Button button = transform.GetComponent<Button>();
			Button.ButtonClickedEvent onClick = button.onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				UIManager.Instance.EnableButtonFalse(button);
				if (toggleSelect != null)
				{
					toggleSelect.isOn = false;
				}
				toggleSelect = toggle;
				toggleSelect.isOn = true;
				ShowSelectData(myItemData2, itemData);
			});
			Transform transform2 = trans.Find("TextNum");
			transform2.gameObject.SetActive(myItemData2.count > 1);
			if (myItemData2.count > 1)
			{
				transform2.GetComponent<Text>().text = myItemData2.count.ToString();
			}
			trans.Find("TextTitle").GetComponent<Text>().text = itemData.道具名;
		});
		if (listItemData.Count > 0)
		{
			MyItemData myItemData = listItemData[0];
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
			ShowSelectData(myItemData, gItemDataById);
		}
		else
		{
			OnClose();
			UIManager.Instance.ShowGetItemAddToList(null, "行囊中没有该类型物品", 0L);
		}
	}

	public Button GetBtnItemFirst()
	{
		return transforms[0].GetChild(0).Find("Button").GetComponent<Button>();
	}

	public Button GetBtnUse()
	{
		return buttons[0];
	}

	public void UseItem(List<string> listUseItem, MyItemData myItemData)
	{
		if (listUseItem.Count <= 0)
		{
			return;
		}
		string text = listUseItem[0];
		listUseItem.RemoveAt(0);
		if (string.IsNullOrEmpty(text) || text.Equals("0"))
		{
			UseItem(listUseItem, myItemData);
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
					MonsterData battlePartner2 = playerData.GetBattlePartner(this.partnerAttribute.id);
					if (num == 0)
					{
						num = battlePartner2.GetTotalHP();
					}
					GItemData gItemDataById2 = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
					if (num > 0 && this.partnerAttribute.hp == battlePartner2.GetTotalHP() && gItemDataById2 != null && gItemDataById2.GetItemUse().Count <= 1)
					{
						flag = false;
						UIManager.Instance.ShowGetItemAddToList(null, "<color=red>满血</color>不需要用药", 0L);
					}
					else
					{
						this.partnerAttribute.AddHP(num, battlePartner2.GetTotalHP());
						flag = true;
						UIManager.Instance.ShowGetItemAddToList(null, "<color=red>气血</color>", num);
					}
					break;
				}
				case ItemUseType.MP:
				{
					MonsterData battlePartner = playerData.GetBattlePartner(this.partnerAttribute.id);
					if (num == 0)
					{
						num = battlePartner.GetTotalMP();
					}
					GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
					if (num >= 0 && this.partnerAttribute.mp == battlePartner.GetTotalMP() && gItemDataById != null && gItemDataById.GetItemUse().Count <= 1)
					{
						flag = false;
						UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>满内力</color>不需要用药", 0L);
					}
					else
					{
						this.partnerAttribute.AddMP(num, battlePartner.GetTotalMP());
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
					UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>经验值</color>", num);
					MonsterData monsterData = playerData.GetPartners()[0];
					PartnerAttribute partnerAttribute = playerData.GetPartnerAttribute(monsterData.id);
					LevelUPData levelUPDataById = Singleton<GDataManager>.Instance.GetLevelUPDataById(partnerAttribute.level);
					partnerAttribute.EXP += num;
					if (levelUPDataById.EXP <= partnerAttribute.EXP)
					{
						partnerAttribute.LevelUp(0);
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
					flag = this.partnerAttribute.AddSpeed(num);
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
					UIManager.Instance.ShowGetItemAddToList(null, $"<color=yellow>buff</color>:{num}", 0L);
					break;
				case ItemUseType.skill:
					flag = playerData.StudyWuXue(num, this.partnerAttribute.id);
					if (!flag)
					{
					}
					break;
				case ItemUseType.silver:
					flag = true;
					num = array[1].ToInt();
					playerData.sliver += array[1].ToInt();
					UIManager.Instance.ShowGetItemAddToList("item/silver", $"<color=yellow>银子</color> +{num}文", 0L);
					break;
				case ItemUseType.Sectcoin:
					flag = true;
					num = array[1].ToInt();
					playerData.sectcoin += num;
					UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>门派贡献</color>", num);
					break;
				}
				if (flag && listUseItem.Count > 0)
				{
					UseItem(listUseItem, myItemData);
					return;
				}
				OnClose();
				if (flag)
				{
					myItemData.count--;
					if (myItemData.count < 1)
					{
						playerData.GetListMyItemData().Remove(myItemData);
					}
					EventSystem.Fire(EventName.OnUseItem, myItemData.itemId);
				}
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>未知类型:" + array[0] + "</color>,找程序实现", 0L);
				UseItem(listUseItem, myItemData);
			}
		}
		else
		{
			UseItem(listUseItem, myItemData);
		}
	}

	public void ShowSelectData(MyItemData myItemData, GItemData itemData)
	{
		texts[1].text = itemData.道具名;
		texts[2].text = itemData.text;
		texts[3].text = itemData.按钮文本;
		string audio = itemData.按钮音效;
		Image component = images[0].GetComponent<Image>();
		Singleton<GDataManager>.Instance.LoadIcon(component, itemData.icon);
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
			buttons[0].enabled = false;
			if (!string.IsNullOrEmpty(audio) && !audio.Equals("0"))
			{
				SoundManager.Instance.PlaySound(audio);
			}
			List<string> itemUse = itemData.GetItemUse();
			if (itemUse != null && itemUse.Count > 0)
			{
				UseItem(new List<string>(itemUse), myItemData);
			}
			buttons[0].enabled = true;
		});
	}

	public void OnClose()
	{
		toggleSelect = null;
		UIManager.Instance.CloseUI("UITipSelectItem");
	}
}
