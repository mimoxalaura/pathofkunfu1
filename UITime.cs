using System;
using DG.Tweening;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UITime : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	private Transform _transform;

	private GameObject _gameObject;

	private int hourDegree = 30;

	private int selectHour;

	private int tempHour;

	private int addHour;

	private int currentHour;

	private MyTime myTime;

	private Action callBackOnClose;

	private bool onAnimation;

	private float time = 0.25f;

	private Color color1 = Color.white;

	private Color color2 = new Color(1f, 1f, 1f, 0f);

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		InitEvent();
		EventSystem.Bind(EventName.OnHourChange, OnHourChange);
	}

	private void OnDestroy()
	{
		callBackOnClose = null;
		EventSystem.UnBind(EventName.OnHourChange, OnHourChange);
		_transform = null;
		_gameObject = null;
	}

	private void OnEnable()
	{
		OnShow();
	}

	private void OnDisable()
	{
	}

	private void OnShow()
	{
		if (Singleton<GDataManager>.Instance.playerData != null)
		{
			myTime = Singleton<GDataManager>.Instance.playerData.myTime;
		}
		if (myTime != null)
		{
			selectHour = WorldTime.GetTime(TimeUnit.S) - 1;
			ShowHour(WorldTime.GetTime(TimeUnit.S) - 1);
			float z = 58 - selectHour * hourDegree;
			transforms[0].localRotation = Quaternion.Euler(0f, 0f, z);
		}
	}

	public void SetCallback(Action callBack)
	{
		callBackOnClose = callBack;
	}

	private void InitEvent()
	{
		buttons[0].onClick.RemoveAllListeners();
		buttons[0].enabled = true;
		buttons[0].onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			buttons[1].enabled = false;
			tempHour = selectHour;
			tempHour--;
			if (tempHour < 0)
			{
				tempHour = 11;
			}
			if (tempHour == currentHour || selectHour == currentHour)
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "时间不能倒回", 0L);
				buttons[0].enabled = true;
				buttons[1].enabled = true;
			}
			else
			{
				selectHour = tempHour;
				float z = 58 - selectHour * hourDegree;
				TransformExtensions.DOLocalRotate(endPos: new Vector3(0f, 0f, z), transform: transforms[0], time: 0.3f, callBack: delegate
				{
					buttons[0].enabled = true;
					buttons[1].enabled = true;
				});
			}
		});
		buttons[1].onClick.RemoveAllListeners();
		buttons[1].enabled = true;
		buttons[1].onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			buttons[1].enabled = false;
			tempHour = selectHour;
			tempHour++;
			if (tempHour >= 12)
			{
				tempHour = 0;
			}
			if (tempHour == currentHour)
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "不能调整为当前时辰", 0L);
				buttons[0].enabled = true;
				buttons[1].enabled = true;
			}
			else
			{
				selectHour = tempHour;
				float z = 58 - selectHour * hourDegree;
				TransformExtensions.DOLocalRotate(endPos: new Vector3(0f, 0f, z), transform: transforms[0], time: 0.3f, callBack: delegate
				{
					buttons[0].enabled = true;
					buttons[1].enabled = true;
				});
			}
		});
		buttons[2].onClick.RemoveAllListeners();
		buttons[2].enabled = true;
		buttons[2].onClick.AddListener(delegate
		{
			buttons[2].enabled = false;
			if (selectHour == currentHour)
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "当前时辰已是目标时辰", 0L);
				buttons[2].enabled = true;
			}
			else
			{
				onAnimation = true;
				if (selectHour == currentHour)
				{
					addHour = 12;
				}
				else if (selectHour > currentHour)
				{
					addHour = selectHour - currentHour;
				}
				else
				{
					addHour = 12 - currentHour + selectHour;
				}
				ToTargetHour(delegate
				{
					onAnimation = false;
					buttons[2].enabled = true;
					_gameObject.SetActive(value: false);
					callBackOnClose?.Invoke();
					callBackOnClose = null;
					WorldTime.TimeAccel(addHour, AccelType.Sleep, isInteger: false, delegate
					{
						if (addHour >= 6)
						{
							Singleton<PlayerDataManager>.Instance.AddTiLiMax();
						}
					});
				});
			}
		});
		buttons[3].onClick.RemoveAllListeners();
		buttons[3].enabled = true;
		buttons[3].onClick.AddListener(delegate
		{
			buttons[3].enabled = false;
			_gameObject.SetActive(value: false);
			callBackOnClose?.Invoke();
			callBackOnClose = null;
			buttons[3].enabled = true;
		});
	}

	private void OnHourChange()
	{
		if (!onAnimation && myTime != null)
		{
			ShowHour(WorldTime.GetTime(TimeUnit.S));
		}
	}

	private void ShowHour(int hour)
	{
		currentHour = hour;
		for (int i = 0; i < 12; i++)
		{
			images[i].color = new Color(1f, 1f, 1f, (i == hour) ? 1f : 0f);
		}
	}

	private void ToTargetHour(Action callBack)
	{
		if (addHour <= 0)
		{
			myTime.hour = selectHour;
			myTime.time = 0f;
			this.DelayDoSomething(time, delegate
			{
				callBack?.Invoke();
			});
			return;
		}
		addHour--;
		ShowHour(currentHour);
		DOTween.To(() => images[currentHour].color, delegate(Color color)
		{
			images[currentHour].color = color;
		}, color2, time);
		this.DelayDoSomething(time, delegate
		{
			currentHour++;
			if (currentHour > 11)
			{
				currentHour = 0;
			}
			DOTween.To(() => images[currentHour].color, delegate(Color color)
			{
				images[currentHour].color = color;
			}, color1, time);
			this.DelayDoSomething(time, delegate
			{
				ToTargetHour(callBack);
			});
		});
	}
}
