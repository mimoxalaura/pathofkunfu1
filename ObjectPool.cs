using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
	public static ObjectPool Instance;

	private Transform _transform;

	private GameObject _gameObject;

	public Dictionary<string, Transform> dicTransform;

	private void Awake()
	{
		if (Instance != null)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		_transform = base.transform;
		_gameObject = base.gameObject;
		Instance = this;
		InitDicTransform();
	}

	private void OnDestroy()
	{
		ClearPool();
		_transform = null;
		_gameObject = null;
	}

	private void InitDicTransform()
	{
		if (dicTransform == null)
		{
			dicTransform = new Dictionary<string, Transform>();
		}
		int childCount = _transform.childCount;
		if (childCount > 0)
		{
			Transform transform = null;
			for (int i = 0; i < childCount; i++)
			{
				transform = _transform.GetChild(i);
				dicTransform[transform.name] = transform;
			}
		}
	}

	public void ClearPool()
	{
		if (dicTransform != null && dicTransform.Count > 0)
		{
			foreach (Transform value in dicTransform.Values)
			{
				Object.Destroy(value.gameObject);
			}
			dicTransform.Clear();
		}
		base.transform.DestroyAllChild();
	}

	public bool ContainObj(string name)
	{
		if (dicTransform != null)
		{
			return dicTransform.ContainsKey(name);
		}
		return false;
	}

	public Transform GetObjByName(string name)
	{
		Transform value = null;
		if (dicTransform == null)
		{
			dicTransform = new Dictionary<string, Transform>();
		}
		else
		{
			dicTransform.TryGetValue(name, out value);
		}
		if (value == null)
		{
			value = _transform.Find(name);
			if (value != null)
			{
				dicTransform[name] = value;
			}
		}
		if (value != null)
		{
			int childCount = value.childCount;
			if (childCount > 0)
			{
				Transform transform = value.GetChild(0);
				if (childCount == 1)
				{
					transform = Object.Instantiate(transform);
					transform.name = name;
					transform.SetParent(value);
				}
				return transform;
			}
		}
		return null;
	}

	public void PutObjToPool(Transform trans, string name = null)
	{
		if (trans == null || _transform == null)
		{
			return;
		}
		if (name == null)
		{
			name = trans.name;
		}
		else
		{
			trans.name = name;
		}
		Transform value = null;
		if (dicTransform == null)
		{
			dicTransform = new Dictionary<string, Transform>();
		}
		else
		{
			dicTransform.TryGetValue(name, out value);
		}
		if (value == null)
		{
			value = _transform.Find(name);
			if (value == null)
			{
				value = new GameObject(name).transform;
				value.SetParent(_transform, worldPositionStays: false);
			}
			dicTransform[name] = value;
		}
		trans.SetParent(value, worldPositionStays: false);
		trans.gameObject.SetActive(value: false);
	}

	public void RemoveObj(string name)
	{
		if (name != null)
		{
			if (dicTransform != null && dicTransform.ContainsKey(name))
			{
				dicTransform.Remove(name);
			}
			Transform transform = _transform.Find(name);
			if (transform != null)
			{
				Object.Destroy(transform.gameObject);
			}
		}
	}

	public void RemoveObjs(List<string> list)
	{
		if (list == null)
		{
			return;
		}
		foreach (string item in list)
		{
			RemoveObj(item);
		}
	}
}
