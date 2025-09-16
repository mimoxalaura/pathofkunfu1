using System.Collections.Generic;
using GProject;
using GProject.Data;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class TipShowWinSkill : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("tip1")]
	private Transform tip1;

	[SerializeField]
	[BindField("panel_Base/Item/img_Icon")]
	private Image img_Icon;

	[SerializeField]
	[BindField("panel_Base/txt_Name")]
	private Text txt_Name;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_Skill")]
	private GameObject go_Skill;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_Skill/txt_SkillLabel")]
	private Text txt_SkillLabel;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_Skill/txt_Skill")]
	private Text txt_Skill;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_Type")]
	private GameObject go_Type;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_Type/txt_Type")]
	private Text txt_Type;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_Learn")]
	private GameObject go_Learn;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_Learn/txt_LearnTitle")]
	private Text txt_LearnTitle;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_Learn/txt_Learn")]
	private Text txt_Learn;

	[SerializeField]
	[BindField("panel_Des/txt_Des")]
	private Text txt_Des;

	[SerializeField]
	[BindField("panel_Cost")]
	private GameObject panel_Cost;

	[SerializeField]
	[BindField("panel_Cost/left/txt_CostMp")]
	private Text txt_CostMp;

	[SerializeField]
	[BindField("panel_Cost/left/txt_AddAttr")]
	private Text txt_AddAttr;

	[SerializeField]
	[BindField("panel_Cost/left/txt_CostHp")]
	private Text txt_CostHp;

	[SerializeField]
	[BindField("panel_Cost/left/txt_CostSp")]
	private Text txt_CostSp;

	[SerializeField]
	[BindField("panel_Cost/left/txt_CD")]
	private Text txt_CD;

	[SerializeField]
	[BindField("panel_Cost/right/txt_AddZy")]
	private Text txt_AddZy;

	[SerializeField]
	[BindField("panel_Cost/right/txt_CostSpContinue")]
	private Text txt_CostSpContinue;

	[SerializeField]
	[BindField("panel_Cost/right/txt_WX")]
	private Text txt_WX;

	private float cacheX;

	private float cacheY;

	private TipsShowContect m_myData;

	private void UpdateInfo()
	{
		bool open = WordManager.Singleton.Open;
		TipsSkillData tipsSkillData = m_myData.tipsSkillData;
		txt_CostMp.gameObject.SetActive(value: false);
		txt_AddAttr.gameObject.SetActive(value: false);
		txt_CostHp.gameObject.SetActive(value: false);
		txt_CostSp.gameObject.SetActive(value: false);
		txt_CD.gameObject.SetActive(value: false);
		txt_AddZy.gameObject.SetActive(value: false);
		txt_CostSpContinue.gameObject.SetActive(value: false);
		txt_WX.gameObject.SetActive(value: false);
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Dictionary<string, SkillGrowData> dicSkillGrowData = Singleton<GDataManager>.Instance.dicSkillGrowData;
		switch (tipsSkillData.estType)
		{
		case ESkillTipType.总章:
		{
			BattleWuxueToSkillData battleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData[tipsSkillData.skillId.ToInt()];
			txt_Name.text = battleWuxueToSkillData.name;
			Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleWuxueToSkillData.icon);
			txt_SkillLabel.text = (open ? "Sect:" : "所属门派:");
			txt_Skill.text = (open ? "Jianghu" : battleWuxueToSkillData.tipSect);
			txt_Type.text = (open ? "Common" : battleWuxueToSkillData.tipType);
			txt_Des.text = battleWuxueToSkillData.des;
			break;
		}
		case ESkillTipType.主动:
		{
			BattleSkillData battleSkillData9 = dicBattleSkillData[tipsSkillData.zhaoshiId];
			txt_Name.text = battleSkillData9.SkillName;
			txt_Skill.text = battleSkillData9.WuxueName;
			txt_Type.text = (open ? "Common" : battleSkillData9.tipType);
			Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleSkillData9.Icon);
			txt_Des.text = battleSkillData9.Des.Replace("{0}", open ? "certain" : "一定");
			txt_CD.gameObject.SetActive(value: true);
			txt_CD.text = (open ? $"Cooldown: {battleSkillData9.CD}s" : $"调息时间：{battleSkillData9.CD}秒");
			txt_AddZy.gameObject.SetActive(value: true);
			txt_AddZy.text = string.Empty;
			switch (battleSkillData9.CostType)
			{
			case 1:
				txt_CostMp.gameObject.SetActive(value: true);
				txt_CostMp.text = (open ? $"Cost MP: {battleSkillData9.cost}" : $"消耗真气：{battleSkillData9.cost}");
				break;
			case 2:
			{
				BattleStateData battleStateDataByName7 = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData9.stateName);
				if (battleStateDataByName7 != null)
				{
					txt_CostSp.gameObject.SetActive(value: true);
					txt_CostSp.text = (open ? $"Cost Stamina: {battleStateDataByName7.costTili}" : $"消耗体力：{battleStateDataByName7.costTili}");
				}
				break;
			}
			case 3:
			{
				BattleStateData battleStateDataByName6 = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData9.stateName);
				if (battleStateDataByName6 != null)
				{
					txt_CostHp.gameObject.SetActive(value: true);
					txt_CostHp.text = (open ? $"Cost HP: {battleStateDataByName6.costHPRate}%" : $"消耗气血：{battleStateDataByName6.costHPRate}%");
				}
				break;
			}
			}
			if (BattleARPG.Instance != null && StringTool.IsNoNullOrEmptyOrZero(battleSkillData9.mutexGroup) && StringTool.IsNoNullOrEmptyOrZero(battleSkillData9.mutexPriority))
			{
				string tipsByBattleZsId = Singleton<PlayerDataManager>.Instance.GetTipsByBattleZsId(tipsSkillData.zhaoshiId, battleSkillData9.mutexGroup);
				if (StringTool.IsNoNullOrEmptyOrZero(tipsByBattleZsId))
				{
					txt_Des.text = tipsByBattleZsId.Replace("{0}", open ? "certain" : "一定");
				}
			}
			break;
		}
		case ESkillTipType.被动:
		{
			BattleSkillData battleSkillData = dicBattleSkillData[tipsSkillData.zhaoshiId];
			txt_Name.text = battleSkillData.SkillName;
			txt_Skill.text = battleSkillData.WuxueName;
			txt_Type.text = (open ? "Common" : battleSkillData.tipType);
			go_Learn.SetActive(value: true);
			txt_LearnTitle.text = (open ? "Requirement:" : "开启条件：");
			Dictionary<int, AttributeData> attributeDataDic = Singleton<GDataManager>.Instance.m_attributeDataDic;
			txt_Learn.text = attributeDataDic[battleSkillData.attribute + 1].name;
			txt_Learn.color = ((Singleton<GDataManager>.Instance.playerData.attribute < battleSkillData.attribute) ? Color.red : Color.black);
			txt_Des.text = battleSkillData.Des.Replace("{0}", open ? "certain" : "一定");
			txt_AddAttr.gameObject.SetActive(value: true);
			txt_AddAttr.text = (open ? ("Bonus Attribute: " + dicSkillGrowData[tipsSkillData.zhaoshiId].effect) : ("附加属性：" + dicSkillGrowData[tipsSkillData.zhaoshiId].effect));
			txt_AddZy.gameObject.SetActive(value: true);
			txt_AddZy.text = string.Empty;
			Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleSkillData.Icon);
			break;
		}
		case ESkillTipType.心决:
		{
			BattleXinJueData battleXinJueData = Singleton<GDataManager>.Instance.dicBattleXinJueData[tipsSkillData.zhaoshiId.ToInt()];
			txt_Name.text = battleXinJueData.name;
			txt_Skill.text = dicBattleSkillData[battleXinJueData.skill.ToStringList()[0]].WuxueName;
			txt_Type.text = (open ? "Heart Art" : ESkillTipType.心决.ToString());
			Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleXinJueData.Icon);
			txt_Des.text = battleXinJueData.des;
			break;
		}
		case ESkillTipType.轻击:
			if (dicBattleSkillData.ContainsKey(tipsSkillData.zhaoshiId))
			{
				BattleSkillData battleSkillData3 = dicBattleSkillData[tipsSkillData.zhaoshiId];
				txt_Name.text = battleSkillData3.SkillName;
				txt_Skill.text = battleSkillData3.WuxueName;
				txt_Type.text = (open ? "Common" : battleSkillData3.tipType);
				Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleSkillData3.Icon);
				txt_Des.text = battleSkillData3.Des.Replace("{0}", open ? "certain" : "一定");
				BattleStateData battleStateDataByName = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData3.stateName);
				if (battleStateDataByName != null && battleStateDataByName.costTili > 0)
				{
					txt_CostSp.gameObject.SetActive(value: true);
					txt_CostSp.text = (open ? $"Cost Stamina: {battleStateDataByName.costTili}" : $"消耗体力：{battleStateDataByName.costTili}");
				}
			}
			else
			{
				BattleQingjiSkillData battleQingjiSkillData = Singleton<GDataManager>.Instance.dicBattleQingjiData[tipsSkillData.zhaoshiId.ToInt()];
				txt_Name.text = battleQingjiSkillData.name;
				Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleQingjiSkillData.icon);
				txt_Des.text = battleQingjiSkillData.des;
				BattleSkillData battleSkillData4 = dicBattleSkillData[battleQingjiSkillData.GetAllZhaoshi()[0]];
				txt_Skill.text = battleSkillData4.WuxueName;
				txt_Type.text = (open ? "Common" : battleSkillData4.tipType);
			}
			break;
		case ESkillTipType.重击:
		{
			bool flag = false;
			if (dicBattleSkillData.ContainsKey(tipsSkillData.zhaoshiId))
			{
				BattleSkillData battleSkillData6 = dicBattleSkillData[tipsSkillData.zhaoshiId];
				flag = battleSkillData6.weapon == 14;
				txt_Name.text = battleSkillData6.SkillName;
				txt_Skill.text = battleSkillData6.WuxueName;
				txt_Type.text = (open ? "Common" : battleSkillData6.tipType);
				Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleSkillData6.Icon);
				txt_Des.text = battleSkillData6.Des.Replace("{0}", open ? "certain" : "一定");
				BattleStateData battleStateDataByName3 = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData6.stateName);
				if (battleStateDataByName3 != null)
				{
					txt_CostSp.gameObject.SetActive(value: true);
					txt_CostSp.text = (open ? $"Cost Stamina: {battleStateDataByName3.costTili}" : $"消耗体力：{battleStateDataByName3.costTili}");
				}
				txt_CD.gameObject.SetActive(value: true);
				txt_CD.text = (open ? $"Cooldown: {battleSkillData6.CD}s" : $"调息时间：{battleSkillData6.CD}秒");
			}
			else
			{
				BattleZhongjiSkillData battleZhongjiSkillData = Singleton<GDataManager>.Instance.dicBattleZhongjiData[tipsSkillData.zhaoshiId.ToInt()];
				flag = battleZhongjiSkillData.type == 14;
				txt_Name.text = battleZhongjiSkillData.name;
				txt_Skill.text = (open ? "Martial" : ((CommonWuXueType)(battleZhongjiSkillData.type - 1)/*cast due to .constrained prefix*/).ToString());
				txt_Des.text = battleZhongjiSkillData.des;
				if (open)
				{
					txt_Type.text = "Common";
				}
				Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleZhongjiSkillData.icon);
				BattleSkillData battleSkillData7 = dicBattleSkillData[battleZhongjiSkillData.GetAllZhaoshi()[0]];
				BattleStateData battleStateDataByName4 = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData7.stateName);
				if (battleStateDataByName4 != null)
				{
					txt_CostSp.gameObject.SetActive(value: true);
					txt_CostSp.text = (open ? $"Cost Stamina: {battleStateDataByName4.costTili}" : $"消耗体力：{battleStateDataByName4.costTili}");
				}
				txt_CD.gameObject.SetActive(value: true);
				txt_CD.text = (open ? $"Cooldown: {battleSkillData7.CD}s" : $"调息时间：{battleSkillData7.CD}秒");
			}
			if (flag)
			{
				txt_CostSpContinue.text = string.Empty;
				txt_CD.text = string.Empty;
				txt_CostSp.text = string.Empty;
			}
			break;
		}
		case ESkillTipType.格挡:
		{
			BattleSkillData battleSkillData2 = dicBattleSkillData[tipsSkillData.zhaoshiId];
			txt_Name.text = battleSkillData2.SkillName;
			txt_Skill.text = battleSkillData2.WuxueName;
			txt_Type.text = (open ? "Common" : battleSkillData2.tipType);
			Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleSkillData2.Icon);
			BattleConfigData battleConfigDataByName = Singleton<GDataManager>.Instance.GetBattleConfigDataByName();
			txt_CostSp.text = (open ? $"Cost Stamina: {battleConfigDataByName.loseEPPerSecondOnGedang}/sec" : $"消耗体力：{battleConfigDataByName.loseEPPerSecondOnGedang}/秒");
			txt_CostSp.gameObject.SetActive(value: true);
			txt_Des.text = battleSkillData2.Des.Replace("{0}", open ? "certain" : "一定");
			break;
		}
		case ESkillTipType.闪避:
		{
			BattleSkillData battleSkillData8 = dicBattleSkillData[tipsSkillData.zhaoshiId];
			txt_Name.text = battleSkillData8.SkillName;
			txt_Skill.text = battleSkillData8.WuxueName;
			txt_Type.text = battleSkillData8.tipType;
			Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleSkillData8.Icon);
			txt_Des.text = battleSkillData8.Des.Replace("{0}", open ? "certain" : "一定");
			BattleStateData battleStateDataByName5 = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData8.stateName);
			txt_CostSp.gameObject.SetActive(value: true);
			if (battleStateDataByName5 != null)
			{
				txt_CostSp.text = (open ? $"Cost Stamina: {battleStateDataByName5.costTili}" : $"消耗体力：{battleStateDataByName5.costTili}");
			}
			else
			{
				BattleConfigData battleConfigDataByName2 = Singleton<GDataManager>.Instance.GetBattleConfigDataByName();
				txt_CostSp.text = (open ? $"Cost Stamina: {battleConfigDataByName2.loseEPPerAttackOnHouyue}" : $"消耗体力：{battleConfigDataByName2.loseEPPerAttackOnHouyue}");
			}
			txt_CD.gameObject.SetActive(value: true);
			txt_CD.text = (open ? $"Cooldown: {battleSkillData8.CD}s" : $"调息时间：{battleSkillData8.CD}秒");
			break;
		}
		case ESkillTipType.纵跃:
		{
			BattleSkillData battleSkillData10 = dicBattleSkillData[tipsSkillData.zhaoshiId];
			txt_Name.text = battleSkillData10.SkillName;
			txt_Skill.text = battleSkillData10.WuxueName;
			txt_Type.text = (open ? "Common" : battleSkillData10.tipType);
			Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleSkillData10.Icon);
			txt_Des.text = battleSkillData10.Des.Replace("{0}", open ? "certain" : "一定");
			break;
		}
		case ESkillTipType.通式:
		{
			BattleSkillData battleSkillData5 = dicBattleSkillData[tipsSkillData.zhaoshiId];
			txt_Name.text = battleSkillData5.SkillName;
			txt_Skill.text = battleSkillData5.WuxueName;
			txt_Type.text = (open ? "Common" : battleSkillData5.tipType);
			Singleton<GDataManager>.Instance.LoadIcon(img_Icon, battleSkillData5.Icon);
			txt_Des.text = battleSkillData5.Des.Replace("{0}", open ? "certain" : "一定");
			BattleStateData battleStateDataByName2 = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData5.stateName);
			if (battleStateDataByName2 != null)
			{
				txt_CostSp.gameObject.SetActive(value: true);
				txt_CostSp.text = (open ? $"Cost Stamina: {battleStateDataByName2.costTili}" : $"消耗体力：{battleStateDataByName2.costTili}");
			}
			txt_CD.gameObject.SetActive(value: true);
			txt_CD.text = (open ? $"Cooldown: {battleSkillData5.CD}s" : $"调息时间：{battleSkillData5.CD}秒");
			break;
		}
		case ESkillTipType.河图:
		{
			MiJuanData miJuanData2 = Singleton<GDataManager>.Instance.m_miJuanDataDic[tipsSkillData.skillId.ToInt()];
			txt_Name.text = miJuanData2.name;
			go_Skill.SetActive(value: false);
			go_Type.SetActive(value: false);
			go_Learn.SetActive(value: true);
			txt_LearnTitle.text = (open ? "Belongs to:" : "所属：");
			MiJuanNewData miJuanNewData2 = Singleton<GDataManager>.Instance.m_miJuanDataNewDic[miJuanData2.type.ToInt()];
			txt_Learn.text = miJuanNewData2.name;
			Singleton<GDataManager>.Instance.LoadIcon(img_Icon, "Sorcery/hetuluoshu/" + miJuanData2.icon);
			txt_Des.text = miJuanData2.textEffect.Replace("{0}", open ? "certain" : "一定");
			break;
		}
		case ESkillTipType.洛书:
		{
			MiJuanData miJuanData = Singleton<GDataManager>.Instance.m_miJuanDataDic[tipsSkillData.skillId.ToInt()];
			txt_Name.text = miJuanData.name;
			go_Skill.SetActive(value: false);
			go_Type.SetActive(value: false);
			go_Learn.SetActive(value: false);
			txt_LearnTitle.text = (open ? "Requirement:" : "开启条件：");
			Singleton<GDataManager>.Instance.LoadIcon(img_Icon, miJuanData.icon);
			txt_Des.text = miJuanData.textEffect.Replace("{0}", open ? "certain" : "一定");
			MiJuanNewData miJuanNewData = Singleton<GDataManager>.Instance.m_miJuanDataNewDic[miJuanData.type.ToInt()];
			txt_WX.gameObject.SetActive(value: true);
			txt_WX.text = (open ? $"Wisdom Cost: {miJuanNewData.wxz}" : $"悟性值占用：{miJuanNewData.wxz}");
			break;
		}
		}
	}

	public void SetUiData(TipsShowContect data)
	{
		if (data == null)
		{
			Debug.LogError("请不要传空数据过来");
			return;
		}
		if (data.m_triger == null)
		{
			Debug.LogError("显示的目标没过传过来");
			return;
		}
		if (data.tipsSkillData == null)
		{
			Debug.LogError("没有武学数据");
			return;
		}
		m_myData = data;
		UpdateInfo();
		float num = (float)Screen.width / 1920f;
		float num2 = (float)Screen.height / 1080f;
		float num3 = 600f * num;
		cacheX = (cacheY = 0f);
		if ((float)Screen.width - Input.mousePosition.x < num3 + 100f * num)
		{
			cacheX = m_myData.m_triger.position.x - (m_myData.m_triger.GetComponent<RectTransform>().sizeDelta.x / 2f - 30f) * num;
			cacheX -= (int)num3;
		}
		else
		{
			cacheX = m_myData.m_triger.position.x + (m_myData.m_triger.GetComponent<RectTransform>().sizeDelta.x / 2f - 10f) * num;
		}
		RectTransform component = tip1.GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(component);
		float num4 = component.sizeDelta.y * num2;
		if (m_myData.m_triger.position.y > num4)
		{
			cacheY = m_myData.m_triger.position.y;
		}
		else
		{
			cacheY = num4;
		}
		base.transform.position = new Vector3(cacheX, cacheY, base.transform.position.z);
		if (m_myData.m_source == ETipsOpenSource.MyBag)
		{
			if ((NPCData)data.m_myData != null)
			{
				return;
			}
			string itemGuid = ((data.m_itemStyle == 1) ? m_myData.m_myEquipData.guid : m_myData.m_myItemData._guid);
			Singleton<PlayerDataManager>.Instance.RemoveItemRed(itemGuid);
			EventSystem.Fire(EventName.UpdateItemNewTag);
		}
		GamePlaySingleton<RedPointManager>.Instance.RemoveRedPointWuXue((ERedPointID)data.m_rpId, data.m_zsId);
	}

	private string GetAddZaoyi(string addPoint)
	{
		List<int> list = addPoint.ToStringList(';')[0].ToIntList('+');
		return ((WeaponTypeSmall)list[0]/*cast due to .constrained prefix*/).ToString() + "+" + list[1];
	}
}
