using System.Collections.Generic;
using Grygus.Utilities.Pool;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
	public static PoolManager Instance;

	[SerializeField]
	private Transform transScrollviewBuff;

	private IPool<BuffComponent> poolBuff;

	private IPool<Transform> poolScrollviewBuff;

	private List<IPool> listPool = new List<IPool>();

	private static string DefaultPoolName = "Default";

	private void Awake()
	{
		if (Instance != null)
		{
			Object.Destroy(this);
		}
		else
		{
			Instance = this;
		}
	}

	private void OnDestroy()
	{
		Instance = null;
		if (poolBuff != null)
		{
			poolBuff.Clear();
			poolBuff = null;
		}
		if (poolScrollviewBuff != null)
		{
			poolScrollviewBuff.Clear();
			poolScrollviewBuff = null;
		}
	}

	public IPool<T> GetPool<T>(string name = "Default") where T : class, new()
	{
		IPool<T> pool = Cache<T>.Caches[name];
		pool.AllowExpand();
		return pool;
	}

	public IPool<Transform> GetPoolScrollviewBuff(Transform prefab)
	{
		if (poolScrollviewBuff == null)
		{
			poolScrollviewBuff = Cache<Transform>.Caches["poolScrollviewBuff"];
			poolScrollviewBuff.SetFactory(delegate
			{
				Transform result = null;
				if (prefab != null)
				{
					result = Object.Instantiate(prefab);
				}
				return result;
			});
			poolScrollviewBuff.SetResetAction(delegate(Transform trans)
			{
				if (trans != null)
				{
					trans.gameObject.SetActive(value: false);
				}
			});
			poolScrollviewBuff.AllowExpand();
			poolScrollviewBuff.Generate(4);
		}
		return poolScrollviewBuff;
	}

	public Transform GetTransScrollviewBuff()
	{
		if (poolScrollviewBuff != null)
		{
			if (poolScrollviewBuff.Count == 0)
			{
				poolScrollviewBuff.Generate(4);
			}
			return poolScrollviewBuff.Pop();
		}
		return null;
	}

	public void PushBackScrollviewBuff(Transform trans)
	{
		if (poolScrollviewBuff != null)
		{
			poolScrollviewBuff.Push(trans);
		}
	}

	public void PrintPoolCount()
	{
		Debug.LogError($" poolBuff.Count {poolBuff.Count}");
	}

	public BuffComponent GetBuffComponent()
	{
		if (poolBuff == null)
		{
			Cache<BuffComponent>.Generate(10);
			poolBuff = Cache<BuffComponent>.DefaultPool;
			poolBuff.SetResetAction(delegate(BuffComponent buff)
			{
				buff.OnExit();
			});
			poolBuff.AllowExpand();
		}
		Debug.LogError($" poolBuff.Count {poolBuff.Count}");
		_ = poolBuff.Count;
		return poolBuff.Pop();
	}

	public void PushBackBuffComponent(BuffComponent buffComponent)
	{
		if (poolBuff != null)
		{
			poolBuff.Push(buffComponent);
		}
	}
}
