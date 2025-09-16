using ActionFrame.Runtime;
using UnityEngine;

public class EnemyHQChaseState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public Transform target;

	private float a = 8.5f;

	private float Speed = 3f;

	private Vector3 TargetPos;

	public EnemyHQChaseState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 102;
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
		target = BattleARPG.Instance._hero.gameObject.transform.parent.transform;
	}

	public override void Enter()
	{
		base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
		{
			h.CurrentState.IfNotNull(delegate(StateData cs)
			{
				cs.StateName.If((string name) => !name.Contains("Run"), delegate
				{
					h.ChangeStateNoCtr(h.runAnimation, isLoop: true, 0.03f);
				});
			});
		});
		TimeCnt = 0f;
	}

	public override void Execute()
	{
		Vector3 position;
		if (!(base.Hero.gameObject.transform.parent.transform.position.x > BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().max.x - 0.5f) && !(base.Hero.gameObject.transform.parent.transform.position.x < BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().min.x + 0.5f))
		{
			if (target.position.x < base.Target.position.x)
			{
				TargetPos = new Vector3(target.position.x + a, target.position.y, 0f);
				position = Vector3.MoveTowards(base.Target.transform.position, TargetPos, Speed * Time.deltaTime);
			}
			else
			{
				TargetPos = new Vector3(target.position.x - a, target.position.y, 0f);
				position = Vector3.MoveTowards(base.Target.transform.position, TargetPos, Speed * Time.deltaTime);
			}
		}
		else if (target.position.x < base.Target.position.x)
		{
			TargetPos = new Vector3(BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().max.x, target.position.y, 0f);
			position = Vector3.MoveTowards(base.Target.transform.position, TargetPos, Speed * Time.deltaTime);
		}
		else
		{
			TargetPos = new Vector3(BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().min.x, target.position.y, 0f);
			position = Vector3.MoveTowards(base.Target.transform.position, TargetPos, Speed * Time.deltaTime);
		}
		base.Target.transform.position = position;
		if (Vector3.Distance(base.Target.transform.position, TargetPos) < 0.2f)
		{
			base.FSM.ChangeState(108);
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
