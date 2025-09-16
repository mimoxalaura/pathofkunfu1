using System;
using UnityEngine;

public class DragDropContent : MonoBehaviour
{
	public Action<int, int> OnDragDrop;

	public Action<Transform, int, int, float> OnDragDrop_Accu;

	public Action<Transform> OnBeginDragDrop;

	public GameObject g_empty;

	public void SetEmpty(int index)
	{
		g_empty.transform.SetSiblingIndex(index);
		g_empty.SetActive(value: true);
	}

	public void ActivedEmpty()
	{
		g_empty.transform.SetParent(base.transform);
		g_empty.SetActive(value: true);
	}

	public void DeActivedEmpty()
	{
		g_empty.transform.SetParent(base.transform.parent);
		g_empty.SetActive(value: false);
	}
}
