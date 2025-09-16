using System;
using Manager;
using UnityEngine;
using UnityEngine.UI;

public class BetShopRewardPopWin : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("BgPanel")]
	private Button m_closeBtn;

	[SerializeField]
	[BindField("Connect/DianNum/tip")]
	private Text btn_dianNumTip;

	[SerializeField]
	[BindField("Connect/DianNum/da")]
	private GameObject obj_da;

	[SerializeField]
	[BindField("Connect/DianNum/xiao")]
	private GameObject obj_xiao;

	[SerializeField]
	[BindField("Connect/GetNum/tip")]
	private Text btn_getNumTip;

	[SerializeField]
	[BindField("Connect/GetNum/ying")]
	private GameObject obj_ying;

	[SerializeField]
	[BindField("Connect/GetNum/shu")]
	private GameObject obj_shu;

	[SerializeField]
	[BindField("Connect/GetNum/ping")]
	private GameObject obj_ping;

	[SerializeField]
	[BindField("Connect/tip")]
	private GameObject obj_tip1;

	[SerializeField]
	[BindField("Connect/tip2")]
	private GameObject obj_tip2;

	public GameObject[] saiList1;

	public GameObject[] saiList2;

	public GameObject[] saiList3;

	private TipsShowContect myData;

	public override void HandleEsc()
	{
		UIManager.Instance.ClosePopWin("BetShopRewardPopWin");
		UIManager.Instance.CloseUI<UIBetShop>(destroy: true);
	}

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
		if (myData == null)
		{
			return;
		}
		BetShopRewardData rewardData = (BetShopRewardData)myData.m_myData;
		m_closeBtn.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI<UIBetShop>(destroy: true);
			this.DelayDoSomething(0.03f, delegate
			{
				if (!rewardData.IsOutUI)
				{
					UIManager.Instance.OpenUI<UIBetShop>();
				}
				UIManager.Instance.ClosePopWin("BetShopRewardPopWin");
			});
		});
		saiList1[rewardData.sai_1 - 1].SetActive(value: true);
		saiList2[rewardData.sai_2 - 1].SetActive(value: true);
		saiList3[rewardData.sai_3 - 1].SetActive(value: true);
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey($"betShopTip{100 + rewardData.sai_1}");
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey($"betShopTip{100 + rewardData.sai_2}");
		string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey($"betShopTip{100 + rewardData.sai_3}");
		string textByKey4 = Singleton<LanguageManager>.Instance.GetTextByKey($"betShopTip{100 + rewardData.sai_1 + rewardData.sai_2 + rewardData.sai_3}");
		btn_dianNumTip.text = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip11", textByKey, textByKey2, textByKey3, textByKey4);
		obj_da.SetActive(rewardData.daXiao);
		obj_xiao.SetActive(!rewardData.daXiao);
		btn_getNumTip.text = NumTool.GetGoldShow2(Math.Abs(rewardData.shuYingNum));
		obj_ying.SetActive(rewardData.IsShuYing);
		obj_shu.SetActive(!rewardData.IsShuYing);
		if (rewardData.shuYingNum == 0L)
		{
			obj_ping.SetActive(value: true);
			obj_ying.SetActive(value: false);
			obj_shu.SetActive(value: false);
		}
		obj_tip1.SetActive(rewardData.IsOutUI);
		obj_tip2.SetActive(!rewardData.IsOutUI);
	}
}
