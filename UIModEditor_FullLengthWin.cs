using System;
using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_FullLengthWin : MonoBehaviour
{
	public Button btn_close;

	public Button btn_ok;

	public Transform tran_fullLength;

	public Transform tran_icon;

	public Image img_fullLength;

	public Image img_icon;

	private string currFullLengthPath_temp;

	private string currIconPath_temp;

	private CommonAvatarData m_avatardata;

	private static Mod_Avatar modInfo;

	private Action callback;

	public void Open(Mod_Avatar _modInfo, CommonAvatarData m_avatardata, Action callback)
	{
		modInfo = _modInfo;
		this.m_avatardata = m_avatardata;
		this.callback = callback;
		currFullLengthPath_temp = null;
		currIconPath_temp = null;
		base.gameObject.SetActive(value: true);
	}

	public void Close()
	{
		base.gameObject.SetActive(value: false);
		FileUtil.DeleteFile(currFullLengthPath_temp);
		FileUtil.DeleteFile(currIconPath_temp);
	}

	private void Start()
	{
		btn_close.onClick.AddListener(OnClickClose);
		btn_ok.onClick.AddListener(OnClickOk);
		ButtonExtension.Get(tran_fullLength).AddClick(OnClickFullLength);
		ButtonExtension.Get(tran_icon).AddClick(OnClickIcon);
	}

	private void OnEnable()
	{
		img_fullLength.gameObject.SetActive(value: false);
		img_icon.gameObject.SetActive(value: false);
	}

	private void OnDisable()
	{
	}

	private void OnClickFullLength()
	{
		string text = SteamHelper.SelectWinImageFile(string.Format("请选择合适图片资源，格式：{0},尺寸{1}x{2}", ".png", 1200, 1300), "*.png");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (FileUtil.GetFileSize(text) > 8388608)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "该图片资源文件过大（8M），请减少大小", 0L);
			return;
		}
		string text2 = (currFullLengthPath_temp = MonoSingleton<ModProjManager>.Instance.CopyToModProj_Temp(m_avatardata.m_imageName, ModProjManager.GetCurrEditorProjInfo(), text));
		if (!FileUtil.IsExistsFile(text2))
		{
			return;
		}
		MonoSingleton<ModResManager>.Instance.LoadSprite(text2, delegate(Sprite sprite)
		{
			img_fullLength.sprite = sprite;
			img_fullLength.gameObject.SetActive(value: true);
			if (sprite.texture.width != 1200 || sprite.texture.height != 1300)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "全身立绘资源尺寸不规范", 0L);
			}
		});
	}

	private void OnClickIcon()
	{
		string text = SteamHelper.SelectWinImageFile(string.Format("请选择合适图片资源，格式：{0},尺寸{1}x{2}", ".png", 512, 512), "*.png");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (FileUtil.GetFileSize(text) > 2097152)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "该图片资源文件过大（2M），请减少大小", 0L);
			return;
		}
		string text2 = (currIconPath_temp = MonoSingleton<ModProjManager>.Instance.CopyToModProj_Temp(m_avatardata.GetFullLengthIconName(), ModProjManager.GetCurrEditorProjInfo(), text));
		if (!FileUtil.IsExistsFile(text2))
		{
			return;
		}
		MonoSingleton<ModResManager>.Instance.LoadSprite(text2, delegate(Sprite sprite)
		{
			img_icon.sprite = sprite;
			img_icon.gameObject.SetActive(value: true);
			if (sprite.texture.width != 512 || sprite.texture.height != 512)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "头像图标资源尺寸不规范", 0L);
			}
		});
	}

	private void OnClickClose()
	{
		UIModEditor_Avatar.CloseFullLengthView();
	}

	private void OnClickOk()
	{
		if (currFullLengthPath_temp == null || currIconPath_temp == null)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "未导入全部图片资源,请补充。", 0L);
			return;
		}
		if (img_fullLength.sprite.texture.width != 1200 || img_fullLength.sprite.texture.height != 1300)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "全身立绘资源尺寸不规范，请修正。", 0L);
			return;
		}
		if (img_icon.sprite.texture.width != 512 || img_icon.sprite.texture.height != 512)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "头像图标资源尺寸不规范，请修正。", 0L);
			return;
		}
		string toPath = MonoSingleton<ModProjManager>.Instance.CopyToModProjAvatarImage(m_avatardata, ModProjManager.GetCurrEditorProjInfo(), currFullLengthPath_temp).Replace(m_avatardata.m_imageName, m_avatardata.GetFullLengthIconName());
		FileUtil.CopyFile(currIconPath_temp, toPath, overwrite: true);
		modInfo?.ReplaceUnitSprites(img_fullLength.sprite, m_avatardata.m_imageName);
		modInfo?.ReplaceUnitSprites(img_icon.sprite, m_avatardata.GetFullLengthIconName());
		UIManager.Instance.ShowGetItemAddToList(null, "导入成功", 0L);
		callback?.Invoke();
		UIModEditor_Avatar.CloseFullLengthView();
	}
}
