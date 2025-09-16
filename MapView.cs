using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using GMap;
using Google.Protobuf;
using Google.Protobuf.Collections;
using GProject;
using GProject.Data;
using IEvent;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class MapView : MonoBehaviour
{
	[HideInInspector]
	public SpriteRenderer spriteRenderer;

	public Transform _transform;

	public Transform tran_tileRoot;

	[SerializeField]
	public int tileWidth;

	[SerializeField]
	public int tileHeight;

	public int mapId = 1001;

	public string imageName;

	public string mapPath;

	public string mapName = "TestMap";

	public int mapRow;

	public int mapColumn;

	public int halfRow;

	public int halfColumn;

	[HideInInspector]
	public MapData mapData;

	[HideInInspector]
	public Dictionary<Point, TileView> dicTiles = new Dictionary<Point, TileView>();

	[HideInInspector]
	public Dictionary<Point, TileView> dicTilesWalkable = new Dictionary<Point, TileView>();

	[HideInInspector]
	public HashSet<Point> Obstacles;

	[HideInInspector]
	public List<UpObjectView> listUpObject = new List<UpObjectView>();

	[HideInInspector]
	public Transform _transformMap;

	[HideInInspector]
	public GameObject mapTextShow;

	[HideInInspector]
	public List<LightItem> listLightItem;

	[HideInInspector]
	public List<SpriteRenderer> listHightlight = new List<SpriteRenderer>();

	public Dictionary<int, List<GameObject>> m_touchTsImage = new Dictionary<int, List<GameObject>>();

	private PlayerData playerData;

	private List<int> listMapOpenPos;

	private MapConfig mapConfig;

	private HashSet<TileView> hashSetNeighbor = new HashSet<TileView>();

	private static int viewDistance = 6;

	private static float distancePower = viewDistance * viewDistance;

	private float startW;

	private float startH;

	private static float tileW = 1f;

	private static float tileH = 0.5f;

	private float halfW = tileW * 0.5f;

	private float halfH = tileH * 0.5f;

	private Point startPoint = new Point(-1, -1);

	private string upObjPath;

	private int countSpriteSheets;

	private int countDownloadSpriteSheets;

	private Vector3 zonghuoPos = new Vector3(0f, -0.37f, 0f);

	[HideInInspector]
	public List<LightData> listLightData;

	public bool IsLightShow;

	private bool isBigZero;

	private float Epsilon = 0.0001f;

	private float absX;

	private float absY;

	private float tempX;

	private float tempY;

	private List<TileView> listTileView;

	private List<(Vector3 pos, string name)> listName;

	private Transform transTouchObj;

	private Transform transTouchObjPos;

	private TouchData touchData;

	private static Vector3[] PosArray2 = new Vector3[2]
	{
		new Vector3(-0.18f, 0f, 0f),
		new Vector3(0.18f, 0f, 0f)
	};

	private static Vector3[] PosArray3 = new Vector3[3]
	{
		new Vector3(-0.266f, 0f, 0f),
		new Vector3(0f, -0.112f, 0f),
		new Vector3(0.266f, 0f, 0f)
	};

	private List<TouchData> showTouchDatasTemp;

	private List<(TileView, TouchData, Transform)> npcTipsList = new List<(TileView, TouchData, Transform)>();

	private List<TileView> listTilesCanFly;

	private void Awake()
	{
		_transform = base.transform;
		tran_tileRoot = base.transform.Find("FogTileRoot");
		if (null == tran_tileRoot)
		{
			tran_tileRoot = new GameObject("FogTileRoot").transform;
			tran_tileRoot.SetParent(base.transform, worldPositionStays: false);
			tran_tileRoot.localPosition = Vector3.zero;
		}
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnOnEndLoadMap);
		EventSystem.Bind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		EventSystem.Bind<bool>(EventName.SetLockRun, OnSetLockRun);
		EventSystem.Bind(EventName.OnUpdateTouchTips, OnUpdateTouch);
		EventSystem.Bind<bool>(EventName.UpDateTsSceneImage, OnUpDateTsSceneImage);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnOnEndLoadMap);
		EventSystem.UnBind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		EventSystem.UnBind<bool>(EventName.SetLockRun, OnSetLockRun);
		EventSystem.UnBind(EventName.OnUpdateTouchTips, OnUpdateTouch);
		EventSystem.UnBind<bool>(EventName.UpDateTsSceneImage, OnUpDateTsSceneImage);
		if (MapManager.Instance != null)
		{
			MapManager.Instance.SetClound(active: false);
			MapManager.Instance.SetRain(active: false);
		}
		transTouchObj = null;
		if (listUpObject != null)
		{
			listUpObject.Clear();
			listUpObject = null;
		}
		dicTiles.Clear();
		dicTilesWalkable.Clear();
		spriteRenderer = null;
		if (Obstacles != null)
		{
			Obstacles.Clear();
			Obstacles = null;
		}
		if (listLightItem != null)
		{
			for (int i = 0; i < listLightItem.Count; i++)
			{
				ObjectPool.Instance.PutObjToPool(listLightItem[i].transform);
			}
			listLightItem.Clear();
			listLightItem = null;
		}
		playerData = null;
		listMapOpenPos = null;
		mapData = null;
		if (GameManager.Instance != null)
		{
			GameManager.Instance.DelayDoSomething(0.1f, delegate
			{
				Resources.UnloadUnusedAssets();
				GameManager.Instance.DelayDoSomething(0.3f, delegate
				{
					GC.Collect();
				});
			});
		}
		else if (ObjectPool.Instance != null)
		{
			ObjectPool.Instance.DelayDoSomething(0.1f, delegate
			{
				Resources.UnloadUnusedAssets();
				ObjectPool.Instance.DelayDoSomething(0.3f, delegate
				{
					GC.Collect();
				});
			});
		}
		m_touchTsImage.Clear();
	}

	public Dictionary<Point, TileView> GetdicTiles()
	{
		return dicTiles;
	}

	private void Start()
	{
		MapManager.Instance.curretMapView = this;
		InitTilesNew();
		if (IsNotMapEditor())
		{
			MapManager.Instance.DelayDoSomething(0.5f, delegate
			{
				MapManager.Instance.ShowPlayerInSendPos();
			});
		}
	}

	private bool IsNotMapEditor()
	{
		return MapEditorUI.Instance == null;
	}

	private void ShowMapOpenPos()
	{
		if (playerData == null)
		{
			playerData = Singleton<GDataManager>.Instance.playerData;
		}
		if (mapConfig == null)
		{
			mapConfig = Singleton<GDataManager>.Instance.GetMapConfigById(playerData.mapId);
		}
		if (mapConfig != null && !mapConfig.fog)
		{
			return;
		}
		if (listMapOpenPos == null)
		{
			listMapOpenPos = playerData.GetListOpenPos(mapId, mapRow * mapRow);
		}
		TileView tileView = null;
		HashSet<TileView> hashSet = new HashSet<TileView>();
		for (int i = 0; i < listMapOpenPos.Count; i++)
		{
			Point savePoint = playerData.GetSavePoint(listMapOpenPos[i]);
			tileView = GetTileView(savePoint);
			if (tileView != null)
			{
				tileView.SetActiveDark(active: false);
				hashSet.Add(tileView);
			}
		}
		hashSetNeighbor.Clear();
		List<TileView> list = null;
		foreach (TileView item in hashSet)
		{
			list = item.GetListNeighbor();
			for (int j = 0; j < list.Count; j++)
			{
				if (!hashSet.Contains(list[j]))
				{
					hashSetNeighbor.Add(list[j]);
				}
			}
		}
		SetZheZhaoRule();
	}

	private void SetZheZhaoRule()
	{
	}

	private void OnOnEndLoadMap(int arg1, int x, int y)
	{
		MapManager.Instance.DelayDoSomething(0.1f, delegate
		{
			ShowMapOpenPos();
			OnPlayerSetPos(new Point(x, y));
		});
		MakeMapNpcSuiJi();
	}

	private void OnSetLockRun(bool value)
	{
		MapManager.CanPlayerRun = value;
	}

	public void ShowGrid(bool show)
	{
		if (dicTiles == null)
		{
			return;
		}
		foreach (TileView value in dicTiles.Values)
		{
			value.ShowGrid(show);
		}
	}

	private void OnPlayerSetPos(Point point)
	{
		if (Singleton<GDataManager>.Instance == null)
		{
			return;
		}
		if (playerData == null)
		{
			playerData = Singleton<GDataManager>.Instance.playerData;
		}
		if (mapConfig != null && !mapConfig.fog)
		{
			return;
		}
		if (playerData.myTime.hour < 9)
		{
			_ = playerData.myTime.hour;
			_ = 2;
		}
		int num = point.X - viewDistance;
		int num2 = point.Y - viewDistance;
		int num3 = point.X + viewDistance;
		int num4 = point.Y + viewDistance;
		num = ((num > 0) ? num : 0);
		num2 = ((num2 > 0) ? num2 : 0);
		if (mapId == 13040 || mapId == 14020 || mapId == 25000 || mapId == 26000 || mapId == 24000 || mapId == 27000)
		{
			num3 = ((num3 >= mapRow) ? mapRow : num3);
			num4 = ((num4 >= mapRow) ? mapRow : num4);
		}
		else
		{
			num3 = ((num3 >= mapRow) ? (mapRow - 1) : num3);
			num4 = ((num4 >= mapRow) ? (mapRow - 1) : num4);
		}
		TileView tileView = null;
		if (listMapOpenPos == null)
		{
			listMapOpenPos = playerData.GetListOpenPos(mapId, mapRow * mapRow);
		}
		List<TileView> list = null;
		int num5 = 0;
		Point pos = new Point(0, 0);
		for (int i = num; i <= num3; i++)
		{
			for (int j = num2; j <= num4; j++)
			{
				pos.X = i;
				pos.Y = j;
				tileView = GetTileView(pos);
				if (tileView != null && Math.Abs(pos.X - point.X) + Math.Abs(pos.Y - point.Y) <= viewDistance)
				{
					tileView.SetActiveDark(active: false);
					list = tileView.GetListNeighbor();
					hashSetNeighbor.UnionWith(list);
					num5 = playerData.ConvertToPosInt(i, j);
					if (!listMapOpenPos.Contains(num5))
					{
						listMapOpenPos.Add(num5);
					}
				}
			}
		}
		SetZheZhaoRule();
	}

	private void InitTilesNew()
	{
		float num = 0f;
		float num2 = 0f;
		if (mapData != null)
		{
			num = mapData.ImageWidth;
			num2 = mapData.ImageHeight;
		}
		else if (spriteRenderer != null)
		{
			Rect textureRect = spriteRenderer.sprite.textureRect;
			num = textureRect.width;
			num2 = textureRect.height;
		}
		int num3 = (int)num;
		tileWidth = ((tileWidth == 0) ? MapManager.Instance.tileWidth : tileWidth);
		tileHeight = ((tileHeight == 0) ? MapManager.Instance.tileHeight : tileHeight);
		int num4 = 0;
		int num5 = 0;
		float x = 0f;
		float num6 = 0f;
		if (mapData != null)
		{
			x = (float)mapData.MapOffsetX * 0.0001f;
			num6 = (float)mapData.MapOffsetY * 0.0001f;
		}
		else if (spriteRenderer != null)
		{
			int num7 = 20;
			UnityEngine.Color[] pixels = spriteRenderer.sprite.texture.GetPixels(0, 0, num3, num7);
			int num8 = 0;
			float num9 = 0.1f;
			float num10 = 0f;
			for (int i = 0; i < num7; i++)
			{
				if (num4 > 1)
				{
					break;
				}
				num8 = 0;
				num4 = 0;
				for (int j = 0; j < num3; j++)
				{
					num5 = j + i * num3;
					UnityEngine.Color color = pixels[num5];
					if (Mathf.Abs(color.r - 1f) <= float.Epsilon && Mathf.Abs(color.g - 1f) <= float.Epsilon && Mathf.Abs(color.b - 1f) <= float.Epsilon)
					{
						if (num4 == 1)
						{
							num4 = 0;
							num8 = 0;
						}
					}
					else if (color.r > num9 && color.b > num9 && color.g > num9)
					{
						if (num8 == 0)
						{
							num10 = i;
							num8 = j;
							num4 = 1;
						}
						else
						{
							num4++;
						}
					}
					else if (num4 == 1)
					{
						num4 = 0;
						num8 = 0;
					}
				}
			}
			float num11 = num8;
			if (num4 > 1)
			{
				num11 = (((num4 & 1) != 1) ? ((float)(num8 + num4 / 2) + 0.5f) : ((float)(num8 + (num4 + 1) / 2)));
			}
			x = (num / 2f - num11) / (float)tileWidth;
			num6 = (0f - num10) / (float)tileWidth;
		}
		_transformMap.localPosition = new Vector3(x, num6);
		float f = num * 0.5f / (float)tileWidth;
		float num12 = num2 * 0.5f / (float)tileWidth;
		int num13 = Mathf.CeilToInt(f);
		int num14 = Mathf.CeilToInt(num12);
		int num15 = num13 * 2;
		halfColumn = num13;
		halfRow = num14 * 2;
		int num16 = halfRow * 2;
		startW = (float)(-num13) * tileW;
		startH = (float)(-num14) * tileH;
		TileView tileView = null;
		TileData tileData = null;
		TileCustomData tileCustomData = null;
		num5 = 0;
		mapRow = num16;
		mapColumn = num15;
		mapRow = ((mapRow > mapColumn) ? mapRow : mapColumn);
		Obstacles = new HashSet<Point>(mapRow * mapRow);
		if (false)
		{
			startW = x;
			startH = 0f - num12 + halfH + num6;
		}
		else
		{
			startW = 0f;
			startH = 0f - num12 + halfH;
		}
		if (MapManager.Instance != null && Singleton<GDataManager>.Instance != null)
		{
			mapConfig = Singleton<GDataManager>.Instance.GetMapConfigById(MapManager.Instance.mapId);
		}
		bool show = true;
		if (Singleton<PlayerDataManager>.Instance != null)
		{
			show = Singleton<PlayerDataManager>.Instance.IsShowMapWg();
		}
		for (int k = 0; k <= mapRow; k++)
		{
			for (int l = 0; l <= mapRow; l++)
			{
				Transform obj = UnityEngine.Object.Instantiate(MapManager.Instance.GetTileObject(0));
				obj.gameObject.SetActive(value: true);
				Point point = new Point(k, l);
				Vector3 localPosition = MapToWorld(point);
				tileData = new TileData
				{
					TileType = 1,
					X = point.X,
					Y = point.Y
				};
				if (tileData.PLayer == 0)
				{
					tileData.PLayer = (mapRow + mapColumn - (tileData.X + tileData.Y) + 1) * 5;
				}
				tileCustomData = new TileCustomData();
				tileView = obj.gameObject.AddComponent<TileView>();
				tileView.tile = tileData;
				tileView.tileCustomData = tileCustomData;
				obj.name = $"index:{num5} ({point.X},{point.Y})";
				obj.localPosition = localPosition;
				obj.SetParent(tran_tileRoot, worldPositionStays: false);
				if (GameManager.Instance != null)
				{
					tileView.ShowGrid(show);
				}
				dicTiles[point] = tileView;
				Obstacles.Add(point);
				if (mapConfig != null && !mapConfig.fog)
				{
					tileView.DestroyDrakObj();
				}
			}
		}
		SetTileViews();
	}

	public IEnumerator GetWORLDtoPoint(Transform trans, Point posInt)
	{
		yield return null;
		Vector3 position = trans.position;
		Point point = WorldToMap(position);
		Debug.LogError($"GetWORLDtoPoint: ({posInt.X},{posInt.Y}) pos: ({point.X},{point.Y}) vector3: ({position.x},{position.y},{position.z}) ");
	}

	public Vector3 MapToWorld(Point point)
	{
		return new Vector3(startW + (float)(point.Y - point.X) * halfW, startH + (float)(point.X + point.Y) * halfH, 0f);
	}

	public Point WorldToMap(Vector3 pos)
	{
		pos -= new Vector3(startW, startH);
		pos = new Vector3(pos.x / halfW, pos.y / halfH);
		return new Point(Mathf.RoundToInt((pos.y - pos.x) / 2f), Mathf.RoundToInt((pos.x + pos.y) / 2f));
	}

	private void InitTiles()
	{
		if (!(spriteRenderer != null))
		{
			return;
		}
		_transformMap = spriteRenderer.transform;
		Rect textureRect = spriteRenderer.sprite.textureRect;
		float width = textureRect.width;
		float height = textureRect.height;
		tileWidth = ((tileWidth == 0) ? MapManager.Instance.tileWidth : tileWidth);
		tileHeight = ((tileHeight == 0) ? MapManager.Instance.tileHeight : tileHeight);
		int num = Mathf.CeilToInt(width * 0.5f / (float)tileWidth);
		int num2 = Mathf.CeilToInt(height * 0.5f / (float)tileHeight);
		int num3 = num * 2;
		int num4 = num2 * 2;
		halfColumn = num;
		halfRow = num4;
		float num5 = 1f;
		float num6 = 0.5f;
		float num7 = num5 * 0.5f;
		float num8 = num6 * 0.5f;
		float num9 = (float)(-num) * num5;
		float num10 = (float)(-num2) * num6;
		int num11 = num4 * 2 + 1;
		TileView tileView = null;
		TileData tileData = null;
		TileCustomData tileCustomData = null;
		int num12 = 0;
		mapRow = num11;
		mapColumn = num3;
		Obstacles = new HashSet<Point>(mapColumn * mapRow);
		for (int i = 0; i < num11; i++)
		{
			int num13;
			int num14;
			float num15;
			float num16;
			if ((i & 1) > 0)
			{
				num13 = 0;
				num14 = num3;
				num15 = num7;
				num16 = 0f;
			}
			else
			{
				num13 = 1;
				num14 = num3 + 1;
				num15 = 0f;
				num16 = 0f;
			}
			for (int j = num13; j < num14; j++)
			{
				num12++;
				Transform obj = UnityEngine.Object.Instantiate(MapManager.Instance.GetTileObject(0));
				Vector3 vector = new Vector3(num15 + num9 + (float)j * num5, num16 + num10 + (float)i * num8, 0f);
				Point point = WorldToMap(vector);
				tileData = new TileData
				{
					TileType = 1,
					X = point.X,
					Y = point.Y
				};
				tileCustomData = new TileCustomData();
				tileView = obj.gameObject.AddComponent<TileView>();
				tileView.tile = tileData;
				tileView.tileCustomData = tileCustomData;
				obj.name = $"index:{num12} ({point.X},{point.Y})";
				obj.localPosition = vector;
				obj.SetParent(tran_tileRoot, worldPositionStays: false);
				dicTiles[point] = tileView;
				Obstacles.Add(point);
			}
		}
		SetTileViews();
	}

	public void LoadClound()
	{
	}

	public TileView GetTileView(Point pos)
	{
		TileView value = null;
		dicTiles.TryGetValue(pos, out value);
		return value;
	}

	public TileView GetTileView(int x, int y)
	{
		Point pos = new Point(x, y);
		return GetTileView(pos);
	}

	public void SetTileViews()
	{
		if (mapData == null)
		{
			return;
		}
		if (mapData.MapOffsetX != 0 || mapData.MapOffsetY != 0)
		{
			_transformMap.localPosition = new Vector3((float)mapData.MapOffsetX * 0.0001f, (float)mapData.MapOffsetY * 0.0001f);
		}
		TileView tileView = null;
		Point point = default(Point);
		Point point2 = new Point(0, 0);
		int num = 0;
		if (mapData.TileCustomDatas != null)
		{
			num = mapData.TileCustomDatas.Count;
		}
		int count = mapData.Tiles.Count;
		for (int i = 0; i < count; i++)
		{
			TileData tileData = mapData.Tiles[i];
			TileCustomData tileCustomData = null;
			if (i < num)
			{
				tileCustomData = mapData.TileCustomDatas[i];
			}
			else
			{
				tileCustomData = new TileCustomData();
				mapData.TileCustomDatas.Add(tileCustomData);
			}
			point.X = tileData.X;
			point.Y = tileData.Y;
			tileView = GetTileView(point);
			if (!tileView)
			{
				continue;
			}
			tileView.tile = tileData;
			tileView.tileCustomData = tileCustomData;
			tileView.SetTileType((TileType)tileData.TileType);
			if (tileData.Function != null && MapEditorUI.Instance != null && tileData.Function.FuncType == 1)
			{
				Transform aTransSend = MapManager.Instance.GetATransSend();
				aTransSend.SetParent(tileView._transform, worldPositionStays: false);
				tileView._transSend = aTransSend;
			}
			if (tileView.CanWalk())
			{
				Obstacles.Remove(point);
				dicTilesWalkable[point] = tileView;
				if (startPoint.X < 0)
				{
					startPoint.X = point.X;
					startPoint.Y = point.Y;
				}
				else
				{
					point2.X = point.X;
					point2.Y = point.Y;
				}
			}
			else
			{
				dicTilesWalkable.Remove(point);
				Obstacles.Add(point);
			}
		}
		upObjPath = $"file://{mapPath}G{mapData.MapId}_images/";
		if (mapData.Lights.Count > 0)
		{
			listLightData = new List<LightData>(mapData.Lights);
		}
		if (mapData.SpriteSheets == null || mapData.SpriteSheets.Count == 0)
		{
			LoadUpObjs();
		}
		else
		{
			LoadSpriteSheets();
		}
	}

	private void LoadSpriteSheets()
	{
		int num = 0;
		countSpriteSheets = mapData.SpriteSheets.Count;
		foreach (SpriteSheet spriteSheet in mapData.SpriteSheets)
		{
			num += spriteSheet.SpriteData.Count;
			LoadSpriteSheet(spriteSheet);
		}
	}

	private void LoadSpriteSheet(SpriteSheet spriteSheet)
	{
		HttpUtil.Instance.LoadSpriteSheet(upObjPath, spriteSheet, delegate
		{
			countDownloadSpriteSheets++;
			if (countDownloadSpriteSheets == countSpriteSheets)
			{
				LoadUpObjs();
			}
		});
	}

	private void LoadUpObjs()
	{
		if (mapData == null || mapData.UpObjs.Count == 0)
		{
			return;
		}
		bool ObjIsShow = true;
		foreach (UpObject upObject in mapData.UpObjs)
		{
			if (MapEditorUI.Instance == null)
			{
				if (playerData == null)
				{
					playerData = Singleton<GDataManager>.Instance.playerData;
				}
				ObjIsShow = FontImageShow(upObject.ImageText, upObject.ImageShow);
			}
			HttpUtil.Instance.LoadSprite(Path.Combine(upObjPath, upObject.ImageName), delegate(Sprite sprite)
			{
				AddUpObjectView(upObject, sprite, ObjIsShow);
			});
		}
	}

	private bool FontImageShow(string ImageText, string ImageShow)
	{
		if (playerData != null)
		{
			int realMapId = MapManager.GetRealMapId(mapId);
			if (playerData.m_allMapFrontImageShow != null && playerData.m_allMapFrontImageShow.ContainsKey(realMapId) && playerData.m_allMapFrontImageShow[realMapId].ContainsKey(ImageText))
			{
				if (!playerData.m_allMapFrontImageShow[realMapId][ImageText])
				{
					return false;
				}
			}
			else if (!string.IsNullOrEmpty(ImageText) && !string.IsNullOrEmpty(ImageShow) && ImageShow.Contains("1"))
			{
				return false;
			}
		}
		else if (!string.IsNullOrEmpty(ImageText) && !string.IsNullOrEmpty(ImageShow) && ImageShow.Contains("1"))
		{
			return false;
		}
		return true;
	}

	private void AddUpObjectView(UpObject upObject, Sprite sprite, bool isSHow = true)
	{
		if (!(sprite == null))
		{
			GameObject obj = new GameObject("preLayer");
			obj.layer = LayerMask.NameToLayer("PreLayer");
			obj.transform.localPosition = new Vector3((float)upObject.PosX * 0.0001f, (float)upObject.PosY * 0.0001f);
			obj.transform.localScale = Vector3.one;
			obj.transform.localEulerAngles = Vector3.zero;
			obj.transform.SetParent(_transformMap, worldPositionStays: false);
			SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = sprite;
			if (MapManager.Instance != null)
			{
				spriteRenderer.material = MapManager.Instance.material;
			}
			spriteRenderer.sortingOrder = upObject.Layer;
			sprite = null;
			obj.AddComponent<BoxCollider2D>();
			UpObjectView upObjectView = obj.AddComponent<UpObjectView>();
			upObjectView.upObject = upObject;
			obj.SetActive(isSHow);
			listUpObject.Add(upObjectView);
		}
	}

	public void UpdateMapFontImageShow()
	{
		if (listUpObject == null)
		{
			return;
		}
		GameObject gameObject = null;
		foreach (UpObjectView item in listUpObject)
		{
			bool active = FontImageShow(item.upObject.ImageText, item.upObject.ImageShow);
			item.gameObject.SetActive(active);
			if (item.upObject.ImageText.Contains("ZhiyinU") || item.upObject.ImageName == "U.png")
			{
				gameObject = MonoSingleton<ResManager>.Instance.GetAllObjByName("Spine/ZhiyinU");
				if (gameObject != null && item.transform.FindChildByName("ZhiyinU") == null)
				{
					GameObject obj = UnityEngine.Object.Instantiate(gameObject);
					obj.name = "ZhiyinU";
					obj.transform.SetParent(item.transform, worldPositionStays: false);
					obj.transform.localPosition = new Vector3(0f, 0f, 0f);
					obj.transform.localScale = Vector3.one;
					obj.GetComponent<Renderer>().sortingOrder = item.upObject.Layer;
					item.GetComponent<Renderer>().enabled = false;
				}
			}
			if (item.upObject.ImageText.Contains("ZhiyinD") || item.upObject.ImageName == "D.png")
			{
				gameObject = MonoSingleton<ResManager>.Instance.GetAllObjByName("Spine/ZhiyinD");
				if (gameObject != null && item.transform.FindChildByName("ZhiyinD") == null)
				{
					GameObject obj2 = UnityEngine.Object.Instantiate(gameObject);
					obj2.name = "ZhiyinD";
					obj2.transform.SetParent(item.transform, worldPositionStays: false);
					obj2.transform.localPosition = new Vector3(0f, 0f, 0f);
					obj2.transform.localScale = Vector3.one;
					obj2.GetComponent<Renderer>().sortingOrder = item.upObject.Layer;
					item.GetComponent<Renderer>().enabled = false;
				}
			}
			else if (item.upObject.ImageText.Contains("ZhiyinL") || item.upObject.ImageName == "L.png")
			{
				gameObject = MonoSingleton<ResManager>.Instance.GetAllObjByName("Spine/ZhiyinL");
				if (gameObject != null && item.transform.FindChildByName("ZhiyinL") == null)
				{
					GameObject obj3 = UnityEngine.Object.Instantiate(gameObject);
					obj3.name = "ZhiyinL";
					obj3.transform.SetParent(item.transform, worldPositionStays: false);
					obj3.transform.localPosition = new Vector3(0f, 0f, 0f);
					obj3.transform.localScale = Vector3.one;
					obj3.GetComponent<Renderer>().sortingOrder = item.upObject.Layer;
					item.GetComponent<Renderer>().enabled = false;
				}
			}
			else if (item.upObject.ImageText.Contains("ZhiyinR") || item.upObject.ImageName == "R.png")
			{
				gameObject = MonoSingleton<ResManager>.Instance.GetAllObjByName("Spine/ZhiyinR");
				if (gameObject != null && item.transform.FindChildByName("ZhiyinR") == null)
				{
					GameObject obj4 = UnityEngine.Object.Instantiate(gameObject);
					obj4.name = "ZhiyinR";
					obj4.transform.SetParent(item.transform, worldPositionStays: false);
					obj4.transform.localPosition = new Vector3(0f, 0f, 0f);
					obj4.transform.localScale = Vector3.one;
					obj4.GetComponent<Renderer>().sortingOrder = item.upObject.Layer;
					item.GetComponent<Renderer>().enabled = false;
				}
			}
			if (!item.upObject.ImageText.Contains("zonghuo") || string.IsNullOrEmpty(item.upObject.ImageShow))
			{
				continue;
			}
			Transform transform = item.transform.FindChildByName("Zonghuo");
			if (transform == null)
			{
				transform = UnityEngine.Object.Instantiate(MapManager.Instance.objZonghuo).transform;
				transform.SetParent(item.transform);
				transform.localPosition = zonghuoPos;
				transform.localScale = Vector3.one * 0.4f;
				transform.name = "Zonghuo";
			}
			SkeletonAnimation component = transform.GetComponent<SkeletonAnimation>();
			if (component != null)
			{
				if (transform.position.y < 0f)
				{
					component.GetComponent<MeshRenderer>().sortingOrder = 3559 + Mathf.Abs((int)(transform.position.y * 10f));
				}
				else
				{
					component.GetComponent<MeshRenderer>().sortingOrder = 3559 - (int)(transform.position.y * 10f);
				}
				component.timeScale = UnityEngine.Random.Range(0.8f, 1.2f);
				if (item.upObject.ImageText == "zonghuo1")
				{
					component.AnimationState.SetAnimation(0, "xiaohuo", loop: true);
				}
				else if (item.upObject.ImageText == "zonghuo2")
				{
					component.AnimationState.SetAnimation(0, "zhonghuo", loop: true);
				}
				else if (item.upObject.ImageText == "zonghuo3")
				{
					component.AnimationState.SetAnimation(0, "dahuo", loop: true);
				}
			}
		}
	}

	public void LoadLightData()
	{
		if (listLightItem != null || listLightData == null)
		{
			return;
		}
		int i = 0;
		while (i < listLightData.Count)
		{
			Light2DType lightType = (Light2DType)listLightData[i].LightType;
			if (ObjectPool.Instance != null)
			{
				Transform objByName = ObjectPool.Instance.GetObjByName(lightType.ToString());
				if (objByName != null)
				{
					objByName.position = listLightData[i].Pos.ToVector3();
					objByName.SetParent(MapManager.Instance.curretMapView._transform, worldPositionStays: true);
					objByName.gameObject.SetActive(value: true);
					LightItem lightItem = objByName.GetComponent<LightItem>();
					lightItem.UpdatetLightData(listLightData[i].Clone());
					if (lightItem.IsLightTypeCustom() && !string.IsNullOrEmpty(listLightData[i].ImageName))
					{
						HttpUtil.Instance.LoadSprite(Path.Combine(upObjPath, listLightData[i].ImageName), delegate(Sprite sprite)
						{
							if (sprite != null)
							{
								lightItem.SetSprite(sprite);
							}
							else
							{
								lightItem.LoadImageCustom(Path.Combine(upObjPath, listLightData[i].ImageName));
							}
						});
					}
					if (listLightItem == null)
					{
						listLightItem = new List<LightItem>(listLightData.Count);
					}
					listLightItem.Add(lightItem);
				}
			}
			int num = i + 1;
			i = num;
		}
	}

	public void ShowLight(bool show)
	{
		if (listLightItem == null)
		{
			if (!show)
			{
				return;
			}
			LoadLightData();
		}
		IsLightShow = show;
		if (listLightItem == null)
		{
			return;
		}
		int num = MapManager.Instance?.GetCurrMapId() ?? 0;
		for (int i = 0; i < listLightItem.Count; i++)
		{
			if (Singleton<GDataManager>.Instance != null && Singleton<GDataManager>.Instance.playerData != null)
			{
				if (show)
				{
					if (Singleton<GDataManager>.Instance.playerData.IsCloseMapLight(num, listLightItem[i].lightData.Name))
					{
						listLightItem[i].SetActive(active: false);
						continue;
					}
				}
				else if (Singleton<GDataManager>.Instance.playerData.IsOpenMapLight(num, listLightItem[i].lightData.Name))
				{
					listLightItem[i].SetActive(active: true);
					continue;
				}
			}
			listLightItem[i].SetActive(show);
		}
	}

	public void ShowLightByName(bool show, string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		if (listLightItem == null)
		{
			if (!show)
			{
				return;
			}
			LoadLightData();
		}
		if (listLightItem == null)
		{
			return;
		}
		foreach (LightItem item in listLightItem)
		{
			if (item.lightData != null && name.Equals(item.lightData.Name))
			{
				item.SetActive(show);
			}
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public Point GetIntPos(Vector3 pos)
	{
		absX = Mathf.Abs(pos.x) + 0.25f;
		absY = Mathf.Abs(pos.y) + 0.125f;
		int num = (int)(absX / 0.5f);
		int num2 = (int)(absY / 0.25f);
		if (((num + num2) & 1) == 1)
		{
			absX = Mathf.Abs(pos.x);
			absY = Mathf.Abs(pos.y);
			tempX = absX % 1f;
			tempY = absY % 0.5f;
			if (tempX > tempY)
			{
				num = ((tempX >= 0.5f) ? (num + 1) : (num - 1));
			}
			else
			{
				num2 = ((tempY >= 0.25f) ? (num2 + 1) : (num2 - 1));
			}
		}
		isBigZero = pos.x > Epsilon;
		num = (isBigZero ? num : (-num));
		isBigZero = pos.y > Epsilon;
		num2 = (isBigZero ? num2 : (-num2));
		num = (((num2 & 1) != 0) ? ((num - 1) / 2 + halfColumn) : ((num - 2) / 2 + halfColumn));
		num2 += halfRow;
		return new Point(num, num2);
	}

	public void ShowTilesName(bool active, int value = 0)
	{
		if (MapEditorUI.Instance != null)
		{
			MapEditorUI.Instance.CanvasTileName2.SetActive(active);
		}
		if (!active)
		{
			return;
		}
		if (listTileView == null)
		{
			listTileView = new List<TileView>();
		}
		else
		{
			listTileView.Clear();
		}
		foreach (TileView value2 in dicTiles.Values)
		{
			if (value2 != null && value2.CanWalk())
			{
				listTileView.Add(value2);
			}
		}
		if (!(MapEditorUI.Instance != null))
		{
			return;
		}
		TileView tileView = null;
		Text text = null;
		MapEditorUI.Instance.CanvasTileName2.transform.SimplePool(listTileView.Count, delegate(Transform trans, int index)
		{
			tileView = listTileView[index];
			trans.position = tileView._transform.position;
			text = trans.GetComponent<Text>();
			switch (value)
			{
			case 0:
				text.text = tileView.GetTileName();
				break;
			case 1:
				text.text = tileView.tile.PLayer.ToString();
				break;
			case 2:
				text.text = $"{tileView.tile.X},{tileView.tile.Y}";
				break;
			case 3:
			{
				text.text = tileView.tile.PLayer.ToString();
				RepeatedField<KeyValue> keyValue = tileView.tileCustomData.KeyValue;
				string text4 = string.Empty;
				if (keyValue.Count > 0)
				{
					foreach (KeyValue item in keyValue)
					{
						text4 = text4 + item.Value + ",";
					}
				}
				text.text = text4;
				break;
			}
			case 4:
			{
				string text3 = string.Empty;
				int num = tileView.tile.CloseDirection;
				if (num / 8 >= 1)
				{
					text3 += "西，";
					num %= 8;
				}
				if (num / 4 >= 1)
				{
					text3 += "南，";
					num %= 4;
				}
				if (num / 2 >= 1)
				{
					text3 += "东，";
					num %= 2;
				}
				if (num / 1 >= 1)
				{
					text3 += "北，";
				}
				text.text = text3;
				break;
			}
			case 6:
				text.text = $"{tileView.tile.Height}";
				break;
			case 7:
				text.text = ((tileView.tile.Function != null && tileView.tile.Function.FuncType == 5) ? "不可轻功" : "");
				break;
			case 8:
			{
				string text2 = ((tileView.tile.NameObj == null) ? "0" : tileView.tile.NameObj.Id.ToString());
				text.text = text2;
				break;
			}
			default:
				trans.GetComponent<Text>().text = tileView.GetTileName();
				break;
			}
		});
	}

	public void ShowTiles()
	{
		foreach (TileView value in dicTiles.Values)
		{
			value.SetTileColor();
			if (MapEditorUI.Instance != null)
			{
				value._transform.gameObject.SetActive(!value._transform.gameObject.activeSelf);
			}
		}
	}

	public void ShowTouchIds()
	{
		foreach (TileView value in dicTiles.Values)
		{
			value.SetColorTouchId(value.tile.TouchMsgIds.Count > 0);
			value._transform.gameObject.SetActive(value.tile.TouchMsgIds.Count > 0);
		}
	}

	public void ShowMap()
	{
		if (spriteRenderer != null)
		{
			spriteRenderer.enabled = !spriteRenderer.enabled;
		}
	}

	public void LoadMapImage(Transform mapTrans, Action callback = null)
	{
		if (spriteRenderer != null)
		{
			callback?.Invoke();
		}
		else
		{
			if (!(_transform != null) || !(mapTrans != null))
			{
				return;
			}
			if (mapData != null && mapData.MapSpriteSheet != null && mapData.MapSpriteSheet.SpriteData.Count != 0)
			{
				float centerFloat = 0.5f;
				float centerX = (float)mapData.ImageWidth * centerFloat;
				float centerY = (float)mapData.ImageHeight * centerFloat;
				float unitPerPixel = 0.01f;
				int count = mapData.MapSpriteSheet.SpriteData.Count;
				int tempCount = 0;
				{
					foreach (GMap.SpriteData spriteData in mapData.MapSpriteSheet.SpriteData)
					{
						string url = "file://" + string.Format("{0}G{2}_images/map/{1}.jpg", mapPath, spriteData.Name, mapData.MapId);
						HttpUtil.Instance.DownloadTexture2D(url, delegate(Texture2D texture)
						{
							tempCount++;
							if (texture != null)
							{
								texture.filterMode = FilterMode.Point;
								Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(centerFloat, centerFloat));
								GameObject obj = new GameObject(spriteData.Name);
								SpriteRenderer obj2 = obj.AddComponent<SpriteRenderer>();
								obj2.sprite = sprite;
								obj2.material = MapManager.Instance.material;
								Transform obj3 = obj.transform;
								obj3.localScale = Vector3.one;
								float tempX = (float)spriteData.X + (float)spriteData.Width * centerFloat;
								float tempY = (float)spriteData.Y + (float)spriteData.Height * centerFloat;
								tempX = (tempX - centerX) * unitPerPixel;
								tempY = (tempY - centerY) * unitPerPixel;
								obj3.localPosition = new Vector3(tempX, tempY);
								obj3.SetParent(mapTrans, worldPositionStays: false);
							}
							if (tempCount >= count)
							{
								callback?.Invoke();
							}
						});
					}
					return;
				}
			}
			callback?.Invoke();
		}
	}

	public void SaveMap(string path, string savePath, List<string> listImages)
	{
		MapData mapData = new MapData
		{
			MapId = mapId,
			MapName = mapName,
			ImageName = imageName
		};
		foreach (TileView value in dicTiles.Values)
		{
			mapData.Tiles.Add(value.tile);
			mapData.TileCustomDatas.Add(value.tileCustomData);
		}
		mapData.TileWidth = tileWidth;
		mapData.TileHeight = tileHeight;
		if (spriteRenderer != null)
		{
			Rect rect = spriteRenderer.sprite.rect;
			mapData.ImageWidth = (int)rect.width;
			mapData.ImageHeight = (int)rect.height;
		}
		else if (this.mapData != null)
		{
			mapData.ImageWidth = this.mapData.ImageWidth;
			mapData.ImageHeight = this.mapData.ImageHeight;
		}
		Vector3 localPosition = _transformMap.localPosition;
		mapData.MapOffsetX = (int)(localPosition.x * 10000f);
		mapData.MapOffsetY = (int)(localPosition.y * 10000f);
		List<string> list = new List<string>();
		Sprite sprite = null;
		List<Sprite> list2 = new List<Sprite>();
		if (listUpObject != null && listUpObject.Count > 0)
		{
			UpObject upObject = null;
			UpObjectView upObjectView = null;
			for (int i = 0; i < listUpObject.Count; i++)
			{
				upObjectView = listUpObject[i];
				upObject = upObjectView.upObject;
				upObject.Id = i;
				localPosition = upObjectView._transform.localPosition;
				upObject.PosX = (int)(localPosition.x * 10000f);
				upObject.PosY = (int)(localPosition.y * 10000f);
				upObject.Layer = upObjectView.spriteRenderer.sortingOrder;
				mapData.UpObjs.Add(upObject);
				if (!list.Contains(upObject.ImageName))
				{
					list.Add(upObject.ImageName);
					sprite = upObjectView.spriteRenderer.sprite;
					sprite.name = upObject.ImageName;
					list2.Add(sprite);
				}
			}
		}
		if (listImages != null)
		{
			for (int j = 0; j < listImages.Count; j++)
			{
				if (!list.Contains(listImages[j]))
				{
					list.Add(listImages[j]);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			ImageData imageData = new ImageData();
			imageData.ImageName = list[k];
			mapData.Images.Add(imageData);
		}
		if (listLightItem != null)
		{
			list.Clear();
			Vector3 position = _transform.position;
			LightItem lightItem = null;
			for (int l = 0; l < listLightItem.Count; l++)
			{
				lightItem = listLightItem[l];
				lightItem.SavePosition(position);
				mapData.Lights.Add(lightItem.lightData);
				if (!lightItem.IsLightTypeCustom())
				{
					continue;
				}
				if (lightItem.spriteRenderer == null)
				{
					lightItem.spriteRenderer = lightItem.rendererLight.GetComponent<SpriteRenderer>();
				}
				if (!(lightItem.spriteRenderer == null))
				{
					string item = lightItem.lightData.ImageName;
					if (!list.Contains(item))
					{
						list.Add(item);
						sprite = lightItem.spriteRenderer.sprite;
						sprite.name = item;
						list2.Add(sprite);
					}
				}
			}
		}
		else if (listLightData != null && listLightData.Count > 0)
		{
			mapData.Lights.Add(listLightData);
		}
		SpriteSheet spriteSheet = null;
		SpriteData spriteData = null;
		GMap.SpriteData spriteData2 = null;
		if (spriteRenderer != null)
		{
			List<SpriteData> spriteDatas;
			List<Texture2D> list3 = spriteRenderer.sprite.texture.SplitToTexture(2048, out spriteDatas);
			if (spriteDatas != null && list3 != null)
			{
				string text = string.Format("{1}/G{0}_images/map", mapData.MapId, savePath);
				FileUtil.CreateDirectory(text);
				mapData.MapSpriteSheet = new SpriteSheet();
				mapData.MapSpriteSheet.Name = string.Empty;
				for (int m = 0; m < spriteDatas.Count; m++)
				{
					spriteData = spriteDatas[m];
					spriteData2 = new GMap.SpriteData();
					spriteData2.X = spriteData.x;
					spriteData2.Y = spriteData.y;
					spriteData2.Width = spriteData.w;
					spriteData2.Height = spriteData.h;
					spriteData2.Name = spriteData.name;
					mapData.MapSpriteSheet.SpriteData.Add(spriteData2);
					FileUtil.SaveFile($"{text}/{spriteData.name}.jpg", list3[m].EncodeToJPG());
				}
			}
		}
		List<Picture> list4 = ImageUtil.PackSprites(list2, 2048, 2);
		if (list4 != null && list4.Count > 0)
		{
			Picture picture = null;
			string text2 = string.Format("{1}/G{0}_images", mapData.MapId, savePath);
			FileUtil.CreateDirectory(text2);
			for (int n = 0; n < list4.Count; n++)
			{
				picture = list4[n];
				picture.name = string.Format("G{1}_{0:D4}", n, mapId);
				FileUtil.SaveFile($"{text2}/{picture.name}.png", picture.texture.EncodeToPNG());
				spriteSheet = new SpriteSheet();
				spriteSheet.Name = picture.name;
				if (picture.listSprite != null)
				{
					for (int num = 0; num < picture.listSprite.Count; num++)
					{
						spriteData = picture.listSprite[num];
						spriteData2 = new GMap.SpriteData();
						spriteData2.X = spriteData.x;
						spriteData2.Y = spriteData.y;
						spriteData2.Width = spriteData.w;
						spriteData2.Height = spriteData.h;
						if (spriteData.xPadding)
						{
							spriteData2.Width -= picture.padding;
						}
						if (spriteData.yPadding)
						{
							spriteData2.Height -= picture.padding;
						}
						spriteData2.Name = spriteData.name;
						spriteSheet.SpriteData.Add(spriteData2);
					}
				}
				mapData.SpriteSheets.Add(spriteSheet);
				picture.Clear();
			}
			list4.Clear();
			list4 = null;
		}
		FileUtil.SaveFile(path, mapData.ToByteArray());
	}

	public Point GetPointWalkable(Point pos, Point toPos)
	{
		if (!dicTiles.ContainsKey(pos))
		{
			return pos;
		}
		if (dicTilesWalkable.Count == 0)
		{
			return pos;
		}
		if (pos.Equals(toPos))
		{
			return pos;
		}
		if (toPos.Y < 0)
		{
			toPos.Y = 0;
		}
		else if (toPos.Y >= mapRow)
		{
			toPos.Y = mapRow;
		}
		if (toPos.X < 0)
		{
			toPos.X = 0;
		}
		else if (toPos.X >= mapRow)
		{
			toPos.X = mapRow;
		}
		TileView value = null;
		dicTilesWalkable.TryGetValue(toPos, out value);
		if (value == null)
		{
			List<TileView> list = new List<TileView>(dicTilesWalkable.Values);
			list.Sort((TileView a, TileView b) => a.Point.GetSometricDistance(toPos) - b.Point.GetSometricDistance(toPos));
			value = list[0];
		}
		return value.Point;
	}

	public TileView GetOneCanWalkTile()
	{
		if (dicTilesWalkable.Count == 0)
		{
			return null;
		}
		List<TileView> list = new List<TileView>(dicTilesWalkable.Values);
		int index = UnityEngine.Random.Range(0, list.Count);
		return list[index];
	}

	public Point GetTargetPos()
	{
		return Point.Empty;
	}

	public void ShowTouchObj(List<string> listImages, List<TileView> listPosTileView, List<TouchData> showTouchDatas, HashSet<TouchData> hashSetTouchData, HashSet<TouchData> hashSetTouchDataMain, Dictionary<TouchData, int> dicTouchDataIndex, Dictionary<Vector3, int> dicTouchPosCount)
	{
		if (transTouchObj == null)
		{
			GameObject gameObject = new GameObject("TouchObjs");
			transTouchObj = gameObject.transform;
			transTouchObj.localPosition = Vector3.zero;
			transTouchObj.localScale = Vector3.one;
			transTouchObj.localEulerAngles = Vector3.zero;
			transTouchObj.SetParent(_transformMap, worldPositionStays: false);
			GameObject gameObject2 = new GameObject("TouchObjPos");
			transTouchObjPos = gameObject2.transform;
			transTouchObjPos.localPosition = Vector3.zero;
			transTouchObjPos.localScale = Vector3.one;
			transTouchObjPos.localEulerAngles = Vector3.zero;
			transTouchObjPos.SetParent(_transformMap, worldPositionStays: false);
			Transform obj = UnityEngine.Object.Instantiate(MapManager.Instance._transTouchObj);
			obj.name = "TouchObj";
			obj.gameObject.layer = LayerMask.NameToLayer("PreLayer");
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localScale = Vector3.one;
			obj.transform.localEulerAngles = Vector3.zero;
			obj.gameObject.SetActive(value: false);
			obj.SetParent(transTouchObj, worldPositionStays: false);
			UnityEngine.Object.Instantiate(obj).SetParent(transTouchObjPos, worldPositionStays: false);
			listHightlight.Clear();
		}
		int indexTouchData = showTouchDatas.Count - 1;
		List<string> list = new List<string>();
		for (int i = 0; i < showTouchDatas.Count; i++)
		{
			list.Add(showTouchDatas[i].name);
		}
		Transform transTouchTip = null;
		int count = 0;
		TileView tileView = null;
		List<string> listImagesNoShow = new List<string>();
		List<TileView> nowPosTileView = new List<TileView>();
		List<TouchData> nowTouchDatas = new List<TouchData>();
		new List<TouchData>();
		Vector3 pos;
		if (indexTouchData > -1)
		{
			if (showTouchDatasTemp == null)
			{
				showTouchDatasTemp = new List<TouchData>();
			}
			for (int num = indexTouchData; num >= 0; num--)
			{
				touchData = showTouchDatas[num];
				if (touchData != null && touchData.roleType >= 3)
				{
					if (!listImagesNoShow.Contains(touchData.imageScene))
					{
						listImagesNoShow.Add(touchData.imageScene);
					}
					if (!nowTouchDatas.Contains(touchData))
					{
						nowPosTileView.Add(listPosTileView[num]);
						nowTouchDatas.Add(touchData);
					}
				}
				int num2 = MapManager.Instance?.GetCurrMapId() ?? 0;
				if (!touchData.ShowInMap(num2) && !listImagesNoShow.Contains(touchData.imageScene))
				{
					listImagesNoShow.Add(touchData.imageScene);
				}
				transTouchTip = transTouchObj.Find(touchData.id.ToString());
				if (transTouchTip != null)
				{
					transTouchTip.SetAsFirstSibling();
					tileView = listPosTileView[num];
					pos = tileView.Postion;
					transTouchTip.position = pos;
					showTouchDatasTemp.Add(touchData);
					showTouchDatas.RemoveAt(num);
					listImages.RemoveAt(num);
					listPosTileView.RemoveAt(num);
					if (dicTouchPosCount.TryGetValue(pos, out count))
					{
						if (count > 1)
						{
							indexTouchData = dicTouchDataIndex[touchData];
							if (count == 2)
							{
								pos = PosArray2[indexTouchData];
							}
							else
							{
								pos = PosArray3[indexTouchData];
							}
							transTouchTip.position = tileView._transform.position + pos;
						}
						else
						{
							transTouchTip.position = pos;
						}
					}
					else
					{
						transTouchTip.position = pos;
					}
					SpriteRenderer component = transTouchTip.GetComponent<SpriteRenderer>();
					if (component != null)
					{
						component.sortingOrder = 4 - touchData.touchMapPos;
					}
					pos = tileView.Postion;
					transTouchTip.position = pos;
					SetTouchPos(transTouchTip, touchData.touchMapPos, touchData.id);
					Transform transform = transTouchTip.Find("touchTip");
					if (transform != null)
					{
						transform.gameObject.SetActive(hashSetTouchData != null && hashSetTouchData.Contains(touchData));
					}
					Transform transform2 = transTouchTip.Find("touchTipMain");
					if (transform2 != null)
					{
						transform2.gameObject.SetActive(hashSetTouchDataMain != null && hashSetTouchDataMain.Contains(touchData));
					}
				}
			}
		}
		int tempCount = 0;
		if (showTouchDatasTemp != null)
		{
			tempCount = showTouchDatasTemp.Count;
			showTouchDatasTemp.Clear();
		}
		Vector3 fangziPos = new Vector3(0f, 0.7f, 0f);
		Vector3 qitaPos = new Vector3(0f, 0.5f, 0f);
		transTouchObj.SimplePool(tempCount + listImages.Count, delegate(Transform trans, int index)
		{
			if (tempCount < index + 1)
			{
				index -= tempCount;
				tileView = listPosTileView[index];
				touchData = showTouchDatas[index];
				if (!string.IsNullOrEmpty(touchData.imageScene))
				{
					BoxCollider boxCollider = trans.gameObject.GetComponent<BoxCollider>();
					if (boxCollider == null)
					{
						boxCollider = trans.gameObject.AddComponent<BoxCollider>();
					}
					boxCollider.size = new Vector3(0.75f, 0.75f, 1f);
					boxCollider.enabled = true;
					ClickHandler clickHandler = trans.gameObject.GetComponent<ClickHandler>();
					if (clickHandler == null)
					{
						clickHandler = trans.gameObject.AddComponent<ClickHandler>();
					}
					clickHandler.touchData = touchData;
					clickHandler.Name = touchData.name;
				}
				else
				{
					BoxCollider component2 = trans.gameObject.GetComponent<BoxCollider>();
					if ((bool)component2)
					{
						component2.enabled = false;
					}
				}
				if (touchData.roleType >= 3)
				{
					nowPosTileView.Add(tileView);
					nowTouchDatas.Add(touchData);
					if (!npcTipsList.Contains((tileView, touchData, trans)))
					{
						npcTipsList.Add((tileView, touchData, trans));
					}
				}
				else if (!string.IsNullOrEmpty(touchData.avatarData))
				{
					nowPosTileView.Add(tileView);
					nowTouchDatas.Add(touchData);
					if (!npcTipsList.Contains((tileView, touchData, trans)))
					{
						npcTipsList.Add((tileView, touchData, trans));
					}
				}
				pos = tileView.Postion;
				count = dicTouchPosCount[pos];
				if (dicTouchPosCount.TryGetValue(pos, out count))
				{
					if (count > 1)
					{
						indexTouchData = dicTouchDataIndex[touchData];
						if (count == 2)
						{
							pos = PosArray2[indexTouchData];
						}
						else
						{
							pos = PosArray3[indexTouchData];
						}
						trans.position = tileView._transform.position + pos;
						SetTouchPos(trans, touchData.touchMapPos, touchData.id);
					}
					else
					{
						trans.position = pos;
						SetTouchPos(trans, touchData.touchMapPos, touchData.id);
					}
				}
				else
				{
					trans.position = pos;
					SetTouchPos(trans, touchData.touchMapPos, touchData.id);
				}
				transTouchTip = trans.Find("touchTip");
				if (transTouchTip != null)
				{
					transTouchTip.gameObject.SetActive(hashSetTouchData != null && hashSetTouchData.Contains(touchData));
					if (tileView != null && tileView.GetTileType() == TileType.WalkableHide)
					{
						transTouchTip.localPosition = fangziPos;
					}
					if (string.IsNullOrEmpty(touchData.avatarData))
					{
						transTouchTip.localPosition = qitaPos;
					}
				}
				transTouchTip = trans.Find("touchTipMain");
				if (transTouchTip != null)
				{
					transTouchTip.gameObject.SetActive(hashSetTouchDataMain != null && hashSetTouchDataMain.Contains(touchData));
					if (tileView != null && tileView.GetTileType() == TileType.WalkableHide)
					{
						transTouchTip.localPosition = fangziPos;
					}
					if (string.IsNullOrEmpty(touchData.avatarData))
					{
						transTouchTip.localPosition = qitaPos;
					}
				}
				trans.name = touchData.id.ToString();
				SpriteRenderer spriteRenderer = trans.GetComponent<SpriteRenderer>();
				if (spriteRenderer == null)
				{
					spriteRenderer = trans.gameObject.AddComponent<SpriteRenderer>();
				}
				spriteRenderer.sprite = null;
				if (trans.name.Length < 10)
				{
					trans.gameObject.SetActive(value: false);
				}
				if (!listImagesNoShow.Contains(listImages[index]))
				{
					Singleton<GDataManager>.Instance.LoadHeaderYuan(null, listImages[index], delegate(Sprite sprite)
					{
						if (!(sprite == null))
						{
							spriteRenderer.sprite = sprite;
							if (MapManager.Instance != null)
							{
								spriteRenderer.material = MapManager.Instance.material;
							}
							trans.gameObject.SetActive(value: true);
							listHightlight.Add(spriteRenderer);
						}
					});
				}
			}
		});
		MakeMapNpcList(nowPosTileView, nowTouchDatas);
	}

	public void ShowHighlight(bool bhighlight)
	{
		if (listHightlight == null || listHightlight.Count == 0)
		{
			return;
		}
		foreach (SpriteRenderer item in listHightlight)
		{
			item.material = (bhighlight ? MapManager.Instance.outline : MapManager.Instance.material);
		}
	}

	public void OnUpDateTsSceneImage(bool isQzUpdata = false)
	{
		int realMapId = MapManager.GetRealMapId(mapId);
		if (m_touchTsImage.ContainsKey(realMapId) && m_touchTsImage[realMapId].Count > 0 && !isQzUpdata)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.addNewTouchData == null)
		{
			return;
		}
		if (m_touchTsImage.ContainsKey(realMapId))
		{
			foreach (GameObject item in m_touchTsImage[realMapId])
			{
				if (item != null)
				{
					UnityEngine.Object.Destroy(item);
				}
			}
			m_touchTsImage[realMapId].Clear();
		}
		List<GameObject> list = new List<GameObject>();
		foreach (int key in playerData.addNewTouchData.Keys)
		{
			if (realMapId != key)
			{
				continue;
			}
			for (int i = 0; i < playerData.addNewTouchData[key].Count; i++)
			{
				TouchData touchData = playerData.addNewTouchData[key][i];
				if (string.IsNullOrEmpty(touchData.imageScene))
				{
					continue;
				}
				GameObject touchObjs = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefab/TsSceneImage"));
				Point pos = new Point(touchData.posX, touchData.posY);
				TileView tileView = MapManager.Instance.curretMapView.GetTileView(pos);
				touchObjs.transform.SetParent(_transformMap, worldPositionStays: false);
				Vector3 vector = new Vector3(touchData.posMoveX, touchData.posMoveY, 0f);
				touchObjs.transform.position = tileView.Postion + vector;
				touchObjs.transform.localScale = Vector3.one;
				touchObjs.transform.localEulerAngles = Vector3.zero;
				SpriteRenderer spriteRenderer = touchObjs.GetComponent<SpriteRenderer>();
				string isSpine = touchData.isSpine;
				int iconOrder = touchData.iconOrder;
				if (!string.IsNullOrEmpty(isSpine))
				{
					GameObject gameObject = MonoSingleton<ResManager>.Instance.InstantiateObjByNameAll(touchObjs.transform, "spine/" + isSpine);
					if ((bool)gameObject && gameObject.GetComponent<Renderer>() != null)
					{
						gameObject.GetComponent<Renderer>().sortingOrder = 800;
					}
				}
				else
				{
					Singleton<GDataManager>.Instance.LoadHeaderYuan(null, touchData.imageScene, delegate(Sprite sprite)
					{
						if (!(sprite == null) && !(spriteRenderer == null))
						{
							spriteRenderer.sprite = sprite;
							if (MapManager.Instance != null)
							{
								spriteRenderer.material = MapManager.Instance.material;
							}
							spriteRenderer.sortingOrder = iconOrder;
							touchObjs.gameObject.SetActive(value: true);
						}
					});
				}
				BoxCollider boxCollider = touchObjs.GetComponent<BoxCollider>();
				if (boxCollider == null)
				{
					boxCollider = touchObjs.AddComponent<BoxCollider>();
				}
				boxCollider.size = new Vector3(0.75f, 0.75f, 1f);
				boxCollider.enabled = true;
				ClickHandler clickHandler = touchObjs.GetComponent<ClickHandler>();
				if (clickHandler == null)
				{
					clickHandler = touchObjs.AddComponent<ClickHandler>();
				}
				clickHandler.touchData = touchData;
				clickHandler.Name = touchData.name;
				Canvas componentInChildren = touchObjs.GetComponentInChildren<Canvas>();
				if (!string.IsNullOrEmpty(touchData.showNameOnScene))
				{
					componentInChildren.gameObject.SetActive(value: true);
					componentInChildren.worldCamera = Camera.main;
					componentInChildren.transform.Find("name").GetComponent<Text>().text = touchData.showNameOnScene;
				}
				else
				{
					componentInChildren.gameObject.SetActive(value: false);
				}
				list.Add(touchObjs);
			}
			break;
		}
		m_touchTsImage[realMapId] = list;
	}

	private void OnUpdateTouch()
	{
		foreach (var npcTips in npcTipsList)
		{
			Transform transform = npcTips.Item3.Find("touchTip");
			if (transform != null)
			{
				transform.localPosition = GetTouchTipPos(npcTips.Item1, npcTips.Item2);
			}
			transform = npcTips.Item3.Find("touchTipMain");
			if (transform != null)
			{
				transform.localPosition = GetTouchTipPos(npcTips.Item1, npcTips.Item2);
			}
		}
	}

	private Vector3 GetTouchTipPos(TileView tileView, TouchData touchData)
	{
		Dictionary<string, NpcEntity> npcEntityList = Singleton<NpcManager>.Instance.GetNpcEntityList();
		MakeNpcData makeNpcData = null;
		float x = 0f;
		float num = 0f;
		foreach (NpcEntity value in npcEntityList.Values)
		{
			makeNpcData = value.GetData();
			NpcStandStyle npcStandStyle = value.GetNpcStandStyle();
			if (makeNpcData != null && makeNpcData.touchId == touchData.id)
			{
				num = ((touchData.roleType != 2 && touchData.roleType != 3) ? 1.3f : 0.7f);
				switch (npcStandStyle)
				{
				case NpcStandStyle.Stand_Left:
					x = -0.5f;
					break;
				case NpcStandStyle.Stand_Down:
					num += -0.3f;
					break;
				case NpcStandStyle.Stand_Right:
				case NpcStandStyle.Stand_ShenL:
					x = 0.7f;
					break;
				case NpcStandStyle.Stand_Middle:
					break;
				}
				break;
			}
		}
		return new Vector3(x, num, 0f);
	}

	private void SetTouchPos(Transform trans, int style, int touchId = 0)
	{
		Dictionary<int, TouchPosData> dicTouchPosData = Singleton<GDataManager>.Instance.dicTouchPosData;
		if (dicTouchPosData.ContainsKey(touchId))
		{
			trans.localPosition = new Vector3(dicTouchPosData[touchId].posX, dicTouchPosData[touchId].posY, 0f);
			trans.localScale = Vector3.one * dicTouchPosData[touchId].scale;
			if (trans.childCount > 0)
			{
				for (int i = 0; i < trans.childCount; i++)
				{
					trans.GetChild(i).transform.localScale = new Vector3(0.4f, 0.4f, 0.4f) * (2f - dicTouchPosData[touchId].scale);
				}
			}
			if ((bool)trans.GetComponent<Renderer>())
			{
				trans.GetComponent<Renderer>().sortingOrder = dicTouchPosData[touchId].layer;
			}
			return;
		}
		Vector3 vector = Vector3.zero;
		switch (style)
		{
		case 1:
		case 2:
			vector = new Vector3(-0.5f, 0f, 0f);
			break;
		case 3:
			vector = new Vector3(0.5f, 0f, 0f);
			break;
		}
		trans.localPosition += vector;
		if ((bool)trans.GetComponent<Renderer>() && trans.GetComponent<Renderer>().sortingOrder <= 0)
		{
			trans.GetComponent<Renderer>().sortingOrder = 1;
		}
		if ((bool)trans.GetComponent<Renderer>() && touchId == 1150003101)
		{
			trans.GetComponent<Renderer>().sortingOrder = 355;
		}
	}

	private void MakeMapNpcList(List<TileView> listPosTileView, List<TouchData> showTouchDatas)
	{
		_ = Singleton<GDataManager>.Instance.playerData.m_touch;
		for (int num = showTouchDatas.Count - 1; num >= 0; num--)
		{
			_ = Singleton<PlayerDataManager>.Instance.MakeJqNpcByNpcId(showTouchDatas[num], listPosTileView[num].Point) == null;
		}
	}

	private void MakeMapNpcSuiJi()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int num = MapManager.Instance?.GetCurrMapId() ?? 0;
		_ = Singleton<GDataManager>.Instance.m_kongDiDataDic;
		if (playerData.m_nPCDataDic == null)
		{
			return;
		}
		foreach (KeyValuePair<int, NPCData> item in playerData.m_nPCDataDic)
		{
			if (item.Value.birthplace != 0 && !item.Value.isGymsGuarder)
			{
				if (item.Value.point == new Point(-1, -1))
				{
					item.Value.ResetPoint();
				}
				MakeNpcData data = new MakeNpcData
				{
					MyData = item.Value,
					targetTran = MapManager.Instance.tran_npcRoot,
					WeaponType = WeaponType.拳,
					point = item.Value.point,
					myDirection = MyDirection.Down,
					npcId_createType = "sj_" + item.Value.id,
					mapId = num,
					jqNpc = false
				};
				if (item.Value.birthplace == num)
				{
					Singleton<NpcManager>.Instance.MakeNpcEntity(data, suijiNpc: true);
				}
			}
		}
	}

	public void HideTouchObjTip(int touchId)
	{
		if (transTouchObj == null)
		{
			return;
		}
		Transform transform = transTouchObj.Find(touchId.ToString());
		if (transform != null)
		{
			Transform transform2 = transform.Find("touchTip");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(value: false);
			}
			transform2 = transform.Find("touchTipMain");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(value: false);
			}
		}
	}

	public void HideTouchObjTipPos(int touchId)
	{
		if (transTouchObjPos == null)
		{
			return;
		}
		Transform transform = transTouchObjPos.Find(touchId.ToString());
		if (transform != null)
		{
			Transform transform2 = transform.Find("touchTip");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(value: false);
			}
			transform2 = transform.Find("touchTipMain");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(value: false);
			}
		}
	}

	public void ShowTouchObjTip(HashSet<TouchData> hashSetTouchData, HashSet<TouchData> hashSetTouchDataMain)
	{
		if (transTouchObj == null)
		{
			return;
		}
		Transform transform = null;
		Transform transform2 = null;
		int num = 0;
		TouchData touchData = null;
		bool flag = false;
		for (int i = 0; i < transTouchObj.childCount; i++)
		{
			transform = transTouchObj.GetChild(i);
			if (!transform.gameObject.activeSelf)
			{
				continue;
			}
			flag = false;
			num = transform.name.ToInt();
			if (hashSetTouchData != null && num > 0)
			{
				touchData = Singleton<GDataManager>.Instance.GetTouchDataById(num);
				if (touchData != null)
				{
					flag = hashSetTouchData.Contains(touchData);
				}
			}
			transform2 = transform.Find("touchTip");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(flag);
			}
			flag = false;
			if (hashSetTouchDataMain != null && touchData != null)
			{
				flag = hashSetTouchDataMain.Contains(touchData);
			}
			transform2 = transform.Find("touchTipMain");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(flag);
			}
			touchData = null;
		}
	}

	public bool IsTouchObjActive()
	{
		if (transTouchObj != null)
		{
			return transTouchObj.gameObject.activeSelf;
		}
		return true;
	}

	public void SetActiveTouchObjs(bool active)
	{
		if (transTouchObj != null)
		{
			transTouchObj.gameObject.SetActive(active);
		}
		if (transTouchObjPos != null)
		{
			transTouchObjPos.gameObject.SetActive(active);
		}
	}

	public void ShowTouchObjTip(List<Vector3> listPosShowTip, List<Vector3> listPosShowTipMain)
	{
		if (transTouchObjPos == null && listPosShowTip != null)
		{
			return;
		}
		int countMain = listPosShowTipMain.Count;
		bool isMain = false;
		SkeletonAnimation skeleton = null;
		transTouchObjPos.SimplePool(countMain + listPosShowTip.Count, delegate(Transform trans, int index)
		{
			isMain = index < countMain;
			if (isMain)
			{
				trans.position = listPosShowTipMain[index];
			}
			else
			{
				trans.position = listPosShowTip[index - countMain];
			}
			Transform transform = trans.Find("touchTip");
			if (transform != null)
			{
				transform.localPosition = Vector3.zero;
				transform.gameObject.SetActive(!isMain);
				skeleton = transform.GetComponent<SkeletonAnimation>();
				if ((bool)skeleton)
				{
					skeleton.GetComponent<Renderer>().sortingOrder = 9999;
				}
			}
			Transform transform2 = trans.Find("touchTipMain");
			if (transform2 != null)
			{
				transform2.localPosition = Vector3.zero;
				transform2.gameObject.SetActive(isMain);
				skeleton = transform2.GetComponent<SkeletonAnimation>();
				if ((bool)skeleton)
				{
					skeleton.GetComponent<Renderer>().sortingOrder = 9999;
				}
			}
		});
	}

	public List<TileView> GetCanFlyTiles(TileView tileView)
	{
		if (listTilesCanFly == null)
		{
			listTilesCanFly = new List<TileView>();
		}
		else
		{
			listTilesCanFly.Clear();
		}
		TileData tile = tileView.tile;
		TileData tileData = null;
		TileView tileView2 = null;
		int height = tile.Height;
		int num = 5;
		int num2 = 2;
		for (int i = 1; i <= num; i++)
		{
			Point pos = new Point(tile.X, tile.Y + i);
			tileView2 = GetTileView(pos);
			if (!(tileView2 != null))
			{
				break;
			}
			if (tileView2.CanWalk())
			{
				tileData = tileView2.tile;
				if ((tileData.Function == null || tileData.Function.FuncType != 5) && Mathf.Abs(height - tileData.Height) <= num2)
				{
					listTilesCanFly.Add(tileView2);
				}
			}
		}
		for (int j = 1; j <= num; j++)
		{
			Point pos = new Point(tile.X - j, tile.Y);
			tileView2 = GetTileView(pos);
			if (!(tileView2 != null))
			{
				break;
			}
			if (tileView2.CanWalk())
			{
				tileData = tileView2.tile;
				if ((tileData.Function == null || tileData.Function.FuncType != 5) && Mathf.Abs(height - tileData.Height) <= num2)
				{
					listTilesCanFly.Add(tileView2);
				}
			}
		}
		for (int k = 1; k <= num; k++)
		{
			Point pos = new Point(tile.X, tile.Y - k);
			tileView2 = GetTileView(pos);
			if (!(tileView2 != null))
			{
				break;
			}
			if (tileView2.CanWalk())
			{
				tileData = tileView2.tile;
				if ((tileData.Function == null || tileData.Function.FuncType != 5) && Mathf.Abs(height - tileData.Height) <= num2)
				{
					listTilesCanFly.Add(tileView2);
				}
			}
		}
		for (int l = 1; l <= num; l++)
		{
			Point pos = new Point(tile.X + l, tile.Y);
			tileView2 = GetTileView(pos);
			if (!(tileView2 != null))
			{
				break;
			}
			if (tileView2.CanWalk())
			{
				tileData = tileView2.tile;
				if ((tileData.Function == null || tileData.Function.FuncType != 5) && Mathf.Abs(height - tileData.Height) <= num2)
				{
					listTilesCanFly.Add(tileView2);
				}
			}
		}
		return listTilesCanFly;
	}

	public List<TileView> GetCanFlyTilesSquare(TileView tileView)
	{
		if (listTilesCanFly == null)
		{
			listTilesCanFly = new List<TileView>();
		}
		else
		{
			listTilesCanFly.Clear();
		}
		TileData tile = tileView.tile;
		TileData tileData = null;
		TileView tileView2 = null;
		int height = tile.Height;
		int num = 3;
		int num2 = 2;
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				Point pos = new Point(tile.X + i, tile.Y + j);
				tileView2 = GetTileView(pos);
				if (tileView2 != null && !listTilesCanFly.Contains(tileView2) && tileView2.CanWalk())
				{
					tileData = tileView2.tile;
					if ((tileData.Function == null || tileData.Function.FuncType != 5) && Mathf.Abs(height - tileData.Height) <= num2)
					{
						listTilesCanFly.Add(tileView2);
					}
				}
			}
		}
		if (listTilesCanFly.Count == 0)
		{
			for (int k = -num; k <= num; k++)
			{
				for (int l = -num; l <= num; l++)
				{
					Point pos = new Point(tile.X + k, tile.Y + l);
					tileView2 = GetTileView(pos);
					if (tileView2 != null && !listTilesCanFly.Contains(tileView2))
					{
						listTilesCanFly.Add(tileView2);
					}
				}
			}
		}
		return listTilesCanFly;
	}

	public void AddLightItem(LightItem lightItem)
	{
		if (listLightItem == null)
		{
			listLightItem = new List<LightItem>();
		}
		listLightItem.Add(lightItem);
	}
}
