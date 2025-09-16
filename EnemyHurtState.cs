using ActionFrame.Runtime;
using UnityEngine;

public class EnemyHurtState : FiniteState, IEventAIListener
{
	private bool DeclineAttackTime = true;

	public EnemyHurtState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 999;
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
		DeclineAttackTime = true;
		Debug.LogError("进入受创");
	}

	public override void Execute()
	{
		if (base.Hero.CurrentState.StateName.Contains("倒地"))
		{
			DeclineAttackTime = false;
		}
		if (!base.Hero.CurrentState.StateName.Contains("受创") && !base.Hero.CurrentState.StateName.Contains("击飞") && !base.Hero.CurrentState.StateName.Contains("浮空") && !base.Hero.CurrentState.StateName.Contains("倒地"))
		{
			if (DeclineAttackTime)
			{
				base.Logic.AtkTimeCnt += base.Logic.AtkTime / 2f;
			}
			if (base.Hero.battleDataBehaviour.battleData.武器类型Id == 14)
			{
				base.FSM.ChangeState(101);
			}
			else
			{
				base.FSM.ChangeState(51);
			}
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (!(e.hero != base.Hero))
		{
			_ = base.ID;
			_ = base.Logic.FSM.CurState.ID;
		}
	}
}
