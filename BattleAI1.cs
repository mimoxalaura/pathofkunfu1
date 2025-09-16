using System;
using System.Collections.Generic;
using ActionFrame.Runtime;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using GProject.Data;
using IEvent;
using UnityEngine;

[TaskCategory("GProjectAI")]
public class BattleAI1 : BehaviorDesigner.Runtime.Tasks.Action
{
	public enum BattleAttackSequence
	{
		SkillFirst,
		AttackNormal,
		SkillSecond,
		AtkFlySkill,
		AtttakSkill,
		ShanbiSkill,
		Max
	}

	public enum BattleStatus
	{
		None,
		ExcuteState,
		WaitToIdle,
		WaitTime,
		MoveToTarget,
		FindATarget,
		KeepSafeDistance
	}

	private enum ChaseDirection
	{
		None,
		Left,
		Right
	}

	public SharedTransform targetValue;

	private TaskStatus taskStatus;

	public SharedString sharedStr;

	public MoveType moveType;

	private ESkeletonAnimation hero;

	private Transform _transform;

	private ESkeletonAnimation enemy;

	private float ScaleX;

	private float attackDistance;

	private string aiName = "AI_Jian_1";

	private BattleAIData battleAIData;

	private BattleAILevel BattleAILevel = BattleAILevel.初级;

	private BattleAttackSequence battleAttackSequence;

	private BattleAIStatus battleAIStatus;

	public int atkDesire = 50;

	public float moveTime = 5f;

	public int 格挡欲望;

	public int 闪避欲望 = 100;

	public int 弹反欲望 = 100;

	private BattleStateData battleStateDataGeDang;

	private BattleStateData battleStateDataShanBi;

	public static float distanceZhuiJiYouZou = 10.6f;

	public static float sqrDistanceZhuiJiYouZou = distanceZhuiJiYouZou * distanceZhuiJiYouZou;

	private float minDistanceYouZou = 2f;

	private float maxDistanceYouZou = 8f;

	private float halfDistanceYouZou = 5f;

	private float addGedangTime = 1f;

	private bool isAIStatusOnlyAttack;

	private int randomNum = -1;

	private float atkDistance;

	private BattleAIStatus battleAIStatusRemoveOnLateUpdate;

	private int attackIndex;

	private string currentStateName;

	private BattleStatus battleStatus = BattleStatus.ExcuteState;

	private int tempInt;

	private int tempInt2;

	private int tempInt3;

	private float targetPosX;

	private float targetPosY;

	private static Vector3 minPos;

	private static Vector3 maxPos;

	private bool hasSetPosMinAndMax;

	private BattleStateData _battleStateData;

	private InputEventType inputEventType;

	private float waitTime;

	private Vector3 pos;

	private Vector3 posTarget;

	private Vector3 posTargetChange;

	private Vector3 posTargetKeepDistance = Vector3.zero;

	private float x;

	private float y;

	private float minDistance = 0.2f;

	private float changeTargetPosTime = 0.2f;

	private float currentChangeTargetPosTime = 1f;

	private float tempFloat;

	private float tempFloat2;

	private float myMoveTime;

	private bool needChangeInput = true;

	private float yAttackDistance = 0.2f;

	private float offsetAtk;

	private Vector3 posCanWalkPre;

	private bool hasSetPosCanWalkPre;

	private float SetTargetTime2;

	private float moveX;

	private float posXEnemy;

	private float moveXSave;

	private bool hasSetTargetAgent;

	private Vector3 posTargetAgent;

	private float SetTargetTime;

	private ChaseDirection chaseDirection;

	private List<BattleStateData> tempListBattleStateData = new List<BattleStateData>(10);

	private int guaranteeCount;

	private int currentCount;

	public override void OnStart()
	{
		base.OnStart();
		if (!(_transform != null))
		{
			_transform = transform;
			hero = _transform.GetComponentInChildren<ESkeletonAnimation>();
			BattleData battleData = hero.battleDataBehaviour.battleData;
			atkDesire = battleData.攻击欲望;
			moveTime = battleData.游走时间;
			WuqiTypeData wuqiTypeData = Singleton<GDataManager>.Instance.GetWuqiTypeData(battleData.武器类型Id);
			if (wuqiTypeData != null)
			{
				minDistanceYouZou = wuqiTypeData.minDistanceYouZou;
				maxDistanceYouZou = wuqiTypeData.maxDistanceYouZou;
				halfDistanceYouZou = minDistanceYouZou + (maxDistanceYouZou - minDistanceYouZou) * 0.5f;
			}
			格挡欲望 = battleData.格挡欲望;
			闪避欲望 = battleData.闪避欲望;
			弹反欲望 = battleData.弹反欲望;
			ScaleX = Mathf.Abs(hero.skeleton.ScaleX);
			InitBattleAIData();
			posTargetAgent = hero._transform.position;
			InitBattleStateDataCommon(needReset: true);
			EventSystem.Bind<ESkeletonAnimation, BattleStateData, bool>(EventName.OnReadyAttack, OnReadyAttack);
			EventSystem.Bind<ESkeletonAnimation, ESkeletonAnimation, bool>(EventName.OnAttackedEnemy, OnAttackedEnemy);
			EventSystem.Bind<ESkeletonAnimation, BattleAIStatus>(EventName.RemoveAIStatus, OnRemoveAIStatus);
			EventSystem.Bind<ESkeletonAnimation, BattleAIStatus>(EventName.SetAIStatus, OnSetAIStatus);
		}
	}

	private void InitBattleStateDataCommon(bool needReset)
	{
		if (needReset || battleStateDataGeDang == null || battleStateDataShanBi == null)
		{
			battleStateDataGeDang = Singleton<GDataManager>.Instance.GetBattleStateDataByName(hero.DefaultState.GetAnimationNamePrefix() + AnimationStatusCN.格挡);
			battleStateDataShanBi = Singleton<GDataManager>.Instance.GetBattleStateDataByName(hero.DefaultState.GetAnimationNamePrefix() + AnimationStatusCN.闪避);
		}
	}

	public override void OnEnd()
	{
		base.OnEnd();
		battleStateDataGeDang = null;
		battleStateDataShanBi = null;
		EventSystem.UnBind<ESkeletonAnimation, BattleStateData, bool>(EventName.OnReadyAttack, OnReadyAttack);
		EventSystem.UnBind<ESkeletonAnimation, ESkeletonAnimation, bool>(EventName.OnAttackedEnemy, OnAttackedEnemy);
		EventSystem.UnBind<ESkeletonAnimation, BattleAIStatus>(EventName.RemoveAIStatus, OnRemoveAIStatus);
		EventSystem.UnBind<ESkeletonAnimation, BattleAIStatus>(EventName.SetAIStatus, OnSetAIStatus);
	}

	private void OnSetAIStatus(ESkeletonAnimation monster, BattleAIStatus aiStatus)
	{
		if (monster == hero)
		{
			SetBattleAIStatus(aiStatus);
		}
	}

	private void OnAttackedEnemy(ESkeletonAnimation attacker, ESkeletonAnimation hurter, bool isFlyItemAttack)
	{
		if (!(hero != hurter) && !(hero == null) && !hero.IsDead())
		{
			OnReadyAttack(attacker, null, wasSureAttack: true, isFlyItemAttack);
		}
	}

	private void OnHurted(ESkeletonAnimation monster, ESkeletonAnimation enemy, int attackValue)
	{
		if (!(hero != monster))
		{
			SetBattleAIStatus(BattleAIStatus.None);
			myMoveTime = 0f;
			waitTime = 0f;
		}
	}

	private void OnReadyAttack(ESkeletonAnimation monster, BattleStateData battleStateData, bool wasSureAttack)
	{
		OnReadyAttack(monster, battleStateData, wasSureAttack, isFlyItemAttack: false);
	}

	private void OnReadyAttack(ESkeletonAnimation monster, BattleStateData battleStateData, bool wasSureAttack, bool isFlyItemAttack = false)
	{
		if (hero == null || hero.IsDead() || monster == null || monster.IsPlayerSide == hero.IsPlayerSide)
		{
			return;
		}
		isAIStatusOnlyAttack = IsOnlyBattleAIStatus(BattleAIStatus.攻击);
		if ((!isAIStatusOnlyAttack && !IsOnlyBattleAIStatus(BattleAIStatus.游走)) || hero.IsNoInGround())
		{
			return;
		}
		if (!wasSureAttack && battleStateData != null)
		{
			if (!wasSureAttack && isAIStatusOnlyAttack && !hero.IsIdleOrRun() && (Singleton<GDataManager>.Instance.playerData.gameLv <= 0 || !hero.IsA1ForwardFrame()))
			{
				return;
			}
			Vector3 position = hero._transParent.position;
			Vector3 position2 = monster._transParent.position;
			if (Mathf.Abs(position.y - position2.y) > 0.8f)
			{
				return;
			}
			atkDistance = battleStateData.atkDistance + 0.5f;
			if (Mathf.Abs(position.x - position2.x) > atkDistance)
			{
				return;
			}
			if (hero.skeleton.ScaleX > 0f)
			{
				if (position2.x - position.x > atkDistance)
				{
					return;
				}
			}
			else if (position.x - position2.x > atkDistance)
			{
				return;
			}
		}
		InitBattleStateDataCommon(needReset: false);
		GameManager.Instance.AddSeedRandom();
		if (randomNum < 0)
		{
			randomNum = UnityEngine.Random.Range(0, 100);
		}
		if (randomNum < 50)
		{
			tempInt = UnityEngine.Random.Range(50, 100);
		}
		else
		{
			tempInt = UnityEngine.Random.Range(0, 50);
		}
		randomNum = tempInt;
		tempInt2 = (isAIStatusOnlyAttack ? ((int)((float)格挡欲望 * 0.8f)) : 格挡欲望);
		tempInt2 += (hero.battleDataBehaviour.battleData.境界等级 - monster.battleDataBehaviour.battleData.境界等级) * 3;
		tempInt2 = Mathf.Max(0, tempInt2);
		if (tempInt2 > tempInt && !IsCannotUseBattleStateName(battleStateDataGeDang))
		{
			if (isAIStatusOnlyAttack)
			{
				SetBattleAIStatus(BattleAIStatus.格挡);
			}
			else
			{
				SetBattleAIStatus((BattleAIStatus)6);
			}
			if (myMoveTime < addGedangTime)
			{
				myMoveTime += addGedangTime;
			}
			if (isAIStatusOnlyAttack)
			{
				myMoveTime = addGedangTime;
			}
			FaceToTarget(monster);
			return;
		}
		tempInt2 += (isAIStatusOnlyAttack ? ((int)((float)闪避欲望 * 0.8f)) : 闪避欲望);
		if (闪避欲望 > 0 && tempInt2 > tempInt && !IsCannotUseBattleStateName(battleStateDataShanBi))
		{
			if (isAIStatusOnlyAttack)
			{
				SetBattleAIStatus(BattleAIStatus.后跳);
			}
			else
			{
				SetBattleAIStatus((BattleAIStatus)10);
			}
		}
		else
		{
			if (弹反欲望 == 0)
			{
				return;
			}
			tempInt3 = (isAIStatusOnlyAttack ? ((int)((float)弹反欲望 * 0.8f)) : 弹反欲望);
			tempInt3 += (hero.battleDataBehaviour.battleData.境界等级 - monster.battleDataBehaviour.battleData.境界等级) * 5;
			tempInt3 = Mathf.Max(0, tempInt3);
			tempInt2 += tempInt3;
			if (弹反欲望 > 0 && tempInt2 > tempInt && !IsCannotUseBattleStateName(battleStateDataGeDang))
			{
				if (monster.IsSkillAttack())
				{
					isFlyItemAttack = true;
				}
				if (isAIStatusOnlyAttack)
				{
					SetBattleAIStatus(isFlyItemAttack ? BattleAIStatus.格挡 : BattleAIStatus.弹反);
				}
				else
				{
					SetBattleAIStatus(isFlyItemAttack ? ((BattleAIStatus)6) : ((BattleAIStatus)18));
				}
				FaceToTarget(monster);
			}
		}
	}

	private void FaceToTarget(ESkeletonAnimation monster = null)
	{
		if (monster == null)
		{
			if (hero.IsIdleOrRun())
			{
				hero.skeleton.ScaleX = ((pos.x > posTarget.x) ? (0f - ScaleX) : ScaleX);
			}
		}
		else
		{
			Vector3 position = monster._transParent.position;
			hero.skeleton.ScaleX = ((pos.x > position.x) ? (0f - ScaleX) : ScaleX);
		}
	}

	private void OnRemoveAIStatus(ESkeletonAnimation monster, BattleAIStatus aiStatus)
	{
		if (monster == hero)
		{
			battleAIStatusRemoveOnLateUpdate |= aiStatus;
			if ((battleAIStatusRemoveOnLateUpdate & BattleAIStatus.后跳) == BattleAIStatus.后跳)
			{
				RemoveBattleAIStatus(BattleAIStatus.后跳);
			}
			if ((battleAIStatusRemoveOnLateUpdate & BattleAIStatus.格挡) == BattleAIStatus.格挡)
			{
				RemoveBattleAIStatus(BattleAIStatus.格挡);
			}
			if ((battleAIStatusRemoveOnLateUpdate & BattleAIStatus.弹反) == BattleAIStatus.弹反)
			{
				ChangeStatusToAttack();
			}
			battleAIStatusRemoveOnLateUpdate = BattleAIStatus.None;
		}
	}

	public override void OnLateUpdate()
	{
		base.OnLateUpdate();
		_ = battleAIStatusRemoveOnLateUpdate;
	}

	private void InitBattleAIData()
	{
		if (hero.battleDataBehaviour == null || hero.battleDataBehaviour.battleData == null)
		{
			return;
		}
		aiName = hero.battleDataBehaviour.battleData.GetAIName();
		if (aiName != null)
		{
			battleAIData = Singleton<GDataManager>.Instance.GetBattleAIDataByName(aiName);
			if (battleAIData != null)
			{
				BattleAILevel = battleAIData.GetBattleAILevel();
			}
		}
	}

	public bool IsCannotUseBattleStateName(BattleStateData battleStateData)
	{
		if (battleStateData == null)
		{
			return true;
		}
		BattleSkillData battleSkillData = null;
		if (battleStateData != null)
		{
			battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByStateName(battleStateData.name);
		}
		if (battleSkillData != null && !battleSkillData.name.StartsWith('9'))
		{
			if (!(hero.battleDataBehaviour != null) || hero.battleDataBehaviour.battleData == null || hero.battleDataBehaviour.battleData.listCW == null)
			{
				return true;
			}
			if (!hero.battleDataBehaviour.battleData.listCW.Contains(battleSkillData.name))
			{
				return true;
			}
		}
		if (!hero.IsStateOnCD(battleStateData.name) && hero.CanUseSkillPoint(battleStateData.name, showTip: false))
		{
			return !hero.CanUseTili(battleStateData.costTili, showTip: false);
		}
		return true;
	}

	public BattleStateData GetBattleStateData()
	{
		if (battleStatus == BattleStatus.WaitTime)
		{
			return null;
		}
		BattleStateData battleStateData = null;
		if (battleAIData == null)
		{
			return battleStateData;
		}
		switch (battleAttackSequence)
		{
		case BattleAttackSequence.SkillFirst:
			if (!string.IsNullOrWhiteSpace(battleAIData.skillFirst))
			{
				battleStateData = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleAIData.skillFirst);
			}
			attackIndex = 0;
			switch (BattleAILevel)
			{
			case BattleAILevel.中级:
				battleAttackSequence = BattleAttackSequence.AttackNormal;
				break;
			case BattleAILevel.初级:
				battleAttackSequence = BattleAttackSequence.AttackNormal;
				battleStateData = null;
				break;
			default:
				AddBattleAttackSequence();
				break;
			}
			if (IsCannotUseBattleStateName(battleStateData))
			{
				return GetBattleStateData();
			}
			break;
		case BattleAttackSequence.AttackNormal:
		{
			List<string> listAttackCommomd = battleAIData.GetListAttackCommomd();
			if (attackIndex < 0)
			{
				attackIndex = 0;
			}
			if (attackIndex < listAttackCommomd.Count)
			{
				battleStateData = Singleton<GDataManager>.Instance.GetBattleStateDataByName(listAttackCommomd[attackIndex]);
				attackIndex++;
				battleStatus = BattleStatus.WaitTime;
				waitTime = Time.time + battleAIData.attackTime;
				return battleStateData;
			}
			if (attackIndex == listAttackCommomd.Count)
			{
				attackIndex++;
				battleStatus = BattleStatus.WaitTime;
				waitTime = Time.time + 1f;
				break;
			}
			battleStatus = BattleStatus.ExcuteState;
			BattleAILevel battleAILevel = BattleAILevel;
			if ((uint)(battleAILevel - 2) <= 1u)
			{
				battleAttackSequence = BattleAttackSequence.AtttakSkill;
			}
			else
			{
				AddBattleAttackSequence();
			}
			return GetBattleStateData();
		}
		case BattleAttackSequence.SkillSecond:
			if (!string.IsNullOrWhiteSpace(battleAIData.skillSecond))
			{
				battleStateData = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleAIData.skillSecond);
			}
			AddBattleAttackSequence();
			if (IsCannotUseBattleStateName(battleStateData))
			{
				return GetBattleStateData();
			}
			break;
		case BattleAttackSequence.AtkFlySkill:
			if (!string.IsNullOrWhiteSpace(battleAIData.atkFlySkill))
			{
				battleStateData = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleAIData.atkFlySkill);
			}
			AddBattleAttackSequence();
			if (IsCannotUseBattleStateName(battleStateData))
			{
				return GetBattleStateData();
			}
			break;
		case BattleAttackSequence.AtttakSkill:
		{
			battleStateData = RandomOneAttackSkill();
			BattleAILevel battleAILevel = BattleAILevel;
			if ((uint)(battleAILevel - 2) <= 1u)
			{
				if (IsCannotUseBattleStateName(battleStateData))
				{
					AddBattleAttackSequence();
					return GetBattleStateData();
				}
			}
			else
			{
				AddBattleAttackSequence();
			}
			if (IsCannotUseBattleStateName(battleStateData))
			{
				return GetBattleStateData();
			}
			battleStatus = BattleStatus.WaitTime;
			waitTime = Time.time + battleAIData.atkWaitTime + 1f;
			break;
		}
		case BattleAttackSequence.ShanbiSkill:
			battleStateData = null;
			AddBattleAttackSequence();
			return GetBattleStateData();
		case BattleAttackSequence.Max:
			battleStateData = null;
			SetBattleAIStatus(BattleAIStatus.None);
			break;
		}
		return battleStateData;
	}

	public void SetPosMinAndMax()
	{
		if (!hasSetPosMinAndMax)
		{
			hasSetPosMinAndMax = true;
			minPos = BattleARPG.Instance.transMinTarget.position;
			maxPos = BattleARPG.Instance.transMaxTarget.position;
		}
	}

	public void AddBattleAttackSequence()
	{
		battleAttackSequence++;
	}

	public void SetInputEvent(BattleStateData battleStateData)
	{
		if (battleStateData != null)
		{
			if (Enum.TryParse<InputEventType>(battleStateData.cmd, out inputEventType))
			{
				InputEventCache.EventType |= inputEventType;
				hero.AttachMoveSpeed(Vector2.zero);
			}
			if (InputEventCache.IsSkllInput())
			{
				hero.skillStateName = battleStateData.name;
			}
		}
	}

	public override TaskStatus OnUpdate()
	{
		if (hero == null || hero.battleDataBehaviour == null)
		{
			return TaskStatus.Running;
		}
		if (hero.IsDead() || hero.IsShouJi())
		{
			SetBattleAIStatus(BattleAIStatus.None);
			myMoveTime = 0f;
			waitTime = 0f;
			return TaskStatus.Running;
		}
		if (hero.PolyNavAgent != null && hero.PolyNavAgent.currentSpeed > float.Epsilon && !hero.IsYouZou() && !hero.IsRun())
		{
			if (IsHasBattleAIStatus(BattleAIStatus.游走))
			{
				InputMoveAround();
			}
			else
			{
				InputEventCache.EventType |= InputEventType.Run;
			}
		}
		if (hero.StopMoveAITime > float.Epsilon)
		{
			StopRun(mustStop: true);
			hero.StopMoveAITime -= hero.FrameTime;
			return TaskStatus.Running;
		}
		if (battleAIData == null)
		{
			return TaskStatus.Running;
		}
		if (hero.IsNoInGround())
		{
			return TaskStatus.Running;
		}
		if (hero.battleDataBehaviour.battleData.IsBoss && hero.HasBuff<BossLookBuff>())
		{
			return TaskStatus.Running;
		}
		if ((enemy == null || enemy.IsDead() || enemy.IsPause) && BattleARPG.Instance != null)
		{
			enemy = BattleARPG.Instance.FindAEnemy(hero);
			if (enemy != null)
			{
				_ = enemy.IsPlayerSide;
			}
		}
		if (enemy == null)
		{
			return TaskStatus.Running;
		}
		if (hero.IsShouJi() || hero.IsFuKong() || hero.IsDead())
		{
			StopRun();
			InputEventCache.EventType = InputEventType.None;
			return TaskStatus.Running;
		}
		pos = _transform.position;
		posTarget = enemy._transParent.position;
		if (_battleStateData == null)
		{
			if (battleStatus == BattleStatus.WaitTime && !hero.IsIdle() && waitTime > Time.time)
			{
				InputEventCache.EventType |= InputEventType.Idle;
				return TaskStatus.Running;
			}
			if (battleAIStatus == BattleAIStatus.None)
			{
				tempInt = UnityEngine.Random.Range(1, 100);
				if (atkDesire >= tempInt && BattleARPG.Instance.CanEntryAttackState(hero.IsPlayerSide))
				{
					ChangeStatusToAttack();
				}
				else
				{
					ChangeStatusToMoveRound();
				}
			}
			if (IsHasBattleAIStatus(BattleAIStatus.游走))
			{
				if (myMoveTime <= float.Epsilon)
				{
					StopRun(mustStop: true);
					SetBattleAIStatus(BattleAIStatus.None);
				}
				else
				{
					myMoveTime -= hero.FrameTime;
					if (battleAIStatus == BattleAIStatus.游走)
					{
						currentStateName = hero.GetCurrentStateName();
						if (currentStateName != null && (currentStateName.Contains("/Idle", StringComparison.OrdinalIgnoreCase) || currentStateName.Contains("/游走", StringComparison.OrdinalIgnoreCase) || currentStateName.EndsWith("/Run", StringComparison.OrdinalIgnoreCase)))
						{
							if (Mathf.Abs(posTarget.x - pos.x) >= maxDistanceYouZou && !hero.CurrentState.StateName.Contains("游走"))
							{
								MoveToTargetByAgent(posTarget, 2f);
							}
							else
							{
								if (enemy != null)
								{
									FaceToTarget(enemy);
								}
								else if (!hero.IsPlayerSide)
								{
									FaceToTarget(BattleARPG.Instance._hero);
								}
								MoveToPlayerAround(isUpdateInput: true);
								needChangeInput = false;
							}
						}
						else
						{
							StopRun(mustStop: true);
						}
					}
					CheckStatus(isOnAttack: false);
				}
				return TaskStatus.Running;
			}
			if (CheckStatus(isOnAttack: true))
			{
				return TaskStatus.Running;
			}
		}
		if (!IsHasBattleAIStatus(BattleAIStatus.攻击))
		{
			_battleStateData = null;
			return TaskStatus.Running;
		}
		currentStateName = hero.GetCurrentStateName();
		if (_battleStateData != null && currentStateName.StartsWith(_battleStateData.name, StringComparison.CurrentCultureIgnoreCase))
		{
			_battleStateData = null;
			return TaskStatus.Running;
		}
		if (currentChangeTargetPosTime > changeTargetPosTime)
		{
			currentChangeTargetPosTime = 0f;
			posTargetChange = posTarget;
		}
		else
		{
			currentChangeTargetPosTime += hero.FrameTime;
		}
		if (battleStatus == BattleStatus.KeepSafeDistance)
		{
			if ((posTargetKeepDistance - pos).magnitude > minDistance)
			{
				MoveToTargetByAgent(posTargetKeepDistance);
				return TaskStatus.Running;
			}
			battleStatus = BattleStatus.ExcuteState;
			_battleStateData = GetBattleStateData();
		}
		if (_battleStateData == null && battleStatus == BattleStatus.WaitTime && Time.time - waitTime > float.Epsilon)
		{
			battleStatus = BattleStatus.ExcuteState;
			_battleStateData = GetBattleStateData();
		}
		if (battleAIData != null)
		{
			string listenSkill = battleAIData.GetListenSkill(currentStateName);
			if (listenSkill != null)
			{
				BattleStateData battleStateDataByName = Singleton<GDataManager>.Instance.GetBattleStateDataByName(listenSkill);
				if (battleStateDataByName != null)
				{
					SetInputEvent(battleStateDataByName);
					return TaskStatus.Running;
				}
			}
		}
		if (_battleStateData == null && hero.IsIdle())
		{
			_battleStateData = GetBattleStateData();
		}
		if (_battleStateData != null)
		{
			if (IsCanUseStateData(_battleStateData) || (battleAttackSequence == BattleAttackSequence.AttackNormal && attackIndex > 1))
			{
				StopRun(mustStop: true);
				if (battleAttackSequence == BattleAttackSequence.AttackNormal)
				{
					if (attackIndex == 1)
					{
						FaceToTarget();
					}
				}
				else
				{
					FaceToTarget();
				}
				SetInputEvent(_battleStateData);
				_battleStateData = null;
			}
			else
			{
				if (battleAttackSequence == BattleAttackSequence.AttackNormal)
				{
					attackIndex--;
				}
				MoveToTargetByAgent(posTargetChange, _battleStateData.atkDistance - 0.2f);
			}
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	private bool CheckStatus(bool isOnAttack)
	{
		if (IsHasBattleAIStatus(BattleAIStatus.后跳))
		{
			StopRun();
			InputEventCache.EventType |= InputEventType.ShanBi;
			RemoveBattleAIStatus(BattleAIStatus.后跳);
			if (isOnAttack)
			{
				SetBattleAIStatus(BattleAIStatus.None);
				return true;
			}
		}
		if (IsHasBattleAIStatus(BattleAIStatus.弹反))
		{
			StopRun();
			InputEventCache.EventType |= InputEventType.Gedang;
			if (isOnAttack)
			{
				return true;
			}
		}
		if (IsHasBattleAIStatus(BattleAIStatus.格挡))
		{
			StopRun();
			InputEventCache.EventType |= InputEventType.Gedang;
			hero.PlayAnimationGeDanging();
			if (isOnAttack)
			{
				return true;
			}
		}
		return false;
	}

	private void ChangeStatusToAttack()
	{
		StopRun(mustStop: true);
		SetBattleAIStatus(BattleAIStatus.攻击);
		battleAttackSequence = BattleAttackSequence.SkillFirst;
		EventSystem.Fire(EventName.EntryAttackState, hero);
	}

	private void ChangeStatusToMoveRound()
	{
		if (battleAIStatus == BattleAIStatus.None || IsHasBattleAIStatus(BattleAIStatus.攻击))
		{
			EventSystem.Fire(EventName.ExitAttackState, hero);
		}
		needChangeInput = true;
		StopRun(mustStop: true);
		SetBattleAIStatus(BattleAIStatus.游走);
		myMoveTime = moveTime;
	}

	private void StopRun(bool mustStop = false)
	{
		if (mustStop || hasSetTargetAgent)
		{
			hasSetTargetAgent = false;
			hero.StopMoveAgent();
			InputEventCache.EventType |= InputEventType.Idle;
		}
	}

	private bool IsCanUseStateData(BattleStateData battleStateData)
	{
		if (battleStateData == null)
		{
			return false;
		}
		if (battleStateData.atkDistance < float.Epsilon)
		{
			return true;
		}
		if (Mathf.Abs(pos.y - posTarget.y) > yAttackDistance)
		{
			return false;
		}
		if (Mathf.Abs(pos.x - posTarget.x) - offsetAtk <= battleStateData.atkDistance)
		{
			return true;
		}
		return false;
	}

	private void ResetPos()
	{
		if (!hero.CanMoveToPos(hero._transParent.position))
		{
			if (hasSetPosCanWalkPre)
			{
				hero._transParent.position = posCanWalkPre;
			}
			else if (enemy != null && hero.CanMoveToPos(enemy._transParent.position))
			{
				hero._transParent.position = enemy._transParent.position;
			}
			else
			{
				hero._transParent.position = BattleARPG.Instance._hero._transParent.position;
			}
		}
		else
		{
			hasSetPosCanWalkPre = true;
			posCanWalkPre = hero._transParent.position;
		}
	}

	private void MoveToPlayerAround(bool isUpdateInput = false, bool isToPlayerPos = false)
	{
		ResetPos();
		if (!hero.IsIdleOrRun())
		{
			StopRun(mustStop: true);
			return;
		}
		if (!needChangeInput && SetTargetTime2 > Time.time)
		{
			if (hero.PolyNavAgent.currentSpeed > float.Epsilon && !hero.IsYouZou())
			{
				InputMoveAround();
			}
			return;
		}
		SetTargetTime2 = Time.time + UnityEngine.Random.Range(0.1f, 0.3f);
		pos = _transform.position;
		if (hero.PolyNavAgent != null && hero.PolyNavAgent.currentSpeed > float.Epsilon)
		{
			if (!hero.IsYouZou())
			{
				InputMoveAround();
			}
			return;
		}
		if (!hero.IsYouZou())
		{
			InputMoveAround();
		}
		if (!(enemy != null))
		{
			return;
		}
		if (isToPlayerPos)
		{
			posTarget = enemy._transParent.position;
		}
		else
		{
			posXEnemy = enemy._transParent.position.x;
			tempFloat = pos.x - posXEnemy;
			moveXSave = moveX;
			SetYouZouX();
			tempFloat2 = tempFloat + posXEnemy;
			if (tempFloat2 > BattleARPG.Instance.maxX || tempFloat2 < BattleARPG.Instance.minX)
			{
				tempFloat *= -1f;
				moveX = moveXSave;
				SetYouZouX();
			}
			tempFloat2 = UnityEngine.Random.Range(-1f, 1f);
			if (tempFloat2 < float.Epsilon)
			{
				tempFloat2 = UnityEngine.Random.Range(-2f, -0.5f);
			}
			else
			{
				tempFloat2 = UnityEngine.Random.Range(0.5f, 2f);
			}
			posTarget = enemy._transParent.position + new Vector3(tempFloat, tempFloat2, 0f);
			if (!hero.CanMoveToPos(posTarget))
			{
				hero.DelayDoSomething(hero.FrameTime, delegate
				{
					MoveToPlayerAround(isUpdateInput, isToPlayerPos);
				});
				return;
			}
		}
		InputMoveAround();
		hasSetTargetAgent = true;
		hero.PolyNavAgent.maxSpeed = hero.GetMoveSpeed() * 2f;
		hero.PolyNavAgent.IsMoveRound = true;
		hero.PolyNavAgent.SetDestination(posTarget, delegate(bool success)
		{
			hasSetTargetAgent = false;
			hero.AttachMoveSpeed(Vector2.zero);
			if (!success)
			{
				MoveToPlayerAround(isUpdateInput: true, isToPlayerPos: true);
			}
		});
	}

	private void SetYouZouX()
	{
		if (tempFloat < float.Epsilon)
		{
			if (Mathf.Abs(moveX) > float.Epsilon)
			{
				if (moveX < 0f - halfDistanceYouZou)
				{
					tempFloat = UnityEngine.Random.Range(0f - halfDistanceYouZou + 0.5f, 0f - minDistanceYouZou);
				}
				else
				{
					tempFloat = UnityEngine.Random.Range(0f - maxDistanceYouZou, 0f - halfDistanceYouZou - 0.5f);
				}
				moveX = tempFloat;
			}
			else
			{
				tempFloat = UnityEngine.Random.Range(0f - maxDistanceYouZou, 0f - minDistanceYouZou);
				moveX = tempFloat;
			}
		}
		else if (Mathf.Abs(moveX) > float.Epsilon)
		{
			if (moveX > halfDistanceYouZou)
			{
				tempFloat = UnityEngine.Random.Range(minDistanceYouZou, halfDistanceYouZou - 0.5f);
			}
			else
			{
				tempFloat = UnityEngine.Random.Range(halfDistanceYouZou + 0.5f, maxDistanceYouZou);
			}
			moveX = tempFloat;
		}
		else
		{
			tempFloat = UnityEngine.Random.Range(minDistanceYouZou, maxDistanceYouZou);
			moveX = tempFloat;
		}
	}

	private void InputMoveAround()
	{
		tempFloat = ((pos.x > enemy._transParent.position.x) ? (0f - ScaleX) : ScaleX);
		hero.skeleton.ScaleX = tempFloat;
		if (tempFloat > 0f)
		{
			if (posTarget.x > pos.x)
			{
				InputEventCache.EventType |= InputEventType.MoveAround;
			}
			else
			{
				InputEventCache.EventType |= InputEventType.MoveAround2;
			}
		}
		else if (posTarget.x > pos.x)
		{
			InputEventCache.EventType |= InputEventType.MoveAround2;
		}
		else
		{
			InputEventCache.EventType |= InputEventType.MoveAround;
		}
	}

	private void MoveToTargetByAgent(Vector3 posTarget, float keepDistance = 0f)
	{
		if (keepDistance < 0f)
		{
			keepDistance = 0f;
		}
		ResetPos();
		if (!hero.IsIdleOrRun())
		{
			StopRun(mustStop: true);
			return;
		}
		needChangeInput = true;
		if (hero.PolyNavAgent != null)
		{
			hero.PolyNavAgent.IsMoveRound = false;
			if (hero.PolyNavAgent.currentSpeed > float.Epsilon)
			{
				InputEventCache.EventType |= InputEventType.Run;
			}
		}
		FaceToTarget();
		if (SetTargetTime > Time.time)
		{
			return;
		}
		SetTargetTime = Time.time + UnityEngine.Random.Range(0.15f, 0.3f);
		hasSetTargetAgent = true;
		hero.hasTargetPos = true;
		posTargetAgent = posTarget;
		hero.posTarget = posTarget;
		tempFloat = Mathf.Abs(posTargetAgent.x - pos.x);
		tempFloat2 = posTargetAgent.y;
		if (tempFloat > keepDistance)
		{
			if (posTargetAgent.x - pos.x > 0f)
			{
				tempFloat = posTargetAgent.x - keepDistance * UnityEngine.Random.Range(0.7f, 0.9f) + 1f;
				chaseDirection = ChaseDirection.Right;
			}
			else
			{
				tempFloat = posTargetAgent.x + keepDistance * UnityEngine.Random.Range(0.7f, 0.9f) - 1f;
				chaseDirection = ChaseDirection.Left;
			}
			tempFloat2 = posTargetAgent.y + 0.00123f;
		}
		else
		{
			tempFloat = pos.x;
			tempFloat2 = UnityEngine.Random.Range(-0.5f, 0.5f) + posTargetAgent.y;
			chaseDirection = ChaseDirection.None;
		}
		posTargetAgent.Set(tempFloat, tempFloat2, posTargetAgent.z);
		if (!hero.CanMoveToPos(posTargetAgent) && enemy != null)
		{
			posTargetAgent = enemy.transform.parent.position;
		}
		hero.PolyNavAgent.maxSpeed = hero.GetMoveSpeed() * 4f;
		hero.MoveAgent(posTargetAgent, delegate
		{
			hasSetTargetAgent = false;
			SetTargetTime = 0f;
			hero.AttachMoveSpeed(Vector2.zero);
			chaseDirection = ChaseDirection.None;
		});
	}

	private TaskStatus KeepSafeDistanceToTarget()
	{
		return TaskStatus.Failure;
	}

	private TaskStatus UseSkillFirst()
	{
		return TaskStatus.Failure;
	}

	private TaskStatus UseSkillSecond()
	{
		return TaskStatus.Failure;
	}

	private TaskStatus UseSkillAtkFly()
	{
		return TaskStatus.Failure;
	}

	private TaskStatus UseSkillShanbi()
	{
		return TaskStatus.Failure;
	}

	private TaskStatus UseSkillOther()
	{
		return TaskStatus.Failure;
	}

	private TaskStatus UseListenSkill()
	{
		return TaskStatus.Failure;
	}

	private BattleStateData RandomOneAttackSkill()
	{
		if (battleAIData == null)
		{
			return null;
		}
		BattleStateData result = null;
		List<string> skillAtk = battleAIData.GetSkillAtk();
		if (skillAtk != null && skillAtk.Count > 0)
		{
			string name = skillAtk[UnityEngine.Random.Range(0, skillAtk.Count)];
			result = Singleton<GDataManager>.Instance.GetBattleStateDataByName(name);
		}
		return result;
	}

	public void SetBattleAIStatus(BattleAIStatus Status)
	{
		if (Status == BattleAIStatus.None)
		{
			StopRun(mustStop: true);
		}
		battleAIStatus = Status;
		hero.battleAIStatus = Status;
		if (IsHasBattleAIStatus(BattleAIStatus.格挡))
		{
			if (hero.IsInvoking("RemoveGeDangStatus"))
			{
				hero.CancelInvoke("RemoveGeDangStatus");
			}
			hero.LoseTiliOnHurtOnGedang();
			hero.Invoke("RemoveGeDangStatus", addGedangTime);
		}
	}

	public void RemoveBattleAIStatus(BattleAIStatus Status)
	{
		if ((battleAIStatus & Status) == Status)
		{
			battleAIStatus ^= Status;
			SetBattleAIStatus(battleAIStatus);
			if (Status == BattleAIStatus.格挡)
			{
				hero.IsGedang();
			}
		}
	}

	public bool IsHasBattleAIStatus(BattleAIStatus Status)
	{
		return (battleAIStatus & Status) == Status;
	}

	public bool IsOnlyBattleAIStatus(BattleAIStatus Status)
	{
		return battleAIStatus == Status;
	}

	public static bool GetResultWithGuarantee(float probability, ref int guaranteeCount, ref int currentCount)
	{
		guaranteeCount = Mathf.CeilToInt(1f / probability);
		currentCount++;
		if (currentCount >= guaranteeCount)
		{
			currentCount = 0;
			return true;
		}
		if (UnityEngine.Random.value <= probability)
		{
			currentCount = 0;
			return true;
		}
		return false;
	}
}
