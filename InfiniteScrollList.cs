using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfiniteScrollList : MonoBehaviour
{
	public ScrollRect scrollRect;

	public RectTransform content;

	public GameObject itemPrefab;

	public float itemHeight = 100f;

	private int itemCount = 1000;

	private List<RectTransform> itemPool = new List<RectTransform>();

	private int startIndex;

	private int endIndex;

	private Action<GameObject, int> myCallback;

	private void Start()
	{
		content.sizeDelta = new Vector2(content.sizeDelta.x, (float)itemCount * itemHeight);
		InitializePool();
		scrollRect.onValueChanged.AddListener(OnScroll);
	}

	public void SetData(Action<GameObject, int> callback, int itemNum)
	{
		myCallback = callback;
		itemCount = itemNum;
	}

	private void InitializePool()
	{
		int num = Mathf.CeilToInt(scrollRect.viewport.rect.height / itemHeight) + 1;
		for (int i = 0; i < num; i++)
		{
			RectTransform component = UnityEngine.Object.Instantiate(itemPrefab, content).GetComponent<RectTransform>();
			itemPool.Add(component);
		}
		UpdateItems();
	}

	private void OnScroll(Vector2 pos)
	{
		UpdateItems();
	}

	private void UpdateItems()
	{
		startIndex = Mathf.FloorToInt(content.anchoredPosition.y / itemHeight);
		startIndex = Mathf.Max(0, startIndex);
		endIndex = startIndex + itemPool.Count;
		endIndex = Mathf.Min(itemCount - 1, endIndex);
		for (int i = 0; i < itemPool.Count; i++)
		{
			int num = startIndex + i;
			if (num <= endIndex)
			{
				itemPool[i].gameObject.SetActive(value: true);
				UpdateItemData(itemPool[i].gameObject, num);
			}
			else
			{
				itemPool[i].gameObject.SetActive(value: false);
			}
		}
	}

	private void UpdateItemData(GameObject item, int index)
	{
		myCallback?.Invoke(item, index);
	}
}
