using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIAvatarModeSwitch : MonoBehaviour
{
	[SerializeField]
	[BindField("Toggle (1)")]
	private Toggle fullLength;

	[SerializeField]
	[BindField("Toggle")]
	private Toggle noFullLength;

	private void Awake()
	{
		fullLength.onValueChanged.AddListener(OnTogglefullLength);
		noFullLength.onValueChanged.AddListener(OnToggleNofullLength);
	}

	private void OnEnable()
	{
		fullLength.SetIsOnWithoutNotify(Singleton<GDataManager>.Instance.playerData.fullLengthShowState);
		noFullLength.SetIsOnWithoutNotify(!Singleton<GDataManager>.Instance.playerData.fullLengthShowState);
	}

	private void OnDisable()
	{
	}

	private void OnTogglefullLength(bool isOn)
	{
		if (isOn)
		{
			Singleton<GDataManager>.Instance.playerData.fullLengthShowState = true;
			EventSystem.Fire(EventName.OnAvatarModeSwitch, Singleton<GDataManager>.Instance.playerData.fullLengthShowState);
			noFullLength.SetIsOnWithoutNotify(!Singleton<GDataManager>.Instance.playerData.fullLengthShowState);
		}
	}

	private void OnToggleNofullLength(bool isOn)
	{
		if (isOn)
		{
			Singleton<GDataManager>.Instance.playerData.fullLengthShowState = false;
			EventSystem.Fire(EventName.OnAvatarModeSwitch, Singleton<GDataManager>.Instance.playerData.fullLengthShowState);
			fullLength.SetIsOnWithoutNotify(Singleton<GDataManager>.Instance.playerData.fullLengthShowState);
		}
	}
}
