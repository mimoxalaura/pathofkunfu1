using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using Cysharp.Threading.Tasks;
using GProject.Data;
using IEvent;
using UnityEngine;

public class PlayerDeathPenaltyExecutor
{
	private int prisonId;

	private List<int> npcIdList;

	private List<NPCData> prisonGuardNpcDataList;

	private int recordArrestNum;

	private List<NpcEntity> prisonGuardNpcEntityList;

	private int mapId;

	private bool isArrived;

	public PlayerDeathPenaltyExecutor(int prisonId, List<int> npcIdList, List<NPCData> prisonGuardNpcDataList, int recordArrestNum)
	{
		this.prisonId = prisonId;
		this.npcIdList = npcIdList;
		this.prisonGuardNpcDataList = prisonGuardNpcDataList;
		prisonGuardNpcEntityList = new List<NpcEntity>();
		this.recordArrestNum = recordArrestNum;
	}

	private void BindEvent()
	{
		EventSystem.Bind<bool>(EventName.WorldTimePause, OnWorldTimePause);
		EventSystem.Bind(EventName.StopRun, OnArrived);
		EventSystem.Bind(EventName.OnReSetGame, OnReSetGame);
	}

	private void UnBindEvent()
	{
		EventSystem.UnBind(EventName.StopRun, OnArrived);
		EventSystem.UnBind<bool>(EventName.WorldTimePause, OnWorldTimePause);
		EventSystem.UnBind(EventName.OnReSetGame, OnReSetGame);
	}

	private void OnReSetGame()
	{
		UnBindEvent();
	}

	public void StartExecute()
	{
		PrisonData prisonData = Singleton<GDataManager>.Instance.prisonDataDict[prisonId];
		MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[prisonId];
		mapId = mapConfig.归属父地图;
		Point pos = prisonData.entryPos;
		GameManager.Instance.GoToMapPos(mapConfig.归属父地图, pos.X, pos.Y, delegate
		{
			foreach (int npcId in npcIdList)
			{
				NPCData npcData = FunTool.GetNpcData(npcId);
				if (npcData.IsJuQing())
				{
					GamePlaySingleton<PrisonManager>.Instance.ReplaceNpcSkin(npcData);
				}
				npcData.SetPoint(pos, mapId, warpEntity: true);
			}
			Point executionGroundPos = prisonData.executionGroundPos;
			MoveToExecutionGround(executionGroundPos);
		}, showLoadingView: true);
	}

	private async void MoveToExecutionGround(Point targetPos)
	{
		MapManager.Instance.SetPauseRun();
		Point currentPoint = MapManager.Instance.Player.currentPoint;
		Point[] pointPaths = MapManager.Instance.RunToTileViewNpcEntity(currentPoint, targetPos);
		if (pointPaths.Length == 0)
		{
			Debug.LogError($"前往法场的路线计算错误，路径点列表长度为0,,startPos:{currentPoint},targetPos:{targetPos}");
			return;
		}
		GenPrisonGuard(currentPoint);
		CancellationToken token = MapManager.Instance.Player.GetCancellationTokenOnDestroy();
		await UniTask.Delay(2500, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		SyncSpeed();
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("MoveToExecutionGroundTips");
		UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
		prisonGuardNpcEntityList[0].MovePath(pointPaths);
		await UniTask.Delay(500, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		await NpcRunPath(pointPaths, token);
		MapManager.Instance.Player.CurrMoveHandleMode = RoleMoveHandleMode.ClickMove;
		MapManager.Instance.Player.SetPath(pointPaths, NpcMoveType.Walk);
		await UniTask.Delay(500, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		BindEvent();
		await UniTask.Delay(200, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		prisonGuardNpcEntityList[1].MovePath(pointPaths);
		async void SyncSpeed()
		{
			while (!isArrived)
			{
				foreach (NPCData prisonGuardNpcData in prisonGuardNpcDataList)
				{
					int playerWalkFrame = MapManager.Instance.Player.GetPlayerWalkFrame(NpcMoveType.Walk);
					prisonGuardNpcData.SetMoveType(NpcMoveType.Walk, playerWalkFrame);
				}
				foreach (int npcId in npcIdList)
				{
					NPCData npcData = FunTool.GetNpcData(npcId);
					int playerWalkFrame2 = MapManager.Instance.Player.GetPlayerWalkFrame(NpcMoveType.Walk);
					npcData.SetMoveType(NpcMoveType.Walk, playerWalkFrame2);
				}
				await UniTask.Yield(token);
			}
		}
	}

	private void GenPrisonGuard(Point pos)
	{
		foreach (NPCData prisonGuardNpcData in prisonGuardNpcDataList)
		{
			MakeNpcData data = new MakeNpcData
			{
				MyData = prisonGuardNpcData,
				targetTran = MapManager.Instance.tran_npcRoot,
				point = pos,
				myDirection = MyDirection.Down,
				mapId = mapId,
				npcId_createType = "Captors_" + prisonGuardNpcData.id
			};
			NpcEntity item = Singleton<NpcManager>.Instance.MakeNpcEntity(data);
			prisonGuardNpcEntityList.Add(item);
		}
	}

	private async UniTask NpcRunPath(Point[] pointPaths, CancellationToken token)
	{
		foreach (int npcId in npcIdList)
		{
			NPCData npcData = FunTool.GetNpcData(npcId);
			NpcEntity npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(npcData);
			npcData.StopAction(finish: false);
			npcEntity.MovePath(pointPaths);
			await UniTask.Delay(500, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		}
	}

	private void OnWorldTimePause(bool isPause)
	{
		if (!isPause)
		{
			Point executionGroundPos = Singleton<GDataManager>.Instance.prisonDataDict[prisonId].executionGroundPos;
			Point point = MapManager.Instance.Player.GetPoint();
			Point[] points = MapManager.Instance.RunToTileViewNpcEntity(point, executionGroundPos);
			MapManager.Instance.Player.CurrMoveHandleMode = RoleMoveHandleMode.ClickMove;
			MapManager.Instance.Player.SetPath(points, NpcMoveType.Walk);
		}
		else
		{
			MapManager.Instance.Player.StopMove();
		}
	}

	private async void OnArrived()
	{
		Point executionGroundPos = Singleton<GDataManager>.Instance.prisonDataDict[prisonId].executionGroundPos;
		if (MapManager.Instance.Player.GetPoint() != executionGroundPos)
		{
			DeBugHelper.Log("玩家被意外停下", "red");
			return;
		}
		UnBindEvent();
		isArrived = true;
		CancellationToken cancellationTokenOnDestroy = MapManager.Instance.Player.GetCancellationTokenOnDestroy();
		await UniTask.Delay(500, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationTokenOnDestroy);
		MapManager.Instance.ResumeRun();
		ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.Prison);
		scriptTalkData.prisonTalkData = new PrisonTalkData(PrisonTalkData.Type.BeforeExecution, 0, null, npcIdList, prisonGuardNpcEntityList, null, recordArrestNum);
		ScriptTalkData scriptTalkData2 = scriptTalkData;
		UIManager.Instance.GetUI<UIMain>().m_npcTalk.SetUiData(prisonGuardNpcDataList[0], null, isYeWaiBoss: false, captors: false, 0, scriptTalkData2);
	}
}
