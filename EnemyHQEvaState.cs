using ActionFrame.Runtime;
using Spine;
using UnityEngine;

public class EnemyHQEvaState : FiniteState, IEventAIListener
{
	public EnemyHQEvaState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 114;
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
				cs.StateName.If((string name) => !name.Contains("闪避"), delegate
				{
					h.ChangeStateNoCtr(h.A1_Animation, isLoop: false, 0.03f);
				});
			});
		});
	}

	public void Complete(TrackEntry track)
	{
	}

	public override void Execute()
	{
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (base.ID == base.Logic.FSM.CurState.ID && !(e.hero != base.Hero) && e.EventID == 2)
		{
			base.FSM.ChangeState(999);
		}
	}
}
