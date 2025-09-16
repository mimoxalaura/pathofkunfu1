using System.Collections.Generic;
using ActionFrame.Runtime;
using ECA;
using UnityEngine;
using UnityEngine.Pool;

public class ShowBuff : MonoBehaviour
{
	[SerializeField]
	[Header("Buff项预制体")]
	private GameObject m_BuffItemTemplate;

	[SerializeField]
	[Header("对象池")]
	private GameObject m_Pool;

	[SerializeField]
	[Header("Buff项父物体")]
	private GameObject m_Buffs;

	private ObjectPool<UI_BuffItem> m_BuffItemPool;

	private UI_BuffItem Pool_CreateFunc()
	{
		return Object.Instantiate(m_BuffItemTemplate, base.transform).GetComponent<UI_BuffItem>();
	}

	private void Pool_ActionOnGet(UI_BuffItem UI_BuffItem)
	{
		UI_BuffItem.gameObject.SetActive(value: true);
		UI_BuffItem.transform.SetParent(m_Buffs.transform);
	}

	private void Pool_ActionOnRelease(UI_BuffItem UI_BuffItem)
	{
		UI_BuffItem.gameObject.SetActive(value: false);
		UI_BuffItem.m_BuffInfo.gameObject.SetActive(value: false);
		UI_BuffItem.transform.SetParent(m_Pool.transform);
	}

	private void Pool_ActionOnDestroy(UI_BuffItem UI_BuffItem)
	{
		Object.Destroy(UI_BuffItem.gameObject);
	}

	private void BuffListener(BaseBuff newBuff)
	{
		ShowBuffCore(newBuff);
	}

	private void ShowBuffCore(BaseBuff buff)
	{
		m_BuffItemPool.Get().Initialize(buff, m_BuffItemPool);
	}

	private void Awake()
	{
		m_BuffItemPool = new ObjectPool<UI_BuffItem>(Pool_CreateFunc, Pool_ActionOnGet, Pool_ActionOnRelease, Pool_ActionOnDestroy, collectionCheck: true, 100);
	}

	public void ShowBuffList(ESkeletonAnimation hero)
	{
		foreach (KeyValuePair<int, BaseBuff> item in GamePlaySingleton<BuffManager>.Instance.StartObserving(hero, BuffListener))
		{
			ShowBuffCore(item.Value);
		}
	}
}
