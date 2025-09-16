using System;
using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using DG.Tweening;
using Gamepad;
using Gamepad.GamepadEventSystem;
using GProject;
using UnityEngine;
using UnityEngine.UI;

public class BattleResult : MonoBehaviour
{
	public static BattleResult Instance;

	[SerializeField]
	private GameObject[] objChild;

	[SerializeField]
	private Transform tansPanel;

	[SerializeField]
	private Button btnPanel;

	[SerializeField]
	private Transform transAward;

	[SerializeField]
	private Transform transAwardNew;

	[SerializeField]
	private Text textGold;

	[SerializeField]
	private Text textXiuWei;

	[SerializeField]
	private Text textBattleTime;

	[SerializeField]
	private Text textBattleName;

	[SerializeField]
	private Text textGetZaoYi;

	private Button btnFailPanel;

	public bool DD;

	private bool win;

	private Action<bool> callbackOnBattleEnd;

	private bool isOnClose;

	private void Awake()
	{
		Instance = this;
		if (btnPanel != null)
		{
			btnPanel.onClick.RemoveAllListeners();
		}
		if ((bool)base.transform.Find("TurnText/BattleResultDead/ButtonSave"))
		{
			btnFailPanel = base.transform.Find("TurnText/BattleResultDead/ButtonSave").GetComponent<Button>();
		}
		DD = false;
	}

	private void OnDestroy()
	{
		Instance = null;
	}

	private void Start()
	{
	}

	public void ShowResult(bool isWin)
	{
		win = isWin;
		MonoSingleton<GameInputManager>.Instance.isShowBattleResult = true;
		if (Battle.Instance != null)
		{
			callbackOnBattleEnd = Battle.Instance.callbackOnBattleEnd;
			Battle.Instance.callbackOnBattleEnd = null;
		}
		if (BattleARPG.Instance != null)
		{
			callbackOnBattleEnd = BattleARPG.Instance.callbackOnBattleEnd;
			BattleARPG.Instance.callbackOnBattleEnd = null;
		}
		tansPanel.gameObject.SetActive(value: true);
		tansPanel.localScale = Vector3.zero;
		objChild[3].SetActive(value: false);
		objChild[4].SetActive(value: false);
		objChild[2].SetActive(value: false);
		objChild[5].SetActive(value: false);
		objChild[6].SetActive(value: false);
		objChild[7].SetActive(value: false);
		objChild[0].SetActive(value: true);
		if (isWin)
		{
			objChild[2].SetActive(value: true);
			objChild[4].SetActive(value: true);
			if (BattleARPG.Instance != null && BattleARPG.Instance._hero != null && BattleARPG.Instance._hero.battleDataBehaviour.battleData != null)
			{
				HandleReward();
			}
			DuDouWin();
		}
		else
		{
			DuDouLose();
			if (GameManager.Instance != null && BattleARPG.Instance != null && BattleARPG.Instance._hero != null)
			{
				if (BattleARPG.Instance._hero.battleDataBehaviour.battleData != null)
				{
					if (BattleARPG.Instance._hero.battleDataBehaviour.battleData.failureState == 1)
					{
						objChild[6].SetActive(value: true);
						Button button = objChild[6].transform.Find("ButtonSave")?.GetComponent<Button>();
						if ((bool)button)
						{
							button.onClick.RemoveAllListeners();
							button.onClick.AddListener(OnClose);
						}
					}
					else
					{
						objChild[7].SetActive(value: true);
					}
				}
			}
			else
			{
				objChild[4].SetActive(value: true);
				objChild[5].SetActive(value: true);
				textGold.text = string.Empty;
				textXiuWei.text = string.Empty;
				textGetZaoYi.text = string.Empty;
				transAwardNew.SimplePool(0, null);
				if (BattleARPG.Instance != null)
				{
					float num = Time.time - BattleARPG.Instance.timeStartGame;
					int num2 = (int)num;
					int num3 = (int)((num - (float)num2) * 1000f);
					textBattleTime.text = $"{num2 / 3600:D2}:{num2 / 60 % 60:D2}:{num2 % 60:D2}:{num3:D3}";
					textBattleName.text = BattleARPG.Instance.battleName;
				}
			}
		}
		tansPanel.DOScale(1f, 1f).OnComplete(delegate
		{
			if (btnPanel != null)
			{
				btnPanel.onClick.AddListener(OnClose);
				btnPanel.enabled = true;
			}
			objChild[3].SetActive(value: true);
			Cursor.visible = true;
		});
		if (btnFailPanel != null)
		{
			btnFailPanel.onClick.RemoveAllListeners();
			btnFailPanel.onClick.AddListener(OnClose);
		}
	}

	public void OnClose()
	{
		if (isOnClose)
		{
			return;
		}
		isOnClose = true;
		if (DD)
		{
			UIManager.Instance.OpenUI<UI_DuDou>();
		}
		MonoSingleton<GameInputManager>.Instance.isShowBattleResult = false;
		if (callbackOnBattleEnd != null)
		{
			if (!win && GameManager.Instance != null && BattleARPG.Instance != null && BattleARPG.Instance._hero != null && BattleARPG.Instance._hero.battleDataBehaviour.battleData != null && BattleARPG.Instance._hero.battleDataBehaviour.battleData.failureState == 1)
			{
				callbackOnBattleEnd = null;
				Singleton<GDataManager>.Instance.ExitGame();
			}
			else
			{
				base.transform.parent.gameObject.SetActive(value: false);
				callbackOnBattleEnd?.Invoke(win);
				callbackOnBattleEnd = null;
			}
		}
		else
		{
			tansPanel.DOScale(0f, 0.5f);
			this.DelayLoadScene(1f, (BattleARPG.Instance != null) ? "BattleARPG" : "Battle", delegate
			{
			});
		}
	}

	private void HandleReward()
	{
		BattleData battleData = BattleARPG.Instance._hero.battleDataBehaviour.battleData;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		float num4 = 0f;
		switch (Singleton<GDataManager>.Instance.playerData.m_allBattle.Count)
		{
		case 1:
			num4 = 0.2f;
			break;
		case 2:
			num4 = 0.4f;
			break;
		case 3:
			num4 = 0.6f;
			break;
		case 4:
			num4 = 0.8f;
			break;
		}
		foreach (MyItemData reward in battleData.rewardList)
		{
			if (reward.itemId == 1002)
			{
				num += reward.count;
			}
			else if (reward.itemId == 1001)
			{
				int count = reward.count;
				count += (int)((float)reward.count * battleData.修为增长 * 0.01f);
				count += (int)((float)reward.count * num4);
				count += (int)((float)reward.count * Singleton<GDataManager>.Instance.playerData.m_xiuWeiOther);
				num2 += count;
			}
			else if (reward.itemId == 1005)
			{
				num3 += reward.count;
			}
		}
		int xiuweiReward = battleData.xiuweiReward;
		xiuweiReward += (int)((float)battleData.xiuweiReward * Singleton<GDataManager>.Instance.playerData.m_xiuWeiOther);
		int num5 = num2 + xiuweiReward;
		if (num5 > 0)
		{
			Singleton<GDataManager>.Instance.playerData.AddItem(1001, num5);
		}
		if (num > 0)
		{
			Singleton<GDataManager>.Instance.playerData.AddItem(1002, num);
		}
		if (num3 > 0)
		{
			Singleton<GDataManager>.Instance.playerData.AddItem(1005, num3);
		}
		textGold.text = NumTool.GetGoldShow(num);
		textXiuWei.text = num5.ToString();
		MonsterTeamData monsterTeam = BattleARPG.Instance.Dungeon.DungeonRuntimeData.monsterTeam;
		if (monsterTeam != null)
		{
			textGetZaoYi.text = monsterTeam.ZY.ToString();
			BattleARPG.Instance.ZaoYiResult(monsterTeam.ZY);
		}
		float num6 = Time.time - BattleARPG.Instance.timeStartGame;
		int num7 = (int)num6;
		int num8 = (int)((num6 - (float)num7) * 1000f);
		textBattleTime.text = $"{num7 / 3600:D2}:{num7 / 60 % 60:D2}:{num7 % 60:D2}:{num8:D3}";
		textBattleName.text = BattleARPG.Instance.battleName;
		List<MyEuipData> list = new List<MyEuipData>();
		List<MyItemData> list2 = new List<MyItemData>();
		if (!string.IsNullOrEmpty(battleData.suijiReward))
		{
			string[] array = battleData.suijiReward.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(",");
				if (array2.Length < 2)
				{
					continue;
				}
				Dictionary<int, ZbDiaoLuoData> dicZbDiaoLuoData = Singleton<GDataManager>.Instance.dicZbDiaoLuoData;
				int.TryParse(array2[0], out var dropId);
				int.TryParse(array2[1], out var result);
				List<KeyValuePair<int, ZbDiaoLuoData>> list3 = dicZbDiaoLuoData.Where((KeyValuePair<int, ZbDiaoLuoData> m) => m.Value.dropid == dropId).ToList();
				if (list3.Count <= 0)
				{
					continue;
				}
				int probabilitymax = list3[list3.Count - 1].Value.probabilitymax;
				for (int num9 = 0; num9 < result; num9++)
				{
					int num10 = UnityEngine.Random.Range(0, probabilitymax);
					foreach (KeyValuePair<int, ZbDiaoLuoData> item2 in list3)
					{
						if (num10 >= item2.Value.probabilitymin && num10 < item2.Value.probabilitymax)
						{
							if (Singleton<GDataManager>.Instance.GetGItemDataById(item2.Value.itemid) != null)
							{
								MyItemData myItemData = new MyItemData();
								myItemData.itemId = item2.Value.itemid;
								myItemData.count = item2.Value.num;
								list2.Add(myItemData);
							}
							else if (Singleton<GDataManager>.Instance.GetGEquipData(item2.Value.itemid) != null)
							{
								MyEuipData newEuipDataByItemId = Singleton<UIRoleAttributeDataManager>.Instance.GetNewEuipDataByItemId(item2.Value.itemid, 0, item2.Value.level);
								list.Add(newEuipDataByItemId);
							}
							break;
						}
					}
				}
			}
		}
		GamePlaySingleton<BattleDungeonManager>.Instance.LogMonitorReward(list, BattleRewardSource.Random);
		GamePlaySingleton<BattleDungeonManager>.Instance.LogMonitorReward(list2, BattleRewardSource.Random);
		GamePlaySingleton<BattleDungeonManager>.Instance.LogMonitorReward(battleData.equipList, BattleRewardSource.Fixed);
		GamePlaySingleton<BattleDungeonManager>.Instance.LogMonitorReward(battleData.rewardList, BattleRewardSource.Fixed);
		GamePlaySingleton<BattleDungeonManager>.Instance.LogMonitorReward(battleData.miJiList, BattleRewardSource.Fixed);
		battleData.equipList.AddRange(list);
		battleData.rewardList.AddRange(list2);
		if (battleData.otherZbReward == 1)
		{
			Dictionary<int, GEquipData> allEuip = Singleton<GDataManager>.Instance.GetAllEuip();
			int needJjingJieLv = 1;
			if (battleData.otherZbJingJieList != null && battleData.otherZbJingJieList.Count > 0)
			{
				battleData.otherZbJingJieList.SortDown();
				needJjingJieLv = battleData.otherZbJingJieList[0];
			}
			List<KeyValuePair<int, GEquipData>> list4 = allEuip.Where((KeyValuePair<int, GEquipData> a) => a.Value.开放世界开放 == 1 && a.Value.等级限制 == needJjingJieLv && a.Value.子类 == battleData.WeaponType).ToList();
			if (list4 != null && list4.Count > 0)
			{
				int id = list4[0].Value.id;
				if (list4.Count > 1)
				{
					id = list4[UnityEngine.Random.Range(0, list4.Count)].Value.id;
				}
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(id);
				if (gEquipData != null)
				{
					int jingjie = Singleton<UIRoleAttributeDataManager>.Instance.RanomEuipDataQuality(gEquipData, 2);
					MyEuipData newEuipDataByItemId2 = Singleton<UIRoleAttributeDataManager>.Instance.GetNewEuipDataByItemId(id, jingjie);
					battleData.equipList.Add(newEuipDataByItemId2);
				}
			}
		}
		List<object> finalRewardList = new List<object>(battleData.rewardList.Count + battleData.equipList.Count + battleData.miJiList.Count);
		finalRewardList.AddRange(battleData.rewardList);
		finalRewardList.AddRange(battleData.equipList);
		finalRewardList.AddRange(battleData.miJiList);
		foreach (MyEuipData equip in battleData.equipList)
		{
			if (equip != null)
			{
				Singleton<UIRoleAttributeDataManager>.Instance.ResterEquipZhu(equip);
			}
		}
		transAwardNew.SimplePool(finalRewardList.Count, delegate(Transform transItem, int index)
		{
			UIXingLiangItem component = transItem.GetComponent<UIXingLiangItem>();
			if (component == null)
			{
				transItem.gameObject.SetActive(value: false);
			}
			else
			{
				object obj = finalRewardList[index];
				if (obj is MyItemData myItemData2)
				{
					if (Singleton<GDataManager>.Instance.GetCurrencyById(myItemData2.itemId) != null)
					{
						transItem.gameObject.SetActive(value: false);
					}
					else
					{
						GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData2.itemId);
						if (gItemDataById == null)
						{
							DeBugHelper.LogError($"掉落的道具在物品表找不到==={myItemData2.itemId}");
							transItem.gameObject.SetActive(value: false);
						}
						else
						{
							if (gItemDataById.类型 != null && gItemDataById.类型.Contains("武学研本"))
							{
								myItemData2.AddSkillList();
								battleData.miJiList.Add(myItemData2);
							}
							else
							{
								Singleton<GDataManager>.Instance.playerData.AddItem(myItemData2.itemId, myItemData2.count);
							}
							component.SetUiData(myItemData2, (int)gItemDataById.GetItemStyle(), _isXingLiang: true);
						}
					}
				}
				else if (obj is MyEuipData item)
				{
					component.SetUiData(item, 1);
				}
			}
		});
		if (transAwardNew.childCount > 1)
		{
			GameEventManager.Instance.SetSelectGameObject(transAwardNew.GetChild(1).gameObject);
		}
		Singleton<NpcManager>.Instance.AddEuipItemByNpc(battleData.equipList, battleData.miJiList, null, showTip: true);
	}

	public void DuDouWin()
	{
		if (UIExtraManager.Singleton.IsDudou)
		{
			Debug.LogError("您赌斗赢啦！");
			DD = true;
			UIExtraManager.Singleton.IsDudou = false;
			UIExtraManager.Singleton.Income += UIExtraManager.Singleton.DudouLevel * UIExtraManager.Singleton.BuyMoney + UIExtraManager.Singleton.BuyBuff;
			UIExtraManager.Singleton.TotalIncome = UIExtraManager.Singleton.Income;
			if (UIExtraManager.Singleton.DudouLevel <= 2)
			{
				UIExtraManager.Singleton.DudouLevel++;
				return;
			}
			UIExtraManager.Singleton.DudouEnd = 1;
			UIExtraManager.Singleton.TotalIncome = UIExtraManager.Singleton.Income;
		}
	}

	public void DuDouLose()
	{
		if (UIExtraManager.Singleton.IsDudou)
		{
			Debug.LogError("您赌斗输啦！");
			DD = true;
			UIExtraManager.Singleton.IsDudou = false;
			UIExtraManager.Singleton.DudouEnd = 2;
			UIExtraManager.Singleton.DudouLevel = 1;
			UIExtraManager.Singleton.DudouBuffState = Enumerable.Repeat(0, 5).ToList();
		}
	}
}
