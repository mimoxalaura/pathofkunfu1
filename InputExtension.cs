using UnityEngine;
using UnityEngine.EventSystems;

public static class InputExtension
{
	public static bool InputOnUI()
	{
		if (Input.touchCount == 0)
		{
			return EventSystem.current.IsPointerOverGameObject(-1);
		}
		Touch[] touches = Input.touches;
		foreach (Touch touch in touches)
		{
			if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
			{
				return true;
			}
		}
		return false;
	}

	public static bool AnyPressInput()
	{
		if (Input.touchSupported && Input.touches.Length != 0)
		{
			Touch[] touches = Input.touches;
			foreach (Touch touch in touches)
			{
				if (touch.phase == TouchPhase.Began)
				{
					return true;
				}
			}
			return false;
		}
		return Input.anyKeyDown;
	}

	public static bool AnyInputOnUI()
	{
		if (Input.touchSupported)
		{
			if (Input.touches.Length != 0)
			{
				Touch[] touches = Input.touches;
				int num = 0;
				if (num < touches.Length)
				{
					Touch touch = touches[num];
					return EventSystem.current.IsPointerOverGameObject(touch.fingerId);
				}
			}
		}
		else if (Input.anyKeyDown)
		{
			return EventSystem.current.IsPointerOverGameObject(-1);
		}
		return false;
	}

	public static bool AnyPressInputOnUI()
	{
		if (AnyPressInput())
		{
			return !AnyInputOnUI();
		}
		return false;
	}
}
