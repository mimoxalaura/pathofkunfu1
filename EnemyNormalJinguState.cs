using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalJinguState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalJinguState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 80;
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
		TimeCnt = 0f;
		base.FSM.CouldChange = false;
		base.Hero.ChangeStateNoCtr(base.Hero.beikongzhiAnimation, isLoop: true, 0.03f, base.Hero.FrameTime);
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 5f)
		{
			base.FSM.CouldChange = true;
			base.FSM.ChangeState(EnemyState.NormalIdle);
		}
	}

	public override void Exit()
	{
		base.FSM.CouldChange = true;
	}

	public void OnEventAITrigger(EventAI e)
	{
	}
}
