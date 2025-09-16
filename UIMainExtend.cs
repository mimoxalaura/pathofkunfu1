using System;
using System.Collections.Generic;
using System.Drawing;
using Gamepad;
using Gamepad.GamepadEventSystem;
using GProject.Data;
using IEvent;
using Rewired;
using UI.Data;
using UI.UIRoleAttribute;
using UI.UIRoleAttribute.Data;
using UI.UISwordVillageGM;
using UnityEngine;
using UnityEngine.UI;

public class UIMainExtend : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("MainObj/GoldFinger")]
	private GameObject m_goldFinger;

	[SerializeField]
	[BindField("MainObj/GoldFinger")]
	private Canvas canvas_goldFinger;

	[SerializeField]
	[BindField("MainObj/GoldFinger/Button")]
	private Button m_goldFingerBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin")]
	private GameObject m_goldFingerWin;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/NoBtn")]
	private Button m_closeGoldFingerBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/InputFieldId")]
	private InputField m_itemId;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/InputFieldNum")]
	private InputField m_itemNum;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/ItemYesBtn")]
	private Button m_addItemBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/WdYesBtn")]
	private Button m_wuDiBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/JjYesBtn")]
	private Button m_jjBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/SunnyBtn")]
	private Button m_sunnyBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/RainyBtn")]
	private Button m_rainyBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/ThunderyBtn")]
	private Button m_thunderyBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/SnowBtn")]
	private Button m_snowBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/SreasyBtn")]
	private Button m_SreasyBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/AddTimeBtn")]
	private Button m_addTimeBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/TimeAccelBtn")]
	private Button m_timeAccelBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/TimeInput")]
	private InputField m_timeInput;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/DropdownWuXue")]
	private Dropdown m_dropdownWuXue;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/InputFieldBattleId")]
	private InputField m_inputFieldBattleId;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/BattleBtn")]
	private Button m_battleBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/InputFieldAnimationSpeed")]
	private InputField m_inputFieldAnimationSpeed;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/LoveInput")]
	private InputField m_inputLove;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/NpcSPInput")]
	private InputField m_inputNpcSp;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/PlayerSPInput")]
	private InputField m_inputPlayerSp;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/AddLoveBtn")]
	private Button m_LoveBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/AddNpcSPBtn")]
	private Button m_npcSpBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/AddPlayerSPBtn")]
	private Button m_playerSpBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/mialInput")]
	private InputField m_mailInput;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/contentInput")]
	private InputField m_contentInput;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/SendMailBtn")]
	private Button m_sendMailBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/mapcontentInput")]
	private InputField m_mapContentInput;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/mapBtn")]
	private Button m_mapSendMailBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/ArrestInput")]
	private InputField m_arrestInput;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/AddArrestBtn")]
	private Button m_arrestBtn;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/gang/input")]
	private InputField input_gangRelation;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/gang/Btn")]
	private Button btn_gangRelation;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/gang/input_1")]
	private InputField input_gangMoney;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/gang/Btn_1")]
	private Button btn_gangMoney;

	[SerializeField]
	[BindField("MainObj/GoldFinger/GoldDataWin/gang/Btn_2")]
	private Button btn_gangMaskRefesh;

	private (KeyCode, KeyCode) qingKungItem;

	private (KeyCode, KeyCode) leapItem;

	private SystemMenuViewData _viewData;

	public float storySkipIntervalTime = 0.1f;

	public float storySkipHoldTime = 1f;

	private float storySkipCheckTime;

	private float storySkipHoldCheckTime;

	private bool storySkipHolding;

	private void Awake()
	{
		EventSystem.Bind<bool>(EventName.SetLockRun, OnSetLockRun);
		GameEventManager.Instance.AddButtonDownInputEvent(OpenUIMap, GameEventManager.Instance.GamePlayEvents[2]);
		GameEventManager.Instance.AddButtonDownInputEvent(OpenUIBag, GameEventManager.Instance.GamePlayEvents[3]);
		GameEventManager.Instance.AddButtonDownInputEvent(OpenUITask, GameEventManager.Instance.GamePlayEvents[4]);
		GameEventManager.Instance.AddButtonDownInputEvent(OpenUIMartialArts, GameEventManager.Instance.GamePlayEvents[5]);
		GameEventManager.Instance.AddButtonDownInputEvent(OpenUIRoleAttribute, GameEventManager.Instance.GamePlayEvents[6]);
		GameEventManager.Instance.AddButtonDownInputEvent(OpenMailUI, GameEventManager.Instance.GamePlayEvents[7]);
		GameEventManager.Instance.AddButtonDownInputEvent(StartFly, GameEventManager.Instance.GamePlayEvents[9]);
		GameEventManager.Instance.AddButtonDownInputEvent(OpenUISettingMenu, GameEventManager.Instance.GamePlayEvents[10]);
		MonoSingleton<GameInputManager>.Instance.Player?.AddInputEventDelegate(MapInteraction, UpdateLoopType.Update, InputActionEventType.ButtonJustReleased, GameEventManager.Instance.GamePlayEvents[11]);
		GameEventManager.Instance.AddButtonDownInputEvent(OpenWorldTimeUI, GameEventManager.Instance.GamePlayEvents[13]);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<bool>(EventName.SetLockRun, OnSetLockRun);
		if (!(GameEventManager.Instance == null))
		{
			GameEventManager.Instance.RemoveInputEvent(OpenUIMap);
			GameEventManager.Instance.RemoveInputEvent(OpenUIBag);
			GameEventManager.Instance.RemoveInputEvent(OpenUITask);
			GameEventManager.Instance.RemoveInputEvent(OpenUIMartialArts);
			GameEventManager.Instance.RemoveInputEvent(OpenUIRoleAttribute);
			GameEventManager.Instance.RemoveInputEvent(OpenUISettingMenu);
			GameEventManager.Instance.RemoveInputEvent(MapInteraction);
			GameEventManager.Instance.RemoveInputEvent(StartFly);
			GameEventManager.Instance.RemoveInputEvent(OpenMailUI);
			GameEventManager.Instance.RemoveInputEvent(OpenWorldTimeUI);
		}
	}

	private bool CheckedQuickOpen()
	{
		if (GamePlaySingleton<GuideManager>.Instance.IsOnGuide)
		{
			return false;
		}
		if (MapManager.Instance == null || MapManager.Instance.curretMapView == null)
		{
			return false;
		}
		if ((bool)MapManager.Instance && MapManager.Instance.IsShowFlyChoose)
		{
			return false;
		}
		if (UIManager.Instance.HaveOpenUI("UISettingNew"))
		{
			return false;
		}
		if (UIMain.backToLightByShow)
		{
			return false;
		}
		return CheckRoleInZhuMap();
	}

	private bool CheckedFly()
	{
		if (!CheckRoleInZhuMap())
		{
			return false;
		}
		if (GameManager.Instance.IsOnTalk)
		{
			return false;
		}
		GameManager.Instance.canOutTalk = false;
		if (GameManager.Instance.IsLoadingMap())
		{
			return false;
		}
		if (MapManager.Instance.IsFlying)
		{
			return false;
		}
		return true;
	}

	private bool CheckQuickOpenMenu()
	{
		if (GamePlaySingleton<GuideManager>.Instance.IsOnGuide)
		{
			return false;
		}
		if (MapManager.Instance == null || MapManager.Instance.curretMapView == null)
		{
			return false;
		}
		if ((bool)MapManager.Instance && MapManager.Instance.IsShowFlyChoose)
		{
			return false;
		}
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (!uI)
		{
			return false;
		}
		if (UIManager.Instance.HaveOpenUI("UICollect"))
		{
			return false;
		}
		if (uI.playerOverStartAnmation == 1)
		{
			uI.CloseStartAnmation();
			return false;
		}
		if (!uI.RoleInZhuMap())
		{
			return false;
		}
		if (UIManager.Instance.IsOpenPopWin("UIRoleAttributeNpc"))
		{
			UIManager.Instance.CloseAllPopWinItems();
			return false;
		}
		if (!IsListenEsc())
		{
			return false;
		}
		return true;
	}

	private void OpenUIMap(InputActionEventData eventData)
	{
		if (CheckedQuickOpen())
		{
			if (UIManager.Instance.HaveOpenUI("UIMap"))
			{
				UIMap.CloseView();
			}
			else
			{
				UIMap.OpenView();
			}
		}
	}

	private void OpenUIBag(InputActionEventData eventData)
	{
		if (!CheckedQuickOpen())
		{
			return;
		}
		if (UIManager.Instance.HaveOpenUI("UIRoleAttribute"))
		{
			UIManager.Instance.CloseUI("UIRoleAttribute");
			return;
		}
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (uI != null)
		{
			uI.ShowRoleAttribute(1);
		}
	}

	private void OpenUITask(InputActionEventData eventData)
	{
		if (!CheckedQuickOpen())
		{
			return;
		}
		if (UIManager.Instance.HaveOpenUI("UIRoleAttribute"))
		{
			UIManager.Instance.CloseUI("UIRoleAttribute");
			return;
		}
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (uI != null)
		{
			uI.ShowRoleAttribute(7);
		}
	}

	private void OpenUIMartialArts(InputActionEventData eventData)
	{
		if (!CheckedQuickOpen())
		{
			return;
		}
		if (UIManager.Instance.HaveOpenUI("UIRoleAttribute"))
		{
			UIManager.Instance.CloseUI("UIRoleAttribute");
			return;
		}
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (uI != null)
		{
			uI.ShowRoleAttribute(3);
		}
	}

	private void OpenUIRoleAttribute(InputActionEventData eventData)
	{
		if (CheckedQuickOpen())
		{
			UIMain uI = UIManager.Instance.GetUI<UIMain>();
			if ((bool)uI)
			{
				RoleAttributeViewData data = new RoleAttributeViewData
				{
					NpcData = null,
					PageIndex = 0,
					OpenType = 1
				};
				UIManager.Instance.OpenUI<UIRoleAttribute>(data);
				uI.GoWorldTime(isGo: false);
			}
		}
	}

	private void OpenUISettingMenu(InputActionEventData eventData)
	{
		if (!CheckQuickOpenMenu())
		{
			return;
		}
		if (UIManager.Instance.HaveOpenUI("UISystemMenu"))
		{
			if (UIManager.Instance.GetUI("UISystemMenu").GetComponent<UISystemMenu>().GetMenuType() != ESystemMenuType.Dead)
			{
				UIManager.Instance.CloseUI("UISystemMenu");
			}
			return;
		}
		if (_viewData == null)
		{
			_viewData = new SystemMenuViewData();
		}
		_viewData.IsBattle = false;
		_viewData.MenuType = ESystemMenuType.Normal;
		UIManager.Instance.OpenUI<UISystemMenu>(_viewData);
	}

	private void MapInteraction(InputActionEventData eventData)
	{
		if (!GamePlaySingleton<GuideManager>.Instance.IsOnGuide && !(MapManager.Instance == null) && !(MapManager.Instance.curretMapView == null) && !UIManager.Instance.HaveOpenUI("UISettingNew") && (bool)MapManager.Instance && MapManager.Instance.Player.GetCurrectRoleAnimationName().Contains("npc_daiji") && (CheckRoleInZhuMapOther() || UIManager.Instance.IsOpenPopWin("TouchOutPopWin")) && !UIManager.Instance.isUIOpen)
		{
			MapManager.Instance.HideFlyTileViews();
			if (UIManager.Instance.IsOpenPopWin("TouchOutPopWin"))
			{
				UIManager.Instance.ClosePopWin("TouchOutPopWin");
				return;
			}
			UIManager.Instance.OpenPopWin(new TipsShowContect
			{
				isShow = true,
				m_pathName = "Prefab/PopWin/",
				m_prefabName = "TouchOutPopWin"
			});
		}
	}

	private void OpenMailUI(InputActionEventData eventData)
	{
		if (CheckedQuickOpen())
		{
			UIManager.Instance.OpenUI("UIPigeonMsg");
		}
	}

	private void OpenWorldTimeUI(InputActionEventData eventData)
	{
		if (CheckedQuickOpen() && !GameEventManager.Instance.isWorldTime)
		{
			UIManager.Instance.GetUI<UIWorldTime>().OnMeditation();
		}
	}

	private void StartFly(InputActionEventData eventData)
	{
		if (CheckedFly())
		{
			if (MapManager.Instance.IsShowFlyChoose)
			{
				MapManager.Instance.IsFlying = false;
				MapManager.Instance.HideFlyTileViews();
			}
			else if (MapManager.Instance.curretMapView.mapId == 11000 || MapManager.Instance.curretMapView.mapId == 10001)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "此处危机四伏，轻易施展轻功只怕凶多吉少……", 0L);
			}
			else
			{
				MapManager.Instance.ShowFlyTileViews();
			}
		}
	}

	private void OnSetLockRun(bool isLock)
	{
	}

	private void Start()
	{
		m_goldFinger.SetActive(value: false);
		m_goldFingerWin.SetActive(value: false);
		if (SteamHelper.IsDebugBranch)
		{
			SetGmData();
		}
		OnSetLockRun(isLock: true);
	}

	private void OnWinEnable()
	{
		if (canvas_goldFinger != null)
		{
			canvas_goldFinger.sortingOrder = 1000;
		}
	}

	private void SetGmData()
	{
		m_goldFinger.SetActive(value: true);
		m_goldFingerBtn.onClick.RemoveAllListeners();
		m_goldFingerBtn.onClick.AddListener(delegate
		{
			if (m_goldFingerWin.activeSelf)
			{
				m_goldFingerWin.SetActive(value: false);
			}
			else
			{
				m_goldFingerWin.SetActive(value: true);
				OnWinEnable();
			}
		});
		m_closeGoldFingerBtn.onClick.RemoveAllListeners();
		m_closeGoldFingerBtn.onClick.AddListener(delegate
		{
			m_goldFingerWin.SetActive(value: false);
		});
		m_addItemBtn.onClick.RemoveAllListeners();
		m_addItemBtn.onClick.AddListener(delegate
		{
			if (string.IsNullOrEmpty(m_itemId.text))
			{
				UIManager.Instance.ShowGetItemAddToList(null, "物品Id不对", 0L);
			}
			else if (string.IsNullOrEmpty(m_itemNum.text))
			{
				UIManager.Instance.ShowGetItemAddToList(null, "物品数量不对", 0L);
			}
			else
			{
				Singleton<GDataManager>.Instance.playerData.AddItem(m_itemId.text.ToInt(), m_itemNum.text.ToLong());
			}
		});
		m_wuDiBtn.onClick.RemoveAllListeners();
		m_wuDiBtn.onClick.AddListener(delegate
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (playerData.roleAttribute.attributeWl == 10000)
			{
				playerData.roleAttribute.attributeWl = 25;
				playerData.roleAttribute.attributeJg = 25;
				playerData.roleAttribute.attributeNx = 25;
				playerData.roleAttribute.attributeSf = 25;
				playerData.roleAttribute.attributeWx = 25;
				UIManager.Instance.ShowGetItemAddToList(null, "开始不寂寞了,但还是有点吊", 0L);
			}
			else
			{
				playerData.roleAttribute.attributeWl = 10000;
				playerData.roleAttribute.attributeJg = 10000;
				playerData.roleAttribute.attributeNx = 10000;
				playerData.roleAttribute.attributeSf = 10000;
				playerData.roleAttribute.attributeWx = 10000;
				UIManager.Instance.ShowGetItemAddToList(null, "无敌是多么寂寞啊", 0L);
			}
		});
		m_jjBtn.onClick.RemoveAllListeners();
		m_jjBtn.onClick.AddListener(delegate
		{
			Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeLv();
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Success" : "境界提升成功", 0L);
		});
		m_sunnyBtn.onClick.RemoveAllListeners();
		m_sunnyBtn.onClick.AddListener(delegate
		{
			MapManager.Instance.SetWeatherType(GProject.Data.WeatherType.晴天, -1L);
		});
		m_rainyBtn.onClick.RemoveAllListeners();
		m_rainyBtn.onClick.AddListener(delegate
		{
			MapManager.Instance.SetWeatherType(GProject.Data.WeatherType.雨天, -1L);
		});
		m_thunderyBtn.onClick.RemoveAllListeners();
		m_thunderyBtn.onClick.AddListener(delegate
		{
			MapManager.Instance.SetWeatherType(GProject.Data.WeatherType.雷雨天, -1L);
		});
		m_snowBtn.onClick.RemoveAllListeners();
		m_snowBtn.onClick.AddListener(delegate
		{
			MapManager.Instance.SetWeatherType(GProject.Data.WeatherType.雪天, -1L);
		});
		m_SreasyBtn.onClick.RemoveAllListeners();
		m_SreasyBtn.onClick.AddListener(delegate
		{
			MapManager.Instance.SetWeatherType(GProject.Data.WeatherType.雾天, -1L);
		});
		m_addTimeBtn.onClick.RemoveAllListeners();
		m_addTimeBtn.onClick.AddListener(delegate
		{
			WorldTime.BoostEvolve(int.Parse(m_timeInput.text));
		});
		m_timeAccelBtn.onClick.RemoveAllListeners();
		m_timeAccelBtn.onClick.AddListener(delegate
		{
			Time.timeScale = int.Parse(m_timeInput.text);
		});
		if ((bool)m_battleBtn)
		{
			m_battleBtn.onClick.RemoveAllListeners();
			m_battleBtn.onClick.AddListener(delegate
			{
				m_battleBtn.enabled = false;
				TestDropdownWuXue value = (TestDropdownWuXue)m_dropdownWuXue.value;
				int battleId = m_inputFieldBattleId.text.ToInt();
				GameManager.Instance.animationSpeed = m_inputFieldAnimationSpeed.text.ToFloat();
				if (GameManager.Instance.animationSpeed < float.Epsilon)
				{
					GameManager.Instance.animationSpeed = 1f;
				}
				UIManager.Instance.GetUI<UIMain>().TestZhandou(battleId, value);
				m_battleBtn.enabled = true;
			});
		}
		if ((bool)m_dropdownWuXue)
		{
			m_dropdownWuXue.ClearOptions();
			m_dropdownWuXue.AddOptions(new List<string>(Enum.GetNames(typeof(TestDropdownWuXue))));
		}
		m_LoveBtn.onClick.RemoveAllListeners();
		m_LoveBtn.onClick.AddListener(delegate
		{
			foreach (KeyValuePair<int, NPCData> item in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic)
			{
				item.Value.love = int.Parse(m_inputLove.text);
			}
		});
		m_npcSpBtn.onClick.RemoveAllListeners();
		m_npcSpBtn.onClick.AddListener(delegate
		{
			foreach (KeyValuePair<int, NPCData> item2 in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic)
			{
				item2.Value.energy = int.Parse(m_inputNpcSp.text);
			}
		});
		m_playerSpBtn.onClick.RemoveAllListeners();
		m_playerSpBtn.onClick.AddListener(delegate
		{
			Singleton<GDataManager>.Instance.playerData.SP = int.Parse(m_inputPlayerSp.text);
			EventSystem.Fire(EventName.UpDataJingLi);
		});
		m_sendMailBtn.onClick.RemoveAllListeners();
		m_sendMailBtn.onClick.AddListener(delegate
		{
		});
		m_mapSendMailBtn.onClick.RemoveAllListeners();
		m_mapSendMailBtn.onClick.AddListener(delegate
		{
			List<int> list = m_mapContentInput.text.ToIntList('_');
			if (list.Count > 0)
			{
				int num = list[0];
				Point point = new Point(-1, -1);
				if (list.Count > 2)
				{
					point = new Point(list[1], list[2]);
				}
				if (num != 0)
				{
					GoMap(num, point);
				}
			}
		});
		m_arrestBtn.onClick.RemoveAllListeners();
		m_arrestBtn.onClick.AddListener(delegate
		{
			int.TryParse(m_arrestInput.text, out var result);
			GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(result);
		});
		btn_gangRelation.onClick.RemoveAllListeners();
		btn_gangRelation.onClick.AddListener(delegate
		{
			if (!int.TryParse(input_gangRelation.text, out var result) || Singleton<GDataManager>.Instance.playerData.gang == 0)
			{
				return;
			}
			foreach (GangGroup gangGroup in Singleton<GDataManager>.Instance.playerData.gangGroups)
			{
				if (!gangGroup.IsPlayerJoinGroup)
				{
					GangGroup.SetGroupRelation(gangGroup, result);
				}
			}
		});
		btn_gangMoney.onClick.RemoveAllListeners();
		btn_gangMoney.onClick.AddListener(delegate
		{
			if (int.TryParse(input_gangMoney.text, out var result))
			{
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				if (playerData.gang != 0)
				{
					(GangGroup.Get(playerData.gang)?.GetMainGang())?.MoneyAdd(result, tip: true);
				}
			}
		});
		btn_gangMaskRefesh.onClick.RemoveAllListeners();
		btn_gangMaskRefesh.onClick.AddListener(delegate
		{
			GamePlaySingleton<GangManager>.Instance.SafeRefreshTask();
		});
	}

	private void GoMap(int mapId, Point point)
	{
		if (MapManager.Instance.GetCurrMapId() == mapId && (point.X < 0 || point.Y < 0))
		{
			UIManager.Instance.ShowGetItemAddToList(null, "你已经在这个地图里面，还传啥?", 0L);
			return;
		}
		if (Singleton<GDataManager>.Instance.GetMapConfigById(mapId) == null)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "看看你的地图id都写了啥？这怎么传？", 0L);
			return;
		}
		if (!MapManager.Instance.GetMapRectangle(mapId).Contains(point))
		{
			point = MapManager.GetMapDefaultPoint(mapId);
		}
		GameManager.Instance.GoToMapPos(mapId, point.X, point.Y, delegate
		{
			UIMain uI = UIManager.Instance.GetUI<UIMain>();
			if ((bool)uI)
			{
				uI.CloseTalkUI();
			}
		});
		GameManager.Instance.StartLoading();
		m_goldFingerWin.SetActive(value: false);
	}

	private void SetGmRunData()
	{
	}

	private bool IsListenEsc()
	{
		if (!UIManager.Instance.HaveOpenOtherUI())
		{
			return WorldTime.accelType == AccelType.Null;
		}
		if (UIManager.Instance.HaveOpenUI("UISettingNew"))
		{
			UIManager.Instance.CloseUI("UISettingNew");
			return false;
		}
		if (UIManager.Instance.CheckListenEsc())
		{
			return false;
		}
		return WorldTime.accelType == AccelType.Null;
	}

	private void LateUpdate()
	{
		if (GamePlaySingleton<GuideManager>.Instance.IsOnGuide || MapManager.Instance == null || MapManager.Instance.curretMapView == null)
		{
			return;
		}
		InfoSettingData infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			UIMain uI = UIManager.Instance.GetUI<UIMain>();
			if (!uI || UIManager.Instance.HaveOpenUI("UICollect"))
			{
				return;
			}
			if (uI.playerOverStartAnmation == 1)
			{
				uI.CloseStartAnmation();
				return;
			}
			if (!uI.RoleInZhuMap() || !IsListenEsc())
			{
				return;
			}
			if (UIManager.Instance.HaveOpenUI("UISystemMenu"))
			{
				if (UIManager.Instance.GetUI("UISystemMenu").GetComponent<UISystemMenu>().GetMenuType() == ESystemMenuType.Dead)
				{
					return;
				}
				UIManager.Instance.CloseUI("UISystemMenu");
			}
			else
			{
				if (_viewData == null)
				{
					_viewData = new SystemMenuViewData();
				}
				_viewData.IsBattle = false;
				_viewData.MenuType = ESystemMenuType.Normal;
				UIManager.Instance.OpenUI<UISystemMenu>(_viewData);
			}
		}
		if (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.RightAlt))
		{
			UIMain uI2 = UIManager.Instance.GetUI<UIMain>();
			if (!uI2)
			{
				return;
			}
			if (uI2.RoleInZhuMap())
			{
				MapManager.Instance.curretMapView.ShowHighlight(bhighlight: true);
			}
		}
		if (Input.GetKeyUp(KeyCode.LeftAlt) || Input.GetKeyUp(KeyCode.RightAlt))
		{
			UIMain uI3 = UIManager.Instance.GetUI<UIMain>();
			if (!uI3)
			{
				return;
			}
			if (uI3.RoleInZhuMap())
			{
				MapManager.Instance.curretMapView.ShowHighlight(bhighlight: false);
			}
		}
		leapItem = infoSettingData.GetKeyCode(infoSettingData.jump);
		UpdateKeyboardOpenUI();
		KeyCode item = infoSettingData.GetKeyCode(infoSettingData.up).Item1;
		KeyCode item2 = infoSettingData.GetKeyCode(infoSettingData.down).Item1;
		KeyCode item3 = infoSettingData.GetKeyCode(infoSettingData.left).Item1;
		KeyCode item4 = infoSettingData.GetKeyCode(infoSettingData.right).Item1;
		int moveInput_x = (Input.GetKey(item3) ? (-1) : 0) + (Input.GetKey(item4) ? 1 : 0);
		int moveInput_y = (Input.GetKey(item2) ? (-1) : 0) + (Input.GetKey(item) ? 1 : 0);
		UpdateKeyMove(moveInput_x, moveInput_y);
		qingKungItem = infoSettingData.GetKeyCode(infoSettingData.qingKung);
		if (Input.GetKeyDown(qingKungItem.Item1))
		{
			if (!CheckRoleInZhuMap() || GameManager.Instance.IsOnTalk)
			{
				return;
			}
			GameManager.Instance.canOutTalk = false;
			if (GameManager.Instance.IsLoadingMap() || MapManager.Instance.IsFlying)
			{
				return;
			}
			if (MapManager.Instance.IsShowFlyChoose)
			{
				MapManager.Instance.IsFlying = false;
				MapManager.Instance.HideFlyTileViews();
			}
			else if (MapManager.Instance.curretMapView.mapId == 11000 || MapManager.Instance.curretMapView.mapId == 10001)
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Warning" : "此处危机四伏，轻易施展轻功只怕凶多吉少……", 0L);
			}
			else
			{
				MapManager.Instance.ShowFlyTileViews();
			}
		}
		if (SteamHelper.IsDebugBranch)
		{
			GMCheck();
		}
	}

	private void GMCheck()
	{
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftAlt) && Input.GetKey(KeyCode.Home))
		{
			if (m_goldFinger.activeSelf)
			{
				m_goldFinger.SetActive(value: false);
				m_goldFingerWin.SetActive(value: false);
			}
			else
			{
				m_goldFinger.SetActive(value: true);
				m_goldFingerWin.SetActive(value: true);
				OnWinEnable();
				SetGmData();
			}
		}
		if (Input.GetKeyDown(KeyCode.End) && UISwordVillageGM.GetVisible())
		{
			if (UIManager.Instance.HaveOpenUI("UISwordVillageGm"))
			{
				UIManager.Instance.CloseUI("UISwordVillageGm");
			}
			else
			{
				UIManager.Instance.OpenUI<UISwordVillageGM>();
			}
		}
		SetGmRunData();
	}

	private bool CheckRoleInZhuMap()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (!uI)
		{
			return false;
		}
		if (!uI.RoleInZhuMap())
		{
			return false;
		}
		if (uI.GetIsTalkIng())
		{
			return false;
		}
		if (uI.playerOverStartAnmation == 1)
		{
			return false;
		}
		if (UIManager.Instance.HaveOpenUI("UILoading"))
		{
			return false;
		}
		if (UIManager.Instance.HaveOpenUI("UISettingNew"))
		{
			return false;
		}
		if (UIManager.Instance.HaveOpenUI("UIGameArchive"))
		{
			return false;
		}
		if (UIManager.Instance.HaveOpenUI("UICollect"))
		{
			return false;
		}
		if (!Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon || !Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue)
		{
			return false;
		}
		return !UIManager.Instance.HaveOpenUI("UISystemMenu");
	}

	private bool CheckRoleInZhuMapOther()
	{
		return !UIManager.Instance.HaveOpenOtherUI();
	}

	private void QuickOpenUI(int pageIndex)
	{
		CheckRoleInZhuMap();
	}

	private void UpdateKeyboardOpenUI()
	{
		if (UIManager.Instance.HaveOpenUI("UISettingNew"))
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.F1) && CheckRoleInZhuMap())
		{
			if (UIManager.Instance.HaveOpenUI("UIMap"))
			{
				UIMap.CloseView();
			}
			else
			{
				UIMap.OpenView();
			}
		}
		if (Input.GetKeyDown(KeyCode.F2) && CheckRoleInZhuMap())
		{
			if (UIManager.Instance.HaveOpenUI("UIRoleAttribute"))
			{
				UIManager.Instance.CloseUI("UIRoleAttribute");
			}
			else
			{
				UIMain uI = UIManager.Instance.GetUI<UIMain>();
				if (uI != null)
				{
					uI.ShowRoleAttribute(1);
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.F3) && CheckRoleInZhuMap())
		{
			if (UIManager.Instance.HaveOpenUI("UIRoleAttribute"))
			{
				UIManager.Instance.CloseUI("UIRoleAttribute");
			}
			else
			{
				UIMain uI2 = UIManager.Instance.GetUI<UIMain>();
				if (uI2 != null)
				{
					uI2.ShowRoleAttribute(8);
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.F4) && CheckRoleInZhuMap())
		{
			if (UIManager.Instance.HaveOpenUI("UIRoleAttribute"))
			{
				UIManager.Instance.CloseUI("UIRoleAttribute");
			}
			else
			{
				UIMain uI3 = UIManager.Instance.GetUI<UIMain>();
				if (uI3 != null)
				{
					uI3.ShowRoleAttribute(4);
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.F5) && CheckRoleInZhuMap())
		{
			if (UIManager.Instance.HaveOpenUI("UIRoleAttribute"))
			{
				UIManager.Instance.CloseUI("UIRoleAttribute");
			}
			else
			{
				UIMain uI4 = UIManager.Instance.GetUI<UIMain>();
				if (uI4 != null)
				{
					uI4.ShowRoleAttribute(10);
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.F6) && CheckRoleInZhuMap())
		{
			if (UIManager.Instance.HaveOpenUI("UIRoleAttribute"))
			{
				UIManager.Instance.CloseUI("UIRoleAttribute");
			}
			else
			{
				UIMain uI5 = UIManager.Instance.GetUI<UIMain>();
				if (uI5 != null)
				{
					uI5.OnClickGangBtn();
				}
			}
		}
		if (Input.GetKeyDown(leapItem.Item1) && (bool)MapManager.Instance && MapManager.Instance.Player.GetCurrectRoleAnimationName().Contains("npc_daiji") && (CheckRoleInZhuMapOther() || UIManager.Instance.IsOpenPopWin("TouchOutPopWin")))
		{
			if (UIManager.Instance.isUIOpen)
			{
				return;
			}
			MapManager.Instance.HideFlyTileViews();
			if (UIManager.Instance.IsOpenPopWin("TouchOutPopWin"))
			{
				UIManager.Instance.ClosePopWin("TouchOutPopWin");
			}
			else
			{
				UIManager.Instance.OpenPopWin(new TipsShowContect
				{
					isShow = true,
					m_pathName = "Prefab/PopWin/",
					m_prefabName = "TouchOutPopWin"
				});
			}
		}
		if (Input.GetKeyUp(KeyCode.Space))
		{
			if (!storySkipHolding)
			{
				StorySkip();
			}
			storySkipHolding = false;
			storySkipHoldCheckTime = 0f;
		}
		if (Input.GetKey(KeyCode.Space))
		{
			CheckStorySkipHoldStart();
			CheckStorySkip();
		}
	}

	private void CheckStorySkipHoldStart()
	{
		if (!storySkipHolding)
		{
			storySkipHoldCheckTime += Time.unscaledDeltaTime;
			if (!(storySkipHoldCheckTime < storySkipHoldTime))
			{
				storySkipHoldCheckTime = 0f;
				storySkipHolding = true;
				storySkipCheckTime = 0f;
				StorySkip();
			}
		}
	}

	private void CheckStorySkip()
	{
		if (storySkipHolding)
		{
			storySkipCheckTime += Time.unscaledDeltaTime;
			if (!(storySkipCheckTime < storySkipIntervalTime))
			{
				storySkipCheckTime -= storySkipIntervalTime;
				StorySkip();
			}
		}
	}

	private void StorySkip()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (uI != null && uI.GetIsTalkIng())
		{
			uI.SkipTextEnd();
			uI.m_npcTalk.SkipTextEnd();
		}
	}

	private void UpdateKeyMove(int moveInput_x, int moveInput_y)
	{
		if (Time.timeScale != 0f && (bool)MapManager.Instance && (bool)GameManager.Instance)
		{
			MapManager.Instance.Player?.CheckKeyMove(moveInput_x, moveInput_y);
		}
	}

	private void OnApplicationFocus(bool focus)
	{
		if (!(MapManager.Instance == null) && !(MapManager.Instance.curretMapView == null) && !focus)
		{
			MapManager.Instance.curretMapView.ShowHighlight(bhighlight: false);
		}
	}
}
