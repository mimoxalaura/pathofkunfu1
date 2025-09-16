using System.Collections.Generic;
using GProject.Data;
using Manager;
using UnityEngine;
using UnityEngine.UI;

public class UILiftSkillLv : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Connect/BtnClose")]
	private Button btn_closeBtn;

	[SerializeField]
	[BindField("Connect/PrBg")]
	private GameObject Image_PrBg;

	[SerializeField]
	[BindField("Connect/DzBg")]
	private GameObject Image_DzBg;

	[SerializeField]
	[BindField("Connect/LdBg")]
	private GameObject Image_LdBg;

	[SerializeField]
	[BindField("Connect/DyBg")]
	private GameObject Image_DyBg;

	[SerializeField]
	[BindField("Connect/Tip1")]
	private Text Text_Tip1;

	[SerializeField]
	[BindField("Connect/Tip2")]
	private Text Text_Tip2;

	[SerializeField]
	[BindField("Connect/Tip3")]
	private Text Text_Tip3;

	private TipsShowContect myData;

	public override void OnShow(ViewData viewData = null)
	{
		base.OnShow(viewData);
		if (viewData != null)
		{
			myData = viewData as TipsShowContect;
		}
		InItUIData();
	}

	private void InItUIData()
	{
		btn_closeBtn.onClick.AddListener(OnBtnClose);
		if (myData == null)
		{
			return;
		}
		LiftSkillLvData liftSkillLvData = (LiftSkillLvData)myData.m_myData;
		Dictionary<int, CookLvData> dicCookLvDataAll = Singleton<GDataManager>.Instance.dicCookLvDataAll;
		CookLvData cookLvData = null;
		CookLvData cookLvData2 = null;
		foreach (CookLvData value in dicCookLvDataAll.Values)
		{
			if (value.type == (int)liftSkillLvData.type && liftSkillLvData.nowLv == value.nowLv)
			{
				cookLvData = value;
			}
			if (value.type == (int)liftSkillLvData.type && liftSkillLvData.next == value.nowLv)
			{
				cookLvData2 = value;
			}
		}
		if (cookLvData != null && cookLvData2 != null)
		{
			Text_Tip2.text = cookLvData.name;
			Text_Tip3.text = cookLvData2.name;
		}
		switch (liftSkillLvData.type)
		{
		case ECookType.Cook:
			Image_PrBg.SetActive(value: true);
			Text_Tip1.text = "烹饪等级";
			break;
		case ECookType.Forge:
			Image_DzBg.SetActive(value: true);
			Text_Tip1.text = "锻造等级";
			break;
		case ECookType.LianDan:
			Image_LdBg.SetActive(value: true);
			Text_Tip1.text = "炼丹等级";
			break;
		case ECookType.DiaoYu:
			Image_DyBg.SetActive(value: true);
			Text_Tip1.text = "钓鱼等级";
			break;
		}
	}

	private void OnBtnClose()
	{
		UIManager.Instance.CloseUI<UILiftSkillLv>(destroy: true);
	}
}
