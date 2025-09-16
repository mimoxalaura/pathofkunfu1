using System.Collections.Generic;
using Common;
using GMap;
using UnityEngine;
using UnityEngine.UI;

public class CanvasAddLight : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	public Dropdown[] dropdowns;

	public InputField[] inputFields;

	private Transform _transform;

	private GameObject _gameObject;

	private LightData copyLightData;

	private Vector3 mousePositon;

	private string OpenFilePath;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		InitEvent();
	}

	private void OnDestroy()
	{
		OpenFilePath = null;
		_transform = null;
		_gameObject = null;
	}

	private void InitEvent()
	{
		buttons[0].onClick.RemoveAllListeners();
		buttons[0].onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			if (copyLightData == null)
			{
				AddLight();
			}
			else
			{
				CopyLight();
			}
			buttons[0].enabled = true;
		});
		buttons[1].onClick.RemoveAllListeners();
		buttons[1].onClick.AddListener(delegate
		{
			buttons[1].enabled = false;
			SelectImagePath();
			buttons[1].enabled = true;
		});
		dropdowns[0].onValueChanged.RemoveAllListeners();
		dropdowns[0].onValueChanged.AddListener(delegate
		{
			if (dropdowns[0].value == 3)
			{
				objs[0].SetActive(value: true);
			}
			else
			{
				objs[0].SetActive(value: false);
			}
		});
		objs[0].SetActive(value: false);
	}

	private void AddLight()
	{
		if (MapManager.Instance.curretMapView == null)
		{
			MapEditorUI.Instance.ShowGetItem(null, "请先导入地图", 0);
			return;
		}
		string value = inputFields[0].text.Trim();
		if (string.IsNullOrEmpty(value))
		{
			MapEditorUI.Instance.ShowGetItem(null, "请输入光源名字，便于识别", 0);
			return;
		}
		Light2DType value2 = (Light2DType)dropdowns[0].value;
		if (value2 == Light2DType.CustomLight2D)
		{
			if (string.IsNullOrEmpty(OpenFilePath))
			{
				MapEditorUI.Instance.ShowGetItem(null, "请选择自定义图片", 0);
				return;
			}
			MapEditorUI.Instance.AddOpenFilePath(OpenFilePath);
		}
		if (!(ObjectPool.Instance != null))
		{
			return;
		}
		Transform objByName = ObjectPool.Instance.GetObjByName(value2.ToString());
		if (objByName != null)
		{
			objByName.position = mousePositon;
			objByName.SetParent(MapManager.Instance.curretMapView._transform, worldPositionStays: true);
			objByName.gameObject.SetActive(value: true);
			LightItem component = objByName.GetComponent<LightItem>();
			component.InitLightData(value, value2, mousePositon);
			if (value2 == Light2DType.CustomLight2D)
			{
				component.LoadImageCustom("file://" + OpenFilePath);
				component.lightData.ImageName = OpenFilePath.Substring(OpenFilePath.LastIndexOf('/') + 1);
				Vector3 vector = (objByName.localScale = MapManager.Instance.curretMapView._transformMap.localScale);
				component.lightData.Scale = vector;
			}
			component.Breath();
			if (MapManager.Instance.curretMapView.listLightItem == null)
			{
				MapManager.Instance.curretMapView.listLightItem = new List<LightItem>();
			}
			MapManager.Instance.curretMapView.listLightItem.Add(component);
			MapEditorUI.Instance.ShowLight(active: false);
			MapEditorUI.Instance.ShowLight(active: true);
			MapEditorUI.Instance.SetDragSelectLight(component);
			MapManager.Instance.IsDragLight = true;
			if (CanvasShowLight.Instance != null)
			{
				CanvasShowLight.Instance.selectlightItem = component;
			}
		}
		OnClose();
	}

	private void CopyLight()
	{
		if (MapManager.Instance.curretMapView == null)
		{
			MapEditorUI.Instance.ShowGetItem(null, "请先导入地图", 0);
			return;
		}
		string value = inputFields[0].text.Trim();
		if (string.IsNullOrEmpty(value))
		{
			MapEditorUI.Instance.ShowGetItem(null, "请输入光源名字，便于识别", 0);
			return;
		}
		Light2DType value2 = (Light2DType)dropdowns[0].value;
		if (!(ObjectPool.Instance != null))
		{
			return;
		}
		Transform transform = null;
		if (value2 == Light2DType.CustomLight2D && CanvasShowLight.Instance.selectlightItem != null)
		{
			transform = Object.Instantiate(CanvasShowLight.Instance.selectlightItem._transform);
			transform.name = value2.ToString();
		}
		else
		{
			transform = ObjectPool.Instance.GetObjByName(value2.ToString());
		}
		if (transform != null)
		{
			transform.position = mousePositon;
			transform.SetParent(MapManager.Instance.curretMapView._transform, worldPositionStays: true);
			transform.gameObject.SetActive(value: true);
			LightItem component = transform.GetComponent<LightItem>();
			LightData lightData = copyLightData.Clone();
			lightData.Name = value;
			lightData.Pos = mousePositon;
			component.UpdatetLightData(lightData);
			if (MapManager.Instance.curretMapView.listLightItem == null)
			{
				MapManager.Instance.curretMapView.listLightItem = new List<LightItem>();
			}
			MapManager.Instance.curretMapView.listLightItem.Add(component);
			MapEditorUI.Instance.ShowLight(active: false);
			MapEditorUI.Instance.ShowLight(active: true);
			MapEditorUI.Instance.SetDragSelectLight(component);
			MapManager.Instance.IsDragLight = true;
			if (CanvasShowLight.Instance != null)
			{
				CanvasShowLight.Instance.selectlightItem = component;
			}
		}
		OnClose();
	}

	public void Init(Vector3 _mousePositon, LightData lightData = null)
	{
		copyLightData = lightData;
		mousePositon = _mousePositon;
		inputFields[0].text = string.Empty;
		if (copyLightData != null)
		{
			texts[0].text = "拷贝光源";
			inputFields[0].text = "copy光源";
			dropdowns[0].value = copyLightData.LightType;
			dropdowns[0].interactable = false;
			buttons[1].enabled = false;
		}
		else
		{
			dropdowns[0].interactable = true;
			texts[0].text = "添加光源";
			dropdowns[0].value = 0;
			buttons[1].enabled = true;
		}
	}

	public void OnClose()
	{
		copyLightData = null;
		_gameObject.SetActive(value: false);
	}

	private void SelectImagePath()
	{
		string text = FileDialog.OpenFile("图片文件(*.jpg;*.png)\0*.jpg;*.png\0", "请选择光源图片", "*.png,*.jpg");
		if (!string.IsNullOrEmpty(text))
		{
			OpenFilePath = text.Replace('\\', '/');
			Debug.LogError("OpenFilePath:" + OpenFilePath);
			inputFields[1].text = OpenFilePath;
		}
	}
}
