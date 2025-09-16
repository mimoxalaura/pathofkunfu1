using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Common;
using DG.Tweening;
using GMap;
using IEvent;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MapEditorUI : MonoBehaviour
{
	[HideInInspector]
	public static MapEditorUI Instance;

	[SerializeField]
	private int PreLayer = 6;

	[SerializeField]
	private GameObject maskPanel;

	[SerializeField]
	private Button[] btnsOpenDialog;

	public string imagePath = string.Empty;

	private List<string> listUpImagesPath;

	[SerializeField]
	public InputField[] createTexts;

	[SerializeField]
	public Text textSelectImagePath;

	[SerializeField]
	public RectTransform rectTransformBgEditor;

	[SerializeField]
	public Text textMapPos;

	[SerializeField]
	public GameObject canvasCreate;

	[SerializeField]
	public GameObject[] objScrollviews;

	[SerializeField]
	public GameObject canvasModifyTile;

	[SerializeField]
	public GameObject canvasModifyTileCustomAttribute;

	[SerializeField]
	public Text textTilePosModifyTile;

	[SerializeField]
	public GameObject objButtonSendModifyTile;

	[SerializeField]
	public Dropdown[] dropdownsModifyTile;

	[SerializeField]
	public GameObject objItemCustomTerrainType;

	[SerializeField]
	public InputField textTileHeightModifyTile;

	[SerializeField]
	public InputField textPlayerLayer;

	[SerializeField]
	public Toggle[] togglsModifyTile;

	[SerializeField]
	public InputField textMapIdModifyTil;

	[SerializeField]
	public InputField textMapPosX;

	[SerializeField]
	public InputField textMapPosY;

	public InputField textTouchMessageIds;

	[SerializeField]
	public Text textMapName;

	[SerializeField]
	private Text textRunning;

	[SerializeField]
	private Dropdown dropdownLight;

	[SerializeField]
	private Dropdown dropdownWeather;

	[SerializeField]
	private Dropdown dropdownOperation;

	[SerializeField]
	private Dropdown dropdownTitleData;

	[SerializeField]
	public GameObject canvasModifyPreLayer;

	[SerializeField]
	private GameObject canvasShowPreLayer;

	[SerializeField]
	public GameObject CanvasHelp;

	[SerializeField]
	public GameObject objCanvasSaving;

	[SerializeField]
	private Transform transObjGetItem;

	[SerializeField]
	private GameObject canvasConfirmQuit;

	[SerializeField]
	private GameObject canvasConfirmSaveMap;

	public bool hasChange;

	public bool hasSureQuit;

	[SerializeField]
	public GameObject canvasAddLight;

	[SerializeField]
	public GameObject canvasEditLight;

	[SerializeField]
	public GameObject canvasShowLight;

	[SerializeField]
	public GameObject CanvasTileName;

	[SerializeField]
	public GameObject CanvasTileName2;

	[SerializeField]
	public GameObject CanvasTilePos;

	[SerializeField]
	public Text textShowPreLayer;

	[SerializeField]
	public InputField fuZhiMapText;

	[SerializeField]
	public InputField fuZhiMapNameText;

	[SerializeField]
	public GameObject fuZhiMapObj;

	public int isBaoChunTitle;

	[HideInInspector]
	public LightItem selectLightItem;

	private MapData mapData;

	public static string OpenFilePathPre = null;

	private string mapPath;

	private Dictionary<int, NPCData> dicNPC;

	private string HeadPath;

	public GameObject objNPCPanel;

	private TileView selectEditTile;

	private TileData copyTileData;

	private List<TileView> listTileSelect;

	private bool isSendToMapPos;

	private Point sendPoint;

	public static string mapName;

	public static string mapIdImagesName;

	public static int mapId = -1;

	public static int tempIndex = 0;

	private bool isOnSaveMap;

	private bool IsLightShow;

	public static string OpenFilePath = null;

	private Sprite sprite;

	private Texture2D img;

	[SerializeField]
	private UnityEngine.UI.Image image;

	private bool showTile = true;

	[SerializeField]
	private Text textShowTile;

	private bool showTouchIds;

	[SerializeField]
	private Text textShowTouchIds;

	private int maskPreLayer = 64;

	private bool showMap = true;

	[SerializeField]
	private Text textShowMap;

	private GameObject objScrollViewMulPos;

	private bool isFirstEditTile = true;

	private Transform tranSendTemp;

	private int tempX;

	private int tempY;

	[HideInInspector]
	public Transform _transSelectPreLayer;

	private UnityEngine.Color selectColorPreLayer = new UnityEngine.Color(1f, 1f, 0f, 1f);

	private bool isAddPreLayerToMousePostion;

	private Vector3 mousePositon;

	private Vector3 startPos;

	private Vector3 endPos;

	[SerializeField]
	private InputField inputFieldPrelayer;

	[SerializeField]
	private InputField inputFieldShowName;

	[SerializeField]
	private InputField inputFieldShowOut;

	[SerializeField]
	private Text textNamePrelayer;

	private List<UpObjectView> listUpObjectView;

	private void Awake()
	{
		Instance = this;
		Application.targetFrameRate = 30;
		ShowHelp(active: false);
		ShowSaving(active: false);
		ShowConfirmQuit(active: false);
		ShowConfirmSaveMap(active: false);
		ShowAddLight(active: false);
		ShowEditLight(active: false);
		InitEvent();
	}

	private void OnApplicationQuit()
	{
		if (!hasSureQuit && hasChange)
		{
			Application.CancelQuit();
			ShowConfirmQuit(active: true);
		}
	}

	private void InitEvent()
	{
		dropdownOperation.onValueChanged.RemoveAllListeners();
		dropdownOperation.value = 0;
		dropdownOperation.onValueChanged.AddListener(delegate
		{
			if (dropdownOperation.value != 0)
			{
				if (dropdownOperation.value == 1)
				{
					if (MapManager.Instance.curretMapView != null)
					{
						MapManager.Instance.curretMapView.ShowTilesName(active: true);
					}
				}
				else if (dropdownOperation.value == 2)
				{
					if (MapManager.Instance.curretMapView != null)
					{
						MapManager.Instance.curretMapView.ShowTilesName(active: false);
					}
				}
				else if (dropdownOperation.value == 3)
				{
					ShowSelectTilePos(active: false);
				}
				else if (dropdownOperation.value == 4)
				{
					ShowLight(active: false);
					MapManager.Instance.curretMapView.ShowLight(show: true);
					ShowLight(active: true);
				}
				else if (dropdownOperation.value == 5)
				{
					ShowLight(active: false);
					MapManager.Instance.curretMapView.ShowLight(show: false);
				}
				else if (dropdownOperation.value == 6)
				{
					EndDrag();
				}
				dropdownOperation.value = 0;
			}
		});
	}

	public void ShowLight(bool active)
	{
		if (canvasShowLight.activeSelf == active)
		{
			return;
		}
		if (active)
		{
			if (MapManager.Instance.curretMapView != null && MapManager.Instance.curretMapView.listLightItem == null && MapManager.Instance.curretMapView.mapData != null)
			{
				MapManager.Instance.curretMapView.LoadLightData();
			}
			if (MapManager.Instance.curretMapView == null || MapManager.Instance.curretMapView.listLightItem == null || MapManager.Instance.curretMapView.listLightItem.Count == 0)
			{
				ShowGetItem(null, "目前还没有添加光源", 0);
				canvasShowLight.SetActive(value: false);
				return;
			}
		}
		canvasShowLight.SetActive(active);
		if (active)
		{
			canvasShowLight.GetComponent<CanvasShowLight>().ShowLight(MapManager.Instance.curretMapView.listLightItem);
		}
		MapManager.Instance.curretMapView.ShowLight(active);
	}

	public void ShowAddLight(bool active)
	{
		EndDrag();
		if (canvasAddLight.activeSelf != active)
		{
			canvasAddLight.SetActive(active);
			if (active)
			{
				Vector3 mousePosition = Input.mousePosition;
				mousePosition.z = Mathf.Abs(Camera.main.transform.position.z);
				mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
				canvasAddLight.GetComponent<CanvasAddLight>().Init(mousePosition);
			}
		}
	}

	public void ShowCopyLight(bool active)
	{
		EndDrag();
		if (canvasAddLight.activeSelf == active)
		{
			return;
		}
		if (active && selectLightItem == null)
		{
			ShowGetItem(null, "请先选中一个光源", 0);
			return;
		}
		canvasAddLight.SetActive(active);
		if (active)
		{
			Vector3 mousePosition = Input.mousePosition;
			mousePosition.z = Mathf.Abs(Camera.main.transform.position.z);
			mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
			canvasAddLight.GetComponent<CanvasAddLight>().Init(mousePosition, selectLightItem.lightData);
		}
	}

	private void EndDrag2()
	{
	}

	public void SetDragSelectLight(LightItem lightItem, bool isDragImage = false)
	{
		selectLightItem = lightItem;
		if (MapManager.Instance != null)
		{
			MapManager.Instance.SetDragSelectLight(selectLightItem, isDragImage);
		}
	}

	public void ShowEditLight(bool active, LightItem _selectLightItem = null, bool isSelect = false)
	{
		selectLightItem = _selectLightItem;
		if (active)
		{
			EndDrag();
			CanvasEditLight component = canvasEditLight.GetComponent<CanvasEditLight>();
			if (selectLightItem != null)
			{
				canvasEditLight.SetActive(active);
				component.SetLightItem(selectLightItem, isSelect);
			}
		}
		else
		{
			canvasEditLight.SetActive(active);
		}
	}

	public void ConfirmQuit(bool boolValue)
	{
		ShowConfirmQuit(active: false);
		if (boolValue)
		{
			hasSureQuit = true;
			Application.Quit();
		}
	}

	public void ShowConfirmQuit(bool active)
	{
		canvasConfirmQuit.SetActive(active);
	}

	private void ShowConfirmSaveMap(bool active)
	{
		canvasConfirmSaveMap.SetActive(active);
	}

	public void ShowHelp(bool active)
	{
		CanvasHelp.SetActive(active);
	}

	public void OnChangeWeather()
	{
		if (!(dropdownWeather == null))
		{
			switch ((WeatherType)dropdownWeather.value)
			{
			case WeatherType.无:
				MapManager.Instance.SetRain(active: false);
				MapManager.Instance.SetClound(active: false);
				break;
			case WeatherType.雨:
				MapManager.Instance.SetRain(active: true);
				MapManager.Instance.SetClound(active: false);
				break;
			case WeatherType.云:
				MapManager.Instance.SetRain(active: false);
				MapManager.Instance.SetClound(active: true);
				break;
			case WeatherType.云和雨:
				MapManager.Instance.SetRain(active: true);
				MapManager.Instance.SetClound(active: true);
				break;
			}
		}
	}

	public void OnChangeLight()
	{
		if (dropdownLight == null)
		{
			return;
		}
		switch ((LightTypeGMap)dropdownLight.value)
		{
		case LightTypeGMap.白天:
			if (MapManager.Instance.curretMapView != null)
			{
				MapManager.Instance.curretMapView.ShowLight(show: false);
			}
			MapManager.Instance.LightToWhite(3f, null);
			MapManager.Instance.Player.SetLight2DFalse();
			break;
		case LightTypeGMap.黄昏:
			MapManager.Instance.LightToDusk(3f, delegate
			{
				if (MapManager.Instance.curretMapView != null)
				{
					MapManager.Instance.curretMapView.ShowLight(show: true);
				}
			});
			MapManager.Instance.Player.SetLight2DFalse();
			break;
		case LightTypeGMap.黑夜:
			MapManager.Instance.LightToBlack(3f, delegate
			{
				if (MapManager.Instance.curretMapView != null)
				{
					MapManager.Instance.curretMapView.ShowLight(show: true);
				}
				MapManager.Instance.Player.SetLight2DTrue();
			});
			break;
		case LightTypeGMap.清晨:
			MapManager.Instance.LightToMorning(3f, null);
			MapManager.Instance.Player.SetLight2DFalse();
			if (MapManager.Instance.curretMapView != null)
			{
				MapManager.Instance.curretMapView.ShowLight(show: false);
			}
			break;
		}
	}

	public void HideBtnFileDialog()
	{
		if (btnsOpenDialog.Length == 0)
		{
			return;
		}
		if (!btnsOpenDialog[0].enabled)
		{
			EnabledPanelMask();
			return;
		}
		Button[] array = btnsOpenDialog;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = false;
		}
	}

	public void EnabledPanelMask()
	{
		if (btnsOpenDialog.Length != 0)
		{
			Button[] array = btnsOpenDialog;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = true;
			}
		}
	}

	public void SelectMapImage()
	{
		HideBtnFileDialog();
		string text = FileDialog.OpenFile("图片文件(*.jpg;*.png)\0*.jpg;*.png\0", "请选择地图图片", "*.png,*.jpg");
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Replace('\\', '/');
			imagePath = text;
			Debug.LogError("fileName:" + imagePath);
			textSelectImagePath.text = imagePath;
		}
		HideBtnFileDialog();
	}

	public void OpenMap()
	{
		if (IsInvoking("DelayExceute"))
		{
			return;
		}
		Invoke("DelayExceute", 0.5f);
		HideBtnFileDialog();
		OpenFilePathPre = OpenFilePath;
		OpenFilePath = FileDialog.OpenFile("地图文件(*.mData)\0*.mData\0", "打开地图文件", "*.mData");
		HideBtnFileDialog();
		if (!string.IsNullOrWhiteSpace(OpenFilePath))
		{
			OpenFilePath = OpenFilePath.Replace('\\', '/');
			if (!OpenFilePath.Equals(OpenFilePathPre))
			{
				LoadMap(OpenFilePath);
			}
		}
		else
		{
			OpenFilePath = OpenFilePathPre;
		}
	}

	public void FuZhiMap()
	{
		fuZhiMapText.text = string.Empty;
		fuZhiMapObj.SetActive(value: true);
	}

	public void CloseFuZhiMap()
	{
		fuZhiMapObj.SetActive(value: false);
	}

	public void SaveFuZhiMap()
	{
		if (!string.IsNullOrEmpty(fuZhiMapText.text) && mapData != null)
		{
			mapData.MapId = int.Parse(fuZhiMapText.text);
			mapData.MapName = fuZhiMapNameText.text;
			MapManager.Instance.curretMapView.mapId = mapData.MapId;
			mapName = $"G{MapManager.Instance.curretMapView.mapId}.mData";
			SaveMap();
		}
	}

	private void Start()
	{
		Singleton<GDataManager>.Instance.Init();
		Singleton<GDataManager>.Instance.LoadData();
		Screen.SetResolution(1920, 1080, fullscreen: false);
		IEvent.EventSystem.Bind(EventName.OnSelectEditTile, OnSelectEditTile);
		IEvent.EventSystem.Bind(EventName.UnSelectEditTile, UnSelectEditTile);
		IEvent.EventSystem.Bind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		dropdownTitleData.onValueChanged.AddListener(delegate(int value)
		{
			MapManager.Instance.curretMapView.ShowTilesName(value != 5, value);
		});
		dropdownsModifyTile[2].onValueChanged.AddListener(delegate(int value)
		{
			TileFunction function = selectEditTile.tile.Function;
			if (value == 1)
			{
				objButtonSendModifyTile.SetActive(value: true);
				if (function != null && function.MapPos != null)
				{
					textMapIdModifyTil.text = function.MapPos.MapId.ToString();
					textMapPosX.text = function.MapPos.PosX.ToString();
					textMapPosY.text = function.MapPos.PosY.ToString();
				}
			}
			else
			{
				objButtonSendModifyTile.SetActive(value: false);
			}
		});
		string text = Application.dataPath.Replace('\\', '/');
		text = text.Substring(0, text.LastIndexOf('/'));
		HeadPath = "file://" + text + "/header/";
	}

	private void OnPlayerSetPos(Point point)
	{
		textMapPos.text = $"({point.X},{point.Y})";
		objNPCPanel.SetActive(value: false);
	}

	private void UnSelectEditTile()
	{
		if (canvasModifyTile.activeSelf || UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
		{
			return;
		}
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		vector.z = 0f;
		if (!(MapManager.Instance.curretMapView != null))
		{
			return;
		}
		Point pos = MapManager.Instance.curretMapView.WorldToMap(vector - MapManager.Instance.curretMapView._transform.position);
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(pos);
		if (tileView != null)
		{
			if (listTileSelect == null)
			{
				listTileSelect = new List<TileView>();
			}
			if (listTileSelect.Contains(tileView))
			{
				listTileSelect.Remove(tileView);
			}
			ShowSelectTilePos(active: true);
		}
	}

	private void OnSelectEditTile()
	{
		if (canvasModifyTile.activeSelf || UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
		{
			return;
		}
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		vector.z = 0f;
		if (MapManager.Instance.curretMapView != null)
		{
			Point pos = MapManager.Instance.curretMapView.WorldToMap(vector - MapManager.Instance.curretMapView._transform.position);
			TileView tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				OnSelectEditTile(tileView);
			}
		}
	}

	private void OnSelectEditTile(TileView tileView)
	{
		selectEditTile = tileView;
		TileData tile = tileView.tile;
		string text = $"({tile.X},{tile.Y})";
		textMapPos.text = text;
		textTilePosModifyTile.text = text;
		MapManager.Instance.SelectTile(tileView.Postion);
		if (Input.GetKey(KeyCode.LeftAlt))
		{
			if (copyTileData != null)
			{
				OnPasteTile();
			}
		}
		else if (Input.GetKey(KeyCode.LeftControl))
		{
			if (listTileSelect == null)
			{
				listTileSelect = new List<TileView>();
			}
			if (!listTileSelect.Contains(tileView))
			{
				listTileSelect.Add(tileView);
			}
			ShowSelectTilePos(active: true);
		}
		else if (Input.GetKey(KeyCode.LeftShift))
		{
			OnResetTile();
		}
	}

	private void ShowSelectTilePos(bool active)
	{
		CanvasTilePos.SetActive(active);
		if (!active)
		{
			listTileSelect.Clear();
			return;
		}
		TileView tileView = null;
		CanvasTilePos.transform.SimplePool(listTileSelect.Count, delegate(Transform trans, int index)
		{
			tileView = listTileSelect[index];
			trans.position = tileView._transform.position;
			trans.GetComponent<Text>().text = $"({tileView.Point.X:D2},{tileView.Point.Y:D2})";
		});
	}

	public void SendToMapPos(int mapId, int x, int y)
	{
		isSendToMapPos = true;
		sendPoint = new Point(x, y);
		string filePath = $"{mapPath}G{mapId}.mData";
		LoadMap(filePath);
	}

	public void LoadMap(string filePath)
	{
		if (string.IsNullOrEmpty(filePath) || !FileUtil.IsExistsFile(filePath))
		{
			return;
		}
		ShowLight(active: false);
		if (MapManager.Instance.IsRunning)
		{
			MapManager.Instance.Run();
		}
		if (MapManager.Instance._objCinemachine != null && MapManager.Instance._objCinemachine.activeSelf)
		{
			CameraFollow();
		}
		DestroyMap(delegate
		{
			filePath = filePath.Replace('\\', '/');
			Camera.main.transform.position = new Vector3(0f, 0f, -10f);
			byte[] data = FileUtil.ReadFile(filePath);
			mapData = MapData.Parser.ParseFrom(data);
			tempIndex = filePath.LastIndexOf('/') + 1;
			mapPath = filePath.Substring(0, tempIndex);
			tempIndex++;
			tempIndex = filePath.Substring(tempIndex, filePath.LastIndexOf('.') - tempIndex).ToInt();
			if (mapId != tempIndex)
			{
				mapId = tempIndex;
				mapName = $"G{mapId}.mData";
				mapIdImagesName = $"G{mapData.MapId}_images";
			}
			imagePath = mapPath + mapData.ImageName;
			textSelectImagePath.text = imagePath;
			createTexts[0].text = mapData.MapName;
			createTexts[1].text = mapData.MapId.ToString();
			createTexts[2].text = mapData.TileWidth.ToString();
			createTexts[3].text = mapData.TileHeight.ToString();
			LoadMapImage();
		});
	}

	public void ShowSaving(bool active)
	{
		if (!(objCanvasSaving == null) && objCanvasSaving.activeSelf != active)
		{
			objCanvasSaving.SetActive(active);
		}
	}

	private void SaveMap()
	{
		if (IsInvoking("DelayExceute"))
		{
			return;
		}
		Invoke("DelayExceute", 0.5f);
		EndDrag();
		StopAddTile();
		if (MapManager.Instance.curretMapView == null)
		{
			ShowGetItem(null, "请先加载地图", 0);
			return;
		}
		if (isOnSaveMap)
		{
			Debug.LogError("SaveMap isOnSaveMap true");
			return;
		}
		isOnSaveMap = true;
		ShowSaving(active: true);
		IsLightShow = MapManager.Instance.curretMapView.IsLightShow;
		MapManager.Instance.curretMapView.ShowLight(show: true);
		if (MapManager.Instance.IsRunning)
		{
			MapManager.Instance.Run();
		}
		this.DelayDoSomething(1f, ExcuteSaveMap);
	}

	private void GCCollect()
	{
		this.DelayDoSomething(0.1f, delegate
		{
			Resources.UnloadUnusedAssets();
			this.DelayDoSomething(0.2f, delegate
			{
				GC.Collect();
			});
		});
	}

	public void LoadSceneMapEditorAgain()
	{
		if (Instance == null || string.IsNullOrEmpty(OpenFilePath))
		{
			return;
		}
		DestroyMap(delegate
		{
			ObjectPool.Instance.DelayLoadScene(0.1f, "MapEditor", delegate
			{
				Instance.DelayDoSomething(0.1f, delegate
				{
					if (OpenFilePath != null)
					{
						Instance.LoadMap(OpenFilePath);
					}
				});
			});
		});
	}

	private void ExcuteSaveMap()
	{
		if (string.IsNullOrEmpty(mapName) || !mapName.Contains(".mData"))
		{
			if (string.IsNullOrEmpty(OpenFilePath))
			{
				mapName = $"G{MapManager.Instance.curretMapView.mapId}.mData";
			}
			else
			{
				mapName = OpenFilePath.Substring(OpenFilePath.LastIndexOf('/') + 1);
			}
		}
		HideBtnFileDialog();
		mapIdImagesName = $"G{MapManager.Instance.curretMapView.mapId}_images";
		OpenFilePathPre = OpenFilePath;
		LocalDialog.GetStorageFolderName(mapName, delegate(string filePath)
		{
			if (!string.IsNullOrEmpty(filePath))
			{
				filePath = filePath.Replace('\\', '/');
				OpenFilePath = filePath + "/" + mapName;
				DoSaveMap(OpenFilePath, mapIdImagesName, delegate(bool isSave)
				{
					this.DelayDoSomething(0.03f, delegate
					{
						isOnSaveMap = false;
						ShowSaving(active: false);
						ShowGetItem("", isSave ? "保存完成！" : "取消保存！", 0);
					});
				});
			}
			else
			{
				this.DelayDoSomething(0.03f, delegate
				{
					ShowSaving(active: false);
					ShowGetItem("", "取消保存！", 0);
					isOnSaveMap = false;
				});
			}
		});
		HideBtnFileDialog();
	}

	private void DoSaveMap(string OpenFilePath, string mapIdImagesName, Action<bool> callback)
	{
		if (FileUtil.IsExistsFile(OpenFilePath))
		{
			ShowConfirmSaveMap(active: true);
			Transform transform = canvasConfirmSaveMap.transform;
			transform = transform.FindChildByName("ScrollView/Viewport/Content");
			Button btn1 = transform.FindChildByName("Btn1").GetComponent<Button>();
			Button.ButtonClickedEvent onClick = btn1.onClick;
			onClick.RemoveAllListeners();
			btn1.enabled = true;
			onClick.AddListener(delegate
			{
				btn1.enabled = false;
				ShowConfirmSaveMap(active: false);
				DoSaveMap_(OpenFilePath, mapIdImagesName, callback);
			});
			Button btn2 = transform.FindChildByName("Btn2").GetComponent<Button>();
			Button.ButtonClickedEvent onClick2 = transform.FindChildByName("Btn2").GetComponent<Button>().onClick;
			onClick2.RemoveAllListeners();
			btn2.enabled = true;
			onClick2.AddListener(delegate
			{
				btn2.enabled = false;
				ShowConfirmSaveMap(active: false);
				callback?.Invoke(obj: false);
			});
		}
		else
		{
			DoSaveMap_(OpenFilePath, mapIdImagesName, callback);
		}
	}

	private void DoSaveMap_(string OpenFilePath, string mapIdImagesName, Action<bool> callback)
	{
		OpenFilePath = OpenFilePath.Replace('\\', '/');
		string savePath = OpenFilePath.Substring(0, OpenFilePath.LastIndexOf('/'));
		string text = null;
		if (!string.IsNullOrEmpty(imagePath))
		{
			imagePath = imagePath.Replace('\\', '/');
			text = imagePath.Substring(imagePath.LastIndexOf('/') + 1);
			MapManager.Instance.curretMapView.imageName = text;
			string text2 = Path.Combine(savePath, text);
			text2 = text2.Replace('\\', '/');
			if (!imagePath.Equals(text2, StringComparison.CurrentCultureIgnoreCase))
			{
				FileUtil.CopyFile(imagePath, text2);
			}
		}
		string text3 = Path.Combine(savePath, mapIdImagesName);
		List<string> listImages = null;
		if (listUpImagesPath != null && listUpImagesPath.Count > 0)
		{
			string text4 = null;
			FileUtil.CreateDirectory(text3);
			listImages = new List<string>(listUpImagesPath.Count);
			for (int i = 0; i < listUpImagesPath.Count; i++)
			{
				string text5 = listUpImagesPath[i].Replace('\\', '/').Replace("//", "/");
				text = text5.Substring(text5.LastIndexOf('/') + 1);
				if (!listImages.Contains(text))
				{
					text4 = Path.Combine(text3, text);
					text4 = text4.Replace('\\', '/').Replace("//", "/");
					if (!text5.Equals(text4, StringComparison.CurrentCultureIgnoreCase))
					{
						FileUtil.CopyFile(text5, text4);
					}
					listImages.Add(text);
				}
			}
		}
		if (!string.IsNullOrEmpty(mapPath) && mapData != null)
		{
			string path = Path.Combine(mapPath, mapIdImagesName);
			List<string> upObjImageNames = mapData.GetUpObjImageNames();
			FileUtil.CopyDirectory(path, text3, upObjImageNames);
			upObjImageNames.Clear();
			if (MapManager.Instance.curretMapView.listLightItem != null)
			{
				List<LightItem> listLightItem = MapManager.Instance.curretMapView.listLightItem;
				Sprite sprite = null;
				int num = 3;
				for (int j = 0; j < listLightItem.Count; j++)
				{
					if (listLightItem[j].lightData == null || listLightItem[j].lightData.LightType != num)
					{
						continue;
					}
					if (listLightItem[j].spriteRenderer == null)
					{
						listLightItem[j].spriteRenderer = listLightItem[j].rendererLight.GetComponent<SpriteRenderer>();
					}
					if (!(listLightItem[j].spriteRenderer != null))
					{
						continue;
					}
					sprite = listLightItem[j].spriteRenderer.sprite;
					if (sprite != null)
					{
						text = sprite.texture.name;
						if (!upObjImageNames.Contains(text))
						{
							upObjImageNames.Add(text);
						}
					}
				}
			}
			else if (MapManager.Instance.curretMapView.listLightData != null)
			{
				List<LightData> listLightData = MapManager.Instance.curretMapView.listLightData;
				int num2 = 3;
				for (int k = 0; k < listLightData.Count; k++)
				{
					if (listLightData[k].LightType == num2 && !string.IsNullOrEmpty(listLightData[k].ImageName) && !upObjImageNames.Contains(listLightData[k].ImageName))
					{
						upObjImageNames.Add(listLightData[k].ImageName);
					}
				}
			}
			if (upObjImageNames.Count > 0)
			{
				FileUtil.CopyDirectory(path, text3, upObjImageNames);
				upObjImageNames.Clear();
			}
		}
		if (MapManager.Instance.curretMapView.listLightItem == null && MapManager.Instance.curretMapView.listLightData != null)
		{
			MapManager.Instance.curretMapView.ShowLight(show: true);
			this.DelayDoSomething(1f, delegate
			{
				MapManager.Instance.curretMapView.SaveMap(OpenFilePath, savePath, listImages);
				this.DelayDoSomething(0.3f, delegate
				{
					hasChange = false;
					MapManager.Instance.curretMapView.ShowLight(show: false);
					callback?.Invoke(obj: true);
				});
			});
		}
		else
		{
			MapManager.Instance.curretMapView.SaveMap(OpenFilePath, savePath, listImages);
			this.DelayDoSomething(0.1f, delegate
			{
				hasChange = false;
				MapManager.Instance.curretMapView.ShowLight(IsLightShow);
				callback?.Invoke(obj: true);
			});
		}
	}

	public void ShowGetItem(string image, string itemName, int num)
	{
		Transform transform = UnityEngine.Object.Instantiate(transObjGetItem);
		if (string.IsNullOrEmpty(image))
		{
			transform.FindChildByName("ImgItem").gameObject.SetActive(value: false);
		}
		transform.FindChildByName("TextContent").GetComponent<Text>().text = itemName;
		if (num == 0)
		{
			transform.FindChildByName("TextNum").gameObject.SetActive(value: false);
		}
		else
		{
			transform.FindChildByName("TextNum").GetComponent<Text>().text = ((num >= 0) ? $"+{num}" : $"{num}");
		}
		transform.localPosition = Vector3.up * -150f;
		transform.localScale = Vector3.one;
		transform.localEulerAngles = Vector3.zero;
		transform.SetParent(base.transform, worldPositionStays: false);
		transform.GetComponent<DOTweenAnimation>().DORestart();
		UnityEngine.Object.Destroy(transform.gameObject, 2f);
	}

	private void DestroyMap(Action callBack)
	{
		selectEditTile = null;
		if (listTileSelect != null)
		{
			listTileSelect.Clear();
		}
		selectLightItem = null;
		if (MapManager.Instance != null && MapManager.Instance.curretMapView != null)
		{
			if (CanvasTileName2 != null)
			{
				CanvasTileName2.transform.position = Vector3.zero;
				CanvasTileName2.transform.SetParent(MapManager.Instance._transform, worldPositionStays: false);
				CanvasTileName2.gameObject.SetActive(value: false);
			}
			if (CanvasTilePos != null)
			{
				CanvasTilePos.transform.position = Vector3.zero;
				CanvasTilePos.transform.SetParent(MapManager.Instance._transform, worldPositionStays: false);
				CanvasTilePos.gameObject.SetActive(value: false);
			}
			mapData = null;
			UnityEngine.Object.Destroy(MapManager.Instance.curretMapView.gameObject);
			MapManager.Instance.curretMapView = null;
			this.DelayDoSomething(2f, delegate
			{
				callBack?.Invoke();
			});
		}
		else
		{
			callBack?.Invoke();
		}
	}

	private void LoadMapImage()
	{
		HttpUtil.Instance.DownloadImage("file://" + imagePath, delegate(Sprite sprite)
		{
			if (img != null)
			{
				int num = int.Parse(createTexts[2].text);
				float num2 = 100f / (float)num;
				img = null;
				GameObject gameObject = new GameObject(createTexts[0].text);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.SetParent(MapManager.Instance._transform, worldPositionStays: false);
				GameObject obj = new GameObject("map");
				Transform transform = obj.transform;
				transform.localPosition = Vector3.zero;
				transform.localScale = new Vector3(num2, num2, 0f);
				MapManager.Instance.SetOrthographicSize(2.5f);
				transform.SetParent(gameObject.transform, worldPositionStays: false);
				SpriteRenderer spriteRenderer = obj.AddComponent<SpriteRenderer>();
				spriteRenderer.sprite = sprite;
				sprite = null;
				MapView mapView = gameObject.AddComponent<MapView>();
				mapView.mapData = mapData;
				mapView.mapId = int.Parse(createTexts[1].text);
				mapView._transformMap = transform;
				if (mapData != null)
				{
					mapView.mapPath = mapPath;
				}
				Debug.LogErrorFormat("mapPath:{0}", mapPath);
				mapView.tileWidth = num;
				mapView.tileHeight = int.Parse(createTexts[3].text);
				mapView.mapName = createTexts[0].text;
				textMapName.text = mapView.mapName;
				mapView.imageName = imagePath.Substring(imagePath.LastIndexOf('/') + 1);
				mapView.spriteRenderer = spriteRenderer;
				mapView.spriteRenderer.material = MapManager.Instance.material;
				MapManager.Instance.curretMapView = mapView;
				if (CanvasTileName2 != null)
				{
					CanvasTileName2.transform.position = Vector3.zero;
					CanvasTileName2.transform.SetParent(transform, worldPositionStays: false);
				}
				if (CanvasTilePos != null)
				{
					CanvasTilePos.transform.position = Vector3.zero;
					CanvasTilePos.transform.SetParent(transform, worldPositionStays: false);
				}
				if (isSendToMapPos)
				{
					isSendToMapPos = false;
					MapManager.Instance.SetLightBalck();
					MapManager.Instance.DelayDoSomething(0.5f, delegate
					{
						MapManager.Instance.mapPath = mapPath;
						ShowPlayerInSendPos();
						MapManager.Instance.curretMapView.ShowLight(show: true);
						MapManager.Instance.curretMapView.ShowLight(show: false);
					});
				}
				else
				{
					MapManager.Instance.DelayDoSomething(0.5f, delegate
					{
						MapManager.Instance.mapPath = mapPath;
						MapManager.Instance.curretMapView.ShowLight(show: true);
						MapManager.Instance.curretMapView.ShowLight(show: false);
					});
				}
			}
		});
	}

	public void ShowPlayerInSendPos()
	{
		MapManager.Instance.Player.SetPoint(sendPoint);
		Run();
		CameraFollow();
		MapManager.Instance.LightDoColor(UnityEngine.Color.black, UnityEngine.Color.white, 1f, null);
	}

	public void DestroyImage()
	{
		if (img != null)
		{
			UnityEngine.Object.Destroy(img);
			img = null;
		}
	}

	public void SelectAddTileWalkable()
	{
		MapManager.Instance.IsOpenClickMap = true;
		MapManager.Instance.selectTileType = TileType.Walkable;
		hasChange = true;
	}

	public void SelectAddTileWalkableHide()
	{
		MapManager.Instance.IsOpenClickMap = true;
		MapManager.Instance.selectTileType = TileType.WalkableHide;
		hasChange = true;
	}

	public void SelectAddTileBlock()
	{
		MapManager.Instance.IsOpenClickMap = true;
		MapManager.Instance.selectTileType = TileType.Block;
		hasChange = true;
	}

	public void StopAddTile()
	{
		MapManager.Instance.IsOpenClickMap = false;
	}

	public void EndDrag()
	{
		if (!(MapManager.Instance == null))
		{
			MapManager.Instance.SetCameraFollow(show: false);
			MapManager.Instance.IsDragMap = false;
			MapManager.Instance.IsDragMap2 = false;
			MapManager.Instance.IsDragPrelayer = false;
			MapManager.Instance.IsDragLight = false;
		}
	}

	public void StartDragMap()
	{
		MapManager.Instance.IsDragMap = true;
	}

	public void StartDragMap2()
	{
		MapManager.Instance.IsDragMap2 = true;
	}

	public void ShowTiles()
	{
		showTile = !showTile;
		textShowTile.text = (showTile ? "隐藏路点" : "显示路点");
		MapManager.Instance.curretMapView.ShowTiles();
	}

	public void ShowTouchIds()
	{
		if (MapManager.Instance.IsRunning)
		{
			Run();
		}
		showTouchIds = !showTouchIds;
		textShowTouchIds.text = (showTouchIds ? "隐藏交互物" : "显示交互物");
		if (showTouchIds)
		{
			if (showTile)
			{
				ShowTiles();
			}
			MapManager.Instance.curretMapView.ShowTouchIds();
		}
		else if (!showTile)
		{
			ShowTiles();
		}
	}

	public void ShowPreLayer()
	{
		if (!(MapManager.Instance == null) && !(MapManager.Instance.curretMapView == null))
		{
			if (IsPreLayerShow())
			{
				Camera.main.cullingMask ^= maskPreLayer;
			}
			else
			{
				Camera.main.cullingMask |= maskPreLayer;
			}
			textShowPreLayer.text = (IsPreLayerShow() ? "隐藏前景层" : "显示前景层");
		}
	}

	public bool IsPreLayerShow()
	{
		return (Camera.main.cullingMask & maskPreLayer) == maskPreLayer;
	}

	public void ShowMap()
	{
		showMap = !showMap;
		textShowMap.text = (textShowMap ? "隐藏地图" : "显示地图");
		MapManager.Instance.curretMapView?.ShowMap();
	}

	public void Run()
	{
		MapManager.Instance.Run();
		textRunning.text = (MapManager.Instance.IsRunning ? "停止运行" : "运行");
	}

	public void ShowTileModifyMode()
	{
		MapManager.Instance.IsDragMap = false;
		MapManager.Instance.IsDragMap2 = false;
		MapManager.Instance.IsOnEditingTile = !MapManager.Instance.IsOnEditingTile;
		if (objScrollviews[2].activeSelf)
		{
			objScrollviews[0].SetActive(value: true);
			objScrollviews[1].SetActive(value: true);
			objScrollviews[2].SetActive(value: false);
			objScrollviews[3].SetActive(value: false);
		}
		else
		{
			objScrollviews[0].SetActive(value: false);
			objScrollviews[1].SetActive(value: false);
			objScrollviews[2].SetActive(value: true);
			objScrollviews[3].SetActive(value: true);
		}
	}

	public void ShowTileModify()
	{
		EndDrag();
		if (!canvasModifyTile.activeSelf)
		{
			if (selectEditTile == null)
			{
				return;
			}
			EditTile();
			canvasModifyTile.SetActive(value: true);
			if (objScrollViewMulPos == null)
			{
				objScrollViewMulPos = canvasModifyTile.transform.Find("ScrollViewMulPos").gameObject;
			}
			if (listTileSelect == null || listTileSelect.Count <= 1)
			{
				objScrollViewMulPos.SetActive(value: false);
				return;
			}
			objScrollViewMulPos.SetActive(value: true);
			TileView tileView = null;
			objScrollViewMulPos.GetComponent<ScrollRect>().content.SimplePool(listTileSelect.Count + 1, delegate(Transform trans, int index)
			{
				if (index != 0)
				{
					tileView = listTileSelect[index - 1];
					Text component = trans.GetComponent<Text>();
					component.fontStyle = UnityEngine.FontStyle.Normal;
					component.text = $"({tileView.Point.X:D2},{tileView.Point.Y:D2})";
				}
			});
		}
		else
		{
			canvasModifyTile.SetActive(value: false);
		}
	}

	public void ShowCustomAttribute()
	{
		EndDrag();
		if (!MapManager.Instance.IsOnEditingTile)
		{
			ShowGetItem(null, "请先进入地块编辑模式", 0);
		}
		else if (!canvasModifyTileCustomAttribute.activeSelf)
		{
			if (selectEditTile == null)
			{
				ShowGetItem(null, "请至少先选择一个地块", 0);
				return;
			}
			canvasModifyTileCustomAttribute.SetActive(value: true);
			canvasModifyTileCustomAttribute.GetComponent<UIModifyTileCustomAttribute>().ShowView(listTileSelect, selectEditTile);
		}
		else
		{
			canvasModifyTileCustomAttribute.SetActive(value: false);
		}
	}

	public void EditTile()
	{
		if (selectEditTile == null)
		{
			return;
		}
		if (isFirstEditTile)
		{
			isFirstEditTile = false;
			dropdownsModifyTile[0].ClearOptions();
			dropdownsModifyTile[0].AddOptions(new List<string>(Enum.GetNames(typeof(TerrainType))));
			dropdownsModifyTile[0].onValueChanged.RemoveAllListeners();
			dropdownsModifyTile[0].onValueChanged.AddListener(delegate
			{
				TerrainType value2 = (TerrainType)dropdownsModifyTile[0].value;
				objItemCustomTerrainType.SetActive(value2 == TerrainType.自定义5);
			});
			dropdownsModifyTile[2].ClearOptions();
			dropdownsModifyTile[2].AddOptions(new List<string>(Enum.GetNames(typeof(FuncType))));
		}
		TileData tile = selectEditTile.tile;
		if (tile.NameObj != null)
		{
			objItemCustomTerrainType.transform.Find("InputFieldName").GetComponent<InputField>().text = tile.NameObj.Name;
			objItemCustomTerrainType.transform.Find("InputFieldId").GetComponent<InputField>().text = tile.NameObj.Id.ToString();
		}
		dropdownsModifyTile[0].value = tile.TerrainType;
		dropdownsModifyTile[1].value = tile.TileType >> 1;
		textTileHeightModifyTile.text = tile.Height.ToString();
		textPlayerLayer.text = tile.PLayer.ToString();
		int num = togglsModifyTile.Length;
		if (tile.CloseDirection == 0)
		{
			for (int num2 = 0; num2 < num; num2++)
			{
				togglsModifyTile[num2].isOn = false;
			}
		}
		else
		{
			togglsModifyTile[0].isOn = (tile.CloseDirection & 1) == 1;
			togglsModifyTile[1].isOn = (tile.CloseDirection & 2) == 2;
			togglsModifyTile[2].isOn = (tile.CloseDirection & 4) == 4;
			togglsModifyTile[3].isOn = (tile.CloseDirection & 8) == 8;
		}
		objButtonSendModifyTile.SetActive(value: false);
		if (tile.Function == null)
		{
			dropdownsModifyTile[2].value = 0;
		}
		else
		{
			TileFunction function = tile.Function;
			dropdownsModifyTile[2].value = function.FuncType;
			if (function.FuncType == 1)
			{
				objButtonSendModifyTile.SetActive(value: true);
				textMapIdModifyTil.text = function.MapPos.MapId.ToString();
				textMapPosX.text = function.MapPos.PosX.ToString();
				textMapPosY.text = function.MapPos.PosY.ToString();
				if (selectEditTile._transSend == null)
				{
					tranSendTemp = MapManager.Instance.GetATransSend();
					tranSendTemp.SetParent(selectEditTile._transform, worldPositionStays: false);
					selectEditTile._transSend = tranSendTemp;
				}
			}
			else if (selectEditTile._transSend != null)
			{
				selectEditTile._transSend.gameObject.SetActive(value: false);
				selectEditTile._transSend.SetParent(null);
				MapManager.Instance.queueTransSendNoUse.Enqueue(selectEditTile._transSend);
				selectEditTile._transSend = null;
			}
		}
		textTouchMessageIds.text = string.Empty;
		if (tile.TouchMsgIds.Count > 0)
		{
			textTouchMessageIds.text = string.Join(',', tile.TouchMsgIds);
		}
	}

	public void OnCopyTile()
	{
		if (!(selectEditTile == null))
		{
			copyTileData = selectEditTile.tile.Clone();
		}
	}

	public void OnPasteTile()
	{
		if (!(selectEditTile == null) && copyTileData != null)
		{
			hasChange = true;
			TileData tile = selectEditTile.tile;
			int pLayer = selectEditTile.tile.PLayer;
			tempX = tile.X;
			tempY = tile.Y;
			tile = copyTileData.Clone();
			tile.X = tempX;
			tile.Y = tempY;
			selectEditTile.tile = tile;
			selectEditTile.SetTileColor();
			MapManager.Instance.OnSetTileType(selectEditTile);
			isBaoChunTitle = 1;
			EditTile();
			OnSaveTile();
			tile.PLayer = pLayer;
		}
	}

	public void OnResetTile()
	{
		if (!(selectEditTile == null))
		{
			hasChange = true;
			TileData tile = selectEditTile.tile;
			tile.TerrainType = 0;
			tile.TileType = 1;
			tile.Height = 0;
			tile.CloseDirection = 0;
			tile.Function = new TileFunction();
			tile.TouchMsgIds.Clear();
			selectEditTile.tile = tile;
			selectEditTile.SetTileColor();
			MapManager.Instance.OnSetTileType(selectEditTile);
			isBaoChunTitle = 1;
			EditTile();
			OnSaveTile();
		}
	}

	public void SaveTiles()
	{
		if (selectEditTile == null || !canvasModifyTile.activeSelf)
		{
			return;
		}
		isBaoChunTitle = 2;
		OnSaveTile();
		if (listTileSelect != null && listTileSelect.Count > 1)
		{
			TileData tileData = null;
			for (int i = 0; i < listTileSelect.Count; i++)
			{
				if (!(listTileSelect[i] == selectEditTile))
				{
					tileData = listTileSelect[i].tile;
					tempX = tileData.X;
					tempY = tileData.Y;
					tileData = selectEditTile.tile.Clone();
					tileData.X = tempX;
					tileData.Y = tempY;
					_ = listTileSelect[i].tile.PLayer;
					listTileSelect[i].tile = tileData;
					listTileSelect[i].SetTileColor();
				}
			}
		}
		if (showTouchIds)
		{
			MapManager.Instance.curretMapView.ShowTouchIds();
		}
		if (CanvasTileName2.activeSelf)
		{
			MapManager.Instance.curretMapView.ShowTilesName(active: true);
		}
	}

	public void OnSaveTile()
	{
		if (selectEditTile == null || isBaoChunTitle == 0 || !canvasModifyTile.activeSelf)
		{
			return;
		}
		hasChange = true;
		TileData tile = selectEditTile.tile;
		tile.TerrainType = dropdownsModifyTile[0].value;
		tile.TileType = dropdownsModifyTile[1].value << 1;
		if (tile.TileType == 0)
		{
			tile.TileType = 1;
		}
		tile.Height = int.Parse(textTileHeightModifyTile.text);
		if (isBaoChunTitle > 1)
		{
			tile.PLayer = int.Parse(textPlayerLayer.text);
		}
		MyDirection myDirection = MyDirection.None;
		if (togglsModifyTile[0].isOn)
		{
			myDirection |= MyDirection.Up;
		}
		if (togglsModifyTile[1].isOn)
		{
			myDirection |= MyDirection.Right;
		}
		if (togglsModifyTile[2].isOn)
		{
			myDirection |= MyDirection.Down;
		}
		if (togglsModifyTile[3].isOn)
		{
			myDirection |= MyDirection.Left;
		}
		tile.CloseDirection = (int)myDirection;
		if (objItemCustomTerrainType.activeSelf)
		{
			if (tile.NameObj == null)
			{
				tile.NameObj = new NameObj();
			}
			tile.NameObj.Name = objItemCustomTerrainType.transform.Find("InputFieldName").GetComponent<InputField>().text;
			tile.NameObj.Id = objItemCustomTerrainType.transform.Find("InputFieldId").GetComponent<InputField>().text.ToInt();
		}
		if (tile.Function == null && dropdownsModifyTile[2].value != 0)
		{
			tile.Function = new TileFunction();
		}
		if (tile.Function != null)
		{
			tile.Function.FuncType = dropdownsModifyTile[2].value;
			TileFunction function = tile.Function;
			if (function.FuncType == 1)
			{
				if (function.MapPos == null)
				{
					function.MapPos = new MapPos();
				}
				function.MapPos.MapId = int.Parse(textMapIdModifyTil.text);
				function.MapPos.PosX = int.Parse(textMapPosX.text);
				function.MapPos.PosY = int.Parse(textMapPosY.text);
			}
			tile.Function = function;
		}
		string text = textTouchMessageIds.text.Trim();
		int result = 0;
		tile.TouchMsgIds.Clear();
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Replace('，', ',');
			string[] array = text.Split(new char[1] { ',' });
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out result))
				{
					tile.TouchMsgIds.Add(result);
				}
			}
		}
		selectEditTile.tile = tile;
		selectEditTile.SetTileColor();
		MapManager.Instance.OnSetTileType(selectEditTile);
		EditTile();
		if (showTouchIds)
		{
			MapManager.Instance.curretMapView.ShowTouchIds();
		}
		if (CanvasTileName2.activeSelf)
		{
			MapManager.Instance.curretMapView.ShowTilesName(active: true);
		}
		isBaoChunTitle = 0;
	}

	public void ShowCreateMap()
	{
		MapManager.Instance.IsOpenClickMap = false;
		MapManager.Instance.IsDragMap = false;
		MapManager.Instance.IsDragMap2 = false;
		canvasCreate.SetActive(!canvasCreate.activeSelf);
	}

	public void OnCreateMap()
	{
		if (!string.IsNullOrEmpty(imagePath))
		{
			hasChange = true;
			mapData = null;
			mapPath = string.Empty;
			if (listUpImagesPath != null)
			{
				listUpImagesPath.Clear();
			}
			ShowCreateMap();
			LoadMapImage();
		}
	}

	public void CloseWindowDialog()
	{
	}

	public void CameraFollow()
	{
		MapManager.Instance.SetCameraFollow();
	}

	public void AddPreLayer()
	{
		HideBtnFileDialog();
		string OpenFilePath = FileDialog.OpenFile("图片文件(*.jpg;*.png)\0*.jpg;*.png\0", "请选择前景图片", "*.png,*.jpg");
		HideBtnFileDialog();
		if (string.IsNullOrEmpty(OpenFilePath))
		{
			return;
		}
		OpenFilePath = OpenFilePath.Replace('\\', '/');
		HttpUtil.Instance.DownloadImage(OpenFilePath, delegate(Sprite sprite)
		{
			int.Parse(createTexts[2].text);
			img = null;
			GameObject gameObject = new GameObject("preLayer")
			{
				layer = LayerMask.NameToLayer("PreLayer")
			};
			if (isAddPreLayerToMousePostion)
			{
				gameObject.transform.position = mousePositon;
			}
			else
			{
				Vector3 position = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2, Screen.height / 2, 0f));
				gameObject.transform.position = position;
			}
			gameObject.transform.localScale = MapManager.Instance.curretMapView._transformMap.localScale;
			gameObject.transform.SetParent(MapManager.Instance.curretMapView._transformMap, worldPositionStays: true);
			if (_transSelectPreLayer != null)
			{
				_transSelectPreLayer.GetComponent<SpriteRenderer>().color = UnityEngine.Color.white;
			}
			MapManager.Instance.curretMapView.GetIntPos(gameObject.transform.position);
			int sortingOrder = (selectEditTile ? (selectEditTile.tile.PLayer + 3) : 5);
			SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = sprite;
			spriteRenderer.sortingOrder = sortingOrder;
			spriteRenderer.color = selectColorPreLayer;
			sprite = null;
			_transSelectPreLayer = gameObject.transform;
			gameObject.AddComponent<BoxCollider2D>();
			UpObjectView upObjectView = gameObject.AddComponent<UpObjectView>();
			upObjectView.upObject = new UpObject();
			upObjectView.upObject.ImageId = 0;
			upObjectView.upObject.Layer = spriteRenderer.sortingOrder;
			AddOpenFilePath(OpenFilePath);
			upObjectView.upObject.ImageName = OpenFilePath.Substring(OpenFilePath.LastIndexOf('/') + 1);
			MapManager.Instance.curretMapView.listUpObject.Add(upObjectView);
			StartDragPrelayer();
			isAddPreLayerToMousePostion = false;
		});
	}

	public void AddOpenFilePath(string OpenFilePath)
	{
		if (listUpImagesPath == null)
		{
			listUpImagesPath = new List<string>();
		}
		if (!listUpImagesPath.Contains(OpenFilePath))
		{
			listUpImagesPath.Add(OpenFilePath);
		}
	}

	private void DelayExceute()
	{
	}

	private void LateUpdate()
	{
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.H))
		{
			Instance.ShowHelp(active: true);
		}
		if (MapManager.Instance != null && MapManager.Instance.curretMapView != null)
		{
			if (MapManager.Instance.isOnEditingTile)
			{
				if (Input.GetKey(KeyCode.LeftControl))
				{
					if (Input.GetKey(KeyCode.V))
					{
						CopyUpObject();
					}
					if (Input.GetKey(KeyCode.D))
					{
						DeleteMousePreLayer();
					}
					if (Input.GetKey(KeyCode.A))
					{
						Vector3 mousePosition = Input.mousePosition;
						mousePosition.z = Mathf.Abs(Camera.main.transform.position.z);
						mousePositon = Camera.main.ScreenToWorldPoint(mousePosition);
						isAddPreLayerToMousePostion = true;
						AddPreLayer();
					}
					if (Input.GetKey(KeyCode.L))
					{
						ShowAddLight(active: true);
					}
					else if (Input.GetKey(KeyCode.J))
					{
						ShowCopyLight(active: true);
					}
				}
			}
			else if (MapManager.Instance.IsRunning && Input.GetMouseButtonDown(0) && (UnityEngine.EventSystems.EventSystem.current == null || !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()))
			{
				Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
				vector.z = 0f;
				if (MapManager.Instance.curretMapView != null)
				{
					MapManager.Instance.RunToClickPoint();
				}
			}
		}
		if (!Input.GetKey(KeyCode.LeftControl))
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.S))
		{
			SaveMap();
		}
		if (!Input.GetKeyDown(KeyCode.X))
		{
			return;
		}
		MapManager.Instance.Player.StopMove();
		if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
		{
			return;
		}
		Vector3 vector2 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		vector2.z = 0f;
		if (MapManager.Instance.curretMapView != null)
		{
			Point point = MapManager.Instance.curretMapView.WorldToMap(vector2 - MapManager.Instance.curretMapView._transform.position);
			if (MapManager.Instance.curretMapView.GetTileView(point) != null)
			{
				MapManager.Instance.Player.SetPoint(point);
				MapManager.Instance.SetCameraFollow(show: true);
				MapManager.Instance.Player.SetActive(active: true);
			}
		}
	}

	public TileView GetTileInMousePosition()
	{
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		vector.z = 0f;
		if (MapManager.Instance.curretMapView != null)
		{
			Point pos = MapManager.Instance.curretMapView.WorldToMap(vector - MapManager.Instance.curretMapView._transform.position);
			TileView tileView = MapManager.Instance.curretMapView.GetTileView(pos);
			if (tileView != null)
			{
				return tileView;
			}
		}
		return null;
	}

	private void DelayTimeCopyUpObject()
	{
	}

	public void CopyUpObject()
	{
		if (!(_transSelectPreLayer == null) && !IsInvoking("DelayTimeCopyUpObject"))
		{
			Invoke("DelayTimeCopyUpObject", 1f);
			Transform transform = UnityEngine.Object.Instantiate(_transSelectPreLayer);
			UpObjectView component = transform.GetComponent<UpObjectView>();
			TileView tileInMousePosition = GetTileInMousePosition();
			if (component != null && tileInMousePosition != null)
			{
				Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
				MapManager.Instance.curretMapView.GetIntPos(vector);
				UpObjectView component2 = _transSelectPreLayer.GetComponent<UpObjectView>();
				component.upObject = component2.upObject.Clone();
				UpObject upObject = component.upObject;
				component.GetComponent<SpriteRenderer>().sortingOrder = component2.upObject.Layer;
				component.upObject.Layer = component2.upObject.Layer;
				textNamePrelayer.text = upObject.ImageName;
				inputFieldPrelayer.text = upObject.Layer.ToString();
				inputFieldShowName.text = upObject.ImageText.ToString();
				inputFieldShowOut.text = upObject.ImageShow.ToString();
				transform.position = vector;
				transform.SetParent(MapManager.Instance.curretMapView._transformMap, worldPositionStays: true);
				transform.localScale = Vector3.one;
				MapManager.Instance.curretMapView.listUpObject.Add(component);
				component2.spriteRenderer.color = UnityEngine.Color.white;
				_transSelectPreLayer = transform;
				hasChange = true;
			}
			else
			{
				UnityEngine.Object.Destroy(transform.gameObject);
				transform = null;
			}
		}
	}

	public void StartDragPrelayer()
	{
		Debug.LogError("StartDragPrelayer");
		MapManager.Instance.IsDragPrelayer = true;
	}

	public void DragPrelayer()
	{
		if (!(_transSelectPreLayer == null))
		{
			if (Input.GetMouseButtonDown(0))
			{
				startPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			}
			if (Input.GetMouseButton(0))
			{
				endPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
				_transSelectPreLayer.position += endPos - startPos;
				startPos = endPos;
				hasChange = true;
			}
		}
	}

	public void StartSelectPrelayer()
	{
		MapManager.Instance.IsSelectPrelayer = true;
	}

	public void EditSelectPrelayer()
	{
		if (!(_transSelectPreLayer == null))
		{
			UpObjectView component = _transSelectPreLayer.GetComponent<UpObjectView>();
			if (component != null)
			{
				canvasModifyPreLayer.SetActive(value: true);
				UpObject upObject = component.upObject;
				textNamePrelayer.text = upObject.ImageName;
				inputFieldPrelayer.text = upObject.Layer.ToString();
				inputFieldShowName.text = upObject.ImageText.ToString();
				inputFieldShowOut.text = upObject.ImageShow.ToString();
			}
		}
	}

	public void OnSavePreLayer()
	{
		if (!(_transSelectPreLayer == null))
		{
			UpObjectView component = _transSelectPreLayer.GetComponent<UpObjectView>();
			if (component != null)
			{
				UpObject upObject = component.upObject;
				upObject.ImageName = textNamePrelayer.text;
				upObject.Layer = inputFieldPrelayer.text.ToInt();
				upObject.ImageText = inputFieldShowName.text;
				upObject.ImageShow = inputFieldShowOut.text;
				component.upObject = upObject;
				component.spriteRenderer.sortingOrder = upObject.Layer;
				canvasModifyPreLayer.SetActive(value: false);
				hasChange = true;
			}
		}
	}

	public void ShowCanvasShowPreLayer(bool show)
	{
		canvasShowPreLayer.SetActive(show);
		if (show)
		{
			canvasShowPreLayer.GetComponent<CanvasShowPreLayer>().ShowUpLayer(listUpObjectView);
		}
	}

	public void DeleteMousePreLayer()
	{
		Vector3 mousePosition = Input.mousePosition;
		mousePosition.z = Mathf.Abs(Camera.main.transform.position.z);
		Vector3 vector = Camera.main.ScreenToWorldPoint(mousePosition);
		int mask = LayerMask.GetMask("PreLayer");
		RaycastHit2D[] array = Physics2D.RaycastAll(vector, Vector2.zero, 0f, mask);
		UpObjectView upObjectView = null;
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit2D raycastHit2D = array[i];
			if ((bool)raycastHit2D.collider)
			{
				upObjectView = raycastHit2D.collider.transform.GetComponent<UpObjectView>();
				if (upObjectView != null)
				{
					MapManager.Instance.curretMapView.listUpObject.Remove(upObjectView);
					UnityEngine.Object.Destroy(upObjectView.gameObject);
					upObjectView = null;
					hasChange = true;
				}
			}
		}
	}

	public void DelSelectPrelayer()
	{
		if (!(_transSelectPreLayer == null))
		{
			UpObjectView component = _transSelectPreLayer.GetComponent<UpObjectView>();
			if (component != null)
			{
				MapManager.Instance.curretMapView.listUpObject.Remove(component);
				UnityEngine.Object.Destroy(_transSelectPreLayer.gameObject);
				component = null;
				_transSelectPreLayer = null;
				hasChange = true;
			}
		}
	}

	public void SelectPrelayer()
	{
		if (!Input.GetMouseButtonDown(0) || UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
		{
			return;
		}
		Vector3 mousePosition = Input.mousePosition;
		mousePosition.z = Mathf.Abs(Camera.main.transform.position.z);
		Vector3 vector = Camera.main.ScreenToWorldPoint(mousePosition);
		int mask = LayerMask.GetMask("PreLayer");
		RaycastHit2D[] array = Physics2D.RaycastAll(vector, Vector2.zero, 0f, mask);
		UpObjectView upObjectView = null;
		if (listUpObjectView == null)
		{
			listUpObjectView = new List<UpObjectView>();
		}
		else
		{
			listUpObjectView.Clear();
		}
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit2D raycastHit2D = array[i];
			if ((bool)raycastHit2D.collider)
			{
				upObjectView = raycastHit2D.collider.transform.GetComponent<UpObjectView>();
				if (upObjectView != null)
				{
					listUpObjectView.Add(upObjectView);
				}
			}
		}
		if (listUpObjectView.Count != 0)
		{
			ShowCanvasShowPreLayer(show: true);
		}
	}

	public void SetSelectUpObjectView(UpObjectView upObjectView)
	{
		if (upObjectView != null)
		{
			if (_transSelectPreLayer != null)
			{
				_transSelectPreLayer.GetComponent<UpObjectView>().spriteRenderer.color = UnityEngine.Color.white;
			}
			_transSelectPreLayer = upObjectView._transform;
			if (_transSelectPreLayer != null)
			{
				_transSelectPreLayer.GetComponent<UpObjectView>().spriteRenderer.color = UnityEngine.Color.blue;
			}
		}
	}

	private void OnDestroy()
	{
		IEvent.EventSystem.UnBind(EventName.OnSelectEditTile, OnSelectEditTile);
		IEvent.EventSystem.UnBind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		IEvent.EventSystem.UnBind(EventName.UnSelectEditTile, UnSelectEditTile);
		Instance = null;
		mapData = null;
		CloseWindowDialog();
	}
}
