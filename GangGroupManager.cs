using System;
using System.Collections.Generic;
using System.Linq;
using IEvent;
using Manager;
using UnityEngine;

public class GangGroupManager : GamePlaySingleton<GangGroupManager>
{
	public Queue<UIGangAttackAgentView.AgentShow> AgentShowQueue = new Queue<UIGangAttackAgentView.AgentShow>();

	private long myGroupShowTipIncome;

	private static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	public static bool isSandBoxMode
	{
		get
		{
			if (playerData == null)
			{
				return false;
			}
			return playerData.isSandBoxMode;
		}
	}

	[ContextMenu("刷新配置（测试）", false)]
	private void RefreshAllConfig()
	{
	}

	public void AddGangAttackAgent(GangAttackAgentInfo _agent, Action _callbalk_close = null)
	{
		UIGangAttackAgentView.AgentShow agentShow = new UIGangAttackAgentView.AgentShow();
		agentShow.agent = _agent;
		agentShow.callbalk_close = _callbalk_close;
		AgentShowQueue.Enqueue(agentShow);
	}

	public void ShowGangAttackAgent()
	{
		if (AgentShowQueue.Count != 0)
		{
			UIGangAttackAgentView.AgentShow agentShow = AgentShowQueue.Dequeue();
			if (agentShow.agent.attackTime < WorldTime.CurrTime)
			{
				ShowGangAttackAgent();
			}
			else
			{
				UIGangAttackAgentView.OpenView(agentShow.agent, agentShow.callbalk_close);
			}
		}
	}

	private void OnEnable()
	{
		EventSystem.Bind<int>(EventName.WorldTimeM, OnWorldTimeMonthUpdate);
		EventSystem.Bind<int>(EventName.WorldTimeD, OnWorldTimeDayUpdate);
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int>(EventName.WorldTimeM, OnWorldTimeMonthUpdate);
		EventSystem.UnBind<int>(EventName.WorldTimeD, OnWorldTimeDayUpdate);
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
	}

	private void OnEnterGame(bool IsFirstEnterGame)
	{
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
	}

	public void OnWorldTimeMonthUpdate(int delta)
	{
	}

	public void OnWorldTimeDayUpdate(int day)
	{
		for (int i = 0; i < day; i++)
		{
			long time = playerData.gameTime - (day - i - 1) * WorldTime.Standard_day;
			try
			{
				TakeGroupEveryDayIncome(time);
				CheckAttackPlayerGangAgent_Do(time);
				CheckAttackPlayerGangAgent_Gen(time);
				DoGroupMemberLeaveCaseLowMoney();
			}
			catch (Exception ex)
			{
				Debug.LogError("帮派每日事件处理出错 Error \nstackTrace:\n" + ex.StackTrace + "; \nmsg:" + ex.Message + " ");
			}
		}
		ShowGangAttackAgent();
		DoGroupEveryIncomeTip();
	}

	public void OnWorldTimeHourUpdate(int shour)
	{
		for (int i = 0; i < shour; i++)
		{
			WorldTime.GetTimeAtTime(Singleton<GDataManager>.Instance.playerData.gameTime - (shour - i - 1) * 120, TimeUnit.S);
			_ = 10;
		}
	}

	private void TakeGroupEveryDayIncome(long time)
	{
		foreach (GangGroup gangGroup in playerData.gangGroups)
		{
			long num = gangGroup.TakeGroupEveryDayIncome();
			if (gangGroup.IsPlayerOwnGroup)
			{
				myGroupShowTipIncome += num;
			}
		}
	}

	private void DoGroupEveryIncomeTip()
	{
		if (myGroupShowTipIncome != 0L)
		{
			string text = ((myGroupShowTipIncome > 0) ? $"+{myGroupShowTipIncome}" : myGroupShowTipIncome.ToString());
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangMoneyChangeTip", text), 0L);
		}
		myGroupShowTipIncome = 0L;
	}

	private void DoGroupMemberLeaveCaseLowMoney()
	{
		foreach (GangGroup gangGroup in playerData.gangGroups)
		{
			RuntimeGangData mainGang = gangGroup.GetMainGang();
			if (mainGang == null || mainGang.isEmpty || mainGang.isDisuse)
			{
				gangGroup.lowMoneyDays = 0;
				continue;
			}
			if (gangGroup.Money <= 0)
			{
				gangGroup.lowMoneyDays++;
			}
			else
			{
				gangGroup.lowMoneyDays = 0;
			}
			if (gangGroup.lowMoneyDays == 0)
			{
				continue;
			}
			int num = 2;
			for (int num2 = 5; num2 >= num; num2--)
			{
				List<int> list = mainGang.GangAllNpc[num2];
				if (list.Count != 0)
				{
					int num3 = Math.Min(UnityEngine.Random.Range(1, 4), list.Count);
					List<int> randomItemListInCollection = FunTool.GetRandomItemListInCollection(list, num3, (int d) => d != 1);
					if (randomItemListInCollection.Count != 0)
					{
						foreach (int item in randomItemListInCollection)
						{
							mainGang.RemoveMember(item);
							if (gangGroup.IsPlayerJoinGroup)
							{
								IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item);
								if (jiaoQingableById != null)
								{
									string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GangSalaryPayTip_CannotAfford", jiaoQingableById.GetOriginName());
									UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
								}
							}
						}
						break;
					}
				}
			}
		}
	}

	private void CheckAttackPlayerGangAgent_Gen(long time)
	{
		GangGroup group_player = playerData.GetMyGangGroup();
		if (group_player == null || playerData.attackPlayerGangAgents.Count > GangLvData.GetbeAttackLimitCount(group_player.GangLv) || playerData.attackPlayerGangAgentCdTime > time || playerData.gangLv != 1)
		{
			return;
		}
		List<GangPropertyInfo> list = (from d in GangGroup.GetGangGroupPropetys(group_player.MainId)
			where !d.isOnAttack
			select d).ToList();
		if (list.Count == 0)
		{
			return;
		}
		GangGroup randomItemInCollection = FunTool.GetRandomItemInCollection(playerData.gangGroups, (GangGroup g) => g != group_player && !g.IsEmpty && !g.IsDisuse && g.relation < GangLvData.GetAttackRelation(group_player.GangLv));
		if (randomItemInCollection == null)
		{
			return;
		}
		GangAttackAgentInfo gangAttackAgentInfo = new GangAttackAgentInfo();
		gangAttackAgentInfo.gangId_dest = group_player.MainId;
		gangAttackAgentInfo.gangId_src = randomItemInCollection.MainId;
		GangPropertyInfo randomItemInCollection2 = FunTool.GetRandomItemInCollection(list, (GangPropertyInfo d) => !d.isOnAttack && d.GetPropertyType() != GangPropertyType.Trade);
		if (randomItemInCollection2 != null)
		{
			gangAttackAgentInfo.propertyId = randomItemInCollection2.id;
			RuntimeGangData mainGang = randomItemInCollection.GetMainGang();
			RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(randomItemInCollection2.gangId);
			int item = MapManager.GetTravelTimeBetweenMaps(mainGang.StationData.parentMapId, gangById.StationData.parentMapId).Item1;
			item = Math.Max(3, item + 2);
			gangAttackAgentInfo.attackTime = time + WorldTime.Standard_day * item;
			gangAttackAgentInfo.members_src = GangGroup.GenBatltleTeamMembers(mainGang.gangDataId, randomItemInCollection2);
			if (gangAttackAgentInfo.members_src.Count != 0)
			{
				randomItemInCollection2.isOnAttack = true;
				playerData.attackPlayerGangAgents.Add(gangAttackAgentInfo);
				playerData.attackPlayerGangAgentCdTime = WorldTime.CurrTime + WorldTime.Standard_day * GangLvData.GetbeAttackCdDay(group_player.GangLv);
				AddGangAttackAgent(gangAttackAgentInfo);
			}
		}
	}

	private void CheckAttackPlayerGangAgent_Do(long time)
	{
		List<GangAttackAgentInfo> list = new List<GangAttackAgentInfo>();
		foreach (GangAttackAgentInfo attackPlayerGangAgent in playerData.attackPlayerGangAgents)
		{
			if (attackPlayerGangAgent != null && attackPlayerGangAgent.attackTime <= time)
			{
				list.Add(attackPlayerGangAgent);
			}
		}
		foreach (GangAttackAgentInfo item in list)
		{
			DoAttackPlayerGangAgent_Result(item);
		}
	}

	public bool DoAttackPlayerGangAgent_Result(GangAttackAgentInfo agent)
	{
		return agent?.CheckResult() ?? false;
	}
}
