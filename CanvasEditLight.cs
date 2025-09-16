using GMap;
using UnityEngine;
using UnityEngine.UI;

public class CanvasEditLight : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	public Dropdown[] dropdowns;

	public InputField[] inputFields;

	public Toggle toggleBreath;

	public Slider sliderLight;

	public GameObject objClosePanel;

	private LightItem lightItem;

	private Transform _transform;

	private GameObject _gameObject;

	private bool isSelectLightItem;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		InitEvent();
	}

	private void OnDestroy()
	{
		lightItem = null;
		_transform = null;
		_gameObject = null;
	}

	private void InitEvent()
	{
		objClosePanel.SetActive(value: false);
		buttons[0].onClick.RemoveAllListeners();
		buttons[0].enabled = true;
		buttons[0].onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			OnSave();
			buttons[0].enabled = true;
		});
		buttons[1].onClick.RemoveAllListeners();
		buttons[1].enabled = true;
		buttons[1].onClick.AddListener(delegate
		{
			buttons[1].enabled = false;
			OnClose();
			buttons[1].enabled = true;
		});
		buttons[2].onClick.RemoveAllListeners();
		buttons[2].enabled = true;
		buttons[2].onClick.AddListener(delegate
		{
			buttons[2].enabled = false;
			objClosePanel.SetActive(value: true);
			buttons[2].enabled = true;
		});
		buttons[3].onClick.RemoveAllListeners();
		buttons[3].enabled = true;
		buttons[3].onClick.AddListener(delegate
		{
			buttons[3].enabled = false;
			if (lightItem != null)
			{
				if (MapManager.Instance.curretMapView != null && MapManager.Instance.curretMapView.listLightItem != null)
				{
					MapManager.Instance.curretMapView.listLightItem.Remove(lightItem);
				}
				ObjectPool.Instance.PutObjToPool(lightItem._transform);
				lightItem = null;
				if (isSelectLightItem)
				{
					MapManager.Instance.Player.SetPoint(MapManager.Instance.Player.currentPoint);
				}
			}
			objClosePanel.SetActive(value: false);
			OnClose();
			MapEditorUI.Instance.ShowLight(active: false);
			MapEditorUI.Instance.ShowLight(active: true);
			buttons[3].enabled = true;
		});
		buttons[4].onClick.RemoveAllListeners();
		buttons[4].enabled = true;
		buttons[4].onClick.AddListener(delegate
		{
			buttons[4].enabled = false;
			objClosePanel.SetActive(value: false);
			buttons[4].enabled = true;
		});
		inputFields[5].onEndEdit.RemoveAllListeners();
		inputFields[5].onEndEdit.AddListener(delegate(string value)
		{
			Debug.LogErrorFormat("inputFields[5] value:{0} text:{1}", value, inputFields[5].text);
			float value2 = Mathf.Min(1f, inputFields[5].text.ToFloat());
			sliderLight.value = value2;
			MapEditorUI.Instance.ShowGetItem(null, "此参数修改无效", 0);
		});
		sliderLight.onValueChanged.RemoveAllListeners();
		sliderLight.onValueChanged.AddListener(delegate(float value)
		{
			Debug.LogErrorFormat("sliderLight value:{0} text:{1}", value, sliderLight.value);
			inputFields[5].text = sliderLight.value.ToString();
		});
	}

	public void OnClose()
	{
		_gameObject.SetActive(value: false);
		lightItem = null;
	}

	public void SetLightItem(LightItem _lightItem, bool isSelect)
	{
		isSelectLightItem = isSelect;
		lightItem = _lightItem;
		LightData lightData = lightItem.lightData;
		dropdowns[0].value = lightData.LightType;
		toggleBreath.isOn = lightData.NeedBreath;
		inputFields[0].text = lightData.Name;
		inputFields[1].text = lightData.RadiusOuter.ToString();
		inputFields[2].text = lightData.RadiusInner.ToString();
		inputFields[3].text = lightData.RadiusOuterBreath.ToString();
		inputFields[4].text = lightData.TimeBreath.ToString();
		inputFields[5].text = lightData.FalloffStrength.ToString();
		inputFields[6].text = lightData.Intensity.ToString();
		Float3 color = lightData.Color;
		inputFields[7].text = color.X.ToString();
		inputFields[8].text = color.Y.ToString();
		inputFields[9].text = color.Z.ToString();
		inputFields[10].text = lightData.SortLayer.ToString();
		Float3 scale = lightData.Scale;
		inputFields[11].text = scale.X.ToString();
		inputFields[12].text = scale.Y.ToString();
		inputFields[13].text = scale.Z.ToString();
		Float3 pos = lightData.Pos;
		inputFields[14].text = pos.X.ToString();
		inputFields[15].text = pos.Y.ToString();
		inputFields[16].text = pos.Z.ToString();
	}

	public void OnSave()
	{
		Save();
		if (lightItem != null)
		{
			MapEditorUI.Instance.ShowGetItem(null, "保存光源成功", 0);
		}
	}

	private void Save()
	{
		if (!(lightItem == null))
		{
			LightData lightData = lightItem.lightData;
			lightData.NeedBreath = toggleBreath.isOn;
			lightData.LightType = dropdowns[0].value;
			lightData.Name = inputFields[0].text;
			lightData.RadiusOuter = inputFields[1].text.ToFloat();
			lightData.RadiusInner = inputFields[2].text.ToFloat();
			lightData.RadiusOuterBreath = inputFields[3].text.ToFloat();
			lightData.TimeBreath = inputFields[4].text.ToFloat();
			lightData.FalloffStrength = 0.7f;
			lightData.Intensity = inputFields[6].text.ToFloat();
			Float3 color = new Float3(inputFields[7].text.ToFloat(), inputFields[8].text.ToFloat(), inputFields[9].text.ToFloat());
			lightData.Color = color;
			lightData.SortLayer = inputFields[10].text.ToInt();
			Float3 scale = new Float3(inputFields[11].text.ToFloat(), inputFields[12].text.ToFloat(), inputFields[13].text.ToFloat());
			lightData.Scale = scale;
			Float3 pos = new Float3(inputFields[14].text.ToFloat(), inputFields[15].text.ToFloat(), inputFields[16].text.ToFloat());
			lightData.Pos = pos;
			lightItem.lightData = lightData;
			lightItem.UpdatetLightData(lightData);
		}
	}
}
