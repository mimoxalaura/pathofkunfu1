using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UI_Wulin_Breathe : MonoBehaviour
{
	public GameObject Anim;

	private Coroutine _delayCoroutine;

	private void OnEnable()
	{
		Anim.SetActive(value: false);
		_delayCoroutine = StartCoroutine(DelayedActivation());
	}

	private void OnDisable()
	{
		if (_delayCoroutine != null)
		{
			StopCoroutine(_delayCoroutine);
		}
	}

	private IEnumerator DelayedActivation()
	{
		yield return new WaitForSeconds(0.3f);
		if (GetComponent<Text>().text == Singleton<GDataManager>.Instance.playerData.GetName())
		{
			Anim.SetActive(value: true);
		}
	}
}
