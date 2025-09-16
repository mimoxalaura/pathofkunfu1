using System;
using ActionFrame.Runtime;
using UnityEngine;

public class EnemyBaseState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyBaseState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 0;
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

	public override void Enter()
	{
		base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
		{
			h.CurrentState.IfNotNull(delegate(StateData cs)
			{
				cs.StateName.If((string name) => !name.Contains("Idle"), delegate
				{
					h.ChangeStateNoCtr(h.idleAnimation, isLoop: true, 0.03f);
				});
			});
		});
		TimeCnt = 0f;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	public void FindTarget1()
	{
		if (!base.Hero.IsPlayer && !base.Hero.IsPlayerSide)
		{
			base.Hero.CurAttackTarget = GameObject.FindGameObjectWithTag("Player").GetComponent<ESkeletonAnimation>();
			if (!GameObject.FindGameObjectWithTag("Player").GetComponent<ESkeletonAnimation>().CurWillAttackTarget.Contains(base.Hero))
			{
				GameObject.FindGameObjectWithTag("Player").GetComponent<ESkeletonAnimation>().CurWillAttackTarget.Add(base.Hero);
			}
		}
		else if (base.Hero.battleDataBehaviour.battleData.IsPartner)
		{
			ESkeletonAnimation eSkeletonAnimation = BattleARPG.Instance.FindAnRandomEnemy();
			base.Hero.CurAttackTarget = eSkeletonAnimation;
			if (!eSkeletonAnimation.CurWillAttackTarget.Contains(base.Hero))
			{
				eSkeletonAnimation.CurWillAttackTarget.Add(base.Hero);
			}
		}
		else
		{
			base.Hero.CurAttackTarget = null;
		}
	}

	public override void Execute()
	{
		if (base.Logic.AIID > 0)
		{
			this.Let(delegate
			{
				TimeCnt += Time.deltaTime;
			});
			(TimeCnt > 0.03f).IfTrue((Action)delegate
			{
				base.FSM.ChangeState(51);
			});
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
		_ = e.hero != base.Hero;
	}
}
