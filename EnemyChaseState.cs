using ActionFrame.Runtime;
using UnityEngine;

public class EnemyChaseState : FiniteState, IEventAIListener
{
	private Transform Player;

	private float ChaseSpeed = 5f;

	private float distanceToHero;

	public EnemyChaseState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 2;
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
		Player = GameObject.FindGameObjectWithTag("Player").transform;
		base.Hero.ChangeStateNoCtr(base.Hero.runAnimation, isLoop: true);
	}

	public override void Execute()
	{
		Player.IfTrue((Transform p) => p.transform.position.x > base.Target.transform.position.x, delegate
		{
			base.Hero.skeleton.ScaleX = ((base.Hero.skeleton.ScaleX < 0f) ? (0f - base.Hero.skeleton.ScaleX) : base.Hero.skeleton.ScaleX);
		}, delegate
		{
			base.Hero.skeleton.ScaleX = ((base.Hero.skeleton.ScaleX > 0f) ? (0f - base.Hero.skeleton.ScaleX) : base.Hero.skeleton.ScaleX);
		});
		Vector3.Distance(base.Target.position, Player.position).IfTrue((float distance) => distance >= 0.3f, delegate
		{
			Vector3 vector = (Player.position - base.Target.position).normalized * ChaseSpeed;
			base.Target.Translate(vector * Time.deltaTime);
		}, delegate
		{
			base.FSM.ChangeState(4);
		});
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
