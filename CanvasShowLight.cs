using System.Collections.Generic;
using System.Drawing;
using GMap;
using UnityEngine;
using UnityEngine.UI;

public class CanvasShowLight : MonoBehaviour
{
	public static CanvasShowLight Instance;

	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public UnityEngine.UI.Image[] images;

	public Dropdown[] dropdowns;

	public InputField[] inputFields;

	private Transform _transform;

	private GameObject _gameObject;

	[HideInInspector]
	public LightItem selectlightItem;

	private void Awake()
	{
		Instance = this;
		_transform = base.transform;
		_gameObject = base.gameObject;
		InitEvent();
	}

	private void OnDestroy()
	{
		_transform = null;
		_gameObject = null;
	}

	private void InitEvent()
	{
		buttons[0].onClick.RemoveAllListeners();
		buttons[0].onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			if (selectlightItem == null)
			{
				MapEditorUI.Instance.ShowGetItem(null, "请先选中一个光源", 0);
				buttons[0].enabled = true;
			}
			else
			{
				MapEditorUI.Instance.SetDragSelectLight(selectlightItem);
				MapEditorUI.Instance.ShowGetItem(null, "请把鼠标移到中间，左键按下，开始拖动！", 0);
				MapManager.Instance.IsDragLight = true;
				buttons[0].enabled = true;
			}
		});
		buttons[1].onClick.RemoveAllListeners();
		buttons[1].onClick.AddListener(delegate
		{
			buttons[1].enabled = false;
			EndDrag();
			MapEditorUI.Instance.ShowGetItem(null, "拖动已关闭", 0);
			buttons[1].enabled = true;
		});
	}

	public void OnClose()
	{
		transforms[0].SimplePool(0, null);
		_gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		if (MapManager.Instance.IsRunning)
		{
			MapManager.Instance.Run();
		}
		if (MapManager.Instance != null && MapManager.Instance.Player != null)
		{
			MapManager.Instance.Player.StopMove();
			MapManager.Instance.Player._gameObj.SetActive(value: false);
		}
		EndDrag();
	}

	private void OnDisable()
	{
		if (MapManager.Instance != null && MapManager.Instance.Player != null)
		{
			MapManager.Instance.Player.SetPoint(MapManager.Instance.Player.currentPoint);
		}
		EndDrag();
	}

	private void EndDrag()
	{
		MapEditorUI.Instance.EndDrag();
	}

	public void ShowLight(List<LightItem> listLightItem)
	{
		transforms[0].SimplePool(listLightItem.Count, delegate(Transform trans, int index)
		{
			LightItem lightItem = listLightItem[index];
			LightData lightData = lightItem.lightData;
			trans.Find("TextName").GetComponent<Text>().text = lightData.Name;
			Toggle toggle = trans.Find("Toggle").GetComponent<Toggle>();
			toggle.onValueChanged.RemoveAllListeners();
			toggle.isOn = true;
			toggle.onValueChanged.AddListener(delegate
			{
				lightItem.SetActive(toggle.isOn);
			});
			Button btnSelect = trans.Find("BtnSelect").GetComponent<Button>();
			btnSelect.enabled = true;
			btnSelect.onClick.RemoveAllListeners();
			btnSelect.onClick.AddListener(delegate
			{
				btnSelect.enabled = false;
				selectlightItem = lightItem;
				MapEditorUI.Instance.SetDragSelectLight(selectlightItem);
				Vector3 position = selectlightItem._transform.position;
				MapManager.Instance.Player._transform.position = position;
				MapManager.Instance.SetCameraFollow(show: true);
				Point point = MapManager.Instance.curretMapView.WorldToMap(position - MapManager.Instance.curretMapView._transform.position);
				if (MapManager.Instance.curretMapView.GetTileView(point) != null)
				{
					MapManager.Instance.Player.SetPoint(point, fire: false);
				}
				btnSelect.enabled = true;
			});
			trans.Find("BtnSelectImg").gameObject.SetActive(lightItem.IsLightTypeCustom());
			if (lightItem.IsLightTypeCustom())
			{
				Button BtnSelectImg = trans.Find("BtnSelectImg").GetComponent<Button>();
				BtnSelectImg.enabled = true;
				BtnSelectImg.onClick.RemoveAllListeners();
				BtnSelectImg.onClick.AddListener(delegate
				{
					BtnSelectImg.enabled = false;
					btnSelect.onClick?.Invoke();
					MapEditorUI.Instance.SetDragSelectLight(selectlightItem, isDragImage: true);
					BtnSelectImg.enabled = true;
				});
			}
			Button btnEdit = trans.Find("BtnEdit").GetComponent<Button>();
			btnEdit.enabled = true;
			btnEdit.onClick.RemoveAllListeners();
			btnEdit.onClick.AddListener(delegate
			{
				btnEdit.enabled = false;
				EndDrag();
				btnSelect.onClick?.Invoke();
				MapEditorUI.Instance.ShowEditLight(active: true, lightItem, selectlightItem == lightItem);
				btnEdit.enabled = true;
			});
		});
	}
}
