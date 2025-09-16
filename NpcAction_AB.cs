using Newtonsoft.Json;

public class NpcAction_AB : NpcAction
{
	[JsonIgnore]
	private NPCData guestNpcData => FunTool.GetNpcData(base.GuestNpcIdB);

	public NpcAction_AB(int actionId, int npcId)
		: base(actionId, npcId)
	{
		base.ActionType = NpcActionType.ActionAB;
	}

	public override dynamic GetActionConf()
	{
		if (!Singleton<GDataManager>.Instance.dicNpcAction.TryGetValue(base.ActionId, out var value))
		{
			OnConfError();
		}
		return value;
	}

	public void SetGuestNpc(NPCData guestNpcData)
	{
		base.GuestNpcIdB = guestNpcData.id;
	}

	public override void DoOnStart()
	{
		guestNpcData.dialogActionNcpID = base.mainNpcData.id;
		base.Destination = guestNpcData.point;
		base.DestMapId = guestNpcData.birthplace;
		MapManager.Instance.GetCurrMapId();
		StartMove();
	}

	public override void StartMove()
	{
		if (!base.IsArrived && !base.IsFinished)
		{
			base.mainNpcData.SetFollowTarget(guestNpcData, NpcMoveType.Run, NpcFollowType.Insensitive);
			if (DebugConfig.b_npcActionLog)
			{
				LogTool.lsm_log((object)$"StartMove :{base.ActionType}-{base.ActionId}");
			}
		}
	}

	public override void DoOnEvolut()
	{
		if (guestNpcData == null)
		{
			base.mainNpcData?.StopAction(finish: false);
		}
		else if (!guestNpcData.IsAlive() || guestNpcData.IsCapture() || guestNpcData.IsCaptureOnGang())
		{
			base.mainNpcData?.StopAction(finish: false);
			guestNpcData.dialogActionNcpID = 0;
		}
	}

	public override void DoOnArrive()
	{
		base.IsArrived = true;
		NpcActionConf npcActionConf = GetActionConf();
		if (npcActionConf != null)
		{
			base.FinishTime = NpcAction.nowTime + npcActionConf.totalTime;
			NPCData nPCData = base.mainNpcData;
			nPCData.entity?.PlayIdle();
			string changeParam = npcActionConf.changeParam;
			string changeValue = npcActionConf.changeValue;
			object o = nPCData;
			FunTool.ParamChange(changeParam, changeValue, in o, (object)guestNpcData);
			string beParam = npcActionConf.beParam;
			string beValue = npcActionConf.beValue;
			o = guestNpcData;
			object o2 = nPCData;
			FunTool.ParamChange(beParam, beValue, in o, in o2);
			string text = FunTool.ConvertText(npcActionConf.explain, nPCData, guestNpcData);
			if (npcActionConf.addLife == 1)
			{
				nPCData.AddLife(text);
				guestNpcData.AddLife(text);
			}
			NpcActionUtil.BroadcastWorldActionMsg(text, npcActionConf, nPCData, guestNpcData);
			if (DebugConfig.b_npcActionLog)
			{
				LogTool.lsm_logObject($"nowTime{NpcAction.nowTime},{nPCData.name} ~到达目的地", this);
			}
		}
	}

	public override void DoOnFinish()
	{
		if (base.mainNpcData.hometownId > 0)
		{
			base.mainNpcData.SetDestination(base.mainNpcData.hometownId, base.mainNpcData.hometownPoint, base.MoveType);
		}
	}

	public override void DoOnRelease()
	{
		guestNpcData.dialogActionNcpID = 0;
	}
}
