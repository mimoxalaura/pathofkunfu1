using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UISkillByBuy : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Connect/ButtonNo")]
	private Button btn_closeBtn;

	[SerializeField]
	[BindField("Connect/ButtonYes")]
	private Button btn_ButtonYes;

	[SerializeField]
	[BindField("Connect/ButtonCha")]
	private Button btn_ButtonCha;

	[SerializeField]
	[BindField("Connect/Input/InputField")]
	private InputField InputName;

	[SerializeField]
	[BindField("Connect/tip1")]
	private Text text_jiage;

	private long npcId;

	private int buyValue;

	private NPCData skillNpc;

	public void SetNpcId(NPCData npc)
	{
		skillNpc = npc;
	}

	private void Start()
	{
		btn_ButtonCha.onClick.AddListener(delegate
		{
			if (StringTool.IsNoNullOrEmptyOrZero(InputName.text))
			{
				bool flag = false;
				foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values)
				{
					if (value.name == InputName.text)
					{
						if (value.IsAlive())
						{
							Dictionary<int, SkillValue> dicSkillValueData = Singleton<GDataManager>.Instance.dicSkillValueData;
							if (dicSkillValueData.ContainsKey(value.attribute))
							{
								buyValue = dicSkillValueData[value.attribute].value;
							}
							text_jiage.text = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_2", NumTool.GetGoldShow2(buyValue));
							npcId = value.id;
							flag = true;
						}
						else
						{
							Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_6");
							npcId = 0L;
							buyValue = 0;
						}
						break;
					}
				}
				if (!flag)
				{
					Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_5");
					npcId = 0L;
					buyValue = 0;
				}
			}
			else
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_4");
				npcId = 0L;
				buyValue = 0;
			}
		});
		btn_ButtonYes.onClick.AddListener(delegate
		{
			if (npcId != 0L && buyValue != 0)
			{
				if (Singleton<PlayerDataManager>.Instance.GetPlayerCurrency(CurrencyStyle.CurrencyStyle_Sliver) >= buyValue)
				{
					PlayerData player = Singleton<GDataManager>.Instance.playerData;
					bool flag = false;
					foreach (long value2 in player.SkillerNetwork.Values)
					{
						if (value2 == npcId)
						{
							flag = true;
						}
					}
					if (flag)
					{
						Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_21");
					}
					else
					{
						UIManager.Instance.OpenTwoTipWin(null, Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_22", NumTool.GetGoldShow2(buyValue)), delegate
						{
							player.buySkillData[npcId] = player.gameTime;
							player.buySkillDays = Random.Range(1, 4);
							player.buySkillNpc = skillNpc;
							Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, -buyValue);
							Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_3");
							CloseUI();
						}, null);
					}
				}
				else
				{
					Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_10");
				}
			}
			else if (StringTool.IsNoNullOrEmptyOrZero(InputName.text))
			{
				bool isFind = false;
				PlayerData player2 = Singleton<GDataManager>.Instance.playerData;
				foreach (NPCData npcData in player2.m_nPCDataDic.Values)
				{
					if (npcData.name == InputName.text)
					{
						if (npcData.IsAlive())
						{
							Dictionary<int, SkillValue> dicSkillValueData = Singleton<GDataManager>.Instance.dicSkillValueData;
							if (dicSkillValueData.ContainsKey(npcData.attribute))
							{
								buyValue = dicSkillValueData[npcData.attribute].value;
							}
							if (Singleton<PlayerDataManager>.Instance.GetPlayerCurrency(CurrencyStyle.CurrencyStyle_Sliver) >= buyValue)
							{
								bool flag2 = false;
								foreach (long value3 in player2.SkillerNetwork.Values)
								{
									if (value3 == npcData.id)
									{
										flag2 = true;
										isFind = true;
									}
								}
								if (flag2)
								{
									Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_21");
								}
								else
								{
									UIManager.Instance.OpenTwoTipWin(null, Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_22", NumTool.GetGoldShow2(buyValue)), delegate
									{
										npcId = npcData.id;
										player2.buySkillData[npcId] = player2.gameTime;
										player2.buySkillDays = Random.Range(1, 4);
										player2.buySkillNpc = skillNpc;
										player2.buySkillMoney = buyValue;
										Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, -buyValue);
										Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_3");
										CloseUI();
										isFind = true;
									}, null);
								}
							}
							else
							{
								Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_10");
							}
						}
						else
						{
							Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_6");
							npcId = 0L;
							buyValue = 0;
						}
						break;
					}
				}
				if (!isFind)
				{
					Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_5");
					npcId = 0L;
					buyValue = 0;
				}
			}
			else
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_4");
				npcId = 0L;
				buyValue = 0;
			}
		});
		btn_closeBtn.onClick.AddListener(delegate
		{
			CloseUI();
		});
	}

	private void CloseUI()
	{
		UIManager.Instance.CloseUI<UISkillByBuy>(destroy: true);
	}
}
