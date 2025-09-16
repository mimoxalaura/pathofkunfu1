using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class TransformExtensions
{
	private static WaitForSeconds waitForSeconds = new WaitForSeconds(0.1f);

	public static T GetOrAddComponent<T>(this Transform transform) where T : Component
	{
		if (transform == null)
		{
			return null;
		}
		return transform.gameObject.GetOrAddComponent<T>();
	}

	public static void DoLocalMovePosition(this Transform transform)
	{
		transform.DOComplete();
	}

	public static Tweener DoScaleYoyo(this Transform transform, float scale, float time, int loop = 1)
	{
		return transform.DOScale(scale, time).SetLoops(loop, LoopType.Yoyo).SetEase(Ease.InCirc);
	}

	public static void DoLocalMovePosition(this Transform transform, Vector3 endPos, float time, Action callBack)
	{
		Tweener t = transform.DOLocalMove(endPos, time);
		if (callBack != null)
		{
			t.OnComplete(delegate
			{
				callBack?.Invoke();
			});
		}
	}

	public static void DoMovePosition(this Transform transform, Vector3 endPos, float time, Action callBack)
	{
		Tweener t = transform.DOMove(endPos, time);
		if (callBack != null)
		{
			t.OnComplete(delegate
			{
				callBack?.Invoke();
			});
		}
	}

	public static Tweener DOLocalRotate(this Transform transform, Vector3 endPos, float time, Action callBack)
	{
		Tweener tweener = transform.DOLocalRotate(endPos, time);
		if (callBack != null)
		{
			tweener.OnComplete(delegate
			{
				callBack?.Invoke();
			});
		}
		return tweener;
	}

	public static void DORotate(this Transform transform, Vector3 endPos, float time, Action callBack)
	{
		Tweener t = transform.DORotate(endPos, time);
		if (callBack != null)
		{
			t.OnComplete(delegate
			{
				callBack?.Invoke();
			});
		}
	}

	public static Coroutine DelayDoSomething(this MonoBehaviour monoBehaviour, float time, Action callback)
	{
		return monoBehaviour.StartCoroutine(_DelayDoSomething(time, callback));
	}

	public static IEnumerator _DelayDoSomething(float time, Action callback)
	{
		yield return new WaitForSeconds(time);
		callback?.Invoke();
	}

	public static void DelayLoadScene(this MonoBehaviour monoBehaviour, float time, string sceneName, Action callback)
	{
		monoBehaviour.StartCoroutine(DelayLoadScene(time, sceneName, callback));
	}

	public static IEnumerator DelayLoadScene(float time, string sceneName, Action callBack)
	{
		yield return new WaitForSeconds(time);
		AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
		while (!asyncOperation.isDone || asyncOperation.progress < 0.9f)
		{
			yield return waitForSeconds;
			asyncOperation.allowSceneActivation = true;
			yield return null;
		}
		callBack?.Invoke();
	}

	public static Transform FindChildByName(this Transform transform, string name)
	{
		if (transform == null)
		{
			return null;
		}
		Transform transform2 = transform.Find(name);
		if (transform2 != null)
		{
			return transform2;
		}
		return null;
	}

	public static List<Transform> FindChildsByName(this Transform transform, string name)
	{
		if (transform == null)
		{
			return null;
		}
		List<Transform> list = new List<Transform>();
		int childCount = transform.childCount;
		if (childCount == 0)
		{
			return null;
		}
		for (int i = 0; i < childCount; i++)
		{
			if (transform.GetChild(i).name == name)
			{
				list.Add(transform.GetChild(i));
			}
		}
		return list;
	}

	public static void RemoveAllChild(this Transform transform)
	{
		if (!(transform == null))
		{
			transform.DestroyAllChild();
		}
	}

	public static void DestroyAllChild(this Transform transform, bool immediate = false)
	{
		if (transform == null)
		{
			return;
		}
		int childCount = transform.childCount;
		if (childCount == 0)
		{
			return;
		}
		Transform transform2 = null;
		for (int num = childCount - 1; num >= 0; num--)
		{
			transform2 = transform.GetChild(num);
			if (transform2 != null)
			{
				if (immediate)
				{
					UnityEngine.Object.DestroyImmediate(transform2.gameObject);
				}
				else
				{
					UnityEngine.Object.Destroy(transform2.gameObject);
				}
				transform2 = null;
			}
		}
	}

	public static void SetChildActive(this Transform trans, bool active)
	{
		if (trans == null)
		{
			return;
		}
		int childCount = trans.childCount;
		if (childCount > 0)
		{
			for (int i = 0; i < childCount; i++)
			{
				trans.GetChild(i).gameObject.SetActive(active);
			}
		}
	}

	public static int GetActiveChildCount(this Transform trans)
	{
		if (trans == null)
		{
			return 0;
		}
		int num = 0;
		int childCount = trans.childCount;
		if (childCount > 0)
		{
			for (int i = 0; i < childCount; i++)
			{
				if (trans.GetChild(i).gameObject.activeSelf)
				{
					num++;
				}
			}
		}
		return num;
	}

	public static void SimplePool(this Transform trans, int count, Action<Transform, int> callback)
	{
		if (trans.childCount == 0)
		{
			return;
		}
		if (count == 0)
		{
			trans.SetChildActive(active: false);
			return;
		}
		Transform child = trans.GetChild(0);
		Transform transform = null;
		for (int i = 0; i < count; i++)
		{
			transform = ((trans.childCount >= i + 1) ? trans.GetChild(i) : UnityEngine.Object.Instantiate(child, trans, worldPositionStays: false));
			transform.gameObject.SetActive(value: true);
			callback?.Invoke(transform, i);
		}
		for (int j = count; j < trans.childCount; j++)
		{
			trans.GetChild(j).gameObject.SetActive(value: false);
		}
	}

	public static void SimplePool_Add(this Transform trans, int count, int sibling, Action<Transform, int> callback)
	{
		if (trans.childCount == 0 || count == 0)
		{
			return;
		}
		Transform child = trans.GetChild(0);
		for (int i = 0; i < count; i++)
		{
			Transform transform = null;
			for (int j = 1; j < trans.childCount; j++)
			{
				Transform child2 = trans.GetChild(j);
				if (!child2.gameObject.activeSelf)
				{
					transform = child2;
					break;
				}
			}
			if (transform == null)
			{
				transform = UnityEngine.Object.Instantiate(child, trans, worldPositionStays: false);
			}
			transform.SetSiblingIndex(sibling);
			transform.gameObject.SetActive(value: true);
			callback?.Invoke(transform, i);
		}
	}

	public static List<GameObject> SimplePoolObjList(this Transform trans, int count)
	{
		List<GameObject> list = new List<GameObject>();
		Transform child = trans.GetChild(0);
		Transform transform = null;
		for (int i = 0; i < count; i++)
		{
			transform = ((trans.childCount >= i + 1) ? trans.GetChild(i) : UnityEngine.Object.Instantiate(child, trans, worldPositionStays: false));
			list.Add(transform.gameObject);
			transform.gameObject.SetActive(value: true);
		}
		for (int j = count; j < trans.childCount; j++)
		{
			trans.GetChild(j).gameObject.SetActive(value: false);
		}
		return list;
	}

	public static IEnumerator SimplePoolYield(this Transform trans, int count, Action<Transform, int> callback, Func<IEnumerator> yieldFunc)
	{
		trans.SetChildActive(active: false);
		if (count != 0)
		{
			Transform item = trans.GetChild(0);
			int i = 0;
			while (i < count)
			{
				Transform transform = ((trans.childCount >= i + 1) ? trans.GetChild(i) : UnityEngine.Object.Instantiate(item, trans, worldPositionStays: false));
				transform.gameObject.SetActive(value: true);
				callback?.Invoke(transform, i);
				yield return yieldFunc;
				int num = i + 1;
				i = num;
			}
		}
	}

	public static void SetUIGray(this Transform trans, bool grayState)
	{
		Material uiGrayMat = UIManager.Instance.uiGrayMat;
		if (null == uiGrayMat)
		{
			Debug.LogError("UI置灰失败，材质丢失！");
			return;
		}
		Graphic[] componentsInChildren = trans.GetComponentsInChildren<Graphic>(includeInactive: true);
		foreach (Graphic graphic in componentsInChildren)
		{
			if (grayState)
			{
				if (graphic.material == null || graphic.material.name == "Default UI Material")
				{
					graphic.material = uiGrayMat;
				}
			}
			else if (graphic.material == uiGrayMat)
			{
				graphic.material = null;
			}
		}
	}
}
