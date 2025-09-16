using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using Gamepad;
using Gamepad.GamepadEventSystem;
using IEvent;
using Rewired;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UISettingsNew : ViewMonoBehaviour
{
	private enum EKBSet
	{
		KeyMouse,
		Keyboard,
		HandShank,
		Max
	}

	[SerializeField]
	[BindField("BgImage/Center/Btns/Btn_Read")]
	private Button btn_Read;

	[SerializeField]
	[BindField("BgImage/Center/item_go")]
	private GameObject item_go;

	[SerializeField]
	[BindField("BtnBack")]
	private Button btn_Return;

	[SerializeField]
	[BindField("BgImage/Right/togglegroup_Buttons")]
	private ToggleGroup toggleGroup;

	[SerializeField]
	[BindField("BgImage/Center/resolution/ShowMapWgToggle")]
	private Toggle m_showMapWgToggle;

	[SerializeField]
	[BindField("BgImage/Center/resolution/BattleCameraEffectToggle")]
	private Toggle m_battleCameraEffectToggle;

	[SerializeField]
	[BindField("BgImage/Center/resolution/dropDown")]
	private Dropdown dropdown;

	[SerializeField]
	[BindField("BgImage/Center/resolution/btn_ResetResolution")]
	private Button btn_ResetResolution;

	[SerializeField]
	[BindField("BgImage/Center/resolution/GameObject/btn_Full")]
	private Button btn_Full;

	[SerializeField]
	[BindField("BgImage/Center/resolution/GameObject/btn_Window")]
	private Button btn_Window;

	[SerializeField]
	[BindField("BgImage/Center/resolution/GameObject/btn_Full/img_Full")]
	private Image img_Full;

	[SerializeField]
	[BindField("BgImage/Center/resolution/GameObject/btn_Window/img_Window")]
	private Image img_Window;

	[SerializeField]
	[BindField("BgImage/Center/sound/btn_ResetSound")]
	private Button btn_ResetSound;

	[SerializeField]
	[BindField("BgImage/Center/sound/Slider_music")]
	private Slider sb_Music;

	[SerializeField]
	[BindField("BgImage/Center/sound/Slider_sfx")]
	private Slider sb_SFX;

	[SerializeField]
	[BindField("BgImage/Center/sound/Slider_music/txt_Music")]
	private Text text_MusicVolume;

	[SerializeField]
	[BindField("BgImage/Center/sound/Slider_sfx/txt_SFX")]
	private Text text_SFXVolume;

	[SerializeField]
	[BindField("BgImage/Center/CustomSetting/btn_ResetTime")]
	private Button btn_ResetTime;

	[SerializeField]
	[BindField("BgImage/Center/CustomSetting/SavaTimeList")]
	private Transform savaTimeTrans;

	[SerializeField]
	[BindField("BgImage/Center/CustomSetting/SaveBattleTeam")]
	private Transform saveBattleTeamTrans;

	[SerializeField]
	[BindField("BgImage/Center/CustomSetting/txtTeamName")]
	private GameObject teamNameObj;

	[SerializeField]
	[BindField("BgImage/Center/Joystick/Mask")]
	private GameObject transMask;

	[SerializeField]
	[BindField("BgImage/Center/KeyboardController/KeyMouse/btn_KeyMouse")]
	private Button btn_KeyMouse;

	[SerializeField]
	[BindField("BgImage/Center/KeyboardController/Keyboard/btn_Keyboard")]
	private Button btn_Keyboard;

	[SerializeField]
	[BindField("BgImage/Center/Joystick/btn_Shoubing")]
	private Button btn_Shoubing;

	[SerializeField]
	[BindField("BgImage/Center/KeyboardController/KeyMouse/btn_KeyMouse/scrollView1/Viewport/content_KeyMouse")]
	private Transform content_KeyMouse;

	[SerializeField]
	[BindField("BgImage/Center/KeyboardController/Keyboard/btn_Keyboard/scrollView1/Viewport/content_Keyboard")]
	private Transform content_Keyboard;

	[SerializeField]
	[BindField("BgImage/Center/Joystick/btn_Shoubing/scrollView1/Viewport/content_Shoubing")]
	private Transform content_Shoubing;

	[SerializeField]
	[BindField("BgImage/Center/KeyboardController/KeyMouse/btn_KeyMouse/btn_KMReset")]
	private Button btn_KMReset;

	[SerializeField]
	[BindField("BgImage/Center/KeyboardController/Keyboard/btn_Keyboard/btn_KBReset")]
	private Button btn_KBReset;

	[SerializeField]
	[BindField("BgImage/Center/Joystick/btn_Shoubing/btn_SBReset")]
	private Button btn_SBReset;

	[SerializeField]
	[BindField("BgImage/Center/btn_SaveKeys")]
	private Button btn_SaveKeys;

	private Image img_lightSave;

	public Outline[] outlines;

	public static GameObject selectableItem;

	public int keyIndex;

	private EKBSet curSelectKb;

	private InfoSettingData infoSettingData;

	private bool isInited;

	private List<string> jsonList = new List<string>(128);

	private InputField curEditInput;

	private float updateInterval = 0.5f;

	private float lastUpdateTime;

	private bool isInGame;

	private KeyCode currInputKeyCode;

	private Dictionary<EKBSet, Dictionary<InputField, string>> inputKeys = new Dictionary<EKBSet, Dictionary<InputField, string>>();

	private bool showInvalidTip;

	private bool isRestTeamCount;

	private void Start()
	{
		isInited = false;
		StartCoroutine(InitUI());
		SetOtherSeting();
	}

	public override void HandleEsc()
	{
		base.HandleEsc();
		if (!MonoSingleton<GamepadMapper>.Instance.ElementActionTip() && UIManager.Instance.HaveOpenUI("UISettingNew"))
		{
			MonoSingleton<GamepadMapper>.Instance.SavaData();
			UIManager.Instance.CloseUI("UISettingNew");
		}
	}

	private void SetOtherSeting()
	{
		int num = PlayerPrefs.GetInt("ShowMapWg");
		if (num == 0)
		{
			PlayerPrefs.SetInt("ShowMapWg", 2);
			num = 2;
		}
		m_showMapWgToggle.isOn = num == 1;
		m_showMapWgToggle.onValueChanged.RemoveAllListeners();
		m_showMapWgToggle.onValueChanged.AddListener(delegate(bool ison)
		{
			ShowSaveTip();
			if (ison)
			{
				PlayerPrefs.SetInt("ShowMapWg", 1);
			}
			else
			{
				PlayerPrefs.SetInt("ShowMapWg", 2);
			}
			if (MapManager.Instance != null && MapManager.Instance.curretMapView != null)
			{
				MapManager.Instance.curretMapView.ShowGrid(ison);
			}
		});
		int num2 = PlayerPrefs.GetInt("BattleCameraEffect");
		if (num2 == 0)
		{
			PlayerPrefs.SetInt("BattleCameraEffect", 1);
			num2 = 1;
		}
		m_battleCameraEffectToggle.isOn = num2 == 1;
		m_battleCameraEffectToggle.onValueChanged.RemoveAllListeners();
		m_battleCameraEffectToggle.onValueChanged.AddListener(delegate(bool ison)
		{
			ShowSaveTip();
			if (ison)
			{
				PlayerPrefs.SetInt("BattleCameraEffect", 1);
			}
			else
			{
				PlayerPrefs.SetInt("BattleCameraEffect", 2);
			}
		});
	}

	private void OnEnable()
	{
		isInited = false;
		StartCoroutine(InitUI());
		OnChangeGamepadUI(MonoSingleton<GameInputManager>.Instance.Controller.type == ControllerType.Joystick);
		GameEventManager.Instance.SetSelectGameObject(btn_Full.gameObject);
		EventSystem.Bind<bool>(EventName.OnChangeGamepadUI, OnChangeGamepadUI);
		EventSystem.Bind(EventName.OnUpdateQueueAction, OnUpdateQueueAction);
	}

	private void OnDisable()
	{
		isInited = false;
		EventSystem.UnBind<bool>(EventName.OnChangeGamepadUI, OnChangeGamepadUI);
		EventSystem.UnBind(EventName.OnUpdateQueueAction, OnUpdateQueueAction);
	}

	private void OnChangeGamepadUI(bool isShow)
	{
	}

	private void OnUpdateQueueAction()
	{
	}

	private KeyCode GetCurrInputKeyCode()
	{
		currInputKeyCode = KeyCode.None;
		foreach (KeyCode value in Enum.GetValues(typeof(KeyCode)))
		{
			if (Input.GetKeyDown(value))
			{
				currInputKeyCode = value;
				break;
			}
		}
		return currInputKeyCode;
	}

	private void Update()
	{
		if (!isInited || curSelectKb == EKBSet.Max)
		{
			return;
		}
		Dictionary<InputField, string> dictionary = inputKeys[curSelectKb];
		curEditInput = null;
		foreach (InputField key in dictionary.Keys)
		{
			if (key.isFocused)
			{
				curEditInput = key;
				int.TryParse(curEditInput.transform.parent.name, out keyIndex);
				break;
			}
		}
		if ((bool)curEditInput)
		{
			if (Input.GetKeyDown(KeyCode.Mouse0))
			{
				curEditInput.text = "鼠标左键";
			}
			else if (Input.GetKeyDown(KeyCode.Mouse1))
			{
				curEditInput.text = "鼠标右键";
			}
			else if (Input.GetKeyDown(KeyCode.Mouse2))
			{
				curEditInput.text = "鼠标中键";
			}
			else if (Input.GetKeyDown(KeyCode.Space))
			{
				curEditInput.text = "空格";
			}
			else if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("SettingNew");
			}
			else if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("SettingNew");
			}
			else if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("SettingNew");
			}
			else if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("SettingNew");
			}
			else if (Input.GetKeyDown(KeyCode.LeftShift))
			{
				curEditInput.text = "左SHIFT";
			}
			else if (Input.GetKeyDown(KeyCode.RightShift))
			{
				curEditInput.text = "右SHIFT";
			}
			else if (Input.GetKeyDown(KeyCode.LeftAlt))
			{
				curEditInput.text = "左ALT";
			}
			else if (Input.GetKeyDown(KeyCode.RightAlt))
			{
				curEditInput.text = "右ALT";
			}
			else if (Input.GetKeyDown(KeyCode.LeftControl))
			{
				curEditInput.text = "左CONTROL";
			}
			else if (Input.GetKeyDown(KeyCode.RightControl))
			{
				curEditInput.text = "右CONTROL";
			}
			else if (Input.GetKeyDown(KeyCode.Mouse3))
			{
				curEditInput.text = "鼠标侧下";
			}
			else if (Input.GetKeyDown(KeyCode.Mouse4))
			{
				curEditInput.text = "鼠标侧上";
			}
		}
	}

	private bool CheckInGame()
	{
		isInGame = Singleton<GDataManager>.Instance.playerData != null;
		return isInGame;
	}

	private IEnumerator InitUI()
	{
		if (!isInited)
		{
			while (!Singleton<GDataManager>.Instance.SettingDataLoaded)
			{
				yield return null;
			}
			CheckInGame();
			infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
			img_lightSave = btn_SaveKeys.transform.Find("go_Select").GetComponent<Image>();
			img_lightSave.enabled = false;
			LoadJsonData();
			InitCommonBtns();
			InitResolutionPanel();
			InitSoundPanel();
			InitKeyPanel();
			InitCustomSetting();
			isInited = true;
			dropdown.value = infoSettingData.idx;
		}
	}

	private void InitCommonBtns()
	{
		btn_Return.onClick.AddListener(delegate
		{
			if (img_lightSave.enabled)
			{
				string content = ((!WordManager.Singleton.Open) ? "是否保存修改？" : WordManager.Singleton.GetWord(865));
				UIManager.Instance.ShowUI<UITip>().ShowTip("提示", content, delegate
				{
					SaveSettingData();
					UIManager.Instance.CloseUI("UISettingNew");
					if (!SceneManager.GetActiveScene().name.Contains("Map"))
					{
						UIManager.Instance.OpenUI<UILogin>();
					}
				}, delegate
				{
					Singleton<GDataManager>.Instance.InitSeting();
					infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
					SetFull(infoSettingData.isFull);
					sb_Music.value = infoSettingData.soundVolume;
					sb_SFX.value = infoSettingData.soundEffect;
					UIManager.Instance.CloseUI("UISettingNew");
					if (!SceneManager.GetActiveScene().name.Contains("Map"))
					{
						UIManager.Instance.OpenUI<UILogin>();
					}
				});
			}
			else
			{
				MonoSingleton<GamepadMapper>.Instance.SavaData();
				UIManager.Instance.CloseUI("UISettingNew");
				if (!SceneManager.GetActiveScene().name.Contains("Map"))
				{
					UIManager.Instance.OpenUI<UILogin>();
				}
			}
			EventSystem.Fire(EventName.SetLockRun, arg1: true);
		});
		btn_Read.onClick.RemoveAllListeners();
		btn_Read.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UISettingNew");
			UIManager.Instance.OpenUI("UIGameArchive");
		});
	}

	private void OnSwitchTopRightTab(int tabIndex)
	{
		switch (tabIndex)
		{
		}
	}

	private void SaveSettingData()
	{
		_ = inputKeys[curSelectKb];
		List<string> list = new List<string>();
		Transform transform = null;
		switch (curSelectKb)
		{
		case EKBSet.KeyMouse:
			transform = content_KeyMouse;
			break;
		case EKBSet.Keyboard:
			transform = content_Keyboard;
			break;
		case EKBSet.HandShank:
			transform = content_Shoubing;
			break;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			list.Add(transform.GetChild(i).GetComponentInChildren<InputField>().text);
		}
		int num = 0;
		infoSettingData.skill1 = list[num++];
		infoSettingData.skill2 = list[num++];
		infoSettingData.skill3 = list[num++];
		infoSettingData.skill4 = list[num++];
		infoSettingData.skill5 = list[num++];
		infoSettingData.magic = list[num++];
		infoSettingData.qingKung = list[num++];
		infoSettingData.icon1 = list[num++];
		infoSettingData.icon2 = list[num++];
		infoSettingData.block = list[num++];
		infoSettingData.breakOut = list[num++];
		infoSettingData.jump = list[num++];
		infoSettingData.leap = list[num++];
		infoSettingData.putten = list[num++];
		infoSettingData.thump = list[num++];
		infoSettingData.up = list[num++];
		infoSettingData.down = list[num++];
		infoSettingData.left = list[num++];
		infoSettingData.right = list[num++];
		SaveSet();
		foreach (string item in list)
		{
			jsonList.Add(item);
		}
		jsonList.Add(infoSettingData.idx.ToString());
		Singleton<GameLocalDataManager>.Instance.SaveJsonByName(jsonList, "SettingInfoJson");
		SaveSet();
		foreach (KeyValuePair<EKBSet, Dictionary<InputField, string>> inputKey in inputKeys)
		{
			foreach (string value in inputKey.Value.Values)
			{
				jsonList.Add(value);
			}
		}
		jsonList.Add(infoSettingData.idx.ToString());
		Singleton<GameLocalDataManager>.Instance.SaveJsonByName(jsonList, "SettingJson");
	}

	private void SaveSet()
	{
		jsonList.Clear();
		jsonList.Add(infoSettingData.weight.ToString());
		jsonList.Add(infoSettingData.height.ToString());
		jsonList.Add(infoSettingData.isFull.ToString());
		jsonList.Add(infoSettingData.isOpenViolence.ToString());
		jsonList.Add(infoSettingData.soundEffect.ToString());
		jsonList.Add(infoSettingData.soundVolume.ToString());
		jsonList.Add(infoSettingData.index.ToString());
	}

	private void LoadJsonData()
	{
		string[] settingJsonStrArray = Singleton<GDataManager>.Instance.GetSettingJsonStrArray();
		jsonList.Clear();
		for (int i = 0; i < settingJsonStrArray.Length; i++)
		{
			jsonList.Add(settingJsonStrArray[i]);
		}
		EventSystem.Fire(EventName.SetLockRun, arg1: true);
	}

	private void SetFull(bool isFull)
	{
		List<WindowData> windowData = Singleton<GDataManager>.Instance.WindowData;
		int idx = infoSettingData.idx;
		infoSettingData.isFull = isFull;
		Screen.SetResolution(windowData[idx].weight, windowData[idx].hight, infoSettingData.isFull);
		if (infoSettingData.isFull)
		{
			Cursor.lockState = CursorLockMode.Confined;
			img_Full.gameObject.SetActive(value: true);
			img_Window.gameObject.SetActive(value: false);
			ShowSaveTip();
		}
		else
		{
			Cursor.lockState = CursorLockMode.None;
			img_Full.gameObject.SetActive(value: false);
			img_Window.gameObject.SetActive(value: true);
			ShowSaveTip();
		}
	}

	private void InitResolutionPanel()
	{
		dropdown.options.Clear();
		List<WindowData> wdData = Singleton<GDataManager>.Instance.WindowData;
		for (int i = 0; i < wdData.Count; i++)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			optionData.text = wdData[i].weight + "X" + wdData[i].hight;
			dropdown.options.Add(optionData);
		}
		dropdown.onValueChanged.RemoveAllListeners();
		dropdown.onValueChanged.AddListener(delegate(int idx)
		{
			int weight = wdData[idx].weight;
			int hight = wdData[idx].hight;
			infoSettingData.idx = idx;
			infoSettingData.weight = weight;
			infoSettingData.height = hight;
			Screen.SetResolution(weight, hight, infoSettingData.isFull);
			ShowSaveTip();
		});
		dropdown.SetValueWithoutNotify(infoSettingData.idx);
		dropdown.captionText.text = dropdown.options[infoSettingData.idx].text;
		RectTransform component = dropdown.GetComponentInChildren<ScrollRect>(includeInactive: true).GetComponent<RectTransform>();
		Vector2 sizeDelta = component.sizeDelta;
		sizeDelta.y = Singleton<GDataManager>.Instance.WindowData.Count * 30;
		component.sizeDelta = sizeDelta;
		img_Full.gameObject.SetActive(infoSettingData.isFull);
		img_Window.gameObject.SetActive(!infoSettingData.isFull);
		btn_Full.onClick.RemoveAllListeners();
		btn_Full.onClick.AddListener(delegate
		{
			if (!infoSettingData.isFull)
			{
				SetFull(isFull: true);
			}
		});
		btn_Window.onClick.RemoveAllListeners();
		btn_Window.onClick.AddListener(delegate
		{
			if (infoSettingData.isFull)
			{
				SetFull(isFull: false);
			}
		});
		btn_ResetResolution.onClick.RemoveAllListeners();
		btn_ResetResolution.onClick.AddListener(delegate
		{
			SettingOtherData settingOtherData = Singleton<GDataManager>.Instance.SettingOtherData[0];
			dropdown.value = settingOtherData.idx;
			img_Full.gameObject.SetActive(settingOtherData.isFull);
			img_Window.gameObject.SetActive(!settingOtherData.isFull);
			Screen.SetResolution(wdData[settingOtherData.idx].weight, wdData[settingOtherData.idx].hight, settingOtherData.isFull);
			infoSettingData.weight = wdData[settingOtherData.idx].weight;
			infoSettingData.height = wdData[settingOtherData.idx].hight;
			infoSettingData.isFull = settingOtherData.isFull;
			infoSettingData.idx = settingOtherData.idx;
			ShowSaveTip();
		});
	}

	private void InitSoundPanel()
	{
		sb_Music.value = infoSettingData.soundVolume;
		sb_SFX.value = infoSettingData.soundEffect;
		text_MusicVolume.text = Math.Round(infoSettingData.soundVolume, 2) * 100.0 + "%";
		text_SFXVolume.text = Math.Round(infoSettingData.soundEffect, 2) * 100.0 + "%";
		sb_Music.onValueChanged.RemoveAllListeners();
		sb_Music.onValueChanged.AddListener(delegate(float value)
		{
			text_MusicVolume.text = Math.Round(value, 2) * 100.0 + "%";
			infoSettingData.soundVolume = value;
			SetVolume();
			ShowSaveTip();
		});
		sb_SFX.onValueChanged.RemoveAllListeners();
		sb_SFX.onValueChanged.AddListener(delegate(float value)
		{
			text_SFXVolume.text = Math.Round(value, 2) * 100.0 + "%";
			infoSettingData.soundEffect = value;
			SetVolume();
			ShowSaveTip();
		});
		btn_ResetSound.onClick.RemoveAllListeners();
		btn_ResetSound.onClick.AddListener(delegate
		{
			List<SettingOtherData> settingOtherData = Singleton<GDataManager>.Instance.SettingOtherData;
			float music = settingOtherData[0].music;
			float effect = settingOtherData[0].effect;
			text_MusicVolume.text = Math.Round(music, 2) * 100.0 + "%";
			text_SFXVolume.text = Math.Round(effect, 2) * 100.0 + "%";
			sb_Music.value = music;
			sb_SFX.value = effect;
			infoSettingData.soundEffect = effect;
			infoSettingData.soundVolume = music;
			SetVolume();
			ShowSaveTip();
		});
	}

	private void SetVolume()
	{
		SoundManager.Instance.SetMusicVolume();
	}

	private void InitKeyPanel()
	{
		inputKeys.Clear();
		btn_SaveKeys.onClick.RemoveAllListeners();
		btn_SaveKeys.onClick.AddListener(delegate
		{
			SaveSettingData();
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "OK" : "保存成功！", 0L);
			ShowSaveTip(bShow: false);
			MonoSingleton<GamepadMapper>.Instance.SavaData();
		});
		InitKeyMouse();
		InitKeyBoard();
		curSelectKb = (EKBSet)infoSettingData.index;
		UpdateOutline();
	}

	private void ShowSaveTip(bool bShow = true)
	{
		img_lightSave.enabled = bShow;
	}

	private void UpdateOutline()
	{
		outlines[0].enabled = curSelectKb == EKBSet.KeyMouse;
		outlines[1].enabled = curSelectKb == EKBSet.Keyboard;
		outlines[2].enabled = curSelectKb == EKBSet.HandShank;
		foreach (KeyValuePair<EKBSet, Dictionary<InputField, string>> inputKey in inputKeys)
		{
			foreach (InputField key in inputKey.Value.Keys)
			{
				key.interactable = curSelectKb == inputKey.Key;
			}
		}
	}

	private void InitKeyMouse()
	{
		Scrollbar componentInChildren = btn_KeyMouse.transform.GetComponentInChildren<Scrollbar>();
		InitKeyList(EKBSet.KeyMouse, componentInChildren);
		btn_KMReset.onClick.RemoveAllListeners();
		btn_KMReset.onClick.AddListener(delegate
		{
			if (curSelectKb == EKBSet.KeyMouse)
			{
				Dictionary<int, SettingData> settingData = Singleton<GDataManager>.Instance.SettingData;
				Dictionary<InputField, string> dictionary = inputKeys[EKBSet.KeyMouse];
				int num = 0;
				Dictionary<InputField, string> dictionary2 = new Dictionary<InputField, string>();
				foreach (KeyValuePair<InputField, string> item in dictionary)
				{
					item.Key.SetTextWithoutNotify(settingData[num].key1);
					dictionary2.Add(item.Key, settingData[num].key1);
					num++;
				}
				inputKeys[EKBSet.KeyMouse] = dictionary2;
				ShowSaveTip();
			}
		});
		btn_KeyMouse.onClick.RemoveAllListeners();
		btn_KeyMouse.onClick.AddListener(delegate
		{
			curSelectKb = EKBSet.KeyMouse;
			infoSettingData.index = 0;
			UpdateOutline();
			ShowSaveTip();
		});
	}

	private void InitKeyBoard()
	{
		Scrollbar componentInChildren = btn_Keyboard.transform.GetComponentInChildren<Scrollbar>();
		InitKeyList(EKBSet.Keyboard, componentInChildren);
		btn_KBReset.onClick.RemoveAllListeners();
		btn_KBReset.onClick.AddListener(delegate
		{
			if (curSelectKb == EKBSet.Keyboard)
			{
				Dictionary<int, SettingData> settingData = Singleton<GDataManager>.Instance.SettingData;
				Dictionary<InputField, string> dictionary = inputKeys[EKBSet.Keyboard];
				int num = 0;
				Dictionary<InputField, string> dictionary2 = new Dictionary<InputField, string>();
				foreach (KeyValuePair<InputField, string> item in dictionary)
				{
					item.Key.SetTextWithoutNotify(settingData[num].key2);
					dictionary2.Add(item.Key, settingData[num].key2);
					num++;
				}
				inputKeys[EKBSet.Keyboard] = dictionary2;
				ShowSaveTip();
			}
		});
		btn_Keyboard.onClick.RemoveAllListeners();
		btn_Keyboard.onClick.AddListener(delegate
		{
			curSelectKb = EKBSet.Keyboard;
			infoSettingData.index = 1;
			UpdateOutline();
			ShowSaveTip();
		});
	}

	private void InitJoystick()
	{
		btn_SBReset.onClick.RemoveAllListeners();
		btn_SBReset.onClick.AddListener(delegate
		{
			if (curSelectKb == EKBSet.HandShank)
			{
				SetDefaultHandShankKey();
				ShowSaveTip();
			}
		});
		btn_Shoubing.onClick.RemoveAllListeners();
		btn_Shoubing.onClick.AddListener(delegate
		{
			curSelectKb = EKBSet.HandShank;
			infoSettingData.index = 2;
			UpdateOutline();
		});
		List<InputAction> allAction = MonoSingleton<GamepadMapper>.Instance.GetBattleAction();
		content_Shoubing.SimplePool(allAction.Count, delegate(Transform trans, int index)
		{
			InputAction action = allAction[index];
			ControllerMap controllerMap = MonoSingleton<GameInputManager>.Instance.GetControllerMap();
			if (controllerMap != null)
			{
				ActionElementMap actionElementMap = controllerMap.AllMaps.ToList().Find((ActionElementMap element) => element.actionId == action.id);
				if (action.type == InputActionType.Button)
				{
					trans.GetComponent<ActionElement>().SetActionElement(action, AxisRange.Positive, controllerMap, actionElementMap);
				}
				else if (action.type == InputActionType.Axis)
				{
					if (string.IsNullOrEmpty(action.positiveDescriptiveName))
					{
						trans.GetComponent<ActionElement>().SetActionElement(action, AxisRange.Negative, controllerMap, actionElementMap);
					}
					else
					{
						trans.GetComponent<ActionElement>().SetActionElement(action, AxisRange.Positive, controllerMap, actionElementMap);
					}
				}
			}
			else
			{
				trans.GetComponent<ActionElement>().SetActionElement(action, AxisRange.Positive, null, null);
			}
			if (action.name.Equals("Menu") || action.name.Contains("BattleMove") || action.name.Contains("BattleMoveX") || action.name.Contains("BattleMoveY"))
			{
				trans.gameObject.SetActive(value: false);
			}
		});
	}

	private void SetDefaultHandShankKey()
	{
		Dictionary<int, SettingData> settingData = Singleton<GDataManager>.Instance.SettingData;
		Dictionary<InputField, string> dictionary = inputKeys[EKBSet.HandShank];
		int num = 0;
		Dictionary<InputField, string> dictionary2 = new Dictionary<InputField, string>();
		foreach (KeyValuePair<InputField, string> item in dictionary)
		{
			item.Key.SetTextWithoutNotify(settingData[num].key3);
			dictionary2.Add(item.Key, settingData[num].key3);
			num++;
		}
		inputKeys[EKBSet.HandShank] = dictionary2;
	}

	private void InitKeyList(EKBSet kbset, Scrollbar sb = null)
	{
		showInvalidTip = false;
		Dictionary<int, SettingData> settingData = Singleton<GDataManager>.Instance.SettingData;
		Transform parent = null;
		int num = 7;
		switch (kbset)
		{
		case EKBSet.KeyMouse:
			parent = content_KeyMouse.transform;
			num = 7;
			break;
		case EKBSet.Keyboard:
			parent = content_Keyboard.transform;
			num = 26;
			break;
		case EKBSet.HandShank:
			parent = content_Shoubing.transform;
			num = 45;
			break;
		}
		Dictionary<InputField, string> dictionary = new Dictionary<InputField, string>(32);
		dictionary.Clear();
		parent.DestroyAllChild();
		for (int i = 0; i < settingData.Count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(item_go);
			gameObject.SetActive(value: true);
			gameObject.name = i.ToString() ?? "";
			gameObject.transform.SetParent(parent);
			gameObject.transform.localScale = Vector3.one;
			Text component = gameObject.transform.Find("txt_Name").GetComponent<Text>();
			string text = ((!WordManager.Singleton.Open) ? settingData[i].name1.Trim() : settingData[i].name2.Trim());
			text = text.Replace("\\n", "\n");
			component.text = text;
			InputField input = gameObject.transform.Find("input_Go").GetComponent<InputField>();
			input.text = jsonList[i + num];
			dictionary[input] = input.text;
			input.onEndEdit.RemoveAllListeners();
			input.onEndEdit.AddListener(delegate(string value)
			{
				if (!showInvalidTip)
				{
					Dictionary<InputField, string> dictionary2 = inputKeys[curSelectKb];
					string text2 = value.ToUpper();
					input.text = text2;
					dictionary2[input] = text2;
					ShowSaveTip();
				}
			});
			input.onValueChanged.RemoveAllListeners();
			input.onValueChanged.AddListener(async delegate(string value)
			{
				Dictionary<InputField, string> dic = inputKeys[curSelectKb];
				if (!showInvalidTip)
				{
					if (value == " ")
					{
						await UniTask.Yield();
						value = input.text;
					}
					string content = ((!WordManager.Singleton.Open) ? Singleton<LanguageManager>.Instance.GetTextByKey("UnsupportedInputKeycode") : WordManager.Singleton.GetWord(864));
					if (value.Length > 1 && value != "鼠标左键" && value != "方向键上" && value != "方向键下" && value != "方向键左" && value != "方向键右" && value != "左SHIFT" && value != "右SHIFT" && value != "左CONTROL" && value != "右CONTROL" && value != "鼠标右键" && value != "鼠标侧下" && value != "鼠标侧上" && value != "空格" && value != "左ALT" && value != "右ALT" && value != "鼠标中键" && value != "MOUSE0" && value != "MOUSE1" && value != "MOUSE2" && value != "LALT" && value != "RALT" && value != "LCONTROL" && value != "RCONTROL" && value != "LSHIFT" && value != "RSHIFT" && value != "SPACE" && value != "空格")
					{
						ShowInvalidTip(content);
					}
					else
					{
						GetCurrInputKeyCode();
						if (currInputKeyCode != KeyCode.None)
						{
							string text2 = currInputKeyCode.ToString();
							if (text2.Contains("Keypad"))
							{
								ShowInvalidTip(Singleton<LanguageManager>.Instance.GetTextByKey("UnsupportedInputKeycode_Keypad", text2));
								return;
							}
						}
						if (value.Length == 1)
						{
							string pattern = "[\\u4e00-\\u9fa5]";
							if (Regex.IsMatch(input.text, pattern))
							{
								ShowInvalidTip(content);
								return;
							}
							char c = value[0];
							if (!char.IsLetterOrDigit(c))
							{
								ShowInvalidTip(content);
								return;
							}
							value = value.ToUpper();
							switch (c)
							{
							case '\u3000':
								value = ' '.ToString();
								input.text = value;
								break;
							case '！':
							case '＂':
							case '＃':
							case '＄':
							case '％':
							case '＆':
							case '＇':
							case '（':
							case '）':
							case '＊':
							case '＋':
							case '，':
							case '－':
							case '．':
							case '／':
							case '０':
							case '１':
							case '２':
							case '３':
							case '４':
							case '５':
							case '６':
							case '７':
							case '８':
							case '９':
							case '：':
							case '；':
							case '＜':
							case '＝':
							case '＞':
							case '？':
							case '＠':
							case 'Ａ':
							case 'Ｂ':
							case 'Ｃ':
							case 'Ｄ':
							case 'Ｅ':
							case 'Ｆ':
							case 'Ｇ':
							case 'Ｈ':
							case 'Ｉ':
							case 'Ｊ':
							case 'Ｋ':
							case 'Ｌ':
							case 'Ｍ':
							case 'Ｎ':
							case 'Ｏ':
							case 'Ｐ':
							case 'Ｑ':
							case 'Ｒ':
							case 'Ｓ':
							case 'Ｔ':
							case 'Ｕ':
							case 'Ｖ':
							case 'Ｗ':
							case 'Ｘ':
							case 'Ｙ':
							case 'Ｚ':
							case '［':
							case '＼':
							case '］':
							case '\uff3e':
							case '\uff3f':
							case '\uff40':
							case 'ａ':
							case 'ｂ':
							case 'ｃ':
							case 'ｄ':
							case 'ｅ':
							case 'ｆ':
							case 'ｇ':
							case 'ｈ':
							case 'ｉ':
							case 'ｊ':
							case 'ｋ':
							case 'ｌ':
							case 'ｍ':
							case 'ｎ':
							case 'ｏ':
							case 'ｐ':
							case 'ｑ':
							case 'ｒ':
							case 'ｓ':
							case 'ｔ':
							case 'ｕ':
							case 'ｖ':
							case 'ｗ':
							case 'ｘ':
							case 'ｙ':
							case 'ｚ':
							case '｛':
							case '｜':
							case '｝':
							case '～':
								value = ((char)(c - 65248)).ToString();
								input.text = value;
								break;
							}
						}
						if (!(value == dic[input]))
						{
							InputField colInput = null;
							foreach (KeyValuePair<InputField, string> item in dic)
							{
								if (value.Equals(item.Value))
								{
									colInput = item.Key;
									break;
								}
							}
							if (colInput != null && colInput != input)
							{
								string content2 = ((!WordManager.Singleton.Open) ? "键值重复是否继续？" : WordManager.Singleton.GetWord(863));
								showInvalidTip = true;
								UIManager.Instance.ShowUI<UITip>().ShowTip("提示", content2, delegate
								{
									colInput.text = "";
									input.text = value;
									dic[input] = value;
									dic[colInput] = "";
									ShowSaveTip();
									showInvalidTip = false;
								}, delegate
								{
									input.text = dic[input];
									showInvalidTip = false;
								});
							}
						}
					}
				}
				void ShowInvalidTip(string content3)
				{
					showInvalidTip = true;
					UIManager.Instance.ShowUI<UITip>().ShowTip("提示", content3, delegate
					{
						input.text = dic[input];
						showInvalidTip = false;
					}, null, hideCancelBtn: true);
				}
			});
			this.DelayDoSomething(0.2f, delegate
			{
				if (sb != null)
				{
					sb.onValueChanged.Invoke(1f);
				}
			});
		}
		inputKeys.Add(kbset, dictionary);
		if (kbset == EKBSet.HandShank)
		{
			SetDefaultHandShankKey();
		}
	}

	private void InitCustomSetting()
	{
		isRestTeamCount = false;
		SetToggleEvent();
		SetTeamTglEvent();
		btn_ResetTime.onClick.RemoveAllListeners();
		btn_ResetTime.onClick.AddListener(delegate
		{
			isRestTeamCount = true;
			UpdateToggleState(1);
			UpdateTeamToggleState(0);
		});
		if (PlayerPrefs.GetInt("SavaTime") <= 0)
		{
			UpdateToggleState(1);
		}
		else
		{
			UpdateToggleState(PlayerPrefs.GetInt("SavaTime") - 1);
		}
		if (Singleton<GDataManager>.Instance.playerData != null)
		{
			UpdateTeamToggleState(Singleton<GDataManager>.Instance.playerData.teamCount);
		}
	}

	private void SetToggleEvent()
	{
		for (int i = 0; i < savaTimeTrans.childCount; i++)
		{
			int index = i;
			Toggle component = savaTimeTrans.GetChild(index).GetComponent<Toggle>();
			component.onValueChanged.RemoveAllListeners();
			component.onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn && PlayerPrefs.GetInt("SavaTime") - 1 != index)
				{
					PlayerPrefs.SetInt("SavaTime", index + 1);
					EventSystem.Fire(EventName.OnSavaTime);
				}
			});
		}
	}

	private void UpdateToggleState(int index)
	{
		for (int i = 0; i < savaTimeTrans.childCount; i++)
		{
			savaTimeTrans.GetChild(i).GetComponent<Toggle>().isOn = i == index;
		}
	}

	private void SetTeamTglEvent()
	{
		for (int i = 0; i < saveBattleTeamTrans.childCount; i++)
		{
			int index = i;
			Toggle component = saveBattleTeamTrans.GetChild(index).GetComponent<Toggle>();
			component.onValueChanged.RemoveAllListeners();
			component.onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn && Singleton<GDataManager>.Instance.playerData != null && Singleton<GDataManager>.Instance.playerData.teamCount != index)
				{
					if (isRestTeamCount)
					{
						Singleton<GDataManager>.Instance.playerData.teamCount = index;
					}
					else
					{
						Singleton<GDataManager>.Instance.playerData.m_allBattle.Clear();
						Singleton<GDataManager>.Instance.playerData.teamCount = index;
					}
				}
			});
		}
		saveBattleTeamTrans.gameObject.SetActive(Singleton<GDataManager>.Instance.playerData != null);
		teamNameObj.SetActive(Singleton<GDataManager>.Instance.playerData != null);
	}

	private void UpdateTeamToggleState(int index)
	{
		for (int i = 0; i < saveBattleTeamTrans.childCount; i++)
		{
			saveBattleTeamTrans.GetChild(i).GetComponent<Toggle>().isOn = i == index;
		}
	}
}
