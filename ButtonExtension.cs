using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ButtonExtension : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerEnterHandler
{
	private float pressDurationTime = 0.5f;

	private bool responseOnceByPress;

	private float pressStepTime;

	private float doubleClickIntervalTime = 0.5f;

	private UnityEvent onDoubleClick;

	private UnityEvent onPress;

	private UnityEvent onClick;

	private UnityEvent onPointerEnter;

	private UnityEvent onPointerExit;

	private UnityEvent<PointerEventData> onPointerUp;

	private bool isDown;

	private bool isPress;

	private float downTime;

	private float clickIntervalTime;

	private int clickTimes;

	private float currPressStepTime;

	public static ButtonExtension Get(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		return go.GetComponent<ButtonExtension>() ?? go.AddComponent<ButtonExtension>();
	}

	public static ButtonExtension Get(Component com)
	{
		if (com == null)
		{
			return null;
		}
		return Get(com.gameObject);
	}

	public ButtonExtension RemoveAllListener()
	{
		RemoveAllClick();
		onClick = null;
		RemoveAllDoubleClick();
		onDoubleClick = null;
		RemoveAllPress();
		onPress = null;
		RemoveAllEnter();
		onPointerEnter = null;
		RemoveAllExit();
		onPointerExit = null;
		RemoveAllPointerUp();
		onPointerUp = null;
		return this;
	}

	public ButtonExtension AddClick(UnityAction call)
	{
		onClick = onClick ?? new UnityEvent();
		onClick.AddListener(call);
		return this;
	}

	public ButtonExtension RemoveClick(UnityAction call)
	{
		onClick?.RemoveListener(call);
		return this;
	}

	public ButtonExtension RemoveAllClick()
	{
		onClick?.RemoveAllListeners();
		return this;
	}

	public ButtonExtension AddPress(UnityAction call)
	{
		onPress = onPress ?? new UnityEvent();
		onPress.AddListener(call);
		return this;
	}

	public ButtonExtension SetPressStep(float step, float pressDurationTime = 0.5f, bool onlyOnce = false)
	{
		pressStepTime = step;
		responseOnceByPress = onlyOnce;
		this.pressDurationTime = pressDurationTime;
		return this;
	}

	public ButtonExtension RemovePress(UnityAction call)
	{
		onPress?.RemoveListener(call);
		return this;
	}

	public ButtonExtension RemoveAllPress()
	{
		onPress?.RemoveAllListeners();
		return this;
	}

	public ButtonExtension AddDoubleClick(UnityAction call)
	{
		onDoubleClick = onDoubleClick ?? new UnityEvent();
		onDoubleClick.AddListener(call);
		return this;
	}

	public ButtonExtension RemoveDoubleClick(UnityAction call)
	{
		onDoubleClick?.RemoveListener(call);
		return this;
	}

	public ButtonExtension RemoveAllDoubleClick()
	{
		onDoubleClick?.RemoveAllListeners();
		return this;
	}

	public ButtonExtension AddEnter(UnityAction call)
	{
		onPointerEnter = onPointerEnter ?? new UnityEvent();
		onPointerEnter.AddListener(call);
		return this;
	}

	public ButtonExtension RemoveEnter(UnityAction call)
	{
		onPointerEnter?.RemoveListener(call);
		return this;
	}

	public ButtonExtension RemoveAllEnter()
	{
		onPointerEnter?.RemoveAllListeners();
		return this;
	}

	public ButtonExtension AddExit(UnityAction call)
	{
		onPointerExit = onPointerExit ?? new UnityEvent();
		onPointerExit.AddListener(call);
		return this;
	}

	public void CheckClickEvent()
	{
		if (!isPress)
		{
			if (onDoubleClick == null)
			{
				onClick?.Invoke();
			}
			else
			{
				clickTimes++;
			}
		}
		else
		{
			isPress = false;
		}
		StopCoroutine("StartPressInvoke");
	}

	public ButtonExtension RemoveExit(UnityAction call)
	{
		onPointerExit?.RemoveListener(call);
		return this;
	}

	public ButtonExtension RemoveAllExit()
	{
		onPointerExit?.RemoveAllListeners();
		return this;
	}

	public ButtonExtension AddPointerUp(UnityAction<PointerEventData> call)
	{
		onPointerUp = onPointerUp ?? new UnityEvent<PointerEventData>();
		onPointerUp.AddListener(call);
		return this;
	}

	public ButtonExtension RemovePointerUp(UnityAction<PointerEventData> call)
	{
		onPointerUp?.RemoveListener(call);
		return this;
	}

	public ButtonExtension RemoveAllPointerUp()
	{
		onPointerUp?.RemoveAllListeners();
		return this;
	}

	private void Update()
	{
		if (isPress)
		{
			return;
		}
		if (isDown && onPress != null)
		{
			downTime += Time.unscaledDeltaTime;
			if (downTime > pressDurationTime)
			{
				isPress = true;
				StartCoroutine("StartPressInvoke");
				return;
			}
		}
		if (clickTimes < 1)
		{
			return;
		}
		clickIntervalTime += Time.unscaledDeltaTime;
		if (clickIntervalTime >= doubleClickIntervalTime)
		{
			if (clickTimes >= 2)
			{
				onDoubleClick?.Invoke();
			}
			else
			{
				onClick?.Invoke();
			}
			clickTimes = 0;
			clickIntervalTime = 0f;
		}
	}

	private IEnumerator StartPressInvoke()
	{
		if (responseOnceByPress)
		{
			onPress?.Invoke();
			yield return null;
			yield break;
		}
		int count = 0;
		currPressStepTime = pressStepTime;
		while (isPress)
		{
			onPress?.Invoke();
			yield return new WaitForSeconds(currPressStepTime);
			if (currPressStepTime > 0f)
			{
				count++;
				if (count % 8 == 0)
				{
					currPressStepTime *= 0.9f;
				}
			}
		}
	}

	public float GetCurrPressStepTime()
	{
		return currPressStepTime;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		isDown = true;
		downTime = 0f;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		isDown = false;
		onPointerUp?.Invoke(eventData);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		onPointerEnter?.Invoke();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		isDown = false;
		isPress = false;
		StopCoroutine("StartPressInvoke");
		onPointerExit?.Invoke();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!isPress)
		{
			if (onDoubleClick == null)
			{
				onClick?.Invoke();
			}
			else
			{
				clickTimes++;
			}
		}
		else
		{
			isPress = false;
		}
		StopCoroutine("StartPressInvoke");
	}
}
