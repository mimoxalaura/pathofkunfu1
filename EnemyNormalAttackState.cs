using System;
using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using GProject.Data;
using UnityEngine;

public class EnemyNormalAttackState : FiniteState, IEventAIListener
{
	private int AttackID;

	private string AttackKeyID;

	private bool Miss;

	private float CurTime;

	private string CurAnim = "";

	private int CurType;

	private float FrameTime = 0.033f;

	private string RAMDOM_STR = "Random";

	public EnemyNormalAttackState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 77;
		base.Target = _Target;
		base.FSM = _FSM;
		_Target.Map((Transform target) => target.GetComponent<EnemyLogic>()).IfNotNull(delegate(EnemyLogic logic)
		{
			base.Logic = logic;
		});
		base.Logic.Map((EnemyLogic logic) => logic.transform.GetChild(0).GetComponent<ESkeletonAnimation>()).IfNotNull(delegate(ESkeletonAnimation hero)
		{
			base.Hero = hero;
		});
	}

	public void SetAttackSequence(string attackSequence)
	{
		string[] collection = attackSequence.Split('|');
		base.Logic.attackQueue = new Queue<string>(collection);
	}

	public void SetAttackFrame(string attackSequence)
	{
		int[] collection = Array.ConvertAll(attackSequence.Split('|'), int.Parse);
		base.Logic.frameQueue = new Queue<int>(collection);
	}

	public void SetAttackSkillType(string attackSequence)
	{
		int[] collection = Array.ConvertAll(attackSequence.Split('|'), int.Parse);
		base.Logic.typeQueue = new Queue<int>(collection);
	}

	public override void Enter()
	{
		base.Logic.AtkTimeCnt = 0f;
		base.Logic.ReleaseNG_OnAttack(IsNG: true);
		base.Logic.ReleaseNG_OnAttack(IsNG: false);
		base.Logic.ResetData();
		base.Logic.AtkAnimationTimeCnt = 0f;
		if (base.Logic.UseAttackType == 1)
		{
			SetQueue(GetAttackSequeceID(Data_AI.Singleton.GetAttackSequenceID(base.Logic.AIID)));
		}
		else if (base.Logic.UseAttackType == 2)
		{
			SetQueue(GetAttackSequeceID(Data_AI.Singleton.GetAttackSequence2ID(base.Logic.AIID)));
		}
		if (base.Logic.frameQueue.Count != 0)
		{
			CurTime = 0f;
		}
	}

	public override void Exit()
	{
		base.Logic.OpenRamdomNGQG = false;
	}

	public void SetQueue(int _ID)
	{
		base.Logic.attackQueue = new Queue<string>();
		base.Logic.frameQueue = new Queue<int>();
		base.Logic.typeQueue = new Queue<int>();
		AttackID = _ID;
		AttackKeyID = Data_AI_AttackSequence.Singleton.GetCheckAnimationName(_ID);
		SetAttackSequence(Data_AI_AttackSequence.Singleton.GetAnimationName(AttackID));
		SetAttackFrame(Data_AI_AttackSequence.Singleton.GetDurationTime(AttackID));
		SetAttackSkillType(Data_AI_AttackSequence.Singleton.GetSkillType(AttackID));
		if (base.Logic.attackQueue.Count != base.Logic.frameQueue.Count || base.Logic.attackQueue.Count != base.Logic.typeQueue.Count)
		{
			throw new Exception("攻击动作序列长度数据和攻击帧序列长度数据不匹配，请检查攻击序列表行：" + _ID);
		}
	}

	public override void Execute()
	{
		Attack();
	}

	public void Attack()
	{
		base.Logic.AtkAnimationTimeCnt += Time.deltaTime;
		base.Logic.attackQueue.Count.IfTrue((int count) => count != 0, delegate
		{
			(base.Logic.AtkAnimationTimeCnt > CurTime * FrameTime).IfTrue((Action<bool>)delegate
			{
				CurAnim = base.Logic.attackQueue.Dequeue();
				CurTime = base.Logic.frameQueue.Dequeue();
				if (CurAnim == "B6")
				{
					CurTime += 4f;
				}
				CurType = base.Logic.typeQueue.Dequeue();
				base.Logic.AtkAnimationTimeCnt = 0f;
				Data_AI_AttackSequence.Singleton.GetIsCheckCost(AttackID).IfTrue((int cost) => cost == 0, delegate
				{
					CurAnim.IfTrue((string anim) => anim != RAMDOM_STR, delegate
					{
						if (!base.Logic.AttackBati.IsNullOrZero())
						{
							List<int> list = FlyItemTools.Singleton.SplitStringToIntList(base.Logic.AttackBati, '|');
							if (CurType != -1 && list[CurType] == 1)
							{
								base.Hero.AddBuffBati(CurTime / 30f);
							}
						}
						base.Logic.SkillCDDic.ContainsKey(CurAnim).IfTrue(delegate
						{
							base.Hero.ChangeStateNoCtr(base.Hero.m_DefaultState.GetAnimationNamePrefix() + CurAnim, isLoop: false);
						}, delegate
						{
							if (!CurAnim.Contains("A"))
							{
								base.Logic.SkillCDDic.Add(CurAnim, 10f);
							}
							base.Hero.ChangeStateNoCtr(base.Hero.m_DefaultState.GetAnimationNamePrefix() + CurAnim, isLoop: false);
						});
					}, delegate
					{
						string randomNonEmptyString = BattleTools.Singleton.GetRandomNonEmptyString(base.Hero.battleDataBehaviour.battleData.cw_1, base.Hero.battleDataBehaviour.battleData.cw_2, base.Hero.battleDataBehaviour.battleData.cw_3);
						BattleSkillData battleSkillDataByName = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(randomNonEmptyString);
						base.Hero.ChangeStateNoCtr(battleSkillDataByName.stateName, isLoop: false);
						CurTime = base.Hero.CurrentState.FrameCount;
					});
				}, delegate
				{
				});
			});
		}, delegate
		{
			(base.Logic.AtkAnimationTimeCnt > CurTime * FrameTime).IfTrue((Action<bool>)delegate
			{
				Miss = !ContainsMatch(base.Hero.CurAttackTarget.finalInfoList, base.Hero, base.Hero.m_DefaultState.GetAnimationNamePrefix() + AttackKeyID);
				string attackSequenceID = Data_AI_AttackSequence.Singleton.Map((Data_AI_AttackSequence seq) => seq.GetAttackSequeceID(AttackID));
				string attackSequenceIDMiss = Data_AI_AttackSequence.Singleton.Map((Data_AI_AttackSequence seq) => seq.GetAttackSequeceID_Miss(AttackID));
				(attackSequenceID != "0" || attackSequenceIDMiss != "0").IfTrue(delegate
				{
					Miss.IfTrue((bool miss) => !miss && attackSequenceID != "0", delegate
					{
						Data_AI_AttackSequence.Singleton.GetChangeConditionID(AttackID).IfTrue((int condID) => condID switch
						{
							-1 => true, 
							0 => false, 
							_ => CheckCondition(condID), 
						}, delegate
						{
							AttackID = GetAttackSequeceID(attackSequenceID);
							SetQueue(AttackID);
						}, delegate
						{
							base.FSM.ChangeState(EnemyState.NormalIdle);
						});
					}, delegate
					{
						Miss.IfTrue((bool miss) => miss && attackSequenceIDMiss != "0", delegate
						{
							Data_AI_AttackSequence.Singleton.GetChangeConditionID(AttackID).IfTrue((int condID) => condID switch
							{
								-1 => true, 
								0 => false, 
								_ => CheckCondition(condID), 
							}, delegate
							{
								AttackID = GetAttackSequeceID(attackSequenceIDMiss);
								SetQueue(AttackID);
							}, delegate
							{
								base.FSM.ChangeState(EnemyState.NormalIdle);
							});
						}, delegate
						{
							base.FSM.ChangeState(EnemyState.NormalIdle);
						});
					});
				}, delegate
				{
					base.FSM.ChangeState(EnemyState.NormalIdle);
				});
			});
		});
	}

	public bool CheckCondition(int ID)
	{
		return BattleTools.Singleton.CheckAICondition(Data_AI_AttackSequence.Singleton.GetChangeConditionID(AttackID), base.Hero, null, base.Logic, null);
	}

	public bool ContainsMatch(List<FinalHitInfo> hitInfoList, ESkeletonAnimation target, string actionID)
	{
		return hitInfoList.Any((FinalHitInfo hitInfo) => hitInfo.Target == target && hitInfo.ActionID == actionID);
	}

	public static int GetAttackSequeceID(string attackID)
	{
		if (string.IsNullOrEmpty(attackID))
		{
			throw new ArgumentException("AttackID cannot be null or empty.");
		}
		if (!attackID.Contains("|"))
		{
			return int.Parse(attackID);
		}
		System.Random random = new System.Random();
		string[] array = attackID.Split('|');
		return int.Parse(array[random.Next(array.Length)]);
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (!(e.hero != base.Hero) && base.ID == base.Logic.FSM.CurState.ID)
		{
			switch (e.EventID)
			{
			case 2:
				base.FSM.ChangeState(53);
				break;
			case 4:
				base.FSM.ChangeState(55);
				break;
			}
		}
	}
}
