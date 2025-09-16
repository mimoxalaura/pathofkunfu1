using System;
using System.Collections;
using Common;
using Cysharp.Threading.Tasks;
using IEvent;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class UIModProjEditor : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Bg/btnClose")]
	[Tooltip("关闭按钮")]
	public Button btn_closeView;

	[SerializeField]
	[BindField("Bg/blockMask")]
	public GameObject go_blockMask;

	[SerializeField]
	[BindField("Bg/center/buttons/btn_save")]
	[Tooltip("保存按钮")]
	public Button btn_save;

	[SerializeField]
	[BindField("Bg/center/buttons/btn_publish")]
	[Tooltip("发布按钮")]
	public Button btn_publish;

	[SerializeField]
	[BindField("Bg/center/buttons/btn_copyTo")]
	[Tooltip("导出按钮")]
	public Button btn_copy;

	[SerializeField]
	[BindField("Bg/center/buttons/btn_test")]
	[Tooltip("测试按钮")]
	public Button btn_test;

	[SerializeField]
	[BindField("Bg/center/shortInfo/Name/input")]
	public InputField input_name;

	[SerializeField]
	[BindField("Bg/center/shortInfo/Tags/input")]
	public InputField input_tags;

	[SerializeField]
	[BindField("Bg/winPublish/Bg/center/content/Version/input")]
	public InputField input_version;

	[SerializeField]
	[BindField("Bg/winPublish/Bg/center/content/Log/input")]
	public InputField input_changeNote;

	[SerializeField]
	[BindField("Bg/winPublish/Bg/center/content/Visibility")]
	public Toggle toggle_privatePublish;

	[SerializeField]
	[BindField("Bg/winPublish/Bg/center/content/OpenSource")]
	public Toggle toggle_openSource;

	[SerializeField]
	[BindField("Bg/center/shortInfo/Desc/input")]
	public InputField input_desc;

	[SerializeField]
	[BindField("Bg/center/shortInfo/Preview/border/image")]
	public Image img_preview;

	[SerializeField]
	[BindField("Bg/center/shortInfo/Preview/border")]
	public Image img_previewBorder;

	[SerializeField]
	[BindField("Bg/center/SteamItemId/Text")]
	public Text tex_workItemId;

	[SerializeField]
	[BindField("Bg/projPath")]
	public Text tex_projPath;

	[SerializeField]
	[BindField("Bg/center/content/item_avatar")]
	[Tooltip("角色立绘")]
	public Button btn_modItem_avatar;

	[SerializeField]
	[BindField("Bg/center/content/item_task")]
	[Tooltip("任务")]
	public Button btn_modItem_task;

	[SerializeField]
	[BindField("Bg/center/content/item_world")]
	[Tooltip("开放世界")]
	public Button btn_modItem_world;

	[SerializeField]
	[BindField("Bg/winPublish")]
	public GameObject go_publishWin;

	[SerializeField]
	[BindField("Bg/winPublish/Bg/btnClose")]
	public Button btn_publishWinHide;

	[SerializeField]
	[BindField("Bg/winPublish/Bg/center/btn_Ok")]
	public Button btn_publishConfirm;

	[SerializeField]
	[BindField("Bg/winPublish/Bg/center/blockMask")]
	public GameObject go_publishWinMask;

	[SerializeField]
	[BindField("Bg/winPublish/Bg/center/blockMask/state")]
	public UIModProjPublishProgressBar m_publishPross;

	[SerializeField]
	[BindField("Bg/winExport")]
	public GameObject go_exporthWin;

	[SerializeField]
	[BindField("Bg/winExport/Bg/btnClose")]
	public Button btn_exportWinHide;

	[SerializeField]
	[BindField("Bg/winExport/Bg/center/btn_copy")]
	public Button btn_export_copy;

	[SerializeField]
	[BindField("Bg/winExport/Bg/center/btn_mod")]
	public Button btn_export_mod;

	[SerializeField]
	[BindField("Bg/winExport/Bg/center/blockMask")]
	public GameObject go_exportWinMask;

	public static ModProjShortInfo currModProjInfo;

	private Coroutine co_publishSafeEnd;

	public static UIModProjEditor OpenView(ModProjShortInfo info)
	{
		MonoSingleton<ModActiveManager>.Instance.SetDirty();
		MonoSingleton<ModResManager>.Instance.ClearModRes();
		currModProjInfo = info;
		try
		{
			currModProjInfo.LoadModables();
		}
		catch (Exception ex)
		{
			string text = "error 模组读取出错，请确保项目文件完整性";
			Debug.LogError(text + ex.Message);
			UIManager.Instance.ShowGetItemAddToList(null, text, 0L);
			return null;
		}
		UIModProjEditor uIModProjEditor = UIManager.Instance.OpenUI<UIModProjEditor>();
		UIModProjMain.CloseView();
		return uIModProjEditor.GetComponent<UIModProjEditor>();
	}

	public static void CloseView()
	{
		EventSystem.Fire(EventName.ModProj_OnChangeInfo, currModProjInfo);
		currModProjInfo.ReleaseModables();
		currModProjInfo = null;
		MonoSingleton<ModActiveManager>.Instance.SetDirty();
		UIManager.Instance.CloseUI<UIModProjEditor>();
		UIModEditor_Avatar.CloseView(destory: true);
		UIModProjMain.OpenView();
	}

	private void Awake()
	{
		btn_closeView.onClick.AddListener(OnClickBtnClose);
		btn_publishWinHide.onClick.AddListener(OnClickBtnPublishHide);
		btn_save.onClick.AddListener(OnClickBtnSave);
		btn_publish.onClick.AddListener(OnClickBtnPublish);
		btn_test.onClick.AddListener(OnClickBtnTest);
		btn_publishConfirm.onClick.AddListener(OnClickBtnPublishConfirm);
		btn_copy.onClick.AddListener(OnClickBtnCopy);
		btn_exportWinHide.onClick.AddListener(OnClickBtnExportHide);
		btn_export_copy.onClick.AddListener(OnClickBtnExport_Copy);
		btn_export_mod.onClick.AddListener(OnClickBtnExport_Mod);
		input_name.onEndEdit.AddListener(OnReName);
		input_tags.onEndEdit.AddListener(OnReTags);
		input_desc.onEndEdit.AddListener(OnReDesc);
		input_version.onEndEdit.AddListener(OnReVersion);
		input_changeNote.onEndEdit.AddListener(OnReChangeNote);
		ButtonExtension.Get(img_previewBorder).AddClick(OnClickPreviewImage);
		ButtonExtension.Get(tex_projPath).AddClick(OnClickProjPath);
		ButtonExtension.Get(tex_workItemId).AddClick(OnClickWorkItemId);
		btn_modItem_avatar.onClick.AddListener(OnClickBtnModItem_Avatar);
		btn_modItem_task.onClick.AddListener(OnClickBtnModItem_Task);
		btn_modItem_world.onClick.AddListener(OnClickBtnModItem_World);
	}

	private IEnumerator CheckBlockMask()
	{
		go_blockMask.SetActive(!Singleton<GDataManager>.Instance.IsDataLoadOver());
		while (!Singleton<GDataManager>.Instance.IsDataLoadOver() || !currModProjInfo.AllModablesLoadFinish())
		{
			yield return null;
		}
		go_blockMask.SetActive(value: false);
	}

	private void OnEnable()
	{
		if (currModProjInfo != null)
		{
			go_publishWin.SetActive(value: false);
			go_exporthWin.SetActive(value: false);
			StartCoroutine(CheckBlockMask());
			input_name.text = currModProjInfo.name;
			input_version.text = currModProjInfo.version;
			input_desc.text = currModProjInfo.desc;
			input_changeNote.text = currModProjInfo.changeNotes;
			input_tags.text = currModProjInfo.tags;
			tex_projPath.text = MonoSingleton<ModProjManager>.Instance.GetModProjPath(currModProjInfo);
			UpdatePreviewImageShow();
			UpdateWorkshopItemId();
			EventSystem.Bind<PublishedFileId_t>(EventName.ModPublish_OnCreateWorkshopItem, OnCreateWorkShopItem);
			EventSystem.Bind<PublishedFileId_t, bool>(EventName.ModPublish_OnUpdateWorkshopItem, OnUpdateWorkShopItem);
		}
	}

	private void OnDisable()
	{
		EventSystem.UnBind<PublishedFileId_t>(EventName.ModPublish_OnCreateWorkshopItem, OnCreateWorkShopItem);
		EventSystem.UnBind<PublishedFileId_t, bool>(EventName.ModPublish_OnUpdateWorkshopItem, OnUpdateWorkShopItem);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F4))
		{
			SaveModProj();
		}
	}

	private void OnApplicationQuit()
	{
	}

	private void OnReName(string value)
	{
		currModProjInfo.name = value;
	}

	private void OnReDesc(string value)
	{
		currModProjInfo.desc = value;
	}

	private void OnReVersion(string value)
	{
		currModProjInfo.version = value;
	}

	private void OnReChangeNote(string value)
	{
		currModProjInfo.changeNotes = value;
	}

	private void OnReTags(string value)
	{
		currModProjInfo.tags = value;
	}

	private void SaveModProj(Action onSaveDone = null)
	{
		currModProjInfo.Verify(delegate
		{
			_SaveModProj(onSaveDone);
		});
	}

	private async void _SaveModProj(Action onSaveDone = null)
	{
		await MonoSingleton<ModProjManager>.Instance.SaveModProj(currModProjInfo, block: true);
		onSaveDone?.Invoke();
	}

	private void OnClickBtnClose()
	{
		UIManager.Instance.ShowUI<UITip>().ShowTip("离开确认", "离开前是否保存项目？", delegate
		{
			SaveModProj(CloseView);
		}, CloseView).SetOKText("保存")
			.SetCancelText("不保存");
	}

	private void OnClickBtnSave()
	{
		SaveModProj();
	}

	private void OnClickProjPath()
	{
		string modProjPath = MonoSingleton<ModProjManager>.Instance.GetModProjPath(currModProjInfo);
		if (!FileUtil.IsExistsDirectory(modProjPath))
		{
			UIManager.Instance.ShowGetItemAddToList(null, "该文件夹不存在 " + modProjPath + ", 请检查", 0L);
		}
		else
		{
			OpenDialogDir.OpenWinFolder(modProjPath);
		}
	}

	private void OnClickWorkItemId()
	{
		if (currModProjInfo.IsPublished())
		{
			currModProjInfo.GoToSteamPage();
		}
	}

	private void OnClickBtnCopy()
	{
		go_exporthWin.SetActive(value: true);
	}

	private void OnClickBtnExportHide()
	{
		go_exporthWin.SetActive(value: false);
	}

	private void OnClickBtnExport_Copy()
	{
		string targetPath = SteamHelper.SelectWinFolder("选择导出到", null);
		MonoSingleton<ModProjManager>.Instance.CopyModProjTo(currModProjInfo, targetPath);
		go_exporthWin.SetActive(value: false);
	}

	private void OnClickBtnExport_Mod()
	{
		DoProjExportMod().Forget();
	}

	private async UniTaskVoid DoProjExportMod()
	{
		go_exportWinMask.SetActive(value: true);
		await MonoSingleton<ModProjManager>.Instance.SaveModProj(currModProjInfo);
		await MonoSingleton<ModProjManager>.Instance.ExportProjToMod(currModProjInfo);
		go_exportWinMask.SetActive(value: false);
		go_exporthWin.SetActive(value: false);
	}

	private void OnClickBtnTest()
	{
		currModProjInfo.Verify(DoProjTest);
	}

	private async void DoProjTest()
	{
		await MonoSingleton<ModProjManager>.Instance.SaveModProj(currModProjInfo);
		MonoSingleton<ModProjManager>.Instance.DebugModProj(currModProjInfo);
		CloseView();
		UIModProjMain.CloseView();
		UIWorkshopMain.CloseView();
	}

	private void OnClickBtnPublish()
	{
		go_publishWin.SetActive(value: true);
	}

	private void OnClickBtnPublishHide()
	{
		go_publishWin.SetActive(value: false);
	}

	private void OnClickBtnPublishConfirm()
	{
		currModProjInfo.Verify(DoProjPublish);
	}

	private async void DoProjPublish()
	{
		if (!SteamManager.Initialized)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "steam未运行", 0L);
			return;
		}
		if (!FileUtil.IsExistsFile(MonoSingleton<ModProjManager>.Instance.GetModProjPreviewImagePath(currModProjInfo)))
		{
			UIManager.Instance.ShowGetItemAddToList(null, "请确保正确上传封面图片", 0L);
			return;
		}
		go_publishWinMask.SetActive(value: true);
		btn_publishWinHide.gameObject.SetActive(value: false);
		currModProjInfo.privatePublish = toggle_privatePublish.isOn;
		currModProjInfo.encryptPublish = !toggle_openSource.isOn;
		await MonoSingleton<ModProjManager>.Instance.SaveModProj(currModProjInfo);
		MonoSingleton<ModProjManager>.Instance.PublishModProjToSteam(currModProjInfo).Forget();
		if (co_publishSafeEnd != null)
		{
			StopCoroutine(co_publishSafeEnd);
		}
		co_publishSafeEnd = this.DelayDoSomething(30f, delegate
		{
			OnPublishFinish(succ: false);
		});
	}

	private void OnPublishFinish(bool succ)
	{
		go_publishWinMask.SetActive(value: false);
		if (succ)
		{
			go_publishWin.SetActive(value: false);
		}
		btn_publishWinHide.gameObject.SetActive(value: true);
		if (co_publishSafeEnd != null)
		{
			StopCoroutine(co_publishSafeEnd);
		}
	}

	private void OnClickPreviewImage()
	{
		string text = SteamHelper.SelectWinImageFile("请选择合适图片作为模组预览图(图片大小不能超过1M)");
		if (!string.IsNullOrEmpty(text))
		{
			if (FileUtil.GetFileSize(text) > 1048576)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "该图片资源文件过大（1M），请减少大小", 0L);
				return;
			}
			MonoSingleton<ModProjManager>.Instance.CopyToModProjPreviewImage(currModProjInfo, text);
			UpdatePreviewImageShow();
		}
	}

	private void UpdatePreviewImageShow()
	{
		string modProjPreviewImagePath = MonoSingleton<ModProjManager>.Instance.GetModProjPreviewImagePath(currModProjInfo);
		if (!FileUtil.IsExistsFile(modProjPreviewImagePath))
		{
			img_preview.gameObject.SetActive(value: false);
			img_previewBorder.transform.Find("add").gameObject.SetActive(value: true);
			return;
		}
		MonoSingleton<ModResManager>.Instance.LoadSprite(modProjPreviewImagePath, delegate(Sprite sprite)
		{
			if (!(img_preview == null))
			{
				img_preview.sprite = sprite;
				img_preview.gameObject.SetActive(value: true);
				img_previewBorder.transform.Find("add").gameObject.SetActive(value: false);
			}
		});
	}

	private void UpdateWorkshopItemId()
	{
		tex_workItemId.text = currModProjInfo.GetWorkshopItemIdStr();
	}

	private void OnCreateWorkShopItem(PublishedFileId_t m_nPublishedFileId)
	{
		if (!(m_nPublishedFileId != currModProjInfo.workshopItemId))
		{
			UpdateWorkshopItemId();
			MonoSingleton<ModProjManager>.Instance.OnModProjCreateFinish(currModProjInfo);
		}
	}

	private void OnUpdateWorkShopItem(PublishedFileId_t m_nPublishedFileId, bool succ)
	{
		if (!(m_nPublishedFileId != currModProjInfo.workshopItemId))
		{
			OnPublishFinish(succ);
			MonoSingleton<ModProjManager>.Instance.OnModProjPublishFinish(currModProjInfo);
		}
	}

	private void OnClickBtnModItem_Avatar()
	{
		UIModEditor_Avatar.OpenView(currModProjInfo.GenMod(ModType.Avatar) as Mod_Avatar);
	}

	private void OnClickBtnModItem_Task()
	{
		UIModEditor_Task.OpenView(currModProjInfo.GenMod(ModType.Task) as Mod_Task);
	}

	private void OnClickBtnModItem_World()
	{
		UIModEditor_World.OpenView(currModProjInfo.GenMod(ModType.World) as Mod_World);
	}
}
