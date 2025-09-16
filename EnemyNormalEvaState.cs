using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalEvaState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalEvaState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 57;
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
		base.Hero.ChangeStateWithMix(base.Hero.EvaAnimation, isLoop: false, 0.03f, base.Hero.FrameTime);
		TimeCnt = 0f;
		base.Logic.TimeEvaCDCnt = 1f;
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
		if (TimeCnt > 0.33f)
		{
			base.FSM.ChangeState(EnemyState.NormalIdle);
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
	}
}
