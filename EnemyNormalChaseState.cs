using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalChaseState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalChaseState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 52;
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
				cs.StateName.If((string name) => !name.Contains("Run"), delegate
				{
					h.ChangeStateWithMix(h.runAnimation, isLoop: true, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		TimeCnt = 0f;
	}

	public void Action()
	{
		base.Logic.Flip(forward: false);
		if (base.Hero.CurAttackTarget == null)
		{
			return;
		}
		if (base.Logic.gameObject.name.Contains("熊"))
		{
			base.Hero.ChangeStateWithMix(base.Hero.runAnimation, isLoop: true, 0.03f, base.Hero.FrameTime);
		}
		TimeCnt += Time.deltaTime;
		if (!base.Hero.CurAttackTarget.CurrentState.StateName.Contains("倒地"))
		{
			base.Logic.AtkTimeCnt += Time.deltaTime;
		}
		if (base.Logic.AtkTimeCnt >= base.Logic.AtkTime)
		{
			Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.parent.position).IfTrue((float distance) => distance >= 1f, delegate
			{
				base.FSM.ChangeState(76);
			}, delegate
			{
				base.FSM.ChangeState(77);
			});
		}
		else if (Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.parent.position) <= base.Logic.MaxAlertRadius && Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.parent.position) >= base.Logic.MinAlertRadius)
		{
			if (TimeCnt > 0.2f)
			{
				base.FSM.ChangeState(54);
			}
		}
		else if (Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.parent.position) <= base.Logic.MinAlertRadius && TimeCnt > 0.2f)
		{
			base.FSM.ChangeState(58);
		}
		Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.parent.position).IfTrue((float distance) => distance >= 1f, delegate
		{
			Vector3 vector = (base.Hero.CurAttackTarget.transform.parent.position - base.Target.position).normalized * base.Logic.ChaseSpeed;
			base.Target.Translate(vector * Time.deltaTime);
		}, delegate
		{
		});
	}

	public override void Execute()
	{
		Action();
	}

	public void ActionOPT()
	{
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (!(e.hero != base.Hero) && base.ID == base.Logic.FSM.CurState.ID)
		{
			switch (e.EventID)
			{
			case 2:
				Debug.LogError("Wand_B——Hurt");
				base.FSM.ChangeState(53);
				break;
			case 4:
				Debug.LogError("Wand_B——Defend");
				base.FSM.ChangeState(55);
				break;
			}
		}
	}
}
