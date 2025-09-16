using System;
using Gamepad.GamepadEventSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UITip : ViewMonoBehaviour
{
	public Text[] texts;

	public Button[] buttons;

	private GameObject _gameObject;

	private Text tex_ok;

	private Text tex_cancel;

	private void Awake()
	{
		_gameObject = base.gameObject;
		tex_ok = buttons[0].GetComponentInChildren<Text>();
		tex_cancel = buttons[1].GetComponentInChildren<Text>();
	}

	private void OnDestroy()
	{
	}

	public override void HandleEsc()
	{
		if (buttons[1].gameObject.activeInHierarchy)
		{
			CloseTip();
		}
	}

	private void OnEnable()
	{
		if (WordManager.Singleton.Open)
		{
			tex_ok.text = WordManager.Singleton.GetWord(598);
			tex_cancel.text = WordManager.Singleton.GetWord(624);
		}
		else
		{
			tex_ok.text = "确定";
			tex_cancel.text = "取消";
		}
	}

	private void OnDisable()
	{
		RemoveAllListeners();
	}

	public UITip ShowTip(string title, string content, Action callbackOK, Action callbackCancel, bool hideCancelBtn = false, bool isUp = false, GameObject objOK = null, GameObject objCancel = null)
	{
		if (isUp)
		{
			Transform transform = base.transform.FindChildByName("BgImage").transform;
			if ((bool)transform)
			{
				transform.localPosition = new Vector3(0f, 400f, 0f);
			}
		}
		else
		{
			Transform transform2 = base.transform.FindChildByName("BgImage").transform;
			if ((bool)transform2)
			{
				transform2.localPosition = Vector3.zero;
			}
		}
		texts[0].text = title;
		texts[1].text = content;
		buttons[0].onClick.AddListener(delegate
		{
			if (objOK != null)
			{
				GameEventManager.Instance.SetSelectGameObject(objOK);
			}
			CloseTip();
			callbackOK?.Invoke();
		});
		UnityAction call = delegate
		{
			if (objCancel != null)
			{
				GameEventManager.Instance.SetSelectGameObject(objCancel);
			}
			CloseTip();
			callbackCancel?.Invoke();
		};
		buttons[1].onClick.AddListener(call);
		buttons[2].onClick.AddListener(delegate
		{
			CloseTip();
			callbackCancel?.Invoke();
		});
		_gameObject.SetActive(value: true);
		if (hideCancelBtn)
		{
			buttons[0].transform.localPosition = new Vector3(0f, -188f, 0f);
			buttons[1].gameObject.SetActive(value: false);
		}
		else
		{
			buttons[0].transform.localPosition = new Vector3(125f, -188f, 0f);
			buttons[1].gameObject.SetActive(value: true);
		}
		GameEventManager.Instance.SetSelectGameObject(buttons[0].gameObject);
		return this;
	}

	public UITip SetOKText(string str)
	{
		tex_ok.text = str;
		return this;
	}

	public UITip SetCancelText(string str)
	{
		tex_cancel.text = str;
		return this;
	}

	public void CloseTip()
	{
		UIManager.Instance.CloseUI<UITip>();
	}

	public void InvokeEvent()
	{
		buttons[0].onClick?.Invoke();
	}

	private void RemoveAllListeners()
	{
		if (buttons == null)
		{
			return;
		}
		for (int i = 0; i < buttons.Length; i++)
		{
			if ((object)buttons[i] != null)
			{
				buttons[i].onClick.RemoveAllListeners();
			}
		}
	}
}
