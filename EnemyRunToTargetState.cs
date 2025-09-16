using ActionFrame.Runtime;
using UnityEngine;

public class EnemyRunToTargetState : FiniteState, IEventAIListener
{
	private Vector3 AnimPos;

	private float ChaseSpeed = 5f;

	public EnemyRunToTargetState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 1001;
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
		AnimPos = new Vector3(Random.Range(-4, 4), -3f, 0f);
		base.Hero.ChangeStateNoCtr(base.Hero.runAnimation, isLoop: true);
		BattleEffectManager.Instance.ShowTalk("集合！", base.Target);
	}

	public override void Execute()
	{
		Vector3 normalized = (AnimPos - base.Target.position).normalized;
		if (Vector3.Distance(base.Target.position, AnimPos) > 0.2f)
		{
			base.Target.position += normalized * ChaseSpeed * Time.deltaTime;
		}
		else
		{
			base.FSM.ChangeState(EnemyState.Wait);
		}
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
