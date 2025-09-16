using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Gamepad;
using Gamepad.GamepadEventSystem;
using GProject.Data;
using IEvent;
using Rewired;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIMap : ViewMonoBehaviour
{
	private List<ButtonExtension> m_allMapBtn = new List<ButtonExtension>();

	private Dictionary<int, UIMapItem> mapItems = new Dictionary<int, UIMapItem>();

	public UIMapPath uiMapPath;

	public static float daycostRealTime = 1f;

	[SerializeField]
	[BindField("bgImage/Bg/MapList")]
	private Transform mapList;

	[SerializeField]
	[BindField("bgImage/Bg/mapItems")]
	private Transform mapItemsRoot;

	[SerializeField]
	[BindField("bgImage/CloseBtn")]
	private Button m_closeBtn;

	[SerializeField]
	[BindField("bgImage/Bg/my")]
	private GameObject m_myBiaoZi;

	[SerializeField]
	[BindField("bgImage/img_CurMap/house")]
	private GameObject m_myHouse;

	[SerializeField]
	[BindField("bgImage/img_CurMap/dungeon")]
	private GameObject m_dungeons;

	[SerializeField]
	[BindField("bgImage/img_CurMap")]
	private GameObject go_CurMap;

	[SerializeField]
	[BindField("bgImage/img_CurMap/img_CurMap")]
	private UnityEngine.UI.Image img_CurMap;

	[SerializeField]
	[BindField("bgImage/img_CurMap/btn_BigMap")]
	private Button btn_BigMap;

	[SerializeField]
	[BindField("bgImage/img_CurMap/btn_Quit")]
	private Button btnQuit;

	[SerializeField]
	[BindField("bgImage/img_CurMap/my/CommonRoleAvatar")]
	private SetRoleAvatar commonRoleAvatar;

	[SerializeField]
	[BindField("bgImage/Timeline")]
	private GameObject timeline;

	[SerializeField]
	[BindField("bgImage/Timeline/Text")]
	private Text timelineDesc;

	public bool bigMap;

	private UIMapDragandDrop uiMapDragand;

	private static int gotoMapId;

	private static string miniMapPath;

	private bool bOparateLimit;

	private int nowMapId;

	[SerializeField]
	private Vector3 mimiMapOffset = new Vector3(2f, 6f, 15f);

	private Vector3 vX = new Vector3(-2f, 1f, 0f);

	private Vector3 vY = new Vector3(2f, 1f, 0f);

	private WaitForSeconds wait = new WaitForSeconds(daycostRealTime);

	public static void OpenView(int targetMapId = 0)
	{
		if (!MapManager.HasMiniMap(MapManager.Instance.GetCurrMapId()))
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("MapTip_4"), 0L);
			return;
		}
		if (Singleton<GDataManager>.Instance.playerData.noCanKuaiSuChuanSong == 1)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("MapTip_41"), 0L);
			return;
		}
		gotoMapId = targetMapId;
		UIManager.Instance.OpenUI<UIMap>();
	}

	public static void CloseView()
	{
		gotoMapId = 0;
		UIManager.Instance.CloseUI<UIMap>();
	}

	private void Awake()
	{
		string text = Application.dataPath.Replace('\\', '/');
		text = text.Substring(0, text.LastIndexOf('/'));
		miniMapPath = text + "/Res/Avatar/miniMap/";
		uiMapDragand = base.transform.Find("bgImage/Bg").GetComponent<UIMapDragandDrop>();
		for (int i = 0; i < mapItemsRoot.childCount; i++)
		{
			Transform child = mapItemsRoot.GetChild(i);
			int id = child.name.ToInt();
			m_allMapBtn.Add(ButtonExtension.Get(child));
			UIMapItem component = child.GetComponent<UIMapItem>();
			if (component != null)
			{
				component.SetData(id, delegate
				{
					OnClickAddButton(id);
				}, delegate
				{
					ShowCurMap(bShow: true, id);
				});
			}
			mapItems[id] = component;
			m_closeBtn.onClick.AddListener(delegate
			{
				if (mapList.gameObject.activeInHierarchy)
				{
					OnChangeGamepadUI(isShow: false);
				}
				CloseView();
			});
		}
		btn_BigMap.onClick.AddListener(delegate
		{
			bigMap = true;
			go_CurMap.SetActive(value: false);
			m_closeBtn.gameObject.SetActive(value: true);
			if (MonoSingleton<GameInputManager>.Instance.Controller.type == ControllerType.Joystick)
			{
				OnChangeGamepadUI(isShow: true);
			}
			GameEventManager.Instance.SetSelectGameObject(m_closeBtn.gameObject);
		});
		btnQuit.onClick.RemoveAllListeners();
		btnQuit.onClick.AddListener(CloseView);
	}

	public override void HandleEsc()
	{
		if (!bOparateLimit)
		{
			base.HandleEsc();
			if (mapList.gameObject.activeInHierarchy)
			{
				OnChangeGamepadUI(isShow: false);
			}
			bigMap = false;
			if (!go_CurMap.activeSelf)
			{
				go_CurMap.SetActive(value: true);
				m_closeBtn.gameObject.SetActive(value: false);
				GameEventManager.Instance.SetSelectGameObject(go_CurMap.gameObject);
			}
			else
			{
				CloseView();
			}
		}
	}

	private void OnEnable()
	{
		if (!(MapManager.Instance == null))
		{
			bigMap = false;
			EventSystem.Bind<bool>(EventName.OnChangeGamepadUI, OnChangeGamepadUI);
			int currMapId = MapManager.Instance.GetCurrMapId();
			int parentMapId = MapManager.GetParentMapId(currMapId);
			int mapId = (MapManager.HasMiniMap(currMapId) ? currMapId : parentMapId);
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			commonRoleAvatar.SetData(playerData.avatarData, RoleAvatarShowStrle.HeadFrame_1);
			ShowTimeLine(active: false);
			LimitButton(isInteractable: true);
			if (gotoMapId == 0 || gotoMapId == parentMapId)
			{
				ShowCurMap(bShow: true, mapId);
				m_closeBtn.gameObject.SetActive(value: false);
				Vector3 initFoucsPos = Vector3.zero - GetCityPos(MapManager.Instance.GetCurrMapId());
				uiMapDragand.SetInitFoucsPos(initFoucsPos);
			}
			else
			{
				ShowCurMap(bShow: false, mapId);
				m_closeBtn.gameObject.SetActive(value: true);
				TryGoToMap(gotoMapId);
			}
			if (!bigMap)
			{
				mapList.gameObject.SetActive(value: false);
			}
		}
	}

	private void OnDisable()
	{
		EventSystem.UnBind<bool>(EventName.OnChangeGamepadUI, OnChangeGamepadUI);
	}

	private void OnChangeGamepadUI(bool isShow)
	{
		if (bigMap)
		{
			mapList.gameObject.SetActive(isShow);
		}
	}

	private void ShowCurMap(bool bShow, int mapId)
	{
		bool flag = nowMapId != mapId;
		nowMapId = mapId;
		go_CurMap.SetActive(bShow);
		if (bShow && Singleton<GDataManager>.Instance.dicMapConfig.TryGetValue(nowMapId, out var mapConfig))
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			List<int> list = mapConfig.MiniMapOffset.ToIntList('_');
			if (list.Count == 3)
			{
				mimiMapOffset = new Vector3(list[0], list[1], list[2]);
			}
			if (mapId == MapManager.Instance.GetCurrBigMapId() || (MapManager.HasMiniMap(mapId) && mapId == MapManager.Instance.GetCurrMapId()))
			{
				commonRoleAvatar.gameObject.SetActive(value: true);
				commonRoleAvatar.transform.localPosition = MapToWorld(mapConfig.horizontallyX, mapConfig.VerticallyY, playerData.posX, playerData.posY);
			}
			else
			{
				commonRoleAvatar.gameObject.SetActive(value: false);
			}
			Dictionary<int, HouseData> dicHouseData = Singleton<GDataManager>.Instance.dicHouseData;
			List<HouseData> houses = dicHouseData.Values.Where((HouseData m) => m.mapId == mapId).ToList();
			if (mapId == 16000)
			{
				HouseData houseData = new HouseData();
				houseData.id = 160000;
				houseData.mapId = 16000;
				houseData.point = "35,15";
				houses.Add(houseData);
			}
			m_myHouse.transform.SimplePool(houses.Count, delegate(Transform tran, int index)
			{
				HouseData houseData2 = houses[index];
				bool flag2 = playerData.houseIdList != null && playerData.houseIdList.Contains(houseData2.id);
				if (houseData2.id == 160000)
				{
					flag2 = playerData.GetFinisthTask(160001004L) != null || (playerData.GetFinisthTask(160001001L) != null && playerData.IsTaskClose(160001002L) && playerData.IsTaskClose(160001003L));
				}
				Point point = FunTool.GetPoint(houseData2.point);
				tran.localPosition = MapToWorld(mapConfig.horizontallyX, mapConfig.VerticallyY, point.X, point.Y);
				tran.SetUIGray(!flag2);
				CommonTips obj = tran.GetComponent<CommonTips>() ?? tran.AddComponent<CommonTips>();
				obj.AddEventTrigger = true;
				TipsShowContect uiData = new TipsShowContect
				{
					isYanChiShow = false,
					m_title = Singleton<LanguageManager>.Instance.GetTextByKey("MapTip_HouseTitle"),
					m_content = Singleton<LanguageManager>.Instance.GetTextByKey(flag2 ? "MapTip_HouseTip_Own" : "MapTip_HouseTip"),
					tipTriggerDelayTime = 2f
				};
				obj.SetUiData(uiData);
			});
			List<MapDungeonEntryData> dungeonDatas = new List<MapDungeonEntryData>();
			foreach (MapDungeonEntryData value in Singleton<GDataManager>.Instance.dictMapDungeonEntryData.Values)
			{
				if (value.mapId == nowMapId)
				{
					dungeonDatas.Add(value);
				}
			}
			m_dungeons.transform.SimplePool(dungeonDatas.Count, delegate(Transform tran, int index)
			{
				MapDungeonEntryData mapDungeonEntryData = dungeonDatas[index];
				Point point = FunTool.GetPoint(mapDungeonEntryData.mapPosStr);
				tran.localPosition = MapToWorld(mapConfig.horizontallyX, mapConfig.VerticallyY, point.X, point.Y);
				CommonTips obj = tran.GetComponent<CommonTips>() ?? tran.AddComponent<CommonTips>();
				obj.AddEventTrigger = true;
				TipsShowContect uiData = new TipsShowContect
				{
					isYanChiShow = false,
					m_title = mapDungeonEntryData.nameOnMap,
					m_content = mapDungeonEntryData.descOnMap,
					tipTriggerDelayTime = 2f
				};
				obj.SetUiData(uiData);
			});
		}
		if (flag && MapManager.HasMiniMap(mapId))
		{
			string url = miniMapPath + $"{mapId}.jpg";
			if (WordManager.Singleton.Open)
			{
				url = miniMapPath + $"{mapId}_en.jpg";
			}
			HttpUtil.Instance.LoadSprite(url, delegate(Sprite s)
			{
				img_CurMap.sprite = s;
			});
		}
	}

	private Vector3 MapToWorld(int m, int n, float i, float j)
	{
		if (m <= 0 || n <= 0)
		{
			return Vector3.zero;
		}
		float num = (float)Screen.height / ((float)(2 * n) + mimiMapOffset.z);
		return new Vector3((float)Screen.width * 0.5f + num * mimiMapOffset.x, num * mimiMapOffset.y, 0f) + vX * num * i + vY * num * j;
	}

	private void LimitButton(bool isInteractable)
	{
		bOparateLimit = !isInteractable;
		foreach (ButtonExtension item in m_allMapBtn)
		{
			item.enabled = isInteractable;
		}
		m_closeBtn.gameObject.SetActive(isInteractable);
	}

	private void OnClickAddButton(int index)
	{
		int item = 13000;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_allMapId != null)
		{
			if (!playerData.m_allMapId.Contains(item))
			{
				UIManager.Instance.ShowGetItemAddToList(null, "前往承安镇后开启地图传送功能", 0L);
				return;
			}
			bool flag = !GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty;
			if (GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask)
			{
				flag = false;
			}
			if (!flag)
			{
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("DisableMapTransfer");
				UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			}
			else
			{
				TryGoToMap(index);
			}
		}
		else
		{
			UIManager.Instance.ShowGetItemAddToList(null, "前往承安镇后开启地图传送功能", 0L);
		}
	}

	private void TryGoToMap(int mapId)
	{
		MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(mapId);
		if (mapConfigById != null)
		{
			int item = MapManager.GetTravelTimeBetweenMaps(MapManager.Instance.GetCurrBigMapId(), mapId).Item1;
			UITip uITip = UIManager.Instance.ShowUI<UITip>();
			string content = (WordManager.Singleton.Open ? $"Move to{mapConfigById.地图名称}(need {item} day)?" : $"是否快速移动至{mapConfigById.地图名称}(约需要{item}天)?");
			uITip.ShowTip("提示", content, delegate
			{
				GoToMap(mapId);
			}, null, hideCancelBtn: false, isUp: false, m_closeBtn.gameObject, m_closeBtn.gameObject);
		}
	}

	private void GoToMap(int mapId)
	{
		int currBigMapId = MapManager.Instance.GetCurrBigMapId();
		LimitButton(isInteractable: false);
		try
		{
			(int, List<int>) travelTimeBetweenMaps = MapManager.GetTravelTimeBetweenMaps(currBigMapId, mapId);
			int costDay = travelTimeBetweenMaps.Item1;
			List<int> item = travelTimeBetweenMaps.Item2;
			Point pos = NpcActionUtil.GetTransferPoint(mapId, currBigMapId);
			Vector3 initFoucsPos = Vector3.zero - (GetCityPos(currBigMapId) + GetCityPos(mapId)) * 0.5f;
			uiMapDragand.SetInitFoucsPos(initFoucsPos);
			uiMapPath.StartDrawPath(currBigMapId, mapId, item, costDay, delegate
			{
				CloseView();
				GameManager.Instance.StartLoading();
				GameManager.Instance.GoToMapPos(mapId, pos.X, pos.Y, delegate
				{
					WorldTime.BoostEvolve(costDay * 12);
				});
			});
			ShowTimeLine(active: true, costDay);
		}
		catch (Exception ex)
		{
			LimitButton(isInteractable: true);
			Debug.LogError("GoToMap error.  \nmsg:" + ex.Message + " ");
		}
	}

	public Vector3 GetCityPos(int mapId)
	{
		mapId = (MapManager.HasMiniMap(mapId) ? mapId : MapManager.GetParentMapId(mapId));
		return mapItems[mapId].transform.localPosition;
	}

	private void ShowTimeLine(bool active, int costDay = 0)
	{
		timeline.gameObject.SetActive(active);
		if (active && costDay > 0)
		{
			StartCoroutine(UpdateTimeline(costDay));
		}
	}

	private IEnumerator UpdateTimeline(int costDay)
	{
		long time_start = WorldTime.CurrTime;
		for (int i = 0; i < costDay; i++)
		{
			long time = time_start + i * WorldTime.Standard_day;
			if (WordManager.Singleton.Open)
			{
				timelineDesc.text = $"{WorldTime.GetTimeString(time)}     need: {costDay - i} day";
			}
			else
			{
				timelineDesc.text = $"{WorldTime.GetTimeString(time)}     行程还剩:{costDay - i}天";
			}
			yield return wait;
		}
	}
}
