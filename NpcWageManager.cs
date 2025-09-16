using System;
using System.Collections;
using System.Collections.Generic;
using IEvent;
using UnityEngine;

public class NpcWageManager : GamePlaySingleton<NpcWageManager>
{
	private long currWageTotal;

	private bool wageEnough = true;

	private Dictionary<NPCData, int> wageLackNpcLove = new Dictionary<NPCData, int>();

	private List<NPCData> NpcJoinTeamWageNoticeList = new List<NPCData>();

	private static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	private static long nowTime => Singleton<GDataManager>.Instance.playerData.gameTime;

	public static int GetNpcWage(NPCData npcData)
	{
		int attribute = npcData.attribute;
		return Singleton<GDataManager>.Instance.m_attributeDataDic[attribute + 1].PartnerWage;
	}

	public static bool IsNpcNeedWage(NPCData npcData)
	{
		if (npcData.IsJiaoQing(playerData, JiaoQinType.PeiOu))
		{
			return false;
		}
		if (npcData.IsJiaoQing(playerData, JiaoQinType.FuMu))
		{
			return false;
		}
		if (npcData.IsJiaoQing(playerData, JiaoQinType.ZiNv))
		{
			return false;
		}
		if (npcData.IsJiaoQing(playerData, JiaoQinType.TongHuai))
		{
			return false;
		}
		if (npcData.IsJiaoQing(playerData, JiaoQinType.JinLan))
		{
			return false;
		}
		if (npcData.IsJiaoQing(playerData, JiaoQinType.ShiFu))
		{
			return false;
		}
		if (npcData.IsJiaoQing(playerData, JiaoQinType.TuDi))
		{
			return false;
		}
		if (npcData.IsSuiJi() && npcData.IsPartner())
		{
			return !npcData.IsDescendant(playerData);
		}
		return false;
	}

	[ContextMenu("刷新配置（测试）", false)]
	private void RefreshAllConfig()
	{
	}

	private void OnEnable()
	{
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
	}

	public void OnWorldTimeHourUpdate(int shour)
	{
		currWageTotal = 0L;
		wageEnough = true;
		wageLackNpcLove.Clear();
		for (int i = 0; i < shour; i++)
		{
			long time = nowTime - (shour - i - 1) * 120;
			if (WorldTime.GetTimeAtTime(time, TimeUnit.S) == 10)
			{
				CheckNpcsWage(time);
			}
		}
		DoNpcsWageResult();
	}

	private void DoNpcsWageResult()
	{
		if (currWageTotal > 0)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("NPCWage_CanAfford", FunTool.GetSliverStr(currWageTotal));
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			Singleton<PlayerDataManager>.Instance.AddRoleJq(-currWageTotal);
		}
		if (!wageEnough)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("NPCWage_CannotAfford");
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
		}
		foreach (KeyValuePair<NPCData, int> item in wageLackNpcLove)
		{
			item.Key.PlayerLove(item.Value);
		}
	}

	private void CheckNpcsWage(long time)
	{
		List<NPCData> list = new List<NPCData>();
		foreach (NPCData value in playerData.m_nPCDataDic.Values)
		{
			if (time - value.lastPartnerWageTime >= WorldTime.Standard_day && IsNpcNeedWage(value))
			{
				list.Add(value);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		long sliver = playerData.sliver;
		long num = 0L;
		bool flag = true;
		foreach (NPCData item in list)
		{
			int num2 = GetNpcWage(item);
			if (WorldTime.IsInstantBoost)
			{
				num2 /= 5;
			}
			num += num2;
			if (num + currWageTotal > sliver)
			{
				num -= num2;
				if (wageLackNpcLove.ContainsKey(item))
				{
					wageLackNpcLove[item] -= 5;
				}
				else
				{
					wageLackNpcLove.Add(item, -5);
				}
				flag = false;
			}
			else
			{
				item.goldCoin += num2;
				item.lastPartnerWageTime = time;
			}
		}
		currWageTotal += num;
		currWageTotal = Math.Min(sliver, currWageTotal);
		wageEnough &= flag;
	}

	public void CheckNpcWageNotice(NPCData npcData)
	{
		if (npcData.lastJoinWagePartnerTime == 0L && IsNpcNeedWage(npcData))
		{
			if (GetNpcWage(npcData) <= 0)
			{
				return;
			}
			NpcJoinTeamWageNoticeList.Add(npcData);
			if (NpcJoinTeamWageNoticeList.Count == 1)
			{
				StartCoroutine(WaitShowNpcWageNotice());
			}
		}
		npcData.lastJoinWagePartnerTime = nowTime;
	}

	private IEnumerator WaitShowNpcWageNotice()
	{
		while (GameManager.Instance.IsOnTalk || UIManager.Instance.HaveOpenOtherUI())
		{
			yield return 30;
		}
		ShowNextNpcWageNotice();
	}

	private void ShowNextNpcWageNotice()
	{
		if (NpcJoinTeamWageNoticeList.Count != 0)
		{
			NPCData nPCData = NpcJoinTeamWageNoticeList[0];
			NpcJoinTeamWageNoticeList.RemoveAt(0);
			UIManager.Instance.ShowUI<UITip>().ShowTip(null, Singleton<LanguageManager>.Instance.GetTextByKey("NPCWage_NoticeWhenJoinTeam", nPCData.GetName(), GetNpcWage(nPCData)), null, null, hideCancelBtn: true);
			if (NpcJoinTeamWageNoticeList.Count != 0)
			{
				StartCoroutine(WaitShowNpcWageNotice());
			}
		}
	}
}
