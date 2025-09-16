using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class UIModProjPublishProgressBar : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("slider")]
	public Image img_progress;

	[SerializeField]
	[BindField("tip")]
	public Text txt_state;

	private ModProjShortInfo info;

	private ulong bytesDone;

	private ulong bytesTotal;

	private float progress;

	private float speed = 0.001f;

	public float natureDelta = 0.001f;

	private void Start()
	{
		info = UIModProjEditor.currModProjInfo;
	}

	private void Update()
	{
		if (info != null)
		{
			UpdateProgressBar(info.currUGCUpdateHandle);
		}
	}

	private void UpdateProgressBar(UGCUpdateHandle_t handle)
	{
		if (handle == UGCUpdateHandle_t.Invalid)
		{
			txt_state.text = (info.isEncryptPacking ? "打包模组..." : "发布成功");
		}
		else
		{
			switch (SteamUGC.GetItemUpdateProgress(handle, out bytesDone, out bytesTotal))
			{
			case EItemUpdateStatus.k_EItemUpdateStatusCommittingChanges:
				txt_state.text = "提交所有更改...";
				break;
			case EItemUpdateStatus.k_EItemUpdateStatusUploadingPreviewFile:
				txt_state.text = "上传封面中...";
				break;
			case EItemUpdateStatus.k_EItemUpdateStatusUploadingContent:
				txt_state.text = "上传内容中...";
				break;
			case EItemUpdateStatus.k_EItemUpdateStatusPreparingConfig:
				txt_state.text = "配置准备...";
				break;
			case EItemUpdateStatus.k_EItemUpdateStatusPreparingContent:
				txt_state.text = "读取内容...";
				break;
			}
		}
		if (progress < 1f)
		{
			float num = 0.6f;
			float num2 = (info.isEncryptPacking ? num : ((bytesTotal == 0L) ? 1f : (num + (1f - num) * (float)bytesDone / (float)bytesTotal)));
			if (num2 > progress)
			{
				natureDelta = Mathf.Clamp(natureDelta * 1.02f, speed, speed * 10f);
			}
			if (num2 < progress)
			{
				natureDelta = speed * 0.01f;
			}
			progress += natureDelta;
			img_progress.fillAmount = progress;
		}
	}

	private void OnEnable()
	{
		txt_state.text = string.Empty;
		progress = 0f;
		natureDelta = speed;
	}

	private void OnDisable()
	{
	}
}
