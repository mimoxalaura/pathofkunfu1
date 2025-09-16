using System.Collections.Generic;
using System.Drawing;
using GMap;
using GProject.Data;
using UnityEngine;
using UnityEngine.UI;

public class TileView : MonoBehaviour
{
	public TileData tile;

	public TileCustomData tileCustomData;

	public Transform _transform;

	private SpriteRenderer spriteRenderer;

	[SerializeField]
	public Transform _transSend;

	private GameObject darkObj;

	private GameObject Rule;

	private GameObject Rule_1;

	private GameObject Rule_2;

	private GameObject Rule_3;

	private GameObject Rule_4;

	private Dictionary<MyDirection, TileView> dicNeighbor;

	private SpriteRenderer darkSpriteRenderer;

	private static MaterialPropertyBlock materialPropertyBlock;

	private MyDirection darkDirection;

	private TileView tileView;

	private List<TileView> listNeighbor;

	private Dictionary<MyDirection, TileView> dicNeighbor_Perfect;

	public static int removeCount;

	private Point _point;

	private GameObject objCanvasTileName;

	private Text textTileName;

	public Point Point
	{
		get
		{
			_point.X = tile.X;
			_point.Y = tile.Y;
			return _point;
		}
	}

	public Vector3 Postion => _transform.position;

	private void Awake()
	{
		spriteRenderer = GetComponent<SpriteRenderer>();
		_transform = base.transform;
		InitDarkObj();
		if (Rule == null)
		{
			Rule = base.transform.FindChildByName("Rule").gameObject;
			if ((bool)Rule)
			{
				Rule_1 = Rule.transform.FindChildByName("1").gameObject;
				Rule_2 = Rule.transform.FindChildByName("2").gameObject;
				Rule_3 = Rule.transform.FindChildByName("3").gameObject;
				Rule_4 = Rule.transform.FindChildByName("4").gameObject;
			}
		}
	}

	public void ShowGrid(bool show)
	{
		if (spriteRenderer != null)
		{
			spriteRenderer.enabled = show;
		}
	}

	private void OnDestroy()
	{
		darkSpriteRenderer = null;
		DestroyDrakObj();
		if (listNeighbor != null)
		{
			listNeighbor.Clear();
			listNeighbor = null;
		}
		if (dicNeighbor != null)
		{
			dicNeighbor.Clear();
			dicNeighbor = null;
		}
	}

	private void Start()
	{
		SetTileColor();
	}

	public string GetCustomAttributeByKey(string key)
	{
		if (tileCustomData != null && tileCustomData.KeyValue != null)
		{
			foreach (KeyValue item in tileCustomData.KeyValue)
			{
				if (item.Key.Equals(key))
				{
					return item.Value;
				}
			}
		}
		return string.Empty;
	}

	public void SetEdgeDirection()
	{
	}

	private MyDirection GetDirectionDrak()
	{
		return darkDirection;
	}

	public List<TileView> GetListNeighbor()
	{
		if (listNeighbor != null)
		{
			return listNeighbor;
		}
		SetNeighbor();
		if (dicNeighbor.Count == 0)
		{
			listNeighbor = new List<TileView>(0);
			return listNeighbor;
		}
		listNeighbor = new List<TileView>(dicNeighbor.Values);
		return listNeighbor;
	}

	public void SetNeighbor()
	{
		if (dicNeighbor == null)
		{
			dicNeighbor = new Dictionary<MyDirection, TileView>(4);
			Point pos = new Point(tile.X, tile.Y + 1);
			TileView tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor[MyDirection.Up] = tileView;
			}
			pos = new Point(tile.X - 1, tile.Y);
			tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor[MyDirection.Right] = tileView;
			}
			pos = new Point(tile.X, tile.Y - 1);
			tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor[MyDirection.Down] = tileView;
			}
			pos = new Point(tile.X + 1, tile.Y);
			tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor[MyDirection.Left] = tileView;
			}
			pos = new Point(tile.X - 1, tile.Y + 1);
			tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor[MyDirection.UP_Right] = tileView;
			}
			pos = new Point(tile.X - 1, tile.Y - 1);
			tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor[MyDirection.Right_Down] = tileView;
			}
			pos = new Point(tile.X + 1, tile.Y - 1);
			tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor[MyDirection.Left_Down] = tileView;
			}
			pos = new Point(tile.X + 1, tile.Y + 1);
			tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor[MyDirection.UP_Left] = tileView;
			}
		}
	}

	public bool IsNeighbor(TileView target)
	{
		SetNeighbor();
		return dicNeighbor.ContainsValue(target);
	}

	public bool IsNeighbor_Perfect(TileView target)
	{
		if (dicNeighbor_Perfect == null)
		{
			dicNeighbor_Perfect = new Dictionary<MyDirection, TileView>(4);
			Point pos = new Point(tile.X, tile.Y + 1);
			TileView tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor_Perfect[MyDirection.Up] = tileView;
			}
			pos = new Point(tile.X - 1, tile.Y);
			tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor_Perfect[MyDirection.Right] = tileView;
			}
			pos = new Point(tile.X, tile.Y - 1);
			tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor_Perfect[MyDirection.Down] = tileView;
			}
			pos = new Point(tile.X + 1, tile.Y);
			tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				dicNeighbor_Perfect[MyDirection.Left] = tileView;
			}
		}
		return dicNeighbor_Perfect.ContainsValue(target);
	}

	public void InitDarkObj()
	{
		if (!(darkObj != null))
		{
			Transform transform = _transform.Find("TileDark");
			if (transform != null)
			{
				darkObj = transform.gameObject;
			}
		}
	}

	public void DestroyDrakObj()
	{
		if (darkObj != null)
		{
			Object.Destroy(darkObj);
			darkObj = null;
		}
	}

	public void SetActiveDark(bool active)
	{
		if (!(darkObj == null))
		{
			darkObj.SetActive(active);
		}
	}

	public void SetZheZhaoRuleShow(List<int> showList)
	{
		if (darkObj == null || Rule == null || Rule_1 == null || Rule_2 == null || Rule_3 == null || Rule_4 == null)
		{
			return;
		}
		darkObj.gameObject.SetActive(value: false);
		Rule.gameObject.SetActive(value: true);
		using List<int>.Enumerator enumerator = showList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch (enumerator.Current)
			{
			case 1:
				Rule_1.gameObject.SetActive(value: true);
				break;
			case 2:
				Rule_2.gameObject.SetActive(value: true);
				break;
			case 3:
				Rule_4.gameObject.SetActive(value: true);
				break;
			case 4:
				Rule_3.gameObject.SetActive(value: true);
				break;
			}
		}
	}

	public void CloseZheZhaoRuleShow()
	{
		Rule_1.gameObject.SetActive(value: false);
		Rule_2.gameObject.SetActive(value: false);
		Rule_3.gameObject.SetActive(value: false);
		Rule_4.gameObject.SetActive(value: false);
	}

	public bool IsShowDark()
	{
		if (darkObj == null)
		{
			return false;
		}
		return darkObj.activeSelf;
	}

	private void RemoveSpriteRenderer()
	{
		if (spriteRenderer != null && GameManager.Instance != null)
		{
			removeCount++;
			Object.Destroy(spriteRenderer);
			spriteRenderer = null;
		}
	}

	public void SetTileType(TileType _tileType)
	{
		if (tile != null)
		{
			tile.TileType = (int)_tileType;
			SetTileColor();
		}
	}

	public void SetTileColor()
	{
		if (tile != null && !(spriteRenderer == null) && !(GameManager.Instance != null))
		{
			switch (tile.GetTileType())
			{
			case TileType.Block:
				spriteRenderer.color = new UnityEngine.Color(0.3007654f, 0.561906f, 61f / 106f, 0.4f);
				break;
			case TileType.Walkable:
				spriteRenderer.color = new UnityEngine.Color(0f, 1f, 0f, 0.4f);
				break;
			case TileType.WalkableHide:
				spriteRenderer.color = new UnityEngine.Color(0f, 0f, 1f, 0.4f);
				break;
			}
		}
	}

	public void SetColorTouchId(bool hasTouchId)
	{
		if (!(spriteRenderer == null))
		{
			spriteRenderer.color = new UnityEngine.Color(1f, 0f, 0f, hasTouchId ? 0.7f : 0f);
		}
	}

	public TileType GetTileType()
	{
		if (tile == null)
		{
			return TileType.Block;
		}
		return tile.GetTileType();
	}

	public bool CanWalk()
	{
		return GetTileType() != TileType.Block;
	}

	public int GetTerrainType()
	{
		if (tile != null)
		{
			return tile.TerrainType;
		}
		return 0;
	}

	public void ShowTileName(bool active)
	{
		if (MapEditorUI.Instance == null)
		{
			return;
		}
		if (objCanvasTileName != null)
		{
			objCanvasTileName.SetActive(active);
		}
		if (!active)
		{
			return;
		}
		if (textTileName == null)
		{
			if (objCanvasTileName == null)
			{
				objCanvasTileName = Object.Instantiate(MapEditorUI.Instance.CanvasTileName);
			}
			objCanvasTileName.transform.localPosition = Vector3.zero;
			objCanvasTileName.transform.SetParent(_transform, worldPositionStays: false);
			objCanvasTileName.SetActive(active);
			textTileName = objCanvasTileName.transform.Find("TextName").GetComponent<Text>();
		}
		textTileName.text = GetTileName();
	}

	public string GetTileName()
	{
		TerrainType terrainType = (TerrainType)tile.TerrainType;
		if (terrainType == TerrainType.自定义5 && tile.NameObj != null)
		{
			return tile.NameObj.Name;
		}
		return terrainType.ToString();
	}

	public string GetTileSound()
	{
		switch ((TerrainType)tile.TerrainType)
		{
		case TerrainType.平地0:
			return "12059";
		case TerrainType.草地1:
			return "12055";
		case TerrainType.林地2:
			return "12055";
		case TerrainType.河流3:
			return "12057";
		case TerrainType.峭壁4:
			return "12056";
		case TerrainType.Plank:
			return "12058";
		case TerrainType.Plank1:
			return "12070";
		case TerrainType.Plank2:
			return "12071";
		case TerrainType.Plank3:
			return "12072";
		case TerrainType.Plank4:
			return "12073";
		case TerrainType.自定义5:
		{
			AudioMapData soundMapKey = Singleton<GDataManager>.Instance.GetSoundMapKey(tile.NameObj.Id);
			if (soundMapKey != null)
			{
				return soundMapKey.audioType switch
				{
					0 => "12059", 
					1 => "12055", 
					2 => "12055", 
					3 => "12057", 
					4 => "12056", 
					6 => "12058", 
					7 => "12070", 
					8 => "12071", 
					9 => "12072", 
					10 => "12073", 
					_ => "12059", 
				};
			}
			return "12059";
		}
		default:
			return "12059";
		}
	}
}
