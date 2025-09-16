using System.Collections.Generic;
using UnityEngine;

public class UIShengPing : ViewMonoBehaviour
{
	private List<GameObject> m_allObjList = new List<GameObject>();

	private void Awake()
	{
	}

	private void OnEnable()
	{
		InitData();
	}

	private void OnDisable()
	{
		m_allObjList.ClearObjList();
	}

	private void InitData()
	{
		m_allObjList.ClearObjList();
		GameObject gameObject = Object.Instantiate(MonoSingleton<ResManager>.Instance.GetObjByName("ShengPing"));
		gameObject.transform.SetParent(base.transform, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		m_allObjList.Add(gameObject);
	}
}
