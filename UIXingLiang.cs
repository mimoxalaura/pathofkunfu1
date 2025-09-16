using System.Collections.Generic;
using System.Linq;
using Gamepad.GamepadEventSystem;
using Gamepad.Selectable;
using GProject;
using IEvent;
using Manager;
using PolyAndCode.UI;
using Rewired;
using UI.Shop.BatchSell;
using UI.UIComVideoContent;
using UI.UIRoleAttribute;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UIXingLiang : ViewMonoBehaviour, IRecyclableScrollRectDataSource
{
	public List<Toggle> m_myAllToggle;

	public List<GameObject> m_myAllObj;

	public List<UIEquipItem> m_myZbItemList;

	public GameObject m_mySkinItem;

	[SerializeField]
	[BindField("Item/Zb/ObjCharEquip/ImageEquipFrame/ScrollViewEquipList")]
	private RecyclableScrollRect _recyclableScrollRect;

	[SerializeField]
	[BindField("Item/Zb/ObjCharEquip/ImageEquipFrame/ScrollViewEquipList/Viewport/ContentEquipList/Item")]
	private GameObject m_listItem;

	[SerializeField]
	[BindField("Item/Zb/ObjCharEquip/ImageEquipFrame/ScrollViewEquipList/Viewport/ContentEquipList")]
	public Transform m_list;

	[SerializeField]
	[BindField("Item/Zb/BtnAttributeSelect")]
	private Button btnAttributeSelect;

	[SerializeField]
	[BindField("Item/Zb/BtnTypeSort")]
	private Button btnMJTypeSelect;

	[SerializeField]
	[BindField("XlTip")]
	private GameObject m_kongTip;

	[SerializeField]
	[BindField("YinzI/show")]
	private Text m_yinZiText;

	[SerializeField]
	[BindField("Item/Yp/YaoC_btn")]
	private Button m_buttonYaoC;

	[SerializeField]
	[BindField("Item/Yp/YaoV_btn")]
	private Button m_buttonYaoV;

	[SerializeField]
	[BindField("Item/Yp/YaoCItem")]
	private UIXingLiangItem m_buttonYaoCItem;

	[SerializeField]
	[BindField("Item/Yp/YaoVItem")]
	private UIXingLiangItem m_buttonYaoVItem;

	[SerializeField]
	[BindField("UsderBtn")]
	private Button m_usderBtn;

	[SerializeField]
	[BindField("UsderBtnY")]
	private Button m_usderBtnY;

	[SerializeField]
	[BindField("Xl/Item/Yp/YaoC/txt_YaoC")]
	private Text txt_YaoC;

	[SerializeField]
	[BindField("Xl/Item/Yp/YaoV/txt_YaoV")]
	private Text txt_YaoV;

	[SerializeField]
	[BindField("Item/BtnSort")]
	private Button m_buttonSort;

	[SerializeField]
	[BindField("Item/Yp/ShowTip")]
	private ButtonExtension btnShowTip;

	[SerializeField]
	[BindField("Trans_ToggleList")]
	private Transform Trans_toggleList;

	[FormerlySerializedAs("equipSubTypeUnelectList")]
	[SerializeField]
	private List<Sprite> equipSubTypeUnselectList;

	[FormerlySerializedAs("equipsubTypeSelectList")]
	[SerializeField]
	private List<Sprite> equipSubTypeSelectList;

	private GProject.EquipType? curSelectEquipSubType;

	private Dictionary<int, GProject.EquipType?> equipSubTypeMap;

	private List<Toggle> equipSubTypeToggleList;

	[SerializeField]
	private UIAttributeItem _uiAttributeItem;

	[SerializeField]
	private UIMJTypeSelect _uimjTypeSelect;

	private HashSet<int> attributeSet;

	private HashSet<string> typeSet;

	private int m_xlindex;

	private bool isYaoC;

	private bool isYaoV;

	private int m_cItemId;

	private int m_vItemId;

	private bool _mHasPlayer;

	private NPCData _mNpcData;

	private int _pageIndex;

	private PageContentViewData _pageViewData;

	private int sellSelectIndex;

	public static GameObject cvItemObj;

	private bool _replace;

	private bool isTip;

	private bool isMove;

	private int naviFrame;

	private Dictionary<int, UIXingLiangItem> allSelectItem = new Dictionary<int, UIXingLiangItem>();

	private List<MyItemData> myOtherItemList;

	private List<MyEuipData> listEquip;

	public override void OnAwake()
	{
		m_buttonYaoC.onClick.AddListener(delegate
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (_mHasPlayer)
			{
				playerData.yaoPinC = 0;
			}
			else
			{
				_mNpcData.yaoPinC = 0;
			}
			m_cItemId = 0;
			SetYaoPinCV();
		});
		m_buttonYaoV.onClick.AddListener(delegate
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (_mHasPlayer)
			{
				playerData.yaoPinV = 0;
			}
			else
			{
				_mNpcData.yaoPinV = 0;
			}
			m_vItemId = 0;
			SetYaoPinCV();
		});
		if (m_buttonSort != null)
		{
			m_buttonSort.onClick.RemoveAllListeners();
			m_buttonSort.onClick.AddListener(delegate
			{
				UIManager.Instance.EnableButtonFalse(m_buttonSort);
				SortList();
			});
		}
		attributeSet = new HashSet<int>();
		typeSet = new HashSet<string>();
		btnAttributeSelect.onClick.RemoveAllListeners();
		btnAttributeSelect.onClick.AddListener(UpdateItemByAttributeShow);
		btnMJTypeSelect.onClick.RemoveAllListeners();
		btnMJTypeSelect.onClick.AddListener(UpdateMjItemByTypeShow);
		for (int num = 0; num < m_myAllToggle.Count; num++)
		{
			int index = num;
			m_myAllToggle[num].onValueChanged.RemoveAllListeners();
			m_myAllToggle[num].onValueChanged.AddListener(delegate(bool isOn)
			{
				_pageIndex = index;
				OnToggleClick(isOn, index);
			});
		}
		_recyclableScrollRect.DataSource = this;
		equipSubTypeMap = new Dictionary<int, GProject.EquipType?>();
		equipSubTypeMap.Add(0, null);
		equipSubTypeMap.Add(1, GProject.EquipType.武器);
		equipSubTypeMap.Add(2, GProject.EquipType.项链);
		equipSubTypeMap.Add(3, GProject.EquipType.戒指);
		equipSubTypeMap.Add(4, GProject.EquipType.护甲);
		equipSubTypeMap.Add(5, GProject.EquipType.护臂);
		equipSubTypeMap.Add(6, GProject.EquipType.护腰);
		equipSubTypeMap.Add(7, GProject.EquipType.护腿);
		equipSubTypeMap.Add(8, GProject.EquipType.坠饰);
		equipSubTypeToggleList = new List<Toggle>();
		Trans_toggleList.SimplePool(9, delegate(Transform transItem, int num2)
		{
			transItem.gameObject.name = num2.ToString();
			Toggle toggle = transItem.GetComponent<Toggle>();
			Image component = transItem.Find("Tip1/Image").GetComponent<Image>();
			Image component2 = transItem.Find("Tip2/Image").GetComponent<Image>();
			component.sprite = equipSubTypeSelectList[num2];
			component2.sprite = equipSubTypeUnselectList[num2];
			toggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				toggle.GetComponent<ToggleItem>().SetTextShow(isOn);
				if (isOn)
				{
					curSelectEquipSubType = equipSubTypeMap[num2];
					MakeItemList(1);
				}
			});
			equipSubTypeToggleList.Add(toggle);
		});
		btnShowTip.RemoveAllListener().AddClick(delegate
		{
			UIVideoContent component = UIManager.Instance.OpenUI("UIComVideoContent").GetComponent<UIVideoContent>();
			if ((bool)component)
			{
				component.Play("YP");
			}
		});
	}

	public override void OnShow(ViewData data = null)
	{
		if (data != null)
		{
			_pageViewData = (PageContentViewData)data;
		}
		_pageIndex = 0;
		isTip = false;
		isMove = false;
		attributeSet.Clear();
		base.gameObject.SetActive(value: true);
		_mNpcData = _pageViewData.NpcData;
		_mHasPlayer = _pageViewData.NpcData == null;
		if (_mHasPlayer)
		{
			InitRedPoint();
			UpdateRedPoint();
		}
		else
		{
			for (int i = 0; i < m_myAllToggle.Count; i++)
			{
				GamePlaySingleton<RedPointManager>.Instance.RemoveRedPoint(m_myAllToggle[i].transform);
			}
		}
		SetYinZiShow();
		SetYaoPinCV();
		InitMyEquipData();
		UpdateSkinEquipData();
		SetPageState();
		OnToggleClick(isOn: true, _pageIndex);
		EventSystem.Bind<string>(EventName.OnUpEuipData, OnSelectUpEuipData);
		EventSystem.Bind<string>(EventName.OnDownEuipData, OnSelectDownEuipData);
		EventSystem.Bind<string>(EventName.OnXingLiangCV, OnSelectXingLiangCVData);
		EventSystem.Bind<UIXingLiangItem>(EventName.OnXingLiangZbShow, OnXingLiangZbShow);
		EventSystem.Bind<int>(EventName.OnUpSkinEquip, OnUpSkinEquip);
		EventSystem.Bind<int>(EventName.OnDownSkinEquip, OnDownSkinEquip);
		EventSystem.Bind(EventName.UpDataMiJi, OnUpDataMiJi);
		EventSystem.Bind(EventName.UpdateBagItem, OnUpdateBagItem);
		EventSystem.Bind<int>(EventName.OnUpdateScrollViewIndex, SetIndex);
		if (WordManager.Singleton.Open && (bool)base.transform.Find("Item/Zb/ObjAvatar/EquipTrans/2/Text"))
		{
			base.transform.Find("Item/Zb/ObjAvatar/EquipTrans/2/Text").GetComponent<Text>().text = "Weapon";
		}
	}

	public override void OnHide()
	{
		base.gameObject.SetActive(value: false);
		EventSystem.UnBind<string>(EventName.OnUpEuipData, OnSelectUpEuipData);
		EventSystem.UnBind<string>(EventName.OnDownEuipData, OnSelectDownEuipData);
		EventSystem.UnBind<string>(EventName.OnXingLiangCV, OnSelectXingLiangCVData);
		EventSystem.UnBind<UIXingLiangItem>(EventName.OnXingLiangZbShow, OnXingLiangZbShow);
		EventSystem.UnBind<int>(EventName.OnUpSkinEquip, OnUpSkinEquip);
		EventSystem.UnBind<int>(EventName.OnDownSkinEquip, OnDownSkinEquip);
		EventSystem.UnBind(EventName.UpDataMiJi, OnUpDataMiJi);
		EventSystem.UnBind(EventName.UpdateBagItem, OnUpdateBagItem);
		EventSystem.UnBind<int>(EventName.OnUpdateScrollViewIndex, SetIndex);
	}

	public void OnShowC()
	{
		if (!(cvItemObj == null))
		{
			isYaoC = true;
			isYaoV = false;
			OnSelectXingLiangCVData(cvItemObj.name);
		}
	}

	public void OnShowV()
	{
		if (!(cvItemObj == null))
		{
			isYaoC = false;
			isYaoV = true;
			OnSelectXingLiangCVData(cvItemObj.name);
		}
	}

	private void ChangeItemTypeUp(InputActionEventData actionEventData)
	{
		if (_pageIndex >= 0)
		{
			OnToggleClick(isOn: true, _pageIndex - 1);
		}
	}

	private void ChangeItemTypeDown(InputActionEventData actionEventData)
	{
		if (_pageIndex + 1 <= m_myAllToggle.Count)
		{
			OnToggleClick(isOn: true, _pageIndex + 1);
		}
	}

	private void GetAllSelectableItem()
	{
		SelectableItem[] componentsInChildren = base.transform.GetComponentsInChildren<SelectableItem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!GameEventManager.Instance.allSelectableItem.Contains(componentsInChildren[i]))
			{
				GameEventManager.Instance.allSelectableItem.Add(componentsInChildren[i]);
			}
		}
	}

	private void InitMyEquipData()
	{
		if (_mHasPlayer)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			for (int i = 0; i < playerData.myEuipList.Count; i++)
			{
				m_myZbItemList[i].SetUiData(i, playerData.myEuipList[i], ETipsOpenSource.MyBag, null, "upZb");
			}
		}
		else
		{
			if (_mNpcData == null)
			{
				return;
			}
			for (int j = 0; j < 8; j++)
			{
				if (_mNpcData.listEquip != null && _mNpcData.listEquip.Count > 0)
				{
					if (_mNpcData.listEquip.TryGetValue(j, out var value))
					{
						m_myZbItemList[j].SetUiData(j, value, ETipsOpenSource.MyBag, _mNpcData, "upZb");
					}
					else
					{
						m_myZbItemList[j].SetUiData(j, null, ETipsOpenSource.MyBag, _mNpcData, "upZb");
					}
				}
				else
				{
					m_myZbItemList[j].SetUiData(j, null, ETipsOpenSource.MyBag, _mNpcData, "upZb");
				}
			}
		}
	}

	private void OnSelectUpEuipData(string id)
	{
		if (m_xlindex != 1)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		MyEuipData euipDataByGuid = playerData.GetEuipDataByGuid(id);
		if (euipDataByGuid != null)
		{
			GProject.EquipType equipType = euipDataByGuid.itemConf.GetEquipType();
			Dictionary<int, MyEuipData> dictionary = (_mHasPlayer ? playerData.myEuipList : _mNpcData.listEquip);
			if (!_mHasPlayer)
			{
				int num = 0;
				num = euipDataByGuid.itemConf.等级限制 + euipDataByGuid.quality - 1;
				if (dictionary.ContainsKey((int)equipType) && dictionary[(int)equipType] != null)
				{
					int num2 = 0;
					GEquipData itemConf = dictionary[(int)equipType].itemConf;
					if (itemConf != null)
					{
						num2 = itemConf.等级限制 + dictionary[(int)equipType].quality - 1;
					}
					num -= num2;
				}
				_mNpcData.PlayerLove(num);
			}
			if (playerData.listMyEuipData.Contains(euipDataByGuid))
			{
				playerData.listMyEuipData.Remove(euipDataByGuid);
			}
			if (dictionary.ContainsKey((int)equipType))
			{
				if (dictionary[(int)equipType] != null)
				{
					playerData.listMyEuipData.Add(dictionary[(int)equipType]);
				}
				dictionary[(int)equipType] = euipDataByGuid;
			}
			else
			{
				dictionary.Add((int)equipType, euipDataByGuid);
			}
			m_myZbItemList[(int)equipType].SetUiData((int)equipType, euipDataByGuid, ETipsOpenSource.MyBag, _mNpcData, "upZb");
		}
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isShow = false;
		tipsShowContect.m_myData = (_mHasPlayer ? null : _mNpcData);
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
		GameEventManager.Instance.SetSelectGameObject(m_myAllToggle[m_xlindex - 1].gameObject);
		listEquip = playerData.GetAllMyEuip(curSelectEquipSubType);
		UpdateEquipAttributeShow(SetScrollViewIndex());
	}

	private void OnSelectDownEuipData(string id)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		MyEuipData euipDataByGuid = playerData.GetEuipDataByGuid(id);
		if (euipDataByGuid != null)
		{
			int equipType = (int)euipDataByGuid.itemConf.GetEquipType();
			m_myZbItemList[equipType].SetUiData(equipType, null, ETipsOpenSource.MyBag, _mHasPlayer ? null : _mNpcData);
			if (_mNpcData != null)
			{
				int num = euipDataByGuid.itemConf.等级限制 + euipDataByGuid.quality - 1;
				_mNpcData.PlayerLove(-num);
			}
			EventSystem.Fire(EventName.PlaySound, "12012");
			GameEventManager.Instance.SetSelectGameObject(m_myAllToggle[m_xlindex - 1].gameObject);
			listEquip = playerData.GetAllMyEuip(curSelectEquipSubType);
			UpdateEquipAttributeShow(SetScrollViewIndex());
		}
	}

	private void UpdateSkinEquipData()
	{
		UISkinEquipItem component = m_mySkinItem.GetComponent<UISkinEquipItem>();
		int skinID = (_mHasPlayer ? Singleton<GDataManager>.Instance.playerData.MSkinEquipID : _mNpcData.MSkinEquipID);
		component.InitSkinData(skinID, _mNpcData);
	}

	private void OnUpSkinEquip(int skinID)
	{
		if (!Singleton<GDataManager>.Instance.allSkinEquipConfig.TryGetValue(skinID, out var value))
		{
			return;
		}
		UISkinEquipItem component = m_mySkinItem.GetComponent<UISkinEquipItem>();
		if (component == null)
		{
			return;
		}
		int num = (_mHasPlayer ? Singleton<GDataManager>.Instance.playerData.MSkinEquipID : _mNpcData.MSkinEquipID);
		MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.listMyItemData.Find((MyItemData v) => v.itemId.Equals(skinID));
		if (myItemData != null)
		{
			Singleton<GDataManager>.Instance.playerData.RemoveItem(myItemData);
		}
		if (num != 0)
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(num);
			if (gItemDataById != null)
			{
				MyItemData myItemData2 = Singleton<GDataManager>.Instance.playerData.GetMyItemData(num);
				if (myItemData2 == null)
				{
					myItemData2 = new MyItemData
					{
						itemId = gItemDataById.id,
						count = 1
					};
					Singleton<GDataManager>.Instance.playerData.AddItem(myItemData2);
				}
				else
				{
					Singleton<GDataManager>.Instance.playerData.AddItem(gItemDataById.id, 1L);
				}
			}
		}
		component.InitSkinData(skinID, _mNpcData);
		Dictionary<CreateRoleBodyDataStyle, int> dictionary = new Dictionary<CreateRoleBodyDataStyle, int>();
		dictionary.Add((CreateRoleBodyDataStyle)(value.SkinPlace - 1), value.SkinStyle);
		Singleton<PlayerDataManager>.Instance.SetOutfit(new OutfitData
		{
			npc = _mNpcData,
			outfitValue = dictionary
		});
		myOtherItemList = Singleton<PlayerDataManager>.Instance.GetListMyItemDataByType((ItemStyle)m_xlindex);
		SortAttribute();
		GameEventManager.Instance.SetSelectGameObject(m_myAllToggle[m_xlindex - 1].gameObject);
	}

	private void OnDownSkinEquip(int skinID)
	{
		UISkinEquipItem component = m_mySkinItem.GetComponent<UISkinEquipItem>();
		if (!(component == null))
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (playerData.listMyItemData == null)
			{
				playerData.listMyItemData = new List<MyItemData>();
			}
			if (playerData.listMyItemData.Find((MyItemData data) => data.itemId == skinID) == null)
			{
				MyItemData myItemData = new MyItemData();
				myItemData.itemId = skinID;
				myItemData.count = 1;
				playerData.listMyItemData.Add(myItemData);
			}
			else
			{
				playerData.AddItem(skinID, 1L);
			}
			component.InitSkinData(0, _mNpcData);
			Singleton<PlayerDataManager>.Instance.SetOutfit(new OutfitData
			{
				outfitUp = false,
				npc = _mNpcData,
				outfitValue = null
			});
			myOtherItemList = Singleton<PlayerDataManager>.Instance.GetListMyItemDataByType((ItemStyle)m_xlindex);
			SortAttribute();
			GameEventManager.Instance.SetSelectGameObject(m_myAllToggle[m_xlindex - 1].gameObject);
		}
	}

	private void MakeItemList(int index, int viewSelect = 0)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_xlindex = index;
		sellSelectIndex = viewSelect;
		int num = 0;
		switch (index)
		{
		case 1:
		{
			List<MyEuipData> allMyEuip = playerData.GetAllMyEuip(curSelectEquipSubType);
			if (attributeSet.Count > 0)
			{
				listEquip = allMyEuip.Where((MyEuipData data) => attributeSet.Contains(data.itemConf.等级限制)).ToList();
			}
			else
			{
				listEquip = allMyEuip;
			}
			num = listEquip.Count;
			break;
		}
		case 5:
		{
			List<MyItemData> listMyItemDataByType = Singleton<PlayerDataManager>.Instance.GetListMyItemDataByType(ItemStyle.Item_Mj);
			myOtherItemList = ((typeSet.Count == 0) ? listMyItemDataByType : listMyItemDataByType.Where((MyItemData data) => typeSet.Contains(data.itemConf.附属名) || typeSet.Contains(data.itemConf.类型)).ToList());
			num = myOtherItemList.Count;
			break;
		}
		default:
			myOtherItemList = Singleton<PlayerDataManager>.Instance.GetListMyItemDataByType((ItemStyle)index);
			num = myOtherItemList.Count;
			break;
		}
		m_kongTip.SetActive(num == 0);
		SortAttribute(viewSelect);
	}

	private void UpdateItemByAttributeShow()
	{
		GameEventManager.Instance.CopySelectToTempList();
		_uiAttributeItem.gameObject.SetActive(value: true);
		_uiAttributeItem.RefreshUI(attributeSet, delegate
		{
			GameEventManager.Instance.CopySelectToList();
			GameEventManager.Instance.SetSelectGameObject(m_myAllToggle[0].gameObject);
			UpdateEquipAttributeShow();
		});
	}

	private void UpdateMjItemByTypeShow()
	{
		GameEventManager.Instance.CopySelectToTempList();
		_uimjTypeSelect.gameObject.SetActive(value: true);
		_uimjTypeSelect.RefreshUI(typeSet, delegate
		{
			GameEventManager.Instance.CopySelectToList();
			GameEventManager.Instance.SetSelectGameObject(m_myAllToggle[4].gameObject);
			UpdateMjTypeShow();
		});
	}

	private void UpdateEquipAttributeShow(int defalutSelectIndex = 0)
	{
		List<MyEuipData> allMyEuip = Singleton<GDataManager>.Instance.playerData.GetAllMyEuip(curSelectEquipSubType);
		listEquip = ((attributeSet.Count == 0) ? allMyEuip : allMyEuip.Where((MyEuipData data) => attributeSet.Contains(data.itemConf.等级限制)).ToList());
		m_kongTip.SetActive(listEquip.Count == 0);
		SortAttribute(defalutSelectIndex);
	}

	private void UpdateMjTypeShow()
	{
		if (m_xlindex == 5)
		{
			List<MyItemData> listMyItemDataByType = Singleton<PlayerDataManager>.Instance.GetListMyItemDataByType(ItemStyle.Item_Mj);
			myOtherItemList = ((typeSet.Count == 0) ? listMyItemDataByType : listMyItemDataByType.Where((MyItemData data) => typeSet.Contains(data.itemConf.附属名) || typeSet.Contains(data.itemConf.类型)).ToList());
			m_kongTip.SetActive(myOtherItemList.Count == 0);
			SortAttribute();
		}
	}

	private void SortAttribute(int defalutSelect = 0)
	{
		if (m_xlindex == 1)
		{
			if (listEquip.Count > 0)
			{
				listEquip = (from data in listEquip
					orderby data.itemConf.等级限制 descending, data.quality descending
					select data).ToList();
			}
		}
		else if (myOtherItemList.Count > 0)
		{
			if (m_xlindex == 2)
			{
				myOtherItemList = (from data in myOtherItemList
					orderby data.itemConf.等级限制 descending, data.quality descending
					select data).ToList();
			}
			else
			{
				myOtherItemList = myOtherItemList.OrderByDescending((MyItemData data) => data.quality).ToList();
			}
		}
		_recyclableScrollRect.ReloadData();
		_recyclableScrollRect.ScrollToIndex(defalutSelect);
	}

	private void OnSelectXingLiangCVData(string id)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int id2 = Singleton<GDataManager>.Instance.dicItemDataAll.Values.ToList().Find((GItemData v) => v.道具名.Equals(id)).id;
		if (id2 == 0)
		{
			return;
		}
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(id2);
		if (gItemDataById == null)
		{
			return;
		}
		int useLimit = gItemDataById.GetUseLimit();
		if ((_mHasPlayer ? playerData.attribute : _mNpcData.attribute) < useLimit)
		{
			AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(useLimit);
			if (jingjieData != null)
			{
				string itemName = $"需要达到{jingjieData.name}境界方可以使用";
				UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
			}
		}
		else if (isYaoC)
		{
			if (_mHasPlayer)
			{
				playerData.yaoPinC = id2;
				if (playerData.yaoPinV == id2)
				{
					playerData.yaoPinV = 0;
				}
			}
			else
			{
				_mNpcData.yaoPinC = id2;
				if (_mNpcData.yaoPinV == id2)
				{
					_mNpcData.yaoPinV = 0;
				}
			}
			SetYaoPinCV();
		}
		else
		{
			if (!isYaoV)
			{
				return;
			}
			if (_mHasPlayer)
			{
				playerData.yaoPinV = id2;
				if (playerData.yaoPinC == id2)
				{
					playerData.yaoPinC = 0;
				}
			}
			else
			{
				_mNpcData.yaoPinV = id2;
				if (_mNpcData.yaoPinC == id2)
				{
					_mNpcData.yaoPinC = 0;
				}
			}
			SetYaoPinCV();
		}
	}

	private void SetYaoPinCV()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_myAllObj[1].SetActive(_mHasPlayer);
		m_buttonYaoCItem.gameObject.SetActive(value: false);
		m_buttonYaoVItem.gameObject.SetActive(value: false);
		int num = (_mHasPlayer ? playerData.yaoPinC : _mNpcData.yaoPinC);
		int num2 = (_mHasPlayer ? playerData.yaoPinV : _mNpcData.yaoPinV);
		if (num != 0)
		{
			MyItemData myItemData = playerData.GetMyItemData(num);
			if (myItemData != null)
			{
				m_buttonYaoCItem.gameObject.SetActive(value: true);
				m_buttonYaoCItem.SetUiData(myItemData, 2, _isXingLiang: true, ETipsOpenSource.MyBag);
				m_cItemId = myItemData.itemId;
			}
		}
		if (num2 != 0)
		{
			MyItemData myItemData2 = playerData.GetMyItemData(num2);
			if (myItemData2 != null)
			{
				m_buttonYaoVItem.gameObject.SetActive(value: true);
				m_buttonYaoVItem.SetUiData(myItemData2, 2, _isXingLiang: true, ETipsOpenSource.MyBag);
				m_vItemId = myItemData2.itemId;
			}
		}
		txt_YaoC.text = Singleton<GDataManager>.Instance.infoSettingData.icon1;
		txt_YaoV.text = Singleton<GDataManager>.Instance.infoSettingData.icon2;
	}

	public void OnCPointerEnter()
	{
		isYaoC = true;
		isYaoV = false;
		if (m_buttonYaoCItem.gameObject.activeSelf)
		{
			TipsShowContect tipsShowContect = new TipsShowContect();
			tipsShowContect.m_itemStyle = 2;
			tipsShowContect.m_itemId = m_cItemId;
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(m_cItemId);
			if (gItemDataById != null)
			{
				tipsShowContect.m_title = gItemDataById.道具名;
				tipsShowContect.m_content = gItemDataById.text;
			}
			m_buttonYaoC.GetComponent<CommonTips>().SetUiData(tipsShowContect).ShowTip();
		}
	}

	public void OnCPointerExit()
	{
		isYaoC = false;
		m_buttonYaoC.GetComponent<CommonTips>().ClearUiData();
	}

	public void OnVPointerEnter()
	{
		isYaoC = false;
		isYaoV = true;
		if (m_buttonYaoVItem.gameObject.activeSelf)
		{
			TipsShowContect tipsShowContect = new TipsShowContect();
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(m_vItemId);
			tipsShowContect.m_itemStyle = 2;
			tipsShowContect.m_itemId = m_vItemId;
			if (gItemDataById != null)
			{
				tipsShowContect.m_title = gItemDataById.道具名;
				tipsShowContect.m_content = gItemDataById.text;
			}
			m_buttonYaoV.GetComponent<CommonTips>().SetUiData(tipsShowContect).ShowTip();
		}
	}

	public void OnVPointerExit()
	{
		isYaoV = false;
		m_buttonYaoV.GetComponent<CommonTips>().ClearUiData();
	}

	public bool GetActiveBySelect()
	{
		if (_uiAttributeItem.gameObject.activeInHierarchy || _uimjTypeSelect.gameObject.activeInHierarchy)
		{
			return true;
		}
		return false;
	}

	private void OnXingLiangZbShow(UIXingLiangItem uiItem)
	{
		for (int i = 0; i < m_list.childCount; i++)
		{
			m_list.GetChild(i).GetComponent<UIXingLiangItem>().SetEquipData(isShow: false);
		}
		uiItem.SetEquipData(isShow: true);
	}

	private void OnUpDataMiJi()
	{
		MakeItemList(5, SetScrollViewIndex());
		GameEventManager.Instance.SetSelectGameObject(m_myAllToggle[m_xlindex - 1].gameObject);
	}

	private void OnUpdateBagItem()
	{
		MakeItemList(m_xlindex, SetScrollViewIndex());
		GameEventManager.Instance.SetSelectGameObject(m_myAllToggle[m_xlindex - 1].gameObject);
	}

	private void Navigation(RectTransform target)
	{
	}

	private void SetIndex(int index)
	{
		sellSelectIndex = index;
	}

	private int SetScrollViewIndex()
	{
		int result = sellSelectIndex;
		if (sellSelectIndex == GetItemCount() - 1)
		{
			result = ((GetItemCount() != 0) ? (sellSelectIndex - 1) : 0);
		}
		return result;
	}

	private void SetPageState()
	{
		m_myAllToggle[3].gameObject.SetActive(_mHasPlayer);
		m_myAllToggle[6].gameObject.SetActive(_mHasPlayer);
	}

	private void OnToggleClick(bool isOn, int index)
	{
		Trans_toggleList.gameObject.SetActive(index == 0);
		if (index == 0)
		{
			equipSubTypeToggleList[0].isOn = true;
		}
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			m_myAllObj[i].SetActive(value: false);
			m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
			if (isOn && index == i)
			{
				m_myAllObj[0].SetActive(value: true);
				if (i == 1 && _mHasPlayer)
				{
					m_myAllObj[1].SetActive(value: true);
				}
				m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: true);
				btnAttributeSelect.gameObject.SetActive(i == 0);
				MakeItemList(i + 1);
				btnMJTypeSelect.gameObject.SetActive(index + 1 == 5);
			}
		}
	}

	public void SortList()
	{
		if (m_xlindex == 1)
		{
			if (listEquip == null || listEquip.Count == 0)
			{
				return;
			}
			listEquip = Singleton<GDataManager>.Instance.playerData.GetAllMyEuip(curSelectEquipSubType);
			if (listEquip != null && listEquip.Count > 0)
			{
				listEquip.ForEach(delegate(MyEuipData data)
				{
					Singleton<PlayerDataManager>.Instance.RemoveItemRed(data.guid);
				});
			}
			UpdateEquipAttributeShow();
		}
		else
		{
			myOtherItemList = Singleton<PlayerDataManager>.Instance.GetListMyItemDataByType((ItemStyle)m_xlindex);
			if (myOtherItemList == null || myOtherItemList.Count == 0)
			{
				return;
			}
			if (myOtherItemList != null && myOtherItemList.Count > 0)
			{
				myOtherItemList.ForEach(delegate(MyItemData data)
				{
					Singleton<PlayerDataManager>.Instance.RemoveItemRed(data._guid);
				});
			}
			if (m_xlindex != 5)
			{
				SortAttribute();
				return;
			}
			UpdateMjTypeShow();
		}
		Singleton<PlayerDataManager>.Instance.UpdateItemTypeRed(m_xlindex);
	}

	private void SetYinZiShow()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		long num = (_mHasPlayer ? playerData.sliver : _mNpcData.goldCoin);
		m_yinZiText.text = NumTool.GetGoldShow(num);
	}

	private void InitRedPoint()
	{
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			GamePlaySingleton<RedPointManager>.Instance.AddRedPoint((ERedPointID)(3 + i), m_myAllToggle[i].transform, ERedPointID.MainXingLiang, 40f, 40f);
		}
	}

	public void UpdateRedPoint()
	{
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed((ERedPointID)(3 + i));
		}
	}

	public int GetItemCount()
	{
		if (m_xlindex == 1)
		{
			if (listEquip != null)
			{
				return listEquip.Count;
			}
			return 0;
		}
		if (myOtherItemList != null)
		{
			return myOtherItemList.Count;
		}
		return 0;
	}

	public void SetCell(ICell cell, int index)
	{
		UIXingLiangItem uIXingLiangItem = cell as UIXingLiangItem;
		if (!uIXingLiangItem)
		{
			return;
		}
		if (m_xlindex == 1)
		{
			uIXingLiangItem.name = listEquip[index].itemConf.道具名;
			int myLv = ((!_mHasPlayer) ? _mNpcData.attribute : FunTool.GetAttributeOnUpEquip());
			uIXingLiangItem.SetSellIndex = index;
			uIXingLiangItem.SetUiData(listEquip[index], m_xlindex, _isXingLiang: true, ETipsOpenSource.MyBag, myLv, _mNpcData, isUse: true, delegate
			{
				sellSelectIndex = index;
			});
		}
		else
		{
			uIXingLiangItem.SetSellIndex = index;
			uIXingLiangItem.name = myOtherItemList[index].itemConf.道具名;
			uIXingLiangItem.SetUiData(myOtherItemList[index], m_xlindex, _isXingLiang: true, ETipsOpenSource.MyBag, _mHasPlayer ? Singleton<GDataManager>.Instance.playerData.attribute : _mNpcData.attribute, _mHasPlayer ? null : _mNpcData, isUse: true, delegate
			{
				sellSelectIndex = index;
			});
		}
		if (isMove)
		{
			allSelectItem.TryAdd(index, uIXingLiangItem);
		}
	}
}
