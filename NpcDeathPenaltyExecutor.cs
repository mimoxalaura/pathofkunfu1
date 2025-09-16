using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using Cysharp.Threading.Tasks;
using IEvent;
using UnityEngine;

public class NpcDeathPenaltyExecutor
{
	private List<NpcEntity> prisonGuardNpcEntityList = new List<NpcEntity>();

	public static bool IsExecutingNpcDeathPenalty { get; private set; }

	public static PrisonManager.NpcRandomExecutionInfo ExecutionInfo { get; private set; }

	public void OnCreate()
	{
		IsExecutingNpcDeathPenalty = true;
		ExecutionInfo = Singleton<GDataManager>.Instance.playerData.npcRandomExecutionInfo;
		long gameTime = Singleton<GDataManager>.Instance.playerData.gameTime;
		NPCData npcData = FunTool.GetNpcData(ExecutionInfo.npcId);
		if (gameTime <= ExecutionInfo.endExecuteTimeStamp)
		{
			EventSystem.Bind(EventName.OnReSetGame, OnResetGame);
			EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeS);
			if (MapManager.Instance.GetCurrMapId() == ExecutionInfo.mapId)
			{
				Point entryPos = Singleton<GDataManager>.Instance.prisonDataDict[ExecutionInfo.prisonId].entryPos;
				npcData.SetPoint(entryPos, ExecutionInfo.mapId, warpEntity: true);
				StartExecute();
			}
			else
			{
				EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
				npcData.SetPoint(ExecutionInfo.executionPos, ExecutionInfo.mapId);
			}
		}
		else
		{
			npcData.SetPoint(ExecutionInfo.executionPos, ExecutionInfo.mapId, warpEntity: true);
			KillNpc();
		}
	}

	private void OnEnd()
	{
		GamePlaySingleton<PrisonManager>.Instance.ExitCell(ExecutionInfo.cellId, ExecutionInfo.npcId);
		Singleton<GDataManager>.Instance.playerData.npcRandomExecutionInfo = null;
		Clear();
	}

	private void Clear()
	{
		IsExecutingNpcDeathPenalty = false;
		ExecutionInfo = null;
		UnBindEvent();
	}

	private void UnBindEvent()
	{
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeS);
		EventSystem.UnBind(EventName.OnReSetGame, OnResetGame);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.UnBind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
	}

	private void OnWorldTimeS(int sNum)
	{
		if (Singleton<GDataManager>.Instance.playerData.gameTime > ExecutionInfo.endExecuteTimeStamp && !(FunTool.GetNpcData(ExecutionInfo.npcId).point != ExecutionInfo.executionPos))
		{
			KillNpc();
		}
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
		if (mapId == ExecutionInfo.mapId)
		{
			GenPrisonGuard(ExecutionInfo.executionPos);
		}
	}

	private void OnResetGame()
	{
		Clear();
	}

	private void KillNpc()
	{
		NPCData npcData = FunTool.GetNpcData(ExecutionInfo.npcId);
		npcData.StopAction(finish: false);
		npcData.Kill();
		foreach (NpcEntity prisonGuardNpcEntity in prisonGuardNpcEntityList)
		{
			Singleton<NpcManager>.Instance.DeleteNpcEntity(prisonGuardNpcEntity);
		}
		OnEnd();
	}

	private async void StartExecute()
	{
		Point entryPos = Singleton<GDataManager>.Instance.prisonDataDict[ExecutionInfo.prisonId].entryPos;
		Point executionPos = ExecutionInfo.executionPos;
		Point[] pointPaths = MapManager.Instance.RunToTileViewNpcEntity(entryPos, executionPos);
		if (pointPaths.Length == 0)
		{
			Debug.LogError($"前往法场的路线计算错误，路径点列表长度为0,,startPos:{entryPos},targetPos:{executionPos}");
			return;
		}
		GenPrisonGuard(entryPos);
		CancellationToken token = prisonGuardNpcEntityList[0].GetCancellationTokenOnDestroy();
		prisonGuardNpcEntityList[0].MovePath(pointPaths);
		await UniTask.Delay(500, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		NPCData npcData = FunTool.GetNpcData(ExecutionInfo.npcId);
		NpcEntity npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(npcData);
		npcData.StopAction(finish: false);
		npcEntity.MovePath(pointPaths, NpcMoveType.Walk, OnNpcStop);
		await UniTask.Delay(500, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		prisonGuardNpcEntityList[1].MovePath(pointPaths);
	}

	private void GenPrisonGuard(Point pos)
	{
		foreach (NPCData item2 in new List<NPCData>
		{
			GamePlaySingleton<PrisonManager>.Instance.GenPrisonGuardData().npcData,
			GamePlaySingleton<PrisonManager>.Instance.GenPrisonGuardData().npcData
		})
		{
			MakeNpcData data = new MakeNpcData
			{
				MyData = item2,
				targetTran = MapManager.Instance.tran_npcRoot,
				point = pos,
				myDirection = MyDirection.Down,
				mapId = ExecutionInfo.mapId,
				npcId_createType = "Captors_" + item2.id
			};
			NpcEntity item = Singleton<NpcManager>.Instance.MakeNpcEntity(data);
			prisonGuardNpcEntityList.Add(item);
		}
	}

	private void OnNpcStop()
	{
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		if (!CheckPlayerPos())
		{
			EventSystem.Bind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		}
	}

	private void OnPlayerSetPos(Point point)
	{
		CheckPlayerPos();
	}

	private bool CheckPlayerPos()
	{
		if (MapManager.Instance.GetCurrMapId() != ExecutionInfo.mapId)
		{
			return false;
		}
		if (!ExecutionInfo.executionPos.Equals(MapManager.Instance.Player.currentPoint))
		{
			return false;
		}
		ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.Prison);
		scriptTalkData.prisonTalkData = new PrisonTalkData(PrisonTalkData.Type.PlayerBreakExecution, 0, null, null, prisonGuardNpcEntityList);
		ScriptTalkData scriptTalkData2 = scriptTalkData;
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		NPCData npcData = FunTool.GetNpcData(ExecutionInfo.npcId);
		uI.m_npcTalk.SetUiData(npcData, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData2);
		OnEnd();
		return true;
	}
}
