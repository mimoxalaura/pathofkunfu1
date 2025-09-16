using Common;
using IEvent;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class UIModProjInfoItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("name")]
	public Text txt_name;

	[SerializeField]
	[BindField("image")]
	public Image img_icon;

	[SerializeField]
	[BindField("desc")]
	public Text txt_desc;

	[SerializeField]
	[BindField("btn_del")]
	public Button btn_del;

	[SerializeField]
	[BindField("btn_openFolder")]
	public Button btn_openFolder;

	public Sprite defaultPreviewSprite;

	private ModProjShortInfo info;

	public UIModProjInfoItem SetInfo(ModProjShortInfo _info)
	{
		info = _info;
		UpdateShow();
		CheckRemoteUGCInfo();
		return this;
	}

	private void UpdateShow()
	{
		if (info != null)
		{
			txt_name.text = info.name.Replace("\n", string.Empty);
			txt_desc.text = info.desc.Replace("\n", string.Empty);
			img_icon.gameObject.SetActive(info.IsPublished());
		}
	}

	private void UpdatePreviewImageShow()
	{
		string modProjPreviewImagePath = MonoSingleton<ModProjManager>.Instance.GetModProjPreviewImagePath(info);
		if (!FileUtil.IsExistsFile(modProjPreviewImagePath))
		{
			img_icon.sprite = defaultPreviewSprite;
			return;
		}
		MonoSingleton<ModResManager>.Instance.LoadSprite(modProjPreviewImagePath, delegate(Sprite sprite)
		{
			img_icon.sprite = sprite;
		});
	}

	private void Awake()
	{
		if (defaultPreviewSprite == null)
		{
			defaultPreviewSprite = img_icon.sprite;
		}
	}

	private void OnDestory()
	{
	}

	private void Start()
	{
		btn_del.gameObject.SetActive(value: false);
		btn_openFolder.gameObject.SetActive(value: false);
		btn_del.onClick.AddListener(OnClickBtnDel);
		btn_openFolder.onClick.AddListener(OnClickBtnOpenFolder);
		ButtonExtension.Get(base.transform).AddClick(OnClick);
		ButtonExtension.Get(base.transform).AddEnter(OnEnter);
		ButtonExtension.Get(base.transform).AddExit(OnExit);
	}

	private void OnEnable()
	{
		UpdateShow();
		EventSystem.Bind<ModProjShortInfo>(EventName.ModProj_OnChangeInfo, OnChangeInfo);
		EventSystem.Bind<SteamUGCDetails_t, UGCQueryHandle_t>(EventName.ModLocal_OnQuerySingleWorkshopItemDetail, OnQueryUGCDetail);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<ModProjShortInfo>(EventName.ModProj_OnChangeInfo, OnChangeInfo);
		EventSystem.UnBind<SteamUGCDetails_t, UGCQueryHandle_t>(EventName.ModLocal_OnQuerySingleWorkshopItemDetail, OnQueryUGCDetail);
	}

	private void OnEnter()
	{
		btn_del.gameObject.SetActive(value: true);
		btn_openFolder.gameObject.SetActive(value: true);
		txt_name.resizeTextForBestFit = true;
		txt_desc.resizeTextForBestFit = true;
	}

	private void OnExit()
	{
		btn_del.gameObject.SetActive(value: false);
		btn_openFolder.gameObject.SetActive(value: false);
		txt_name.resizeTextForBestFit = false;
		txt_desc.resizeTextForBestFit = false;
	}

	private void OnClick()
	{
		UIModProjEditor.OpenView(info);
	}

	private void OnClickBtnDel()
	{
		string modProjPath = MonoSingleton<ModProjManager>.Instance.GetModProjPath(info);
		string workshopItemIdStr = info.GetWorkshopItemIdStr();
		UIManager.Instance.ShowUI<UITip>().ShowTip("删除确认", "一旦删除将无法恢复，是否删除模组工程：" + info.name + "？\n 模组目录：" + modProjPath + " \n 创意工坊Id:" + workshopItemIdStr, DoDel, null);
	}

	private void OnClickBtnOpenFolder()
	{
		string modProjPath = MonoSingleton<ModProjManager>.Instance.GetModProjPath(info);
		if (!FileUtil.IsExistsDirectory(modProjPath))
		{
			UIManager.Instance.ShowGetItemAddToList(null, "该文件夹不存在 " + modProjPath + ", 请刷新界面", 0L);
		}
		else
		{
			OpenDialogDir.OpenWinFolder(modProjPath);
		}
	}

	private void OnChangeInfo(ModProjShortInfo _info)
	{
		if (!(_info.guid != info.guid) || !(_info.guid_old != info.guid))
		{
			UpdateShow();
		}
	}

	private void DoDel()
	{
		if (base.transform.GetSiblingIndex() > 0)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			base.gameObject.SetActive(value: false);
		}
		MonoSingleton<ModProjManager>.Instance.DelModProj(info);
	}

	private void CheckRemoteUGCInfo()
	{
		if (info.IsPublished())
		{
			MonoSingleton<SteamWorkshop>.Instance.ReqQuerySingleWorkshopItemDetail(info);
		}
	}

	private void OnQueryUGCDetail(SteamUGCDetails_t detail, UGCQueryHandle_t handle)
	{
		if (detail.m_eResult == EResult.k_EResultFileNotFound && handle == info.currUGCQueryHandle)
		{
			info.workshopItemId = PublishedFileId_t.Invalid;
			UpdateShow();
		}
	}
}
