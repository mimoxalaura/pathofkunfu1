using Newtonsoft.Json;

public class NpcAction_AP : NpcAction
{
	[JsonIgnore]
	private PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	[JsonIgnore]
	private Role playerEntity => MapManager.Instance.Player;

	public NpcAction_AP(int actionId, int npcId)
		: base(actionId, npcId)
	{
		base.ActionType = NpcActionType.ActionAP;
	}

	public override dynamic GetActionConf()
	{
		if (!Singleton<GDataManager>.Instance.dicPlayerAction.TryGetValue(base.ActionId, out var value))
		{
			OnConfError();
		}
		return value;
	}

	public override void DoOnStart()
	{
		PlayerActionConf playerActionConf = GetActionConf();
		if (playerActionConf != null)
		{
			NPCData nPCData = base.mainNpcData;
			nPCData.dialogActionID = 0;
			nPCData.ResetState();
			nPCData.entity?.PlayIdle();
			nPCData.entity?.SetDialog(isShow: false);
			base.GiveUpTime = NpcAction.nowTime + playerActionConf.duration;
			StartMove();
			NpcAction.npcActionGlobalData.playerActionEndTime = NpcAction.nowTime + NpcActionUtil.worldTimeConfig.GetGlobalAPCD();
		}
	}

	public override void StartMove()
	{
		if (!base.IsArrived && !base.IsFinished)
		{
			base.mainNpcData.SetFollowTarget(playerData, base.MoveType);
		}
	}

	public override void DoOnEvolut()
	{
		if (base.IsArrived && GamePlaySingleton<WorldEvolutionManager>.Instance.IsRunWorldTime())
		{
			base.FinishTime = NpcAction.nowTime;
		}
		if (NpcAction.nowTime >= base.GiveUpTime || GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty || GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask)
		{
			LogTool.lsm_log((object)$"nowTime{NpcAction.nowTime},{base.mainNpcData.name} 放弃本次AP行动 :{base.ActionId}");
			base.mainNpcData?.StopAction(finish: false);
		}
	}

	public override void DoOnArrive()
	{
		base.IsArrived = true;
		PlayerActionConf playerActionConf = GetActionConf();
		if (playerActionConf != null)
		{
			if (!FunTool.ParamCompare(playerActionConf.selfParam, playerActionConf.term, playerActionConf.sideParam, base.mainNpcData, playerData))
			{
				LogTool.lsm_log((object)$"nowTime{NpcAction.nowTime},{base.mainNpcData.name} 因条件不满足，放弃本次AP行动 :{base.ActionId}");
				base.mainNpcData?.StopAction(finish: false);
			}
			else
			{
				base.mainNpcData.entity?.PlayIdle();
				LogTool.lsm_logObject($"nowTime{NpcAction.nowTime},{base.mainNpcData.name} ~到达目的地", this);
			}
		}
	}

	public override void DoOnFinish()
	{
		PlayerActionConf playerActionConf = GetActionConf();
		if (playerActionConf != null)
		{
			NPCData nPCData = base.mainNpcData;
			string changeParam = playerActionConf.changeParam;
			string changeValue = playerActionConf.changeValue;
			object o = nPCData;
			FunTool.ParamChange(changeParam, changeValue, in o, (object)playerData);
			string playerParam = playerActionConf.playerParam;
			string playerValue = playerActionConf.playerValue;
			o = playerData;
			object o2 = nPCData;
			FunTool.ParamChange(playerParam, playerValue, in o, in o2);
			string text = FunTool.ConvertText(playerActionConf.explain, nPCData);
			if (playerActionConf.addLife == 1)
			{
				nPCData.AddLife(text);
			}
			NpcActionUtil.BroadcastWorldActionMsg(text, playerActionConf, nPCData);
			base.mainNpcData.entity?.PlayIdle();
			WorldTime.StopTime();
			playerEntity.StopMove();
			UIManager.Instance.GetUI<UIMain>().m_npcTalk.PlayerActionDialog(nPCData, nPCData.entity, playerActionConf.dialogID);
			if (nPCData.hometownId > 0)
			{
				nPCData.SetDestination(nPCData.hometownId, nPCData.hometownPoint);
			}
		}
	}
}
