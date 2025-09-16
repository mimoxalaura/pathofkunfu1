using ActionFrame.Runtime;
using UnityEngine;

public class EnemyIdleState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyIdleState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 1;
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
				cs.StateName.If((string name) => !name.Contains("Idle"), delegate
				{
					h.ChangeStateNoCtr(h.idleAnimation, isLoop: true, 0.03f);
				});
			});
		});
		TimeCnt = 0f;
	}

	public override void Execute()
	{
		Debug.Log("新AI在Idle");
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 2f)
		{
			base.FSM.ChangeState(2);
		}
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
