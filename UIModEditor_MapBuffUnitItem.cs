using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_MapBuffUnitItem : MonoBehaviour
{
	[SerializeField]
	[BindField("name")]
	public InputField input_name;

	[SerializeField]
	[BindField("desc")]
	public InputField input_desc;

	[SerializeField]
	[BindField("btn_del")]
	public Button btn_del;

	[SerializeField]
	[BindField("btn_reset")]
	public Button btn_reset;

	[SerializeField]
	[BindField("border/Image")]
	public Image img_icon;

	private MapBufferData buffData;

	private Mod_World modInfo;

	public bool isModNewBuff;

	public UIModEditor_MapBuffUnitItem SetInfo(MapBufferData buffData, Mod_World modInfo)
	{
		this.buffData = buffData;
		this.modInfo = modInfo;
		UpdateShow();
		return this;
	}

	private void UpdateShow()
	{
		input_name.text = buffData.name;
		input_desc.text = buffData.des;
		SetBuffIcon();
	}

	private void SetBuffIcon()
	{
		Sprite modBuffCustomIconSprite = buffData.GetModBuffCustomIconSprite();
		if (modBuffCustomIconSprite != null)
		{
			img_icon.sprite = modBuffCustomIconSprite;
		}
		else
		{
			Singleton<GDataManager>.Instance.LoadIcon(img_icon, buffData.icon);
		}
	}

	private void Start()
	{
		btn_del.gameObject.SetActive(value: false);
		btn_del.onClick.AddListener(OnClickBtnDel);
		btn_reset.gameObject.SetActive(value: false);
		btn_reset.onClick.AddListener(OnClickBtnReset);
		input_name.onEndEdit.AddListener(OnReName);
		input_desc.onEndEdit.AddListener(OnReDesc);
		ButtonExtension.Get(base.transform).AddEnter(OnEnter);
		ButtonExtension.Get(base.transform).AddExit(OnExit);
		ButtonExtension.Get(img_icon).AddClick(OnClickIcon);
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnReName(string value)
	{
		buffData.name = value;
	}

	private void OnReDesc(string value)
	{
		buffData.des = value;
	}

	private void OnEnter()
	{
		btn_del.gameObject.SetActive(isModNewBuff || buffData.IsRemoveOnOriginal());
		btn_reset.gameObject.SetActive(!isModNewBuff && buffData.IsDiff2Original());
	}

	private void OnExit()
	{
		btn_del.gameObject.SetActive(value: false);
		btn_reset.gameObject.SetActive(value: false);
	}

	private void OnClickBtnDel()
	{
		UIManager.Instance.ShowUI<UITip>().ShowTip("删除确认", "一旦删除将无法恢复，已用到该Buff的交互指令将失效，是否删除该Buff?", delegate
		{
			modInfo.DelMapBuff(buffData);
			UIModEditor_World_MapBuff.Instance.OnDelMapBuff(buffData, isModNewBuff);
		}, null);
	}

	private void OnClickBtnReset()
	{
		UIManager.Instance.ShowUI<UITip>().ShowTip("重置确认", "是否将该Buff恢复未本地配置?", delegate
		{
			modInfo.ResetMapBuff(buffData);
			UpdateShow();
		}, null);
	}

	private void OnClickIcon()
	{
		string tempPath = SteamHelper.SelectWinImageFile(string.Format("请选择合适图片资源，格式：{0},尺寸{1}x{2}", ".png", 64, 64), "*.png");
		if (string.IsNullOrEmpty(tempPath))
		{
			return;
		}
		if (FileUtil.GetFileSize(tempPath) > 1048576)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "该图片资源文件过大（1M），请减少大小", 0L);
			return;
		}
		MonoSingleton<ModResManager>.Instance.LoadSprite(tempPath, delegate(Sprite sprite)
		{
			if (sprite.texture.width != 64 || sprite.texture.height != 64)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "头像图标资源尺寸不规范", 0L);
				sprite = null;
			}
			else
			{
				img_icon.sprite = sprite;
				img_icon.gameObject.SetActive(value: true);
				modInfo.SetCustomSprites(sprite, buffData.GetModBuffIconName());
				MonoSingleton<ModProjManager>.Instance.CopyToModProjMapBuffIcon(buffData, ModProjManager.GetCurrEditorProjInfo(), tempPath);
			}
		});
	}
}
