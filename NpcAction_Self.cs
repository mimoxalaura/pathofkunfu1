using UnityEngine;

public class NpcAction_Self : NpcAction
{
	public NpcAction_Self(int actionId, int npcId)
		: base(actionId, npcId)
	{
		base.ActionType = NpcActionType.ActionSelf;
	}

	public override dynamic GetActionConf()
	{
		if (!Singleton<GDataManager>.Instance.dicSelfAction.TryGetValue(base.ActionId, out var value))
		{
			OnConfError();
		}
		return value;
	}

	public override void DoOnStart()
	{
		SelfActionConf selfActionConf = GetActionConf();
		if (selfActionConf != null)
		{
			EnterActionSpecificCD();
			NPCData nPCData = base.mainNpcData;
			base.Destination = NpcActionUtil.GetPointByConfStr(selfActionConf.map, selfActionConf.point);
			base.DestMapId = ((selfActionConf.map == 0) ? NpcActionUtil.GetCurMapId() : selfActionConf.map);
			if (!MapManager.IsOpenWorldMapForNpc(base.DestMapId))
			{
				Debug.LogError(selfActionConf.id + " action 配置了不允许npc到达的地图" + base.DestMapId);
			}
			nPCData.dialogActionID = 0;
			nPCData.ResetState();
			nPCData.entity?.PlayIdle();
			nPCData.entity?.SetDialog(isShow: false);
			StartMove();
		}
	}

	public override void DoOnArrive()
	{
		base.IsArrived = true;
		SelfActionConf selfActionConf = GetActionConf();
		if (selfActionConf != null)
		{
			NPCData nPCData = base.mainNpcData;
			nPCData.dialogName = selfActionConf.dialog;
			nPCData.animationName = selfActionConf.stopAnim;
			nPCData.entity?.SetDialog(selfActionConf.dialog);
			nPCData.entity?.PlayAnimation(selfActionConf.stopAnim, loop: true);
			string changeParam = selfActionConf.changeParam;
			string changeValue = selfActionConf.changeValue;
			object o = nPCData;
			FunTool.ParamChange(changeParam, changeValue, in o, (object)null);
			string text = FunTool.ConvertText(selfActionConf.explain, nPCData);
			if (selfActionConf.addLife == 1)
			{
				nPCData.AddLife(text);
			}
			NpcActionUtil.BroadcastWorldActionMsg(text, selfActionConf, nPCData);
			if (selfActionConf.dialogID != 0)
			{
				nPCData.dialogActionID = selfActionConf.dialogID;
			}
			base.FinishTime = NpcAction.nowTime + selfActionConf.totalTime;
			if (DebugConfig.b_npcActionLog)
			{
				LogTool.lsm_logObject($"nowTime{NpcAction.nowTime},{nPCData.name} ~到达目的地 curr: {nPCData.birthplace}-{nPCData.point}， dest: {nPCData.destMapId}- {nPCData.destination}", this);
			}
		}
	}

	public override void DoOnFinish()
	{
		if (base.IsStart && !base.IsArrived && base.mainNpcData != null)
		{
			base.mainNpcData.SetPoint(base.Destination, base.DestMapId, warpEntity: true);
		}
	}

	public override void StartMove()
	{
		if (base.IsArrived || base.IsFinished)
		{
			return;
		}
		SelfActionConf selfActionConf = GetActionConf();
		if (selfActionConf != null)
		{
			if (NpcAction.IsOnOccupy(base.mainNpcData.GetMapId(), base.mainNpcData.GetPoint()))
			{
				NpcAction.RemoveOccupy(base.mainNpcData.GetMapId(), base.mainNpcData.GetPoint());
			}
			if (selfActionConf.occupy == 1)
			{
				NpcAction.AddOccupy(base.DestMapId, base.Destination);
			}
			if (!base.mainNpcData.SetDestination(base.DestMapId, base.Destination, base.MoveType))
			{
				base.mainNpcData.StopAction(finish: false);
			}
			if (DebugConfig.b_npcActionLog)
			{
				LogTool.lsm_log((object)$"StartMove :{base.ActionType}-{base.ActionId}, dest:{base.Destination}, mapId:{base.DestMapId}");
			}
		}
	}

	public override void DoOnRelease()
	{
		NPCData nPCData = base.mainNpcData;
		nPCData.ResetState();
		if (nPCData.seatId == 0)
		{
			nPCData.entity?.PlayIdle();
		}
		nPCData.entity?.SetDialog(isShow: false);
		nPCData.dialogName = string.Empty;
		nPCData.animationName = string.Empty;
		nPCData.dialogActionID = 0;
		if (base.IsFinished)
		{
			CheckNextAction();
		}
	}

	public void CheckNextAction()
	{
		if (!base.mainNpcData.CanMotion() || base.mainNpcData.IsOnPlayerTeam())
		{
			return;
		}
		SelfActionConf selfActionConf = GetActionConf();
		if (selfActionConf == null || string.IsNullOrEmpty(selfActionConf.nextAction))
		{
			return;
		}
		int ramdomIntByWeightConf = NpcActionUtil.GetRamdomIntByWeightConf(selfActionConf.nextAction);
		if (ramdomIntByWeightConf != 0 && ramdomIntByWeightConf != base.ActionId)
		{
			if (DebugConfig.b_npcActionLog)
			{
				LogTool.lsm_logObject($"nowTime{NpcAction.nowTime},{base.mainNpcData.name} ~行为链 {base.ActionId} - {ramdomIntByWeightConf}", this);
			}
			base.mainNpcData.DoAction(ramdomIntByWeightConf, base.ActionType);
		}
	}
}
