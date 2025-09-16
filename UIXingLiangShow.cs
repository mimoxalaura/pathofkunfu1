using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using GProject;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIXingLiangShow : ViewMonoBehaviour
{
	public List<Toggle> m_myAllToggle;

	[SerializeField]
	[BindField("bgImage/Xl/ScrollViewEquipList/Viewport/ContentEquipList/Item")]
	private GameObject m_listItem;

	[SerializeField]
	[BindField("bgImage/Xl/ScrollViewEquipList/Viewport/ContentEquipList")]
	private Transform m_list;

	[SerializeField]
	[BindField("XlTip")]
	private GameObject m_kongTip;

	[SerializeField]
	[BindField("bgImage/Xl/GetIYl")]
	private Transform m_wpItemTran;

	[SerializeField]
	[BindField("YinzI/show")]
	private Text m_yinZiText;

	[SerializeField]
	[BindField("bgImage/CloseBtn")]
	private Button m_closeBtn;

	[SerializeField]
	[BindField("bgImage/Xl/GetIWpBtn")]
	private Button m_getWpmBtn;

	[SerializeField]
	[BindField("bgImage/Xl/GetIYl/GetIYlBtn")]
	private Button m_getIYlBtn;

	[SerializeField]
	[BindField("bgImage/Xl/GetIYl/TextSurname/InputFieldName")]
	private InputField m_ylInputField;

	[SerializeField]
	[BindField("bgImage/SelectedList/Viewport/Item")]
	private GameObject m_listItem_select;

	[SerializeField]
	[BindField("bgImage/SelectedList/Viewport/Content")]
	private Transform m_list_select;

	[SerializeField]
	[BindField("bgImage/SelectedList/title")]
	private Transform m_list_select_title;

	[SerializeField]
	[BindField("bgImage/Xl/AddLove")]
	private Text m_addLoveTex;

	[SerializeField]
	[BindField("bgImage/Xl/AbandonNpc")]
	private Text m_abandonNpc;

	private List<GameObject> m_allObjList = new List<GameObject>();

	private string m_selectWpId = "";

	private IStealble m_selectWp;

	private List<IStealble> m_selectDatas = new List<IStealble>();

	private List<UIXingLiangShowItem> m_selectItems = new List<UIXingLiangShowItem>();

	private MyEuipData addEuip;

	private NPCData m_nPCData;

	private bool m_isNpc = true;

	private int m_itemType = 1;

	private NpcBackType m_NpcBackType;

	private Action<object> callback;

	private Action<bool> callback_result;

	private Func<object, bool> filter;

	private bool multi_select;

	private int maxSelected = 1;

	private int defaultItemType = 1;

	private string[] m_myTips = new string[4] { "请输入正确的银两数量", "选择的物品不存在", "求取的银两超过对面的上限", "赠送的银两超过上限" };

	private bool canCheckToggle = true;

	private static TipWinData currViewData;

	private bool firstToggle = true;

	public static UIXingLiangShow OpenView(TipWinData data)
	{
		currViewData = data;
		return UIManager.Instance.OpenUI<UIXingLiangShow>();
	}

	public static void CloseView()
	{
		currViewData = null;
		UIManager.Instance.CloseUI<UIXingLiangShow>();
	}

	public void SetUiData(TipWinData data)
	{
		m_nPCData = data.NpcData;
		m_isNpc = data.CansNum == 1f;
		m_itemType = (int)data.CansNum_1;
		m_NpcBackType = data.backType;
		callback = data.callback;
		callback_result = data.callback_result;
		filter = data.filter;
		defaultItemType = data.defaultItemType;
		maxSelected = data.maxSelected;
		multi_select = maxSelected > 1;
		m_selectDatas.Clear();
		m_selectItems.Clear();
		m_list_select.DestroyAllChild();
		firstToggle = true;
	}

	private void OnEnable()
	{
		if (currViewData == null)
		{
			Debug.LogError("UIXingLiangShow 界面数据异常");
			return;
		}
		SetUiData(currViewData);
		if (m_isNpc && m_nPCData == null)
		{
			return;
		}
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			int index = i;
			ButtonExtension.Get(m_myAllToggle[i]).RemoveAllClick().AddClick(delegate
			{
				OnToggleClick(m_myAllToggle[index], m_myAllToggle[index].isOn, index);
			});
		}
		m_getWpmBtn.gameObject.SetActive(m_itemType == 1 || m_NpcBackType == NpcBackType.Abandon);
		m_wpItemTran.gameObject.SetActive(m_itemType == 2);
		m_list_select_title.gameObject.SetActive(m_NpcBackType == NpcBackType.Give && multi_select);
		m_addLoveTex.gameObject.SetActive(!m_isNpc && m_NpcBackType != NpcBackType.Abandon);
		m_abandonNpc.gameObject.SetActive(m_NpcBackType == NpcBackType.Abandon);
		if (m_isNpc)
		{
			m_yinZiText.text = NumTool.GetGoldShow(m_nPCData.goldCoin);
		}
		else
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			m_yinZiText.text = NumTool.GetGoldShow(playerData.sliver);
		}
		OnToggleClick(m_myAllToggle[defaultItemType - 1], isOn: true, defaultItemType - 1);
		EventSystem.Bind(EventName.OnGiveItemNumChange, OnOnGiveItemNumChange);
	}

	private void OnDisable()
	{
		EventSystem.UnBind(EventName.OnGiveItemNumChange, OnOnGiveItemNumChange);
	}

	private void Start()
	{
		m_closeBtn.onClick.AddListener(OnBtnClose);
		m_getWpmBtn.onClick.AddListener(delegate
		{
			if (multi_select)
			{
				OnConfirmGive();
			}
			else if (string.IsNullOrEmpty(m_selectWpId))
			{
				UIManager.Instance.ShowGetItemAddToList(null, m_myTips[1], 0L);
			}
			else
			{
				MyItemData myItemData = null;
				if (m_nPCData != null)
				{
					myItemData = m_nPCData.GetMijiItem(m_selectWpId.ToInt());
				}
				if (myItemData == null)
				{
					myItemData = new MyItemData();
				}
				myItemData.itemId = int.Parse(m_selectWpId);
				myItemData.count = 1;
				myItemData.addEuip = addEuip;
				if (m_NpcBackType == NpcBackType.Rob)
				{
					EventSystem.Fire(EventName.OnRobRoleItemData, myItemData, m_nPCData);
				}
				else if (m_NpcBackType == NpcBackType.Record)
				{
					if (callback != null)
					{
						callback(myItemData);
					}
					else
					{
						EventSystem.Fire(EventName.OnRecordItem, myItemData);
					}
				}
				else if (m_NpcBackType == NpcBackType.Abandon)
				{
					callback?.Invoke(m_selectWp);
					CloseView();
				}
				else
				{
					EventSystem.Fire(EventName.OnGetNpcItemData, myItemData);
				}
			}
		});
		m_getIYlBtn.onClick.AddListener(delegate
		{
			if (string.IsNullOrEmpty(m_ylInputField.text))
			{
				UIManager.Instance.ShowGetItemAddToList(null, m_myTips[0], 0L);
			}
			else
			{
				long result = 0L;
				long.TryParse(m_ylInputField.text, out result);
				if (result == 0L)
				{
					UIManager.Instance.ShowGetItemAddToList(null, m_myTips[0], 0L);
				}
				else if (m_isNpc)
				{
					if (result > m_nPCData.goldCoin)
					{
						UIManager.Instance.ShowGetItemAddToList(null, m_myTips[2], 0L);
					}
					else if (m_NpcBackType == NpcBackType.Rob)
					{
						EventSystem.Fire(EventName.OnRobRoleYlData, result);
					}
					else
					{
						EventSystem.Fire(EventName.OnGetNpcYlData, result);
					}
				}
				else
				{
					PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
					if (result > playerData.sliver)
					{
						UIManager.Instance.ShowGetItemAddToList(null, m_myTips[3], 0L);
					}
					else
					{
						EventSystem.Fire(EventName.OnGiveRoleYlData, result);
					}
				}
			}
		});
	}

	private void OnOnGiveItemNumChange()
	{
		UpdateLoveAdd();
	}

	private void OnConfirmGive()
	{
		if (m_selectDatas.Count == 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("NPCGift_Empty"), 0L);
			return;
		}
		bool flag = true;
		foreach (IStealble selectData in m_selectDatas)
		{
			if (!m_nPCData.IsHateItem(selectData))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("NPCGift_AllHate"), 0L);
			return;
		}
		callback_result?.Invoke(obj: true);
		EventSystem.Fire(EventName.OnGiveRoleItemData, m_selectDatas, m_nPCData);
	}

	private void SetSelectable()
	{
	}

	private void AddSelectData(IStealble data)
	{
		if (!m_selectDatas.Contains(data))
		{
			if (m_selectDatas.Count >= maxSelected)
			{
				m_selectDatas.RemoveAt(0);
			}
			data.tempCount = 1;
			m_selectDatas.Add(data);
		}
		else
		{
			m_selectDatas.Remove(data);
		}
		UpdataSelectShow();
	}

	private void RemoveSelectData(IStealble data)
	{
		if (m_selectDatas.Contains(data))
		{
			m_selectDatas.Remove(data);
			UpdataSelectShow();
		}
	}

	private void UpdataSelectShow()
	{
		if (m_nPCData == null)
		{
			return;
		}
		for (int i = 0; i < m_allObjList.Count; i++)
		{
			UIXingLiangShowItem component = m_allObjList[i].GetComponent<UIXingLiangShowItem>();
			bool selectState = m_selectDatas.Contains(component.GetIStealbleData());
			component.SetSelectState(selectState);
		}
		for (int num = m_selectItems.Count - 1; num >= 0; num--)
		{
			UIXingLiangShowItem uIXingLiangShowItem = m_selectItems[num];
			if (!m_selectDatas.Contains(uIXingLiangShowItem.GetIStealbleData()))
			{
				UnityEngine.Object.Destroy(uIXingLiangShowItem.gameObject);
				m_selectItems.Remove(uIXingLiangShowItem);
			}
		}
		foreach (IStealble data in m_selectDatas)
		{
			if (!m_selectItems.Find((UIXingLiangShowItem d) => d.GetIStealbleData() == data))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_listItem_select);
				gameObject.transform.SetParent(m_list_select, worldPositionStays: false);
				UIXingLiangShowItem item = gameObject.GetComponent<UIXingLiangShowItem>();
				item.SetUiData(data, (int)data.GetConfType());
				if (data.GetCount() > 1)
				{
					item.SetActiveNumBtnRoot();
				}
				item.UpdateHateAndLike(m_nPCData);
				item.SetCommonTipDelay(1.5f);
				gameObject.SetActive(value: true);
				gameObject.name = data.GetConfId().ToString();
				gameObject.transform.FindChildByName("Button").GetComponent<Button>().onClick.AddListener(delegate
				{
					RemoveSelectData(data);
					m_selectItems.Remove(item);
				});
				m_selectItems.Add(item);
			}
		}
		UpdateLoveAdd();
	}

	private void UpdateLoveAdd()
	{
		if (m_nPCData != null)
		{
			int loveAddByGift = FunTool.GetLoveAddByGift(m_selectDatas, m_nPCData);
			m_addLoveTex.text = Singleton<LanguageManager>.Instance.GetTextByKey("NPCGift_AddLoveTip", loveAddByGift.ToString());
		}
	}

	public override void HandleEsc()
	{
		OnBtnClose();
	}

	private void OnBtnClose()
	{
		callback_result?.Invoke(obj: false);
		CloseView();
	}

	public void OnSubmit(int index)
	{
		OnToggleClick(m_myAllToggle[index], isOn: true, index);
	}

	private void OnToggleClick(Toggle toggle, bool isOn, int index)
	{
		if (!canCheckToggle)
		{
			return;
		}
		StartCoroutine(NoCheckBtn());
		m_selectWpId = "";
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
			if (isOn && index == i)
			{
				m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: true);
				if (m_isNpc)
				{
					MakeNpcItemList(i + 1);
				}
				else
				{
					MakeRoleItemList(i + 1);
				}
			}
		}
		UpdataSelectShow();
		firstToggle = false;
	}

	private IEnumerator NoCheckBtn()
	{
		canCheckToggle = false;
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			m_myAllToggle[i].GetComponent<Toggle>().interactable = false;
		}
		yield return new WaitForSeconds(0.3f);
		for (int j = 0; j < m_myAllToggle.Count; j++)
		{
			m_myAllToggle[j].GetComponent<Toggle>().interactable = true;
		}
		canCheckToggle = true;
	}

	private void MakeNpcItemList(int index)
	{
		_ = Singleton<GDataManager>.Instance.playerData;
		m_allObjList.ClearObjList();
		List<MyItemData> source = new List<MyItemData>();
		switch (index)
		{
		case 1:
		{
			List<MyEuipData> zbList = ((m_nPCData.listMyEuipData != null) ? m_nPCData.listMyEuipData.Where((MyEuipData d) => filter?.Invoke(d) ?? true).ToList() : new List<MyEuipData>());
			MakeEquipData(zbList, index);
			break;
		}
		case 2:
			source = GetNpcItem(m_nPCData, GProject.ItemType.药品);
			break;
		case 3:
			source = GetNpcItem(m_nPCData, GProject.ItemType.食物);
			break;
		case 5:
			source = GetNpcItem(m_nPCData, GProject.ItemType.秘籍);
			break;
		case 6:
			source = GetNpcItem(m_nPCData, GProject.ItemType.材料);
			break;
		case 7:
			source = GetNpcItem(m_nPCData, GProject.ItemType.任务);
			break;
		case 8:
			source = GetNpcItem(m_nPCData, GProject.ItemType.其他);
			break;
		case 4:
			source = GetNpcItem(m_nPCData, GProject.ItemType.艺能);
			break;
		}
		source = source.Where((MyItemData d) => filter?.Invoke(d) ?? true).ToList();
		CreaterLocalData(source, index).Forget();
		m_kongTip.gameObject.SetActive(m_allObjList.Count == 0);
	}

	private void MakeEquipData(List<MyEuipData> zbList, int index)
	{
		m_kongTip.gameObject.SetActive(zbList == null || zbList.Count == 0);
		if (zbList == null || zbList.Count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (MyEuipData zbItem in zbList)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_listItem);
			gameObject.transform.SetParent(m_list, worldPositionStays: false);
			UIXingLiangShowItem component = gameObject.GetComponent<UIXingLiangShowItem>();
			if ((bool)component)
			{
				component.SetUiData(zbItem, index);
				if (multi_select)
				{
					component.SetCommonTipDelay(1f);
				}
			}
			gameObject.SetActive(value: true);
			gameObject.name = zbItem.quipId.ToString();
			int objIndex = num;
			gameObject.transform.FindChildByName("Button").GetComponent<Button>().onClick.AddListener(delegate
			{
				if (multi_select)
				{
					AddSelectData(zbItem);
				}
				else
				{
					SetSelectObj(objIndex);
				}
			});
			m_allObjList.Add(gameObject);
			num++;
		}
	}

	private void MakeRoleItemList(int index)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_allObjList.ClearObjList();
		if (index == 1)
		{
			List<MyEuipData> zbList = playerData.listMyEuipData.Where((MyEuipData d) => filter?.Invoke(d) ?? true).ToList();
			MakeEquipData(zbList, index);
			if (!multi_select)
			{
				SetSelectObj(0);
			}
		}
		else
		{
			List<MyItemData> list = new List<MyItemData>();
			list = Singleton<PlayerDataManager>.Instance.GetListMyItemDataByType((ItemStyle)index, filter);
			CreaterLocalData(list, index).Forget();
		}
	}

	private async UniTask CreaterLocalData(List<MyItemData> myOtherItemList, int index)
	{
		int num = 0;
		for (int k = 0; k < myOtherItemList.Count; k++)
		{
			if (k % 10 == 0)
			{
				await this.DelayTime(0.05f);
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(m_listItem);
			gameObject.transform.SetParent(m_list, worldPositionStays: false);
			UIXingLiangShowItem component = gameObject.GetComponent<UIXingLiangShowItem>();
			MyItemData data = myOtherItemList[k];
			if ((bool)component)
			{
				component.SetUiData(data, index, m_NpcBackType == NpcBackType.Abandon);
				if (multi_select)
				{
					component.SetCommonTipDelay(1f);
				}
			}
			gameObject.SetActive(value: true);
			gameObject.name = data.itemId.ToString();
			int objIndex = k;
			gameObject.transform.FindChildByName("Button").GetComponent<Button>().onClick.AddListener(delegate
			{
				if (multi_select)
				{
					AddSelectData(data);
				}
				else
				{
					SetSelectObj(objIndex);
				}
			});
			m_allObjList.Add(gameObject);
			num = 1;
		}
		if (!multi_select)
		{
			SetSelectObj(0);
		}
		UpdataSelectShow();
		m_kongTip.gameObject.SetActive(num == 0);
	}

	private void SetSelectObj(int index)
	{
		addEuip = null;
		for (int i = 0; i < m_allObjList.Count; i++)
		{
			m_allObjList[i].GetComponent<UIXingLiangShowItem>().SetSelectState(index == i);
			if (index == i)
			{
				m_selectWpId = m_allObjList[i].name;
				m_selectWp = m_allObjList[i].GetComponent<UIXingLiangShowItem>().GetIStealbleData();
				addEuip = m_allObjList[i].GetComponent<UIXingLiangShowItem>().GetEuipData();
			}
		}
	}

	private List<MyItemData> GetNpcItem(NPCData npcData, GProject.ItemType itemType)
	{
		List<MyItemData> list = new List<MyItemData>();
		if (npcData.itemList != null)
		{
			foreach (int key in npcData.itemList.Keys)
			{
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(key);
				if (gItemDataById != null && gItemDataById.GetItemType() == itemType)
				{
					MyItemData myItemData = new MyItemData();
					myItemData.itemId = key;
					myItemData.count = npcData.itemList[key];
					list.Add(myItemData);
				}
			}
		}
		if (itemType == GProject.ItemType.秘籍 && npcData.miJiitemList != null)
		{
			for (int i = 0; i < npcData.miJiitemList.Count; i++)
			{
				list.Add(npcData.miJiitemList[i]);
			}
		}
		return list;
	}
}
