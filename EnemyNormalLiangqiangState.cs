using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalLiangqiangState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalLiangqiangState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 62;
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
				cs.StateName.If((string name) => !name.Contains("liangqiang"), delegate
				{
					h.ChangeStateWithMix(h.liangqiangAnimation, isLoop: false, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		TimeCnt = 0f;
		base.Logic.AtkTimeCnt = base.Logic.AtkTime;
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 1.5f)
		{
			base.FSM.ChangeState(51);
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
	}
}
