using System.Collections.Generic;
using GProject.Data;
using UnityEngine;
using UnityEngine.UI;

public class AreaPrestigeItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Txt_Name")]
	private Text txt_Name;

	[SerializeField]
	[BindField("Slider_PrestigeValue")]
	private Slider Slider_PrestigeValue;

	[SerializeField]
	[BindField("Slider_PrestigeValue/Txt_PrestigeValue")]
	private Text txt_PrestigeValue;

	[SerializeField]
	[BindField("Img_Handle")]
	private Image Img_Handle;

	[SerializeField]
	private List<Sprite> handleSpriteList;

	public void RefreshView(MapConfig mapCfg)
	{
		txt_Name.text = mapCfg.地图名称;
		long areaPrestige = AreaPrestigeHelper.GetAreaPrestige(mapCfg.地图ID);
		int max = Singleton<GDataManager>.Instance.areaPrestigeSettingData.max;
		int min = Singleton<GDataManager>.Instance.areaPrestigeSettingData.min;
		Slider_PrestigeValue.minValue = min;
		Slider_PrestigeValue.maxValue = max;
		Slider_PrestigeValue.value = areaPrestige;
		txt_PrestigeValue.text = $"{areaPrestige}/{max}";
		int areaPrestigeLv = AreaPrestigeHelper.GetAreaPrestigeLv(mapCfg.地图ID);
		Sprite sprite = handleSpriteList[areaPrestigeLv];
		Img_Handle.sprite = sprite;
	}
}
