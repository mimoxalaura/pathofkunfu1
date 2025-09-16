using System.Collections.Generic;
using PolyAndCode.UI;
using UnityEngine;

public class ShengPing : ViewMonoBehaviour, IRecyclableScrollRectDataSource
{
	[SerializeField]
	[BindField("RecyclableScrollViewVertical")]
	private RecyclableScrollRect m_recyclableScrollRect;

	private Dictionary<int, string[]> m_allLift = new Dictionary<int, string[]>();

	private void Awake()
	{
		InitData();
		m_recyclableScrollRect.DataSource = this;
	}

	private void InitData()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_allLift == null)
		{
			playerData.m_allLift = new Dictionary<int, string[]>();
		}
		m_allLift = playerData.m_allLift;
	}

	public int GetItemCount()
	{
		return m_allLift.Count;
	}

	public void SetCell(ICell cell, int index)
	{
		(cell as UIShengPingItem).SetUIData(m_allLift[index], index);
	}
}
