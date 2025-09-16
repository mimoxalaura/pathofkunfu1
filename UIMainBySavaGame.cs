using System.Collections;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIMainBySavaGame : ViewMonoBehaviour
{
	private float nextSaveTime;

	private WaitForSeconds _waitForSeconds;

	public GameObject timeItem;

	public Text txtTime;

	public int minSaveTime = 300;

	private float talkReleaseTime;

	private void OnEnable()
	{
		ResetSaveTime();
		timeItem.gameObject.SetActive(value: false);
		if (_waitForSeconds == null)
		{
			_waitForSeconds = new WaitForSeconds(1f);
		}
		StartCoroutine(StartSavaGame());
		EventSystem.Bind(EventName.OnSavaTime, OnChangeSaveIntevalTime);
		EventSystem.Bind<bool>(EventName.OnTalkTouch, OnTalkTouch);
	}

	private void OnDisable()
	{
		StopCoroutine(StartSavaGame());
		EventSystem.UnBind(EventName.OnSavaTime, OnChangeSaveIntevalTime);
		EventSystem.UnBind<bool>(EventName.OnTalkTouch, OnTalkTouch);
	}

	private void OnDestroy()
	{
		_waitForSeconds = null;
		StopCoroutine(StartSavaGame());
	}

	private int GetSaveIntevalTime()
	{
		return PlayerPrefs.GetInt("SavaTime") switch
		{
			0 => 600, 
			1 => minSaveTime, 
			2 => 600, 
			3 => 900, 
			_ => 600, 
		};
	}

	private void OnTalkTouch(bool show)
	{
		if (!show)
		{
			talkReleaseTime = Time.unscaledTime + 2f;
		}
	}

	private void OnChangeSaveIntevalTime()
	{
		ResetSaveTime();
	}

	private void ResetSaveTime()
	{
		nextSaveTime = Time.unscaledTime + (float)GetSaveIntevalTime();
	}

	private IEnumerator StartSavaGame()
	{
		while (true)
		{
			if (MonoSingleton<ResManager>.Instance.CanAutoSave() && nextSaveTime > 0f && Time.unscaledTime >= nextSaveTime && Time.unscaledTime >= talkReleaseTime)
			{
				ResetSaveTime();
				MonoSingleton<ResManager>.Instance.UploadArchive(10001, 2);
			}
			txtTime.text = $"{nextSaveTime - Time.unscaledTime}s";
			yield return _waitForSeconds;
		}
	}
}
