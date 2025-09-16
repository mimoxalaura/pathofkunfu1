using ActionFrame.Runtime;
using UnityEngine;

public class EnemyHQDefendState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	private int MoveDir;

	private float MoveDistance;

	private Vector3 TargetPos;

	private float Speed = 1f;

	public EnemyHQDefendState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 109;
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
				cs.StateName.If((string name) => !name.Contains("游走"), delegate
				{
					h.ChangeStateNoCtr(h.youzouAnimation, isLoop: true, 0.03f);
				});
			});
		});
		TimeCnt = 0f;
		MoveDir = Random.Range(0, 2);
		MoveDistance = Random.Range(1f, 3f);
		switch (MoveDir)
		{
		case 1:
			TargetPos = new Vector3(base.Target.position.x, base.Target.position.y + MoveDistance, 0f);
			break;
		case 2:
			TargetPos = new Vector3(base.Target.position.x, base.Target.position.y - MoveDistance, 0f);
			break;
		case 3:
			TargetPos = new Vector3(base.Target.position.x - MoveDistance, base.Target.position.y, 0f);
			break;
		case 4:
			TargetPos = new Vector3(base.Target.position.x + MoveDistance, base.Target.position.y, 0f);
			break;
		}
	}

	public override void Execute()
	{
		switch (MoveDir)
		{
		case 1:
			base.Logic.gameObject.transform.Translate(Vector2.up * Time.deltaTime * Speed);
			break;
		case 2:
			base.Logic.gameObject.transform.Translate(Vector2.down * Time.deltaTime * Speed);
			break;
		case 3:
			base.Logic.gameObject.transform.Translate(Vector2.left * Time.deltaTime * Speed);
			break;
		case 4:
			base.Logic.gameObject.transform.Translate(Vector2.right * Time.deltaTime * Speed);
			break;
		}
		if (Vector3.Distance(base.Target.transform.position, TargetPos) < 0.2f)
		{
			base.FSM.ChangeState(101);
		}
		Flip(forward: false);
	}

	public void Flip(bool forward)
	{
		if ((!forward) ? (base.Hero.gameObject.transform.parent.transform.position.x < TargetPos.x) : (base.Hero.gameObject.transform.parent.transform.position.x > TargetPos.x))
		{
			base.Hero.skeleton.ScaleX = ((base.Hero.skeleton.ScaleX < 0f) ? (0f - base.Hero.skeleton.ScaleX) : base.Hero.skeleton.ScaleX);
		}
		else
		{
			base.Hero.skeleton.ScaleX = ((base.Hero.skeleton.ScaleX > 0f) ? (0f - base.Hero.skeleton.ScaleX) : base.Hero.skeleton.ScaleX);
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (base.ID == base.Logic.FSM.CurState.ID && !(e.hero != base.Hero))
		{
			switch (e.EventID)
			{
			case 2:
				base.FSM.ChangeState(106);
				break;
			case 3:
				base.FSM.ChangeState(112);
				break;
			}
		}
	}
}
