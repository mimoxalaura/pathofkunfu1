using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

public class GangAttackAgentInfo
{
	public long attackTime;

	public int gangId_src;

	public int gangId_dest;

	public int propertyId;

	public bool responded;

	public List<int> members_src = new List<int>();

	public List<int> members_dest = new List<int>();

	public void SetMembers_dest()
	{
		GangPropertyInfo ownPropertyInfo = GangGroup.Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId_dest)).GetOwnPropertyInfo(propertyId);
		members_dest = GangGroup.GenBatltleTeamMembers(gangId_dest, ownPropertyInfo);
		responded = members_dest.Count > 0;
	}

	public void DoResult(bool succ)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(gangId_src);
		RuntimeGangData gangById2 = GamePlaySingleton<GangManager>.Instance.GetGangById(gangId_dest);
		GangGroup gangGroup = GangGroup.Get(gangById);
		GangGroup gangGroup2 = GangGroup.Get(gangById2);
		playerData.attackPlayerGangAgents.Remove(this);
		GangPropertyInfo propertyInfo = GangGroup.GetPropertyInfo(propertyId);
		if (propertyInfo == null)
		{
			DoAllMembers(succ);
			return;
		}
		propertyInfo.isOnAttack = false;
		if (GangGroup.IsSameGangGroup(gangId_src, gangId_dest))
		{
			DoAllMembers(succ);
			return;
		}
		if (!gangGroup2.IsOwnProperty(propertyId))
		{
			DoAllMembers(succ);
			return;
		}
		if (succ)
		{
			gangGroup.OccupyProperty(propertyInfo);
			if (gangGroup2.IsPlayerOwnGroup)
			{
				GangGroup.SetGroupRelationDelta(gangGroup, -10);
				PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, Singleton<LanguageManager>.Instance.GetTextByKey("GangAttckAgentBattleResultMsgTitle"), Singleton<LanguageManager>.Instance.GetTextByKey("GangAttckAgentBattleResultMsgContent_Win", propertyInfo.GetName(), gangGroup.Name));
			}
		}
		else
		{
			int num = 100 * Math.Max(1, gangGroup.GangLv - gangGroup2.GangLv);
			gangGroup.GetMainGang()?.MoneyAdd(-num, gangGroup2.IsPlayerOwnGroup);
			gangGroup2.GetMainGang()?.MoneyAdd(num, gangGroup2.IsPlayerOwnGroup);
			if (gangGroup2.IsPlayerOwnGroup)
			{
				GangGroup.SetGroupRelationDelta(gangGroup, 5);
				PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, Singleton<LanguageManager>.Instance.GetTextByKey("GangAttckAgentBattleResultMsgTitle"), Singleton<LanguageManager>.Instance.GetTextByKey("GangAttckAgentBattleResultMsgContent_Lose", propertyInfo.GetName(), gangGroup.Name));
			}
		}
		DoAllMembers(succ);
	}

	public void DoAllMembers(bool succ)
	{
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(gangId_src);
		RuntimeGangData gangById2 = GamePlaySingleton<GangManager>.Instance.GetGangById(gangId_dest);
		foreach (int item in members_src)
		{
			NPCData npcData = FunTool.GetNpcData(item);
			if (npcData == null)
			{
				continue;
			}
			npcData.IsGoOutGangBattle = false;
			if (!succ && npcData.CanJoinBattle())
			{
				npcData.entity?.UpdateStandStyle(enter: false);
				if (gangById.StationData.touchPos != null)
				{
					Point point = FunTool.GetPoint(gangById.StationData.touchPos);
					npcData.SetPoint(point, gangById.City, warpEntity: true);
				}
			}
		}
		foreach (int item2 in members_dest)
		{
			NPCData npcData2 = FunTool.GetNpcData(item2);
			if (npcData2 == null)
			{
				continue;
			}
			npcData2.IsGoOutGangBattle = false;
			if (succ && npcData2.CanJoinBattle())
			{
				npcData2.entity?.UpdateStandStyle(enter: false);
				if (gangById2.StationData.touchPos != null)
				{
					Point point2 = FunTool.GetPoint(gangById2.StationData.touchPos);
					npcData2.SetPoint(point2, gangById2.City, warpEntity: true);
				}
			}
		}
	}

	public bool CheckResult()
	{
		if (!responded || members_dest.Count == 0)
		{
			DoResult(succ: true);
			return true;
		}
		List<NPCData> npcs = (from d in members_src
			select FunTool.GetNpcData(d) into d
			where d != null && d.gang == gangId_src && d.CanJoinBattle()
			select d).ToList();
		List<NPCData> npcs2 = (from d in members_dest
			select FunTool.GetNpcData(d) into d
			where d != null && d.gang == gangId_dest && d.CanJoinBattle()
			select d).ToList();
		int gangMemberBattlePower = GangManager.GetGangMemberBattlePower(npcs);
		int gangMemberBattlePower2 = GangManager.GetGangMemberBattlePower(npcs2);
		bool flag = gangMemberBattlePower >= gangMemberBattlePower2;
		DoResult(flag);
		return flag;
	}
}
