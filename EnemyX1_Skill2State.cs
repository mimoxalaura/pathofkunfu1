using ActionFrame.Runtime;
using UnityEngine;

public class EnemyX1_Skill2State : FiniteState, IEventAIListener
{
	public EnemyX1_Skill2State(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 210;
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
	}

	public override void Execute()
	{
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
	}
}
