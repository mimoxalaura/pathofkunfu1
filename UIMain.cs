using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using ActionFrame.Runtime;
using DG.Tweening;
using Gamepad;
using Gamepad.GamepadEventSystem;
using GProject;
using GProject.Data;
using IEvent;
using Rewired;
using UI.Data;
using UI.UIRoleAttribute;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class UIMain : ViewMonoBehaviour
{
	private delegate bool CallBackJudge<T>(T t);

	private MapSkillTask mapSkillTask;

	private MapSkillHaoHua mapSkillHaoHua;

	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public UnityEngine.UI.Image[] images;

	[SerializeField]
	private Button btn_Help;

	[SerializeField]
	private Button btn_Time;

	[SerializeField]
	private Button btnUpload;

	[SerializeField]
	private GameObject objOnUpLoad;

	[SerializeField]
	private GameObject objOnUpLoadText;

	public GameObject objPanelToTextEnd;

	public GameObject[] objPanelText;

	public Button[] btnPanelTalk;

	public Text textTalk1;

	public Text textTalk2;

	public UnityEngine.UI.Image npcImage;

	public GameObject objNpcImage;

	public Text textNPCName;

	public SetRoleAvatar m_setRoleAvatar;

	public SetRoleAvatar m_setRoleAvatar_Npc;

	public SetRoleAvatar m_setRoleAvatar_Npc2;

	[SerializeField]
	private GameObject[] objsRain;

	private Transform _transform;

	private GameObject _gameObject;

	private float cutTime;

	private long lastBattleId;

	[HideInInspector]
	public float totalTime;

	private float hourTime = 300f;

	private float miniteTime = 37f;

	private int hourDegree = 30;

	private int currentMapId = -1;

	private GameObject objProgressBar;

	private GameObject objProgressBarLitmitTime;

	private GameObject objInputPWD;

	private GameObject ObjFlyTip;

	[SerializeField]
	private UIProgressBar flyTipBar;

	public Button m_AttributeBtn;

	public GameObject m_AttributeStop;

	public GameObject m_AttributeStart;

	public Text m_worldTime;

	public Text m_worldTime_1;

	public Text m_worldStrength;

	public UIShiCheng m_uIShiCheng;

	public Button m_UILiftSkillBtn;

	public Text txt_fullness;

	private int m_nowTouchId;

	public Button m_cesBtn;

	public Button m_mapBtn;

	public Button btnTask;

	public Button btnBag;

	public Button btnWuxue;

	public Button btnSystem;

	public Button btnGang;

	public SetRoleAvatar m_setRoleAvatar_npc;

	public Text m_name;

	public Text m_love;

	public Button m_npcLookBtn;

	public NpcTalk m_npcTalk;

	public NpcCorseTalk m_npcCorseTalk;

	public GameObject avatar_1;

	public GameObject avatar_2;

	public SetRoleAvatar m_commonRoleAvatar;

	public UIMainTip m_mainTip;

	public GamepadUI mainGamepadUI;

	private TouchData m_upTouchData;

	private bool isPlaySound;

	private int currentTileViewID;

	[SerializeField]
	private GameObject objImageStartAnmation;

	[SerializeField]
	private GameObject objImageStartAnmationJq;

	[SerializeField]
	private GameObject videoStartAnmation;

	[SerializeField]
	private GameObject someDays;

	[SerializeField]
	private UICollect uiCollect;

	private List<TouchData> currShowTouchList = new List<TouchData>();

	private SystemMenuViewData _systemMenuViewData;

	private bool isTestBattle;

	private bool isTestMuTouRen;

	private TestDropdownWuXue dropdownWuXue = TestDropdownWuXue.选择武学_不选就是自身;

	private bool needUpdateTouchNPCUI;

	private WaitForSeconds waitForSeconds = new WaitForSeconds(0.1f);

	private PlayerData playerData;

	private ContentSizeFitter contentSizeFitter;

	private List<string> listProcessTip;

	private HashSet<TouchData> hashSetTouchDataMain;

	private HashSet<TouchData> hashSetTouchData;

	private List<Vector3> listPosShowTip;

	private List<Vector3> listPosShowTipMain;

	private bool onLoadBattle;

	private MyTime myTime;

	private float addTime;

	private bool lockTime;

	private List<Action<float>> listTimeEvent;

	private bool newPlayerStartAnimPlayed;

	private RoleAttributeViewData _viewData;

	private List<GProject.Data.TaskData> listTaskDatasOnMap;

	private string tempString = string.Empty;

	private Dictionary<long, GameObject> tipsShowUpdata;

	private Button btnPanelToTextEnd;

	private Transform transTouchView;

	private Transform tranTouchMoban;

	private List<Tweener> tweenersTouchView;

	private List<TouchData> talkTouchDatas_old = new List<TouchData>();

	private List<TouchData> talkTouchDatas_allPools = new List<TouchData>();

	private TouchData searchTouchData;

	private static readonly string OptionSearchOrder = "搜索";

	private static readonly string OptionUseQinGong = "施展轻功";

	private static readonly string[] strTips = new string[2] { OptionSearchOrder, OptionUseQinGong };

	private static readonly List<string> OptionCollects = new List<string> { "资源采集", "离开" };

	private static readonly List<string> OptionCollects2 = new List<string> { "Pick", "Leave" };

	private Button buttonPanelHigh;

	private static readonly string OptionOpen = "打开";

	private static readonly string OptionLevel = "离开";

	private List<(TaskProcessTouch taskProcessTouch, TaskProcess taskProcess, GProject.Data.TaskData taskData)> listOpotion;

	private TouchData currTalkTouchData;

	private Action<float> actionTimeEvent;

	private GProject.Data.TalkData currentTalkData;

	private NPCData m_nPCData;

	private Text textTalk;

	private bool isTxtOver;

	private List<string> listImages;

	private List<TileView> listPosTileView;

	private List<TouchData> showTouchDatas;

	private Dictionary<Point, List<TouchData>> dicPointTouchDatas;

	private List<TouchData> talkTouchDatas = new List<TouchData>();

	private List<TouchData> tempTouchDatas;

	private Point pointTouch = new Point(0, 0);

	private Dictionary<TouchData, int> dicTouchDataIndex;

	private Dictionary<Vector3, int> dicTouchPosCount;

	private Coroutine coroutineStartTimeOver;

	private UnityEngine.Color colorOption = UnityEngine.Color.white;

	private bool hasSetColorOption;

	private List<GProject.Data.TaskData> listTaskTemp = new List<GProject.Data.TaskData>();

	public static bool backToLightByShow = false;

	private NPCData npcData;

	private UIComboVideo uiComboVideo;

	public int playerOverStartAnmation { get; set; }

	private void InitBetShopData()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<BetShopConfigData> list = new List<BetShopConfigData>();
		foreach (BetShopConfigData value in Singleton<GDataManager>.Instance.dicBetShopConfigData.Values)
		{
			if ((playerData.isSandBoxMode || value.shaHe != 1) && value.map == currentMapId)
			{
				list.Add(value);
			}
		}
		Point point = new Point(1, 1);
		if (playerData.betShopNpcList == null)
		{
			playerData.betShopNpcList = new Dictionary<long, NPCData>();
		}
		List<NPCData> list2 = new List<NPCData>();
		foreach (BetShopConfigData item in list)
		{
			if (!playerData.betShopNpcList.ContainsKey(item.id))
			{
				List<int> list3 = item.pos.ToIntList_2();
				if (list3.Count < 2)
				{
					continue;
				}
				point.X = list3[0];
				point.Y = list3[1];
				Dictionary<CreateRoleBodyDataStyle, int> dictionary = null;
				if (StringTool.IsNoNullOrEmptyOrZero(item.avatar))
				{
					dictionary = new Dictionary<CreateRoleBodyDataStyle, int>();
					if (!string.IsNullOrEmpty(item.avatar))
					{
						List<string> list4 = item.avatar.ToStringList(';');
						for (int i = 0; i < list4.Count; i++)
						{
							List<int> list5 = list4[i].ToIntList();
							dictionary.Add((CreateRoleBodyDataStyle)list5[0], list5[1]);
						}
					}
				}
				playerData.betShopNpcList[item.id] = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(new NpcTempData
				{
					id = item.id,
					map = currentMapId,
					attribute = 5,
					sex = item.sex,
					name = item.name,
					point = point,
					outfitValue = dictionary
				});
				playerData.betShopNpcList[item.id].touchId = item.id;
				playerData.betShopNpcList[item.id].tagIcon = item.tagIcon;
				list2.Add(playerData.betShopNpcList[item.id]);
			}
			else
			{
				list2.Add(playerData.betShopNpcList[item.id]);
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (NPCData item2 in list2)
		{
			MakeNpcData data = new MakeNpcData
			{
				MyData = item2,
				targetTran = MapManager.Instance.tran_npcRoot,
				point = item2.point,
				myDirection = MyDirection.Down,
				npcId_createType = (item2.IsJuQing() ? ("jq_" + item2.touchId) : ("sj_" + item2.id)),
				mapId = currentMapId,
				touchId = item2.touchId,
				jqNpc = item2.IsJuQing()
			};
			Singleton<NpcManager>.Instance.MakeNpcEntity(data);
		}
	}

	private void CheckSkillTask()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (SteamHelper.HasDLC_deluxe() && mapSkillHaoHua == null)
		{
			GameObject objByName = MonoSingleton<ResManager>.Instance.GetObjByName("MapSkillHaoHua");
			if (objByName != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(objByName, base.transform.FindChildByName("MainObj"), worldPositionStays: false);
				mapSkillHaoHua = gameObject.GetComponent<MapSkillHaoHua>();
			}
		}
		if (playerData.SkillerNetwork.Count > 0)
		{
			playerData.SkillerNetworkNoJieTask = playerData.gameTime;
			if (mapSkillTask == null)
			{
				GameObject gameObject2 = MonoSingleton<ResManager>.Instance.InstantiateObjByName(base.transform.FindChildByName("MainObj"), "MapSkillTask");
				mapSkillTask = gameObject2.GetComponent<MapSkillTask>();
				gameObject2.transform.localPosition = new Vector3(735f, -430f, 0f);
			}
			string text = string.Empty;
			string text2 = string.Empty;
			string tip = string.Empty;
			using (Dictionary<int, long>.Enumerator enumerator = playerData.SkillerNetwork.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<int, long> current = enumerator.Current;
					Dictionary<int, SkillTaskData> dicSkillTaskData = Singleton<GDataManager>.Instance.dicSkillTaskData;
					if (dicSkillTaskData.ContainsKey(current.Key))
					{
						text = dicSkillTaskData[current.Key].name;
					}
					long num = WorldTime.Standard_day * 61 - (playerData.gameTime - playerData.SkillerNetworkTime);
					if (num > 0)
					{
						if (playerData.m_DeadNpcDataDic.ContainsKey((int)current.Value))
						{
							playerData.SkillerNetworkZhuiSha = 0;
							playerData.SkillerNetwork.Clear();
							playerData.skillerNetworkTaslValue = 1;
							if (mapSkillTask != null)
							{
								mapSkillTask.gameObject.SetActive(value: false);
							}
						}
						else
						{
							int num2 = (int)(num / WorldTime.Standard_day);
							int num3 = (int)(num / 120 % 12);
							text2 = ((num2 != 0) ? Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_11", $"{num2 - 1}日{num3}时辰 ") : Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_11", $"{0}日{num3}时辰 "));
							foreach (NPCData value in playerData.m_nPCDataDic.Values)
							{
								if (value.id == current.Value)
								{
									string empty = string.Empty;
									string empty2 = string.Empty;
									string empty3 = string.Empty;
									empty2 = value.point.X.ToString();
									empty3 = value.point.Y.ToString();
									MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(value.GetMapId());
									text = string.Format(text, value.name);
									if (mapConfigById != null)
									{
										empty = mapConfigById.地图名称;
										tip = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_16", empty, empty2, empty3);
									}
									else
									{
										tip = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_15");
									}
									break;
								}
							}
						}
					}
					else
					{
						bool flag = false;
						if (playerData.m_DeadNpcDataDic.ContainsKey((int)current.Value))
						{
							flag = true;
							playerData.SkillerNetworkZhuiSha = 0;
							playerData.SkillerNetwork.Clear();
							playerData.skillerNetworkTaslValue = 1;
							UIManager.Instance.ShowUI<UITip>().ShowTip(null, Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_13"), null, null, hideCancelBtn: true);
						}
						if (!flag)
						{
							playerData.SkillerNetworkZhuiSha = 1;
							if (mapSkillTask != null)
							{
								mapSkillTask.gameObject.SetActive(value: false);
							}
						}
					}
				}
			}
			if (StringTool.IsNoNullOrEmptyOrZero(text2))
			{
				mapSkillTask.gameObject.SetActive(value: true);
				mapSkillTask.SetUIData(text, text2, tip);
			}
			else
			{
				mapSkillTask.gameObject.SetActive(value: false);
			}
		}
		else
		{
			if (mapSkillTask != null)
			{
				mapSkillTask.gameObject.SetActive(value: false);
			}
			if (playerData.IsInSkillerNetwork == 0)
			{
				playerData.SkillerNetworkNoJieTask = playerData.gameTime;
			}
			_ = playerData.IsInSkillerNetwork;
			_ = 0;
		}
		if (playerData.SkillerNetworkZhuiSha == 1 && !UIManager.Instance.HasOpenUI())
		{
			m_npcTalk.SetUiData(playerData.SkillerNetworkNpc, null);
		}
	}

	private string GetSkillTaskTalk(int mySkillTaskId = 0, long myNpcId = 0L)
	{
		string text = string.Empty;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (mySkillTaskId == 0)
		{
			using Dictionary<int, long>.Enumerator enumerator = playerData.SkillerNetwork.GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, long> current = enumerator.Current;
				mySkillTaskId = current.Key;
				myNpcId = current.Value;
			}
		}
		if (mySkillTaskId != 0 && myNpcId != 0L)
		{
			foreach (KeyValuePair<int, SkillTaskData> dicSkillTaskDatum in Singleton<GDataManager>.Instance.dicSkillTaskData)
			{
				if (dicSkillTaskDatum.Value.id != mySkillTaskId)
				{
					continue;
				}
				text = dicSkillTaskDatum.Value.talk;
				foreach (NPCData value in playerData.m_nPCDataDic.Values)
				{
					if (value.id != myNpcId)
					{
						continue;
					}
					string empty = string.Empty;
					string empty2 = string.Empty;
					string empty3 = string.Empty;
					string empty4 = string.Empty;
					string newValue = string.Empty;
					empty = value.name;
					empty3 = value.point.X.ToString();
					empty4 = value.point.Y.ToString();
					MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(value.GetMapId());
					if (mapConfigById != null)
					{
						empty2 = mapConfigById.地图名称;
					}
					else
					{
						empty3 = "0";
						empty4 = "0";
						empty2 = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_15");
						DeBugHelper.LogError($"地图找不到！=={value.GetMapId()}");
					}
					bool flag = false;
					foreach (KeyValuePair<string, List<int>> item in playerData.JiaoQing)
					{
						string key = item.Key;
						if (key == "ChouDi" || item.Value == null)
						{
							continue;
						}
						foreach (int item2 in item.Value)
						{
							if (item2 == myNpcId)
							{
								flag = true;
								if (key == JiaoQinType.PeiOu.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_0");
								}
								else if (key == JiaoQinType.FuMu.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_1");
								}
								else if (key == JiaoQinType.ZiNv.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_2");
								}
								else if (key == JiaoQinType.TongHuai.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_3");
								}
								else if (key == JiaoQinType.YiQin.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_4");
								}
								else if (key == JiaoQinType.ZhiJiao.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_5");
								}
								else if (key == JiaoQinType.JinLan.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_6");
								}
								else if (key == JiaoQinType.JuanLv.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_7");
								}
								else if (key == JiaoQinType.ShiFu.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_8");
								}
								else if (key == JiaoQinType.TuDi.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_9");
								}
								else if (key == JiaoQinType.ChouDi.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_10");
								}
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
					text = text.Replace("<name>", empty);
					text = text.Replace("<city>", empty2);
					text = text.Replace("<x>", empty3);
					text = text.Replace("<y>", empty4);
					text = text.Replace("<relationship>", newValue);
					break;
				}
				break;
			}
		}
		return text;
	}

	public override void HandleEsc()
	{
		bool flag = false;
		if (!UIManager.Instance.GetUI<UIWorldTime>().HandleEscOnMain())
		{
			if (m_npcTalk.enabled)
			{
				flag |= m_npcTalk.HandleEsc();
			}
			if (m_npcCorseTalk.enabled)
			{
				flag |= m_npcCorseTalk.HandleEsc();
			}
			if (!flag)
			{
				OpenSystemMenu();
			}
		}
	}

	private void OpenSystemMenu(ESystemMenuType systemMenuType = ESystemMenuType.Normal)
	{
		if (_systemMenuViewData == null)
		{
			_systemMenuViewData = new SystemMenuViewData();
		}
		_systemMenuViewData.IsBattle = false;
		_systemMenuViewData.MenuType = systemMenuType;
		UIManager.Instance.OpenUI<UISystemMenu>(_systemMenuViewData);
	}

	public void OnClickGangBtn()
	{
		if (playerData.gang != 0)
		{
			UIGang.OpenView(playerData.gang);
		}
		else
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("NoJoinGangTip"), 0L);
		}
	}

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		objProgressBar = objs[2];
		objInputPWD = objs[3];
		ObjFlyTip = objs[4];
		objProgressBarLitmitTime = objs[5];
		transTouchView = objs[1].transform;
		tranTouchMoban = transTouchView.GetChild(0);
		tranTouchMoban.gameObject.SetActive(value: false);
		tranTouchMoban.SetParent(transTouchView.parent);
		btnTask.onClick.RemoveAllListeners();
		btnTask.onClick.AddListener(delegate
		{
			ShowRoleAttribute(8);
		});
		btnBag.onClick.RemoveAllListeners();
		btnBag.onClick.AddListener(delegate
		{
			ShowRoleAttribute(1);
		});
		btnWuxue.onClick.RemoveAllListeners();
		btnWuxue.onClick.AddListener(delegate
		{
			ShowRoleAttribute(4);
		});
		btnSystem.onClick.RemoveAllListeners();
		btnSystem.onClick.AddListener(delegate
		{
			OpenSystemMenu();
		});
		btnGang.gameObject.SetActive(SandBoxManager.isSandBoxMode);
		btnGang.onClick.RemoveAllListeners();
		btnGang.onClick.AddListener(delegate
		{
			OnClickGangBtn();
		});
	}

	private void OnDestroy()
	{
		_viewData = null;
		_transform = null;
		_gameObject = null;
		isPlaySound = false;
		currentTileViewID = 0;
	}

	private void AddInputEvent()
	{
		GameEventManager.Instance.AddButtonDownInputEvent(CheckNpcInfo, GameEventManager.Instance.UIEvents[6]);
	}

	private void RemoveInputEvent()
	{
		GameEventManager.Instance.RemoveInputEvent(CheckNpcInfo);
	}

	public void PlayerAnimation()
	{
		if (playerOverStartAnmation == 1)
		{
			CloseStartAnmation();
		}
	}

	public void ShowTalkUI(bool isShow = true)
	{
		if (mainGamepadUI != null)
		{
			mainGamepadUI.ShowTalkActive(isShow);
		}
	}

	public void ShowGamePlayUI()
	{
		if (mainGamepadUI != null)
		{
			mainGamepadUI.SetGamePlayActive(isShow: true);
		}
	}

	private void OnCloseLoading()
	{
		if (!newPlayerStartAnimPlayed && GameManager.IsFirstMakeRole && !GameManager.IsFirstLoading)
		{
			CheckStartAnimationPlay();
			return;
		}
		isPlaySound = true;
		PlaySoundAmbient(null);
		if (BattleARPG.Instance != null)
		{
			SoundManager.Instance.PlayBgMusicFightNew();
		}
	}

	private void OnEnable()
	{
		EventSystem.Bind(EventName.OnCloseLoading, OnCloseLoading);
		EventSystem.Bind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.Bind<int, bool>(EventName.OnBattleResult, OnBattleResult);
		EventSystem.Bind(EventName.OnUpdateTouchs, OnUpdateTouchs);
		EventSystem.Bind(EventName.StartRun, OnStartRun);
		EventSystem.Bind<bool>(EventName.OnShowFlyTileViews, OnShowFlyTileViews);
		EventSystem.Bind(EventName.SecondUpdate, OnSecondUpdate);
		EventSystem.Bind<int>(EventName.OnUseItem, OnUseItem);
		EventSystem.Bind<bool>(EventName.OnShowRain, ShowRain);
		EventSystem.Bind<bool>(EventName.OnWorldTimeGo, GoWorldTime);
		EventSystem.Bind(EventName.OnUpdateTaskTip, InitTaskTip);
		EventSystem.Bind(EventName.OnUpDataTouch, UpDataTouch);
		EventSystem.Bind(EventName.UpDataJingLi, UpDataPlayerJingLi);
		EventSystem.Bind<int>(EventName.OnPlayerFullnessChange, UpdatePlayerFullness);
		EventSystem.Bind<bool>(EventName.CloseTaskAvatar, CloseTaskAvatar);
		EventSystem.Bind<bool>(EventName.CloseTask, CloseTask);
		EventSystem.Bind<List<int>, bool>(EventName.UpdateTouchPos, UpdateTouchPos);
		EventSystem.Bind<int>(EventName.OnAddItem, OnAddItem);
		EventSystem.Bind(EventName.UpdateBigWorldStrength, UpdateBigWorldStrength);
		EventSystem.Bind<NPCData, bool>(EventName.NpcInTeam, GoNpcInTeam);
		EventSystem.Bind(EventName.StopRun, OnPlayerStopRun);
		EventSystem.Bind(EventName.UpDataAvatarShowTou, OnUpDataAvatarShowTou);
		EventSystem.Bind(EventName.WorldTimeFrame, OnWorldTimeFrameEvent);
		AddInputEvent();
	}

	private void OnDisable()
	{
		EventSystem.UnBind(EventName.OnCloseLoading, OnCloseLoading);
		EventSystem.UnBind(EventName.WorldTimeFrame, OnWorldTimeFrameEvent);
		EventSystem.UnBind(EventName.StopRun, OnPlayerStopRun);
		EventSystem.UnBind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.UnBind<int, bool>(EventName.OnBattleResult, OnBattleResult);
		EventSystem.UnBind(EventName.OnUpdateTouchs, OnUpdateTouchs);
		EventSystem.UnBind(EventName.StartRun, OnStartRun);
		EventSystem.UnBind<bool>(EventName.OnShowFlyTileViews, OnShowFlyTileViews);
		EventSystem.UnBind(EventName.SecondUpdate, OnSecondUpdate);
		EventSystem.UnBind<int>(EventName.OnUseItem, OnUseItem);
		EventSystem.UnBind<bool>(EventName.OnShowRain, ShowRain);
		EventSystem.UnBind<bool>(EventName.OnWorldTimeGo, GoWorldTime);
		EventSystem.UnBind(EventName.OnUpdateTaskTip, InitTaskTip);
		EventSystem.UnBind(EventName.OnUpDataTouch, UpDataTouch);
		EventSystem.UnBind(EventName.UpDataJingLi, UpDataPlayerJingLi);
		EventSystem.UnBind<int>(EventName.OnPlayerFullnessChange, UpdatePlayerFullness);
		EventSystem.UnBind<bool>(EventName.CloseTaskAvatar, CloseTaskAvatar);
		EventSystem.UnBind<bool>(EventName.CloseTask, CloseTask);
		EventSystem.UnBind<List<int>, bool>(EventName.UpdateTouchPos, UpdateTouchPos);
		EventSystem.UnBind<int>(EventName.OnAddItem, OnAddItem);
		EventSystem.UnBind(EventName.UpdateBigWorldStrength, UpdateBigWorldStrength);
		EventSystem.UnBind<NPCData, bool>(EventName.NpcInTeam, GoNpcInTeam);
		EventSystem.UnBind(EventName.UpDataAvatarShowTou, OnUpDataAvatarShowTou);
		RemoveInputEvent();
	}

	private void OnWorldTimeFrameEvent()
	{
		GameTimeShow();
	}

	private void OnUpDataAvatarShowTou()
	{
		m_commonRoleAvatar.SetData(playerData.avatarData, RoleAvatarShowStrle.HalfHair);
	}

	public void GoWorldTime(bool isGo)
	{
		m_AttributeStop.SetActive(isGo);
		m_AttributeStart.SetActive(!isGo);
		if (isGo)
		{
			WorldTime.StartTime();
		}
		else
		{
			WorldTime.StopTime();
		}
		WorldTime.StopAccel();
	}

	private void OnUseItem(int itemId)
	{
		if (DoTaskUseItemTrigger(itemId))
		{
			UIManager.Instance.CloseUI("UIRoleAttribute");
			MyItemData myItemData = playerData.GetMyItemData(itemId);
			playerData.RemoveItemNew(myItemData);
		}
	}

	private void ShowRain(bool show)
	{
		if (objsRain != null && objsRain.Length != 0)
		{
			for (int i = 0; i < objsRain.Length; i++)
			{
				objsRain[i].SetActive(show);
			}
		}
	}

	private void OnShowFlyTileViews(bool active)
	{
		ObjFlyTip.SetActive(active);
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
		if (mapId == 12011)
		{
			Debug.LogError($"OnEndLoadMap:mapId:{mapId} X:{x} y:{y}");
		}
		if (mapId == 12012)
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "use qinggong!" : "可以按轻功键（默认是F）使用轻功", 0L);
			m_mainTip.SetUiData(1);
		}
		else
		{
			m_mainTip.CloseUi();
		}
		if (playerData == null)
		{
			playerData = Singleton<GDataManager>.Instance.playerData;
		}
		if (playerData.m_allMapId == null)
		{
			playerData.m_allMapId = new List<int>();
		}
		if (!playerData.m_allMapId.Contains(mapId))
		{
			playerData.m_allMapId.Add(mapId);
		}
		if (playerData.m_isFirstGoGame == 1)
		{
			Dictionary<int, TaskFreezeData> taskFreezeData = Singleton<GDataManager>.Instance.m_taskFreezeData;
			List<int> list = new List<int>();
			List<long> list2 = new List<long>();
			List<string> list3 = new List<string>();
			foreach (KeyValuePair<int, TaskFreezeData> item in taskFreezeData)
			{
				if (!string.IsNullOrEmpty(item.Value.closeId))
				{
					list2.Clear();
					list2 = list2.GetNumList(item.Value.closeId, ';');
					foreach (long item2 in list2)
					{
						Singleton<GDataManager>.Instance.playerData.CloseTask(item2);
					}
				}
				if (!string.IsNullOrEmpty(item.Value.closePos))
				{
					list3.Clear();
					list3 = list3.GetNumList(item.Value.closePos, ';');
					foreach (string item3 in list3)
					{
						LimitMapPos limitMapPos = new LimitMapPos();
						string[] array = item3.Split("_");
						if (array.Length >= 5)
						{
							limitMapPos.map = array[0].ToInt();
							limitMapPos.x = array[1].ToInt();
							limitMapPos.y = array[2].ToInt();
							list.Clear();
							list = list.GetNumList(array[3], ',');
							limitMapPos.direction = list.Sum();
							limitMapPos.tip = array[4];
						}
						playerData.AddLimitMapPos(limitMapPos);
					}
				}
				if (string.IsNullOrEmpty(item.Value.noFlyPos))
				{
					continue;
				}
				list3.Clear();
				list3 = list3.GetNumList(item.Value.noFlyPos, ';');
				foreach (string item4 in list3)
				{
					string[] array2 = item4.Split("_");
					if (array2.Length >= 3)
					{
						int map = array2[0].ToInt();
						int x2 = array2[1].ToInt();
						int y2 = array2[2].ToInt();
						Singleton<PlayerDataManager>.Instance.AddNoFlyMapPos(map, x2, y2);
					}
				}
			}
			playerData.m_isFirstGoGame = 0;
		}
		playerData.mapId = mapId;
		playerData.posX = x;
		playerData.posY = y;
		transTouchView.gameObject.SetActive(value: true);
		StopCoroutine(MainPlayBgMusic(mapId));
		StartCoroutine(MainPlayBgMusic(mapId));
		GameTimeShow();
		if (currentMapId != mapId)
		{
			lockTime = mapId == 11000;
			if (!lockTime && currentMapId == 11000)
			{
				cutTime = Time.realtimeSinceStartup;
			}
			currentMapId = mapId;
			GameManager.Instance.currentMapId = currentMapId;
			listTaskDatasOnMap = GamePlaySingleton<TaskManager>.Instance.GetTaskDataByMapId(mapId);
			InitTaskTip();
			ShowTouchs();
		}
		if (mapId == 11000 && (playerData.m_BeenMapIds == null || !playerData.m_BeenMapIds.Contains(mapId)))
		{
			PlayWumingjiBlack();
		}
		Singleton<PlayerDataManager>.Instance.AddBeenMapId(mapId);
		LightToHour(1.5f, delegate
		{
			if (MapManager.Instance != null && MapManager.Instance.Player != null)
			{
				if (!MapManager.Instance.IsRunning)
				{
					MapManager.Instance.Run();
				}
				MapManager.Instance.Player.PlayIdle();
				MapManager.Instance.ShowPlayerSkin();
				WeaponType weaponType = playerData.GetWeaponType();
				EventSystem.Fire(EventName.OnChangeWeaponType, weaponType);
			}
			UIManager.Instance.OpenUI("UIWorldTime");
			EventSystem.Fire(EventName.OnEndLoadMapAndWorldLightUp);
			EventSystem.Fire(EventName.OnPlayerSetPos, new Point(playerData.posX, playerData.posY));
		});
		OnPlayerSetPos(new Point(x, y));
		if (MapManager.Instance.curretMapView != null)
		{
			MapManager.Instance.curretMapView.UpdateMapFontImageShow();
		}
		GamePlaySingleton<WorldEvolutionManager>.Instance.CheckOneTimesTouchData();
		InitDelayTask();
		List<MyTaskData> listTraceTask = Singleton<GDataManager>.Instance.playerData.listTraceTask;
		if (listTraceTask != null)
		{
			foreach (KeyValuePair<long, TaskZhiYing> task in Singleton<GDataManager>.Instance.dicTaskZhiYing)
			{
				List<MyTaskData> list4 = listTraceTask.Where((MyTaskData a) => a.taskId == task.Key).ToList();
				if (list4 != null && list4.Count > 0)
				{
					(int, int, int) taskProcessMapId = Singleton<PlayerDataManager>.Instance.GetTaskProcessMapId(task.Key);
					Singleton<PlayerDataManager>.Instance.SetZhuiZhongTaskPos(task.Key, taskProcessMapId.Item1, taskProcessMapId.Item2, taskProcessMapId.Item3);
					EventSystem.Fire(EventName.TraceTask);
				}
			}
		}
		InitBetShopData();
	}

	private IEnumerator MainPlayBgMusic(int mapId)
	{
		while (UIManager.Instance.GetUI("UILoading") != null && UIManager.Instance.GetUI("UILoading").gameObject.activeSelf)
		{
			yield return new WaitForSeconds(0.1f);
		}
		SoundManager.Instance.PlayBgMusicCommon(mapId);
	}

	private void OnPlayerSetPos(Point point)
	{
		if (playerData == null)
		{
			playerData = Singleton<GDataManager>.Instance.playerData;
		}
		texts[0].text = $"({point.X},{point.Y})";
		if (!(MapManager.Instance != null) || !(MapManager.Instance.curretMapView != null))
		{
			return;
		}
		MapManager.Instance.Player.SetRoleLayer();
		if (GameManager.Instance.currentMapId > 0)
		{
			playerData.mapId = GameManager.Instance.currentMapId;
		}
		playerData.posX = point.X;
		playerData.posY = point.Y;
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(point);
		if (tileView != null)
		{
			if (!MapManager.Instance.Player._gameObj.activeSelf)
			{
				MapManager.Instance.Player._gameObj.SetActive(value: true);
			}
			SoundManager.Instance.PlaySoundOnOjbect(MapManager.Instance.Player._gameObj, tileView.GetTileSound());
			if (isPlaySound)
			{
				PlaySoundAmbient(tileView);
			}
		}
		if (dicPointTouchDatas != null)
		{
			dicPointTouchDatas.TryGetValue(point, out tempTouchDatas);
		}
		TryShowTouchView(tileView);
		if (!GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask && !DoMainTaskPlaceTrigger() && !DoOtherTaskPlaceTrigger() && talkTouchDatas != null && talkTouchDatas.Count != 0)
		{
			BattleTeamTrigger();
		}
	}

	private void PlaySoundAmbient(TileView tileView)
	{
		if (tileView == null && playerData != null)
		{
			tileView = MapManager.Instance.curretMapView.GetTileView(new Point(playerData.posX, playerData.posY));
		}
		if (!(tileView != null))
		{
			return;
		}
		string customAttributeByKey = tileView.GetCustomAttributeByKey("Fightbackground");
		if (!string.IsNullOrWhiteSpace(customAttributeByKey))
		{
			if (int.Parse(customAttributeByKey) != currentTileViewID)
			{
				EnvironmentSoundData environmentSoundDataByKey = Singleton<GDataManager>.Instance.GetEnvironmentSoundDataByKey(customAttributeByKey);
				if (environmentSoundDataByKey != null && !string.IsNullOrWhiteSpace(environmentSoundDataByKey.Sound))
				{
					currentTileViewID = int.Parse(environmentSoundDataByKey.Value);
					SoundManager.Instance.PlaySound(environmentSoundDataByKey.Sound, 0.5f, loop: true);
				}
			}
		}
		else
		{
			SoundManager.Instance.StopSoundByType(SoundManager.ESGType.Ambient);
		}
	}

	public void ShowMainUI(bool active)
	{
		if (objs[0].activeSelf != active)
		{
			objs[0].SetActive(active);
			if (active)
			{
				playerData = Singleton<GDataManager>.Instance.playerData;
				ShowTouchs();
				InitTaskTip();
				InitAllData();
				WorldTime.StartTime();
				UpdateRedPoint();
			}
			else
			{
				WorldTime.StopTime();
			}
		}
	}

	public bool RoleInZhuMap()
	{
		return objs[0].activeSelf;
	}

	private void InitAllData()
	{
		GameManager.Instance.IsOnTalk = false;
		avatar_1.SetActive(value: true);
		avatar_2.SetActive(value: true);
		objs[6].SetActive(value: true);
		playerData = Singleton<GDataManager>.Instance.playerData;
		m_commonRoleAvatar.SetData(playerData.avatarData, RoleAvatarShowStrle.HalfHair);
		MapManager.CanPlayerRun = true;
		HideTalkUI();
		m_npcTalk.gameObject.SetActive(value: false);
		UIMap.CloseView();
		UIManager.Instance.CloseUI("UIRoleAttribute");
		lockTime = false;
	}

	public void ActionBattle(int battleId, Action<bool> callback, bool loseNeedCallback = false)
	{
		if (!isTestBattle && !GamePlaySingleton<WorldEvolutionManager>.Instance.GamejqNpcState)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "战斗数据准备中", 0L);
			return;
		}
		MonsterTeamData monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(battleId);
		if (monsterTeamDataById == null)
		{
			monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(1);
		}
		Debug.LogError($"进入战斗 战斗组Id:{battleId}");
		HideTalkUI();
		if (battleId >= 100000)
		{
			lastBattleId = battleId;
			GamePlaySingleton<BattleDungeonManager>.Instance.EnterDungeon(battleId, callback);
		}
		else if (battleId == 730)
		{
			Singleton<NpcManager>.Instance.GoToBattleGeDou2(monsterTeamDataById, callback, !loseNeedCallback, battleId);
		}
		else
		{
			Singleton<NpcManager>.Instance.GoToBattleGeDou(monsterTeamDataById, callback, !loseNeedCallback, battleId);
		}
	}

	public void TestZhandou()
	{
		int num = 33;
		MonsterTeamData monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(num);
		HideTalkUI();
		Singleton<NpcManager>.Instance.GoToBattleGeDou(monsterTeamDataById, null, jqNpc: true, num);
	}

	public void TestZhandou(int battleId, TestDropdownWuXue dropdownWuXue)
	{
		isTestBattle = true;
		this.dropdownWuXue = dropdownWuXue;
		if (battleId == 0)
		{
			isTestMuTouRen = true;
			battleId = 1;
		}
		ActionBattle(battleId, null, loseNeedCallback: true);
	}

	public void UpdateTouchPos(List<int> list, bool isStopMpve = false)
	{
		if (list != null && list.Count >= 4)
		{
			playerData.SaveTouchObjPos(list[0], list[1], list[2], list[3]);
			if (playerData.touchMoveMap == null)
			{
				playerData.touchMoveMap = new Dictionary<int, int>();
			}
			playerData.touchMoveMap[list[0]] = list[1];
			if (list[1] == 999)
			{
				playerData.touchMoveMap.Remove(list[0]);
			}
			Singleton<NpcManager>.Instance.UpDataAllNpcPos(list, isStopMpve);
			needUpdateTouchNPCUI = true;
		}
	}

	public void UpdateTouchNPCUIOnLateUpdate()
	{
		if (needUpdateTouchNPCUI)
		{
			needUpdateTouchNPCUI = false;
			UpDataTouch();
		}
	}

	private void AddPartner(int partnerId)
	{
		PartnerDataNew partnerDataNewById = Singleton<GDataManager>.Instance.GetPartnerDataNewById(partnerId);
		MonsterData monsterDataById = Singleton<GDataManager>.Instance.GetMonsterDataById(partnerId);
		if (partnerDataNewById == null || monsterDataById == null)
		{
			UIManager.Instance.ShowGetItemAddToList(null, $"伙伴上阵 配置不全 {partnerId}", 0L);
		}
		else if (playerData.GetPartner(partnerId) == null)
		{
			playerData.AddPartner(monsterDataById);
			List<int> listInitEquip = partnerDataNewById.GetListInitEquip();
			if ((listInitEquip != null || listInitEquip.Count > 0) && playerData.GetPartnerAttribute(partnerId) != null)
			{
				for (int i = 0; i < listInitEquip.Count; i++)
				{
					playerData.AddItem(listInitEquip[i], 1L, partnerId, showTip: false);
				}
			}
			UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>" + partnerDataNewById.name + "</color>加入你的队伍", 0L);
		}
		else
		{
			UIManager.Instance.ShowGetItemAddToList(null, $"队伍中已经存在id为{partnerId}的伙伴", 0L);
		}
	}

	public void DelayLoadScene(float time, string sceneName, Action<bool> callBack)
	{
		StartCoroutine(_DelayLoadScene(time, sceneName, callBack));
	}

	private IEnumerator _DelayLoadScene(float time, string sceneName, Action<bool> callBack)
	{
		bool isBattle = sceneName.StartsWith("Battle");
		if (isBattle)
		{
			UIManager.Instance.OpenUI<UILoading>();
			EventSystem.Fire(EventName.OnLoadingValue, 0f);
		}
		yield return new WaitForSeconds(time);
		yield return null;
		AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName, isBattle ? LoadSceneMode.Additive : LoadSceneMode.Single);
		if (asyncOperation.isDone && !(asyncOperation.progress < 0.9f))
		{
			yield break;
		}
		yield return null;
		if (isBattle)
		{
			while (Battle.Instance == null && BattleARPG.Instance == null)
			{
				EventSystem.Fire(EventName.OnLoadingValue, asyncOperation.progress * 0.8f);
				yield return null;
			}
			if (MapManager.Instance != null)
			{
				MapManager.Instance._transform.parent.gameObject.SetActive(value: false);
			}
			yield return null;
			if (Battle.Instance != null)
			{
				Battle.Instance.SetCallBack(delegate(bool success)
				{
					SceneManager.UnloadSceneAsync(sceneName);
					MapManager.Instance._transform.parent.gameObject.SetActive(value: true);
					callBack?.Invoke(success);
				});
			}
			if (BattleARPG.Instance != null)
			{
				BattleARPG.Instance.SetCallBack(delegate(bool success)
				{
					SceneManager.UnloadSceneAsync(sceneName);
					MapManager.Instance._transform.parent.gameObject.SetActive(value: true);
					callBack?.Invoke(success);
				});
				EventSystem.Fire(EventName.OnLoadingValue, 0.8f);
			}
			asyncOperation.allowSceneActivation = true;
			yield return null;
			yield return null;
		}
		else if (sceneName.Equals("Map"))
		{
			while (MapManager.Instance == null)
			{
				yield return null;
			}
			yield return null;
			asyncOperation.allowSceneActivation = true;
			yield return null;
			yield return null;
			callBack?.Invoke(obj: true);
		}
		else
		{
			yield return null;
			asyncOperation.allowSceneActivation = true;
			yield return null;
			yield return null;
			callBack?.Invoke(obj: true);
		}
	}

	private void Start()
	{
		if (!base.transform.FindChildByName("MapBufferWin"))
		{
			MonoSingleton<ResManager>.Instance.InstantiateObjByName(base.transform.FindChildByName("MainObj"), "MapBufferWin").GetComponent<UIMapBufferWin>().SetUIData(2, isMainView: true);
		}
		playerData = Singleton<GDataManager>.Instance.playerData;
		InitButtons();
		cutTime = Time.realtimeSinceStartup;
		OnShow();
		HideTalkUI();
		if (playerData.IsMoonthCardValid())
		{
			this.DelayDoSomething(2f, delegate
			{
				playerData.UpdateMooshCard();
			});
		}
		UpdatePlayerFullness(0);
		UpDataPlayerJingLi();
		UpdateBigWorldStrength();
		InitAllData();
		InitRedPoint();
		InitGameTimeShow();
	}

	public void InitDelayTask()
	{
		if (playerData != null)
		{
			playerData.ExcuteAllDelayTask();
		}
	}

	public void OnShow()
	{
		if (MapManager.Instance != null && MapManager.Instance.Player != null)
		{
			Point currentPoint = MapManager.Instance.Player.currentPoint;
			texts[0].text = $"({currentPoint.X},{currentPoint.Y})";
		}
		FreshUI();
		InitTaskTip();
	}

	private void FreshUI()
	{
		if (playerData != null)
		{
			texts[1].text = $"<color=white>{playerData.SP}</color>/{playerData.GetMaxSP()}";
			texts[2].text = $"{playerData.sliver / 1000}";
			texts[5].text = $"{playerData.sliver % 1000}";
			texts[3].text = playerData.gold.ToString();
			Singleton<PlayerDataManager>.Instance.CheckMapBossRefresh();
			InitTaskTip();
		}
	}

	private void GoToBattle(MonsterTeamData MonsterTeam, Action<bool> callback, bool needUpdate = false)
	{
		MapManager.Instance.SetPauseRun();
		if (MonsterTeam == null)
		{
			return;
		}
		GameManager.Instance.monsterTeam = MonsterTeam.id;
		ShowMainUI(active: false);
		SetActiveTouchObjs(active: false);
		LightToBlack(0.5f, delegate
		{
			DelayLoadScene(0.03f, "Battle", delegate(bool win)
			{
				if (win && lastBattleId == 1000013)
				{
					EventSystem.Fire(EventName.OnChengJiu, ChengJiuType.ChengJiu_18);
				}
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				if (needUpdate && win)
				{
					if (playerData.listMapBattleUpdate == null)
					{
						playerData.listMapBattleUpdate = new List<MapBattleUpdate>();
					}
					MapBattleUpdate item = new MapBattleUpdate
					{
						map = playerData.mapId,
						x = playerData.posX,
						y = playerData.posY,
						seconds = MonsterTeam.updateTime
					};
					playerData.listMapBattleUpdate.Add(item);
					EventSystem.Fire(EventName.OnUpdateTouchs);
				}
				SoundManager.Instance.PlayBgMusicCommon();
				Action actionOnBattleEnd = delegate
				{
					ShowMainUI(active: true);
					MapManager.Instance.ResumeRun();
					SetActiveTouchObjs(active: true);
					callback?.Invoke(win);
					EventSystem.Fire(EventName.OnBattleResult, MonsterTeam.id, win);
					if (!playerData.GuideAddHP)
					{
						MonsterData partner = playerData.GetPartner(1);
						PartnerAttribute partnerAttribute = playerData.GetPartnerAttribute(partner.id);
						int totalHP = playerData.GetBattlePartner(partner.id).GetTotalHP();
						if (partnerAttribute.hp < totalHP)
						{
							totalHP = (int)((float)totalHP * 0.8f);
							if (partnerAttribute.hp < totalHP)
							{
								this.DelayDoSomething(1f, delegate
								{
									if (!GameManager.Instance.IsOnTalk)
									{
										GamePlaySingleton<GuideManager>.Instance.StartGuide(1701);
									}
								});
							}
						}
					}
				};
				if (!win)
				{
					MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(playerData.mapId);
					if (mapConfigById != null)
					{
						(int, int, int) rebornPos = mapConfigById.GetRebornPos();
						if (Singleton<GDataManager>.Instance.GetMapConfigById(rebornPos.Item1) != null)
						{
							bool isTheSameMap = rebornPos.Item1 == playerData.mapId;
							GameManager.Instance.GoToMapPos(rebornPos.Item1, rebornPos.Item2, rebornPos.Item3, delegate
							{
								if (isTheSameMap)
								{
									LightToHour(0.5f, delegate
									{
										actionOnBattleEnd?.Invoke();
									});
								}
								else
								{
									actionOnBattleEnd?.Invoke();
								}
							});
							return;
						}
					}
				}
				LightToHour(0.5f, delegate
				{
					actionOnBattleEnd?.Invoke();
				});
			});
		});
	}

	private void TestGoToBattleGeDou(int 敌人战斗智力 = 80, bool womanBattle = false)
	{
		List<BattleData> list = new List<BattleData>(3);
		BattleData battleData = new BattleData();
		battleData.SetName("主角");
		battleData.SetAvatar(null);
		battleData.SetSkin("yifu/110006");
		battleData.SetPos(-6.98f, -5.697f);
		int num = 102001;
		num = ((敌人战斗智力 >= 66) ? 102001 : ((敌人战斗智力 <= 33) ? 102003 : 102002));
		battleData.SetValue(20, 10, 10, 10, 20, 1000, 1000, 10, 20, 5, 0f, 0f, num, 80);
		battleData.真气 = 10;
		battleData.SetXinJueList(new List<int> { 8020201, 8020202, 80202023, 8020204 });
		switch (num)
		{
		case 102001:
			battleData.SetSkillList("1020201_1", "1020203", "1020205", "1020001", "1020002", "201001", "301001", "901102", "901002");
			break;
		case 102002:
			battleData.SetSkillList("1020301", "1020303", "1020305", "1020001", "1020002", "201001", "301001", "901102", "901002");
			break;
		case 102003:
			battleData.SetSkillList("1020401", "1020403", "1020405", "1020001", "1020002", "201001", "301001", "901102", "901002");
			break;
		case 101003:
			battleData.SetSkillList("1010301", "1010303", "1010305", "1020001", "1020002", "201001", "301001", "901102", "901002");
			break;
		case 104001:
			battleData.SetSkillList("1040101", "1040103", "1040105", "1020001", "1020002", "201001", "301001", "901102", "901002");
			break;
		case 111001:
			battleData.SetSkillList("1040101", "1040103", "1040105", "1020001", "1020002", "201001", "301001", "901102", "901002");
			break;
		}
		list.Add(battleData);
		int num2 = 2;
		int 武学Id = num;
		for (int i = 0; i < num2; i++)
		{
			battleData = new BattleData();
			battleData.SetAvatar(null);
			battleData.SetName("西门仲");
			battleData.SetPos(-5f + (float)i * 3f, -5.697f - (float)i * 1f);
			battleData.真气 = 3;
			battleData.SetIsBoss(1);
			battleData.SetSex((!womanBattle) ? 1 : 2);
			if (!womanBattle)
			{
				battleData.SetSkin("yifu/110004");
			}
			else
			{
				if (playerData != null && playerData.sex == 1)
				{
					battleData.SetAvatar("dataName:女1;protagonist:1;npcId:0;sex:2;Face:1/5;FrontHair:1/5;BehindHair:1/5;Eyes:1/5;Eyebrow:1/5;Nose:1/5;Mouth:1/5;FaceDecoration:1/5;Beard:1/0;Clothes:1/5;Mask:1/5;");
				}
				battleData.SetSkin("yifu/210002");
			}
			battleData.SetValue(10, 10, 100, 10, 20, 1000, 1000, 10, 20, 5, 0f, 0f, 武学Id, 敌人战斗智力);
			battleData.SetXinJueList(new List<int> { 8020201, 8020202, 80202023, 8020204 });
			battleData.真气 = 20;
			battleData.真气上限 = 20;
			list.Add(battleData);
		}
		GoToBattleGeDou(list, delegate
		{
		});
	}

	public void TestGoToBattleGeDou(bool sjNpc = false, int battleId = 0, bool isWomanBattle = false)
	{
		List<BattleData> list = new List<BattleData>(2);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeData(playerData, isZhanDou: true);
		BattleData battleData = new BattleData();
		battleData.SetAvatar(null);
		battleData.SetName(playerData.firstName + playerData.lastName);
		battleData.SetSex((!isWomanBattle) ? 1 : 0);
		if (battleId == 0)
		{
			battleData.SetPos(0f, -7.71f);
		}
		string cw_ = null;
		string cw_2 = null;
		string cw_3 = null;
		string text = null;
		string text2 = null;
		string cw_r = null;
		string cw_f = null;
		int 武学Id = 0;
		if (playerData.m_myWxSkillList != null && playerData.m_myWxSkillList.Count > 0)
		{
			foreach (int key in playerData.m_myWxSkillList.Keys)
			{
				武学Id = key;
				foreach (int key2 in playerData.m_myWxSkillList[key].Keys)
				{
					switch (key2)
					{
					case 1:
						cw_ = playerData.m_myWxSkillList[key][key2];
						break;
					case 2:
						cw_2 = playerData.m_myWxSkillList[key][key2];
						break;
					case 3:
						cw_3 = playerData.m_myWxSkillList[key][key2];
						break;
					}
				}
			}
		}
		text = playerData.m_tongyongR;
		text2 = playerData.m_tongyongF;
		if (playerData.m_myNxSkillList != null && playerData.m_myNxSkillList.Count > 0)
		{
			foreach (int key3 in playerData.m_myNxSkillList.Keys)
			{
				cw_r = key3.ToString();
			}
		}
		if (playerData.m_myQgSkillList != null && playerData.m_myQgSkillList.Count > 0)
		{
			foreach (int key4 in playerData.m_myQgSkillList.Keys)
			{
				cw_f = key4.ToString();
			}
		}
		if (isWomanBattle)
		{
			battleData.SetSex(2);
			battleData.SetAvatar("dataName:女1;protagonist:1;npcId:0;sex:2;Face:1/5;FrontHair:1/5;BehindHair:1/5;Eyes:1/5;Eyebrow:1/5;Nose:1/5;Mouth:1/5;FaceDecoration:1/5;Beard:1/0;Clothes:1/5;Mask:1/5;");
			武学Id = 102001;
			battleData.SetSkillList(cw_, cw_2, cw_3, text, text2, cw_r, cw_f, (playerData.yaoPinC.ToString() == "0") ? null : playerData.yaoPinC.ToString(), (playerData.yaoPinV.ToString() == "0") ? null : playerData.yaoPinV.ToString());
		}
		else
		{
			battleData.SetSkillList(cw_, cw_2, cw_3, text, text2, cw_r, cw_f, (playerData.yaoPinC.ToString() == "0") ? null : playerData.yaoPinC.ToString(), (playerData.yaoPinV.ToString() == "0") ? null : playerData.yaoPinV.ToString());
		}
		battleData.SetValue(playerData.roleAttribute.attributeWl, playerData.roleAttribute.attributeSf, playerData.roleAttribute.attributeJg, playerData.roleAttribute.attributeNx, playerData.roleAttribute.attributeWx, playerData.roleAttribute.move, playerData.roleAttribute.blood, playerData.roleAttribute.strengthRecovery, playerData.roleAttribute.njgrowth, playerData.attribute, 0f, 0f, 武学Id, 80, playerData.roleAttribute);
		if (playerData.m_myXinJue != null)
		{
			List<int> list2 = new List<int>();
			foreach (int key5 in playerData.m_myXinJue.Keys)
			{
				if (playerData.m_myXinJue[key5] != 0)
				{
					list2.Add(playerData.m_myXinJue[key5]);
				}
			}
			battleData.SetXinJueList(new List<int>(list2));
		}
		battleData.SetName(playerData.firstName + playerData.lastName);
		list.Add(battleData);
		int num = 1;
		int 武学Id2 = 102001;
		for (int i = 0; i < num; i++)
		{
			battleData = new BattleData();
			battleData.SetSex((!isWomanBattle) ? 1 : 0);
			battleData.SetAvatar(null);
			if (isWomanBattle)
			{
				battleData.SetAvatar("dataName:女1;protagonist:1;npcId:0;sex:2;Face:1/5;FrontHair:1/5;BehindHair:1/5;Eyes:1/5;Eyebrow:1/5;Nose:1/5;Mouth:1/5;FaceDecoration:1/5;Beard:1/0;Clothes:1/5;Mask:1/5;");
			}
			battleData.SetName("测试木人头");
			battleData.SetPos(-5f + (float)i * 3f, -6.5f - (float)i * 0.5f);
			battleData.真气 = 3;
			battleData.SetIsBoss(1);
			battleData.SetIsEnemy(i == 0);
			if (i > 0)
			{
				武学Id2 = 102001;
			}
			if (isWomanBattle)
			{
				battleData.SetSkin("yifu/210002");
			}
			else
			{
				battleData.SetSkin("yifu/110004");
			}
			battleData.SetValue(10, 10, 10, 10, 10, 1000, 100000, 10, 20, 1, 0f, 0f, 武学Id2, 50);
			battleData.SetXinJueList(null);
			battleData.气血值 = battleData.最大气血;
			list.Add(battleData);
		}
		GoToBattleGeDou(list, null);
	}

	public void GoToBattleGeDouByWai(List<BattleData> _battleDatas, Action<bool> callback, bool sjNpc = false, int monsterTeamId = 0, int battleSceneId = 0)
	{
		GoToBattleGeDou(_battleDatas, callback, sjNpc, monsterTeamId, battleSceneId);
	}

	public void GoToBattleGeDou(List<BattleData> _battleDatas, Action<bool> callback, bool sjNpc = false, int monsterTeamId = 0, int battleSceneId = 0)
	{
		GamePlaySingleton<BattleDungeonManager>.Instance.EnterBattle(monsterTeamId, battleSceneId, _battleDatas, sjNpc, callback);
	}

	public void LoadBattleArpgScene(Action<bool> callback, bool sjNpc = false)
	{
		MapManager.Instance.SetPauseRun();
		SoundManager.Instance.StopSoundByType(SoundManager.ESGType.Ambient);
		ShowMainUI(active: false);
		SetActiveTouchObjs(active: false);
		GSceenLightToBack(0.5f, delegate
		{
			GSceenBackToLight(0.03f, null);
			DelayLoadScene(0.03f, "BattleARPG", delegate(bool win)
			{
				if (win && lastBattleId == 1000013)
				{
					EventSystem.Fire(EventName.OnChengJiu, ChengJiuType.ChengJiu_18);
				}
				onLoadBattle = false;
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				SoundManager.Instance.PlayBgMusicCommon();
				Action actionOnBattleEnd = delegate
				{
					ShowMainUI(active: true);
					MapManager.Instance.ResumeRun();
					SetActiveTouchObjs(active: true);
					callback?.Invoke(win);
				};
				if (!win && sjNpc)
				{
					MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(playerData.mapId);
					if (mapConfigById != null)
					{
						(int, int, int) rebornPos = mapConfigById.GetRebornPos();
						if (Singleton<GDataManager>.Instance.GetMapConfigById(rebornPos.Item1) != null)
						{
							bool isTheSameMap = rebornPos.Item1 == playerData.mapId;
							GameManager.Instance.GoToMapPos(rebornPos.Item1, rebornPos.Item2, rebornPos.Item3, delegate
							{
								if (isTheSameMap)
								{
									LightToHour(0.5f, delegate
									{
										actionOnBattleEnd?.Invoke();
										GameManager.Instance.IsOnEndBattle = false;
									});
								}
								else
								{
									actionOnBattleEnd?.Invoke();
									GameManager.Instance.IsOnEndBattle = false;
								}
							});
							return;
						}
					}
				}
				LightToHour(0.5f, delegate
				{
					actionOnBattleEnd?.Invoke();
					GameManager.Instance.IsOnEndBattle = false;
				});
			});
		});
	}

	private void InitTaskTip()
	{
		if (listProcessTip == null)
		{
			listProcessTip = new List<string>();
			hashSetTouchData = new HashSet<TouchData>();
			listPosShowTip = new List<Vector3>();
			hashSetTouchDataMain = new HashSet<TouchData>();
			listPosShowTipMain = new List<Vector3>();
		}
		if (SandBoxManager.isSandBoxMode)
		{
			return;
		}
		listProcessTip.Clear();
		hashSetTouchData.Clear();
		listPosShowTip.Clear();
		hashSetTouchDataMain.Clear();
		listPosShowTipMain.Clear();
		(GProject.Data.TaskData, int) runningMainTask = GamePlaySingleton<TaskManager>.Instance.GetRunningMainTask();
		int item = runningMainTask.Item2;
		int num = 0;
		TileView tileView = null;
		var (taskData, _) = runningMainTask;
		if (taskData == null)
		{
			listProcessTip.Add("【主线】:未完待续");
		}
		else
		{
			TaskProcess taskProcessByIndex = taskData.GetTaskProcessByIndex(item);
			if (taskProcessByIndex != null)
			{
				if (!string.IsNullOrEmpty(taskProcessByIndex.tip))
				{
					listProcessTip.Add($"【主线:{taskProcessByIndex.name}】:\n{taskProcessByIndex.tip}");
				}
				else
				{
					listProcessTip.Add($"【主线】:{taskData.name}");
				}
				List<TaskProcessTouch> listTouchsMain = taskProcessByIndex.GetListTouchsMain();
				if (listTouchsMain != null && listTouchsMain.Count > 0)
				{
					for (int i = 0; i < listTouchsMain.Count; i++)
					{
						if (listTouchsMain[i].IsNeedShowTouchTip())
						{
							num = listTouchsMain[i].GetTouchId();
							TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(num);
							if (touchDataById != null)
							{
								SetZhiYingTaskData(listTouchsMain[i], taskProcessByIndex, touchDataById);
								hashSetTouchDataMain.Add(touchDataById);
							}
						}
						else if (listTouchsMain[i].IsNeedShowTouchTipInMap(currentMapId))
						{
							(int, int) mapPosWithoutMapID = listTouchsMain[i].GetMapPosWithoutMapID();
							if (mapPosWithoutMapID.Item1 > 0 && MapManager.Instance != null && MapManager.Instance.curretMapView != null)
							{
								SetZhiYingTaskData(listTouchsMain[i], taskProcessByIndex);
								tileView = MapManager.Instance.curretMapView.GetTileView(new Point(mapPosWithoutMapID.Item1, mapPosWithoutMapID.Item2));
								listPosShowTipMain.Add(tileView.Postion);
							}
						}
					}
				}
			}
		}
		List<(GProject.Data.TaskData, int)> runningTask = GamePlaySingleton<TaskManager>.Instance.GetRunningTask();
		List<GProject.Data.TaskData> listTaskDataByMapId = Singleton<GDataManager>.Instance.GetListTaskDataByMapId(currentMapId);
		for (int num2 = listTaskDataByMapId.Count - 1; num2 >= 0; num2--)
		{
			if (playerData.setTaskFail != null && playerData.setTaskFail.Contains(listTaskDataByMapId[num2].id))
			{
				listTaskDataByMapId.RemoveAt(num2);
			}
			else if (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(listTaskDataByMapId[num2].id))
			{
				listTaskDataByMapId.RemoveAt(num2);
			}
			else if (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(listTaskDataByMapId[num2].id))
			{
				listTaskDataByMapId.RemoveAt(num2);
			}
			else if (playerData.IsTaskClose(listTaskDataByMapId[num2].id))
			{
				listTaskDataByMapId.RemoveAt(num2);
			}
			else if (GamePlaySingleton<TaskManager>.Instance.HasDidTask(listTaskDataByMapId[num2].id))
			{
				listTaskDataByMapId.RemoveAt(num2);
			}
		}
		foreach (var item2 in runningTask)
		{
			(taskData, _) = item2;
			if ((playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id)) || (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id)) || (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(taskData.id)) || playerData.IsTaskClose(taskData.id))
			{
				continue;
			}
			if (listTaskDataByMapId.Contains(taskData))
			{
				listTaskDataByMapId.Remove(taskData);
			}
			TaskProcess taskProcessByIndex = taskData.GetTaskProcessByIndex(item2.Item2);
			if (taskProcessByIndex == null)
			{
				continue;
			}
			if (!string.IsNullOrEmpty(taskProcessByIndex.tip))
			{
				listProcessTip.Add($"\n【支线:{taskProcessByIndex.name}】:\n{taskProcessByIndex.tip}");
			}
			else
			{
				listProcessTip.Add($"\n【支线】:{taskData.name}");
			}
			List<TaskProcessTouch> listTouchsMain2 = taskProcessByIndex.GetListTouchsMain();
			if (listTouchsMain2 == null || listTouchsMain2.Count <= 0)
			{
				continue;
			}
			for (int j = 0; j < listTouchsMain2.Count; j++)
			{
				if (listTouchsMain2[j].IsNeedShowTouchTip())
				{
					num = listTouchsMain2[j].GetTouchId();
					TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(num);
					if (touchDataById != null)
					{
						hashSetTouchData.Add(touchDataById);
						SetZhiYingTaskData(listTouchsMain2[j], taskProcessByIndex, touchDataById);
					}
				}
				else
				{
					if (!listTouchsMain2[j].IsNeedShowTouchTipInMap(currentMapId))
					{
						continue;
					}
					(int, int) mapPosWithoutMapID = listTouchsMain2[j].GetMapPosWithoutMapID();
					if (mapPosWithoutMapID.Item1 > 0 && MapManager.Instance != null && MapManager.Instance.curretMapView != null)
					{
						tileView = MapManager.Instance.curretMapView.GetTileView(new Point(mapPosWithoutMapID.Item1, mapPosWithoutMapID.Item2));
						if (tileView != null)
						{
							SetZhiYingTaskData(listTouchsMain2[j], taskProcessByIndex);
							listPosShowTip.Add(tileView.Postion);
						}
					}
				}
			}
		}
		foreach (GProject.Data.TaskData item3 in listTaskDataByMapId)
		{
			if (item3.hideTip || !item3.CanDoThisTask() || GamePlaySingleton<TaskManager>.Instance.HasDidTask(item3.id))
			{
				continue;
			}
			TaskProcess taskProcessByIndex = item3.GetTaskProcessByIndex(0);
			if (taskProcessByIndex == null)
			{
				continue;
			}
			List<TaskProcessTouch> listTouchsMain3 = taskProcessByIndex.GetListTouchsMain();
			if (listTouchsMain3 == null || listTouchsMain3.Count <= 0)
			{
				continue;
			}
			for (int k = 0; k < listTouchsMain3.Count; k++)
			{
				if (listTouchsMain3[k].IsNeedShowTouchTip())
				{
					num = listTouchsMain3[k].GetTouchId();
					TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(num);
					if (touchDataById != null)
					{
						SetZhiYingTaskData(listTouchsMain3[k], taskProcessByIndex, touchDataById);
						hashSetTouchData.Add(touchDataById);
					}
				}
				else
				{
					if (!listTouchsMain3[k].IsNeedShowTouchTipInMap(currentMapId))
					{
						continue;
					}
					(int, int) mapPosWithoutMapID = listTouchsMain3[k].GetMapPosWithoutMapID();
					if (mapPosWithoutMapID.Item1 > 0 && MapManager.Instance != null && MapManager.Instance.curretMapView != null)
					{
						tileView = MapManager.Instance.curretMapView.GetTileView(new Point(mapPosWithoutMapID.Item1, mapPosWithoutMapID.Item2));
						if (tileView != null)
						{
							SetZhiYingTaskData(listTouchsMain3[k], taskProcessByIndex);
							listPosShowTip.Add(tileView.Postion);
						}
						else if (taskData != null)
						{
							Debug.LogError($"任务提示位置错误：{mapPosWithoutMapID.Item1} {mapPosWithoutMapID.Item2} 任务名:{taskData.name} 进程值:0");
						}
					}
				}
			}
		}
		if (MapManager.Instance != null && MapManager.Instance.curretMapView != null)
		{
			MapManager.Instance.curretMapView.ShowTouchObjTip(hashSetTouchData, hashSetTouchDataMain);
			MapManager.Instance.curretMapView.ShowTouchObjTip(listPosShowTip, listPosShowTipMain);
		}
	}

	private void InitButtons()
	{
		transforms[3].SimplePool(5, delegate(Transform trans, int index)
		{
			if (index < 4)
			{
				trans.gameObject.SetActive(value: false);
			}
			else
			{
				Button button = trans.GetComponent<Button>();
				Button.ButtonClickedEvent onClick11 = button.onClick;
				onClick11.RemoveAllListeners();
				onClick11.AddListener(delegate
				{
					UIManager.Instance.EnableButtonFalse(button);
					UIManager.Instance.ShowGetItemAddToList(null, "暂未开放", 0L);
				});
			}
		});
		Button.ButtonClickedEvent onClick = buttons[0].onClick;
		onClick.RemoveAllListeners();
		onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			Quaternion localRotation = buttons[0].transform.localRotation;
			Vector3 localPosition = transforms[0].localPosition;
			if (Mathf.Abs(localRotation.z) <= float.Epsilon)
			{
				transforms[0].DoLocalMovePosition(new Vector3(localPosition.x - 200f, localPosition.y, localPosition.z), 0.5f, null);
				buttons[0].transform.DOLocalRotate(new Vector3(localRotation.x, localRotation.y, -180f), 0.5f, delegate
				{
					buttons[0].enabled = true;
				});
			}
			else
			{
				transforms[0].DoLocalMovePosition(new Vector3(localPosition.x + 200f, localPosition.y, localPosition.z), 0.5f, null);
				buttons[0].transform.DOLocalRotate(new Vector3(localRotation.x, localRotation.y, 0f), 0.5f, delegate
				{
					buttons[0].enabled = true;
				});
			}
		});
		Button.ButtonClickedEvent onClick2 = buttons[1].onClick;
		onClick2.RemoveAllListeners();
		onClick2.AddListener(delegate
		{
			buttons[1].enabled = false;
			Quaternion localRotation = buttons[1].transform.localRotation;
			Vector3 localPosition = transforms[1].localPosition;
			if (Mathf.Abs(localRotation.z) <= float.Epsilon)
			{
				transforms[1].DoLocalMovePosition(new Vector3(localPosition.x + 360f, localPosition.y, localPosition.z), 0.5f, null);
				buttons[1].transform.DOLocalRotate(new Vector3(localRotation.x, localRotation.y, -180f), 0.5f, delegate
				{
					buttons[1].enabled = true;
				});
			}
			else
			{
				transforms[1].DoLocalMovePosition(new Vector3(localPosition.x - 360f, localPosition.y, localPosition.z), 0.5f, null);
				buttons[1].transform.DOLocalRotate(new Vector3(localRotation.x, localRotation.y, 0f), 0.5f, delegate
				{
					buttons[1].enabled = true;
				});
			}
		});
		Button.ButtonClickedEvent onClick3 = buttons[2].onClick;
		onClick3.RemoveAllListeners();
		onClick3.AddListener(delegate
		{
			buttons[2].enabled = false;
			UIMall uIMall = UIManager.Instance.ShowUI<UIMall>();
			if (uIMall != null)
			{
				uIMall.ShowMall();
			}
			buttons[2].enabled = true;
		});
		Button.ButtonClickedEvent onClick4 = buttons[3].onClick;
		onClick4.RemoveAllListeners();
		onClick4.AddListener(delegate
		{
			buttons[3].enabled = false;
			UIMall uIMall = UIManager.Instance.ShowUI<UIMall>();
			if (uIMall != null)
			{
				uIMall.ShowBuyGold();
			}
			buttons[3].enabled = true;
		});
		Button.ButtonClickedEvent onClick5 = buttons[4].onClick;
		onClick5.RemoveAllListeners();
		onClick5.AddListener(delegate
		{
			buttons[4].enabled = false;
			RoleAttributeViewData data = new RoleAttributeViewData
			{
				NpcData = null,
				PageIndex = 0,
				OpenType = 1
			};
			UIManager.Instance.OpenUI<UIRoleAttribute>(data);
			buttons[4].enabled = true;
		});
		m_AttributeBtn.onClick.RemoveAllListeners();
		m_AttributeBtn.onClick.AddListener(delegate
		{
			RoleAttributeViewData data = new RoleAttributeViewData
			{
				NpcData = null,
				PageIndex = 0,
				OpenType = 1
			};
			UIManager.Instance.OpenUI<UIRoleAttribute>(data);
			GoWorldTime(isGo: false);
		});
		m_UILiftSkillBtn.onClick.RemoveAllListeners();
		m_UILiftSkillBtn.onClick.AddListener(delegate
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
					uI.ShowRoleAttribute(10);
				}
			}
		});
		m_mapBtn.onClick.RemoveAllListeners();
		m_mapBtn.onClick.AddListener(delegate
		{
			if (!GetIsTalkIng())
			{
				UIMap.OpenView();
			}
		});
		Button.ButtonClickedEvent onClick6 = buttons[5].onClick;
		onClick6.RemoveAllListeners();
		onClick6.AddListener(delegate
		{
			buttons[5].enabled = false;
			UIManager.Instance.ShowUseItemPanel(ItemUseType.SP, null, null);
			buttons[5].enabled = true;
		});
		btnUpload.enabled = true;
		btnUpload.onClick.RemoveAllListeners();
		btnUpload.onClick.AddListener(delegate
		{
			UIManager.Instance.OpenUI("UISystemMenu");
		});
		btn_Help.onClick.RemoveAllListeners();
		btn_Help.onClick.AddListener(delegate
		{
			UIManager.Instance.OpenUI("UIGuideHelp");
		});
		btn_Time.onClick.RemoveAllListeners();
		btn_Time.onClick.AddListener(delegate
		{
			UIManager.Instance.GetUI<UIWorldTime>().OnMeditation();
		});
		objOnUpLoad.SetActive(value: false);
		Button.ButtonClickedEvent onClick7 = buttons[6].onClick;
		onClick7.RemoveAllListeners();
		onClick7.AddListener(delegate
		{
			buttons[6].enabled = false;
			UIManager.Instance.ShowUI<UIBag>();
			buttons[6].enabled = true;
		});
		Button.ButtonClickedEvent onClick8 = buttons[7].onClick;
		onClick8.RemoveAllListeners();
		onClick8.AddListener(delegate
		{
			buttons[7].enabled = false;
			UIManager.Instance.ShowUI<UIWuXue>().selectWuxueType = WuxueType.武功;
			buttons[7].enabled = true;
		});
		Button.ButtonClickedEvent onClick9 = buttons[8].onClick;
		onClick9.RemoveAllListeners();
		onClick9.AddListener(delegate
		{
			buttons[8].enabled = false;
			UIManager.Instance.ShowUI<UITeam>();
			buttons[8].enabled = true;
		});
		Button.ButtonClickedEvent onClick10 = buttons[9].onClick;
		onClick10.RemoveAllListeners();
		onClick10.AddListener(delegate
		{
			buttons[9].enabled = false;
			UIManager.Instance.ShowUI<UISorcery>();
			buttons[9].enabled = true;
		});
	}

	public bool IsInPlot()
	{
		if (!objs[0].activeSelf)
		{
			return false;
		}
		if (objPanelText[0].activeSelf || objPanelText[1].activeSelf)
		{
			return true;
		}
		return false;
	}

	private IEnumerator UIRoleAttribute()
	{
		yield return null;
	}

	private void UpdateFlyTip()
	{
		if (ObjFlyTip.activeSelf)
		{
			if (MapManager.Instance != null && MapManager.Instance.IsShowFlyChoose && GetIsTalkIng())
			{
				MapManager.Instance.HideFlyTileViews();
			}
			flyTipBar.Value = playerData.BigWorldStrength / (float)playerData.roleAttribute.strength;
		}
		else if (MapManager.Instance != null && MapManager.Instance.IsShowFlyChoose)
		{
			MapManager.Instance.HideFlyTileViews();
		}
	}

	private void LateUpdate()
	{
		OnAddTime();
		UpdateTouchNPCUIOnLateUpdate();
		UpdateFlyTip();
	}

	public void OnSecondUpdate()
	{
		FreshUI();
		CheckSkillTask();
	}

	public void GoToBattle()
	{
	}

	private void OnHourChange()
	{
		this.DelayDoSomething(0.06f, delegate
		{
			EventSystem.Fire(EventName.OnHourChange);
			ShowTouchs();
		});
	}

	private void InitGameTimeShow()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		GamePlaySingleton<WorldEvolutionManager>.Instance.GameDay = playerData.day;
	}

	private void GameTimeShow()
	{
		if (!(MapManager.Instance == null))
		{
			m_worldTime.text = WorldTime.GetTimeString() + $"({MapManager.Instance.GetWeatherType()})";
			if (WordManager.Singleton.Open)
			{
				m_worldTime.text = m_worldTime.text.Replace("晴天", "Sunny").Replace("雨天", "Rainy").Replace("雪天", "Snowy")
					.Replace("雷雨天", "Thunderstorm")
					.Replace("雾天", "Foggy") + ")";
			}
			m_uIShiCheng.SetShiChengData();
		}
	}

	public void UpdatePlayerFullness(int change)
	{
		if (playerData != null)
		{
			if (!playerData.isSandBoxMode)
			{
				txt_fullness.transform.parent.gameObject.SetActive(value: false);
			}
			else if (playerData.fullness > NpcActionUtil.worldTimeConfig.hungerThreshold)
			{
				txt_fullness.text = $"{playerData.fullness}/{100}";
			}
			else
			{
				txt_fullness.text = $"<color=#ff0000>{playerData.fullness}</color>/{100}";
			}
		}
	}

	public void UpDataPlayerJingLi()
	{
		if (playerData != null)
		{
			AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(playerData.attribute);
			if (jingjieData != null)
			{
				m_worldTime_1.text = $"{playerData.SP}/{jingjieData.energy + Singleton<PlayerDataManager>.Instance.GetOtherSp()}";
			}
		}
	}

	private void UpdateBigWorldStrength()
	{
		int num = (int)Singleton<GDataManager>.Instance.playerData.BigWorldStrength;
		int strength = Singleton<GDataManager>.Instance.playerData.roleAttribute.strength;
		m_worldStrength.text = $"{num}/{strength}";
	}

	public void UpDataTouch()
	{
		if (!(GameManager.Instance == null) && !GameManager.Instance.IsLoadingMap())
		{
			ShowTouchs();
			UpdateNPCPanel();
		}
	}

	public void CloseTaskAvatar(bool isShow)
	{
		avatar_1.SetActive(isShow);
		avatar_2.SetActive(isShow);
	}

	public void CloseTask(bool isShow)
	{
	}

	public void SetTime()
	{
		if (myTime == null)
		{
			if (Singleton<GDataManager>.Instance.playerData == null)
			{
				Singleton<GDataManager>.Instance.playerData = new PlayerData();
				Singleton<GDataManager>.Instance.playerData.myTime = new MyTime();
			}
			else if (Singleton<GDataManager>.Instance.playerData.myTime == null)
			{
				Singleton<GDataManager>.Instance.playerData.myTime = new MyTime();
			}
			myTime = Singleton<GDataManager>.Instance.playerData.myTime;
			ShowHour(myTime.hour);
		}
		if (lockTime)
		{
			return;
		}
		addTime = Time.realtimeSinceStartup - cutTime;
		myTime.time += addTime;
		cutTime = Time.realtimeSinceStartup;
		_ = myTime.hour;
		int num = (int)(myTime.time / hourTime);
		if (num > 0)
		{
			if (playerData.SP < playerData.GetMaxSP())
			{
				playerData.SP += num;
				if (playerData.SP > playerData.GetMaxSP())
				{
					playerData.SP = playerData.GetMaxSP();
				}
			}
			myTime.hour += num;
			if (myTime.hour >= 12)
			{
				myTime.hour = 0;
			}
			LightToHour(3f);
			ShowHour(myTime.hour);
			OnHourChange();
		}
		myTime.time %= hourTime;
		float z = 87f - (float)hourDegree * (myTime.time / hourTime) - (float)(myTime.hour * hourDegree);
		images[1].transform.localRotation = Quaternion.Euler(0f, 0f, z);
	}

	public void AddTimeEvent(Action<float> actionTimeEvent)
	{
		if (listTimeEvent == null)
		{
			listTimeEvent = new List<Action<float>>();
		}
		listTimeEvent.Add(actionTimeEvent);
	}

	public void RemoveTimeEvent(Action<float> actionTimeEvent)
	{
		if (actionTimeEvent != null)
		{
			if (listTimeEvent == null)
			{
				actionTimeEvent = null;
			}
			else
			{
				listTimeEvent.Remove(actionTimeEvent);
			}
		}
	}

	public void OnAddTime()
	{
		addTime = Time.realtimeSinceStartup - cutTime;
		cutTime = Time.realtimeSinceStartup;
		if (listTimeEvent != null)
		{
			for (int i = 0; i < listTimeEvent.Count; i++)
			{
				listTimeEvent[i]?.Invoke(addTime);
			}
		}
	}

	private void LightToBlack(float toBlackTime = 0.5f, Action callback = null)
	{
		Singleton<NpcManager>.Instance.SetNpcEntityNameActivate(show: false);
		MapManager.Instance.Player.SetLight2DFalse();
		MapManager.Instance.LightToBlackAll(toBlackTime, callback);
		MapManager.Instance.Player.SetNameActivate(show: false);
	}

	private void CheckStartAnimationPlay()
	{
		newPlayerStartAnimPlayed = true;
		if (!SandBoxManager.isSandBoxMode)
		{
			ShowStartAnmation();
		}
	}

	public void ShowStartAnmation()
	{
		SoundManager.Instance.StopSoundByType(SoundManager.ESGType.Ambient);
		SoundManager.Instance.StopMusicByName(isStop: true);
		playerOverStartAnmation = 1;
		videoStartAnmation.SetActive(value: true);
		videoStartAnmation.GetComponent<VideoPlayer>().targetTexture.Release();
		objImageStartAnmation.SetActive(value: true);
		this.DelayDoSomething(53f, delegate
		{
			if (playerOverStartAnmation == 1)
			{
				videoStartAnmation.SetActive(value: false);
				someDays.SetActive(value: true);
				someDays.transform.GetChild(0).gameObject.SetActive(value: true);
				someDays.transform.GetChild(1).gameObject.SetActive(value: false);
			}
		});
		this.DelayDoSomething(55f, delegate
		{
			if (playerOverStartAnmation == 1)
			{
				PlayQingpingcunBlack();
			}
		});
		this.DelayDoSomething(56f, delegate
		{
			if (playerOverStartAnmation == 1)
			{
				objImageStartAnmation.SetActive(value: false);
				playerOverStartAnmation = 0;
				isPlaySound = true;
				someDays.SetActive(value: false);
				PlaySoundAmbient(null);
				SoundManager.Instance.StopMusicByName(isStop: false);
				SoundManager.Instance.PlayMusicByMapId(currentMapId);
			}
		});
	}

	public void CloseStartAnmation()
	{
		if (!someDays.activeSelf)
		{
			videoStartAnmation.SetActive(value: false);
			someDays.SetActive(value: true);
			someDays.GetComponent<UnityEngine.UI.Image>().color = new UnityEngine.Color(0f, 0f, 0f, 1f);
			someDays.transform.GetChild(0).GetComponent<UnityEngine.UI.Image>().color = new UnityEngine.Color(1f, 1f, 1f, 1f);
			someDays.transform.GetChild(0).gameObject.SetActive(value: true);
			someDays.transform.GetChild(1).gameObject.SetActive(value: false);
			this.DelayDoSomething(2f, PlayQingpingcunBlack);
			this.DelayDoSomething(3f, delegate
			{
				objImageStartAnmation.SetActive(value: false);
				playerOverStartAnmation = 0;
				isPlaySound = true;
				someDays.SetActive(value: false);
				PlaySoundAmbient(null);
				SoundManager.Instance.StopMusicByName(isStop: false);
				SoundManager.Instance.PlayMusicByMapId(currentMapId);
			});
		}
	}

	private void PlayQingpingcunBlack()
	{
		ShortcutExtensions46.DOColor(endValue: new UnityEngine.Color(0f, 0f, 0f, 0f), target: someDays.GetComponent<UnityEngine.UI.Image>(), duration: 2f);
		ShortcutExtensions46.DOColor(endValue: new UnityEngine.Color(1f, 1f, 1f, 0f), target: someDays.transform.GetChild(0).GetComponent<UnityEngine.UI.Image>(), duration: 2f);
	}

	private void PlayWumingjiBlack()
	{
		float duration = 2f;
		objImageStartAnmation.SetActive(value: true);
		videoStartAnmation.SetActive(value: false);
		someDays.SetActive(value: true);
		someDays.GetComponent<UnityEngine.UI.Image>().color = UnityEngine.Color.black;
		Transform child = someDays.transform.GetChild(0);
		Transform child2 = someDays.transform.GetChild(1);
		child.gameObject.SetActive(value: false);
		child2.gameObject.SetActive(value: true);
		child2.GetComponent<UnityEngine.UI.Image>().color = UnityEngine.Color.white;
		ShortcutExtensions46.DOColor(endValue: new UnityEngine.Color(0f, 0f, 0f, 0f), target: someDays.GetComponent<UnityEngine.UI.Image>(), duration: duration);
		ShortcutExtensions46.DOColor(endValue: new UnityEngine.Color(1f, 1f, 1f, 0f), target: child2.GetComponent<UnityEngine.UI.Image>(), duration: duration);
		this.DelayDoSomething(1f, delegate
		{
			objImageStartAnmation.SetActive(value: false);
		});
	}

	private void LightToHour(float toTime = 0.5f, Action callback = null)
	{
		Singleton<NpcManager>.Instance.SetNpcEntityNameActivate(show: true);
		if (!(MapManager.Instance == null))
		{
			MapManager.Instance.Player.SetNameActivate(show: true);
			MapManager.Instance.UpdateLightState(toTime, callback);
		}
	}

	private void ShowHour(int hour)
	{
		for (int i = 0; i < transforms[2].childCount; i++)
		{
			transforms[2].GetChild(i).gameObject.SetActive(i == hour);
		}
	}

	private void InitRedPoint()
	{
		GamePlaySingleton<RedPointManager>.Instance.AddRedPoint(ERedPointID.MainTopRight, m_AttributeBtn.transform, ERedPointID.None, 40f, 40f);
	}

	private void UpdateRedPoint()
	{
		GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.MainTopRight);
	}

	private void OnAddItem(int itemId)
	{
		UpdateRedPoint();
		string[] array;
		if (!Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon && Singleton<GDataManager>.Instance.GetGuideDataById(1001) != null)
		{
			array = Singleton<GDataManager>.Instance.GetGuideDataById(1001).itemGoGuide.Split(";");
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == itemId.ToString())
				{
					GamePlaySingleton<GuideManager>.Instance.m_guideEquipZbId = itemId;
					GamePlaySingleton<GuideManager>.Instance.StartGuide(1001);
				}
			}
		}
		if (Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue || Singleton<GDataManager>.Instance.GetGuideDataById(1011) == null)
		{
			return;
		}
		array = Singleton<GDataManager>.Instance.GetGuideDataById(1011).itemGoGuide.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == itemId.ToString())
			{
				GamePlaySingleton<GuideManager>.Instance.m_guideEquipWuxueId = itemId;
				GamePlaySingleton<GuideManager>.Instance.StartGuide(1011);
			}
		}
	}

	private void GoNpcInTeam(NPCData npc, bool inTeam)
	{
		Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npc.id, inTeam, npc);
	}

	public void ShowRoleAttribute(int pageIndex, NPCData npcData = null)
	{
		if (_viewData == null)
		{
			_viewData = new RoleAttributeViewData();
		}
		_viewData.NpcData = npcData;
		_viewData.OpenType = 1;
		_viewData.PageIndex = pageIndex;
		UIManager.Instance.OpenUI<UIRoleAttribute>(_viewData);
	}

	private void NeedTestBattle(List<BattleData> _battleDatas)
	{
		bool flag = false;
		BattleData battleData = _battleDatas[0];
		int num = battleData.武学Id;
		int weaponType = battleData.WeaponType;
		int 武器类型Id = battleData.武器类型Id;
		switch (dropdownWuXue)
		{
		case TestDropdownWuXue.两仪剑法:
			num = 102005;
			weaponType = 2;
			武器类型Id = 2;
			break;
		case TestDropdownWuXue.回马枪:
			num = 104001;
			weaponType = 4;
			武器类型Id = 4;
			break;
		case TestDropdownWuXue.大法杖:
			num = 104003;
			weaponType = 4;
			武器类型Id = 4;
			break;
		case TestDropdownWuXue.千段拳:
			num = 101001;
			weaponType = 1;
			武器类型Id = 1;
			break;
		case TestDropdownWuXue.伏阳开碑拳:
			num = 101002;
			weaponType = 1;
			武器类型Id = 1;
			break;
		case TestDropdownWuXue.匕首:
			num = 115001;
			weaponType = 15;
			武器类型Id = 15;
			break;
		case TestDropdownWuXue.辟邪剑_暂无:
			num = 102006;
			weaponType = 2;
			武器类型Id = 2;
			break;
		case TestDropdownWuXue.火枪:
			num = 140001;
			weaponType = 14;
			武器类型Id = 14;
			battleData.DefatultState = "huoqiang";
			break;
		case TestDropdownWuXue.太极拳:
			num = 101003;
			weaponType = 1;
			武器类型Id = 1;
			break;
		case TestDropdownWuXue.剑法1_凌鸿剑势:
			num = 102001;
			weaponType = 2;
			武器类型Id = 2;
			break;
		case TestDropdownWuXue.内功轻功_编辑器自定义:
			num = 102001;
			weaponType = 2;
			flag = true;
			break;
		case TestDropdownWuXue.剑法2_清风剑法:
			num = 102002;
			weaponType = 2;
			武器类型Id = 2;
			break;
		case TestDropdownWuXue.剑法3_沧海观澜刀法:
			num = 102003;
			weaponType = 2;
			武器类型Id = 2;
			break;
		case TestDropdownWuXue.悲遮扇法:
			num = 105001;
			weaponType = 5;
			武器类型Id = 5;
			break;
		case TestDropdownWuXue.暗器_普攻重击:
			num = 106001;
			weaponType = 6;
			武器类型Id = 6;
			break;
		case TestDropdownWuXue.枪法2_玄黄入阵旌:
			num = 104002;
			weaponType = 4;
			武器类型Id = 4;
			break;
		case TestDropdownWuXue.重刃_斩铁无锋卷:
			num = 103001;
			weaponType = 3;
			武器类型Id = 3;
			break;
		case TestDropdownWuXue.绳镖:
			num = 111000;
			weaponType = 11;
			武器类型Id = 11;
			break;
		case TestDropdownWuXue.双手轻刃_拔刀术:
			weaponType = 10;
			武器类型Id = 10;
			num = 110001;
			break;
		case TestDropdownWuXue.腿法:
			武器类型Id = 9;
			weaponType = 9;
			num = 109001;
			break;
		case TestDropdownWuXue.短兵:
			weaponType = 15;
			武器类型Id = 15;
			num = 120001;
			battleData.DefatultState = "duanbing";
			break;
		case TestDropdownWuXue.弓箭:
			武器类型Id = 12;
			weaponType = 12;
			num = 120000;
			battleData.DefatultState = "gongjian";
			break;
		}
		TestManager.Singleton.GOLD_FINGER = true;
		if (num != 0)
		{
			battleData.武学Id = num;
			battleData.WeaponType = weaponType;
			battleData.武器类型Id = 武器类型Id;
		}
		switch (num)
		{
		case 102005:
			battleData.SetSkillList("1020501", "1020503", "1020505", "1020001", "1020002", "201001", "301001", "901102", "901002");
			break;
		case 104001:
			battleData.SetSkillList("1040101", "1040103", "1040105", "1040001", "1040002", "201001", "301001", "901102", "901002");
			break;
		case 104003:
			battleData.SetSkillList("1040301", "1040303", "1040305", "1040001", "1040002", "201001", "301001", "901102", "901002");
			break;
		case 101001:
			battleData.SetSkillList("1010101_1", "1010103_1", "1010105", "1010001", "1010002", "201001", "301001", "901102", "901002");
			break;
		case 101002:
			battleData.SetSkillList("1010201", "1010203", "1010205", "1010001", "1010002", "201001", "301001", "901102", "901002");
			break;
		case 115001:
			battleData.SetSkillList("1150101", "1150103", "1150105", "1150001", "1150002", "201001", "301001", "901102", "901002");
			break;
		case 140001:
			battleData.SetSkillList("1400101", "1400103", "1400105", "1400001", "1400002", "201001", "301001", "901102", "901002");
			break;
		case 102001:
		{
			if (!flag)
			{
				battleData.SetSkillList("1020201_1", "1020203", "1020205", "1020001", "1020002", "201016", "301001", "901102", "901002");
				break;
			}
			int nG = (int)TestManager.Singleton.NG;
			string cw_r = nG.ToString();
			nG = (int)TestManager.Singleton.QG;
			battleData.SetSkillList("1020201_1", "1020203", "1020205", "1020001", "1020002", cw_r, nG.ToString(), "901102", "901002");
			break;
		}
		case 102002:
			battleData.SetSkillList("1020301", "1020303", "1020305", "1020001", "1020002", "201001", "301001", "901102", "901002");
			break;
		case 102003:
			battleData.SetSkillList("1020401", "1020403", "1020405", "1020001", "1020002", "201001", "301001", "901102", "901002");
			break;
		case 102006:
			battleData.SetSkillList("1020601", "1020603", "1020605", "1020001", "1020002", "201001", "301001", "901102", "901002");
			break;
		case 101003:
			battleData.SetSkillList("1010301", "1010303", "1010305", "1010001", "1010002", "201001", "301001", "901102", "901002");
			break;
		case 104002:
			battleData.SetSkillList("1040201", "1040203", "1040205", "1040001", "1040002", "201001", "301001", "901102", "901002");
			break;
		case 105001:
			battleData.SetSkillList("1050101", "1050103", "1050105", "1050001", "1050002", "201001", "301001", "901102", "901002");
			break;
		case 111000:
			battleData.SetSkillList("1110101", "1110103", "1110105", "1110001", "1110002", "201001", "301001", "901102", "901002");
			break;
		case 103001:
			battleData.SetSkillList("1030101", "1030103", "1030105", "1030001", "1030002", "201001", "301001", "901102", "901002");
			break;
		case 106001:
			battleData.SetSkillList("1060101", "1060103", "1060105", "1060001", "1060002", "201001", "301001", "901102", "901002");
			break;
		case 109001:
			battleData.SetSkillList("1090101", "1090103", "1090105", "1090001", "1090002", "201001", "301006", "901102", "901002");
			break;
		case 110001:
			battleData.SetSkillList("1100101", "1100103", "1100105", "1100001", "1100002", "201001", "301006", "901102", "901002");
			break;
		case 120001:
			battleData.SetSkillList("1200101", "1200103", "1200105", "1200001", "1200002", "201001", "301006", "901102", "901002");
			break;
		case 120000:
			battleData.SetSkillList("1200101", "1200103", "1200105", "1200001", "1200002", "201001", "301006", "901102", "901002");
			break;
		}
		if (!isTestMuTouRen)
		{
			return;
		}
		isTestMuTouRen = false;
		battleData.SetXinJueList(new List<int> { 8020201, 8020202, 80202023, 8020204 });
		foreach (BattleData _battleData in _battleDatas)
		{
			if (_battleData != battleData)
			{
				_battleData.攻击欲望 = 0;
				_battleData.智力 = -1;
				_battleData.气血值 = 36000;
				_battleData.最大气血 = _battleData.气血值;
				_battleData.移动速度 = 1000;
				_battleData.游走时间 = 3;
				_battleData.闪避欲望 = 0;
				_battleData.弹反欲望 = 0;
				_battleData.格挡欲望 = 0;
				_battleData.体力恢复 = 10;
				_battleData.真气上限 = 10;
				_battleData.真气 = 10;
				_battleData.体力 = 100;
				_battleData.体力上限 = 100;
				_battleData.内劲基础增长 = 100;
			}
		}
		while (_battleDatas.Count > 2)
		{
			_battleDatas.RemoveAt(_battleDatas.Count - 1);
		}
		_battleDatas[1].SetName("木头人");
	}

	public void HideTalkUI()
	{
		RemoveTimeEvent(actionTimeEvent);
		StopTimeOver();
		objPanelText[0].SetActive(value: false);
		objPanelText[1].SetActive(value: false);
		MapManager.CanPlayerRun = true;
		objProgressBar.SetActive(value: false);
		objProgressBarLitmitTime.SetActive(value: false);
		objInputPWD.SetActive(value: false);
		objs[6].SetActive(value: false);
		transforms[5].SetChildActive(active: false);
		ObjFlyTip.SetActive(value: false);
		objs[7].SetActive(value: false);
		objs[8].SetActive(value: false);
		CheckTouchTips();
	}

	public void HideTalkUI2()
	{
		objPanelText[0].SetActive(value: false);
		objPanelText[1].SetActive(value: false);
		objProgressBar.SetActive(value: false);
		objProgressBarLitmitTime.SetActive(value: false);
		objInputPWD.SetActive(value: false);
		objs[6].SetActive(value: false);
		transforms[5].SetChildActive(active: false);
		ObjFlyTip.SetActive(value: false);
		objs[7].SetActive(value: false);
		objs[8].SetActive(value: false);
	}

	private void CheckTouchTips()
	{
		if (tipsShowUpdata == null)
		{
			return;
		}
		foreach (KeyValuePair<long, GameObject> tipsShowUpdatum in tipsShowUpdata)
		{
			if (!(tipsShowUpdatum.Value != null))
			{
				continue;
			}
			TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById((int)tipsShowUpdatum.Key);
			if (touchDataById == null)
			{
				continue;
			}
			bool flag = hashSetTouchData != null && hashSetTouchData.Contains(touchDataById);
			if (!flag)
			{
				TouchData touchDataById2 = Singleton<GDataManager>.Instance.GetTouchDataById(touchDataById.id);
				if (touchDataById2 != null)
				{
					flag = hashSetTouchData != null && hashSetTouchData.Contains(touchDataById2);
				}
			}
			tipsShowUpdatum.Value.SetActive(flag);
		}
		tipsShowUpdata = new Dictionary<long, GameObject>();
	}

	public bool GetIsTalkIng()
	{
		if (!objPanelText[0].gameObject.activeSelf && !objPanelText[1].gameObject.activeSelf && !m_npcTalk.gameObject.activeSelf)
		{
			return m_npcCorseTalk.gameObject.activeSelf;
		}
		return true;
	}

	private void CheckNpcInfo(InputActionEventData eventData)
	{
		if (objPanelText[1].activeInHierarchy)
		{
			GameEventManager.Instance.BacktrackingFocus = GameEventManager.Instance.CurrentSelectGameObject;
			m_npcLookBtn.onClick?.Invoke();
		}
	}

	public void CloseTalkUI()
	{
		EndTalk();
		m_npcTalk.gameObject.SetActive(value: false);
	}

	public void GoToAction(List<string> listAction, Action callback)
	{
		try
		{
			if (listAction.Count > 0)
			{
				string action = listAction[0];
				listAction.RemoveAt(0);
				DoAction(action, delegate
				{
					this.DelayDoSomething(0.03f, delegate
					{
						GoToAction(listAction, callback);
					});
				});
			}
			else
			{
				callback?.Invoke();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format("GoToAction error:" + ex.Message + "  \n stackTrace:\n" + ex.StackTrace + "; "));
			CloseTalkUI();
		}
	}

	public void ShowPanelToTextEnd(Action callback)
	{
		objPanelToTextEnd.SetActive(value: true);
		if (btnPanelToTextEnd == null)
		{
			btnPanelToTextEnd = objPanelToTextEnd.GetComponent<Button>();
		}
		Button.ButtonClickedEvent onClick = btnPanelToTextEnd.onClick;
		onClick.RemoveAllListeners();
		onClick.AddListener(delegate
		{
			btnPanelToTextEnd.enabled = false;
			onClick.RemoveAllListeners();
			objPanelToTextEnd.SetActive(value: false);
			callback?.Invoke();
			btnPanelToTextEnd.enabled = true;
		});
	}

	public void SkipTextEnd()
	{
		if (objPanelToTextEnd.activeInHierarchy && btnPanelToTextEnd.enabled)
		{
			if (textTalk != null && textTalk.IsSkippable())
			{
				textTalk?.SkipTypeText();
			}
			else
			{
				btnPanelToTextEnd.onClick?.Invoke();
			}
		}
	}

	public void HidePanelToTextEnd()
	{
		objPanelToTextEnd.GetComponent<Button>().onClick.RemoveAllListeners();
		objPanelToTextEnd.SetActive(value: false);
	}

	public void UpdateNPCPanel()
	{
		if (playerData != null)
		{
			Point point = new Point(playerData.posX, playerData.posY);
			if (dicPointTouchDatas != null)
			{
				dicPointTouchDatas.TryGetValue(point, out tempTouchDatas);
			}
			TileView tileView = MapManager.Instance.curretMapView.GetTileView(point);
			TryShowTouchView(tileView, isFresh: true);
		}
	}

	private void OnPlayerStopRun()
	{
		UpdateNPCPanel();
	}

	private void TryShowTouchView(TileView tileView, bool isFresh = false)
	{
		if (tileView == null)
		{
			Debug.LogError("tile数据是空？");
			return;
		}
		talkTouchDatas.Clear();
		if (tempTouchDatas != null)
		{
			talkTouchDatas.AddRange(tempTouchDatas);
		}
		int terrainType = tileView.GetTerrainType();
		int num = 0;
		num = ((terrainType != 5) ? $"{currentMapId}{terrainType}".ToInt() : tileView.tile.NameObj.Id);
		TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(num);
		if (touchDataById != null)
		{
			talkTouchDatas.Add(touchDataById);
		}
		if (!MapManager.Instance.Player.IsRunning)
		{
			if (Singleton<GDataManager>.Instance.dicTouchRange.ContainsKey(currentMapId) && Singleton<GDataManager>.Instance.dicTouchRange[currentMapId].points.Contains($"{tileView.Point.X},{tileView.Point.Y}"))
			{
				string text = Singleton<GDataManager>.Instance.dicTouchRange[currentMapId].points;
				string[] array;
				if (Singleton<GDataManager>.Instance.dicTouchRange[currentMapId].points.Contains("|"))
				{
					array = Singleton<GDataManager>.Instance.dicTouchRange[currentMapId].points.Split("|");
					foreach (string text2 in array)
					{
						if (text2.Contains($"{tileView.Point.X},{tileView.Point.Y}"))
						{
							text = text2;
							break;
						}
					}
				}
				array = text.Split(";");
				foreach (string point in array)
				{
					List<TouchData> npcTounchData = Singleton<NpcManager>.Instance.GetNpcTounchData(FunTool.GetPoint(point), talkTouchDatas);
					talkTouchDatas.AddRange(npcTounchData);
				}
			}
			else
			{
				List<TouchData> npcTounchData2 = Singleton<NpcManager>.Instance.GetNpcTounchData(tileView.Point, talkTouchDatas);
				talkTouchDatas.AddRange(npcTounchData2);
			}
		}
		EventSystem.Fire(EventName.UpDateTsSceneImage, arg1: false);
		List<TouchData> npcTounchData3 = Singleton<PlayerDataManager>.Instance.GetNpcTounchData(MapManager.Instance.curretMapView.mapId, tileView.Point);
		talkTouchDatas.AddRange(npcTounchData3);
		if (playerData != null && playerData.m_deathNpcTouchId != null)
		{
			List<TouchData> list = new List<TouchData>();
			foreach (TouchData talkTouchData in talkTouchDatas)
			{
				if (playerData.m_deathNpcTouchId.Contains(talkTouchData.id))
				{
					list.Add(talkTouchData);
				}
			}
			foreach (TouchData item in list)
			{
				talkTouchDatas.Remove(item);
			}
		}
		talkTouchDatas.Sort((TouchData x, TouchData y) => y.touchType.CompareTo(x.touchType));
		ShowTouchView(isFresh);
	}

	private bool BattleTeamTrigger()
	{
		if (talkTouchDatas != null && talkTouchDatas.Count > 0)
		{
			TouchData touchData = null;
			for (int i = 0; i < talkTouchDatas.Count; i++)
			{
				touchData = talkTouchDatas[i];
				if (!touchData.IsBattleTeam())
				{
					continue;
				}
				MonsterTeamData monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(touchData.id);
				if (monsterTeamDataById != null && !playerData.ContainsBattle(playerData.mapId, playerData.posX, playerData.posY))
				{
					if (playerData.SP >= 3)
					{
						playerData.SP -= 3;
						Debug.LogErrorFormat("666666 map:{0} X:{1} Y:{2}", playerData.mapId, playerData.posX, playerData.posY);
						GoToBattle(monsterTeamDataById, delegate
						{
						}, needUpdate: true);
						return true;
					}
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "精力不足以战斗，请补充精力", 0L);
				}
			}
		}
		return false;
	}

	private void OnStartRun()
	{
		if (tweenersTouchView == null)
		{
			tweenersTouchView = new List<Tweener>();
		}
		for (int i = 0; i < tweenersTouchView.Count; i++)
		{
			tweenersTouchView[i].Kill();
			tweenersTouchView[i] = null;
		}
		tweenersTouchView.Clear();
	}

	private void ShowTouchView(bool isFresh = false)
	{
		int num = 0;
		if (talkTouchDatas == null)
		{
			talkTouchDatas = new List<TouchData>();
		}
		if (talkTouchDatas != null && talkTouchDatas.Count > 0)
		{
			num = talkTouchDatas.Count;
		}
		if (num > 0)
		{
			talkTouchDatas.Reverse();
		}
		List<TouchData> list = new List<TouchData>();
		for (int i = 0; i < talkTouchDatas.Count; i++)
		{
			list.Add(talkTouchDatas[i]);
		}
		if (list.Count == talkTouchDatas_old.Count)
		{
			bool flag = true;
			for (int j = 0; j < list.Count; j++)
			{
				if (!list[j].Equals(talkTouchDatas_old[j]))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return;
			}
		}
		foreach (TouchData data in talkTouchDatas_old)
		{
			if (!list.Exists((TouchData a) => a.Equals(data)))
			{
				talkTouchDatas_allPools.Find((TouchData a) => a.Equals(data))?.SetActiveOnPanel(active: false);
			}
		}
		currShowTouchList.Clear();
		int num2 = -1;
		foreach (TouchData data2 in list)
		{
			num2++;
			TouchData touchData = talkTouchDatas_allPools.Find((TouchData a) => a.Equals(data2));
			if (touchData != null)
			{
				bool flag2 = hashSetTouchData != null && hashSetTouchData.Contains(touchData);
				if (!flag2)
				{
					TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(touchData.id);
					if (touchDataById != null)
					{
						flag2 = hashSetTouchData != null && hashSetTouchData.Contains(touchDataById);
					}
				}
				touchData.SetActiveOnPanel(active: true, flag2);
				currShowTouchList.Add(touchData);
				continue;
			}
			TouchData touchData2 = talkTouchDatas_allPools.Find((TouchData a) => a.Same(data2));
			if (touchData2 != null)
			{
				touchData2.SetActiveOnPanel(active: true);
				touchData2.name = data2.name;
				touchData2.avatarData = data2.avatarData;
				touchData2.npgIdOnDead = data2.npgIdOnDead;
				touchData2.UpdateUI_Name();
				touchData2.UpdateUI_Avatar();
				currShowTouchList.Add(touchData2);
				continue;
			}
			if (tranTouchMoban == null)
			{
				Debug.LogError("tranTouchMoban ui error");
				return;
			}
			Transform transform = UnityEngine.Object.Instantiate(tranTouchMoban, transTouchView, worldPositionStays: false);
			TouchData touchData3 = list[num2];
			touchData3.objOnPanel = transform.gameObject;
			touchData3.SetActiveOnPanel(active: true);
			currShowTouchList.Add(touchData3);
			string imageTile = touchData3.imageTile;
			Text component = transform.FindChildByName("TextName").GetComponent<Text>();
			component.text = string.Empty;
			UnityEngine.UI.Image npcImage = transform.Find("IconBg/Icon").GetComponent<UnityEngine.UI.Image>();
			Canvas component2 = transform.GetComponent<Canvas>();
			if (component2 != null)
			{
				component2.sortingOrder = num - num2;
			}
			transform.GetComponent<CanvasGroup>().alpha = 1f;
			Transform transform2 = transform.FindChildByName(m_setRoleAvatar_Npc2.name);
			transform.Find("dieTip").gameObject.SetActive(value: false);
			if (!string.IsNullOrEmpty(imageTile))
			{
				transform2?.gameObject.SetActive(value: false);
				int num3 = imageTile.ToInt();
				if (num3 > 0)
				{
					transform.name = num3.ToString();
					if (playerData.IsNPCDead(num3))
					{
						TouchData touchDataById2 = Singleton<GDataManager>.Instance.GetTouchDataById(num3);
						if (touchDataById2 != null)
						{
							touchDataById2 = Singleton<GDataManager>.Instance.GetTouchDataById(touchDataById2.npgIdOnDead);
						}
						if (touchDataById2 != null)
						{
							component.text = touchDataById2.name;
						}
					}
					Singleton<GDataManager>.Instance.LoadHeader(npcImage, imageTile, delegate(Sprite sprite)
					{
						Rect rect = sprite.rect;
						float aspectRatio = rect.width / rect.height;
						npcImage.GetComponent<AspectRatioFitter>().aspectRatio = aspectRatio;
						npcImage.gameObject.SetActive(value: true);
					});
				}
				component.color = new UnityEngine.Color(0f, 0f, 0f, 1f);
			}
			else
			{
				transform.name = ((touchData3.id != 0) ? touchData3.id.ToString() : touchData3.npcGuId);
				string avatarData = touchData3.avatarData;
				if ((bool)transform2 && !string.IsNullOrEmpty(avatarData))
				{
					SetRoleAvatar component3 = transform2.GetComponent<SetRoleAvatar>();
					bool flag3 = StringTool.IsContainsShiTi(touchData3.name);
					if (avatarData != component3.GetAvatarData())
					{
						component3.SetData(avatarData, RoleAvatarShowStrle.HeadFrame_2, flag3 ? touchData3.roleType : (-1));
					}
					transform.Find("avatarTip").GetComponent<Text>().text = avatarData;
					transform2.gameObject.SetActive(value: true);
				}
				npcImage.gameObject.SetActive(value: false);
			}
			touchData3.UpdateUI_Name();
			bool flag4 = hashSetTouchData != null && hashSetTouchData.Contains(touchData3);
			if (!flag4)
			{
				TouchData touchDataById3 = Singleton<GDataManager>.Instance.GetTouchDataById(touchData3.id);
				if (touchDataById3 != null)
				{
					flag4 = hashSetTouchData != null && hashSetTouchData.Contains(touchDataById3);
				}
			}
			GameObject objTip = transform.Find("Tip").gameObject;
			objTip.SetActive(flag4);
			if (tipsShowUpdata == null)
			{
				tipsShowUpdata = new Dictionary<long, GameObject>();
			}
			tipsShowUpdata[touchData3.id] = objTip;
			objTip = transform.Find("TipMain").gameObject;
			flag4 = hashSetTouchDataMain != null && hashSetTouchDataMain.Contains(touchData3);
			if (!flag4)
			{
				TouchData touchDataById4 = Singleton<GDataManager>.Instance.GetTouchDataById(touchData3.id);
				if (touchDataById4 != null)
				{
					flag4 = hashSetTouchDataMain != null && hashSetTouchDataMain.Contains(touchDataById4);
				}
			}
			objTip.SetActive(flag4);
			Button button = transform.GetComponent<Button>();
			Button.ButtonClickedEvent onClick = button.onClick;
			onClick.RemoveAllListeners();
			transform.name = touchData3.name;
			if (touchData3.id != 0)
			{
				onClick.AddListener(delegate
				{
					OnClickTouch(touchData3, button, objTip);
				});
			}
			else
			{
				onClick.AddListener(delegate
				{
					OnClickNpcEntity(touchData3.npcGuId);
				});
			}
			TouchData item = touchData3.Copy();
			talkTouchDatas_allPools.Add(item);
		}
		talkTouchDatas_old = list.Copy();
	}

	public void OnClickNpcEntity(string npcGuId)
	{
		if (MapManager.Instance.IsShowFlyChoose || MapManager.Instance.IsFlying || GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty || GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask)
		{
			return;
		}
		EscortCartEntity cartEntity = GamePlaySingleton<EscortAgencyManager>.Instance.GetCartEntity(npcGuId);
		if (cartEntity != null)
		{
			cartEntity.ShowTalk();
			return;
		}
		NpcEntity npcEntityByGuid = Singleton<NpcManager>.Instance.GetNpcEntityByGuid(npcGuId);
		if (npcEntityByGuid == null)
		{
			Debug.LogError("OnClickNpcEntity error");
			return;
		}
		NPCData nPCData = npcEntityByGuid.npcData;
		if (nPCData != null && (NpcDeathPenaltyExecutor.ExecutionInfo == null || NpcDeathPenaltyExecutor.ExecutionInfo.npcId != nPCData.id))
		{
			GoWorldTime(isGo: false);
			GoOpenWorldTalk(nPCData, npcEntityByGuid);
		}
	}

	public void OnClickTouch(TouchData touchData, Button button = null, GameObject objTip = null)
	{
		if (MapManager.Instance.IsShowFlyChoose || MapManager.Instance.IsFlying || GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty || GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask || (m_npcTalk != null && m_npcTalk.CheckHandleTouchTalk(touchData)))
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.betShopNpcList == null)
		{
			playerData.betShopNpcList = new Dictionary<long, NPCData>();
		}
		if (playerData.betShopNpcList.ContainsKey(touchData.id))
		{
			m_npcTalk.SetUiData(playerData.betShopNpcList[touchData.id], Singleton<NpcManager>.Instance.GetNpcEntity(playerData.betShopNpcList[touchData.id]));
			return;
		}
		if (touchData == null)
		{
			Debug.LogError("OnClickTouch error");
			return;
		}
		NpcEntity npcEntityByGuid = Singleton<NpcManager>.Instance.GetNpcEntityByGuid(touchData.npcGuId);
		if ((bool)npcEntityByGuid && npcEntityByGuid.GetData().jqNpc && npcEntityByGuid.IsMoving())
		{
			return;
		}
		if (npcEntityByGuid != null && npcEntityByGuid.npcData.isGymsGuarder)
		{
			OnClickNpcEntity(touchData.npcGuId);
			return;
		}
		PlayerData playerData2 = Singleton<GDataManager>.Instance.playerData;
		if ((playerData2.m_npcGoOpenWorldList != null && touchData != null && playerData2.m_npcGoOpenWorldList.Contains(touchData.id)) || (npcEntityByGuid != null && npcEntityByGuid.npcData.IsPartner()))
		{
			if (NpcDeathPenaltyExecutor.ExecutionInfo == null || NpcDeathPenaltyExecutor.ExecutionInfo.npcId != npcEntityByGuid.npcData.id)
			{
				GoToOpenWorldTalk(touchData);
			}
			return;
		}
		int id = touchData.id;
		_ = touchData.imageTile;
		int addTouchDataType = touchData.addTouchDataType;
		string specialCs = touchData.specialCs;
		touchData = Singleton<GDataManager>.Instance.GetTouchDataById(touchData.id);
		if (addTouchDataType > 0)
		{
			switch (addTouchDataType)
			{
			case 3:
			{
				ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.RandomBox);
				scriptTalkData.randomBoxTalkData = new RandomBoxTalkData(specialCs);
				ScriptTalkData scriptTalkData2 = scriptTalkData;
				m_npcTalk.SetUiData(null, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData2);
				break;
			}
			case 13:
				m_npcTalk.Gang_StationTouch(int.Parse(specialCs));
				break;
			case 14:
				m_npcTalk.Gang_MineTouch(int.Parse(specialCs));
				break;
			case 4:
				m_npcTalk.InitHouse(int.Parse(specialCs));
				break;
			case 5:
				m_npcTalk.InitBackRoom(int.Parse(specialCs));
				break;
			case 6:
			{
				List<int> list = specialCs.ToIntList();
				int houseId = list[0];
				m_npcTalk.InitHouseBox(houseId);
				break;
			}
			case 7:
			{
				int mapDungeonEntryId = int.Parse(specialCs);
				UIManager.Instance.OpenUI("UIMapDungeonEntry").GetComponent<UIMapDungeonEntry>().RefreshView(mapDungeonEntryId);
				break;
			}
			case 8:
			{
				int id2 = int.Parse(specialCs);
				ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.PracticeRoom);
				scriptTalkData.practiceRoomTalkData = new PracticeRoomTalkData(id2);
				ScriptTalkData scriptTalkData2 = scriptTalkData;
				m_npcTalk.SetUiData(null, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData2);
				break;
			}
			case 9:
			{
				int agencyId = int.Parse(specialCs);
				ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.EscortCart);
				scriptTalkData.escortCartTalkData = new EscortCartTalkData(EscortCartTalkData.Type.GetEscortTask, null, agencyId);
				ScriptTalkData scriptTalkData2 = scriptTalkData;
				m_npcTalk.SetUiData(null, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData2);
				break;
			}
			case 10:
			{
				List<int> list = specialCs.ToIntList();
				ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.Prison);
				scriptTalkData.prisonTalkData = new PrisonTalkData((PrisonTalkData.Type)list[0], list[1]);
				ScriptTalkData scriptTalkData2 = scriptTalkData;
				if (scriptTalkData2.prisonTalkData.type == PrisonTalkData.Type.Box)
				{
					Singleton<GDataManager>.Instance.playerData.depotId = scriptTalkData2.prisonTalkData.id;
					m_npcTalk.StorageBox();
				}
				else
				{
					m_npcTalk.SetUiData(null, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData2);
				}
				break;
			}
			case 11:
				m_npcTalk.InitBrothelRoom(specialCs);
				break;
			case 12:
				DeBugHelper.LogError("这里是赌坊的特殊交互物" + specialCs);
				break;
			case 1:
			case 2:
				break;
			}
			return;
		}
		if (touchData == null)
		{
			npcEntityByGuid = Singleton<NpcManager>.Instance.GetNpcEntity(id, "jq_");
			if (npcEntityByGuid != null && npcEntityByGuid.npcData.isModNpc)
			{
				EventSystem.Fire(EventName.MTask_OnTouchNpc, npcEntityByGuid.npcData);
				if (!npcEntityByGuid.npcData.isTriggerMTask)
				{
					m_npcTalk.SetUiData(npcEntityByGuid.npcData, npcEntityByGuid);
				}
				npcEntityByGuid.npcData.isTriggerMTask = false;
			}
			npcEntityByGuid = Singleton<NpcManager>.Instance.GetNpcEntity(id, "yw_");
			if (Singleton<GDataManager>.Instance.m_refreshData.ContainsKey(id) && npcEntityByGuid != null)
			{
				GoWorldTime(isGo: false);
				if (playerData2.mapBossDataList != null && playerData2.mapBossDataList.ContainsKey(id))
				{
					m_npcTalk.SetUiData(playerData2.mapBossDataList[id], npcEntityByGuid, isYeWaiBoss: true);
				}
				else
				{
					m_npcTalk.SetUiData(null, npcEntityByGuid, isYeWaiBoss: true, captors: false, id);
				}
			}
			int id3 = id;
			npcEntityByGuid = Singleton<NpcManager>.Instance.GetNpcEntity(id3, "gyms_");
			if (npcEntityByGuid != null)
			{
				NPCData myData = npcEntityByGuid.GetData().MyData;
				if (GamePlaySingleton<GymsManager>.Instance.CanNpcDataOnGymsTouch(myData))
				{
					m_npcTalk.SetUiData(myData, npcEntityByGuid);
				}
			}
			npcEntityByGuid = Singleton<NpcManager>.Instance.GetNpcEntity(id, "Srcout_");
			if (npcEntityByGuid != null)
			{
				m_npcTalk.SetUiData(npcEntityByGuid.npcData, npcEntityByGuid);
			}
			return;
		}
		if (button != null)
		{
			UIManager.Instance.EnableButtonFalse(button);
		}
		if (GameManager.Instance != null && GameManager.Instance.IsOnTalk)
		{
			return;
		}
		if (objTip != null)
		{
			objTip.SetActive(value: false);
		}
		if (MapManager.Instance != null && MapManager.Instance.curretMapView != null)
		{
			MapManager.Instance.curretMapView.HideTouchObjTip(touchData.id);
		}
		if (DoMainTaskTalkTrigger(touchData.id) || (DoOtherTaskTalkTrigger(touchData.id) && (objPanelText[0].activeSelf || objPanelText[1].activeSelf)))
		{
			return;
		}
		searchTouchData = touchData;
		ShowTouchTalk(touchData);
		switch (touchData.GetTouchType())
		{
		case GProject.Data.TouchType.Tile:
			ShowSearch();
			return;
		case GProject.Data.TouchType.采集点:
			ShowCollect();
			return;
		}
		BoxData boxDataById = Singleton<GDataManager>.Instance.GetBoxDataById(touchData.id);
		if (boxDataById != null)
		{
			ShowBox(boxDataById);
		}
	}

	public void OnCheckMapTouchOrNpc(TouchData touchData)
	{
		if (MTaskManager.blockNormalNpcClick)
		{
			MTaskManager.blockNormalNpcClick = false;
		}
		else if (touchData != null)
		{
			if (touchData.id != 0)
			{
				OnClickTouch(touchData);
			}
			else
			{
				OnClickNpcEntity(touchData.npcGuId);
			}
		}
	}

	public List<TouchData> GetCurrShowTouchList()
	{
		return currShowTouchList;
	}

	private void GoToOpenWorldTalk(TouchData touchData)
	{
		NpcEntity npcEntity = null;
		string[] tagList = Singleton<NpcManager>.Instance.tagList;
		foreach (string text in tagList)
		{
			npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(touchData.id, text);
			if (npcEntity != null)
			{
				break;
			}
		}
		if (npcEntity == null)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_deathNpcTouchId == null)
		{
			playerData.m_deathNpcTouchId = new List<long>();
		}
		if (playerData.m_touch.ContainsKey(touchData.id) && !playerData.m_deathNpcTouchId.Contains(touchData.id) && !StringTool.IsContainsShiTi(touchData.name))
		{
			NPCData nPCData = playerData.m_touch[touchData.id];
			if (nPCData != null)
			{
				GoWorldTime(isGo: false);
				EndTalk();
				GoOpenWorldTalk(nPCData, npcEntity);
				objPanelText[0].SetActive(value: false);
				objPanelText[1].SetActive(value: false);
			}
		}
	}

	public void GoOpenWorldTalk(NPCData data, NpcEntity npcEntity, bool isYeWaiBoss = false, int boosId = 0)
	{
		if (!IsInPlot() && data != null && npcEntity != null)
		{
			if (StringTool.IsContainsShiTi(data.name) || data.alive > 1)
			{
				m_npcCorseTalk.SetUiData(data, npcEntity);
			}
			else
			{
				m_npcTalk.SetUiData(data, npcEntity, isYeWaiBoss, captors: false, boosId);
			}
		}
	}

	public void ShowPartnerTalk(NPCData data)
	{
		if (!IsInPlot() && data != null && data.AgeState != NpcAgeState.Baby && data.IsAlive())
		{
			m_npcTalk.SetUiData(data, data.entity);
			m_npcTalk.SetOnTopLayer(onTop: true);
		}
	}

	public bool IsShowPartnerTalk()
	{
		return m_npcTalk.showOnTop;
	}

	public void DoAction(string action, Action callback)
	{
		string[] array = action.Split(':');
		if (array.Length == 0)
		{
			return;
		}
		switch ((GProject.Data.TalkActionType)array[0].ToInt())
		{
		case GProject.Data.TalkActionType.改变主角位置:
		{
			HideTalkUI();
			List<int> list29 = array[1].ToIntList();
			if (list29.Count > 2)
			{
				GameManager.Instance.GoToMapPos(list29[0], list29[1], list29[2], callback, showLoadingView: true);
			}
			else
			{
				this.DelayDoSomething(0f, callback);
			}
			break;
		}
		case GProject.Data.TalkActionType.改变NPC位置:
		{
			List<int> list25 = array[1].ToIntList();
			int count = list25.Count;
			if (count > 3)
			{
				ChangeNPCPosTimeType changeNPCPosTimeType = ChangeNPCPosTimeType.立刻生效;
				if (count > 4)
				{
					changeNPCPosTimeType = (ChangeNPCPosTimeType)list25[4];
				}
				switch (changeNPCPosTimeType)
				{
				case ChangeNPCPosTimeType.立刻生效:
					UpdateTouchPos(list25, isStopMpve: true);
					this.DelayDoSomething(0.1f, callback);
					break;
				case ChangeNPCPosTimeType.游戏时间:
					if (count > 8)
					{
						long gameTimeStampByAddTime2 = WorldTime.GetGameTimeStampByAddTime(list25[5], list25[6], list25[7], list25[8]);
						for (int num19 = count - 1; num19 >= 5; num19--)
						{
							list25.RemoveAt(num19);
						}
						this.playerData.DelayTimeChangeTouchPos(list25[0], gameTimeStampByAddTime2, list25);
					}
					this.DelayDoSomething(0.03f, callback);
					break;
				default:
					this.DelayDoSomething(0.03f, callback);
					break;
				}
			}
			_ = Singleton<GDataManager>.Instance.playerData;
			break;
		}
		case GProject.Data.TalkActionType.变更任务值:
			if (array.Length > 1)
			{
				string[] array7 = array[1].ToStringArray();
				long num23 = array7[0].ToLong();
				int num24 = array7[1].ToInt();
				int taskJump = 0;
				if (array7.Length >= 3)
				{
					taskJump = array7[2].ToInt();
				}
				MyTaskData doingTaskOrFinisthTask = this.playerData.GetDoingTaskOrFinisthTask(num23);
				if (doingTaskOrFinisthTask != null)
				{
					if (num23 == 190001038 && num24 >= 7)
					{
						EventSystem.Fire(EventName.OnChengJiu, ChengJiuType.ChengJiu_20);
					}
					doingTaskOrFinisthTask.taskValue = num24;
					doingTaskOrFinisthTask.taskJump = taskJump;
					if (num24 >= 900 && num24 < 1000)
					{
						doingTaskOrFinisthTask.finish = true;
						doingTaskOrFinisthTask.taskJump = 0;
						GamePlaySingleton<TaskManager>.Instance.AddDidTask(doingTaskOrFinisthTask);
					}
					else
					{
						if (!Singleton<PlayerDataManager>.Instance.ZhuiZhongTaskIsFull())
						{
							List<MyTaskData> listTraceTask = Singleton<GDataManager>.Instance.playerData.listTraceTask;
							bool flag2 = true;
							foreach (MyTaskData item in listTraceTask)
							{
								if (item.taskId == num23)
								{
									flag2 = false;
									break;
								}
							}
							if (flag2)
							{
								listTraceTask.Add(doingTaskOrFinisthTask);
								(int, int, int) taskProcessMapId = Singleton<PlayerDataManager>.Instance.GetTaskProcessMapId(num23);
								Singleton<PlayerDataManager>.Instance.SetZhuiZhongTaskPos(num23, taskProcessMapId.Item1, taskProcessMapId.Item2, taskProcessMapId.Item3);
								EventSystem.Fire(EventName.TraceTask);
							}
						}
						EventSystem.Fire(EventName.TaskProcessUpdate, doingTaskOrFinisthTask.taskId, doingTaskOrFinisthTask.taskValue);
					}
				}
				else
				{
					MyTaskData mainTask = Singleton<GDataManager>.Instance.playerData.mainTask;
					if (mainTask != null && mainTask.taskId == num23)
					{
						mainTask.taskValue = num24;
						mainTask.taskJump = taskJump;
						if (num24 >= 900 && num24 < 1000)
						{
							mainTask.taskJump = 0;
							mainTask.finish = true;
						}
						else
						{
							EventSystem.Fire(EventName.TaskProcessUpdate, mainTask.taskId, mainTask.taskValue);
						}
					}
				}
				InitTaskTip();
				ShowTouchs();
			}
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.调用二级界面:
		{
			List<int> list16 = array[1].ToIntList();
			if (list16.Count >= 2)
			{
				GProject.Data.TalkChildPanel talkChildPanel = (GProject.Data.TalkChildPanel)list16[0];
				GProject.Data.TalkChildPanel talkChildPanel2 = (GProject.Data.TalkChildPanel)list16[1];
				switch (talkChildPanel)
				{
				case GProject.Data.TalkChildPanel.商店界面:
					switch (talkChildPanel2)
					{
					case GProject.Data.TalkChildPanel.主角厨艺界面:
						UIManager.Instance.OpenUI<UICook>().ShowCookPanel(ECookType.Cook);
						break;
					case GProject.Data.TalkChildPanel.主角锻造界面:
						UIManager.Instance.OpenUI<UICook>().ShowCookPanel(ECookType.Forge);
						break;
					case GProject.Data.TalkChildPanel.主角炼丹界面:
						UIManager.Instance.OpenUI<UICook>().ShowCookPanel(ECookType.LianDan);
						break;
					default:
					{
						TipWinData tipWinData = new TipWinData();
						tipWinData.WinStyle = TipWinStyle.WinStyle_Shop;
						tipWinData.PrefabName = "UIShopShow";
						tipWinData.CansNum = list16[1];
						tipWinData.CansNum_1 = 1f;
						tipWinData.NpcData = m_nPCData;
						if (m_upTouchData != null)
						{
							tipWinData.CansName = m_upTouchData.avatarData;
							tipWinData.CansName_1 = m_upTouchData.name;
						}
						EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
						break;
					}
					case GProject.Data.TalkChildPanel.主角行囊装备界面:
					case GProject.Data.TalkChildPanel.主角行囊药品界面:
					case GProject.Data.TalkChildPanel.主角行囊食物界面:
					case GProject.Data.TalkChildPanel.主角行囊艺能界面:
					case GProject.Data.TalkChildPanel.主角行囊秘籍界面:
					case GProject.Data.TalkChildPanel.主角行囊材料界面:
					case GProject.Data.TalkChildPanel.主角行囊任务界面:
					case GProject.Data.TalkChildPanel.主角行囊其他界面:
						break;
					}
					break;
				case GProject.Data.TalkChildPanel.主角钓鱼界面:
					UIManager.Instance.OpenUI<UIFinshing>().SetUIData(list16[1]);
					break;
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.改变天气:
		{
			GProject.Data.WeatherType weatherType = (GProject.Data.WeatherType)array[1].ToInt();
			MapManager.Instance.SetWeatherType(weatherType, -1L);
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.黑场淡入:
		{
			SetActiveTouchObjs(active: false);
			float time3 = array[1].ToFloat();
			GSceenLightToBack(time3, delegate
			{
				callback?.Invoke();
			});
			break;
		}
		case GProject.Data.TalkActionType.黑场淡出:
		{
			SetActiveTouchObjs(active: true);
			float time = array[1].ToFloat();
			GSceenBackToLight(time, delegate
			{
				callback?.Invoke();
			});
			break;
		}
		case GProject.Data.TalkActionType.睡到天亮:
		{
			HideTalkUI();
			float toTime = 2f;
			SetActiveTouchObjs(active: false);
			int accel = ((WorldTime.GetTime(TimeUnit.S) < 4) ? (4 - WorldTime.GetTime(TimeUnit.S)) : (12 - WorldTime.GetTime(TimeUnit.S) + 4));
			WorldTime.TimeAccel(accel, AccelType.Sleep, isInteger: true, delegate
			{
				callback?.Invoke();
				Singleton<PlayerDataManager>.Instance.AddTiliAtTime(accel);
			});
			SetActiveTouchObjs(active: true);
			LightToHour(toTime, delegate
			{
				ShowTouchs();
			});
			break;
		}
		case GProject.Data.TalkActionType.睡到某时:
			HideTalkUI();
			UIManager.Instance.GetUI<UIWorldTime>().OnMeditation(callback);
			break;
		case GProject.Data.TalkActionType.改变时间:
		{
			List<int> list14 = array[1].ToIntList();
			if (list14.Count >= 2)
			{
				int num3 = list14[0] + 1;
				_ = list14[1];
				int time2 = WorldTime.GetTime(TimeUnit.S);
				int shiCheng = 12;
				if (num3 > time2)
				{
					shiCheng = num3 - time2;
				}
				else if (num3 < time2)
				{
					shiCheng = 12 - time2 + num3;
				}
				WorldTime.BoostEvolve(shiCheng, isInteger: true);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.消耗游戏时间:
		{
			List<int> list24 = array[1].ToIntList();
			if (list24.Count >= 1)
			{
				int shiCheng2 = list24[0] + 1;
				int num16 = list24[0] / 12;
				int num17 = list24[0] % 12;
				string empty = string.Empty;
				if (num16 > 0)
				{
					empty = num16 switch
					{
						1 => Singleton<LanguageManager>.Instance.GetTextByKey("XiaoHaoSCX_3"), 
						2 => Singleton<LanguageManager>.Instance.GetTextByKey("XiaoHaoSCX_4"), 
						_ => Singleton<LanguageManager>.Instance.GetTextByKey("XiaoHaoSCX_1"), 
					};
				}
				else
				{
					num17 = ((num17 == 0) ? 1 : num17);
					string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey($"XiaoHaoSC_{num17}");
					empty = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("XiaoHaoSCX_2"), textByKey);
				}
				SceenBackToLight(empty);
				WorldTime.BoostEvolve(shiCheng2, isInteger: true);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.添加场景buffer:
		{
			List<int> list12 = array[1].ToIntList();
			if (list12.Count >= 2)
			{
				Singleton<PlayerDataManager>.Instance.SetMapBuffer(list12[0].ToString(), list12[1] == 1);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.通用标签:
		{
			List<string> list26 = array[1].ToStringList();
			if (list26.Count >= 2)
			{
				switch ((TaskTongYongBiaoQian)int.Parse(list26[0]))
				{
				case TaskTongYongBiaoQian.自动存档:
					MonoSingleton<ResManager>.Instance.UploadArchive(-1, 1);
					break;
				case TaskTongYongBiaoQian.OpenFunction:
				{
					string[] array6 = list26[1].Split("_");
					if (array6.Length < 2)
					{
						break;
					}
					switch ((TaskOpenGongNeng)int.Parse(array6[0]))
					{
					case TaskOpenGongNeng.FeiGeChuanShu:
						if (list26.Count >= 3)
						{
							PigeonMsgHelper.SendPigeonMsg(int.Parse(array6[1]));
						}
						break;
					default:
						DeBugHelper.Log("没有找到对应的功能id==" + list26[1]);
						break;
					case TaskOpenGongNeng.DuChang:
						break;
					}
					break;
				}
				case TaskTongYongBiaoQian.TaskZhiYing:
				{
					string[] array5 = list26[1].Split("_");
					int num20 = int.Parse(array5[0]);
					int num21 = int.Parse(array5[1]);
					if (array5.Length < 2)
					{
						break;
					}
					PlayerData playerData2 = Singleton<GDataManager>.Instance.playerData;
					if (num21 == 0)
					{
						if (!playerData2.zhiYingTaskNoShow.Contains(num20))
						{
							playerData2.zhiYingTaskNoShow.Add(num20);
						}
					}
					else if (playerData2.zhiYingTaskNoShow.Contains(num20))
					{
						playerData2.zhiYingTaskNoShow.Remove(num20);
					}
					break;
				}
				case TaskTongYongBiaoQian.Finshing:
				{
					int uIData = int.Parse(list26[1]);
					UIManager.Instance.OpenUI<UIFinshing>().SetUIData(uIData);
					break;
				}
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.NPC绑架状态:
		{
			List<int> list9 = array[1].ToIntList();
			if (list9.Count >= 2)
			{
				if (list9[1] == 1)
				{
					Singleton<GDataManager>.Instance.playerData.NPCKidnap(list9[0]);
				}
				else
				{
					Singleton<GDataManager>.Instance.playerData.RemoveNPCKidnap(list9[0]);
				}
				ShowTouchs();
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.NPC死亡状态:
		{
			List<int> list2 = array[1].ToIntList();
			if (list2.Count >= 2)
			{
				if (list2[1] == 1)
				{
					Singleton<GDataManager>.Instance.playerData.NPCDead(list2[0]);
				}
				else
				{
					Singleton<GDataManager>.Instance.playerData.RemoveNPCDead(list2[0]);
				}
				ShowTouchs();
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.开启任务:
		{
			List<long> list23 = array[1].ToLongList();
			if (list23.Count >= 2)
			{
				long taskId2 = list23[1];
				switch ((OpenTaskTimeType)list23[0])
				{
				case OpenTaskTimeType.立刻生效:
					Singleton<GDataManager>.Instance.playerData.OpenTask(taskId2);
					InitTaskTip();
					break;
				case OpenTaskTimeType.游戏时间:
					if (list23.Count >= 6)
					{
						int y = (int)list23[2];
						int m = (int)list23[3];
						int d = (int)list23[4];
						int hour = (int)list23[5];
						long gameTimeStampByAddTime = WorldTime.GetGameTimeStampByAddTime(y, m, d, hour);
						Singleton<GDataManager>.Instance.playerData.OpenTaskByTime(taskId2, gameTimeStampByAddTime);
					}
					break;
				case OpenTaskTimeType.计时时间:
					if (list23.Count >= 5)
					{
						int num13 = (int)list23[2];
						int num14 = (int)list23[3];
						int num15 = (int)list23[4];
						long gameTimeStampByMiao = TimeUtil.GetGameTimeStampByMiao(num13 * 3600 + num14 * 60 + num15);
						Singleton<GDataManager>.Instance.playerData.OpenTaskByTime(taskId2, gameTimeStampByMiao);
					}
					break;
				case OpenTaskTimeType.定点游戏时间类型:
					if (list23.Count >= 6)
					{
						int num9 = (int)list23[4];
						int num10 = (int)list23[5];
						int num11 = (int)TimeUtil.GetGameTimeStampByShiCheng() - 1;
						long num12 = 0L;
						num12 = ((num11 < num10) ? (num9 * 1440 + (num10 - num11) * 120) : ((num9 < 2) ? (1440 - (num11 - num10) * 120) : ((num9 - 1) * 1440 + (1440 - (num11 - num10) * 120))));
						num12 += Singleton<GDataManager>.Instance.playerData.gameTime;
						Singleton<GDataManager>.Instance.playerData.OpenTaskByTime(taskId2, num12);
					}
					break;
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.关闭任务:
		{
			if (Singleton<GDataManager>.Instance.playerData == null)
			{
				break;
			}
			string[] array3 = array[1].ToStringArray();
			if (array3.Length != 0)
			{
				long taskId = array3[0].ToLong();
				bool flag = true;
				if (array3.Length > 1)
				{
					flag = array3[1].ToInt() != 1;
				}
				if (flag)
				{
					Singleton<GDataManager>.Instance.playerData.RemoveTaskOpenOnTime(taskId);
				}
				if (Singleton<GDataManager>.Instance.playerData.CloseTask(taskId))
				{
					InitTaskTip();
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.改变光源状态:
		{
			string[] array2 = array[1].ToStringArray();
			if (array2.Length > 2)
			{
				OpenLightType openLightType = (OpenLightType)array2[0].ToInt();
				int num = array2[1].ToInt();
				string lightName = array2[2];
				switch (openLightType)
				{
				case OpenLightType.打开光源:
					Singleton<GDataManager>.Instance.playerData.OpenMapLight(num, lightName);
					if ((MapManager.Instance?.GetCurrMapId() ?? 0) == num)
					{
						MapManager.Instance.curretMapView.ShowLightByName(show: true, lightName);
					}
					break;
				case OpenLightType.关闭光源:
					Singleton<GDataManager>.Instance.playerData.CloseMapLight(num, lightName);
					if ((MapManager.Instance?.GetCurrMapId() ?? 0) == num)
					{
						MapManager.Instance.curretMapView.ShowLightByName(show: false, lightName);
					}
					break;
				case OpenLightType.不限制光源:
					Singleton<GDataManager>.Instance.playerData.RemoveLightFromContrl(num, lightName);
					break;
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.增减道具:
		{
			List<int> list27 = array[1].ToIntList();
			switch ((AwardType)list27[0])
			{
			case AwardType.铜钱:
				UIManager.Instance.ShowGetItemAddToList(null, "铜钱", list27[2]);
				break;
			case AwardType.银两:
				if (list27[2] < 0 && Singleton<GDataManager>.Instance.playerData.sliver + list27[2] < 0)
				{
					UIManager.Instance.ShowGetItemAddToList(null, "银两不足", list27[2]);
					return;
				}
				Singleton<GDataManager>.Instance.playerData.sliver += list27[2];
				if (list27[2] < 0)
				{
					if (Singleton<GDataManager>.Instance.playerData.sliver < 0)
					{
						Singleton<GDataManager>.Instance.playerData.sliver = 0L;
					}
					UIManager.Instance.ShowGetItemAddToList("item/silver", $"<color=yellow>银两</color> {list27[2]}文", 0L);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList("item/silver", $"<color=yellow>银两</color> +{list27[2]}文", 0L);
				}
				break;
			case AwardType.传授武学:
			{
				WuxueData wuxueData = Singleton<GDataManager>.Instance.GetWuxueData(list27[2]);
				if (wuxueData != null)
				{
					Singleton<GDataManager>.Instance.playerData.StudyWuXue(wuxueData.id);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, $"不存的武学:{list27[2]}", 0L);
				}
				break;
			}
			case AwardType.元宝:
				if (list27[2] < 0 && Singleton<GDataManager>.Instance.playerData.gold + list27[2] < 0)
				{
					UIManager.Instance.ShowGetItemAddToList(null, "元宝不足", list27[2]);
					return;
				}
				UIManager.Instance.ShowGetItemAddToList(null, "元宝", list27[2]);
				Singleton<GDataManager>.Instance.playerData.gold += list27[2];
				if (list27[2] < 0 && Singleton<GDataManager>.Instance.playerData.gold < 0)
				{
					Singleton<GDataManager>.Instance.playerData.gold = 0;
				}
				break;
			case AwardType.经验:
			{
				PartnerAttribute partnerAttribute = Singleton<GDataManager>.Instance.playerData.GetPartnerAttribute(Singleton<GDataManager>.Instance.playerData.GetPartners()[0].id);
				partnerAttribute.EXP += list27[2];
				UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>经验值</color>", list27[2]);
				this.playerData.GetPartners();
				LevelUPData levelUPDataById = Singleton<GDataManager>.Instance.GetLevelUPDataById(partnerAttribute.level);
				if (levelUPDataById.EXP <= partnerAttribute.EXP)
				{
					partnerAttribute.LevelUp(0);
				}
				break;
			}
			case AwardType.道具:
				if (list27[2] < 0)
				{
					int num22 = 0;
					GItemData gItemDataById2 = Singleton<GDataManager>.Instance.GetGItemDataById(list27[1]);
					if (gItemDataById2 != null)
					{
						foreach (MyItemData listMyItemDatum in Singleton<GDataManager>.Instance.playerData.GetListMyItemData())
						{
							if (listMyItemDatum.itemId == gItemDataById2.id)
							{
								num22 += listMyItemDatum.count;
							}
						}
						if (num22 < Math.Abs(list27[2]))
						{
							UIManager.Instance.ShowGetItemAddToList(null, $"{gItemDataById2.道具名}不足{list27[2]}", list27[2]);
							return;
						}
					}
					else
					{
						GEquipData gEquipData2 = Singleton<GDataManager>.Instance.GetGEquipData(list27[1]);
						if (gEquipData2 != null)
						{
							List<MyEuipData> listMyEuipData = this.playerData.GetListMyEuipData();
							if (listMyEuipData == null)
							{
								return;
							}
							foreach (MyEuipData item2 in listMyEuipData)
							{
								if (item2.quipId == gEquipData2.id && item2.wearId == 0)
								{
									num22++;
								}
							}
							if (num22 + list27[2] < 0)
							{
								UIManager.Instance.ShowGetItemAddToList(null, $"{gEquipData2.道具名}不足{list27[2]}", 0L);
							}
							return;
						}
					}
				}
				if (list27.Count > 3)
				{
					if (list27[3] > 0)
					{
						Singleton<GDataManager>.Instance.playerData.AddItem(list27[1], list27[2], 0, showTip: true, null, null, list27[3]);
					}
					else
					{
						Singleton<GDataManager>.Instance.playerData.AddItem(list27[1], list27[2]);
					}
				}
				else
				{
					Singleton<GDataManager>.Instance.playerData.AddItem(list27[1], list27[2]);
				}
				break;
			case AwardType.好感度:
				if (this.playerData != null && this.playerData.m_touch != null && this.playerData.m_touch.ContainsKey(list27[1]))
				{
					NPCData nPCData2 = this.playerData.m_touch[list27[1]];
					nPCData2.love += list27[2];
					if (nPCData2.love > 100)
					{
						nPCData2.love = 100;
					}
					if (nPCData2.love < -100)
					{
						nPCData2.love = -100;
					}
					UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>" + nPCData2.name + "</color>对你的<color=yellow>好感度</color>", list27[2]);
				}
				break;
			case AwardType.善值:
				if (this.playerData != null)
				{
					this.playerData.friendsSan += list27[2];
				}
				break;
			case AwardType.恶值:
				if (this.playerData != null)
				{
					this.playerData.friendsEr += list27[2];
				}
				break;
			}
			this.DelayDoSomething(0.03f, callback);
			break;
		}
		case GProject.Data.TalkActionType.奖励组:
		{
			int num4 = array[1].ToInt();
			UIAwardData uIAwardDataById = Singleton<GDataManager>.Instance.GetUIAwardDataById(num4);
			if (uIAwardDataById != null)
			{
				if (!string.IsNullOrEmpty(uIAwardDataById.奖励分层) && uIAwardDataById.奖励分层 != "0")
				{
					List<string> list18 = new List<string>();
					list18 = list18.GetNumList(uIAwardDataById.奖励分层, ';');
					for (int num5 = 0; num5 < list18.Count; num5++)
					{
						string text = list18[num5];
						if (string.IsNullOrEmpty(text))
						{
							continue;
						}
						if (text == "随机武器")
						{
							PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
							MyEuipData myEuipData2 = playerData.myEuipList[2];
							int num6 = 1;
							if (myEuipData2 != null)
							{
								num6 = myEuipData2.itemConf.GetWeaponId();
							}
							List<int> list19 = new List<int>();
							foreach (KeyValuePair<int, GEquipData> dicGEquipDatum in Singleton<GDataManager>.Instance.dicGEquipData)
							{
								GEquipData value = dicGEquipDatum.Value;
								if (value.GetWeaponId() == num6 && value.等级限制 == playerData.attribute && value.开放世界开放 == 1)
								{
									list19.Add(value.id);
								}
							}
							if (list19.Count > 0)
							{
								int index2 = UnityEngine.Random.Range(0, list19.Count);
								int quipId = list19[index2];
								MyEuipData myEuipData3 = new MyEuipData();
								myEuipData3.quipId = quipId;
								myEuipData3.guid = MyEuipData.GetNewGuid();
								MyEuipData euipDAttributeBaseData2 = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(myEuipData3, playerData.attribute);
								myEuipData3.quality = euipDAttributeBaseData2.quality;
								myEuipData3.addAtributeZhu = euipDAttributeBaseData2.addAtributeZhu;
								myEuipData3.addAtributeFu = euipDAttributeBaseData2.addAtributeFu;
								myEuipData3.addAtributeFuShow = euipDAttributeBaseData2.addAtributeFuShow;
								myEuipData3.zhuShuXingType = euipDAttributeBaseData2.zhuShuXingType;
								Singleton<NpcManager>.Instance.AddEuipItemByNpc(new List<MyEuipData> { myEuipData3 }, null, null, showTip: true);
								GamePlaySingleton<BattleDungeonManager>.Instance.LogMonitorReward(myEuipData3.GetConfId(), myEuipData3.GetConfName(), 1, BattleRewardSource.Task, $"任务奖励组{num4}");
							}
							continue;
						}
						List<int> list20 = new List<int>();
						list20 = list20.GetNumList(text, '+');
						if (list20.Count < 2)
						{
							continue;
						}
						int num7 = list20[0];
						int num8 = list20[1];
						this.playerData.AddItem(num7, num8);
						string itemName = "未知";
						GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(num7);
						if (gItemDataById != null)
						{
							itemName = gItemDataById.道具名;
						}
						else
						{
							GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(num7);
							if (gEquipData != null)
							{
								itemName = gEquipData.道具名;
							}
						}
						GamePlaySingleton<BattleDungeonManager>.Instance.LogMonitorReward(num7, itemName, num8, BattleRewardSource.Task, $"任务奖励组{num4}");
					}
				}
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"找不到的奖励组Id：{array[1].ToInt()}", 0L);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.引导:
		{
			int id = array[1].ToInt();
			if (Singleton<GDataManager>.Instance.GetGuideDataById(id) != null)
			{
				if (MapManager.Instance != null && MapManager.Instance.Player != null)
				{
					MapManager.Instance.Player.StopMove();
				}
				GamePlaySingleton<GuideManager>.Instance.IsOnGuide = true;
				this.DelayDoSomething(0.5f, delegate
				{
					if (!GameManager.Instance.IsOnTalk)
					{
						GamePlaySingleton<GuideManager>.Instance.StartGuide(id);
					}
					else
					{
						UIManager.Instance.ShowGetItemAddToList(null, $"引导:{id} 但任务对话没结束", 0L);
						UIManager.Instance.ShowGetItemAddToList(null, $"引导:{id} 但任务对话没结束", 0L);
					}
				});
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"找不到的引导Id：{id}", 0L);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.伙伴加入:
		{
			int key = array[1].ToInt();
			if (this.playerData.m_touch != null && this.playerData.m_touch.ContainsKey(key))
			{
				Singleton<PlayerDataManager>.Instance.PlayerTeamChange(0, inTeam: true, this.playerData.m_touch[key], null, isJqInTeam: true);
			}
			this.DelayDoSomething(0.2f, callback);
			break;
		}
		case GProject.Data.TalkActionType.伙伴离队:
		{
			int key4 = array[1].ToInt();
			if (this.playerData.m_touch != null && this.playerData.m_touch.ContainsKey(key4))
			{
				Singleton<PlayerDataManager>.Instance.PlayerTeamChange(0, inTeam: false, this.playerData.m_touch[key4], null, isJqInTeam: true);
			}
			this.DelayDoSomething(0.2f, callback);
			break;
		}
		case GProject.Data.TalkActionType.获得秘术:
		{
			int num18 = array[1].ToInt();
			SorceryData sorceryDataById = Singleton<GDataManager>.Instance.GetSorceryDataById(num18);
			if (sorceryDataById == null)
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"找不到秘术 id:{num18}", 0L);
			}
			else
			{
				this.playerData.AddSorcery(num18);
				UIManager.Instance.ShowGetItemAddToList(sorceryDataById.icon, "获得秘术 <color=yellow>" + sorceryDataById.name + "</color>", 0L);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.地图卡点:
		{
			string[] array4 = array[1].ToStringArray();
			if (array4.Length > 4)
			{
				LimitMapPos limitMapPos = new LimitMapPos();
				limitMapPos.map = array4[0].ToInt();
				limitMapPos.x = array4[1].ToInt();
				limitMapPos.y = array4[2].ToInt();
				limitMapPos.direction = array4[3].ToInt();
				limitMapPos.tip = array4[4];
				this.playerData.AddLimitMapPos(limitMapPos);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.关闭卡点:
		{
			List<int> list15 = array[1].ToIntList();
			if (list15.Count > 2)
			{
				this.playerData.DeleteLimitMapPos(list15[0], list15[1], list15[2]);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.终止该进程剧情:
			EndTalk();
			break;
		case GProject.Data.TalkActionType.地图禁飞:
		{
			List<int> list7 = array[1].ToIntList();
			if (list7.Count > 2)
			{
				Singleton<PlayerDataManager>.Instance.AddNoFlyMapPos(list7[0], list7[1], list7[2]);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.关闭地图禁飞:
		{
			List<int> list5 = array[1].ToIntList();
			if (list5.Count > 2)
			{
				Singleton<PlayerDataManager>.Instance.DeleteNoFlyMapPos(list5[0], list5[1], list5[2]);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.替换地图建筑:
		{
			string[] array8 = array[1].ToStringArray();
			if (array8.Length > 2)
			{
				Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(array8[0].ToInt(), array8[1], array8[2] == "1");
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.改变门派身份:
		{
			List<int> list21 = array[1].ToIntList();
			if (list21.Count > 1)
			{
				int index3 = list21[0];
				int sectLv = list21[1] + 1;
				PartyData partyDataByIndex2 = Singleton<GDataManager>.Instance.GetPartyDataByIndex(index3);
				if (partyDataByIndex2 != null)
				{
					if (this.playerData.sect != partyDataByIndex2.id)
					{
						if (partyDataByIndex2.id > 1000)
						{
							UIManager.Instance.ShowGetItemAddToList(null, "加入<color=yellow>" + partyDataByIndex2.name + "</color>", 0L);
						}
						else
						{
							UIManager.Instance.ShowGetItemAddToList(null, "已复为江湖散人", 0L);
						}
					}
					if (partyDataByIndex2.id > 1000)
					{
						this.playerData.lastJoinSectTime = this.playerData.gameTime;
					}
					this.playerData.sect = partyDataByIndex2.id;
					this.playerData.sectLv = sectLv;
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.改变NPC的门派身份:
		{
			List<int> list11 = array[1].ToIntList();
			if (list11.Count > 2)
			{
				int index = list11[0];
				int num2 = list11[1] + 1;
				int key2 = list11[2];
				NPCData nPCData = null;
				if (this.playerData.m_touch.ContainsKey(key2))
				{
					nPCData = this.playerData.m_touch[key2];
				}
				if (nPCData != null)
				{
					PartyData partyDataByIndex = Singleton<GDataManager>.Instance.GetPartyDataByIndex(index);
					if (partyDataByIndex != null)
					{
						if (nPCData.sect != partyDataByIndex.id)
						{
							UIManager.Instance.ShowGetItemAddToList(null, $"{nPCData.name}加入<color=yellow>{partyDataByIndex.name}</color>,身份等级:<color=yellow>{num2}级</color>", 0L);
						}
						nPCData.sect = partyDataByIndex.id;
						nPCData.sectLv = num2;
					}
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.游戏结束:
			GameManager.Instance.IsGameOver = true;
			UIManager.Instance.OpenUI<UIPlayerDead>();
			objImageStartAnmationJq.SetActive(value: false);
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.建立交情:
		{
			string[] strArray2 = array[1].ToStringArray();
			CreateFriendship(strArray2, isRemove: false);
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.解除交情:
		{
			string[] strArray = array[1].ToStringArray();
			CreateFriendship(strArray, isRemove: true);
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.NPC跑动位置:
		{
			List<int> list4 = array[1].ToIntList();
			if (list4.Count > 3)
			{
				int npcId2 = list4[0];
				int posX2 = list4[1];
				int posY2 = list4[2];
				bool isUseQingGong2 = list4[3] == 1;
				MoveNpcEntity(npcId2, posX2, posY2, isUseQingGong2);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.NPC走动位置:
		{
			List<int> list = array[1].ToIntList();
			if (list.Count > 3)
			{
				int npcId = list[0];
				int posX = list[1];
				int posY = list[2];
				bool isUseQingGong = list[3] == 1;
				MoveNpcEntity(npcId, posX, posY, isUseQingGong, NpcMoveType.Walk);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.屏幕震动:
		{
			List<int> list28 = array[1].ToIntList();
			if (list28.Count > 1)
			{
				MapManager.Instance.SetShakeCamera(isOpen: true, list28[0], list28[1]);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.停止屏幕震动:
			MapManager.Instance.SetShakeCamera(isOpen: false);
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.屏幕变灰:
			MapManager.Instance.SetHuiCamera(isOpen: true);
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.停止屏幕变灰:
			MapManager.Instance.SetHuiCamera(isOpen: false);
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.使用道具:
			array[1].ToInt();
			_ = 1;
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.修改npc形象:
		{
			List<string> list22 = array[1].ToStringList();
			if (list22.Count > 1)
			{
				int key3 = int.Parse(list22[0]);
				if (StringTool.IsNoNullOrEmptyOrZero(list22[1]) && this.playerData.m_touch.ContainsKey(key3))
				{
					this.playerData.m_touch[key3].avatarName = list22[1];
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.扣除npc行囊道具:
		{
			List<int> list17 = array[1].ToIntList();
			if (list17.Count > 2 && this.playerData.m_touch.ContainsKey(list17[0]))
			{
				this.playerData.m_touch[list17[0]].DecItem(list17[1], list17[2]);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.给npc装上特定品质的装备:
		{
			List<int> list13 = array[1].ToIntList();
			if (list13.Count > 2 && this.playerData.m_touch.ContainsKey(list13[0]))
			{
				MyEuipData myEuipData = new MyEuipData();
				myEuipData.quipId = list13[1];
				MyEuipData euipDAttributeBaseData = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(myEuipData, this.playerData.m_touch[list13[0]].attribute, list13[2]);
				myEuipData.quality = euipDAttributeBaseData.quality;
				myEuipData.guid = MyEuipData.GetNewGuid();
				myEuipData.addAtributeZhu = euipDAttributeBaseData.addAtributeZhu;
				myEuipData.addAtributeFu = euipDAttributeBaseData.addAtributeFu;
				myEuipData.addAtributeFuShow = euipDAttributeBaseData.addAtributeFuShow;
				myEuipData.zhuShuXingType = euipDAttributeBaseData.zhuShuXingType;
				this.playerData.m_touch[list13[0]].UpEquip(myEuipData);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.房屋着火:
		{
			List<int> list10 = array[1].ToIntList();
			if (list10.Count > 0)
			{
				EventSystem.Fire(EventName.OnMapFire, list10[0]);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.延迟获得物品:
			_ = array[1].ToIntList().Count;
			_ = 2;
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.任务显示倒计时:
		{
			List<long> list8 = array[1].ToLongList();
			if (list8.Count >= 2)
			{
				Singleton<GDataManager>.Instance.playerData.taskTimeShowDic[list8[0]] = list8[1];
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.溺沉井底:
			GamePlaySingleton<CaptureManager>.Instance.DoBagAbandon();
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.图片淡入:
		{
			List<string> list6 = array[1].ToStringList();
			if (list6.Count > 1)
			{
				int.TryParse(list6[0], out var result3);
				float.TryParse(list6[1], out var result4);
				SetActiveTouchObjs(active: false);
				GSceenTextureGoIn(result4, result3, delegate
				{
					callback?.Invoke();
				});
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.图片淡出:
		{
			List<string> list3 = array[1].ToStringList();
			if (list3.Count > 1)
			{
				int.TryParse(list3[0], out var result);
				float.TryParse(list3[1], out var result2);
				SetActiveTouchObjs(active: true);
				GSceenTextureGoOut(result2, result, delegate
				{
					callback?.Invoke();
				});
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.禁止快速移动:
			Singleton<GDataManager>.Instance.playerData.noCanKuaiSuChuanSong = 1;
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.开启快速移动:
			Singleton<GDataManager>.Instance.playerData.noCanKuaiSuChuanSong = 0;
			callback?.Invoke();
			break;
		default:
			callback?.Invoke();
			break;
		}
	}

	public void MoveNpcEntity(int npcId, int posX, int posY, bool isUseQingGong, NpcMoveType zouPaoStyle = NpcMoveType.Run)
	{
		NpcEntity npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(npcId, "jq_", isIgnoreRunning: true);
		if (npcEntity == null)
		{
			TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(npcId);
			if (touchDataById == null)
			{
				DeBugHelper.LogError($"npc跑动 npcId错误:{npcId}");
				return;
			}
			Point point = playerData.GetPoint();
			if (playerData.ContainsTouchId(npcId))
			{
				point = new Point(playerData.dicSaveTouchObjPos[npcId].x, playerData.dicSaveTouchObjPos[npcId].y);
			}
			else
			{
				List<TouchShowCondition> listTouchShowCondition = touchDataById.GetListTouchShowCondition();
				if (listTouchShowCondition != null && listTouchShowCondition.Count > 0)
				{
					for (int i = 0; i < listTouchShowCondition.Count; i++)
					{
						if (listTouchShowCondition[i].mapId == MapManager.Instance.GetCurrMapId())
						{
							point = new Point(listTouchShowCondition[i].x, listTouchShowCondition[i].y);
							break;
						}
					}
				}
			}
			npcEntity = Singleton<PlayerDataManager>.Instance.MakeJqNpcByNpcId(touchDataById, point);
			if (npcEntity == null)
			{
				DeBugHelper.LogError($"npc跑动 npcId错误:{npcId}");
				return;
			}
		}
		Point point2 = new Point(posX, posY);
		List<int> myTemp = new List<int>
		{
			npcId,
			MapManager.Instance.GetCurrMapId(),
			posX,
			posY
		};
		npcEntity.MoveTo(MapManager.Instance.GetCurrMapId(), point2, zouPaoStyle, null, delegate
		{
			UpdateTouchPos(myTemp, isStopMpve: true);
		});
	}

	public NPCData GetNPCDataById(int npcId)
	{
		NPCData value = null;
		playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_touch != null)
		{
			playerData.m_touch.TryGetValue(npcId, out value);
		}
		if (value == null)
		{
			value = FunTool.GetNpcData(npcId);
		}
		return value;
	}

	private void CreateFriendship(string[] strArray, bool isRemove)
	{
		if (strArray == null)
		{
			return;
		}
		playerData = Singleton<GDataManager>.Instance.playerData;
		int num = strArray.Length;
		if (num <= 2)
		{
			return;
		}
		EnumFriendshipType enumFriendshipType = (EnumFriendshipType)strArray[0].ToInt();
		string text = strArray[1];
		List<int> list = strArray[2].ToIntList('|');
		int count = list.Count;
		NPCData nPCData = null;
		switch (enumFriendshipType)
		{
		case EnumFriendshipType.玩家与NPC:
		{
			for (int k = 0; k < count; k++)
			{
				NPCData nPCDataById = GetNPCDataById(list[k]);
				if (nPCDataById == null)
				{
					string arg3 = (isRemove ? "移除交情" : "建立交情");
					Debug.LogError($"找不到NPC_ID:{list[k]} {arg3}");
					continue;
				}
				if (isRemove)
				{
					playerData.RemoveJiaoQing(text, list[k]);
				}
				else
				{
					playerData.AddJiaoQing(text, list[k]);
				}
				switch (text)
				{
				case "FuMu":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing("ZiNv", 1);
					}
					else
					{
						nPCDataById.AddJiaoQing("ZiNv", 1);
					}
					break;
				case "TongHuai":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing(text, 1);
					}
					else
					{
						nPCDataById.AddJiaoQing(text, 1);
					}
					break;
				case "YiQin":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing(text, 1);
					}
					else
					{
						nPCDataById.AddJiaoQing(text, 1);
					}
					break;
				case "ZhiJiao":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing(text, 1);
					}
					else
					{
						nPCDataById.AddJiaoQing(text, 1);
					}
					break;
				case "JinLan":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing(text, 1);
					}
					else
					{
						nPCDataById.AddJiaoQing(text, 1);
					}
					break;
				case "JuanLv":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing(text, 1);
					}
					else
					{
						nPCDataById.AddJiaoQing(text, 1);
					}
					break;
				case "PeiOu":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing(text, 1);
					}
					else
					{
						nPCDataById.AddJiaoQing(text, 1);
					}
					break;
				case "ZiNv":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing("FuMu", 1);
					}
					else
					{
						nPCDataById.AddJiaoQing("FuMu", 1);
					}
					break;
				case "ShiFu":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing("TuDi", 1);
					}
					else
					{
						nPCDataById.AddJiaoQing("TuDi", 1);
					}
					break;
				case "TuDi":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing("ShiFu", 1);
					}
					else
					{
						nPCDataById.AddJiaoQing("ShiFu", 1);
					}
					break;
				case "ChouDi":
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing(text, 1);
					}
					else
					{
						nPCDataById.AddJiaoQing(text, 1);
					}
					break;
				default:
					Debug.LogError(text + " 此关系属于新增交情,需要联系程序支持！:" + text);
					break;
				}
			}
			break;
		}
		case EnumFriendshipType.NPC与NPC:
		{
			if (num <= 3)
			{
				break;
			}
			List<int> list2 = strArray[3].ToIntList('|');
			int count2 = list2.Count;
			for (int i = 0; i < count; i++)
			{
				NPCData nPCDataById = GetNPCDataById(list[i]);
				if (nPCDataById == null)
				{
					string arg = (isRemove ? "移除交情" : "建立交情");
					Debug.LogError($"找不到NPC_ID:{list[i]} {arg}");
					continue;
				}
				for (int j = 0; j < count2; j++)
				{
					nPCData = GetNPCDataById(list2[i]);
					if (nPCData == null)
					{
						string arg2 = (isRemove ? "移除交情" : "建立交情");
						Debug.LogError($"找不到NPC_ID:{list2[i]} {arg2}");
						continue;
					}
					if (isRemove)
					{
						nPCDataById.RemoveJiaoQing(text, nPCData.id);
					}
					else
					{
						nPCDataById.AddJiaoQing(text, nPCData.id);
					}
					switch (text)
					{
					case "FuMu":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing("ZiNv", nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing("ZiNv", nPCDataById.id);
						}
						break;
					case "TongHuai":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing(text, nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing(text, nPCDataById.id);
						}
						break;
					case "YiQin":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing(text, nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing(text, nPCDataById.id);
						}
						break;
					case "ZhiJiao":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing(text, nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing(text, nPCDataById.id);
						}
						break;
					case "JinLan":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing(text, nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing(text, nPCDataById.id);
						}
						break;
					case "JuanLv":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing(text, nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing(text, nPCDataById.id);
						}
						break;
					case "PeiOu":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing(text, nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing(text, nPCDataById.id);
						}
						break;
					case "ZiNv":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing("FuMu", nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing("FuMu", nPCDataById.id);
						}
						break;
					case "ShiFu":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing("TuDi", nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing("TuDi", nPCDataById.id);
						}
						break;
					case "TuDi":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing("ShiFu", nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing("ShiFu", nPCDataById.id);
						}
						break;
					case "ChouDi":
						if (isRemove)
						{
							nPCData.RemoveJiaoQing(text, nPCDataById.id);
						}
						else
						{
							nPCData.AddJiaoQing(text, nPCDataById.id);
						}
						break;
					default:
						Debug.LogError(text + " 此关系属于新增交情,需要联系程序支持！:" + text);
						break;
					}
				}
			}
			break;
		}
		}
	}

	private void ShowSearch()
	{
		objs[6].SetActive(value: true);
		Vector3 position = transforms[5].position;
		position.Set(position.x, 0f, position.z);
		transforms[5].position = position;
		transforms[5].SimplePool(1, delegate(Transform item, int index)
		{
			Text component = item.FindChildByName("TextName").GetComponent<Text>();
			component.text = strTips[index];
			component.color = UnityEngine.Color.black;
			Button button = item.GetComponent<Button>();
			button.enabled = true;
			Button.ButtonClickedEvent onClick = button.onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				button.enabled = false;
				if (index == 0)
				{
					HideTalkUI();
					if (DoTaskPlaceOrderTrigger(OptionSearchOrder))
					{
						button.enabled = true;
						return;
					}
					if (searchTouchData != null)
					{
						List<GProject.Data.TalkData> listSearchTalkData = searchTouchData.GetListSearchTalkData();
						if (listSearchTalkData != null && listSearchTalkData.Count > 0)
						{
							ShowTalks(listSearchTalkData[0], 0, null, null, null, listSearchTalkData);
						}
						else
						{
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "none" : "什么也没发现", 0L);
						}
					}
					else
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "none" : "什么也没发现", 0L);
					}
				}
				else if (index == 1)
				{
					EndTalk();
					MapManager.Instance.ShowFlyTileViews();
				}
				else
				{
					EndTalk();
				}
				button.enabled = true;
			});
		});
	}

	private void ShowCollect()
	{
		CollectData collectData = Singleton<GDataManager>.Instance.GetCollectDataById(searchTouchData.id);
		if (collectData == null)
		{
			UIManager.Instance.ShowGetItemAddToList(null, $"找不到配置 资源采集id:{searchTouchData.id}", 0L);
			return;
		}
		MapCollectUpdate mapCollectUpdate = playerData.GetMapCollect(currentMapId, playerData.posX, playerData.posY, collectData.id);
		if (mapCollectUpdate == null)
		{
			mapCollectUpdate = playerData.CreateMapCollect(currentMapId, playerData.posX, playerData.posY, collectData);
		}
		mapCollectUpdate.collectCount = collectData.count;
		objs[6].SetActive(value: true);
		objs[7].SetActive(value: true);
		objs[8].SetActive(value: false);
		texts[4].text = mapCollectUpdate.collectCount.ToString();
		transforms[5].SimplePool(OptionCollects.Count, delegate(Transform item, int idx)
		{
			Text component = item.FindChildByName("TextName").GetComponent<Text>();
			component.text = (WordManager.Singleton.Open ? OptionCollects2[idx] : OptionCollects[idx]);
			component.color = UnityEngine.Color.black;
			Button button = item.GetComponent<Button>();
			button.enabled = true;
			Button.ButtonClickedEvent onClick = button.onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				button.enabled = false;
				if (idx == 0)
				{
					if (!mapCollectUpdate.CanCollect())
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "可采集次数不足", 0L);
						EndTalk();
						button.enabled = true;
						return;
					}
					EndTalk();
					item.gameObject.SetActive(value: false);
					(int itemId, int num) itemAdd = collectData.GetRandomItem();
					SliderType type = collectData.type switch
					{
						"矿石" => SliderType.Ore, 
						"花草" => SliderType.MedicinalMaterials, 
						"碎木" => SliderType.CleftWood, 
						"摘蚕茧" => SliderType.CatchSilkworms, 
						_ => SliderType.Com, 
					};
					Singleton<PlayerDataManager>.Instance.ShowUICollect(type, collectData.time, delegate
					{
						if (itemAdd.itemId > 0)
						{
							for (int i = 0; i < mapCollectUpdate.collectCount; i++)
							{
								playerData.AddItem(itemAdd.itemId, itemAdd.num);
								foreach (Dictionary<int, int> otherItem in Singleton<PlayerDataManager>.Instance.GetOtherItemList(collectData.collect2))
								{
									foreach (KeyValuePair<int, int> item in otherItem)
									{
										playerData.AddItem(item.Key, item.Value);
									}
								}
							}
							mapCollectUpdate.ReduceCollectCount();
							texts[4].text = mapCollectUpdate.collectCount.ToString();
							if (mapCollectUpdate.seconds <= 0)
							{
								mapCollectUpdate.seconds = collectData.timeReset;
							}
						}
						UIManager.Instance.CloseUI("UICollect");
					});
					objs[8].SetActive(value: true);
				}
				else
				{
					EndTalk();
				}
				button.enabled = true;
			});
		});
		buttonPanelHigh = objs[8].GetComponent<Button>();
		buttonPanelHigh.enabled = true;
		buttonPanelHigh.onClick.RemoveAllListeners();
		buttonPanelHigh.onClick.AddListener(delegate
		{
			buttonPanelHigh.enabled = false;
			EndTalk();
			objs[8].SetActive(value: false);
			buttonPanelHigh.enabled = true;
		});
	}

	private void ShowBox(BoxData boxData)
	{
		objs[6].SetActive(value: true);
		transforms[5].SimplePool(2, delegate(Transform item, int index)
		{
			Text component = item.FindChildByName("TextName").GetComponent<Text>();
			component.text = ((index == 0) ? OptionOpen : OptionLevel);
			component.color = UnityEngine.Color.black;
			Button button = item.GetComponent<Button>();
			button.enabled = true;
			Button.ButtonClickedEvent onClick = button.onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				button.enabled = false;
				if (index == 0)
				{
					EndTalk();
					UIBox uIBox = UIManager.Instance.ShowUI<UIBox>();
					if (uIBox != null)
					{
						uIBox.OpenBox(boxData, searchTouchData);
					}
				}
				else
				{
					EndTalk();
				}
				button.enabled = true;
			});
		});
	}

	private void AddTaskProcessTouchToGiveAndAsk(int touchId, TaskProcess taskProcess, GProject.Data.TaskData taskData)
	{
		if (taskProcess == null || taskData == null)
		{
			return;
		}
		TaskProcessTouch taskProcessTouch = null;
		List<TaskProcessTouch> listTouchsMain = taskProcess.GetListTouchsMain();
		if (listTouchsMain != null && listTouchsMain.Count > 0)
		{
			for (int i = 0; i < listTouchsMain.Count; i++)
			{
				taskProcessTouch = listTouchsMain[i];
				if (taskProcessTouch.IsGiveTouchItemTrigger(touchId) && taskProcessTouch.HaveTalks())
				{
					listOpotion.Add((taskProcessTouch, taskProcess, taskData));
				}
				else if (taskProcessTouch.IsAskTouchItemTrigger(touchId) && taskProcessTouch.HaveTalks())
				{
					listOpotion.Add((taskProcessTouch, taskProcess, taskData));
				}
			}
		}
		listTouchsMain = taskProcess.GetListTouchsOther();
		if (listTouchsMain == null || listTouchsMain.Count <= 0)
		{
			return;
		}
		for (int j = 0; j < listTouchsMain.Count; j++)
		{
			taskProcessTouch = listTouchsMain[j];
			if (taskProcessTouch.IsGiveTouchItemTrigger(touchId) && taskProcessTouch.HaveTalks())
			{
				listOpotion.Add((taskProcessTouch, taskProcess, taskData));
			}
			else if (taskProcessTouch.IsAskTouchItemTrigger(touchId) && taskProcessTouch.HaveTalks())
			{
				listOpotion.Add((taskProcessTouch, taskProcess, taskData));
			}
		}
	}

	private bool DoTaskGiveAndAsk(int touchId)
	{
		if (listOpotion == null)
		{
			listOpotion = new List<(TaskProcessTouch, TaskProcess, GProject.Data.TaskData)>(12);
		}
		else
		{
			listOpotion.Clear();
		}
		GProject.Data.TaskData taskData = null;
		TaskProcess taskProcess = null;
		(GProject.Data.TaskData, int) runningMainTask = GamePlaySingleton<TaskManager>.Instance.GetRunningMainTask();
		if (runningMainTask.Item1 != null && runningMainTask.Item1.CanDoThisTask())
		{
			taskData = runningMainTask.Item1;
			taskProcess = runningMainTask.Item1.GetTaskProcessByIndex(runningMainTask.Item2);
			if (taskProcess != null)
			{
				AddTaskProcessTouchToGiveAndAsk(touchId, taskProcess, taskData);
			}
		}
		listTaskTemp.Clear();
		int num = 0;
		List<MyTaskData> listDoTask = playerData.GetListDoTask();
		for (int i = 0; i < listDoTask.Count; i++)
		{
			taskData = Singleton<GDataManager>.Instance.GetTaskDataById(listDoTask[i].taskId);
			if (taskData != null && !taskData.IsMainTask())
			{
				listTaskTemp.Add(taskData);
				taskProcess = taskData.GetTaskProcessByIndex(listDoTask[i].taskValue);
				if (taskProcess != null)
				{
					AddTaskProcessTouchToGiveAndAsk(touchId, taskProcess, taskData);
				}
			}
		}
		num = 0;
		if (listTaskDatasOnMap != null)
		{
			for (int j = 0; j < listTaskDatasOnMap.Count; j++)
			{
				taskData = listTaskDatasOnMap[j];
				if (taskData.libId <= 0 && !listTaskTemp.Contains(taskData) && taskData.CanDoThisTask())
				{
					listTaskTemp.Add(taskData);
					taskProcess = taskData.GetTaskProcessByIndex(num);
					if (taskProcess != null)
					{
						AddTaskProcessTouchToGiveAndAsk(touchId, taskProcess, taskData);
					}
				}
			}
		}
		return listOpotion.Count > 0;
	}

	public void ShowTouchTalk(TouchData touchData)
	{
		if (playerData.IsNPCDead(touchData.id))
		{
			List<GProject.Data.TalkData> listSearchTalkData = touchData.GetListSearchTalkData();
			if (listSearchTalkData != null && listSearchTalkData.Count > 0)
			{
				ShowTalks(listSearchTalkData[0], 0, null, null, null, listSearchTalkData);
			}
			return;
		}
		StartTalk aOpenStartTalk = touchData.GetAOpenStartTalk();
		if (aOpenStartTalk != null)
		{
			List<GProject.Data.TalkData> listTalkData = aOpenStartTalk.GetListTalkData();
			if (listTalkData == null || listTalkData.Count <= 0)
			{
				return;
			}
			currTalkTouchData = touchData;
			ShowTalks(listTalkData[0], 0, null, null, null, listTalkData);
			if (!string.IsNullOrEmpty(listTalkData[0].talk))
			{
				TalkType talkType = listTalkData[0].GetTalkType();
				if (talkType != TalkType.气球提示类 && talkType != TalkType.功能类 && DoTaskGiveAndAsk(touchData.id))
				{
					AddOptionsGiveAndAsk(listTalkData[0]);
				}
			}
		}
		else
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "nothing" : "我没有什么想说的", 0L);
		}
	}

	public void AddOptionsGiveAndAsk(GProject.Data.TalkData talkData)
	{
		if (listOpotion.Count <= 0)
		{
			return;
		}
		int optionCount = 0;
		List<TalkOptionData> listTalkOptionDatasCanEmpty = talkData.GetListTalkOptionDatasCanEmpty();
		if (listTalkOptionDatasCanEmpty != null)
		{
			optionCount = listTalkOptionDatasCanEmpty.Count;
		}
		objs[6].SetActive(value: true);
		transforms[5].SimplePool(optionCount + listOpotion.Count, delegate(Transform item, int index)
		{
			Button button = item.GetComponent<Button>();
			if (index >= optionCount)
			{
				(TaskProcessTouch taskProcessTouch, TaskProcess taskProcess, GProject.Data.TaskData taskData) itemData = listOpotion[index - optionCount];
				Text component = item.FindChildByName("TextName").GetComponent<Text>();
				component.text = itemData.taskProcessTouch.GetTaskOptionLips();
				component.color = UnityEngine.Color.black;
				button = item.GetComponent<Button>();
				button.onClick.RemoveAllListeners();
				button.onClick.AddListener(delegate
				{
					button.enabled = false;
					if (itemData.taskProcessTouch.IsAskTouchItemTrigger())
					{
						List<GProject.Data.TalkData> listTalkData = itemData.taskProcessTouch.GetListTalkData();
						if (listTalkData.Count > 0)
						{
							GProject.Data.TalkData data = listTalkData[0];
							ShowTalks(data, 0, itemData.taskProcessTouch, itemData.taskProcess, itemData.taskData, listTalkData);
						}
					}
					else if (itemData.taskProcessTouch.IsGiveItemTrigger())
					{
						EndTalk();
						UIBag uIBag = UIManager.Instance.ShowUI<UIBag>();
						(int, int, int) giveItem = itemData.taskProcessTouch.GetGiveItem();
						uIBag.SetGiveItem(giveItem.Item2, giveItem.Item3, delegate
						{
							List<GProject.Data.TalkData> listTalkData2 = itemData.taskProcessTouch.GetListTalkData();
							if (listTalkData2.Count > 0)
							{
								GProject.Data.TalkData data2 = listTalkData2[0];
								ShowTalks(data2, 0, itemData.taskProcessTouch, itemData.taskProcess, itemData.taskData, listTalkData2);
							}
						});
					}
					button.enabled = true;
				});
			}
		});
	}

	private bool DoMainTaskTalkTrigger(int touchId)
	{
		(GProject.Data.TaskData, int) runningMainTask = GamePlaySingleton<TaskManager>.Instance.GetRunningMainTask();
		if (runningMainTask.Item1 == null)
		{
			return false;
		}
		if (!runningMainTask.Item1.CanDoThisTask())
		{
			return false;
		}
		TaskProcess taskProcessByIndex = runningMainTask.Item1.GetTaskProcessByIndex(runningMainTask.Item2);
		if (taskProcessByIndex != null)
		{
			if (DoMainTouchTalkTrigger(touchId, runningMainTask.Item1, taskProcessByIndex))
			{
				return true;
			}
			return DoOtherTouchTalkTrigger(touchId, runningMainTask.Item1, taskProcessByIndex);
		}
		return false;
	}

	private bool DoOtherTaskTalkTrigger(int touchId)
	{
		m_nowTouchId = touchId;
		listTaskTemp.Clear();
		int num = 0;
		TaskProcess taskProcess = null;
		List<MyTaskData> listDoTask = playerData.GetListDoTask();
		int num2 = 0;
		for (int i = 0; i < listDoTask.Count; i++)
		{
			GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(listDoTask[i].taskId);
			if (taskDataById != null && taskDataById.taskType != num2)
			{
				listTaskTemp.Add(taskDataById);
				taskProcess = taskDataById.GetTaskProcessByIndex(listDoTask[i].taskValue);
				if (taskProcess != null && DoMainTouchTalkTrigger(touchId, taskDataById, taskProcess))
				{
					return true;
				}
			}
		}
		num = 0;
		if (listTaskDatasOnMap != null)
		{
			for (int j = 0; j < listTaskDatasOnMap.Count; j++)
			{
				GProject.Data.TaskData taskDataById = listTaskDatasOnMap[j];
				if (taskDataById.libId <= 0 && !listTaskTemp.Contains(taskDataById) && taskDataById.CanDoThisTask())
				{
					listTaskTemp.Add(taskDataById);
					taskProcess = taskDataById.GetTaskProcessByIndex(num);
					if (taskProcess != null && DoMainTouchTalkTrigger(touchId, taskDataById, taskProcess))
					{
						GamePlaySingleton<TaskManager>.Instance.AddRunningTask(taskDataById.id);
						InitTaskTip();
						return true;
					}
				}
			}
		}
		listTaskTemp.Clear();
		for (int k = 0; k < listDoTask.Count; k++)
		{
			GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(listDoTask[k].taskId);
			if (taskDataById != null && taskDataById.taskType != num2)
			{
				listTaskTemp.Add(taskDataById);
				taskProcess = taskDataById.GetTaskProcessByIndex(listDoTask[k].taskValue);
				if (taskProcess != null && DoOtherTouchTalkTrigger(touchId, taskDataById, taskProcess))
				{
					return true;
				}
			}
		}
		num = 0;
		if (listTaskDatasOnMap != null)
		{
			for (int l = 0; l < listTaskDatasOnMap.Count; l++)
			{
				GProject.Data.TaskData taskDataById = listTaskDatasOnMap[l];
				if (taskDataById.libId <= 0 && !listTaskTemp.Contains(taskDataById) && taskDataById.CanDoThisTask())
				{
					listTaskTemp.Add(taskDataById);
					taskProcess = taskDataById.GetTaskProcessByIndex(num);
					if (taskProcess != null && DoOtherTouchTalkTrigger(touchId, taskDataById, taskProcess))
					{
						GamePlaySingleton<TaskManager>.Instance.AddRunningTask(taskDataById.id);
						InitTaskTip();
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool DoOtherTaskBattleTrigger(int battleId, bool isWin)
	{
		listTaskTemp.Clear();
		int num = 0;
		TaskProcess taskProcess = null;
		List<MyTaskData> listDoTask = playerData.GetListDoTask();
		int num2 = 0;
		for (int i = 0; i < listDoTask.Count; i++)
		{
			GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(listDoTask[i].taskId);
			if (taskDataById != null && taskDataById.taskType != num2)
			{
				listTaskTemp.Add(taskDataById);
				taskProcess = taskDataById.GetTaskProcessByIndex(listDoTask[i].taskValue);
				if (taskProcess != null && DoMainTouchBattleTrigger(battleId, isWin, taskDataById, taskProcess))
				{
					return true;
				}
			}
		}
		num = 0;
		if (listTaskDatasOnMap != null)
		{
			for (int j = 0; j < listTaskDatasOnMap.Count; j++)
			{
				GProject.Data.TaskData taskDataById = listTaskDatasOnMap[j];
				if (taskDataById.libId <= 0 && !listTaskTemp.Contains(taskDataById) && taskDataById.CanDoThisTask())
				{
					listTaskTemp.Add(taskDataById);
					taskProcess = taskDataById.GetTaskProcessByIndex(num);
					if (taskProcess != null && DoMainTouchBattleTrigger(battleId, isWin, taskDataById, taskProcess))
					{
						GamePlaySingleton<TaskManager>.Instance.AddRunningTask(taskDataById.id);
						InitTaskTip();
						return true;
					}
				}
			}
		}
		listTaskTemp.Clear();
		for (int k = 0; k < listDoTask.Count; k++)
		{
			GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(listDoTask[k].taskId);
			if (taskDataById != null && taskDataById.taskType != num2)
			{
				listTaskTemp.Add(taskDataById);
				taskProcess = taskDataById.GetTaskProcessByIndex(listDoTask[k].taskValue);
				if (taskProcess != null && DoOtherTouchBattleTrigger(battleId, isWin, taskDataById, taskProcess))
				{
					return true;
				}
			}
		}
		num = 0;
		if (listTaskDatasOnMap != null)
		{
			for (int l = 0; l < listTaskDatasOnMap.Count; l++)
			{
				GProject.Data.TaskData taskDataById = listTaskDatasOnMap[l];
				if (taskDataById.libId <= 0 && !listTaskTemp.Contains(taskDataById) && taskDataById.CanDoThisTask())
				{
					listTaskTemp.Add(taskDataById);
					taskProcess = taskDataById.GetTaskProcessByIndex(num);
					if (taskProcess != null && DoOtherTouchBattleTrigger(battleId, isWin, taskDataById, taskProcess))
					{
						GamePlaySingleton<TaskManager>.Instance.AddRunningTask(taskDataById.id);
						InitTaskTip();
						return true;
					}
				}
			}
		}
		return false;
	}

	public (GProject.Data.TalkData, int) GetTalkDataById(long talkId, int index, List<GProject.Data.TalkData> talkDatas)
	{
		if (talkDatas == null || talkDatas.Count == 0)
		{
			return (null, -1);
		}
		GProject.Data.TalkData talkData = null;
		int i;
		for (i = index + 1; i < talkDatas.Count; i++)
		{
			talkData = talkDatas[i];
			if (talkData.id == talkId)
			{
				return (talkData, i);
			}
		}
		i = index + 1;
		for (int j = 0; j < i; j++)
		{
			talkData = talkDatas[j];
			if (talkData.id == talkId)
			{
				return (talkData, i);
			}
		}
		return (null, -1);
	}

	public (GProject.Data.TalkData, int) GetNextTalkData(GProject.Data.TalkData data, int index, List<GProject.Data.TalkData> talkDatas)
	{
		if (talkDatas == null || talkDatas.Count == 0)
		{
			return (null, -1);
		}
		int i = index + 1;
		GProject.Data.TalkData talkData = null;
		for (; i < talkDatas.Count; i++)
		{
			talkData = talkDatas[i];
			if (talkData.IsNextId(data.id) && talkData.CanPreCondition() && talkData.IsMeetAttrConditon())
			{
				return (talkData, i);
			}
		}
		i = index + 1;
		for (int j = 0; j < i; j++)
		{
			talkData = talkDatas[j];
			if (talkData.IsNextId(data.id) && talkData.CanPreCondition() && talkData.IsMeetAttrConditon())
			{
				return (talkData, j);
			}
		}
		return (null, -1);
	}

	private void EndTalk()
	{
		textTalk = null;
		currentTalkData = null;
		currTalkTouchData = null;
		HideTalkUI();
		HidePanelToTextEnd();
		GameManager.Instance.IsOnTalk = false;
		EventSystem.Fire(EventName.OnTalkTouch, arg1: false);
		WorldTime.StartTime();
		m_npcTalk.CheckTalkCache();
		if (uiComboVideo != null)
		{
			uiComboVideo.Clear();
			UIManager.Instance.CloseUI("UIComboVideo");
			uiComboVideo = null;
		}
	}

	private void ShowTalks(GProject.Data.TalkData data, int index, TaskProcessTouch taskProcessTouch, TaskProcess taskProcess, GProject.Data.TaskData taskData, List<GProject.Data.TalkData> listTalkData)
	{
		if (currentTalkData != null && currentTalkData == data)
		{
			return;
		}
		EventSystem.Fire(EventName.OnTalkTouch, arg1: true);
		WorldTime.StopTime();
		currentTalkData = data;
		RemoveTimeEvent(actionTimeEvent);
		objInputPWD.SetActive(value: false);
		objProgressBar.SetActive(value: false);
		objProgressBarLitmitTime.SetActive(value: false);
		ObjFlyTip.SetActive(value: false);
		StopTimeOver();
		if (taskData != null)
		{
			if (playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id))
			{
				EndTalk();
				return;
			}
			if (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id))
			{
				EndTalk();
				return;
			}
			if (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(taskData.id))
			{
				EndTalk();
				return;
			}
			if (playerData.IsTaskClose(taskData.id))
			{
				EndTalk();
				return;
			}
		}
		if (listTalkData == null && taskProcessTouch != null)
		{
			listTalkData = taskProcessTouch.GetListTalkData();
		}
		if (data == null || (listTalkData != null && index >= listTalkData.Count))
		{
			InitTaskTip();
			EndTalk();
			if (taskData != null)
			{
				OnPlayerSetPos(MapManager.Instance.Player.currentPoint);
			}
			return;
		}
		GameManager.Instance.IsOnTalk = true;
		objs[6].SetActive(value: false);
		transforms[5].SetChildActive(active: false);
		bool showProgressBar = false;
		bool isLiminitTime = false;
		float time = 2f;
		bool showInput = false;
		switch (data.GetTalkType())
		{
		case TalkType.进度类:
			showProgressBar = true;
			break;
		case TalkType.限时选项类:
			showProgressBar = true;
			isLiminitTime = true;
			break;
		case TalkType.输入类:
			showInput = true;
			return;
		case TalkType.气球提示类:
			time = 2f;
			float.TryParse(data.config, out time);
			UIManager.Instance.ShowGetItem(null, data.GetTalk(), 0L, null, time, isPlot: true);
			this.DelayDoSomething(time, delegate
			{
				(GProject.Data.TalkData, int) nextTalkData = GetNextTalkData(data, index, listTalkData);
				DoActionGotoNextTalkData(data, nextTalkData.Item1, nextTalkData.Item2, taskProcessTouch, taskProcess, taskData, listTalkData);
			});
			return;
		case TalkType.功能类:
		{
			List<string> listFuncConfig = data.GetListFuncConfig();
			switch ((FunctionType)listFuncConfig[0].ToInt())
			{
			case FunctionType.战斗:
			{
				int battleId = listFuncConfig[1].ToInt();
				long winTalkId = listFuncConfig[3].ToLong();
				long talkId = listFuncConfig[2].ToLong();
				(GProject.Data.TalkData, int) loseData = GetTalkDataById(talkId, index, listTalkData);
				bool loseNeedCallback = false;
				if (loseData.Item1 != null)
				{
					loseNeedCallback = true;
				}
				ActionBattle(battleId, delegate(bool isWin)
				{
					if (!isWin && !Singleton<GDataManager>.Instance.playerData.battleGroupFirstStateDic.Contains(battleId))
					{
						if (battleId == 7)
						{
							List<NPCData> list = Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values.ToList();
							int index2 = UnityEngine.Random.Range(0, list.Count - 1);
							if (!list[index2].IsOnPlayerTeam())
							{
								Singleton<PlayerDataManager>.Instance.PlayerTeamChange(list[index2].id, inTeam: true, list[index2]);
							}
						}
						Singleton<GDataManager>.Instance.playerData.battleGroupFirstStateDic.Add(battleId);
					}
					(GProject.Data.TalkData, int) tuple = (isWin ? GetTalkDataById(winTalkId, index, listTalkData) : loseData);
					DoActionGotoNextTalkData(data, tuple.Item1, tuple.Item2, taskProcessTouch, taskProcess, taskData, listTalkData);
				}, loseNeedCallback);
				return;
			}
			}
			break;
		}
		case TalkType.进度选项:
			showProgressBar = true;
			break;
		case TalkType.任务影响:
		{
			List<string> listTaskConfig = data.GetListTaskConfig();
			if (listTaskConfig.Count > 2)
			{
				long taskId = listTaskConfig[0].ToLong();
				long talkId2 = ((!GamePlaySingleton<TaskManager>.Instance.HasDidTask(taskId)) ? listTaskConfig[2].ToLong() : listTaskConfig[1].ToLong());
				GoNextTalk(talkId2, data, index, taskProcessTouch, taskProcess, taskData, listTalkData);
				return;
			}
			break;
		}
		case TalkType.男女选项:
		{
			List<string> listTaskConfig2 = data.GetListTaskConfig();
			if (listTaskConfig2.Count > 1)
			{
				long talkId3 = ((playerData.sex != 1) ? listTaskConfig2[1].ToLong() : listTaskConfig2[0].ToLong());
				GoNextTalk(talkId3, data, index, taskProcessTouch, taskProcess, taskData, listTalkData);
				return;
			}
			break;
		}
		case TalkType.分支选项:
		{
			string[] array = ((!string.IsNullOrEmpty(data.talk)) ? data.talk.Split(";") : new string[0]);
			tempString = string.Empty;
			if (array.Length >= 5)
			{
				List<(string, string, string)> listAttr = new List<(string, string, string)> { (array[2], array[3], array[4]) };
				tempString = (CommomCondition.IsMeetAttrConditon(listAttr) ? array[0] : array[1]);
				GoNextTalk(tempString.ToLong(), data, index, taskProcessTouch, taskProcess, taskData, listTalkData);
				return;
			}
			break;
		}
		}
		(GProject.Data.TalkData, int) nextData = GetNextTalkData(data, index, listTalkData);
		List<TalkOptionData> listTalkOptionDatasCanEmpty = data.GetListTalkOptionDatasCanEmpty();
		bool hasOption = false;
		isTxtOver = false;
		if (listTalkOptionDatasCanEmpty != null && listTalkOptionDatasCanEmpty.Count != 0)
		{
			ShowOptions(data, index, taskProcessTouch, taskProcess, taskData, listTalkData);
			hasOption = true;
		}
		if (!string.IsNullOrEmpty(currentTalkData.image))
		{
			int id = currentTalkData.image.ToInt();
			TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(id);
			if (touchDataById != null)
			{
				bool onJuqing = false;
				if (taskProcessTouch != null)
				{
					foreach (GProject.Data.TalkData value in taskProcessTouch.GetDicTalkData().Values)
					{
						if (value.image != null && value.image == id.ToString())
						{
							onJuqing = true;
							break;
						}
					}
				}
				CheckUIMainExtraTalkLips(touchDataById.GetNpcData(), onJuqing, hasOption, index, listTalkData, gotoNextTalk);
			}
		}
		if (!string.IsNullOrEmpty(data.talk))
		{
			string image = data.image;
			string text = data.name;
			Button button = null;
			if (string.IsNullOrEmpty(image) || string.IsNullOrEmpty(text))
			{
				button = btnPanelTalk[0];
				textTalk = textTalk1;
				objPanelText[0].SetActive(value: true);
				m_npcTalk?.CloseUI();
				MapManager.Instance.Player.PlayIdle();
				objPanelText[1].SetActive(value: false);
				MapManager.CanPlayerRun = false;
				GoWorldTime(isGo: false);
			}
			else
			{
				objNpcImage.SetActive(value: false);
				int id2 = image.ToInt();
				string text2 = null;
				TouchData touchData = Singleton<GDataManager>.Instance.GetTouchDataById(id2);
				if (touchData != null)
				{
					if (playerData.IsNPCDead(touchData.id))
					{
						if (touchData.npgIdOnDead > 0)
						{
							touchData = Singleton<GDataManager>.Instance.GetTouchDataById(touchData.npgIdOnDead);
							if (touchData != null)
							{
								text = touchData.name;
							}
						}
						if (touchData.npgIdOnDead == 0)
						{
							EndTalk();
							UIManager.Instance.ShowGetItemAddToList(null, "NPC:" + text + "已经死亡,本任务永久关闭!", 0L);
							playerData.CloseTask(taskData.id);
							return;
						}
					}
					else if (playerData.IsNPCKidnap(touchData.id))
					{
						if (touchData.npgIdOnDead > 0)
						{
							touchData = Singleton<GDataManager>.Instance.GetTouchDataById(touchData.npgIdOnDead);
							if (touchData != null)
							{
								text = touchData.name;
							}
						}
						if (touchData.npgIdOnDead == 0)
						{
							EndTalk();
							UIManager.Instance.ShowGetItemAddToList(null, "NPC:" + text + "被绑架，任务暂时关闭!", 0L);
							return;
						}
					}
					if (touchData != null)
					{
						text2 = touchData.avatarData;
						if (talkTouchDatas_old != null && talkTouchDatas_old.Count != 0)
						{
							foreach (NPCData value2 in Singleton<GDataManager>.Instance.playerData.m_touch.Values)
							{
								if (value2.touchId == touchData.id && value2.onceInTeam != 0)
								{
									text2 = value2.avatarName;
									break;
								}
							}
							TouchData touchData2 = talkTouchDatas_old.Find((TouchData d) => d.id == touchData.id);
							if (touchData2 != null)
							{
								text2 = touchData2.avatarData;
							}
							else
							{
								touchData2 = talkTouchDatas_old.Find((TouchData d) => d.name.Equals(touchData.name));
								if (touchData2 != null)
								{
									text2 = touchData2.avatarData;
								}
							}
						}
					}
				}
				if (text2 == null)
				{
					text2 = Singleton<GDataManager>.Instance.playerData.avatarData;
				}
				if (text2 != null && touchData != null && playerData.m_touch != null)
				{
					m_upTouchData = touchData;
					m_setRoleAvatar_npc.SetData(text2, RoleAvatarShowStrle.WholeBody);
					m_name.text = touchData.name;
					m_nPCData = playerData.m_touch[touchData.id];
					if (m_nPCData != null)
					{
						m_love.text = playerData.m_touch[touchData.id].love.ToString();
					}
					else
					{
						Debug.LogError("xxxxxxxxxxxxxxxxx===" + touchData.id);
					}
					m_npcLookBtn.onClick.RemoveAllListeners();
					m_npcLookBtn.onClick.AddListener(delegate
					{
						NPCData nPCData = null;
						List<int> list = playerData.m_touch.Keys.ToList();
						for (int i = 0; i < list.Count; i++)
						{
							if (list[i] == touchData.id)
							{
								nPCData = playerData.m_touch[list[i]];
								break;
							}
						}
						if (nPCData != null)
						{
							RoleAttributeViewData data2 = new RoleAttributeViewData
							{
								PageIndex = 0,
								NpcData = nPCData,
								OpenType = 2
							};
							UIManager.Instance.OpenUI<UIRoleAttributeNpc>(data2);
						}
					});
					GoWorldTime(isGo: false);
				}
				else
				{
					Singleton<GDataManager>.Instance.LoadHeaderTalk(npcImage, image, delegate
					{
						objNpcImage.SetActive(value: true);
						npcImage.SetNativeSize();
					});
				}
				textNPCName.text = text;
				button = btnPanelTalk[1];
				textTalk = textTalk2;
				objPanelText[0].SetActive(value: false);
				objPanelText[1].SetActive(value: true);
				m_npcTalk?.CloseUI();
				MapManager.Instance.Player.PlayIdle();
				MapManager.CanPlayerRun = false;
				GoWorldTime(isGo: false);
			}
			button.onClick.RemoveAllListeners();
			textTalk.TypeText(data.GetTalk(), 0.05f, delegate
			{
				isTxtOver = true;
				ShowPanelToTextEnd(null);
				if (showInput)
				{
					objInputPWD.SetActive(value: true);
					Transform transform = objInputPWD.transform;
					InputField inputFieldPWD = transform.Find("InputFieldPWD").GetComponent<InputField>();
					Button ButtonSure = transform.Find("ButtonSure").GetComponent<Button>();
					Button ButtonExit = transform.Find("ButtonExit").GetComponent<Button>();
					ButtonSure.enabled = true;
					ButtonExit.enabled = true;
					ButtonSure.onClick.RemoveAllListeners();
					ButtonExit.onClick.RemoveAllListeners();
					string pwd = null;
					ButtonSure.onClick.AddListener(delegate
					{
						ButtonSure.enabled = false;
						pwd = inputFieldPWD.text.Trim();
						if (string.IsNullOrEmpty(pwd))
						{
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "password" : "请输入密语", 0L);
							ButtonSure.enabled = true;
						}
						else
						{
							if (pwd.Equals(data.config))
							{
								DoActionGotoNextTalkData(data, nextData.Item1, nextData.Item2, taskProcessTouch, taskProcess, taskData, listTalkData);
							}
							else
							{
								UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "false" : "密语错误！", 0L);
							}
							ButtonSure.enabled = true;
						}
					});
					ButtonExit.onClick.AddListener(delegate
					{
						ButtonExit.enabled = false;
						EndTalk();
						ButtonExit.enabled = true;
					});
				}
				else
				{
					Action actionDoTalk = delegate
					{
						if (!hasOption)
						{
							if (showProgressBar)
							{
								HidePanelToTextEnd();
								DoActionGotoNextTalkData(data, nextData.Item1, nextData.Item2, taskProcessTouch, taskProcess, taskData, listTalkData);
							}
							else
							{
								ShowPanelToTextEnd(delegate
								{
									HidePanelToTextEnd();
									DoActionGotoNextTalkData(data, nextData.Item1, nextData.Item2, taskProcessTouch, taskProcess, taskData, listTalkData);
								});
							}
						}
						else
						{
							objs[6].SetActive(value: true);
							if (hasOption)
							{
								DoAction(data);
							}
						}
					};
					if (showProgressBar)
					{
						if (!isLiminitTime)
						{
							Singleton<PlayerDataManager>.Instance.ShowUICollect(SliderType.Com, 3f, delegate
							{
								UIManager.Instance.CloseUI("UICollect");
								if (!isLiminitTime)
								{
									actionDoTalk?.Invoke();
								}
							});
						}
						else
						{
							objProgressBarLitmitTime.SetActive(value: true);
							UnityEngine.UI.Image ImageBar = objProgressBarLitmitTime.transform.Find("ImageBar").GetComponent<UnityEngine.UI.Image>();
							float.TryParse(data.config, out time);
							time--;
							float totalTime = 0f;
							if (isLiminitTime)
							{
								objs[6].SetActive(value: true);
							}
							if (actionTimeEvent != null)
							{
								RemoveTimeEvent(actionTimeEvent);
							}
							ImageBar.fillAmount = 0f;
							actionTimeEvent = delegate(float addTime)
							{
								totalTime += addTime;
								ImageBar.fillAmount = totalTime / time;
								if (totalTime >= time)
								{
									RemoveTimeEvent(actionTimeEvent);
									actionTimeEvent = null;
									if (!isLiminitTime)
									{
										actionDoTalk?.Invoke();
									}
								}
							};
							AddTimeEvent(actionTimeEvent);
						}
					}
					else
					{
						actionDoTalk?.Invoke();
					}
				}
			});
			ShowPanelToTextEnd(delegate
			{
				HidePanelToTextEnd();
				textTalk.SkipTypeText();
			});
			if (!string.IsNullOrEmpty(data.audio))
			{
				SoundManager.Instance.PlaySoundOnOjbect(UIManager.Instance._gameObject, data.audio);
			}
		}
		else
		{
			DoActionGotoNextTalkData(data, nextData.Item1, nextData.Item2, taskProcessTouch, taskProcess, taskData, listTalkData);
		}
		void gotoNextTalk()
		{
			DoActionGotoNextTalkData(data, nextData.Item1, nextData.Item2, taskProcessTouch, taskProcess, taskData, listTalkData);
		}
	}

	private void GoNextTalk(long talkId, GProject.Data.TalkData data, int index, TaskProcessTouch taskProcessTouch, TaskProcess taskProcess, GProject.Data.TaskData taskData, List<GProject.Data.TalkData> listTalkData)
	{
		Dictionary<long, GProject.Data.TalkData> dictionary = null;
		dictionary = ((taskProcessTouch == null) ? ExcelUtil.GetDictionary<long, GProject.Data.TalkData>(listTalkData) : taskProcessTouch.GetDicTalkData());
		if (dictionary.TryGetValue(talkId, out data))
		{
			index = listTalkData.IndexOf(data);
			ShowTalks(data, index, taskProcessTouch, taskProcess, taskData, listTalkData);
		}
		else
		{
			EndTalk();
		}
	}

	private void DoAction(GProject.Data.TalkData data, Action callBack = null)
	{
		if (!string.IsNullOrEmpty(data.action))
		{
			List<string> listAction = data.GetListAction();
			if (listAction != null || listAction.Count > 0)
			{
				listAction = new List<string>(listAction);
				GoToAction(listAction, callBack);
				return;
			}
		}
		callBack?.Invoke();
	}

	private void DoActionGotoNextTalkData(GProject.Data.TalkData data, GProject.Data.TalkData nextData, int index, TaskProcessTouch taskProcessTouch, TaskProcess taskProcess, GProject.Data.TaskData taskData, List<GProject.Data.TalkData> listTalkData)
	{
		if (!string.IsNullOrEmpty(data.action))
		{
			List<string> listAction = data.GetListAction();
			if (listAction != null || listAction.Count > 0)
			{
				listAction = new List<string>(listAction);
				GoToAction(listAction, delegate
				{
					ShowTalks(nextData, index, taskProcessTouch, taskProcess, taskData, listTalkData);
				});
				return;
			}
		}
		ShowTalks(nextData, index, taskProcessTouch, taskProcess, taskData, listTalkData);
	}

	private void ShowTouchs()
	{
		if (MapManager.Instance == null || MapManager.Instance.curretMapView == null)
		{
			return;
		}
		if (listImages == null)
		{
			listImages = new List<string>();
			listPosTileView = new List<TileView>();
			showTouchDatas = new List<TouchData>();
			dicPointTouchDatas = new Dictionary<Point, List<TouchData>>();
			dicTouchDataIndex = new Dictionary<TouchData, int>();
			dicTouchPosCount = new Dictionary<Vector3, int>();
		}
		listImages.Clear();
		listPosTileView.Clear();
		showTouchDatas.Clear();
		dicPointTouchDatas.Clear();
		dicTouchDataIndex.Clear();
		dicTouchPosCount.Clear();
		List<TouchData> touchDatasByMapId = Singleton<GDataManager>.Instance.GetTouchDatasByMapId(currentMapId);
		if (touchDatasByMapId == null || touchDatasByMapId.Count == 0)
		{
			return;
		}
		List<TouchShowCondition> list = null;
		TileView tileView = null;
		TouchData touchData = null;
		List<TouchObjPos> touchObjPos = playerData.GetTouchObjPos(currentMapId);
		TouchObjPos touchObjPos2 = null;
		int num = 0;
		bool flag = false;
		for (int i = 0; i < touchObjPos.Count; i++)
		{
			touchObjPos2 = touchObjPos[i];
			if (touchObjPos2.x >= 999 || touchObjPos2.y >= 999)
			{
				continue;
			}
			touchData = Singleton<GDataManager>.Instance.GetTouchDataById(touchObjPos2.id);
			if (touchData == null)
			{
				continue;
			}
			if (touchData.touchType == num)
			{
				if (!touchData.IsModNpc() && playerData.IsNPCDead(touchData.id))
				{
					if (touchData.npgIdOnDead != 0 && Singleton<GDataManager>.Instance.GetTouchDataById(touchData.npgIdOnDead) != null && touchData.needDeadTalk && !string.IsNullOrEmpty(touchData.searchTalks))
					{
					}
					continue;
				}
				if (playerData.IsNPCKidnap(touchData.id))
				{
					continue;
				}
				flag = false;
				foreach (NPCData item in playerData.m_TeamNpc)
				{
					if (item.touchId == touchData.id)
					{
						flag = true;
					}
				}
				if (flag)
				{
					continue;
				}
			}
			NPCData nPCData = touchData.GetNpcData();
			if (nPCData != null && (nPCData.IsOnBag() || (nPCData.IsPartner() && !nPCData.IsFollowRole()) || nPCData.isGymsGuarder))
			{
				continue;
			}
			pointTouch.X = touchObjPos2.x;
			pointTouch.Y = touchObjPos2.y;
			tileView = MapManager.Instance.curretMapView.GetTileView(pointTouch);
			if (!(tileView != null))
			{
				continue;
			}
			if (!dicPointTouchDatas.TryGetValue(pointTouch, out tempTouchDatas))
			{
				tempTouchDatas = new List<TouchData>();
				dicPointTouchDatas[pointTouch] = tempTouchDatas;
			}
			if (!tempTouchDatas.Contains(touchData))
			{
				tempTouchDatas.Add(touchData);
			}
			Vector3 postion = tileView.Postion;
			int value = 0;
			dicTouchPosCount.TryGetValue(postion, out value);
			if (value > 2)
			{
				continue;
			}
			dicTouchPosCount[postion] = value + 1;
			dicTouchDataIndex[touchData] = value;
			showTouchDatas.Add(touchData);
			if (playerData.IsNPCDead(touchData.id))
			{
				TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(touchData.npgIdOnDead);
				if (touchDataById != null)
				{
					listImages.Add(touchDataById.imageScene);
				}
				else
				{
					listImages.Add(touchData.imageScene);
				}
			}
			else
			{
				listImages.Add(touchData.imageScene);
			}
			listPosTileView.Add(tileView);
		}
		if (touchDatasByMapId != null)
		{
			for (int j = 0; j < touchDatasByMapId.Count; j++)
			{
				touchData = touchDatasByMapId[j];
				if (touchData == null)
				{
					continue;
				}
				if (touchData.touchType == num)
				{
					if (!touchData.IsModNpc() && playerData.IsNPCDead(touchData.id))
					{
						if (touchData.npgIdOnDead != 0 && Singleton<GDataManager>.Instance.GetTouchDataById(touchData.npgIdOnDead) != null && touchData.needDeadTalk && !string.IsNullOrEmpty(touchData.searchTalks))
						{
						}
						continue;
					}
					if (playerData.IsNPCKidnap(touchData.id))
					{
						continue;
					}
				}
				if (playerData.ContainsTouchId(touchData.id))
				{
					continue;
				}
				NPCData nPCData2 = touchData.GetNpcData();
				if ((nPCData2 != null && (nPCData2.IsOnBag() || (nPCData2.IsPartner() && !nPCData2.IsFollowRole()) || nPCData2.isGymsGuarder)) || touchData == null)
				{
					continue;
				}
				list = touchData.GetListTouchShowConditionCanEmpty();
				if (list == null)
				{
					continue;
				}
				for (int k = 0; k < list.Count; k++)
				{
					if (touchData.IsBattleTeam() && playerData.ContainsBattle(currentMapId, list[k].x, list[k].y))
					{
						continue;
					}
					if (touchData.IsCollectPosition())
					{
						MapCollectUpdate mapCollect = playerData.GetMapCollect(currentMapId, list[k].x, list[k].y, touchData.id);
						if (mapCollect != null && !mapCollect.CanCollect())
						{
							continue;
						}
					}
					if (!list[k].CanShow(currentMapId))
					{
						continue;
					}
					pointTouch.X = list[k].x;
					pointTouch.Y = list[k].y;
					tileView = MapManager.Instance.curretMapView.GetTileView(pointTouch);
					if (tileView != null)
					{
						if (!dicPointTouchDatas.TryGetValue(pointTouch, out tempTouchDatas))
						{
							tempTouchDatas = new List<TouchData>();
							dicPointTouchDatas[pointTouch] = tempTouchDatas;
						}
						if (!tempTouchDatas.Contains(touchData))
						{
							tempTouchDatas.Add(touchData);
						}
						Vector3 postion = tileView.Postion;
						int value = 0;
						dicTouchPosCount.TryGetValue(postion, out value);
						if (value <= 2)
						{
							dicTouchPosCount[postion] = value + 1;
							dicTouchDataIndex[touchData] = value;
							showTouchDatas.Add(touchData);
							listImages.Add(touchData.imageScene);
							listPosTileView.Add(tileView);
							break;
						}
					}
				}
			}
		}
		if (MapManager.Instance != null && MapManager.Instance.curretMapView != null)
		{
			MapManager.Instance.curretMapView.ShowTouchObj(listImages, listPosTileView, showTouchDatas, hashSetTouchData, hashSetTouchDataMain, dicTouchDataIndex, dicTouchPosCount);
			MapManager.Instance.curretMapView.ShowTouchObjTip(listPosShowTip, listPosShowTipMain);
		}
	}

	public void SetActiveTouchObjs(bool active)
	{
		if (MapManager.Instance != null && MapManager.Instance.curretMapView != null)
		{
			MapManager.Instance.curretMapView.SetActiveTouchObjs(active);
		}
	}

	private void OnUpdateTouchs()
	{
		this.DelayDoSomething(0.2f, delegate
		{
			ShowTouchs();
		});
	}

	private IEnumerator _StartTimeOver(float time, Action callBack)
	{
		yield return new WaitForSecondsRealtime(time);
		callBack?.Invoke();
		if (coroutineStartTimeOver != null)
		{
			coroutineStartTimeOver = null;
		}
	}

	private void StartTimeOver(float time, Action callBack)
	{
		StopTimeOver();
		coroutineStartTimeOver = StartCoroutine(_StartTimeOver(time, callBack));
	}

	private void StopTimeOver()
	{
		if (coroutineStartTimeOver != null)
		{
			StopCoroutine(coroutineStartTimeOver);
			coroutineStartTimeOver = null;
		}
	}

	private void ShowOptions(GProject.Data.TalkData data, int index, TaskProcessTouch taskProcessTouch, TaskProcess taskProcess, GProject.Data.TaskData taskData, List<GProject.Data.TalkData> listTalkData)
	{
		List<TalkOptionData> talkOptionDatas = data.GetListTalkOptionDatas();
		if (talkOptionDatas == null || talkOptionDatas.Count == 0)
		{
			return;
		}
		if (listTalkData == null)
		{
			listTalkData = taskProcessTouch.GetListTalkData();
		}
		bool isSectLips = !string.IsNullOrEmpty(data.action) && data.action.Contains("30:6,");
		TalkOptionData optionDataTaskLimit = null;
		TalkType talkType = data.GetTalkType();
		transforms[5].SimplePool(talkOptionDatas.Count, delegate(Transform item, int num)
		{
			TalkOptionData talkOptionData = talkOptionDatas[num];
			Dictionary<long, GProject.Data.TalkData> dictionary = null;
			dictionary = ((taskProcessTouch == null) ? ExcelUtil.GetDictionary<long, GProject.Data.TalkData>(listTalkData) : taskProcessTouch.GetDicTalkData());
			dictionary.TryGetValue(talkOptionData.id, out var talkData);
			Action onClickAction = delegate
			{
				if (talkData != null)
				{
					num = listTalkData.IndexOf(talkData);
					ShowTalks(talkData, num, taskProcessTouch, taskProcess, taskData, listTalkData);
				}
				else
				{
					EndTalk();
				}
			};
			if (talkOptionData.IsOptionTimeOver())
			{
				item.gameObject.SetActive(value: false);
				StartTimeOver(data.config.ToInt(), delegate
				{
					onClickAction?.Invoke();
				});
			}
			else
			{
				if (talkOptionData.IsOptionTaskCountLimit())
				{
					optionDataTaskLimit = talkOptionData;
					item.gameObject.SetActive(value: false);
				}
				string text = string.Empty;
				if (talkOptionData.name != null && (talkOptionData.name.Contains("<name>") || talkOptionData.name.Contains("<lName>") || talkOptionData.name.Contains("<fName>")))
				{
					text = talkOptionData.name.Replace("<name>", playerData.GetName()).Replace("<lName>", playerData.lastName).Replace("<fName>", playerData.firstName)
						.Replace("<gender>", (playerData.sex == 1) ? "男" : "女");
				}
				Text component = item.FindChildByName("TextName").GetComponent<Text>();
				if (talkData != null && talkOptionData.name.Contains("||"))
				{
					text = GProject.Data.TalkData.GetNameByMaleOrFeMale(talkOptionData.name, playerData.sex);
				}
				if (!hasSetColorOption)
				{
					hasSetColorOption = true;
					colorOption = component.color;
				}
				string text2 = ((text == string.Empty) ? talkOptionData.name : text);
				int result = 0;
				if (isSectLips)
				{
					int.TryParse(data.action.Split(',')[1], out result);
				}
				int num2;
				if (isSectLips && playerData.sectOnJoinCD == 1)
				{
					num2 = ((num == result) ? 1 : 0);
					if (num2 != 0)
					{
						text2 += $"(还需等待{playerData.sectJoinCDRemain}天)";
					}
				}
				else
				{
					num2 = 0;
				}
				component.text = text2;
				Button button = item.GetComponent<Button>();
				button.enabled = true;
				UnityEngine.UI.Image component2 = item.GetComponent<UnityEngine.UI.Image>();
				if (num2 != 0 || talkData == null || !talkData.IsMeetAttrConditon())
				{
					button.enabled = false;
					_ = component2 != null;
					component.color = UnityEngine.Color.gray;
				}
				else
				{
					if (component2 != null)
					{
						component2.color = UnityEngine.Color.white;
					}
					component.color = colorOption;
				}
				Button.ButtonClickedEvent onClick = button.onClick;
				onClick.RemoveAllListeners();
				onClick.AddListener(delegate
				{
					if (isTxtOver)
					{
						button.enabled = false;
						if (num == 0 && talkType == TalkType.任务库选项)
						{
							if (data.HasFinishTaskLib())
							{
								button.enabled = true;
								onClickAction?.Invoke();
							}
							else
							{
								RandomATaskInTaskLib(data, delegate
								{
									button.enabled = true;
									onClickAction?.Invoke();
								});
							}
						}
						else
						{
							button.enabled = true;
							onClickAction?.Invoke();
						}
					}
				});
			}
		});
		ProcessComboVideo(data, transforms[5], talkOptionDatas);
	}

	public void AddCustomOption(List<string> lipNames, int sibling, List<Action> actions)
	{
		objs[6].SetActive(value: true);
		if (sibling < 0)
		{
			sibling = transforms[5].GetActiveChildCount() + sibling + 1;
		}
		transforms[5].SimplePool_Add(lipNames.Count, sibling, delegate(Transform item, int index)
		{
			item.transform.Find("TextName").GetComponent<Text>().text = lipNames[index];
			item.transform.Find("TextName").GetComponent<Text>().color = UnityEngine.Color.black;
			if (index < actions.Count)
			{
				Button component = item.transform.GetComponent<Button>();
				component.enabled = true;
				component.interactable = true;
				item.transform.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
				component.onClick.RemoveAllListeners();
				component.onClick.AddListener(delegate
				{
					actions[index]?.Invoke();
				});
			}
		});
	}

	public void AddCustomOption(string lipName, int sibling, Action action)
	{
		AddCustomOption(new List<string> { lipName }, sibling, new List<Action> { action });
	}

	private void RandomATaskInTaskLib(GProject.Data.TalkData data, Action callback)
	{
		PartyData partyData = null;
		if (playerData.sect > 0)
		{
			partyData = Singleton<GDataManager>.Instance.GetPartyDataById(playerData.sect);
		}
		TaskLibData taskLibData = null;
		bool flag = true;
		List<TaskLibData> listTaskLibData = data.GetListTaskLibData();
		int num = 0;
		int num2 = 0;
		GProject.Data.TaskData taskData = null;
		for (int i = 0; i < listTaskLibData.Count; i++)
		{
			taskLibData = listTaskLibData[i];
			if (taskLibData == null)
			{
				continue;
			}
			if (taskLibData.needParty)
			{
				if (taskLibData.partyId != playerData.sect)
				{
					num = taskLibData.partyId;
					continue;
				}
			}
			else
			{
				flag = false;
			}
			if (taskLibData.needPartyLevel && playerData.sectLv < taskLibData.levelId + 1)
			{
				num2 = taskLibData.levelId + 1;
				continue;
			}
			taskData = playerData.GetDoingTaskIsTaskLib(taskLibData);
			if (taskData != null)
			{
				EndTalk();
				UIManager.Instance.ShowGetItemAddToList(null, "请先完成任务:<color=yellow>" + taskData.name + "</color>", 0L);
				return;
			}
			long randomTask = taskLibData.GetRandomTask();
			if (randomTask == -1)
			{
				EndTalk();
				UIManager.Instance.ShowGetItemAddToList(null, "不存在任务 任务库:<color=red>" + taskLibData.name + "</color>", 0L);
				return;
			}
			taskData = Singleton<GDataManager>.Instance.GetTaskDataById(randomTask);
			if (taskData != null)
			{
				GamePlaySingleton<TaskManager>.Instance.RemoveDidTask(randomTask);
				GamePlaySingleton<TaskManager>.Instance.AddRunningTask(randomTask);
				UIManager.Instance.ShowGetItemAddToList(null, "获得任务:<color=yellow>" + taskData.name + "</color>", 0L);
				callback?.Invoke();
			}
			else
			{
				EndTalk();
				UIManager.Instance.ShowGetItemAddToList(null, $"任务库<color=yellow>{taskLibData.name}</color>抽取的任务不存在 id:<color=red>{randomTask}</color>", 0L);
			}
			return;
		}
		EndTalk();
		if (flag && num != playerData.sect)
		{
			partyData = Singleton<GDataManager>.Instance.GetPartyDataById(num);
			if (partyData != null)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "需要加入门派:<color=yellow>" + partyData.name + "</color>", 0L);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"任务库:门派不存在 Id:{num}", 0L);
			}
		}
		else if (num2 > playerData.sectLv)
		{
			UIManager.Instance.ShowGetItemAddToList(null, $"你的门派身份等级不足:{num2}", 0L);
		}
	}

	private bool DoMainTaskPlaceTrigger()
	{
		(GProject.Data.TaskData, int) runningMainTask = GamePlaySingleton<TaskManager>.Instance.GetRunningMainTask();
		if (runningMainTask.Item1 == null)
		{
			return false;
		}
		if (!runningMainTask.Item1.CanDoThisTask())
		{
			return false;
		}
		TaskProcess taskProcessByIndex = runningMainTask.Item1.GetTaskProcessByIndex(runningMainTask.Item2);
		if (taskProcessByIndex != null)
		{
			if (DoMainTouch(runningMainTask.Item1, taskProcessByIndex))
			{
				return true;
			}
			return DoOtherTouch(runningMainTask.Item1, taskProcessByIndex);
		}
		return false;
	}

	private bool DoMainTaskBattleTrigger(int battleId, bool isWin)
	{
		(GProject.Data.TaskData, int) runningMainTask = GamePlaySingleton<TaskManager>.Instance.GetRunningMainTask();
		if (runningMainTask.Item1 == null)
		{
			return false;
		}
		if (!runningMainTask.Item1.CanDoThisTask())
		{
			return false;
		}
		TaskProcess taskProcessByIndex = runningMainTask.Item1.GetTaskProcessByIndex(runningMainTask.Item2);
		if (taskProcessByIndex != null)
		{
			if (DoMainTouchBattleTrigger(battleId, isWin, runningMainTask.Item1, taskProcessByIndex))
			{
				return true;
			}
			return DoOtherTouchBattleTrigger(battleId, isWin, runningMainTask.Item1, taskProcessByIndex);
		}
		return false;
	}

	private bool DoTaskPlaceOrderTrigger(string searchOrder)
	{
		CallBackJudge<TaskProcessTouch> callBackJudge = (TaskProcessTouch taskProcessTouch) => (taskProcessTouch.CanOrderTrigger(searchOrder) || taskProcessTouch.CanPlaceOrderTrigger(currentMapId, playerData.posX, playerData.posY, searchOrder)) ? true : false;
		if (DoMainTaskCallBackJudge(callBackJudge))
		{
			return true;
		}
		return DoOtherTaskCallBackJudge(callBackJudge);
	}

	private bool DoTaskUseItemTrigger(int itemId)
	{
		if (Singleton<GDataManager>.Instance.GetGItemDataById(itemId) == null)
		{
			Singleton<LanguageManager>.Instance.ShowTipsByLanguage("TaskUsderDaoj");
			return false;
		}
		CallBackJudge<TaskProcessTouch> callBackJudge = (TaskProcessTouch taskProcessTouch) => taskProcessTouch.CanUseItemTrigger(itemId) ? true : false;
		if (DoMainTaskCallBackJudge(callBackJudge))
		{
			return true;
		}
		return DoOtherTaskCallBackJudge(callBackJudge);
	}

	public bool UsderItemTask(int taskId)
	{
		CallBackJudge<TaskProcessTouch> callBackJudge = (TaskProcessTouch process) => true;
		GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(taskId);
		if (taskDataById != null)
		{
			TaskProcess taskProcessByIndex = taskDataById.GetTaskProcessByIndex(0);
			if (taskProcessByIndex != null && DoMainTouchCallBackJudge(taskDataById, taskProcessByIndex, callBackJudge))
			{
				return true;
			}
		}
		return false;
	}

	private bool DoMainTaskCallBackJudge(CallBackJudge<TaskProcessTouch> callBackJudge)
	{
		(GProject.Data.TaskData, int) runningMainTask = GamePlaySingleton<TaskManager>.Instance.GetRunningMainTask();
		if (runningMainTask.Item1 == null)
		{
			return false;
		}
		if (!runningMainTask.Item1.CanDoThisTask())
		{
			return false;
		}
		TaskProcess taskProcessByIndex = runningMainTask.Item1.GetTaskProcessByIndex(runningMainTask.Item2);
		if (taskProcessByIndex != null)
		{
			if (DoMainTouchCallBackJudge(runningMainTask.Item1, taskProcessByIndex, callBackJudge))
			{
				return true;
			}
			return DoOtherTouchCallBackJudge(runningMainTask.Item1, taskProcessByIndex, callBackJudge);
		}
		return false;
	}

	private bool DoOtherTaskCallBackJudge(CallBackJudge<TaskProcessTouch> callBackJudge)
	{
		listTaskTemp.Clear();
		int num = 0;
		TaskProcess taskProcess = null;
		List<MyTaskData> listDoTask = playerData.GetListDoTask();
		int num2 = 0;
		for (int i = 0; i < listDoTask.Count; i++)
		{
			GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(listDoTask[i].taskId);
			if (taskDataById != null && taskDataById.taskType != num2)
			{
				listTaskTemp.Add(taskDataById);
				taskProcess = taskDataById.GetTaskProcessByIndex(listDoTask[i].taskValue);
				if (taskProcess != null && DoMainTouchCallBackJudge(taskDataById, taskProcess, callBackJudge))
				{
					return true;
				}
			}
		}
		num = 0;
		if (listTaskDatasOnMap != null)
		{
			for (int j = 0; j < listTaskDatasOnMap.Count; j++)
			{
				GProject.Data.TaskData taskDataById = listTaskDatasOnMap[j];
				if (taskDataById.libId <= 0 && !listTaskTemp.Contains(taskDataById) && taskDataById.CanDoThisTask())
				{
					listTaskTemp.Add(taskDataById);
					taskProcess = taskDataById.GetTaskProcessByIndex(num);
					if (taskProcess != null && DoMainTouchCallBackJudge(taskDataById, taskProcess, callBackJudge))
					{
						GamePlaySingleton<TaskManager>.Instance.AddRunningTask(taskDataById.id);
						InitTaskTip();
						return true;
					}
				}
			}
		}
		listTaskTemp.Clear();
		for (int k = 0; k < listDoTask.Count; k++)
		{
			GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(listDoTask[k].taskId);
			if (taskDataById != null && taskDataById.taskType != num2)
			{
				listTaskTemp.Add(taskDataById);
				taskProcess = taskDataById.GetTaskProcessByIndex(listDoTask[k].taskValue);
				if (taskProcess != null && DoOtherTouchCallBackJudge(taskDataById, taskProcess, callBackJudge))
				{
					return true;
				}
			}
		}
		num = 0;
		if (listTaskDatasOnMap != null)
		{
			for (int l = 0; l < listTaskDatasOnMap.Count; l++)
			{
				GProject.Data.TaskData taskDataById = listTaskDatasOnMap[l];
				if (taskDataById.libId <= 0 && !listTaskTemp.Contains(taskDataById) && taskDataById.CanDoThisTask())
				{
					listTaskTemp.Add(taskDataById);
					taskProcess = taskDataById.GetTaskProcessByIndex(num);
					if (taskProcess != null && DoOtherTouchCallBackJudge(taskDataById, taskProcess, callBackJudge))
					{
						GamePlaySingleton<TaskManager>.Instance.AddRunningTask(taskDataById.id);
						InitTaskTip();
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool DoMainTouchCallBackJudge(GProject.Data.TaskData taskData, TaskProcess taskProcess, CallBackJudge<TaskProcessTouch> callBackJudge)
	{
		List<TaskProcessTouch> listTouchsMain = taskProcess.GetListTouchsMain();
		if (listTouchsMain != null && listTouchsMain.Count > 0)
		{
			for (int i = 0; i < listTouchsMain.Count; i++)
			{
				TaskProcessTouch taskProcessTouch = listTouchsMain[i];
				if (callBackJudge(taskProcessTouch) && taskProcessTouch.HaveTalks())
				{
					List<GProject.Data.TalkData> listTalkData = taskProcessTouch.GetListTalkData();
					int index = 0;
					GProject.Data.TalkData data = listTalkData[index];
					if (playerData.IsTaskClose(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(taskData.id))
					{
						return false;
					}
					ShowTalks(data, 0, taskProcessTouch, taskProcess, taskData, listTalkData);
					return true;
				}
			}
		}
		return false;
	}

	private bool DoOtherTouchCallBackJudge(GProject.Data.TaskData taskData, TaskProcess taskProcess, CallBackJudge<TaskProcessTouch> callBackJudge)
	{
		List<TaskProcessTouch> listTouchsOther = taskProcess.GetListTouchsOther();
		if (listTouchsOther != null && listTouchsOther.Count > 0)
		{
			for (int i = 0; i < listTouchsOther.Count; i++)
			{
				TaskProcessTouch taskProcessTouch = listTouchsOther[i];
				if (callBackJudge(taskProcessTouch) && taskProcessTouch.HaveTalks())
				{
					List<GProject.Data.TalkData> listTalkData = taskProcessTouch.GetListTalkData();
					int index = 0;
					GProject.Data.TalkData data = listTalkData[index];
					if (playerData.IsTaskClose(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(taskData.id))
					{
						return false;
					}
					ShowTalks(data, 0, taskProcessTouch, taskProcess, taskData, listTalkData);
					return true;
				}
			}
		}
		return false;
	}

	private bool DoMainTouch(GProject.Data.TaskData taskData, TaskProcess taskProcess)
	{
		List<TaskProcessTouch> listTouchsMain = taskProcess.GetListTouchsMain();
		if (listTouchsMain != null && listTouchsMain.Count > 0)
		{
			for (int i = 0; i < listTouchsMain.Count; i++)
			{
				TaskProcessTouch taskProcessTouch = listTouchsMain[i];
				bool flag = false;
				MyTaskData doingTaskOrFinisthTask = playerData.GetDoingTaskOrFinisthTask(taskData.id);
				if (doingTaskOrFinisthTask != null)
				{
					flag = doingTaskOrFinisthTask.taskJump == 1;
				}
				if ((taskProcessTouch.CanPlaceTrigger(playerData.mapId, playerData.posX, playerData.posY) || flag) && taskProcessTouch.HaveTalks())
				{
					if (doingTaskOrFinisthTask != null)
					{
						doingTaskOrFinisthTask.taskJump = 0;
					}
					List<GProject.Data.TalkData> listTalkData = taskProcessTouch.GetListTalkData();
					int index = 0;
					GProject.Data.TalkData data = listTalkData[index];
					if (playerData.IsTaskClose(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(taskData.id))
					{
						return false;
					}
					ShowTalks(data, 0, taskProcessTouch, taskProcess, taskData, listTalkData);
					return true;
				}
			}
		}
		return false;
	}

	private bool DoOtherTouch(GProject.Data.TaskData taskData, TaskProcess taskProcess)
	{
		List<TaskProcessTouch> listTouchsOther = taskProcess.GetListTouchsOther();
		if (listTouchsOther != null && listTouchsOther.Count > 0)
		{
			for (int i = 0; i < listTouchsOther.Count; i++)
			{
				TaskProcessTouch taskProcessTouch = listTouchsOther[i];
				bool flag = false;
				MyTaskData doingTaskOrFinisthTask = playerData.GetDoingTaskOrFinisthTask(taskData.id);
				if (doingTaskOrFinisthTask != null)
				{
					flag = doingTaskOrFinisthTask.taskJump == 1;
				}
				if ((taskProcessTouch.CanPlaceTrigger(playerData.mapId, playerData.posX, playerData.posY) || flag) && taskProcessTouch.HaveTalks())
				{
					if (doingTaskOrFinisthTask != null)
					{
						doingTaskOrFinisthTask.taskJump = 0;
					}
					List<GProject.Data.TalkData> listTalkData = taskProcessTouch.GetListTalkData();
					int index = 0;
					GProject.Data.TalkData data = listTalkData[index];
					if (playerData.IsTaskClose(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(taskData.id))
					{
						return false;
					}
					ShowTalks(data, 0, taskProcessTouch, taskProcess, taskData, listTalkData);
					return true;
				}
			}
		}
		return false;
	}

	private bool DoMainTouchTalkTrigger(int touchId, GProject.Data.TaskData taskData, TaskProcess taskProcess)
	{
		List<TaskProcessTouch> listTouchsMain = taskProcess.GetListTouchsMain();
		if (listTouchsMain != null && listTouchsMain.Count > 0)
		{
			for (int i = 0; i < listTouchsMain.Count; i++)
			{
				TaskProcessTouch taskProcessTouch = listTouchsMain[i];
				if (taskProcessTouch.CanTalkTrigger(touchId) && taskProcessTouch.HaveTalks())
				{
					List<GProject.Data.TalkData> listTalkData = taskProcessTouch.GetListTalkData();
					int index = 0;
					GProject.Data.TalkData data = listTalkData[index];
					if (playerData.IsTaskClose(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(taskData.id))
					{
						return false;
					}
					ShowTalks(data, 0, taskProcessTouch, taskProcess, taskData, listTalkData);
					return true;
				}
			}
		}
		return false;
	}

	private bool DoOtherTouchTalkTrigger(int touchId, GProject.Data.TaskData taskData, TaskProcess taskProcess)
	{
		List<TaskProcessTouch> listTouchsOther = taskProcess.GetListTouchsOther();
		if (listTouchsOther != null && listTouchsOther.Count > 0)
		{
			for (int i = 0; i < listTouchsOther.Count; i++)
			{
				TaskProcessTouch taskProcessTouch = listTouchsOther[i];
				if (taskProcessTouch.CanTalkTrigger(touchId) && taskProcessTouch.HaveTalks())
				{
					List<GProject.Data.TalkData> listTalkData = taskProcessTouch.GetListTalkData();
					int index = 0;
					GProject.Data.TalkData data = listTalkData[index];
					if (playerData.IsTaskClose(taskData.id))
					{
						return false;
					}
					if (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(taskData.id))
					{
						return false;
					}
					ShowTalks(data, 0, taskProcessTouch, taskProcess, taskData, listTalkData);
					return true;
				}
			}
		}
		return false;
	}

	private bool DoMainTouchBattleTrigger(int battleId, bool isWin, GProject.Data.TaskData taskData, TaskProcess taskProcess)
	{
		List<TaskProcessTouch> listTouchsMain = taskProcess.GetListTouchsMain();
		if (listTouchsMain != null && listTouchsMain.Count > 0)
		{
			for (int i = 0; i < listTouchsMain.Count; i++)
			{
				TaskProcessTouch taskProcessTouch = listTouchsMain[i];
				if (taskProcessTouch.CanBattleTrigger(battleId, isWin) && taskProcessTouch.HaveTalks())
				{
					List<GProject.Data.TalkData> listTalkData = taskProcessTouch.GetListTalkData();
					int index = 0;
					GProject.Data.TalkData data = listTalkData[index];
					if (playerData.IsTaskClose(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(taskData.id))
					{
						return false;
					}
					ShowTalks(data, 0, taskProcessTouch, taskProcess, taskData, listTalkData);
					return true;
				}
			}
		}
		return false;
	}

	private bool DoOtherTouchBattleTrigger(int battleId, bool isWin, GProject.Data.TaskData taskData, TaskProcess taskProcess)
	{
		List<TaskProcessTouch> listTouchsOther = taskProcess.GetListTouchsOther();
		if (listTouchsOther != null && listTouchsOther.Count > 0)
		{
			for (int i = 0; i < listTouchsOther.Count; i++)
			{
				TaskProcessTouch taskProcessTouch = listTouchsOther[i];
				if (taskProcessTouch.CanBattleTrigger(battleId, isWin) && taskProcessTouch.HaveTalks())
				{
					List<GProject.Data.TalkData> listTalkData = taskProcessTouch.GetListTalkData();
					int index = 0;
					GProject.Data.TalkData data = listTalkData[index];
					if (playerData.IsTaskClose(taskData.id))
					{
						return false;
					}
					if (playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id))
					{
						return false;
					}
					if (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id))
					{
						return false;
					}
					ShowTalks(data, 0, taskProcessTouch, taskProcess, taskData, listTalkData);
					return true;
				}
			}
		}
		return false;
	}

	private bool DoOtherTaskPlaceTrigger()
	{
		listTaskTemp.Clear();
		int num = 0;
		TaskProcess taskProcess = null;
		List<MyTaskData> listDoTask = playerData.GetListDoTask();
		int num2 = 0;
		for (int i = 0; i < listDoTask.Count; i++)
		{
			GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(listDoTask[i].taskId);
			if (taskDataById != null && taskDataById.taskType != num2)
			{
				listTaskTemp.Add(taskDataById);
				taskProcess = taskDataById.GetTaskProcessByIndex(listDoTask[i].taskValue);
				if (taskProcess != null && DoMainTouch(taskDataById, taskProcess))
				{
					return true;
				}
			}
		}
		num = 0;
		if (listTaskDatasOnMap != null)
		{
			for (int j = 0; j < listTaskDatasOnMap.Count; j++)
			{
				GProject.Data.TaskData taskDataById = listTaskDatasOnMap[j];
				if (taskDataById.libId <= 0 && !listTaskTemp.Contains(taskDataById) && taskDataById.CanDoThisTask())
				{
					listTaskTemp.Add(taskDataById);
					taskProcess = taskDataById.GetTaskProcessByIndex(num);
					if (taskProcess != null && DoMainTouch(taskDataById, taskProcess))
					{
						GamePlaySingleton<TaskManager>.Instance.AddRunningTask(taskDataById.id);
						InitTaskTip();
						return true;
					}
				}
			}
		}
		listTaskTemp.Clear();
		for (int k = 0; k < listDoTask.Count; k++)
		{
			GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(listDoTask[k].taskId);
			if (taskDataById != null && taskDataById.taskType != num2)
			{
				listTaskTemp.Add(taskDataById);
				taskProcess = taskDataById.GetTaskProcessByIndex(listDoTask[k].taskValue);
				if (taskProcess != null && DoOtherTouch(taskDataById, taskProcess))
				{
					return true;
				}
			}
		}
		num = 0;
		if (listTaskDatasOnMap != null)
		{
			for (int l = 0; l < listTaskDatasOnMap.Count; l++)
			{
				GProject.Data.TaskData taskDataById = listTaskDatasOnMap[l];
				if (taskDataById.libId <= 0 && !listTaskTemp.Contains(taskDataById) && taskDataById.CanDoThisTask())
				{
					listTaskTemp.Add(taskDataById);
					taskProcess = taskDataById.GetTaskProcessByIndex(num);
					if (taskProcess != null && DoOtherTouch(taskDataById, taskProcess))
					{
						GamePlaySingleton<TaskManager>.Instance.AddRunningTask(taskDataById.id);
						InitTaskTip();
						return true;
					}
				}
			}
		}
		return false;
	}

	public Button GetButtonTouchViewBox()
	{
		Button button = null;
		for (int i = 0; i < talkTouchDatas.Count; i++)
		{
			GProject.Data.TouchType touchType = talkTouchDatas[i].GetTouchType();
			if (touchType != GProject.Data.TouchType.Tile && touchType != GProject.Data.TouchType.采集点 && Singleton<GDataManager>.Instance.GetBoxDataById(talkTouchDatas[i].id) != null)
			{
				button = transTouchView.GetChild(i).GetComponent<Button>();
				break;
			}
		}
		if (button == null)
		{
			button = transTouchView.GetChild(0).GetComponent<Button>();
		}
		return button;
	}

	public Button GetBtnOptionFirst()
	{
		return transforms[5].GetChild(0).GetComponent<Button>();
	}

	private void OnBattleResult(int battleId, bool isWin)
	{
		if (!DoMainTaskBattleTrigger(battleId, isWin))
		{
			DoOtherTaskBattleTrigger(battleId, isWin);
		}
	}

	public void GSceenLightToBack(float time, Action callBack)
	{
		StopCoroutine(IGSceenLightToBack(time, callBack));
		StartCoroutine(IGSceenLightToBack(time, callBack));
	}

	private IEnumerator IGSceenLightToBack(float time, Action callBack)
	{
		Transform transform = objImageStartAnmationJq.transform.Find("CommonImage");
		Text component = transform.Find("TextTip").GetComponent<Text>();
		GameObject gameObject = objImageStartAnmationJq.transform.Find("RawImage").gameObject;
		GameObject obj = objImageStartAnmationJq.transform.Find("Image").gameObject;
		component.text = string.Empty;
		UnityEngine.Color color = new UnityEngine.Color(0f, 0f, 0f, 0f);
		UnityEngine.Color endValue = new UnityEngine.Color(0f, 0f, 0f, 1f);
		objImageStartAnmationJq.SetActive(value: true);
		videoStartAnmation.SetActive(value: false);
		gameObject.SetActive(value: false);
		obj.SetActive(value: false);
		transform.gameObject.SetActive(value: true);
		transform.GetComponent<UnityEngine.UI.Image>().color = color;
		objImageStartAnmationJq.GetComponent<UnityEngine.UI.Image>().enabled = false;
		transform.GetComponent<UnityEngine.UI.Image>().DOColor(endValue, time);
		yield return new WaitForSeconds(time);
		callBack?.Invoke();
	}

	public void GSceenBackToLight(float time, Action callBack)
	{
		StopCoroutine(IGSceenBackToLight(time, callBack));
		StartCoroutine(IGSceenBackToLight(time, callBack));
	}

	private IEnumerator IGSceenBackToLight(float time, Action callBack)
	{
		Transform obj = objImageStartAnmationJq.transform.Find("CommonImage");
		Text component = obj.Find("TextTip").GetComponent<Text>();
		GameObject rawImageTran = objImageStartAnmationJq.transform.Find("RawImage").gameObject;
		GameObject gameObject = objImageStartAnmationJq.transform.Find("Image").gameObject;
		component.text = string.Empty;
		UnityEngine.Color endValue = new UnityEngine.Color(0f, 0f, 0f, 0f);
		UnityEngine.Color color = new UnityEngine.Color(0f, 0f, 0f, 1f);
		objImageStartAnmationJq.SetActive(value: true);
		videoStartAnmation.SetActive(value: false);
		rawImageTran.SetActive(value: false);
		gameObject.SetActive(value: false);
		obj.gameObject.SetActive(value: true);
		obj.GetComponent<UnityEngine.UI.Image>().color = color;
		obj.GetComponent<UnityEngine.UI.Image>().DOColor(endValue, time).SetEase(Ease.InOutSine);
		backToLightByShow = true;
		yield return new WaitForSeconds(time);
		objImageStartAnmationJq.GetComponent<UnityEngine.UI.Image>().enabled = true;
		objImageStartAnmationJq.SetActive(value: false);
		rawImageTran.SetActive(value: true);
		backToLightByShow = false;
		callBack?.Invoke();
	}

	public void GSceenTextureGoIn(float time, int textureId, Action callBack)
	{
		StopCoroutine(IGSceenTextureGoIn(time, textureId, callBack));
		StartCoroutine(IGSceenTextureGoIn(time, textureId, callBack));
	}

	private IEnumerator IGSceenTextureGoIn(float time, int textureId, Action callBack)
	{
		Transform obj = objImageStartAnmationJq.transform.Find("CommonImage");
		Text component = obj.Find("TextTip").GetComponent<Text>();
		GameObject gameObject = objImageStartAnmationJq.transform.Find("RawImage").gameObject;
		GameObject gameObject2 = objImageStartAnmationJq.transform.Find("Image").gameObject;
		component.text = string.Empty;
		UnityEngine.Color color = new UnityEngine.Color(1f, 1f, 1f, 0f);
		UnityEngine.Color endValue = new UnityEngine.Color(1f, 1f, 1f, 1f);
		objImageStartAnmationJq.SetActive(value: true);
		videoStartAnmation.SetActive(value: false);
		gameObject.SetActive(value: false);
		gameObject2.SetActive(value: false);
		obj.gameObject.SetActive(value: true);
		if (mapSkillTask != null)
		{
			mapSkillTask.transform.localScale = Vector3.zero;
		}
		Transform transform = base.transform.Find("MainObj/bgPos").transform;
		Transform obj2 = base.transform.Find("MainObj/ZsHorizontalScrollView").transform;
		transform.transform.localScale = Vector3.zero;
		obj2.transform.localScale = Vector3.zero;
		Sprite sprite = Resources.Load<Sprite>($"Texture/Ending/{textureId}");
		if (sprite == null)
		{
			sprite = Resources.Load<Sprite>($"Texture/Ending/{1001}");
		}
		obj.GetComponent<UnityEngine.UI.Image>().sprite = sprite;
		obj.GetComponent<UnityEngine.UI.Image>().color = color;
		objImageStartAnmationJq.GetComponent<UnityEngine.UI.Image>().enabled = false;
		obj.GetComponent<UnityEngine.UI.Image>().DOColor(endValue, time);
		yield return new WaitForSeconds(time);
		callBack?.Invoke();
	}

	public void GSceenTextureGoOut(float time, int textureId, Action callBack)
	{
		StopCoroutine(IGSceenTextureGoOut(time, textureId, callBack));
		StartCoroutine(IGSceenTextureGoOut(time, textureId, callBack));
	}

	private IEnumerator IGSceenTextureGoOut(float time, int textureId, Action callBack)
	{
		Transform commonImageTran = objImageStartAnmationJq.transform.Find("CommonImage");
		Text component = commonImageTran.Find("TextTip").GetComponent<Text>();
		GameObject rawImageTran = objImageStartAnmationJq.transform.Find("RawImage").gameObject;
		GameObject gameObject = objImageStartAnmationJq.transform.Find("Image").gameObject;
		component.text = string.Empty;
		UnityEngine.Color endValue = new UnityEngine.Color(1f, 1f, 1f, 0f);
		UnityEngine.Color color = new UnityEngine.Color(1f, 1f, 1f, 1f);
		objImageStartAnmationJq.SetActive(value: true);
		videoStartAnmation.SetActive(value: false);
		rawImageTran.SetActive(value: false);
		gameObject.SetActive(value: false);
		if (mapSkillTask != null)
		{
			mapSkillTask.transform.localScale = Vector3.one;
		}
		Transform obj = base.transform.Find("MainObj/bgPos").transform;
		Transform transform = base.transform.Find("MainObj/ZsHorizontalScrollView").transform;
		obj.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
		transform.transform.localScale = Vector3.one;
		commonImageTran.gameObject.SetActive(value: true);
		commonImageTran.GetComponent<UnityEngine.UI.Image>().color = color;
		commonImageTran.GetComponent<UnityEngine.UI.Image>().DOColor(endValue, time).SetEase(Ease.InOutSine);
		backToLightByShow = true;
		yield return new WaitForSeconds(time);
		objImageStartAnmationJq.GetComponent<UnityEngine.UI.Image>().enabled = true;
		objImageStartAnmationJq.SetActive(value: false);
		rawImageTran.SetActive(value: true);
		backToLightByShow = false;
		commonImageTran.GetComponent<UnityEngine.UI.Image>().sprite = null;
		callBack?.Invoke();
	}

	public void SceenBackToLight(string connet)
	{
		StopCoroutine(ISceenBackToLight(connet));
		StartCoroutine(ISceenBackToLight(connet));
	}

	private IEnumerator ISceenBackToLight(string connet)
	{
		transTouchView.gameObject.SetActive(value: false);
		m_npcLookBtn.gameObject.SetActive(value: false);
		Transform transform = objImageStartAnmation.transform.Find("CommonImage");
		Text commonImageText = transform.Find("TextTip").GetComponent<Text>();
		GameObject rawImageTran = objImageStartAnmation.transform.Find("RawImage").gameObject;
		GameObject obj = objImageStartAnmation.transform.Find("Image").gameObject;
		UnityEngine.Color color1 = new UnityEngine.Color(1f, 1f, 1f, 0f);
		UnityEngine.Color endValue = new UnityEngine.Color(1f, 1f, 1f, 1f);
		objImageStartAnmation.SetActive(value: true);
		videoStartAnmation.SetActive(value: false);
		rawImageTran.SetActive(value: false);
		obj.SetActive(value: false);
		transform.gameObject.SetActive(value: true);
		commonImageText.text = connet;
		commonImageText.color = color1;
		commonImageText.DOColor(endValue, 2f);
		yield return new WaitForSeconds(2f);
		commonImageText.DOColor(color1, 2f);
		yield return new WaitForSeconds(2f);
		objImageStartAnmation.SetActive(value: false);
		rawImageTran.SetActive(value: true);
		transTouchView.gameObject.SetActive(value: true);
		m_npcLookBtn.gameObject.SetActive(value: true);
	}

	private void SetZhiYingTaskData(TaskProcessTouch taskProcessTouch, TaskProcess taskProcess, TouchData touchData = null)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<MyTaskData> list = playerData.listTraceTask;
		if (list == null)
		{
			list = new List<MyTaskData>();
		}
		long taskId = taskProcess.GetTaskId();
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].taskId == taskId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		int mapId = 0;
		int posX = 0;
		int posY = 0;
		if (touchData != null)
		{
			taskProcessTouch.GetTouchId();
			if (touchData != null)
			{
				TouchShowCondition touchShowCondition = touchData.GetListTouchShowCondition()[0];
				mapId = ((playerData.touchMoveMap == null || !playerData.touchMoveMap.ContainsKey(touchData.id)) ? touchShowCondition.mapId : playerData.touchMoveMap[touchData.id]);
				bool flag2 = false;
				foreach (TouchObjPos touchObjPo in this.playerData.GetTouchObjPos(currentMapId))
				{
					if (touchObjPo.id == touchData.id)
					{
						posX = touchObjPo.x;
						posY = touchObjPo.y;
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					posX = touchShowCondition.x;
					posY = touchShowCondition.y;
				}
			}
		}
		else
		{
			mapId = taskProcessTouch.GetMapPos().Item1;
			posX = taskProcessTouch.GetMapPos().Item2;
			posY = taskProcessTouch.GetMapPos().Item3;
		}
		Singleton<PlayerDataManager>.Instance.SetZhuiZhongTaskPos(taskId, mapId, posX, posY);
	}

	public string GetTextByKey(string key)
	{
		return Singleton<LanguageManager>.Instance.GetTextByKey(key);
	}

	public string GetTextByKey(string key, params object[] args)
	{
		return Singleton<LanguageManager>.Instance.GetTextByKey(key, args);
	}

	public string GetTextByKey(string key, params string[] args)
	{
		return Singleton<LanguageManager>.Instance.GetTextByKey(key, args);
	}

	private bool HasCustomLips(string lipsname)
	{
		for (int i = 0; i < transforms[5].childCount; i++)
		{
			Transform child = transforms[5].GetChild(i);
			if (child.gameObject.activeSelf && child.Find("TextName").GetComponent<Text>().text.Equals(lipsname))
			{
				return true;
			}
		}
		return false;
	}

	public int GetVisibleLipsCount()
	{
		return transforms[5].GetActiveChildCount();
	}

	public void CheckUIMainExtraTalkLips(NPCData npcData, bool onJuqing, bool hasOption, int index, List<GProject.Data.TalkData> listTalkData, Action action_next)
	{
		this.npcData = npcData;
		if (onJuqing)
		{
			return;
		}
		ShowGangPropertyLips();
		if (index == 0)
		{
			ShowJqNpcKillAndCaptureLips();
		}
		if (index == 0)
		{
			ShowJqNpcQieCuoLips((listTalkData.Count > 0) ? listTalkData[0].talk : null);
		}
		if (hasOption)
		{
			return;
		}
		GProject.Data.TalkData talkData = null;
		int num = index + 1;
		if (num < listTalkData.Count)
		{
			GProject.Data.TalkData talkData2 = listTalkData[num];
			if (!string.IsNullOrEmpty(talkData2.talk))
			{
				talkData = talkData2;
			}
		}
		if (talkData != null)
		{
			if (!HasCustomLips(GetTextByKey("NPCTalk_LipsName_NextTalk")))
			{
				AddCustomOption(GetTextByKey("NPCTalk_LipsName_NextTalk"), 0, action_next);
			}
		}
		else if (GetVisibleLipsCount() > 0 && !HasCustomLips(GetTextByKey("Exit")))
		{
			AddCustomOption(GetTextByKey("Exit"), -1, EndTalk);
		}
	}

	private void ShowJqNpcQieCuoLips(string lastDialog)
	{
		if (npcData == null || !npcData.CanJoinBattle() || StringTool.IsContainsShiTi(currTalkTouchData.name))
		{
			return;
		}
		Singleton<GDataManager>.Instance.dicStoryNpc.TryGetValue(npcData.touchId, out var value);
		if (value != null && value.WhetherToBattle != 0 && !HasCustomLips(GetTextByKey("NPCTalk_LipsName_QieCuo")))
		{
			int sibling = 0;
			if (HasCustomLips(GetTextByKey("NPCTalk_LipsName_NextTalk")))
			{
				sibling = 1;
			}
			AddCustomOption(GetTextByKey("NPCTalk_LipsName_QieCuo"), sibling, delegate
			{
				EndTalk();
				JqNpcQieCuoConfirm(npcData, lastDialog);
			});
		}
	}

	private void JqNpcQieCuoConfirm(NPCData npcData, string lastDialog)
	{
		Singleton<GDataManager>.Instance.dicStoryNpc.TryGetValue(npcData.touchId, out var storyData);
		if (storyData == null || storyData.WhetherToBattle == 0)
		{
			return;
		}
		string text = lastDialog ?? GetTextByKey("NPCTalk_Dialog_QieCuo");
		if (text != null)
		{
			text = FunTool.ConvertText(text, npcData);
		}
		m_npcTalk.SetUiData(npcData, npcData?.entity);
		List<string> lipsName = new List<string>
		{
			GetTextByKey("NPCTalk_LipsName_QieCuo_confirm"),
			GetTextByKey("Exit")
		};
		List<Action> actions = new List<Action>
		{
			delegate
			{
				Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(npcData, jqNpc: false, delegate(bool state)
				{
					string text2 = null;
					text2 = ((!state) ? storyData.dialog_battleFail : storyData.dialog_battleSucc);
					text2 = ((text2 != null) ? FunTool.ConvertText(text2.All(char.IsDigit) ? FunTool.GetDialog(Singleton<GDataManager>.Instance.playerData, m_nPCData, int.Parse(text2)) : text2, npcData) : ((!state) ? "还得练练啊你" : "哎哟有两下子哦"));
					m_npcTalk.SetUiData(npcData, npcData?.entity);
					m_npcTalk.CustomData(text2, GetTextByKey("Exit"), m_npcTalk.CloseUI);
				}, isDropGear: false, 0, isNoPartner: true);
			},
			m_npcTalk.CloseUI
		};
		m_npcTalk.CustomData(text, lipsName, actions);
	}

	private void ShowJqNpcKillAndCaptureLips()
	{
		if (playerData.jqNpcSkill != 1 && npcData != null && !StringTool.IsContainsShiTi(currTalkTouchData.name) && !npcData.IsTagNpc() && npcData.isAdult && !HasCustomLips(GetTextByKey("DoBadToNpcLips")))
		{
			string dialog = currentTalkData?.talk ?? GetTextByKey("DoBadToNpcDialog");
			AddCustomOption(GetTextByKey("DoBadToNpcLips"), 0, delegate
			{
				EndTalk();
				m_npcTalk.SetUiData(npcData, npcData?.entity);
				m_npcTalk.ShowNpcDialog(3002, isBackDialog: true, dialog);
			});
		}
	}

	private void ShowGangPropertyLips()
	{
		if (npcData == null)
		{
			return;
		}
		GangPropertyInfo info = GamePlaySingleton<GangManager>.Instance.GetPropertyInfoByTouch(npcData);
		if (info == null)
		{
			return;
		}
		bool flag = playerData.gang != 0;
		_ = playerData.gangLv;
		bool flag2 = flag && playerData.GetMyGangGroup().IsOwnProperty(info.id);
		if (info.GetPropertyType() == GangPropertyType.Shop)
		{
			AddCustomOption(GetTextByKey("GangShopWorkLips"), -2, delegate
			{
				EndTalk();
				GangPropertyPlayerWorkComfirm(info);
			});
			AddCustomOption(GetTextByKey("GangShopWorkLips_Partner"), -2, delegate
			{
				EndTalk();
				GangPropertyPartnerWorkComfirm(info);
			});
			if (!flag2)
			{
				AddCustomOption(GetTextByKey("GangShopRobLips", NumTool.GetGoldShow2(info.GetRobMoney())), -2, delegate
				{
					EndTalk();
					GangPropertyRobComfirm(info);
				});
			}
		}
		if (flag && !flag2)
		{
			AddCustomOption(GetTextByKey("GangPropertyOccupyLipsName"), -2, delegate
			{
				EndTalk();
				GangPropertyAttackConfirm(info);
			});
		}
	}

	private void GangPropertyPartnerWorkComfirm(GangPropertyInfo info)
	{
		m_npcTalk.SetUiData(npcData, npcData?.entity);
		string textByKey = GetTextByKey("GangShopPartnerWorkDialog");
		IEnumerable<NPCData> enumerable = Singleton<GDataManager>.Instance.playerData.m_TeamNpc.Where((NPCData d) => d.isAdult && !d.IsWorkOnShop && !d.IsGoOutGangBattle);
		if (enumerable.Count() == 0)
		{
			textByKey = GetTextByKey("GangShopPartnerWorkDialog_NoPartner");
		}
		List<string> list = new List<string>(enumerable.Select((NPCData d) => GetTextByKey("GangShopWorkLips_PartnerSet", d.GetOriginName()))) { GetTextByKey("Exit") };
		List<Action> list2 = new List<Action>();
		foreach (NPCData npc in enumerable)
		{
			list2.Add(delegate
			{
				GangPropertyWork_PartnerSet(info, npc);
			});
		}
		list2.Add(m_npcTalk.CloseUI);
		if (info.HasWorker())
		{
			list.Insert(0, GetTextByKey("GangShopWorkLips_PartnerCancel", info.GetWorker().GetOriginName()));
			list2.Insert(0, delegate
			{
				GangPropertyWork_PartnerSet(info, null);
			});
		}
		m_npcTalk.CustomData(textByKey, list, list2);
	}

	public void GangPropertyWork_PartnerSet(GangPropertyInfo info, NPCData npc)
	{
		m_npcTalk.GangPropertyWork_PartnerSet(info, npc);
	}

	private void GangPropertyPlayerWorkComfirm(GangPropertyInfo info)
	{
		m_npcTalk.SetUiData(npcData, npcData?.entity);
		string textByKey = GetTextByKey("GangShopPlayerWorkDialog");
		Dictionary<string, int> obj = new Dictionary<string, int>
		{
			["WorkHalfDay"] = 720,
			["WorkOneDay"] = WorldTime.Standard_day,
			["WorkTwoDay"] = WorldTime.Standard_day * 2,
			["WorkFiveDay"] = WorldTime.Standard_day * 5,
			["WorkOneMonth"] = WorldTime.Standard_month,
			["WorkTwoMonth"] = WorldTime.Standard_month * 2,
			["WorkHalfYear"] = WorldTime.Standard_month * 6,
			["WorkOneYear"] = WorldTime.Standard_year
		};
		List<string> lipsName = new List<string>(obj.Keys.Select((string d) => GetTextByKey(d))) { GetTextByKey("Exit") };
		List<Action> list = new List<Action>();
		foreach (KeyValuePair<string, int> item in obj)
		{
			list.Add(delegate
			{
				GangPropertyWork_Player(info, GetTextByKey(item.Key), item.Value);
			});
		}
		list.Add(m_npcTalk.ReturnBack);
		m_npcTalk.CustomData(textByKey, lipsName, list);
	}

	private void GangPropertyWork_Player(GangPropertyInfo info, string workname, int time)
	{
		m_npcTalk.CloseUI();
		Singleton<PlayerDataManager>.Instance.ShowUICollect(SliderType.Com, 3f, delegate
		{
			UIManager.Instance.CloseUI<UICollect>();
			WorldTime.BoostEvolve(time / 120);
			string textByKey = GetTextByKey("GangShopPlayerWorkResultDialog");
			m_npcTalk.SetUiData(npcData, npcData?.entity);
			m_npcTalk.CustomData(textByKey, GetTextByKey("Exit"), delegate
			{
				m_npcTalk.CloseUI();
				long num = info.GetWoklDayMoney() * time / WorldTime.Standard_day;
				playerData.SetCoin(playerData.GetCoin() + num);
				UIManager.Instance.ShowUI<UITip>().ShowTip("", Singleton<LanguageManager>.Instance.GetTextByKey("GangShopPlayerWorkResultTip", info.GetName(), workname, NumTool.GetGoldShow2(num)), null, null, hideCancelBtn: true);
			});
		});
	}

	private void GangPropertyAttackConfirm(GangPropertyInfo info)
	{
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(info.gangId);
		string dialog = ((gangById.isEmpty || gangById.isDisuse) ? GetTextByKey("GangPropertyAttckDialog_Shop_NoGang") : GetTextByKey("GangPropertyAttckDialog_Shop_HasGang", gangById.GangName));
		m_npcTalk.SetUiData(npcData, npcData?.entity);
		List<string> lipsName = new List<string>
		{
			GetTextByKey("Attack"),
			GetTextByKey("Exit")
		};
		List<Action> actions = new List<Action>
		{
			delegate
			{
				m_npcTalk.PlayerAttackProperty(info);
			},
			m_npcTalk.CloseUI
		};
		m_npcTalk.CustomData(dialog, lipsName, actions);
	}

	private void GangPropertyRobComfirm(GangPropertyInfo info)
	{
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(info.gangId);
		m_npcTalk.SetUiData(npcData, npcData?.entity);
		long robMoney = info.GetRobMoney();
		if (gangById.isEmpty || gangById.isDisuse)
		{
			string dialog = ((robMoney > 0) ? GetTextByKey("GangShopRobDialog_NoGang") : GetTextByKey("GangShopRobDialog_NoGang_NoMoney"));
			m_npcTalk.CustomData(dialog, GetTextByKey("Exit"), delegate
			{
				RobGangProperty(info);
			});
			return;
		}
		string textByKey = GetTextByKey("GangShopRobDialog_HasGang", GangGroup.Get(gangById).Name);
		List<string> lipsName = new List<string>
		{
			GetTextByKey("GangShopRobLips_1"),
			GetTextByKey("Exit")
		};
		List<Action> actions = new List<Action>
		{
			delegate
			{
				TryBattleAndRobProrery(info);
			},
			m_npcTalk.CloseUI
		};
		m_npcTalk.CustomData(textByKey, lipsName, actions);
	}

	private void TryBattleAndRobProrery(GangPropertyInfo info)
	{
		GangGroup myGangGroup = playerData.GetMyGangGroup();
		if (myGangGroup != null && myGangGroup.IsOwnProperty(info.id))
		{
			return;
		}
		List<NPCData> list = new List<NPCData>();
		int gangBattleTeamMemberCountLimit = GangGroup.GangBattleTeamMemberCountLimit;
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(info.gangId);
		if (list.Count < gangBattleTeamMemberCountLimit)
		{
			int num = gangBattleTeamMemberCountLimit - list.Count;
			for (int i = 0; i < num; i++)
			{
				int gangLv = gangById.gangLv;
				NPCData nPCData = Singleton<NpcManager>.Instance.NewBaseNpcData(gangLv);
				nPCData.name = GetTextByKey("GangPropertyGuard");
				list.Add(nPCData);
			}
		}
		Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(null, jqNpc: false, delegate(bool state)
		{
			if (state)
			{
				m_npcTalk.SetUiData(npcData, npcData?.entity);
				string textByKey = GetTextByKey("GangShopRobBattleDialog_Win");
				m_npcTalk.CustomData(textByKey, GetTextByKey("Exit"), delegate
				{
					RobGangProperty(info);
				});
			}
			else
			{
				playerData.AddPlayerArrestNum(10);
				m_npcTalk.SetUiData(npcData, npcData?.entity);
				string textByKey2 = GetTextByKey("GangShopRobBattleDialog_Lose");
				m_npcTalk.CustomData(textByKey2, GetTextByKey("GangShopRobImprisonLips"), delegate
				{
					m_npcTalk.CloseUI();
					Singleton<PlayerDataManager>.Instance.ShowUICollect(SliderType.Com, 3f, delegate
					{
						UIManager.Instance.CloseUI<UICollect>();
						GamePlaySingleton<PrisonManager>.Instance.PlayerImprison(MapManager.Instance.GetCurrBigMapId());
					});
				});
			}
		}, isDropGear: false, 1037, isNoPartner: false, list);
	}

	private void RobGangProperty(GangPropertyInfo info)
	{
		info.Rob(playerData);
		npcData.PlayerLove(-10);
		m_npcTalk.CloseUI();
	}

	private void ProcessComboVideo(GProject.Data.TalkData talkData, Transform transContent, List<TalkOptionData> talkOptionDataList)
	{
		if (talkData.id == 110000010040001L)
		{
			UIManager.Instance.CloseUI("UIComboVideo");
			{
				foreach (TalkOptionData talkOptionData in talkOptionDataList)
				{
					UIComboVideo.comboVideoIdSet.Add(talkOptionData.id);
				}
				return;
			}
		}
		if (UIComboVideo.comboVideoIdSet.Contains(talkData.id))
		{
			uiComboVideo = UIManager.Instance.OpenUI("UIComboVideo").GetComponent<UIComboVideo>();
			uiComboVideo.Play(talkData.id);
		}
		else
		{
			UIComboVideo.comboVideoIdSet.Clear();
		}
	}
}
