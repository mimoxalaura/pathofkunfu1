using System.Collections;
using UnityEngine;

public class CommonSeriesAnmation : MonoBehaviour
{
	[Header("系列帧对象")]
	public GameObject[] m_seriesObjList;

	private void OnEnable()
	{
		StartCoroutine("SeriesAnmation");
	}

	private IEnumerator SeriesAnmation()
	{
		bool canShow = m_seriesObjList.Length != 0;
		_ = m_seriesObjList.Length;
		int now = 0;
		while (canShow)
		{
			for (int i = 0; i < m_seriesObjList.Length; i++)
			{
				m_seriesObjList[i].SetActive(value: false);
			}
			m_seriesObjList[now].SetActive(value: true);
			now++;
			if (now == m_seriesObjList.Length)
			{
				now = 0;
			}
			yield return new WaitForSeconds(1f);
		}
	}
}
