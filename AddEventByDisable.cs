using Gamepad.GamepadEventSystem;
using UnityEngine;

public class AddEventByDisable : MonoBehaviour
{
	private void OnEnable()
	{
		GameEventManager.Instance.isUserD_Pad_Down = true;
		GameEventManager.Instance.isUserD_Pad_Up = true;
	}

	private void OnDisable()
	{
		GameEventManager.Instance.isUserD_Pad_Down = false;
		GameEventManager.Instance.isUserD_Pad_Up = false;
	}
}
