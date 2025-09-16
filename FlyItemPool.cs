using System.Collections.Generic;
using UnityEngine;

public class FlyItemPool : MonoBehaviour
{
	private static FlyItemPool instance;

	private Dictionary<string, Queue<GameObject>> objectPoolDict = new Dictionary<string, Queue<GameObject>>();

	public static FlyItemPool Instance
	{
		get
		{
			if (instance == null)
			{
				instance = Object.FindObjectOfType<FlyItemPool>();
				if (instance == null)
				{
					instance = new GameObject(typeof(FlyItemPool).Name).AddComponent<FlyItemPool>();
				}
			}
			return instance;
		}
	}

	public void InitializePool(string itemType, GameObject prefab, int initialSize)
	{
		if (!objectPoolDict.ContainsKey(itemType))
		{
			Queue<GameObject> queue = new Queue<GameObject>();
			objectPoolDict[itemType] = queue;
			for (int i = 0; i < initialSize; i++)
			{
				GameObject gameObject = Object.Instantiate(prefab);
				gameObject.SetActive(value: false);
				queue.Enqueue(gameObject);
			}
		}
	}

	public GameObject GetFlyItem(string itemType)
	{
		if (objectPoolDict.ContainsKey(itemType) && objectPoolDict[itemType].Count > 0)
		{
			GameObject obj = objectPoolDict[itemType].Dequeue();
			obj.SetActive(value: true);
			return obj;
		}
		return null;
	}

	public void ReturnFlyItem(string itemType, GameObject obj)
	{
		obj.SetActive(value: false);
		objectPoolDict[itemType].Enqueue(obj);
	}
}
