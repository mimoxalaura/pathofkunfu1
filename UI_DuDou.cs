using System;
using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using UI.UIBattleReady;
using UnityEngine;
using UnityEngine.UI;

public class UI_DuDou : MonoBehaviour
{
	private int? TeamID = 7;

	public GameObject ui_guochang;

	public Text BuyText;

	public Image TimeImage;

	public GameObject BuffTipsObj;

	public Text BuffTipsText;

	public Text BuyTipsText;

	private float TimeCnt;

	private bool timeCtrl;

	public List<Image> SelectImageList;

	public List<Image> NoSelectImageList;

	public List<Image> LockImageList;

	public GameObject WinUI;

	public GameObject LoseUI;

	public GameObject WinLoseText;

	public GameObject StartText;

	public GameObject ResultObj;

	private int Level { get; set; }

	private void Start()
	{
		UpdateBuff();
		TimeCnt = 0f;
	}

	public void Hide()
	{
		if (UIExtraManager.Singleton.IsBadou)
		{
			UIExtraManager.Singleton.Income = (int)((float)UIExtraManager.Singleton.Income / 2f);
			UIExtraManager.Singleton.TotalIncome = UIExtraManager.Singleton.Income;
			ResultObj.SetActive(value: true);
		}
		else
		{
			UIManager.Instance.CloseUI<UI_DuDou>();
		}
	}

	private void OnEnable()
	{
		ui_guochang.SetActive(value: false);
		ResultObj.SetActive(value: false);
		WinUI.SetActive(value: false);
		LoseUI.SetActive(value: false);
		WinLoseText.SetActive(value: false);
		StartText.SetActive(value: true);
		UpdateBuff();
		timeCtrl = false;
		TimeCnt = 0f;
		UIExtraManager.Singleton.IsBadou = false;
		if (UIExtraManager.Singleton.DudouEnd != 0)
		{
			if (UIExtraManager.Singleton.DudouEnd == 1)
			{
				ResultObj.SetActive(value: true);
				WinUI.SetActive(value: true);
				LoseUI.SetActive(value: false);
				WinLoseText.SetActive(value: true);
				StartText.SetActive(value: false);
			}
			else if (UIExtraManager.Singleton.DudouEnd == 2)
			{
				ResultObj.SetActive(value: true);
				WinUI.SetActive(value: false);
				LoseUI.SetActive(value: true);
				WinLoseText.SetActive(value: true);
				StartText.SetActive(value: false);
			}
		}
	}

	private void Update()
	{
		if (UIExtraManager.Singleton.DudouLevel == 1 || UIExtraManager.Singleton.DudouEnd != 0)
		{
			TimeImage.fillAmount = 0f;
			return;
		}
		TimeCnt += Time.deltaTime;
		TimeImage.fillAmount = TimeCnt / 5f;
		UIExtraManager.Singleton.IsBadou = true;
		if (TimeCnt > 5f && !timeCtrl)
		{
			timeCtrl = true;
			ui_guochang.SetActive(value: true);
		}
	}

	public int GetRandomDudouNumber(int round)
	{
		System.Random random = new System.Random(Guid.NewGuid().GetHashCode());
		return round switch
		{
			1 => random.Next(600, 603), 
			2 => random.Next(603, 606), 
			3 => random.Next(606, 609), 
			_ => 600, 
		};
	}

	public int CalcBuffMoney()
	{
		int num = 0;
		for (int i = 0; i < UIExtraManager.Singleton.DudouBuffState.Count; i++)
		{
			if (UIExtraManager.Singleton.DudouBuffState[i] == 1 || UIExtraManager.Singleton.DudouBuffState[i] == -1)
			{
				int num2 = 0;
				switch (i)
				{
				case 0:
					num2 = Data_DuDou.Singleton.GetBuff0_Price(1);
					break;
				case 1:
					num2 = Data_DuDou.Singleton.GetBuff1_Price(1);
					break;
				case 2:
					num2 = Data_DuDou.Singleton.GetBuff2_Price(1);
					break;
				case 3:
					num2 = Data_DuDou.Singleton.GetBuff3_Price(1);
					break;
				case 4:
					num2 = Data_DuDou.Singleton.GetBuff4_Price(1);
					break;
				default:
					Debug.LogError($"无效的Buff索引: {i}");
					break;
				}
				num += num2;
			}
		}
		return num;
	}

	public void EnterBattle()
	{
		if (UIExtraManager.Singleton.BuyMoney < 500)
		{
			UIManager.Instance.ShowTipOnlyOne2("最低下注500元");
			return;
		}
		if (UIExtraManager.Singleton.BuyMoney > 3000)
		{
			UIManager.Instance.ShowTipOnlyOne2("最高下注3000元");
			return;
		}
		UIExtraManager.Singleton.IsDudou = true;
		LockAllSelectedStates();
		TeamID = GetRandomDudouNumber(UIExtraManager.Singleton.DudouLevel);
		UpdateBuff();
		int? teamID = TeamID;
		Debug.Log("进入赌斗战斗组:" + teamID + "，第几关：" + UIExtraManager.Singleton.DudouLevel);
		MonsterTeamData MonsterTeam = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(TeamID ?? 8);
		(MonsterTeam == null).IfTrue((Action<bool>)delegate
		{
			MonsterTeam = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(1);
		});
		GoToBattleGeDou(MonsterTeam, null, jqNpc: true, TeamID ?? 1);
		UIManager.Instance.CloseUI<UI_DuDou>();
	}

	public void GoToBattleGeDou(MonsterTeamData monsterTeam, Action<bool> callback, bool jqNpc, int battleId = 0, int sceneId = 0, List<NPCData> npcList = null)
	{
		Singleton<GDataManager>.Instance.playerData.teamCount = 0;
		(List<BattleData>, List<NPCData>) listBattleDatas = BattleDataHelper.GenBattleDataListByMonsterTeam(monsterTeam, jqNpc, battleId);
		List<NPCData> item = listBattleDatas.Item2;
		if (npcList != null)
		{
			foreach (NPCData npc in npcList)
			{
				Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(npc, isZhanDou: true);
				item.Add(npc);
			}
		}
		BattleReadyViewData data = new BattleReadyViewData
		{
			YinCanXzBtn = true,
			MBattleMonsterNpcData = item,
			CallBackAction = delegate
			{
				listBattleDatas = BattleDataHelper.GenBattleDataListByMonsterTeam(monsterTeam, jqNpc, battleId, npcList);
				if (listBattleDatas.Item1.Count > 0)
				{
					listBattleDatas.Item1[0].suijiReward = monsterTeam.随机掉落;
				}
				UIMain uI2 = UIManager.Instance.GetUI<UIMain>();
				_ = listBattleDatas.Item1[0];
				uI2.GoToBattleGeDouByWai(listBattleDatas.Item1, callback, jqNpc, battleId, sceneId);
			}
		};
		UIManager.Instance.OpenUI<UIBattleReady>(data);
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(monsterTeam.助战))
		{
			monsterTeam.助战 = monsterTeam.助战.Trim();
			if (!monsterTeam.助战.Equals("0"))
			{
				string[] array = monsterTeam.助战.ToStringArray(';');
				if (array.Length != 0)
				{
					list.AddRange(array);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		for (int num = 0; num < list.Count; num++)
		{
			list[num] = list[num].Trim();
			list[num] = list[num].Replace("\n", "");
			list[num] = list[num].Replace("\\n", "");
		}
		UIBattleReady uI = UIManager.Instance.GetUI<UIBattleReady>();
		for (int num2 = item.Count; num2 > 0; num2--)
		{
			if (list.Contains(item[num2 - 1].battleId.ToString()) && uI != null)
			{
				uI.m_battleMonsterNpcData.Remove(item[num2 - 1]);
			}
		}
	}

	public string GetLevel()
	{
		return UIExtraManager.Singleton.DudouLevel.ToString();
	}

	public string GetPower()
	{
		return Data_DuDou.Singleton.GetPower(UIExtraManager.Singleton.DudouLevel).ToString();
	}

	public string GetBuyMoney()
	{
		return TransMoney(UIExtraManager.Singleton.BuyMoney);
	}

	public string TransMoney(int money)
	{
		if (money < 1000)
		{
			return money + "文";
		}
		int num = money / 1000;
		int num2 = money % 1000;
		if (num2 != 0)
		{
			return $"{num}两{num2}文";
		}
		return $"{num}两";
	}

	public string GetPreIncome()
	{
		return TransMoney((int)((float)UIExtraManager.Singleton.BuyMoney * Data_DuDou.Singleton.GetPower(UIExtraManager.Singleton.DudouLevel) + (float)UIExtraManager.Singleton.BuyBuff));
	}

	public string GetIncome()
	{
		return TransMoney(UIExtraManager.Singleton.Income);
	}

	public string GetTotalIncome()
	{
		return UIExtraManager.Singleton.TotalIncome.ToString();
	}

	public string GetBuyBuff()
	{
		return UIExtraManager.Singleton.BuyBuff.ToString();
	}

	public void SelectImage(int index)
	{
		if (index >= 0 && index < UIExtraManager.Singleton.DudouBuffState.Count && UIExtraManager.Singleton.DudouBuffState[index] != -1)
		{
			UIExtraManager.Singleton.DudouBuffState[index] = 1;
			SelectImageList[index].gameObject.SetActive(value: true);
			NoSelectImageList[index].gameObject.SetActive(value: false);
			LockImageList[index].gameObject.SetActive(value: false);
			UIExtraManager.Singleton.BuyBuff = CalcBuffMoney();
		}
	}

	public void CancleSelectImage(int index)
	{
		if (index >= 0 && index < UIExtraManager.Singleton.DudouBuffState.Count && UIExtraManager.Singleton.DudouBuffState[index] != -1)
		{
			UIExtraManager.Singleton.DudouBuffState[index] = 0;
			SelectImageList[index].gameObject.SetActive(value: false);
			NoSelectImageList[index].gameObject.SetActive(value: true);
			LockImageList[index].gameObject.SetActive(value: false);
			UIExtraManager.Singleton.BuyBuff = CalcBuffMoney();
		}
	}

	public void LockImage()
	{
		for (int i = 0; i < UIExtraManager.Singleton.DudouBuffState.Count; i++)
		{
			if (UIExtraManager.Singleton.DudouBuffState[i] == 1)
			{
				UIExtraManager.Singleton.DudouBuffState[i] = -1;
				LockImageList[i].gameObject.SetActive(value: true);
				SelectImageList[i].gameObject.SetActive(value: false);
				NoSelectImageList[i].gameObject.SetActive(value: false);
			}
		}
	}

	public void LockAllSelectedStates()
	{
		for (int i = 0; i < UIExtraManager.Singleton.DudouBuffState.Count; i++)
		{
			if (UIExtraManager.Singleton.DudouBuffState[i] == 1)
			{
				UIExtraManager.Singleton.DudouBuffState[i] = -1;
			}
		}
	}

	public void UpdateBuff()
	{
		UIExtraManager.Singleton.BuyBuff = CalcBuffMoney();
		for (int i = 0; i < UIExtraManager.Singleton.DudouBuffState.Count; i++)
		{
			if (i >= 0 && i < SelectImageList.Count)
			{
				switch (UIExtraManager.Singleton.DudouBuffState[i])
				{
				case 1:
					SelectImageList[i].gameObject.SetActive(value: true);
					NoSelectImageList[i].gameObject.SetActive(value: false);
					LockImageList[i].gameObject.SetActive(value: false);
					break;
				case -1:
					LockImageList[i].gameObject.SetActive(value: true);
					SelectImageList[i].gameObject.SetActive(value: false);
					NoSelectImageList[i].gameObject.SetActive(value: false);
					break;
				default:
					NoSelectImageList[i].gameObject.SetActive(value: true);
					SelectImageList[i].gameObject.SetActive(value: false);
					LockImageList[i].gameObject.SetActive(value: false);
					break;
				}
			}
		}
	}

	public void Buy()
	{
		UISelectNum.OpenView(new UISelectNum.SelectNumInfo
		{
			action_callback = delegate(int num)
			{
				LogTool.lsm_log((object)"赌斗下注", (object)num);
				GetBuyMoney();
				UIExtraManager.Singleton.BuyMoney = num;
			},
			pressStepNum = 10,
			maxNum = (int)Singleton<GDataManager>.Instance.playerData.sliver,
			minNum = 0,
			titleStr = WordManager.Singleton.GetWord(9),
			nameStr = WordManager.Singleton.GetWord(10),
			comfirmStr = WordManager.Singleton.GetWord(11),
			defaultNum = 1
		});
	}

	public void PointEnter(int index)
	{
	}

	public void PointExit(int index)
	{
	}

	public void HideResultPanel()
	{
		ResultObj.SetActive(value: false);
		base.gameObject.SetActive(value: false);
		UIExtraManager.Singleton.DudouLevel = 1;
		UIExtraManager.Singleton.Income = 0;
		UIExtraManager.Singleton.TotalIncome = 0;
		UIExtraManager.Singleton.BuyBuff = 0;
		UIExtraManager.Singleton.BuyMoney = 0;
		UIExtraManager.Singleton.DudouEnd = 0;
		UIExtraManager.Singleton.IsDudou = false;
		UIExtraManager.Singleton.DudouBuffState = Enumerable.Repeat(0, 5).ToList();
	}
}
