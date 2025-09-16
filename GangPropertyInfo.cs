using System;
using System.Collections.Generic;
using System.Drawing;
using GProject.Data;
using UnityEngine;

public class GangPropertyInfo
{
	public int gangId;

	public int id;

	public int baseIncome;

	public bool isOnAttack;

	public long lastRobbedTime;

	public int workerId;

	public GangPropertyInfo()
	{
	}

	public GangPropertyInfo(int gangId, int id)
	{
		this.id = id;
		this.gangId = gangId;
		GangPropertyData gangPropertyData = GangPropertyData.Get(id);
		if (gangPropertyData != null)
		{
			List<int> list = gangPropertyData.baseIncome.ToIntList('_');
			baseIncome = UnityEngine.Random.Range(list[0], list[1]);
			if (lastRobbedTime == 0L)
			{
				lastRobbedTime = WorldTime.CurrTime - WorldTime.Standard_day * 2;
			}
		}
	}

	public GangPropertyType GetPropertyType()
	{
		return (GangPropertyType)(GangPropertyData.Get(id)?.type ?? 0);
	}

	public string GetName()
	{
		GangPropertyData gangPropertyData = GangPropertyData.Get(id);
		if (gangPropertyData == null)
		{
			return string.Empty;
		}
		return gangPropertyData.name;
	}

	public string GetGangFullName()
	{
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(gangId);
		if (gangById == null)
		{
			return string.Empty;
		}
		return gangById.NameWithCity;
	}

	public string GetGangCityName()
	{
		return MapManager.GetMapName(GetPropertyCity());
	}

	public int GetPropertyCity()
	{
		return GangPropertyData.Get(id)?.map ?? 0;
	}

	public long GetIncome()
	{
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(gangId);
		if (gangById == null)
		{
			return 0L;
		}
		if (gangById.isEmpty || gangById.isDisuse)
		{
			return 0L;
		}
		GangPropertyData gangPropertyData = GangPropertyData.Get(id);
		if (gangPropertyData == null)
		{
			return 0L;
		}
		switch ((GangPropertyType)gangPropertyData.type)
		{
		case GangPropertyType.Shop:
		{
			float num = (float)gangPropertyData.lvFactor * 0.01f;
			float num2 = (float)gangPropertyData.taxRate * 0.01f;
			return Mathf.CeilToInt((float)baseIncome * num * num2);
		}
		case GangPropertyType.Mine:
			return baseIncome;
		case GangPropertyType.Trade:
			return baseIncome * gangById.gangLv;
		default:
			return baseIncome;
		}
	}

	public Point GetTouchPoint()
	{
		NPCData propertyTouchNpc = GetPropertyTouchNpc();
		if (propertyTouchNpc != null)
		{
			return propertyTouchNpc.point;
		}
		TouchData propertyTouch = GangPropertyData.GetPropertyTouch(id);
		if (propertyTouch == null)
		{
			return default(Point);
		}
		return new Point(propertyTouch.posX, propertyTouch.posY);
	}

	public NPCData GetPropertyTouchNpc()
	{
		return GangPropertyData.GetPropertyTouch(id)?.GetNpcData();
	}

	public void UpdatePropertyTouch()
	{
		TouchData propertyTouch = GangPropertyData.GetPropertyTouch(id);
		if (propertyTouch == null)
		{
			return;
		}
		if (propertyTouch.addTouchDataType == 14)
		{
			GangPropertyData.UpdateMineTouch(this);
			return;
		}
		NPCData npcData = propertyTouch.GetNpcData();
		if (npcData != null && !(npcData.entity == null))
		{
			npcData.entity.SetName(npcData.GetName());
		}
	}

	public GangAttackAgentInfo GetAttackAgentInfo()
	{
		if (!isOnAttack)
		{
			return null;
		}
		foreach (GangAttackAgentInfo attackPlayerGangAgent in Singleton<GDataManager>.Instance.playerData.attackPlayerGangAgents)
		{
			if (attackPlayerGangAgent.propertyId == id)
			{
				return attackPlayerGangAgent;
			}
		}
		return null;
	}

	public long GetRobMoney()
	{
		GangPropertyData gangPropertyData = GangPropertyData.Get(id);
		if (gangPropertyData == null)
		{
			return 0L;
		}
		int num = (int)Math.Floor(1.0 * (double)(WorldTime.CurrTime - lastRobbedTime) / (double)WorldTime.Standard_day);
		if (num < 1)
		{
			return 0L;
		}
		num = Math.Min(num, gangPropertyData.maxRobDays);
		return GetIncome() * num * gangPropertyData.robFactor / 100;
	}

	public void Rob(IJiaoQingable data)
	{
		long robMoney = GetRobMoney();
		lastRobbedTime = WorldTime.CurrTime;
		data.SetCoin(data.GetCoin() + robMoney);
		if (data is PlayerData && data.gangLv == 1 && !GangGroup.IsSameGangGroup(data.gang, gangId))
		{
			GangGroup.SetGroupRelationDelta(gangId, -5);
		}
	}

	public long GetWoklDayMoney(bool isPartner = false)
	{
		GangPropertyData gangPropertyData = GangPropertyData.Get(id);
		if (gangPropertyData == null)
		{
			return 0L;
		}
		long income = GetIncome();
		int num = (isPartner ? gangPropertyData.workFactor : gangPropertyData.partnerWorkFactor);
		return income * num / 100;
	}

	public void SetWorker(NPCData npc)
	{
		NPCData worker = GetWorker();
		if (worker != null)
		{
			worker.workOnShopId = 0;
			Singleton<PlayerDataManager>.Instance.PlayerTeamChange(worker.id, inTeam: true, worker, null, isJqInTeam: false, donotChangeLove: true, isGymsGuarder: false, IsWorkOnShop: true);
			worker.entity?.SetName(worker.name);
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangShopPartnerWorkTip_End", worker.GetOriginName(), GetName()), 0L);
		}
		if (npc == null)
		{
			workerId = 0;
			return;
		}
		workerId = npc.jiaoQingId;
		npc.workOnShopId = id;
		Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npc.id, inTeam: false, npc, null, isJqInTeam: false, donotChangeLove: true);
		npc.SetPoint(GetTouchPoint(), GetPropertyCity(), warpEntity: true);
		npc.entity?.SetName(npc.name);
		UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangShopPartnerWorkTip_Start", npc.GetOriginName(), GetName()), 0L);
	}

	public NPCData GetWorker()
	{
		if (workerId == 0)
		{
			return null;
		}
		return FunTool.GetNpcData(workerId);
	}

	public bool HasWorker()
	{
		return workerId != 0;
	}
}
