using System;
using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalEvaForwardState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalEvaForwardState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 59;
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
		try
		{
			base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
			{
				h.CurrentState.IfNotNull(delegate(StateData cs)
				{
					cs.StateName.If((string name) => !name.Contains("前闪避"), delegate
					{
						h.ChangeStateWithMix(h.EvaForwardAnimation, isLoop: false, 0.03f, base.Hero.FrameTime);
					});
				});
			});
		}
		catch (Exception)
		{
			throw;
		}
		TimeCnt = 0f;
		base.Logic.TimeEvaCDCnt = 3f;
		if (base.Hero.skillPoint > 1)
		{
			base.Hero.skillPoint--;
		}
		if ((int)base.Hero.battleDataBehaviour.energy >= 30)
		{
			base.Hero.battleDataBehaviour.energy.Value -= 10;
		}
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 0.5f)
		{
			base.FSM.ChangeState(EnemyState.NormalIdle);
		}
		if (TimeCnt > 2f && base.Logic.TimeEvaCDCnt <= 0f)
		{
			base.FSM.ChangeState(EnemyState.NormalEva);
		}
		if (TimeCnt > 7f)
		{
			BattleEffectManager.Instance.ShowTalk("美术地图异常！", base.Target, 5f);
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
	}
}
