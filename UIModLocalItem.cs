using IEvent;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class UIModLocalItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("name")]
	public Text txt_name;

	[SerializeField]
	[BindField("state")]
	public Text txt_state;

	[SerializeField]
	[BindField("enable")]
	public Toggle toggle_active;

	[SerializeField]
	[BindField("border/Image")]
	public Image img_icon;

	[SerializeField]
	[BindField("select")]
	public GameObject go_select;

	[SerializeField]
	[BindField("order")]
	public GameObject go_order;

	[SerializeField]
	[BindField("btn_orderUp")]
	public Button btn_orderUp;

	[SerializeField]
	[BindField("btn_orderDown")]
	public Button btn_orderDown;

	public static UIModLocalItem currSelectItem;

	private WorkshopItemInfo workshopItemInfo;

	private UIModLocalMain view;

	private RectTransform scrollContent;

	public UIModLocalItem SetInfo(UIModLocalMain view, WorkshopItemInfo workshopItemInfo, int index)
	{
		this.view = view;
		this.workshopItemInfo = workshopItemInfo;
		scrollContent = base.transform.parent.GetComponent<RectTransform>();
		UpdateShow();
		if (index == 0)
		{
			Select();
		}
		UpdateSelectState();
		return this;
	}

	public WorkshopItemInfo GetInfo()
	{
		return workshopItemInfo;
	}

	private void UpdateShow()
	{
		txt_name.text = workshopItemInfo.ugcInfo.m_rgchTitle;
		if (workshopItemInfo.isExportMod && !FileUtil.IsExistsFile(workshopItemInfo.GetPreviewImageUrl()))
		{
			img_icon.sprite = null;
		}
		else
		{
			img_icon.sprite = MonoSingleton<SteamEntry>.Instance.previewImageLoadingSprite;
			PublishedFileId_t loadingId = workshopItemInfo.m_nPublishedFileId;
			MonoSingleton<ModResManager>.Instance.LoadWorkshopItemPreviewSprite(workshopItemInfo.GetPreviewImageUrl(), delegate(Sprite sprite)
			{
				if (!(loadingId != workshopItemInfo.m_nPublishedFileId) && img_icon != null)
				{
					img_icon.sprite = sprite;
				}
			});
		}
		UpdateModActiveState(isInit: true);
	}

	private void Start()
	{
		go_order.SetActive(value: false);
		ButtonExtension.Get(base.transform).AddClick(OnClick);
		ButtonExtension.Get(base.transform).AddEnter(OnEnter);
		ButtonExtension.Get(base.transform).AddExit(OnExit);
		toggle_active.onValueChanged.AddListener(SetModActiveState);
		btn_orderUp.onClick.AddListener(OnClickOrderUp);
		btn_orderDown.onClick.AddListener(OnClickOrderDown);
	}

	private void OnEnable()
	{
		EventSystem.Bind<PublishedFileId_t>(EventName.ModLocal_OnUnSubscribeWorkshopItem, OnUnSubscribeWorkshopItem);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<PublishedFileId_t>(EventName.ModLocal_OnUnSubscribeWorkshopItem, OnUnSubscribeWorkshopItem);
	}

	private void OnClick()
	{
		Select();
	}

	private void OnEnter()
	{
		UpdateOrderBtn();
	}

	private void OnExit()
	{
		go_order.SetActive(value: false);
	}

	private void UpdateOrderBtn()
	{
		go_order.SetActive(view.currFilterState == UIModLocalMain.FilterState.All);
		btn_orderUp.gameObject.SetActive(base.transform.GetSiblingIndex() != 0);
		btn_orderDown.gameObject.SetActive(base.transform.GetSiblingIndex() != base.transform.parent.childCount - 1);
	}

	private void OnClickOrderUp()
	{
		int siblingIndex = base.transform.GetSiblingIndex();
		int num = Mathf.Clamp(siblingIndex - 1, 0, base.transform.parent.childCount);
		base.transform.SetSiblingIndex(num);
		if (scrollContent.localPosition.y >= 0f)
		{
			scrollContent.AddLocalPositionY(-155f);
		}
		UpdateOrderBtn();
		EventSystem.Fire(EventName.ModLocal_OnActiveOrderUpdate, siblingIndex, num);
	}

	private void OnClickOrderDown()
	{
		int siblingIndex = base.transform.GetSiblingIndex();
		int num = Mathf.Clamp(siblingIndex + 1, 0, base.transform.parent.childCount);
		base.transform.SetSiblingIndex(num);
		if (scrollContent.localPosition.y <= scrollContent.sizeDelta.y)
		{
			scrollContent.AddLocalPositionY(155f);
		}
		UpdateOrderBtn();
		EventSystem.Fire(EventName.ModLocal_OnActiveOrderUpdate, siblingIndex, num);
	}

	public void UpdateModActiveState(bool isInit)
	{
		bool flag = workshopItemInfo.IsModActive();
		if (isInit)
		{
			toggle_active.SetIsOnWithoutNotify(flag);
		}
		else
		{
			toggle_active.isOn = flag;
		}
		txt_state.text = (flag ? "启用" : "禁用");
		txt_state.color = (flag ? new Color(0f, 0.5f, 0f, 1f) : new Color(0.3f, 0.3f, 0.3f, 1f));
	}

	public void SetModActiveState(bool state)
	{
		workshopItemInfo.SetModActiveState(state);
		UpdateModActiveState(isInit: false);
		UpdateOrderBtn();
	}

	public void Select()
	{
		if (!(currSelectItem == this))
		{
			UIModLocalItem uIModLocalItem = currSelectItem;
			currSelectItem = this;
			UpdateSelectState();
			uIModLocalItem?.UpdateSelectState();
			view.UpdateCurrSelectModView();
		}
	}

	public void UpdateSelectState()
	{
		SetSelectState(currSelectItem == this);
	}

	public void SetSelectState(bool state)
	{
		go_select.SetActive(state);
	}

	public void SetActive(bool active)
	{
		if (!active && currSelectItem == this)
		{
			currSelectItem = null;
			SetSelectState(state: false);
			view.UpdateCurrSelectModView();
		}
		base.gameObject.SetActive(active);
	}

	private void OnUnSubscribeWorkshopItem(PublishedFileId_t publishedFileId)
	{
		if (!(workshopItemInfo.ugcInfo.m_nPublishedFileId != publishedFileId))
		{
			SetActive(active: false);
			Object.Destroy(base.gameObject);
		}
	}
}
