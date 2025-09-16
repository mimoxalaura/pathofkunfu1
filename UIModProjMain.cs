using System.Collections.Generic;
using Common;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIModProjMain : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Bg/center/btnClose")]
	[Tooltip("关闭按钮")]
	public Button btn_closeView;

	[SerializeField]
	[BindField("Bg/center/btn_rePath")]
	[Tooltip("更改路径按钮")]
	public Button btn_rePath;

	[SerializeField]
	[BindField("Bg/center/rootPath")]
	[Tooltip("mod项目路径")]
	public Text modRootPath;

	[SerializeField]
	[BindField("Bg/center/btn_new")]
	[Tooltip("新建模组按钮")]
	public Button btn_newProj;

	[SerializeField]
	[BindField("Bg/center/modList/Scroll View/Viewport/Content")]
	public Transform tran_modInfoList;

	[SerializeField]
	[BindField("Bg/center/tip")]
	public Text txt_editorTip;

	[SerializeField]
	[BindField("Bg/center/agreement")]
	public Text txt_agreement;

	private string rootPath;

	public static UIModProjMain OpenView()
	{
		if (!UIModLegalAgreement.IsAgree())
		{
			UIModLegalAgreement.OpenView();
			return null;
		}
		return UIManager.Instance.OpenUI<UIModProjMain>().GetComponent<UIModProjMain>();
	}

	public static void CloseView()
	{
		UIManager.Instance.CloseUI<UIModProjMain>();
	}

	private void Awake()
	{
		btn_closeView.onClick.AddListener(OnClickBtnClose);
		btn_rePath.onClick.AddListener(OnClickBtnRePath);
		btn_newProj.onClick.AddListener(OnClickBtnNew);
		ButtonExtension.Get(modRootPath).AddClick(OnClickRootPath);
		ButtonExtension.Get(txt_agreement).AddClick(OnClickAgreement);
	}

	private void OnEnable()
	{
		InitRootPath();
		UpdateModProjListShow();
		EventSystem.Bind(EventName.ModProj_OnCreateNew, OnCreateNew);
	}

	private void OnDisable()
	{
		EventSystem.UnBind(EventName.ModProj_OnCreateNew, OnCreateNew);
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus)
		{
			UpdateModProjListShow();
		}
	}

	private void OnClickAgreement()
	{
		UIModLegalAgreement.OpenView();
	}

	private void OnCreateNew()
	{
		UpdateModProjListShow();
	}

	private void OnClickBtnClose()
	{
		CloseView();
	}

	private void OnClickBtnNew()
	{
		UIModProjNew.OpenView();
	}

	private void InitRootPath()
	{
		rootPath = MonoSingleton<ModProjManager>.Instance.GetModProjRootPath();
		UpdateRootPathShow();
	}

	private void SetRootPath(string tempPath)
	{
		if (!string.IsNullOrEmpty(tempPath))
		{
			string text = rootPath;
			rootPath = tempPath.Replace('\\', '/');
			UpdateRootPathShow();
			MonoSingleton<ModProjManager>.Instance.SetModProjRootPath(rootPath);
			if (!text.Equals(rootPath))
			{
				UpdateModProjListShow();
			}
		}
	}

	private void UpdateRootPathShow()
	{
		modRootPath.text = rootPath.Replace('/', '\\');
	}

	private void OnClickBtnRePath()
	{
		SelectRootPath();
	}

	private void OnClickRootPath()
	{
		OpenRootPath();
	}

	private void OpenRootPath()
	{
		if (!FileUtil.IsExistsDirectory(rootPath))
		{
			UIManager.Instance.ShowGetItemAddToList(null, "该文件夹不存在 " + rootPath + ", 请正确更改目录", 0L);
		}
		else
		{
			OpenDialogDir.OpenWinFolder(rootPath);
		}
	}

	private void SelectRootPath()
	{
		string text = SteamHelper.SelectWinFolder("选择项目保存根目录", rootPath);
		SetRootPath(text);
	}

	private void UpdateModProjListShow()
	{
		List<ModProjShortInfo> infoList = ModProjManager.GetModProjShortInfoList();
		tran_modInfoList.SimplePool(infoList.Count, delegate(Transform tran, int index)
		{
			ModProjShortInfo info = infoList[index];
			tran.GetComponent<UIModProjInfoItem>().SetInfo(info);
		});
		if (infoList.Count > 2)
		{
			txt_editorTip.gameObject.SetActive(value: false);
		}
	}
}
