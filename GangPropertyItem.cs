using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GangPropertyItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("txt_name")]
	private Text txt_name;

	[SerializeField]
	[BindField("txt_stationName")]
	private Text txt_stationName;

	[SerializeField]
	[BindField("txt_income")]
	private Text txt_income;

	[SerializeField]
	[BindField("image")]
	private Image img_logo;

	[SerializeField]
	[BindField("txt_state")]
	private Text txt_attackTime;

	[SerializeField]
	[BindField("txt_state/btn_rescue")]
	private Button btn_rescue;

	[SerializeField]
	public List<Sprite> logoSprites;

	private GangPropertyInfo propertyInfo;

	public void RefreshView(GangPropertyInfo propertyInfo)
	{
		this.propertyInfo = propertyInfo;
		SetDetail();
	}

	private void SetDetail()
	{
		GangAttackAgentInfo agent = propertyInfo.GetAttackAgentInfo();
		txt_name.text = propertyInfo.GetName();
		txt_stationName.text = propertyInfo.GetGangCityName();
		txt_income.text = NumTool.GetGoldShow2(propertyInfo.GetIncome());
		txt_attackTime.gameObject.SetActive(agent != null);
		if (agent != null)
		{
			int timeUnitByTime = WorldTime.GetTimeUnitByTime(agent.attackTime - WorldTime.CurrTime, TimeUnit.D);
			if (agent.responded)
			{
				txt_attackTime.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangAttackAgentViewTip_AttackEndime", timeUnitByTime);
			}
			else
			{
				txt_attackTime.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangAttackAgentViewTip_AttackTime", timeUnitByTime);
			}
		}
		btn_rescue.gameObject.SetActive(agent != null && !agent.responded);
		ButtonExtension.Get(btn_rescue).RemoveAllClick().AddClick(delegate
		{
			UIGangAttackAgentView.OpenView(agent, delegate
			{
				btn_rescue.gameObject.SetActive(agent != null && !agent.responded);
			});
		});
		ButtonExtension.Get(base.transform).RemoveAllClick().AddClick(delegate
		{
			if (agent != null)
			{
				UIGangAttackAgentView.OpenView(agent);
			}
		});
		GangPropertyType propertyType = propertyInfo.GetPropertyType();
		if ((int)propertyType < logoSprites.Count)
		{
			img_logo.sprite = logoSprites[(int)propertyType];
		}
	}
}
