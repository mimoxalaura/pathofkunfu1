using ActionFrame.Runtime;
using UnityEngine;

public class EnemyWaitState : FiniteState, IEventAIListener
{
	private Vector3 AnimPos;

	private float ChaseSpeed = 5f;

	public EnemyWaitState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 1002;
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
		string stateName = base.Hero.DefaultState.GetAnimationNamePrefix() + AnimationStatusCN.起身;
		base.Hero.PlayStateAtOneFrame(stateName, 0f);
		BattleEffectManager.Instance.ShowTalk("啊我死了！", base.Target);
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
