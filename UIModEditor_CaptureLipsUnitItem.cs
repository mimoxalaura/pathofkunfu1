using IEvent;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_CaptureLipsUnitItem : MonoBehaviour
{
	public float height_mini = 60f;

	public float height_full = 310f;

	public InputField input_name;

	public InputField input_dialog;

	public Toggle toggle_openOrClose;

	public Button btn_del;

	public Button btn_addChild;

	public GameObject g_lipsDetail;

	public Image img_playImage;

	public Text txt_playImageAddTip;

	public GameObject g_playImage;

	public InputField input_playImageTitle;

	public Button btn_delPlayImage;

	public InputField input_action_health;

	public InputField input_action_obey;

	public InputField input_action_love;

	public Button btn_action_mapBuff;

	public Text txt_action_mapBuffName;

	public Toggle toggle_con_sexMale;

	public Toggle toggle_con_sexFemale;

	public DragDrop dragDrop;

	public GameObject dragArea;

	private CaptureLipsNode lipsNode;

	private Mod_World modInfo;

	private string currPlayImagePath_temp;

	private UIModEditor_World_Capture view => UIModEditor_World_Capture.Instance;

	public UIModEditor_CaptureLipsUnitItem SetInfo(CaptureLipsNode lipsNode, Mod_World modInfo)
	{
		this.lipsNode = lipsNode;
		this.modInfo = modInfo;
		UpdateShow();
		return this;
	}

	private void UpdateShow()
	{
		input_name.text = lipsNode.Name;
		input_dialog.text = lipsNode.dialog;
		input_action_health.text = lipsNode.healthDelta.ToString();
		input_action_obey.text = lipsNode.obeyDelta.ToString();
		input_action_love.text = lipsNode.loveDelta.ToString();
		input_playImageTitle.text = lipsNode.playImageTitle.ToString();
		toggle_con_sexMale.SetIsOnWithoutNotify(!lipsNode.sexNoAllow.Contains(SexType.Male));
		toggle_con_sexFemale.SetIsOnWithoutNotify(!lipsNode.sexNoAllow.Contains(SexType.Female));
		SetMapBuffName();
		SetPlayImage();
	}

	private void SetMapBuffName()
	{
		if (lipsNode.mapBuff == null)
		{
			txt_action_mapBuffName.text = "无";
			return;
		}
		MapBufferData mapBufferData = modInfo.GetMapBufferData(lipsNode.mapBuff);
		txt_action_mapBuffName.text = mapBufferData?.name ?? "无";
	}

	private void SetPlayImage()
	{
		txt_playImageAddTip.gameObject.SetActive(lipsNode.playImage == null);
		g_playImage.SetActive(lipsNode.playImage != null);
		if (lipsNode.playImage != null)
		{
			Sprite modCustomSprite = Mod_World.GetModCustomSprite(lipsNode.playImage);
			if (modCustomSprite != null)
			{
				img_playImage.sprite = modCustomSprite;
			}
		}
	}

	private void Start()
	{
		btn_addChild.gameObject.SetActive(lipsNode.Layer < 8);
		btn_del.onClick.AddListener(OnClickBtnDel);
		btn_addChild.onClick.AddListener(OnClickAddChild);
		btn_action_mapBuff.onClick.AddListener(OnClickSetMapBuff);
		btn_delPlayImage.onClick.AddListener(OnClickDelPlayImage);
		input_playImageTitle.onEndEdit.AddListener(OnRePlayImageTitle);
		input_name.onEndEdit.AddListener(OnReName);
		input_dialog.onEndEdit.AddListener(OnReDialog);
		input_action_health.onEndEdit.AddListener(OnReHealth);
		input_action_obey.onEndEdit.AddListener(OnReObey);
		input_action_love.onEndEdit.AddListener(OnReLove);
		toggle_con_sexMale.onValueChanged.AddListener(OnConSexMale);
		toggle_con_sexFemale.onValueChanged.AddListener(OnConSexFemale);
		ButtonExtension.Get(g_playImage).AddClick(OnClickPlayImage).AddEnter(OnEnterPlayImage)
			.AddExit(OnExitPlayImage);
		ButtonExtension.Get(txt_playImageAddTip).AddClick(OnClickPlayImage);
		dragDrop = base.transform.GetComponent<DragDrop>() ?? base.transform.AddComponent<DragDrop>();
		OnUpdateLipsFullDetailMode(view.isFullDetailMode);
	}

	private void OnEnable()
	{
		EventSystem.Bind<bool>(EventName.ModEditor_UpdateLipsFullDetailMode, OnUpdateLipsFullDetailMode);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<bool>(EventName.ModEditor_UpdateLipsFullDetailMode, OnUpdateLipsFullDetailMode);
	}

	private void OnUpdateLipsFullDetailMode(bool state)
	{
		if ((bool)dragDrop)
		{
			dragDrop.enabled = !state;
		}
		g_lipsDetail.SetActive(state);
		dragArea.SetActive(!state);
		GetComponent<LayoutElement>().preferredHeight = (state ? height_full : height_mini);
		base.transform.Find("Container").GetComponent<RectTransform>().sizeDelta = new Vector2(1100f, state ? height_full : height_mini);
		btn_addChild.GetComponent<RectTransform>().anchoredPosition = new Vector2(state ? (-5) : 40, 0f);
	}

	private void OnReName(string value)
	{
		lipsNode.Name = value;
	}

	private void OnReDialog(string value)
	{
		lipsNode.dialog = value;
	}

	private void OnReHealth(string value)
	{
		lipsNode.healthDelta = value.ToInt();
	}

	private void OnReObey(string value)
	{
		lipsNode.obeyDelta = value.ToInt();
	}

	private void OnReLove(string value)
	{
		lipsNode.loveDelta = value.ToInt();
	}

	private void OnConSexMale(bool state)
	{
		if (state)
		{
			lipsNode.sexNoAllow.Remove(SexType.Male);
		}
		else
		{
			lipsNode.sexNoAllow.Add(SexType.Male);
		}
	}

	private void OnConSexFemale(bool state)
	{
		if (state)
		{
			lipsNode.sexNoAllow.Remove(SexType.Female);
		}
		else
		{
			lipsNode.sexNoAllow.Add(SexType.Female);
		}
	}

	private void OnRePlayImageTitle(string value)
	{
		lipsNode.playImageTitle = value;
	}

	private void OnClickSetMapBuff()
	{
		view.OpenBuffWin(delegate(MapBufferData buffData)
		{
			if (buffData == null)
			{
				lipsNode.mapBuff = null;
			}
			else
			{
				lipsNode.mapBuff = buffData.id;
			}
			SetMapBuffName();
		});
	}

	private void OnClickBtnDel()
	{
		if (lipsNode.Parent != null)
		{
			lipsNode.Parent.RemoveChild(lipsNode);
			view.uiLipsTree.RemoveChild(lipsNode.Parent, lipsNode);
		}
	}

	private void OnClickAddChild()
	{
		if (!toggle_openOrClose.isOn)
		{
			toggle_openOrClose.isOn = true;
		}
		CaptureLipsNode captureLipsNode = new CaptureLipsNode(null, lipsNode.Layer + 1);
		lipsNode.AddChild(captureLipsNode);
		lipsNode.IsOn = true;
		view.uiLipsTree.AddChild(lipsNode, captureLipsNode);
	}

	private void OnClickPlayImage()
	{
		string tempPath = SteamHelper.SelectWinImageFile(string.Format("请选择合适图片资源，格式：{0},尺寸{1}x{2}", ".png", 752, 752), "*.png");
		if (string.IsNullOrEmpty(tempPath))
		{
			return;
		}
		if (FileUtil.GetFileSize(tempPath) > 4194304)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "该图片资源文件过大（4M），请减少大小", 0L);
			return;
		}
		MonoSingleton<ModResManager>.Instance.LoadSprite(tempPath, delegate(Sprite sprite)
		{
			if (sprite.texture.width != 752 || sprite.texture.height != 752)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "对话选项图片资源尺寸不规范", 0L);
				sprite = null;
			}
			else
			{
				lipsNode.playImage = lipsNode.guid;
				modInfo.SetCustomSprites(sprite, lipsNode.guid);
				SetPlayImage();
				MonoSingleton<ModProjManager>.Instance.CopyToModProjLipsImage(lipsNode, ModProjManager.GetCurrEditorProjInfo(), tempPath);
			}
		});
	}

	private void OnClickDelPlayImage()
	{
		MonoSingleton<ModProjManager>.Instance.DelModProjLipsImage(lipsNode, ModProjManager.GetCurrEditorProjInfo());
		lipsNode.playImage = null;
		modInfo.SetCustomSprites(null, lipsNode.guid);
		SetPlayImage();
	}

	private void OnEnterPlayImage()
	{
		btn_delPlayImage.gameObject.SetActive(value: true);
	}

	private void OnExitPlayImage()
	{
		btn_delPlayImage.gameObject.SetActive(value: false);
	}
}
