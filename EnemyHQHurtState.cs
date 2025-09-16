using ActionFrame.Runtime;
using UnityEngine;

public class EnemyHQHurtState : FiniteState, IEventAIListener
{
	public EnemyHQHurtState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 106;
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
		if (!base.Hero.CurrentState.StateName.Contains("受创") && !base.Hero.CurrentState.StateName.Contains("击飞") && !base.Hero.CurrentState.StateName.Contains("浮空") && !base.Hero.CurrentState.StateName.Contains("倒地"))
		{
			Debug.LogError("Hp:" + base.Hero.battleDataBehaviour.battleData.hp);
			if (base.Hero.battleDataBehaviour.battleData.hp <= 0)
			{
				base.FSM.ChangeState(112);
			}
			else
			{
				base.FSM.ChangeState(101);
			}
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (base.ID == base.Logic.FSM.CurState.ID && !(e.hero != base.Hero) && e.EventID == 3)
		{
			base.FSM.ChangeState(112);
		}
	}
}
