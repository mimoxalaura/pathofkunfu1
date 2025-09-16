using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IEvent;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class UIModLocalMain : ViewMonoBehaviour
{
	public enum FilterState
	{
		All,
		Active,
		UnActive,
		Max
	}

	[SerializeField]
	[BindField("Bg/center/btnClose")]
	[Tooltip("关闭按钮")]
	public Button btn_closeView;

	[SerializeField]
	[BindField("Bg/center/btn_clearAll")]
	public Button btn_clearAll;

	[SerializeField]
	[BindField("Bg/center/btn_filter")]
	public Button btn_filter;

	[SerializeField]
	[BindField("Bg/center/modList/Scroll View/Viewport/Content")]
	public Transform tran_modList;

	[SerializeField]
	[BindField("Bg/center/currView/content")]
	public GameObject go_currModView;

	[SerializeField]
	[BindField("Bg/center/currView/content/border/Image")]
	public Image img_currIcon;

	[SerializeField]
	[BindField("Bg/center/currView/content/name")]
	public Text txt_currName;

	[SerializeField]
	[BindField("Bg/center/currView/content/author")]
	public Text txt_currAuthor;

	[SerializeField]
	[BindField("Bg/center/currView/content/tags")]
	public Text txt_currTags;

	[SerializeField]
	[BindField("Bg/center/currView/content/Scroll View/Viewport/Content/desc")]
	public Text txt_currDesc;

	[SerializeField]
	[BindField("Bg/center/currView/content/state")]
	public Text txt_currState;

	[SerializeField]
	[BindField("Bg/center/currView/content/contentSize")]
	public Text txt_currContentSize;

	[SerializeField]
	[BindField("Bg/center/currView/content/weblink")]
	public Transform tran_weblink;

	[SerializeField]
	[BindField("Bg/center/currView/content/btn_del")]
	public Button btn_del;

	[SerializeField]
	[BindField("Bg/center/currView/content/id")]
	public Text txt_currId;

	[SerializeField]
	[BindField("Bg/center/modList/Scroll View/Viewport/Content")]
	public DragDropContent dragDropContent;

	[SerializeField]
	[BindField("Bg/center/btn_import")]
	public Button btn_import;

	[SerializeField]
	[BindField("Bg/center/currView/content/btn_del_exportMod")]
	public Button btn_del_exportMod;

	public FilterState currFilterState;

	private List<WorkshopItemInfo> CurrWorkshopItemInfos = new List<WorkshopItemInfo>();

	private static UGCQueryHandle_t queryRequest;

	public static UIModLocalMain OpenView()
	{
		UIModLocalItem.currSelectItem = null;
		return UIManager.Instance.OpenUI<UIModLocalMain>().GetComponent<UIModLocalMain>();
	}

	public static void CloseView()
	{
		if (queryRequest != UGCQueryHandle_t.Invalid)
		{
			SteamUGC.ReleaseQueryUGCRequest(queryRequest);
		}
		UIManager.Instance.CloseUI<UIModLocalMain>(destroy: true);
	}

	private void Awake()
	{
		UpdateBtnFilter();
		btn_closeView.onClick.AddListener(OnClickBtnClose);
		btn_clearAll.onClick.AddListener(OnClickBtnClearAll);
		btn_filter.onClick.AddListener(OnClickBtnFilter);
		btn_del.onClick.AddListener(OnClickBtnUnsubscribe);
		btn_del_exportMod.onClick.AddListener(OnClickBtnDelExportMod);
		btn_import.onClick.AddListener(OnClickBtnImport);
		ButtonExtension.Get(tran_weblink).AddClick(OnClickWebLink);
		DragDropContent obj = dragDropContent;
		obj.OnDragDrop = (Action<int, int>)Delegate.Remove(obj.OnDragDrop, new Action<int, int>(OnContentListDragDrop));
		DragDropContent obj2 = dragDropContent;
		obj2.OnDragDrop = (Action<int, int>)Delegate.Combine(obj2.OnDragDrop, new Action<int, int>(OnContentListDragDrop));
	}

	private void OnEnable()
	{
		tran_modList.gameObject.SetActive(value: false);
		go_currModView.SetActive(value: false);
		RequireData();
		EventSystem.Bind<List<WorkshopItemInfo>>(EventName.ModLocal_OnQueryAllMyWorkshopItemsDetail, OnReceiveData);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<List<WorkshopItemInfo>>(EventName.ModLocal_OnQueryAllMyWorkshopItemsDetail, OnReceiveData);
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus)
		{
			RequireData();
		}
	}

	private void RequireData()
	{
		if (!SteamManager.Initialized)
		{
			queryRequest = UGCQueryHandle_t.Invalid;
			List<WorkshopItemInfo> currExportModList = MonoSingleton<ModProjManager>.Instance.GetCurrExportModList();
			currExportModList.Sort(delegate(WorkshopItemInfo a, WorkshopItemInfo b)
			{
				if (a == b)
				{
					return 0;
				}
				int modActiveOrder = MonoSingleton<ModActiveManager>.Instance.GetModActiveOrder(a.m_nPublishedFileId);
				int modActiveOrder2 = MonoSingleton<ModActiveManager>.Instance.GetModActiveOrder(b.m_nPublishedFileId);
				return (modActiveOrder > modActiveOrder2) ? 1 : (-1);
			});
			OnReceiveData(currExportModList);
		}
		else
		{
			queryRequest = MonoSingleton<SteamWorkshop>.Instance.ReqAllMySubscribeSteamWorkshopItemsDetail();
		}
	}

	private void OnReceiveData(List<WorkshopItemInfo> workshopItemInfos)
	{
		CurrWorkshopItemInfos = workshopItemInfos;
		currFilterState = FilterState.All;
		UpdateBtnFilter();
		UpdateModLocalListShow();
		tran_modList.gameObject.SetActive(value: true);
	}

	private void OnClickBtnClose()
	{
		CloseView();
	}

	private void OnClickBtnClearAll()
	{
		if (CurrWorkshopItemInfos.Count == 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "当前未订阅任何模组", 0L);
			return;
		}
		foreach (WorkshopItemInfo currWorkshopItemInfo in CurrWorkshopItemInfos)
		{
			currWorkshopItemInfo.SetModActiveState(state: false);
		}
		UpdateModLocalListShow();
	}

	private void OnClickBtnFilter()
	{
		currFilterState++;
		if (currFilterState == FilterState.Max)
		{
			currFilterState = FilterState.All;
		}
		UpdateModLocalListFilter();
		UpdateBtnFilter();
		dragDropContent.enabled = currFilterState == FilterState.All;
	}

	private void UpdateBtnFilter()
	{
		for (int i = 0; i < btn_filter.transform.childCount; i++)
		{
			btn_filter.transform.GetChild(i).gameObject.SetActive(i == (int)currFilterState);
		}
	}

	private void UpdateModLocalListFilter()
	{
		UIModLocalItem[] componentsInChildren = tran_modList.GetComponentsInChildren<UIModLocalItem>(includeInactive: true);
		foreach (UIModLocalItem uIModLocalItem in componentsInChildren)
		{
			if (uIModLocalItem.GetInfo() != null)
			{
				bool flag = uIModLocalItem.GetInfo().IsModActive();
				bool flag2 = currFilterState == FilterState.All || (flag ? (currFilterState == FilterState.Active) : (currFilterState == FilterState.UnActive));
				bool flag3 = CurrWorkshopItemInfos.Contains(uIModLocalItem.GetInfo());
				uIModLocalItem.SetActive(flag2 && flag3);
			}
		}
	}

	private void OnContentListDragDrop(int start, int end)
	{
		if (start != end)
		{
			int count = CurrWorkshopItemInfos.Count;
			if (start >= count || end >= count)
			{
				Debug.LogError($"对话内容长度异常{start}/{end}, count:{count}");
			}
			else
			{
				EventSystem.Fire(EventName.ModLocal_OnActiveOrderUpdate, start, end);
			}
		}
	}

	private void UpdateModLocalListShow()
	{
		UIModLocalItem.currSelectItem = null;
		tran_modList.SimplePool(CurrWorkshopItemInfos.Count, delegate(Transform tran, int index)
		{
			WorkshopItemInfo workshopItemInfo = CurrWorkshopItemInfos[index];
			tran.GetComponent<UIModLocalItem>().SetInfo(this, workshopItemInfo, index);
		});
	}

	public void UpdateCurrSelectModView()
	{
		UIModLocalItem item = UIModLocalItem.currSelectItem;
		if (item == null)
		{
			go_currModView.SetActive(value: false);
			return;
		}
		go_currModView.SetActive(value: true);
		WorkshopItemInfo info = item.GetInfo();
		btn_del_exportMod.gameObject.SetActive(info.isExportMod);
		btn_del.gameObject.SetActive(!info.isExportMod);
		tran_weblink.gameObject.SetActive(!info.isExportMod);
		txt_currName.text = info.m_rgchTitle;
		txt_currDesc.text = info.m_rgchDescription;
		txt_currContentSize.text = info.m_sTotalFilesSize;
		txt_currId.text = $"ID:{info.m_nPublishedFileId}";
		txt_currAuthor.text = info.GetKeyValueTag("Author");
		txt_currTags.text = info.GetKeyValueTag("tags");
		PublishedFileId_t loadingId = info.m_nPublishedFileId;
		if (info.isExportMod && !FileUtil.IsExistsFile(info.GetPreviewImageUrl()))
		{
			img_currIcon.sprite = null;
			return;
		}
		MonoSingleton<ModResManager>.Instance.LoadWorkshopItemPreviewSprite(info.GetPreviewImageUrl(), delegate(Sprite sprite)
		{
			if (!(loadingId != info.m_nPublishedFileId) && !(item != UIModLocalItem.currSelectItem) && !(img_currIcon == null))
			{
				img_currIcon.sprite = sprite;
			}
		});
	}

	private void OnClickBtnUnsubscribe()
	{
		UIModLocalItem currSelectItem = UIModLocalItem.currSelectItem;
		if (!(currSelectItem == null))
		{
			WorkshopItemInfo info = currSelectItem.GetInfo();
			UIManager.Instance.ShowUI<UITip>().ShowTip("", "确定不再订阅该模组：" + info.m_rgchTitle + "？", delegate
			{
				MonoSingleton<SteamWorkshop>.Instance.ReqUnsubscribeItemWorkshopItem(info.m_nPublishedFileId);
			}, null);
		}
	}

	private void OnClickWebLink()
	{
		UIModLocalItem currSelectItem = UIModLocalItem.currSelectItem;
		if (!(currSelectItem == null))
		{
			currSelectItem.GetInfo().GoToSteamPage();
		}
	}

	private void OnClickBtnImport()
	{
		string text = SteamHelper.SelectWinModPackageFile("请选择想要导入的外部模组包文件（.modpkg)");
		if (!string.IsNullOrEmpty(text))
		{
			DoModPackageImport(text).Forget();
		}
	}

	private void OnClickBtnDelExportMod()
	{
		UIModLocalItem currSelectItem = UIModLocalItem.currSelectItem;
		if (!(currSelectItem == null))
		{
			WorkshopItemInfo info = currSelectItem.GetInfo();
			UIManager.Instance.ShowUI<UITip>().ShowTip("", "确定删除该本地模组：" + info.m_rgchTitle + "？", delegate
			{
				DoExportModRemove(info);
			}, null);
		}
	}

	private async UniTaskVoid DoModPackageImport(string pkgFile)
	{
		await MonoSingleton<ModProjManager>.Instance.ImportModPackage(pkgFile);
		RequireData();
	}

	private void DoExportModRemove(WorkshopItemInfo info)
	{
		MonoSingleton<ModProjManager>.Instance.DelExportMod(info);
		UpdateCurrSelectModView();
		RequireData();
	}
}
