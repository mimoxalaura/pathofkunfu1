using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalBoomState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalBoomState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 64;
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
		base.Hero.battleDataBehaviour.HP -= (int)((float)base.Hero.battleDataBehaviour.hpMax * 0.05f);
		DeBugHelper.T("爆气动作：" + base.Hero.BoomAnimation);
		base.Hero.ChangeStateNoCtr(base.Hero.BoomAnimation, isLoop: false, 0.03f, base.Hero.FrameTime);
		TimeCnt = 0f;
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 1f)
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
