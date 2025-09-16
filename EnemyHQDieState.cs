using ActionFrame.Runtime;
using UnityEngine;

public class EnemyHQDieState : FiniteState, IEventAIListener
{
	public EnemyHQDieState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 112;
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
				cs.StateName.If((string name) => !name.Contains("die"), delegate
				{
					h.ChangeStateNoCtr(h.daoDiAnimation, isLoop: true, 0.03f);
				});
			});
		});
	}

	public override void Execute()
	{
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (base.ID == base.Logic.FSM.CurState.ID && !(e.hero != base.Hero))
		{
			_ = e.EventID;
		}
	}
}
