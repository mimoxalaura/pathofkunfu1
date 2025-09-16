using System.Collections.Generic;
using Manager;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UILife : ViewMonoBehaviour
{
	public GameObject prefab;

	public Transform parent;

	private List<GameObject> poolList;

	public override void OnShow(ViewData data = null)
	{
		if (data != null)
		{
			PageContentViewData pageContentViewData = (PageContentViewData)data;
			if (pageContentViewData.NpcData.lifes != null)
			{
				for (int num = pageContentViewData.NpcData.lifes.Count - 1; num >= 0; num--)
				{
					ShowBubble(pageContentViewData.NpcData.lifes[num].date, pageContentViewData.NpcData.lifes[num].life);
				}
			}
		}
		base.gameObject.SetActive(value: true);
	}

	public override void OnHide()
	{
		if (poolList != null)
		{
			foreach (GameObject pool in poolList)
			{
				pool.SetActive(value: false);
			}
		}
		base.gameObject.SetActive(value: false);
	}

	public void ShowBubble(string date, string message)
	{
		if (poolList == null)
		{
			poolList = new List<GameObject>();
		}
		foreach (GameObject pool in poolList)
		{
			if (!pool.activeSelf)
			{
				SetMessage(pool, date, message);
				return;
			}
		}
		GameObject gameObject = Object.Instantiate(prefab, parent);
		poolList.Add(gameObject);
		SetMessage(gameObject, date, message);
	}

	private void SetMessage(GameObject obj, string date, string message)
	{
		obj.SetActive(value: true);
		obj.transform.Find("dateTxt").GetComponent<Text>().text = date;
		obj.transform.Find("messageTxt").GetComponent<Text>().text = message;
	}
}
