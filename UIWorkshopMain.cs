using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class UIWorkshopMain : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Bg/center/btnClose")]
	[Tooltip("关闭按钮")]
	public Button btn_closeView;

	[SerializeField]
	[BindField("Bg/center/grid/btn_editor")]
	[Tooltip("模组编辑按钮")]
	public Button btn_editor;

	[SerializeField]
	[BindField("Bg/center/grid/btn_local")]
	[Tooltip("本地模组按钮")]
	public Button btn_local;

	[SerializeField]
	[BindField("Bg/center/grid/btn_remote")]
	[Tooltip("模组获取按钮")]
	public Button btn_remote;

	public static UIWorkshopMain OpenView()
	{
		UIWorkshopMain uIWorkshopMain = UIManager.Instance.OpenUI<UIWorkshopMain>();
		UIManager.Instance.CloseUI<UILogin>();
		return uIWorkshopMain.GetComponent<UIWorkshopMain>();
	}

	public static void CloseView()
	{
		UIManager.Instance.OpenUI<UILogin>();
		UIManager.Instance.CloseUI<UIWorkshopMain>();
	}

	private void Awake()
	{
		btn_closeView.onClick.AddListener(OnClickBtnClose);
		btn_editor.onClick.AddListener(OnClickBtnEditor);
		btn_local.onClick.AddListener(OnClickBtnLocal);
		btn_remote.onClick.AddListener(OnClickBtnRemote);
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnClickBtnClose()
	{
		CloseView();
	}

	private void OnClickBtnEditor()
	{
		if (!Singleton<GDataManager>.Instance.IsDataLoadOver())
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Please Wait" : "请等待游戏本地配置资源加载完毕~", 0L);
			return;
		}
		MonoSingleton<ModProjManager>.Instance.SetModProjDebugState(null);
		UIModProjMain.OpenView();
	}

	private void OnClickBtnLocal()
	{
		UIModLocalMain.OpenView();
	}

	private void OnClickBtnRemote()
	{
		if (!SteamManager.Initialized)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "Steamworks is not initialized.", 0L);
			return;
		}
		AppId_t appID = SteamUtils.GetAppID();
		Application.OpenURL($"steam://url/SteamWorkshopPage/{appID}/");
	}
}
