using System.IO;
using Common;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_AvatarUnitItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("name")]
	public Text txt_name;

	[SerializeField]
	[BindField("size")]
	public Text txt_size;

	[SerializeField]
	[BindField("sprite")]
	public Image img_icon;

	[SerializeField]
	[BindField("btn_del")]
	public Button btn_reset;

	[SerializeField]
	[BindField("btn_set")]
	public Button btn_set;

	[SerializeField]
	[BindField("btn_out")]
	public Button btn_out;

	[SerializeField]
	[BindField("select")]
	public GameObject go_select;

	[SerializeField]
	[BindField("newCreate")]
	public GameObject go_newCreate;

	private CommonAvatarData m_avatardata = new CommonAvatarData();

	private Mod_Avatar modInfo;

	private bool onSelectState;

	public UIModEditor_AvatarUnitItem SetInfo(Mod_Avatar _modInfo, int sex, CreateRoleBodyDataStyle tag, string sprite, int index)
	{
		modInfo = _modInfo;
		m_avatardata.m_sex = sex;
		m_avatardata.m_bodyIndex = (int)tag;
		m_avatardata.m_imageName = sprite;
		m_avatardata.m_imageIndex = index;
		UpdateShow();
		return this;
	}

	public bool IsUseNewSprite()
	{
		if (modInfo == null)
		{
			return false;
		}
		return modInfo.GetAvatarReplaceUnitSprite(m_avatardata.m_imageName) != null;
	}

	private void UpdateShow()
	{
		txt_name.text = m_avatardata.m_imageName;
		txt_name.color = (IsUseNewSprite() ? new Color(1f, 0.1f, 0.2f, 1f) : new Color(0.3f, 0.3f, 0.3f, 1f));
		img_icon.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(m_avatardata.m_bodyIndex, m_avatardata.m_imageName);
		if (img_icon.sprite != null)
		{
			txt_size.text = $"{img_icon.sprite.texture.width}x{img_icon.sprite.texture.height}";
		}
		go_newCreate.SetActive(m_avatardata.m_bodyIndex == 11 && Mod_Avatar.IsModsCreatedFullLengthAvatar(m_avatardata.m_sex, m_avatardata.m_imageName));
	}

	private void OnChangeSprite(string name, bool del)
	{
		if (name == m_avatardata.m_imageName && !(m_avatardata.m_bodyIndex == 11 && Mod_Avatar.IsModsCreatedFullLengthAvatar(m_avatardata.m_sex, name) && del))
		{
			UpdateShow();
			if (onSelectState)
			{
				EventSystem.Fire(EventName.ModEditor_ChangeAvatarPreviewData, m_avatardata, arg2: true);
			}
		}
	}

	private void Start()
	{
		btn_set.gameObject.SetActive(value: false);
		btn_reset.gameObject.SetActive(value: false);
		btn_out.gameObject.SetActive(value: false);
		btn_reset.onClick.AddListener(OnClickBtnReSet);
		btn_set.onClick.AddListener(OnClickBtnSet);
		btn_out.onClick.AddListener(OnClickBtnOut);
		ButtonExtension.Get(base.transform).AddClick(OnClick);
		ButtonExtension.Get(base.transform).AddEnter(OnEnter);
		ButtonExtension.Get(base.transform).AddExit(OnExit);
	}

	private void OnEnable()
	{
		if (onSelectState)
		{
			EventSystem.Fire(EventName.ModEditor_ChangeAvatarPreviewData, m_avatardata, arg2: true);
		}
		EventSystem.Bind<CommonAvatarData>(EventName.ModEditor_ChangeAvatarUnitSelect, OnChangeSelect);
		EventSystem.Bind<string, bool>(EventName.ModEditor_OnAvatarUnitSpriteChange, OnChangeSprite);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<CommonAvatarData>(EventName.ModEditor_ChangeAvatarUnitSelect, OnChangeSelect);
		EventSystem.UnBind<string, bool>(EventName.ModEditor_OnAvatarUnitSpriteChange, OnChangeSprite);
	}

	private void OnEnter()
	{
		bool flag = m_avatardata.m_bodyIndex == 11 && Mod_Avatar.IsModsCreatedFullLengthAvatar(m_avatardata.m_sex, m_avatardata.m_imageName);
		btn_reset.gameObject.SetActive(!flag && IsUseNewSprite());
		btn_out.gameObject.SetActive(!IsUseNewSprite());
		btn_set.gameObject.SetActive(value: true);
		txt_size.gameObject.SetActive(value: true);
	}

	private void OnExit()
	{
		btn_reset.gameObject.SetActive(value: false);
		btn_set.gameObject.SetActive(value: false);
		btn_out.gameObject.SetActive(value: false);
		txt_size.gameObject.SetActive(value: false);
	}

	public void OnClick()
	{
		if (!onSelectState)
		{
			EventSystem.Fire(EventName.ModEditor_ChangeAvatarPreviewData, m_avatardata, arg2: false);
			EventSystem.Fire(EventName.ModEditor_ChangeAvatarUnitSelect, m_avatardata);
		}
	}

	private void OnClickBtnSet()
	{
		if (m_avatardata.m_bodyIndex == 11)
		{
			UIModEditor_Avatar.OpenFullLengthView(m_avatardata, null);
			return;
		}
		string text = SteamHelper.SelectWinImageFile("请选择合适图片资源，格式：.png,尺寸" + txt_size.text, "*.png");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (FileUtil.GetFileSize(text) > 4194304)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "该图片资源文件过大（4M），请减少大小", 0L);
			return;
		}
		string text2 = MonoSingleton<ModProjManager>.Instance.CopyToModProjAvatarImage(m_avatardata, ModProjManager.GetCurrEditorProjInfo(), text);
		if (FileUtil.IsExistsFile(text2))
		{
			MonoSingleton<ModResManager>.Instance.LoadSprite(text2, delegate(Sprite sprite)
			{
				modInfo?.ReplaceUnitSprites(sprite, m_avatardata.m_imageName);
			});
		}
	}

	private void OnClickBtnReSet()
	{
		modInfo?.ReplaceUnitSprites(null, m_avatardata.m_imageName);
		MonoSingleton<ModProjManager>.Instance.RemoveModProjAvatarImage(m_avatardata, ModProjManager.GetCurrEditorProjInfo());
	}

	private void OnClickBtnOut()
	{
		string text = SteamHelper.SelectSaveImageFile(m_avatardata.m_imageName, "选择资源导出目录");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		MonoSingleton<ModProjManager>.Instance.CopyAvatarModOriginImageTo(img_icon.sprite, text);
		if (m_avatardata.m_bodyIndex == 11)
		{
			Sprite spriteByName = MonoSingleton<ResManager>.Instance.GetSpriteByName(m_avatardata.m_bodyIndex, m_avatardata.m_imageName + "_icon");
			if (spriteByName != null)
			{
				MonoSingleton<ModProjManager>.Instance.CopyAvatarModOriginImageTo(spriteByName, text.Replace(m_avatardata.m_imageName, m_avatardata.m_imageName + "_icon"));
			}
		}
		OpenDialogDir.OpenWinFolder(Path.GetDirectoryName(text), Path.GetFileName(text));
	}

	private void OnChangeSelect(CommonAvatarData data)
	{
		if (data.m_bodyIndex == m_avatardata.m_bodyIndex)
		{
			SetSelectState(data.m_imageIndex == m_avatardata.m_imageIndex);
		}
	}

	public void SetSelectState(bool state)
	{
		onSelectState = state;
		go_select.SetActive(state);
	}
}
