using System.Collections.Generic;
using GMap;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIModifyTileCustomAttribute : MonoBehaviour
{
	private Transform _transform;

	private GameObject _gameObject;

	[SerializeField]
	private Transform _transformContent;

	[SerializeField]
	private Transform _transformContentPos;

	[SerializeField]
	private Text _textTilePos;

	private List<TileView> tileViews;

	private TileView tileView;

	private GameObject objScrollViewPos;

	private int showCount;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
	}

	public void ShowView(List<TileView> _tileViews, TileView _tileView)
	{
		tileViews = _tileViews;
		this.tileView = _tileView;
		_textTilePos.text = $"({this.tileView.tile.X}, {this.tileView.tile.Y})";
		TileCustomData tileCustomData = this.tileView.tileCustomData;
		showCount = 1;
		int keyValueCount = 0;
		if (tileCustomData != null && (keyValueCount = tileCustomData.KeyValue.Count) > 0)
		{
			showCount = keyValueCount;
		}
		_transformContent.SimplePool(showCount, delegate(Transform item, int index)
		{
			KeyValue keyValue = null;
			if (index < keyValueCount)
			{
				keyValue = tileCustomData.KeyValue[index];
			}
			InitItemKeyValue(keyValue, item, index);
		});
		if (objScrollViewPos == null)
		{
			objScrollViewPos = _transformContentPos.parent.parent.gameObject;
		}
		if (tileViews == null)
		{
			objScrollViewPos.SetActive(value: false);
			return;
		}
		objScrollViewPos.SetActive(value: true);
		TileView tileView = null;
		_transformContentPos.SimplePool(tileViews.Count + 1, delegate(Transform trans, int index)
		{
			if (index != 0)
			{
				tileView = tileViews[index - 1];
				Text component = trans.GetComponent<Text>();
				component.fontStyle = FontStyle.Normal;
				component.text = $"({tileView.Point.X:D2},{tileView.Point.Y:D2})";
			}
		});
	}

	public void AddEmptyKeyValue()
	{
		showCount++;
		_transformContent.SimplePool(showCount, delegate(Transform item, int index)
		{
			if (showCount - index <= 1)
			{
				InitItemKeyValue(null, item, index);
			}
		});
	}

	private void OnDelKey(string key)
	{
		showCount--;
		if (tileViews != null && tileViews.Count > 0)
		{
			foreach (TileView tileView in tileViews)
			{
				DelSingleKey(tileView, key);
			}
			return;
		}
		DelSingleKey(this.tileView, key);
	}

	private void OnUpdateKey(string key, string value)
	{
		if (tileViews != null && tileViews.Count > 0)
		{
			foreach (TileView tileView in tileViews)
			{
				UpdateSingleKeyTileView(tileView, key, value);
			}
			return;
		}
		UpdateSingleKeyTileView(this.tileView, key, value);
	}

	private void UpdateSingleKeyTileView(TileView tileView, string key, string value)
	{
		TileCustomData tileCustomData = tileView.tileCustomData;
		if (tileCustomData == null)
		{
			tileCustomData = (tileView.tileCustomData = new TileCustomData());
		}
		RepeatedField<KeyValue> keyValue = tileCustomData.KeyValue;
		if (keyValue.Count > 0)
		{
			foreach (KeyValue item in keyValue)
			{
				if (item.Key.Equals(key))
				{
					item.Value = value;
					return;
				}
			}
		}
		KeyValue keyValue2 = new KeyValue();
		keyValue2.Key = key;
		keyValue2.Value = value;
		keyValue.Add(keyValue2);
	}

	private void DelSingleKey(TileView tileView, string key)
	{
		TileCustomData tileCustomData = tileView.tileCustomData;
		if (tileCustomData == null)
		{
			return;
		}
		RepeatedField<KeyValue> keyValue = tileCustomData.KeyValue;
		if (keyValue.Count == 0)
		{
			return;
		}
		KeyValue keyValue2 = null;
		foreach (KeyValue item in keyValue)
		{
			if (item.Key.Equals(key))
			{
				keyValue2 = item;
				break;
			}
		}
		if (keyValue2 != null)
		{
			keyValue.Remove(keyValue2);
		}
	}

	private void InitItemKeyValue(KeyValue keyValue, Transform item, int index)
	{
		InputField textKey = item.Find("InputFieldKey").GetComponent<InputField>();
		InputField textValue = item.Find("InputFieldValue").GetComponent<InputField>();
		if (keyValue != null)
		{
			textKey.text = keyValue.Key;
			textValue.text = keyValue.Value;
		}
		else
		{
			textKey.text = string.Empty;
			textValue.text = string.Empty;
		}
		Button btnOk = item.Find("ButtonOk").GetComponent<Button>();
		btnOk.enabled = true;
		btnOk.onClick.RemoveAllListeners();
		btnOk.onClick.AddListener(delegate
		{
			btnOk.enabled = false;
			string text = textKey.text.Trim();
			if (string.IsNullOrEmpty(text))
			{
				MapEditorUI.Instance.ShowGetItem(null, "key不能为空", 0);
				btnOk.enabled = true;
			}
			else
			{
				string value = textValue.text.Trim();
				OnUpdateKey(text, value);
				MapEditorUI.Instance.ShowGetItem(null, "添加自定义属性完成，记得点击保存地图数据！", 0);
				btnOk.enabled = true;
			}
		});
		Button btnDel = item.Find("ButtonDel").GetComponent<Button>();
		btnDel.enabled = true;
		btnDel.onClick.RemoveAllListeners();
		btnDel.onClick.AddListener(delegate
		{
			btnDel.enabled = false;
			string text = textKey.text.Trim();
			if (string.IsNullOrEmpty(text))
			{
				MapEditorUI.Instance.ShowGetItem(null, "key不能为空", 0);
				btnDel.enabled = true;
			}
			else
			{
				textValue.text.Trim();
				OnDelKey(text);
				MapEditorUI.Instance.ShowGetItem(null, "删除Key完成，记得点击保存地图数据！", 0);
				item.gameObject.SetActive(value: false);
				btnDel.enabled = true;
			}
		});
	}

	public void Close()
	{
		tileViews = null;
		tileView = null;
		_gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		_transform = null;
		_gameObject = null;
	}
}
