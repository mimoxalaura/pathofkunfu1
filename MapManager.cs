using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Cinemachine;
using DG.Tweening;
using Gamepad.Fly;
using GMap;
using GProject;
using GProject.Data;
using IEvent;
using Lean.Touch;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MapManager : MonoBehaviour
{
	public static MapManager Instance;

	[SerializeField]
	public Material material;

	[SerializeField]
	public Material highLight;

	[SerializeField]
	public Material outline;

	[SerializeField]
	public Transform _transSelectTile;

	[SerializeField]
	public DOTweenAnimation selectTileAnimation;

	[SerializeField]
	public Transform _transSelectTileBlock;

	[SerializeField]
	public DOTweenAnimation selectTileAnimationBlock;

	[SerializeField]
	private Transform[] tilesPrefab;

	[SerializeField]
	private Transform[] lightPrefab;

	public int tileWidth = 240;

	public int tileHeight = 120;

	public MapView curretMapView;

	private static float worldWidth = 1f;

	private static float worldHeight = 0.5f;

	private static float halfWidth = worldWidth * 0.5f;

	private static float halfHeight = worldHeight * 0.5f;

	[SerializeField]
	public Role Player;

	public static bool CanPlayerRun = true;

	[HideInInspector]
	public Transform _transform;

	private Transform _tran_npcRoot;

	[SerializeField]
	public CinemachineVirtualCamera cinemachineVirtualCamera;

	[SerializeField]
	public CinemachineVirtualCamera shakeCameraLv1;

	[SerializeField]
	public CinemachineVirtualCamera shakeCameraLv2;

	[SerializeField]
	public CinemachineVirtualCamera shakeCameraLv3;

	[SerializeField]
	public Camera mapCamera;

	[HideInInspector]
	public GameObject _objCinemachine;

	[SerializeField]
	public Transform _transSend;

	public Queue<Transform> queueTransSendNoUse = new Queue<Transform>();

	[SerializeField]
	public Light2D lightGlobal;

	[SerializeField]
	public GameObject[] objRain;

	[SerializeField]
	public GameObject objClound;

	[HideInInspector]
	public SpriteRenderer objRainSpriteRenderer;

	[SerializeField]
	private UnityEngine.EventSystems.EventSystem eventSystem;

	[SerializeField]
	public Transform _transTouchObj;

	[SerializeField]
	public GameObject obiGuide;

	[SerializeField]
	public Transform transGuideTile;

	[SerializeField]
	public GameObject objZonghuo;

	private GameObject mapShuiObj;

	public int ManhattanDisOnCurrCameraSize = 12;

	private GProject.Data.WeatherType weatherType;

	[HideInInspector]
	public SpriteRenderer objCloundSpriteRenderer;

	[HideInInspector]
	public MapData mapData;

	[HideInInspector]
	public string mapPath;

	[HideInInspector]
	public string imagePath;

	[SerializeField]
	public Transform _transFly;

	public static float cameraSize_min;

	public static float cameraSize_max;

	private int index1;

	private int index2;

	private TileView guideTileView;

	private Dictionary<int, MapData> tempMapDatas = new Dictionary<int, MapData>();

	private IEnumerable<Point> _obstaclePoints;

	[HideInInspector]
	public int mapId;

	private Dictionary<int, MapView> mapViewCache = new Dictionary<int, MapView>();

	public bool noUseMapCache;

	private Sprite sprite;

	[SerializeField]
	private Image image;

	private bool isSendToMapPos;

	private Action callbackSendToMapPos;

	private Point sendPoint;

	private static UnityEngine.Color color_day = UnityEngine.Color.white;

	private static UnityEngine.Color color_night = new UnityEngine.Color(0.2f, 0.28f, 0.4f);

	private static UnityEngine.Color color_dusk = new UnityEngine.Color(0.9f, 0.67f, 0.538f);

	private static UnityEngine.Color color_morning = new UnityEngine.Color(0.3843137f, 0.5843138f, 0.7960784f);

	private Tweener tweener;

	public TileType selectTileType = TileType.Block;

	private bool isOpenClickMap;

	private bool isDragMap;

	private bool isDragMap2;

	private bool isDragLight;

	private bool isRunning;

	private bool isDragPrelayer;

	private bool isSelectPrelayer;

	public bool isOnEditingTile;

	public Vector3 startPos;

	public Vector3 endPos;

	private float OrthographicSize;

	public bool IsShowFlyChoose;

	public bool IsFlying;

	public float TargetCamSize = 2.5f;

	public float LastCamSize;

	public float CamSize_Delta;

	public float CamSize_Input;

	public float CamSize_Speed = 0.2f;

	public float CamSize_Accel = 0.2f;

	public float CamSize_SpeedMax = 0.8f;

	public float CamSize_SpeedSpan = 16f;

	public float CamSize_LerpSmoonth = 0.08f;

	public float CamSize_StopError = 0.001f;

	private GameObject PlayerObj;

	private bool pauseRun;

	private List<TileView> listTilesCanFly;

	private IEnumerable<Point> tempObstacles;

	public float strengthCostOfFly = 10f;

	public float strengthCanFlyMin = 10f;

	private float passedTime;

	[HideInInspector]
	public LightItem selectlightItem;

	private bool IsDragImageSelectlightItem;

	public Transform tran_npcRoot
	{
		get
		{
			if (null == _tran_npcRoot)
			{
				_tran_npcRoot = new GameObject("NpcRoot").transform;
				_tran_npcRoot.SetParent(base.transform, worldPositionStays: false);
				_tran_npcRoot.localPosition = Vector3.zero;
			}
			return _tran_npcRoot;
		}
	}

	public bool IsOpenClickMap
	{
		get
		{
			return isOpenClickMap;
		}
		set
		{
			isOpenClickMap = value;
			selectTileType = TileType.Block;
			if (isOpenClickMap)
			{
				IsDragMap = false;
				IsDragMap2 = false;
				IsDragPrelayer = false;
				IsDragLight = false;
			}
		}
	}

	public bool IsDragMap
	{
		get
		{
			return isDragMap;
		}
		set
		{
			isDragMap = value;
			if (isDragMap)
			{
				IsOpenClickMap = false;
				IsDragMap2 = false;
				IsDragPrelayer = false;
				IsDragLight = false;
				SetCameraFollow(show: false);
			}
		}
	}

	public bool IsDragMap2
	{
		get
		{
			return isDragMap2;
		}
		set
		{
			isDragMap2 = value;
			if (isDragMap2)
			{
				IsOpenClickMap = false;
				IsDragMap = false;
				IsDragPrelayer = false;
				IsDragLight = false;
				SetCameraFollow(show: false);
			}
		}
	}

	public bool IsDragLight
	{
		get
		{
			return isDragLight;
		}
		set
		{
			isDragLight = value;
			if (isDragLight)
			{
				IsOpenClickMap = false;
				IsDragMap2 = false;
				IsDragMap = false;
				IsDragPrelayer = false;
			}
		}
	}

	public bool IsDragPrelayer
	{
		get
		{
			return isDragPrelayer;
		}
		set
		{
			isDragPrelayer = value;
			if (isDragPrelayer)
			{
				IsOpenClickMap = false;
				IsDragMap2 = false;
				IsDragMap = false;
				IsSelectPrelayer = false;
			}
		}
	}

	public bool IsSelectPrelayer
	{
		get
		{
			return isSelectPrelayer;
		}
		set
		{
			isSelectPrelayer = value;
			if (isSelectPrelayer)
			{
				IsOpenClickMap = false;
				IsDragMap2 = false;
				IsDragMap = false;
				IsDragPrelayer = false;
			}
		}
	}

	public bool IsRunning
	{
		get
		{
			return isRunning;
		}
		set
		{
			isRunning = value;
			if (isRunning)
			{
				IsOpenClickMap = false;
				IsDragMap = false;
			}
		}
	}

	public bool IsOnEditingTile
	{
		get
		{
			return isOnEditingTile;
		}
		set
		{
			isOnEditingTile = value;
			if (isOnEditingTile)
			{
				IsOpenClickMap = false;
				IsDragMap = false;
				if (IsRunning)
				{
					Run();
				}
			}
		}
	}

	public bool PauseRun => pauseRun;

	public void EnableEventSystem(bool enable)
	{
		if (eventSystem != null)
		{
			eventSystem.enabled = enable;
		}
	}

	public GProject.Data.WeatherType GetWeatherType()
	{
		return weatherType;
	}

	public void SetWeatherType(GProject.Data.WeatherType _weatherType, long endTime = -1L)
	{
		Singleton<GDataManager>.Instance.playerData.weatherEndTime = ((endTime == -1) ? (WorldTime.CurrTime + 120) : endTime);
		Singleton<GDataManager>.Instance.playerData.weather = _weatherType;
		UpdateWeatherShow(_weatherType);
	}

	public void UpdateWeatherShow(GProject.Data.WeatherType _weatherType)
	{
		if (weatherType != _weatherType)
		{
			weatherType = _weatherType;
			switch (weatherType)
			{
			case GProject.Data.WeatherType.晴天:
				IEvent.EventSystem.Fire(EventName.UpdateWeather, GProject.Data.WeatherType.晴天);
				break;
			case GProject.Data.WeatherType.雨天:
				IEvent.EventSystem.Fire(EventName.UpdateWeather, GProject.Data.WeatherType.雨天);
				break;
			case GProject.Data.WeatherType.雷雨天:
				IEvent.EventSystem.Fire(EventName.UpdateWeather, GProject.Data.WeatherType.雷雨天);
				break;
			case GProject.Data.WeatherType.雪天:
				IEvent.EventSystem.Fire(EventName.UpdateWeather, GProject.Data.WeatherType.雪天);
				break;
			case GProject.Data.WeatherType.雾天:
				IEvent.EventSystem.Fire(EventName.UpdateWeather, GProject.Data.WeatherType.雾天);
				break;
			}
		}
	}

	public void SetRain(bool active)
	{
		IEvent.EventSystem.Fire(EventName.OnShowRain, active);
	}

	public void SetClound(bool active)
	{
		objClound.SetActive(active);
		if (active && curretMapView != null)
		{
			float num = 1f;
			float num2 = 1f;
			if (curretMapView.mapData != null)
			{
				num = curretMapView.mapData.ImageWidth;
				num2 = curretMapView.mapData.ImageHeight;
			}
			else if (curretMapView.spriteRenderer != null)
			{
				Rect rect = curretMapView.spriteRenderer.sprite.rect;
				num = rect.width;
				num2 = rect.height;
			}
			if (objCloundSpriteRenderer == null)
			{
				objCloundSpriteRenderer = objClound.GetComponent<SpriteRenderer>();
			}
			Rect rect2 = objCloundSpriteRenderer.sprite.rect;
			float num3 = rect2.width / num;
			float num4 = rect2.height / num2;
			_ = curretMapView._transformMap.localScale;
			objClound.transform.localPosition = Vector3.zero;
			objClound.transform.localScale = new Vector3(1f / num3, 1f / num4);
			objClound.transform.SetParent(curretMapView._transformMap, worldPositionStays: false);
		}
		else
		{
			objClound.transform.SetParent(_transform, worldPositionStays: false);
		}
	}

	private void Awake()
	{
		Instance = this;
		_transform = base.transform;
		Application.runInBackground = true;
		Screen.sleepTimeout = -1;
		if (cinemachineVirtualCamera != null)
		{
			_objCinemachine = cinemachineVirtualCamera.gameObject;
		}
		if (obiGuide != null)
		{
			obiGuide.SetActive(value: false);
		}
		string text = Application.dataPath.Replace('\\', '/');
		text = text.Substring(0, text.LastIndexOf('/'));
		mapPath = text + "/Res/GMapData/";
	}

	private void Start()
	{
		PutObjToPool();
		cameraSize_min = Singleton<GDataManager>.Instance.m_mapCameraData[1].min;
		cameraSize_max = Singleton<GDataManager>.Instance.m_mapCameraData[1].max;
	}

	private void OnEnable()
	{
		IEvent.EventSystem.Bind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		IEvent.EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
	}

	private void OnGesture(List<LeanFinger> fingers)
	{
		if (fingers.Count > 1 && !IsOnGuide() && !InputExtension.InputOnUI())
		{
			index1 = fingers.Count - 2;
			index2 = fingers.Count - 1;
			if (!fingers[index1].ScreenPosition.Equals(fingers[index1].LastScreenPosition))
			{
				float num = Vector2.SqrMagnitude(fingers[index1].LastScreenPosition - fingers[index2].LastScreenPosition);
				float num2 = Vector2.SqrMagnitude(fingers[index1].ScreenPosition - fingers[index2].ScreenPosition);
				UpdateTargetOrthographicSize(num2 - num);
			}
		}
	}

	private void OnDisable()
	{
		IEvent.EventSystem.UnBind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		IEvent.EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
	}

	private void OnBeginLoadMap(int arg1, int x, int y)
	{
		Player?.SetRendererEnable(isShow: false);
	}

	private void OnEndLoadMap(int arg1, int x, int y)
	{
		Player?.SetRendererEnable(isShow: true);
	}

	public void GuideToTile(TileView tileView)
	{
		guideTileView = tileView;
		obiGuide.SetActive(value: true);
		transGuideTile.position = tileView.Postion;
	}

	public void HideGuide()
	{
		guideTileView = null;
		obiGuide.SetActive(value: false);
	}

	private void PutObjToPool()
	{
		if (lightPrefab != null && ObjectPool.Instance != null)
		{
			Transform transform = null;
			for (int i = 0; i < lightPrefab.Length; i++)
			{
				transform = UnityEngine.Object.Instantiate(lightPrefab[i]);
				transform.name = lightPrefab[i].name;
				ObjectPool.Instance.PutObjToPool(transform);
			}
		}
	}

	public MapData LoadMapData(int mapId)
	{
		if (mapId == 0)
		{
			return null;
		}
		if (tempMapDatas.TryGetValue(mapId, out var value))
		{
			return value;
		}
		byte[] array = FileUtil.ReadFile(GetMapDataFilePath(mapId));
		if (array == null)
		{
			return null;
		}
		MapData mapData = MapData.Parser.ParseFrom(array);
		if (mapData != null)
		{
			tempMapDatas.Add(mapId, mapData);
		}
		else
		{
			Debug.LogError($"LoadMapData error:{mapId}");
		}
		mapData.InitTempData();
		return mapData;
	}

	public IEnumerable<Point> GetMapObstaclePoints(int mapId)
	{
		return LoadMapData(mapId)?.GetObstacles();
	}

	public bool IsMapObstaclePoint(int mapId, Point point)
	{
		_obstaclePoints = GetMapObstaclePoints(mapId);
		if (_obstaclePoints == null)
		{
			return false;
		}
		return _obstaclePoints.Contains(point);
	}

	public Point GetNearestWalkablePoint(int mapId, Point point)
	{
		_obstaclePoints = GetMapObstaclePoints(mapId);
		if (_obstaclePoints == null)
		{
			return point;
		}
		Rectangle mapRectangle = GetMapRectangle(mapId);
		List<Point> list = new List<Point>
		{
			new Point(-1, 0),
			new Point(0, -1),
			new Point(1, 0),
			new Point(0, 1)
		};
		int num = 4;
		for (int i = 1; i <= num; i++)
		{
			Point point2 = new Point(point.X + i, point.Y + i);
			Point point3 = point2;
			foreach (Point item in list)
			{
				int num2 = 0;
				while (num2 < 100 && Mathf.Abs(point3.X - point.X) <= i && Mathf.Abs(point3.Y - point.Y) <= i)
				{
					if (mapRectangle.Contains(point3) && !_obstaclePoints.Contains(point3))
					{
						return point3;
					}
					point3.Offset(item);
					num2++;
					if (point3 == point2)
					{
						break;
					}
				}
				if (point3 == point2)
				{
					break;
				}
			}
		}
		Debug.LogError($"周围没有可走的点，{mapId}：{point}");
		return GetMapDefaultPoint(mapId);
	}

	public GMap.TileData GetMapTileData(int mapId, Point point)
	{
		if (mapId == GetCurrMapId())
		{
			TileView tileView = curretMapView?.GetTileView(point);
			if (tileView != null)
			{
				return tileView.tile;
			}
		}
		MapData mapData = LoadMapData(mapId);
		if (mapData == null)
		{
			return null;
		}
		if (!GetMapRectangle(mapId).Contains(point))
		{
			return null;
		}
		if (mapData.tempTileDatas.TryGetValue(point, out var value))
		{
			return value;
		}
		return null;
	}

	public TileCustomData GetMapTileCustomData(int mapId, Point point)
	{
		if (mapId == GetCurrMapId())
		{
			TileView tileView = curretMapView?.GetTileView(point);
			if (tileView != null)
			{
				return tileView.tileCustomData;
			}
		}
		MapData mapData = LoadMapData(mapId);
		if (mapData == null)
		{
			return null;
		}
		if (!GetMapRectangle(mapId).Contains(point))
		{
			return null;
		}
		if (mapData.tempTileCustomDatas.TryGetValue(point, out var value))
		{
			return value;
		}
		return null;
	}

	public string GetMapTileCustomAttributeByKey(int mapId, Point point, string key)
	{
		TileCustomData mapTileCustomData = GetMapTileCustomData(mapId, point);
		if (mapTileCustomData == null)
		{
			return null;
		}
		if (mapTileCustomData.KeyValue != null)
		{
			foreach (KeyValue item in mapTileCustomData.KeyValue)
			{
				if (item.Key.Equals(key))
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public Rectangle GetMapRectangle(int mapId)
	{
		return LoadMapData(mapId)?.rect ?? default(Rectangle);
	}

	public string GetMapDataFilePath(int mapId)
	{
		string result = Application.streamingAssetsPath + "/resdata/gmapdata/" + $"G{mapId}.mData";
		if (MapEditorUI.Instance != null)
		{
			result = $"{mapPath}G{mapId}.mData";
		}
		return result;
	}

	public void LoadMap(int _mapId)
	{
		mapId = _mapId;
		LogTool.TLog($"LoadMap:{_mapId}");
		string mapDataFilePath = GetMapDataFilePath(mapId);
		if (IsRunning)
		{
			Run();
		}
		if (_objCinemachine != null && _objCinemachine.activeSelf)
		{
			SetCameraFollow();
		}
		Camera.main.transform.position = new Vector3(0f, 0f, -10f);
		mapData = LoadMapData(mapId);
		if (mapData != null)
		{
			LoadMap(mapDataFilePath);
		}
	}

	public static bool IsCurrMapFogTile(Point point)
	{
		if (Singleton<GDataManager>.Instance.playerData == null)
		{
			return false;
		}
		int currMapId = Instance.GetCurrMapId();
		return Singleton<GDataManager>.Instance.playerData.IsFogTile(currMapId, point);
	}

	public static int GetRealMapId(int mapId)
	{
		return mapId switch
		{
			10002 => 12000, 
			10001 => 11000, 
			_ => mapId, 
		};
	}

	public static bool NeedShowLoadingToMap(int mapId)
	{
		int currMapId = Instance.GetCurrMapId();
		if (IsBigMap(mapId))
		{
			return GetParentMapId(currMapId) != mapId;
		}
		return false;
	}

	public static bool IsBigMap(int mapId)
	{
		if (mapId <= 0)
		{
			return false;
		}
		MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(mapId);
		if (mapConfigById == null)
		{
			return false;
		}
		return mapConfigById.BigMap == 1;
	}

	public static int GetParentMapId(int mapId)
	{
		if (mapId <= 0)
		{
			return mapId;
		}
		return Singleton<GDataManager>.Instance.GetMapConfigById(mapId)?.归属父地图 ?? mapId;
	}

	public static Point GetMapDefaultPoint(int mapId)
	{
		MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(mapId);
		if (mapConfigById == null)
		{
			return new Point(6, 8);
		}
		return FunTool.GetPoint(mapConfigById.DefaultPoint, '_');
	}

	public static string GetMapName(int mapId)
	{
		if (mapId <= 0)
		{
			return "";
		}
		return Singleton<GDataManager>.Instance.dicMapConfig[mapId].地图名称;
	}

	public static string GetMapFullName(int mapId)
	{
		if (mapId <= 0)
		{
			return "";
		}
		if (IsBigMap(mapId))
		{
			return Singleton<GDataManager>.Instance.dicMapConfig[mapId].地图名称;
		}
		return Singleton<GDataManager>.Instance.dicMapConfig[GetParentMapId(mapId)].地图名称 + "-" + Singleton<GDataManager>.Instance.dicMapConfig[mapId].地图名称;
	}

	public static List<int> GetMapFireNpcActions(int mapId)
	{
		MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(mapId);
		if (mapConfigById == null)
		{
			return new List<int> { 19, 20, 21, 22 };
		}
		List<int> list = mapConfigById.SpecificActions.ToIntList('_');
		if (list.Count == 0)
		{
			Debug.LogError($"地图{mapId}没有配置起火逃跑action");
			return new List<int> { 19, 20, 21, 22 };
		}
		return list;
	}

	public static bool IsOpenWorldMapForNpc(int mapId)
	{
		MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(mapId);
		if (mapConfigById == null)
		{
			return false;
		}
		return mapConfigById.OpenWorld == 1;
	}

	public static bool IsArrestNumMap(int mapId)
	{
		MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(mapId);
		if (mapConfigById == null)
		{
			return false;
		}
		return mapConfigById.Arrest == 1;
	}

	public static bool CanTravelToMap(int mapId)
	{
		if (mapId == 19000 && Singleton<GDataManager>.Instance.playerData.GetFinisthTask(190001038L) != null)
		{
			return true;
		}
		if (mapId != 11000 && mapId != 19000 && mapId != 13030)
		{
			return mapId != 22010;
		}
		return false;
	}

	public static bool HasMiniMap(int mapId)
	{
		if (!IsBigMap(mapId) && mapId != 13030 && mapId != 11000 && mapId != 22010 && mapId != 23020)
		{
			return mapId == 24010;
		}
		return true;
	}

	public static bool IsFfixedWeatherMap(int mapId)
	{
		return Singleton<GDataManager>.Instance.dicMapConfig[mapId].天气 == 1;
	}

	public static (int, List<int>) GetTravelTimeBetweenMaps(int map_src, int map_desc)
	{
		List<MapPathCostConfig> mapPathList = Singleton<GDataManager>.Instance.mapPathCostConfig.Values.ToList();
		int minCost = int.MaxValue;
		List<int> minPaths = new List<int>();
		findCost(map_src, 0, new List<int>(), new HashSet<int>());
		return ((minCost != int.MaxValue) ? minCost : 0, minPaths);
		void findCost(int mapid, int currentCost, List<int> currentPaths, HashSet<int> visited)
		{
			if (visited.Contains(mapid))
			{
				return;
			}
			visited.Add(mapid);
			foreach (MapPathCostConfig item in getLinks(mapid))
			{
				int num = currentCost + item.daycost;
				List<int> list = new List<int>(currentPaths) { item.path * item.dir };
				if (item.start == mapid)
				{
					if (item.end == map_desc)
					{
						if (num < minCost)
						{
							minCost = num;
							minPaths = list;
						}
					}
					else
					{
						HashSet<int> visited2 = new HashSet<int>(visited);
						findCost(item.end, num, list, visited2);
					}
				}
				else if (item.start == map_desc)
				{
					if (num < minCost)
					{
						minCost = num;
						minPaths = list;
					}
				}
				else
				{
					HashSet<int> visited3 = new HashSet<int>(visited);
					findCost(item.start, num, list, visited3);
				}
			}
		}
		List<MapPathCostConfig> getLinks(int map)
		{
			List<MapPathCostConfig> list = new List<MapPathCostConfig>();
			foreach (MapPathCostConfig item2 in mapPathList)
			{
				if (item2.start == map)
				{
					item2.dir = 1;
				}
				if (item2.end == map)
				{
					item2.dir = -1;
				}
				if (item2.start == map || item2.end == map)
				{
					list.Add(item2);
				}
			}
			return list;
		}
	}

	public int GetCurrMapId()
	{
		if (null == curretMapView)
		{
			return 0;
		}
		return GetRealMapId(curretMapView.mapId);
	}

	public int GetCurrBigMapId()
	{
		return GetParentMapId(GetCurrMapId());
	}

	public int GetLoadingOrCurrMapId()
	{
		int loadingMapId = GameManager.Instance.GetLoadingMapId();
		if (loadingMapId != -1)
		{
			return loadingMapId;
		}
		return GetCurrMapId();
	}

	public void ClearMapViewCache()
	{
		foreach (MapView value in mapViewCache.Values)
		{
			UnityEngine.Object.Destroy(value.gameObject);
		}
		mapViewCache.Clear();
	}

	public void LoadMapImage(Sprite sprite)
	{
		int num = mapData.TileWidth;
		float num2 = 100f / (float)num;
		GameObject gameObject = new GameObject(mapData.MapName);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.SetParent(Instance._transform, worldPositionStays: false);
		GameObject gameObject2 = new GameObject("map");
		Transform transform = gameObject2.transform;
		transform.localPosition = Vector3.zero;
		transform.localScale = new Vector3(num2, num2, 0f);
		cinemachineVirtualCamera.m_Lens.OrthographicSize = (LastCamSize = (TargetCamSize = 2.5f));
		SetOrthographicSize(TargetCamSize);
		transform.SetParent(gameObject.transform, worldPositionStays: false);
		SpriteRenderer spriteRenderer = null;
		if (sprite != null)
		{
			spriteRenderer = gameObject2.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = sprite;
			spriteRenderer.material = material;
			sprite = null;
		}
		MapView mapView = gameObject.AddComponent<MapView>();
		mapView.mapData = mapData;
		mapView.mapId = GetRealMapId(mapData.MapId);
		mapView._transformMap = transform;
		if (mapData != null)
		{
			mapView.mapPath = mapPath;
		}
		mapView.tileWidth = num;
		mapView.tileHeight = mapData.TileHeight;
		mapView.mapName = mapData.MapName;
		if (string.IsNullOrEmpty(imagePath))
		{
			mapView.imageName = mapData.ImageName;
		}
		else
		{
			mapView.imageName = imagePath.Substring(imagePath.LastIndexOf('/') + 1);
		}
		mapView.spriteRenderer = spriteRenderer;
		curretMapView = mapView;
		int realMapId = GetRealMapId(mapView.mapId);
		GameObject allObjByName = MonoSingleton<ResManager>.Instance.GetAllObjByName($"MapEffect/{realMapId}");
		if ((bool)allObjByName)
		{
			mapShuiObj = UnityEngine.Object.Instantiate(allObjByName);
			mapShuiObj.transform.SetParent(mapView.transform, worldPositionStays: false);
		}
		SetLightBalck();
		if (isSendToMapPos)
		{
			isSendToMapPos = false;
			return;
		}
		if (!IsRunning)
		{
			Run();
		}
		if (!_objCinemachine.activeSelf)
		{
			SetCameraFollow();
		}
		this.DelayDoSomething(0.06f, delegate
		{
			curretMapView.ShowTiles();
			Player.SetPoint(new Point(5, 18));
			Player.SetActive(active: true);
			LightDoColor(UnityEngine.Color.black, UnityEngine.Color.white, 0.5f, null);
		});
	}

	public void LoadMap(string filePath)
	{
		mapPath = filePath.Substring(0, filePath.LastIndexOf("/") + 1);
		imagePath = mapPath + mapData.ImageName;
		HttpUtil.Instance.LoadSprite("file://" + imagePath, delegate(Sprite sprite)
		{
			LoadMapImage(sprite);
		}, isMap: true);
	}

	public void SendToMapPos(int mapId, int x, int y, Action callback)
	{
		if (callback != null || GameManager.Instance != null)
		{
			EnableEventSystem(enable: false);
		}
		callbackSendToMapPos = callback;
		isSendToMapPos = true;
		sendPoint = new Point(x, y);
		LoadMap(mapId);
	}

	public void SendToPos(int x, int y, Action callback)
	{
		if (isRunning)
		{
			Run();
		}
		if (_objCinemachine.activeSelf)
		{
			SetCameraFollow();
		}
		sendPoint = new Point(x, y);
		Player.SetPoint(sendPoint);
		if (!isRunning)
		{
			Run();
		}
		SetCameraFollow();
		this.DelayDoSomething(0.03f, callback);
	}

	public void SendToPosInOut(int x, int y, Action callback)
	{
		if (isRunning)
		{
			Run();
		}
		if (_objCinemachine.activeSelf)
		{
			SetCameraFollow();
		}
		sendPoint = new Point(x, y);
		float animTime = 0.5f;
		LightDoColor(UnityEngine.Color.white, UnityEngine.Color.black, animTime, null);
		this.DelayDoSomething(animTime, delegate
		{
			LightDoColor(UnityEngine.Color.black, UnityEngine.Color.white, animTime, null);
			Player.SetPoint(sendPoint);
			if (!isRunning)
			{
				Run();
			}
			SetCameraFollow();
			this.DelayDoSomething(animTime, callback);
		});
	}

	public void ShowPlayerInSendPos(bool callBack = true)
	{
		curretMapView.ShowTiles();
		Player.SetPoint(sendPoint);
		SetCameraFollow();
		if (callBack && callbackSendToMapPos != null)
		{
			this.DelayDoSomething(0.03f, delegate
			{
				callbackSendToMapPos?.Invoke();
				callbackSendToMapPos = null;
			});
		}
	}

	public void UpdateLightState(float toTime = 0.5f, Action callback = null)
	{
		int currMapId = GetCurrMapId();
		if (currMapId == 0)
		{
			return;
		}
		int lockSky = Singleton<GDataManager>.Instance.dicMapConfig[currMapId].时间锁定;
		if ((WorldTime.IsDayStage(DayStage.Night) && lockSky == 0) || lockSky == 3)
		{
			if (curretMapView != null)
			{
				curretMapView.ShowLight(show: true);
			}
			LightToBlack(toTime, delegate
			{
				if ((WorldTime.IsDayStage(DayStage.Night) && lockSky == 0) || lockSky == 3)
				{
					Player.SetLight2DTrue();
				}
				callback?.Invoke();
			});
			IEvent.EventSystem.Fire(EventName.UpdateTimeFrame, LightTypeGMap.黑夜);
		}
		else if ((WorldTime.IsDayStage(DayStage.Dawn) && lockSky == 0) || lockSky == 4)
		{
			if (curretMapView != null)
			{
				curretMapView.ShowLight(show: false);
			}
			LightToMorning(toTime, delegate
			{
				if ((WorldTime.IsDayStage(DayStage.Dawn) && lockSky == 0) || lockSky == 4)
				{
					Player.SetLight2DFalse();
				}
				callback?.Invoke();
			});
			IEvent.EventSystem.Fire(EventName.UpdateTimeFrame, LightTypeGMap.清晨);
		}
		else if ((WorldTime.IsDayStage(DayStage.DayTime) && lockSky == 0) || lockSky == 1)
		{
			if (curretMapView != null)
			{
				curretMapView.ShowLight(show: false);
			}
			LightToWhite(toTime, null);
			Player.SetLight2DFalse();
			callback?.Invoke();
			IEvent.EventSystem.Fire(EventName.UpdateTimeFrame, LightTypeGMap.白天);
		}
		else if ((WorldTime.IsDayStage(DayStage.Dusk) && lockSky == 0) || lockSky == 2)
		{
			if (curretMapView != null)
			{
				curretMapView.ShowLight(show: true);
			}
			LightToDusk(toTime, delegate
			{
				callback?.Invoke();
			});
			Player.SetLight2DFalse();
			IEvent.EventSystem.Fire(EventName.UpdateTimeFrame, LightTypeGMap.黄昏);
		}
	}

	public void SetLightBalck()
	{
		lightGlobal.color = UnityEngine.Color.black;
	}

	public void SetLightWhite()
	{
		lightGlobal.color = UnityEngine.Color.white;
	}

	public static UnityEngine.Color GetLightColorByDayState(DayStage stage)
	{
		return stage switch
		{
			DayStage.Dawn => color_morning, 
			DayStage.DayTime => color_day, 
			DayStage.Dusk => color_dusk, 
			DayStage.Night => color_night, 
			_ => color_day, 
		};
	}

	public void LightToWhite(float time, Action callBack)
	{
		Singleton<GDataManager>.Instance.m_currTianSe = LightTypeGMap.白天;
		LightDoColor(lightGlobal.color, color_day, time, callBack);
	}

	public void LightToBlack(float time, Action callBack)
	{
		LightDoColor(lightGlobal.color, color_night, time, callBack);
		Singleton<GDataManager>.Instance.m_currTianSe = LightTypeGMap.黑夜;
	}

	public void LightToBlackAll(float time, Action callBack)
	{
		LightDoColor(lightGlobal.color, UnityEngine.Color.black, time, callBack);
	}

	public void LightToDusk(float time, Action callBack)
	{
		LightDoColor(lightGlobal.color, color_dusk, time, callBack);
		Singleton<GDataManager>.Instance.m_currTianSe = LightTypeGMap.黄昏;
	}

	public void LightToMorning(float time, Action callBack)
	{
		LightDoColor(lightGlobal.color, color_morning, time, callBack);
		Singleton<GDataManager>.Instance.m_currTianSe = LightTypeGMap.清晨;
	}

	public void LightDoColor(UnityEngine.Color current, UnityEngine.Color target, float time, Action callBack)
	{
		if (tweener != null)
		{
			tweener.Complete();
			if (tweener != null)
			{
				tweener.Kill();
				tweener = null;
			}
		}
		lightGlobal.color = current;
		tweener = DOTween.To(() => lightGlobal.color, delegate(UnityEngine.Color color)
		{
			lightGlobal.color = color;
		}, target, time).OnComplete(delegate
		{
			tweener = null;
			callBack?.Invoke();
		});
	}

	public Transform GetATransSend()
	{
		Transform transform = ((queueTransSendNoUse.Count <= 0) ? UnityEngine.Object.Instantiate(_transSend) : queueTransSendNoUse.Dequeue());
		transform.localPosition = Vector3.zero;
		transform.localScale = Vector3.one;
		transform.gameObject.SetActive(value: true);
		return transform;
	}

	public void SelectTile(Vector3 pos, TileType tileType = TileType.Walkable)
	{
		if (tileType == TileType.Block)
		{
			_transSelectTileBlock.position = pos;
			selectTileAnimationBlock.gameObject.SetActive(value: true);
			selectTileAnimationBlock.DORewindAndPlayNext();
		}
		else
		{
			_transSelectTile.position = pos;
			selectTileAnimation.gameObject.SetActive(value: true);
			selectTileAnimation.DORewindAndPlayNext();
		}
	}

	public void SetCameraFollow()
	{
		if (_objCinemachine != null)
		{
			_objCinemachine.SetActive(!_objCinemachine.activeSelf);
		}
	}

	public void SetCameraFollow(bool show)
	{
		if (_objCinemachine != null)
		{
			_objCinemachine.SetActive(show);
		}
	}

	public void RemoveTileSpriteRenderer()
	{
		if (tilesPrefab == null)
		{
			return;
		}
		SpriteRenderer spriteRenderer = null;
		for (int i = 0; i < tilesPrefab.Length; i++)
		{
			spriteRenderer = tilesPrefab[i].GetComponent<SpriteRenderer>();
			if (spriteRenderer != null)
			{
				UnityEngine.Object.DestroyImmediate(spriteRenderer);
				spriteRenderer = null;
			}
		}
	}

	public Transform GetTileObject(int index)
	{
		return tilesPrefab[index];
	}

	private void OnDestroy()
	{
		ClearAllMapCache();
		Instance = null;
	}

	public void ClearAllMapCache()
	{
		ClearMapViewCache();
		curretMapView = null;
	}

	private bool IsOnGuide()
	{
		if (GamePlaySingleton<GuideManager>.Instance != null)
		{
			return GamePlaySingleton<GuideManager>.Instance.IsOnGuide;
		}
		return false;
	}

	public void OnClickRun()
	{
		if (isRunning && !(null == Player) && Player.CanRun() && Player.CurrMoveHandleMode != RoleMoveHandleMode.KeyMove && GamePlaySingleton<WorldEvolutionManager>.Instance.IsRunWorldTime() && !pauseRun && !IsFlying && (IsShowFlyChoose || !InputExtension.InputOnUI()) && Input.touchCount <= 1 && LeanTouch.Fingers.Count <= 2)
		{
			RunToClickPoint();
		}
	}

	public bool CheckLimitMapPos(Point point, bool showTip = true)
	{
		if (MapEditorUI.Instance != null)
		{
			return false;
		}
		if (GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask)
		{
			return false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		LimitMapPos limitMapPos = playerData.GetLimitMapPos(playerData.mapId, point.X, point.Y);
		MyDirection dirction = Player.currentPoint.GetDirction2(point, Player.myDirction);
		if (limitMapPos != null && ((uint)limitMapPos.direction & (uint)dirction) == (uint)dirction)
		{
			if (showTip && !string.IsNullOrEmpty(limitMapPos.tip))
			{
				UIManager.Instance.ShowGetItemAddToList(null, limitMapPos.tip, 0L);
			}
			return true;
		}
		return false;
	}

	public void IsShowFlyChooseData()
	{
		IsShowFlyChoose = true;
	}

	private void LateUpdate()
	{
		if (curretMapView == null)
		{
			return;
		}
		if (IsOnEditingTile)
		{
			if (Input.GetMouseButton(0))
			{
				SelectEditTile();
			}
			if (Input.GetMouseButton(1) && Input.GetKey(KeyCode.LeftControl))
			{
				IEvent.EventSystem.Fire(EventName.UnSelectEditTile);
			}
			if (IsDragPrelayer)
			{
				MapEditorUI.Instance.DragPrelayer();
			}
			if (IsSelectPrelayer)
			{
				MapEditorUI.Instance.SelectPrelayer();
			}
		}
		if (IsDragMap2)
		{
			if (Input.GetMouseButtonDown(0))
			{
				startPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			}
			if (Input.GetMouseButton(0))
			{
				endPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
				if (curretMapView != null)
				{
					curretMapView._transformMap.position = curretMapView._transformMap.position + (endPos - startPos);
				}
				startPos = endPos;
			}
		}
		if (IsDragMap)
		{
			if (Input.GetMouseButtonDown(0))
			{
				startPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			}
			if (Input.GetMouseButton(0))
			{
				endPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
				if (curretMapView != null)
				{
					curretMapView._transform.position = curretMapView._transform.position + (endPos - startPos);
				}
				startPos = endPos;
			}
		}
		if ((IsDragLight || Input.GetKey(KeyCode.LeftAlt)) && !InputExtension.InputOnUI())
		{
			if (selectlightItem != null && !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
			{
				if (Input.GetMouseButtonDown(0))
				{
					startPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
				}
				if (Input.GetMouseButton(0))
				{
					endPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
					if (selectlightItem != null)
					{
						if (IsDragImageSelectlightItem && selectlightItem.IsLightTypeCustom() && selectlightItem.rendererLight != null)
						{
							Vector3 position = selectlightItem.rendererLight.transform.position + (endPos - startPos);
							selectlightItem.rendererLight.transform.position = position;
						}
						else
						{
							Vector3 vector = selectlightItem._transform.position + (endPos - startPos);
							selectlightItem._transform.position = vector;
							selectlightItem.lightData.Pos = vector;
						}
					}
					startPos = endPos;
				}
			}
			if (Input.GetMouseButtonUp(0))
			{
				IsDragLight = false;
			}
		}
		if (Input.GetKeyUp(KeyCode.LeftAlt))
		{
			IsDragLight = false;
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (!IsOnGuide())
		{
			if (InputExtension.InputOnUI())
			{
				return;
			}
			if (((bool)GameManager.Instance && !GameManager.Instance.IsOnTalk) || (bool)MapEditorUI.Instance)
			{
				UpdateTargetOrthographicSize(axis);
			}
		}
		UpdateOrthographicSize();
		if (IsOpenClickMap && !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
		{
			if (Input.GetMouseButton(0))
			{
				SetTileType(selectTileType);
			}
			if (Input.GetMouseButton(1))
			{
				SetTileType(TileType.Block);
			}
		}
		if (IsShowFlyChoose)
		{
			if (Singleton<GDataManager>.Instance.playerData.BigWorldStrength >= strengthCanFlyMin)
			{
				Singleton<GDataManager>.Instance.playerData.BigWorldStrength -= strengthCostOfFly * Time.deltaTime;
				IEvent.EventSystem.Fire(EventName.UpdateBigWorldStrength);
			}
			if (Singleton<GDataManager>.Instance.playerData.BigWorldStrength < strengthCanFlyMin && !IsFlying)
			{
				HideFlyTileViews();
			}
		}
		else
		{
			if (Singleton<GDataManager>.Instance.playerData == null || !(Singleton<GDataManager>.Instance.playerData.BigWorldStrength < (float)Singleton<GDataManager>.Instance.playerData.roleAttribute.strength))
			{
				return;
			}
			passedTime += Time.deltaTime;
			if (passedTime >= 1f)
			{
				passedTime = 0f;
				float bigWorldStrength = Singleton<GDataManager>.Instance.playerData.BigWorldStrength;
				Singleton<GDataManager>.Instance.playerData.BigWorldStrength += Singleton<GDataManager>.Instance.playerData.roleAttribute.strengthRecovery;
				if (Singleton<GDataManager>.Instance.playerData.BigWorldStrength > (float)Singleton<GDataManager>.Instance.playerData.roleAttribute.strength)
				{
					Singleton<GDataManager>.Instance.playerData.BigWorldStrength = Singleton<GDataManager>.Instance.playerData.roleAttribute.strength;
				}
				if (bigWorldStrength != Singleton<GDataManager>.Instance.playerData.BigWorldStrength)
				{
					IEvent.EventSystem.Fire(EventName.UpdateBigWorldStrength);
				}
			}
		}
	}

	private void UpdateTargetOrthographicSize(float input)
	{
		if (input == 0f)
		{
			if (LastCamSize == TargetCamSize)
			{
				CamSize_Input = 0f;
			}
			return;
		}
		input = Mathf.Sign(input);
		if (input != Mathf.Sign(CamSize_Input))
		{
			CamSize_Input = 0f;
		}
		OrthographicSize = Camera.main.orthographicSize;
		CamSize_Input += input * CamSize_Accel;
		CamSize_Input = Mathf.Clamp(CamSize_Input, 0f - CamSize_SpeedMax, CamSize_SpeedMax);
		float num = Mathf.Lerp(1f, CamSize_SpeedSpan, (OrthographicSize - cameraSize_min) / (cameraSize_max - cameraSize_min));
		if (CamSize_Input < 0f)
		{
			num *= 1.5f;
		}
		num = (CamSize_Delta = num * CamSize_Speed * (0f - CamSize_Input));
		float orthographicSize = OrthographicSize + num;
		SetOrthographicSize(orthographicSize);
	}

	private void UpdateOrthographicSize()
	{
		if (!(cinemachineVirtualCamera == null) && LastCamSize != TargetCamSize)
		{
			LastCamSize = Mathf.Lerp(LastCamSize, TargetCamSize, CamSize_LerpSmoonth);
			if (Mathf.Abs(LastCamSize - TargetCamSize) < CamSize_StopError)
			{
				LastCamSize = TargetCamSize;
			}
			cinemachineVirtualCamera.m_Lens.OrthographicSize = LastCamSize;
		}
	}

	public void SetOrthographicSize(float size)
	{
		size = Mathf.Clamp(size, cameraSize_min, cameraSize_max);
		ManhattanDisOnCurrCameraSize = (int)(size * 2f + 0.5f) * 2 + 1;
		TargetCamSize = size;
		IEvent.EventSystem.Fire(EventName.OnCameraOrthographicSizeUpdate);
	}

	public void SelectEditTile()
	{
		IEvent.EventSystem.Fire(EventName.OnSelectEditTile);
	}

	public void ShowPlayerSkin()
	{
		if (PlayerObj == null)
		{
			PlayerObj = Player.gameObject;
		}
		if (Singleton<GDataManager>.Instance.playerData != null)
		{
			MonsterData partner = Singleton<GDataManager>.Instance.playerData.GetPartner(1);
			if (partner != null)
			{
				GEquipData skinOnBody = Singleton<GDataManager>.Instance.playerData.GetSkinOnBody(partner.id, GProject.SkinType.衣服);
				Player.ChangeSkin((skinOnBody != null) ? GProject.SkinType.衣服 : GProject.SkinType.Null);
			}
		}
	}

	public void Run()
	{
		if (PlayerObj == null)
		{
			PlayerObj = Player.gameObject;
		}
		IsRunning = !IsRunning;
		if (!(curretMapView != null))
		{
			return;
		}
		if (IsRunning)
		{
			PlayerObj.SetActive(value: true);
			if (!(MapEditorUI.Instance != null))
			{
				return;
			}
			TileView tileView = Player.tileView;
			if (tileView == null || !tileView.CanWalk())
			{
				tileView = curretMapView.GetOneCanWalkTile();
				if (!(tileView == null))
				{
					Player.SetPoint(tileView.Point);
				}
			}
		}
		else
		{
			Player.StopMove();
			PlayerObj.SetActive(value: false);
		}
	}

	public void SetPauseRun()
	{
		pauseRun = true;
		if (Player != null)
		{
			Player.StopMove();
		}
	}

	public void ResumeRun()
	{
		pauseRun = false;
	}

	private void CancelInvokePauseRun()
	{
		if (IsInvoking("ResumeRun"))
		{
			CancelInvoke("ResumeRun");
		}
	}

	public void RunToClickPoint()
	{
		if (Input.touchCount > 1)
		{
			return;
		}
		Vector3 mousePosition = Input.mousePosition;
		if (mousePosition.x < 0f || mousePosition.x > (float)Screen.width || mousePosition.y < 0f || mousePosition.y > (float)Screen.height || pauseRun)
		{
			return;
		}
		pauseRun = true;
		if (curretMapView != null)
		{
			Vector3 vector = Camera.main.ScreenToWorldPoint(mousePosition);
			vector.z = 0f;
			if ((bool)GameManager.Instance)
			{
				vector = ((GameManager.Instance.tragerPos != Vector3.zero) ? GameManager.Instance.tragerPos : vector);
			}
			Point point = curretMapView.WorldToMap(vector - curretMapView._transform.position);
			TileView tileView = curretMapView.GetTileView(point);
			if (IsOnGuide() && (guideTileView == null || tileView != guideTileView))
			{
				pauseRun = false;
				return;
			}
			if (tileView != null)
			{
				SelectTile(tileView.Postion, tileView.GetTileType());
			}
			if (IsShowFlyChoose)
			{
				FlyToTileView(tileView);
			}
			else
			{
				Player.CheckClickMove(point);
			}
			if (guideTileView != null && tileView == guideTileView)
			{
				HideGuide();
				IEvent.EventSystem.Fire(EventName.OnClickTile);
			}
		}
		Invoke("ResumeRun", 0.5f);
	}

	public void FlyToTileView(TileView tileView)
	{
		if (listTilesCanFly == null || !listTilesCanFly.Contains(tileView))
		{
			return;
		}
		IsFlying = true;
		Player.PlayFly(tileView, delegate
		{
			IsFlying = false;
			Player.SetOldRoleLayer();
			if (listTilesCanFly != null)
			{
				listTilesCanFly.Clear();
			}
			_transFly.SimplePool(0, null);
			ShowFlyTileViews();
		});
	}

	public void RunToTileView(TileView tileView)
	{
		Point pointWalkable = curretMapView.GetPointWalkable(Player.currentPoint, tileView.Point);
		Player.MoveToPoint(pointWalkable);
	}

	public Point RunToTileViewNpc(Point tragPos)
	{
		return curretMapView.GetPointWalkable(Player.currentPoint, tragPos);
	}

	public Point[] RunToTileViewNpcEntity(Point myPoint, Point toPos)
	{
		return MapPathFinder.Instance.FindPathAStar(myPoint, toPos, in curretMapView.Obstacles);
	}

	public List<Point> FindPath(int mapId, Point start, Point end, NPCData data = null)
	{
		tempObstacles = GetMapObstaclePoints(mapId);
		if (tempObstacles == null)
		{
			return new List<Point>();
		}
		if (tempObstacles.Contains(start))
		{
			Debug.LogError($"FindPath error, start on Obstacles {mapId}:[{start.X},{start.Y}]， name:{data?.GetOriginName()} action:{data?.currAction?.ActionId} ");
			start = GetNearestWalkablePoint(mapId, start);
			data?.SetPoint(start, mapId);
		}
		if (tempObstacles.Contains(end))
		{
			Debug.LogError($"FindPath error, end on Obstacles {mapId}:[{end.X},{end.Y}] ， name:{data?.GetOriginName()} action:{data?.currAction?.ActionId} ");
			end = GetNearestWalkablePoint(mapId, end);
		}
		return MapPathFinder.Instance.FindPathAStar2(start, end, in tempObstacles, mapId);
	}

	public void HideFlyTileViews()
	{
		if (!IsFlying)
		{
			IsShowFlyChoose = false;
			if (listTilesCanFly != null)
			{
				listTilesCanFly.Clear();
			}
			_transFly.SimplePool(0, null);
			IEvent.EventSystem.Fire(EventName.OnShowFlyTileViews, arg1: false);
			Player.SetOldRoleLayer();
			Player.PlayIdle();
		}
	}

	public void ShowFlyTileViews()
	{
		TileView tileView = Player.tileView;
		if (tileView != null)
		{
			SelectTile(tileView.Postion);
			if (tileView.tile.Function != null && tileView.tile.Function.FuncType == 5)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "此处无法施展轻功", 0L);
			}
			else
			{
				ShowFlyTileViews(tileView);
			}
		}
	}

	private void ShowFlyTileViews(TileView tileView)
	{
		if (Player.GetTouState())
		{
			UIManager.Instance.ShowGetItemAddToList(null, "此处无法施展轻功", 0L);
			return;
		}
		if (Singleton<GDataManager>.Instance != null && Singleton<GDataManager>.Instance.playerData != null && Singleton<GDataManager>.Instance.playerData.m_myQgSkillList != null && Singleton<GDataManager>.Instance.playerData.m_myQgSkillList.Count == 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "无可施展轻功。请在行囊界面学习轻功秘籍，并在武学界面装备轻功。", 0L);
			return;
		}
		bool flag = !GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty;
		if (GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask)
		{
			flag = false;
		}
		if (!flag)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("DisableFlyTips");
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			return;
		}
		if (Singleton<GDataManager>.Instance.playerData.BigWorldStrength < strengthCanFlyMin)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "体力不足，稍后再试", 0L);
		}
		if (Player.IsRunning)
		{
			Player.StopMove();
		}
		Player.PlayFlyIPrepare();
		IEvent.EventSystem.Fire(EventName.OnShowFlyTileViews, arg1: true);
		IsShowFlyChoose = true;
		passedTime = 0f;
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		vector.z = 0f;
		listTilesCanFly = curretMapView.GetCanFlyTilesSquare(tileView);
		List<TileView> list = new List<TileView>();
		int currMapId = GetCurrMapId();
		for (int i = 0; i < listTilesCanFly.Count; i++)
		{
			if (Singleton<PlayerDataManager>.Instance.GetLimitMapPos(currMapId, listTilesCanFly[i].tile.X, listTilesCanFly[i].tile.Y) != null)
			{
				list.Add(listTilesCanFly[i]);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			listTilesCanFly.Remove(list[j]);
		}
		_transFly.SimplePool(listTilesCanFly.Count, delegate(Transform trans, int index)
		{
			FlySelectable component = trans.GetComponent<FlySelectable>();
			if ((bool)component)
			{
				component.SetFlyPointData(listTilesCanFly[index].Point);
			}
			trans.position = listTilesCanFly[index].Postion;
		});
	}

	public void SetTileType(TileType tileType)
	{
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		vector.z = 0f;
		if (!(curretMapView != null))
		{
			return;
		}
		Point pos = curretMapView.WorldToMap(vector - curretMapView._transform.position);
		TileView tileView = curretMapView.GetTileView(pos);
		if (tileView != null)
		{
			tileView.SetTileType(tileType);
			OnSetTileType(tileView);
			if (MapEditorUI.Instance != null)
			{
				MapEditorUI.Instance.hasChange = true;
			}
		}
	}

	public TileView GetTileView(Point posInt)
	{
		TileView result = null;
		if (curretMapView != null)
		{
			result = curretMapView.GetTileView(posInt);
		}
		return result;
	}

	public void OnSetTileType(TileView tileView)
	{
		Point point = tileView.Point;
		if (tileView.GetTileType() == TileType.Block)
		{
			curretMapView.Obstacles.Add(point);
			curretMapView.dicTilesWalkable.Remove(point);
			return;
		}
		curretMapView.Obstacles.Remove(point);
		if (curretMapView.dicTilesWalkable.ContainsKey(point))
		{
			_ = curretMapView.dicTilesWalkable[point].tile.PLayer;
		}
		curretMapView.dicTilesWalkable[point] = tileView;
	}

	public void SetDragSelectLight(LightItem lightItem, bool isDragImage)
	{
		selectlightItem = lightItem;
		IsDragImageSelectlightItem = isDragImage;
	}

	public bool CheckSeatOccupy(int seatId)
	{
		List<int> list = Singleton<GDataManager>.Instance.playerData.seatOccupyList;
		if (list == null)
		{
			list = new List<int>();
		}
		if (Singleton<GDataManager>.Instance.playerData.seatId == seatId)
		{
			return false;
		}
		if (!list.Contains(seatId))
		{
			list.Add(seatId);
			return true;
		}
		return false;
	}

	public void RemoveSeatOccupy(int seatId)
	{
		List<int> seatOccupyList = Singleton<GDataManager>.Instance.playerData.seatOccupyList;
		if (seatOccupyList != null && seatOccupyList.Contains(seatId))
		{
			seatOccupyList.Remove(seatId);
		}
	}

	public void ClearSeatOccupy()
	{
		Singleton<GDataManager>.Instance.playerData.seatOccupyList?.Clear();
	}

	public void SetShakeCamera(bool isOpen, int levle = 1, int ShakeTime = 0)
	{
		cinemachineVirtualCamera.gameObject.SetActive(!isOpen);
		if ((bool)mapShuiObj)
		{
			mapShuiObj.SetActive(!isOpen);
		}
		shakeCameraLv1.m_Lens.OrthographicSize = cinemachineVirtualCamera.m_Lens.OrthographicSize;
		shakeCameraLv2.m_Lens.OrthographicSize = cinemachineVirtualCamera.m_Lens.OrthographicSize;
		shakeCameraLv3.m_Lens.OrthographicSize = cinemachineVirtualCamera.m_Lens.OrthographicSize;
		shakeCameraLv1.gameObject.SetActive(isOpen && levle == 0);
		shakeCameraLv2.gameObject.SetActive(isOpen && levle == 1);
		shakeCameraLv3.gameObject.SetActive(isOpen && levle == 2);
		if (!isOpen)
		{
			return;
		}
		this.DelayDoSomething(ShakeTime, delegate
		{
			cinemachineVirtualCamera.gameObject.SetActive(value: true);
			if ((bool)mapShuiObj)
			{
				mapShuiObj.SetActive(value: true);
			}
			shakeCameraLv1.gameObject.SetActive(value: false);
			shakeCameraLv2.gameObject.SetActive(value: false);
			shakeCameraLv3.gameObject.SetActive(value: false);
		});
	}

	public void SetHuiCamera(bool isOpen)
	{
		mapCamera.gameObject.GetComponent<Volume>().enabled = isOpen;
	}

	public void SetTakeBathState(bool show, NPCData npcData = null)
	{
		Transform transform = base.transform.Find("Bath");
		if (!(transform != null))
		{
			return;
		}
		transform.gameObject.SetActive(show);
		if (show)
		{
			transform.Find("playerType_1").gameObject.SetActive(Singleton<GDataManager>.Instance.playerData.sex == 1);
			transform.Find("playerType_2").gameObject.SetActive(Singleton<GDataManager>.Instance.playerData.sex != 1);
			SetRoleAvatar component = transform.Find("Canvas/CommonRoleAvatarNpc").GetComponent<SetRoleAvatar>();
			if (component != null && npcData != null)
			{
				component.SetData(npcData.avatarName, RoleAvatarShowStrle.HeadFrame_7, 1);
			}
			SetRoleAvatar component2 = transform.Find("Canvas/CommonRoleAvatar").GetComponent<SetRoleAvatar>();
			if (component2 != null)
			{
				component2.SetData(Singleton<GDataManager>.Instance.playerData.avatarName, RoleAvatarShowStrle.HeadFrame_7);
			}
		}
	}
}
