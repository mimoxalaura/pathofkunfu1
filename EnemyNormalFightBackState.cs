using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalFightBackState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalFightBackState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 56;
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
				cs.StateName.If((string name) => !name.Contains("格挡弹反"), delegate
				{
					h.ChangeStateWithMix(h.tanfanAnimation, isLoop: false, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		TimeCnt = 0f;
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 0.5f)
		{
			base.FSM.ChangeState(77);
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
	}
}
