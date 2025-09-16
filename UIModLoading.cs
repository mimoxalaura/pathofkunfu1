using UnityEngine;
using UnityEngine.UI;

public class UIModLoading : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Bg/center/tip")]
	public Text tex_tip;

	[SerializeField]
	[BindField("Bg/center/process")]
	public Image img_process;

	private const string str_configloading = "等待游戏本体资源配置加载完毕……";

	private const string str_loading = "正在加载当前生效的模组……";

	private const string str_downloading = "检查模组更新并下载中……";

	public static UIModLoading OpenView()
	{
		return UIManager.Instance.OpenUI<UIModLoading>().GetComponent<UIModLoading>();
	}

	public static void CloseView()
	{
		UIManager.Instance.CloseUI<UIModLoading>();
		UIManager.Instance.CloseUI<UIGameArchive>(destroy: true);
		UIManager.Instance.CloseUI<UICreateRole>(destroy: true);
		UIManager.Instance.CloseUI<UIGameInbornSelect>(destroy: true);
		UIManager.Instance.CloseUI<UIGameLiChangSelect>(destroy: true);
		UIManager.Instance.CloseUI<UIGameLvSelect>(destroy: true);
		UIManager.Instance.CloseUI<UIGameLvSelect2>(destroy: true);
	}

	private void Update()
	{
		float resDataLoadingProcess = Singleton<GDataManager>.Instance.GetResDataLoadingProcess();
		img_process.fillAmount = resDataLoadingProcess;
		tex_tip.text = ((!Singleton<GDataManager>.Instance.IsDataLoadOver()) ? "等待游戏本体资源配置加载完毕……" : (MonoSingleton<SteamWorkshop>.Instance.b_modContentUpdateAndDownloadFinish ? "正在加载当前生效的模组……" : "检查模组更新并下载中……"));
	}

	private void OnEnable()
	{
		this.DelayDoSomething(120f, OnOverTime);
	}

	private void OnDisable()
	{
	}

	private void OnOverTime()
	{
		UIManager.Instance.ShowGetItemAddToList(null, "加载超时", 0L);
		CloseView();
		MonoSingleton<ModActiveManager>.Instance.StopLoadActiveMods();
	}
}
