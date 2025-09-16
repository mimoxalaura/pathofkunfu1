using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CanvasShowPreLayer : MonoBehaviour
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

	private void Awake()
	{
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
			OnClose();
			buttons[0].enabled = true;
		});
	}

	public void OnClose()
	{
		_gameObject.SetActive(value: false);
	}

	public void ShowUpLayer(List<UpObjectView> listUpObjectView)
	{
		transforms[0].SimplePool(listUpObjectView.Count, delegate(Transform trans, int index)
		{
			UpObjectView upObjectView = listUpObjectView[index];
			Sprite sprite = upObjectView.spriteRenderer.sprite;
			Transform obj = trans.Find("BgImage/Image");
			obj.GetComponent<Image>().sprite = sprite;
			Rect rect = sprite.rect;
			float aspectRatio = rect.width / rect.height;
			obj.GetComponent<AspectRatioFitter>().aspectRatio = aspectRatio;
			Button btnSelect = trans.Find("BtnSelect").GetComponent<Button>();
			btnSelect.enabled = true;
			btnSelect.onClick.RemoveAllListeners();
			btnSelect.onClick.AddListener(delegate
			{
				btnSelect.enabled = false;
				MapEditorUI.Instance.SetSelectUpObjectView(upObjectView);
				OnClose();
				btnSelect.enabled = true;
			});
		});
	}
}
