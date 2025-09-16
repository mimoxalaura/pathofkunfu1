using System.Collections.Generic;
using GProject.Data;
using Manager;
using UnityEngine;
using UnityEngine.UI;

public class UIAreaPrestige : ViewMonoBehaviour
{
	private static Color[] colors = new Color[5]
	{
		Color.red,
		Color.yellow,
		Color.gray,
		Color.green,
		Color.cyan
	};

	[SerializeField]
	[BindField("Trans_DescParent")]
	private Transform trans_DescParent;

	[SerializeField]
	[BindField("Trans_AreaPrestigeParent")]
	private Transform trans_AreaPrestigeParent;

	private List<MapConfig> mapCfgList;

	public override void OnShow(ViewData data = null)
	{
		base.gameObject.SetActive(value: true);
		RefreshDesc();
		RefreshView();
	}

	public override void OnHide()
	{
		base.gameObject.SetActive(value: false);
	}

	private void RefreshView()
	{
		RefreshItemList();
	}

	private void RefreshItemList()
	{
		if (mapCfgList == null)
		{
			mapCfgList = new List<MapConfig>();
			foreach (KeyValuePair<int, MapConfig> item in Singleton<GDataManager>.Instance.dicMapConfig)
			{
				MapConfig value = item.Value;
				if (value.BigMap == 1)
				{
					mapCfgList.Add(value);
				}
			}
		}
		trans_AreaPrestigeParent.SimplePool(mapCfgList.Count, delegate(Transform transItems, int index)
		{
			MapConfig mapCfg = mapCfgList[index];
			transItems.GetComponent<AreaPrestigeItem>().RefreshView(mapCfg);
		});
	}

	private void RefreshDesc()
	{
		AreaPrestigeSettingData data = Singleton<GDataManager>.Instance.areaPrestigeSettingData;
		trans_DescParent.SimplePool(data.descList.Count, delegate(Transform transItem, int index)
		{
			string text = data.descList[index];
			Color color = colors[index];
			transItem.GetComponent<Image>().color = color;
			transItem.GetComponentInChildren<Text>().text = text;
		});
	}
}
