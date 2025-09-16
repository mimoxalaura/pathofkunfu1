using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using ActionFrame.Runtime;
using Cysharp.Threading.Tasks;
using Gamepad;
using GProject.Data;
using IEvent;
using Lean.Touch;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
	public static GameManager Instance;

	[HideInInspector]
	public int monsterTeam;

	[HideInInspector]
	public int battleSceneId;

	private bool isOnTalk;

	[HideInInspector]
	public GameObject _gameObject;

	[HideInInspector]
	public Transform _transform;

	[SerializeField]
	public Transform transMapPos;

	[SerializeField]
	public Texture2D cursorTexture;

	[SerializeField]
	public Texture2D cursorTexture2;

	[SerializeField]
	private GameObject objGuide;

	[SerializeField]
	private Transform effectTran;

	private long serverTime;

	private float realtimeAtStartup;

	private DateTime dateTimeStart;

	private LeanTouch leanTouch;

	[HideInInspector]
	public bool IsOnEndBattle;

	[HideInInspector]
	public bool isOverScreen;

	[HideInInspector]
	public bool HasOpenUIMain;

	[HideInInspector]
	public bool m_canGoGame;

	private Dictionary<string, GameObject> effectObjList = new Dictionary<string, GameObject>();

	public bool IsGameOver;

	public BetShopConfigData betShopConfigData;

	public Vector3 tragerPos = Vector3.zero;

	public bool canOutTalk;

	private float preTime;

	[HideInInspector]
	public int currentMapId = -1;

	[HideInInspector]
	public int posX;

	[HideInInspector]
	public int posY;

	private const string MapSceneName = "Map";

	private WaitUntil waitUntil;

	private int loadingMapId = -1;

	[HideInInspector]
	public List<BattleData> listBattleData;

	private object input;

	internal bool isTestBattle;

	internal float animationSpeed = 1f;

	public static bool IsFirstMakeRole = false;

	public static bool IsFirstEnterGame = true;

	public static bool IsOnGamePlay = false;

	public static bool IsFirstLoading = true;

	public bool IsPointOnUI => UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();

	public bool IsOnTalk
	{
		get
		{
			return isOnTalk;
		}
		set
		{
			isOnTalk = value;
			if (isOnTalk && MapManager.Instance != null && MapManager.Instance.Player != null)
			{
				MapManager.Instance.Player.StopMove();
			}
		}
	}

	public void SetServerTime(long _serverTime)
	{
		serverTime = _serverTime;
		realtimeAtStartup = Time.realtimeSinceStartup;
		dateTimeStart = TimeUtil.GetDateTimeByMilliseconds(serverTime);
		UnityEngine.Random.InitState((int)(_serverTime / 1000));
	}

	public void RandomSetSeedBySystemTime()
	{
		UnityEngine.Random.InitState((int)(Time.realtimeSinceStartup * 1000f));
	}

	public void RandomSetSeed(int seed)
	{
		UnityEngine.Random.InitState(seed);
	}

	public void AddSeedRandom()
	{
		int seed = UnityEngine.Random.seed + 1;
		RandomSetSeed(seed);
	}

	public long GetCurrentServerTime()
	{
		return serverTime + (long)((Time.realtimeSinceStartup - realtimeAtStartup) * 1000f);
	}

	public DateTime GetCurrentServerDateTime()
	{
		return dateTimeStart.AddSeconds(Time.realtimeSinceStartup - realtimeAtStartup);
	}

	private void AddAllMonoManager()
	{
		(GetComponent<FPSManager>() ?? _gameObject.AddComponent<FPSManager>()).enabled = true;
	}

	private void Awake()
	{
		if (DebugManager.instance != null)
		{
			DebugManager.instance.enableRuntimeUI = false;
		}
		CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
		CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
		Instance = this;
		_transform = base.transform;
		_gameObject = base.gameObject;
		AddAllMonoManager();
		if (objGuide != null)
		{
			objGuide.SetActive(value: true);
		}
		Application.runInBackground = true;
		Debug.unityLogger.logEnabled = true;
		Screen.sleepTimeout = -1;
		LogTool.TLog("操作系统: " + SystemInfo.operatingSystem);
		Debug.Log($"系统语言: {Application.systemLanguage}");
		Debug.Log("设备模型: " + SystemInfo.deviceModel);
		Debug.Log("设备名称: " + SystemInfo.deviceName);
		Debug.Log($"设备类型: {SystemInfo.deviceType}");
		Debug.Log("设备唯一ID: " + SystemInfo.deviceUniqueIdentifier);
		Debug.Log($"系统内存大小：{SystemInfo.systemMemorySize}MB");
		Debug.Log($"shaderLv：{SystemInfo.graphicsShaderLevel}");
		Debug.Log("处理器类型: " + SystemInfo.processorType);
		Debug.Log($"处理器数量: {SystemInfo.processorCount}");
		Debug.Log($"处理器频率: {SystemInfo.processorFrequency} MHz");
		Debug.Log("显卡名称: " + SystemInfo.graphicsDeviceName);
		Debug.Log("显卡厂商: " + SystemInfo.graphicsDeviceVendor);
		Debug.Log($"显卡显存: {SystemInfo.graphicsMemorySize} MB");
		Debug.Log($"显卡API: {SystemInfo.graphicsDeviceType}");
		Debug.Log("显卡驱动版本: " + SystemInfo.graphicsDeviceVersion);
		Debug.Log($"最大纹理尺寸: {SystemInfo.maxTextureSize}");
	}

	private void OnDestroy()
	{
		GamePlaySingleton<GuideManager>.Instance.Destroy();
		Instance = null;
	}

	private IEnumerator Start()
	{
		preTime = Time.realtimeSinceStartup;
		Debug.Log("++预加载登录所依赖的必要配置 - 开始->>");
		Singleton<GDataManager>.Instance.PreLoadConfData_Must();
		while (!Singleton<GDataManager>.Instance.LoadMustResData())
		{
			yield return null;
		}
		Debug.Log("++预加载登录所依赖的必要配置 - 结束<<-");
		UIManager.Instance.ShowUI<UILogin>();
		leanTouch = _gameObject.AddComponent<LeanTouch>();
		if (IsFirstEnterGame)
		{
			Singleton<GDataManager>.Instance.LoadData();
		}
	}

	private void OnEnable()
	{
		LeanTouch.OnFingerDown += HandleOnFingerDown;
	}

	private void OnDisable()
	{
		LeanTouch.OnFingerDown -= HandleOnFingerDown;
	}

	public void SetCursor(int style)
	{
		if (style == 1)
		{
			Cursor.SetCursor(cursorTexture, Vector2.zero, CursorMode.Auto);
		}
		else
		{
			Cursor.SetCursor(cursorTexture2, Vector2.zero, CursorMode.Auto);
		}
	}

	public void FireClickHander(GameObject gameObject)
	{
		tragerPos = Vector3.zero;
		canOutTalk = false;
		tragerPos = gameObject.transform.position;
		if (Singleton<PlayerDataManager>.Instance.IsOneFangGe(gameObject.transform))
		{
			canOutTalk = false;
			IEvent.EventSystem.Fire(EventName.ClickHandlerObj, gameObject);
		}
		else
		{
			canOutTalk = true;
			IEvent.EventSystem.Fire(EventName.ClickHandlerObjYc, gameObject);
		}
	}

	private void HandleOnFingerDown(LeanFinger finger)
	{
		IEvent.EventSystem.Fire(EventName.OnFingerDown, finger);
		if (IsPointOnUI)
		{
			return;
		}
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		bool flag = uI != null && !uI.GetIsTalkIng() && !UIManager.Instance.HaveOpenUI("UISystemMenu") && !UIManager.Instance.HaveOpenUI("UIGetItemAward");
		if (!UIManager.Instance.IsOpenPopWin("TouchOutPopWin") && flag)
		{
			if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo))
			{
				FireClickHander(hitInfo.collider.gameObject);
			}
			else
			{
				tragerPos = Vector3.zero;
				canOutTalk = false;
			}
		}
		if (LeanTouch.Fingers.Count <= 2 && MapManager.Instance != null)
		{
			MapManager.Instance.OnClickRun();
		}
	}

	public void LoadMainSence(Action callback)
	{
		this.DelayLoadScene(0f, "Map", callback);
	}

	private void LoadMap(int mapID, int x, int y, Action callback)
	{
		if (currentMapId == mapID)
		{
			callback?.Invoke();
		}
		else if (MapManager.Instance == null)
		{
			Debug.LogError("LoadMap error");
		}
		else
		{
			MapManager.Instance.SendToMapPos(mapID, x, y, callback);
		}
	}

	private IEnumerator SendToMap(int mapID, int x, int y, Action callback)
	{
		if (waitUntil == null)
		{
			waitUntil = new WaitUntil(() => Singleton<GDataManager>.Instance.IsDataLoadOver());
		}
		yield return waitUntil;
		yield return null;
		while (MapManager.Instance == null)
		{
			yield return null;
		}
		MapManager.Instance.SendToMapPos(mapID, x, y, callback);
	}

	public void SetPlayerPos(int x, int y, Action callback)
	{
		if (!(MapManager.Instance == null))
		{
			posX = x;
			posY = y;
			MapManager.Instance.SendToPos(x, y, callback);
		}
	}

	public int GetLoadingMapId()
	{
		return loadingMapId;
	}

	public bool IsLoadingMap()
	{
		return loadingMapId != -1;
	}

	public void GoToMapPos(int mapID, int x, int y, Action callback, bool showLoadingView = false)
	{
		if (mapID == loadingMapId)
		{
			return;
		}
		if ((bool)MapManager.Instance)
		{
			Rectangle mapRectangle = MapManager.Instance.GetMapRectangle(mapID);
			Point pt = new Point(x, y);
			if (!mapRectangle.Contains(pt))
			{
				Debug.LogError($"GoToMapPos 出界, mapId:{mapID}  point:[{x},{y}]");
				pt = MapManager.GetMapDefaultPoint(mapID);
				x = pt.X;
				y = pt.Y;
			}
		}
		if (currentMapId == mapID)
		{
			SetPlayerPos(x, y, callback);
			return;
		}
		m_canGoGame = false;
		loadingMapId = mapID;
		MonoSingleton<GameInputManager>.Instance.SetCursor(1);
		Singleton<NpcManager>.Instance.ClearNpcListByFistGoMap();
		IEvent.EventSystem.Fire(EventName.OnBeginLoadMap, mapID, x, y);
		GameObject oldMapObj = null;
		if ((bool)MapManager.Instance && (bool)MapManager.Instance.curretMapView)
		{
			oldMapObj = MapManager.Instance.curretMapView.gameObject;
		}
		bool needReload = MapManager.NeedShowLoadingToMap(mapID);
		Action showLoadingAction = delegate
		{
			if (showLoadingView && needReload)
			{
				StartLoading();
			}
			_ = needReload;
			if (oldMapObj != null)
			{
				UnityEngine.Object.Destroy(oldMapObj);
			}
		};
		Action loadMapAction = delegate
		{
			LoadMap(mapID, x, y, delegate
			{
				currentMapId = mapID;
				loadingMapId = -1;
				callback?.Invoke();
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				playerData.mapId = mapID;
				playerData.posX = x;
				playerData.posY = y;
				IEvent.EventSystem.Fire(EventName.OnEndLoadMap, mapID, x, y);
				IEvent.EventSystem.Fire(EventName.OnUpDataTouch);
				m_canGoGame = true;
			});
		};
		if (MapManager.Instance != null && MapManager.Instance.curretMapView != null)
		{
			MapManager.Instance.LightToBlackAll(0.5f, delegate
			{
				showLoadingAction?.Invoke();
				loadMapAction?.Invoke();
			});
		}
		else
		{
			showLoadingAction?.Invoke();
			loadMapAction?.Invoke();
		}
	}

	public void SetListBattleData(List<BattleData> _listBattleData, int _monsterTeamId, int battleSceneId)
	{
		listBattleData = _listBattleData;
		monsterTeam = _monsterTeamId;
		this.battleSceneId = battleSceneId;
	}

	private void LateUpdate()
	{
		int num = (int)(Time.unscaledTime - preTime);
		if (num > 0)
		{
			preTime = Time.unscaledTime;
			num = Mathf.Min(num, 3);
			while (num > 0)
			{
				num--;
				if (Singleton<GDataManager>.Instance.playerData != null)
				{
					Singleton<GDataManager>.Instance.playerData.UpdateSecond();
				}
				IEvent.EventSystem.Fire(EventName.SecondUpdate);
			}
		}
		if (Input.mousePosition.x >= 0f && Input.mousePosition.x <= (float)Screen.width && Input.mousePosition.y >= 0f && Input.mousePosition.y <= (float)Screen.height)
		{
			if (isOverScreen)
			{
				IsOnEndBattle = false;
				isOverScreen = false;
			}
		}
		else
		{
			IsOnEndBattle = true;
			isOverScreen = true;
		}
		if (Input.GetKeyDown(KeyCode.Mouse0))
		{
			UIMain uI = UIManager.Instance.GetUI<UIMain>();
			if (uI != null && uI.RoleInZhuMap())
			{
				SoundManager.Instance.PlaySoundOnOjbect(_gameObject, "12002");
			}
		}
	}

	public void SetBgEffectState(string effectName, bool isShow, bool reMove = false)
	{
		if (reMove)
		{
			if (effectObjList.ContainsKey(effectName) && effectObjList[effectName] != null)
			{
				UnityEngine.Object.Destroy(effectObjList[effectName]);
				effectObjList.Remove(effectName);
			}
		}
		else if (isShow)
		{
			if (effectObjList.ContainsKey(effectName))
			{
				effectObjList[effectName].SetActive(value: true);
				return;
			}
			GameObject value = MonoSingleton<ResManager>.Instance.InstantiateObjByName(effectTran, effectName);
			effectObjList[effectName] = value;
		}
		else if (effectObjList.ContainsKey(effectName))
		{
			effectObjList[effectName].SetActive(value: false);
		}
	}

	public GameObject GetBgEffectState(string effectName)
	{
		effectObjList.TryGetValue(effectName, out var value);
		return value;
	}

	public void OnResetGame()
	{
		Time.timeScale = 1f;
		currentMapId = -1;
		IsOnGamePlay = false;
		IsFirstLoading = true;
		isOnTalk = false;
		IsOnEndBattle = false;
		IsGameOver = false;
		WorldTime.ResetTime();
		MonoSingleton<GamePlayManager>.Instance.OnReSetGame();
		IEvent.EventSystem.Fire(EventName.OnReSetGame);
	}

	public async UniTask<bool> EnterGame(Func<PlayerData> playerDataHandler, bool isFirstMakeRole = false)
	{
		LogTool.TLog($"++EnterGame： Start, IsFirstMakeRole:{isFirstMakeRole},IsFirstEnterGame:{IsFirstEnterGame}");
		IsFirstMakeRole = isFirstMakeRole;
		LogTool.TLog("++EnterGame： StartLoading");
		StartLoading(isFirstMakeRole);
		await UniTask.WaitUntil(() => Singleton<GDataManager>.Instance.LoadAllResData());
		if (IsFirstEnterGame)
		{
			LogTool.TLog("++EnterGame： LoadAllResData Finish");
		}
		PlayerData playerData = playerDataHandler();
		if (playerData == null)
		{
			return false;
		}
		LogTool.TLog("++EnterGame： playerDataHandler Finish");
		if (!IsFirstEnterGame)
		{
			OnResetGame();
		}
		LogTool.TLog("++EnterGame： OnResetGame Finish");
		await UniTask.DelayFrame(1);
		Singleton<GDataManager>.Instance.playerData = playerData;
		InitPlayData.IntItVersionData(playerData);
		Singleton<GDataManager>.Instance.playerData.AutoLearnDefaultSkill();
		if (isFirstMakeRole)
		{
			InitPlayData.ExtraForNewPlayerData(playerData);
		}
		LogTool.TLog("++EnterGame： InitPlayData Finish");
		IsOnGamePlay = true;
		m_canGoGame = false;
		MonoSingleton<GamePlayManager>.Instance.OnEnterGame();
		LogTool.TLog("++EnterGame：  GamePlayManager Enter Finish");
		if (isFirstMakeRole)
		{
			GamePlaySingleton<WorldEvolutionManager>.Instance.GoWorldEvolution();
			LogTool.TLog("++EnterGame：  GoWorldEvolution Finish");
		}
		UIManager.Instance.OpenUIMain(isFirstMakeRole);
		LogTool.TLog("++EnterGame： OpenUIMain");
		GotoMainScene(isFirstMakeRole);
		LogTool.TLog("++EnterGame： GotoMainScene");
		IEvent.EventSystem.Fire(EventName.OnEnterGame, IsFirstEnterGame);
		IsFirstEnterGame = false;
		LogTool.TLog("++EnterGame： End");
		return true;
	}

	private async UniTask LoadIngBar(bool isFirstMakeRole = false)
	{
		int barMaxNum = 100;
		int flashNum = 1;
		float gdataLoaded_start = Singleton<GDataManager>.Instance.GetResDataLoadingProcess();
		int gdataWeight = (int)(10f * (1f - gdataLoaded_start));
		int barNowNum;
		while (!Singleton<GDataManager>.Instance.LoadAllResData())
		{
			await UniTask.Yield();
			float num = (Singleton<GDataManager>.Instance.GetResDataLoadingProcess() - gdataLoaded_start) / (1f - gdataLoaded_start);
			barNowNum = (int)((float)gdataWeight * num);
			IEvent.EventSystem.Fire(EventName.OnLoadingValue, (float)barNowNum * 1f / (float)barMaxNum);
		}
		barNowNum = gdataWeight;
		do
		{
			barNowNum += flashNum;
			IEvent.EventSystem.Fire(EventName.OnLoadingValue, (float)barNowNum * 1f / (float)barMaxNum);
			if (barNowNum > 90)
			{
				if (m_canGoGame)
				{
					flashNum = 2;
				}
				else
				{
					barNowNum = 90;
				}
			}
			await UniTask.Yield();
		}
		while (barNowNum < barMaxNum);
		IsFirstLoading = false;
		IEvent.EventSystem.Fire(EventName.OnCloseLoading);
	}

	public void StartLoading(bool isFirstMakeRole = false)
	{
		UIManager.Instance.OpenUI<UILoading>();
		LoadIngBar().Forget();
	}

	private void GotoMainScene(bool isFirstMakeRole = false)
	{
		Instance.LoadMainSence(delegate
		{
			GetServerTime(isFirstMakeRole);
		});
	}

	private void GetServerTime(bool isFirstMakeRole = false)
	{
		Instance.SetServerTime(TimeTool.Now());
		_GotoMainScene(isFirstMakeRole);
	}

	private void _GotoMainScene(bool isFirstMakeRole = false)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		UIManager.Instance.CloseUI<UIGameLiChangSelect>();
		UIManager.Instance.CloseUI<UIGameInbornSelect>();
		UIManager.Instance.CloseUI<UIGameLvSelect>();
		UIManager.Instance.CloseUI<UIGameLvSelect2>();
		UIManager.Instance.CloseUI<UICreateRole>();
		UIManager.Instance.CloseUI<UILogin>();
		if (playerData.mapId != 0)
		{
			if (playerData.mapId < 1)
			{
				playerData.mapId = 12000;
			}
			Instance.GoToMapPos(playerData.mapId, playerData.posX, playerData.posY, delegate
			{
				WorldTime.StartTime();
				Singleton<RandomBoxManager>.Instance.Init();
				m_canGoGame = true;
			});
			return;
		}
		playerData.mapId = 12000;
		playerData.posX = 10;
		playerData.posY = 14;
		foreach (KeyValuePair<int, MapConfig> item in Singleton<GDataManager>.Instance.dicMapConfig)
		{
			if (item.Value.地图ID == playerData.mapId)
			{
				List<int> list = null;
				list = list.GetNumList(item.Value.reborn, ',');
				if (list.Count >= 3)
				{
					playerData.posX = list[1];
					playerData.posY = list[2];
				}
				break;
			}
		}
		Instance.GoToMapPos(playerData.mapId, playerData.posX, playerData.posY, delegate
		{
			WorldTime.StartTime();
			Singleton<RandomBoxManager>.Instance.Init();
			m_canGoGame = true;
		});
	}
}
