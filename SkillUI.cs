using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillUI : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("tip")]
	private Text text_tip;

	[SerializeField]
	[BindField("Out")]
	private Button btn_Out;

	[SerializeField]
	[BindField("UIProgressBar")]
	private UIProgressBar UIProgressBar;

	private void OnEnable()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, SkillLv> dicSkillLvData = Singleton<GDataManager>.Instance.dicSkillLvData;
		long num = 0L;
		long num2 = 0L;
		foreach (KeyValuePair<int, SkillLv> item in dicSkillLvData)
		{
			num += item.Value.exp;
			if (num > playerData.SkillerYueLi)
			{
				_ = item.Value.id;
				text_tip.text = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_17", item.Value.name);
				long num3 = playerData.SkillerYueLi - num2;
				float value = (float)num3 * 1f / (float)item.Value.exp;
				UIProgressBar.Value = value;
				UIProgressBar.Percent.GetComponent<Text>().text = $"{num3}/{item.Value.exp}";
				break;
			}
			if (item.Value.exp == 0)
			{
				_ = item.Value.id;
				text_tip.text = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_17", item.Value.name);
				UIProgressBar.Value = 1f;
				UIProgressBar.Percent.GetComponent<Text>().text = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_18");
				break;
			}
			num2 += item.Value.exp;
		}
	}

	private void Start()
	{
		btn_Out.onClick.AddListener(delegate
		{
			UIManager.Instance.OpenTwoTipWin(null, Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_26"), delegate
			{
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				playerData.IsInSkillerNetwork = 0;
				playerData.skillerNetworkTaslValue = 1;
				playerData.SkillerNetworkZhuiSha = 0;
				playerData.SkillerNetwork.Clear();
				playerData.skillerNetworkTaslValue = 1;
				UIManager.Instance.GetUI<UIMain>().m_npcTalk.CloseUI();
			}, null);
		});
	}

	public void SetUIData(bool isShow)
	{
		base.gameObject.SetActive(isShow);
	}
}
