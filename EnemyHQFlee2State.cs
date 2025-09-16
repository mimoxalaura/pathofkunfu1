using ActionFrame.Runtime;
using UnityEngine;

public class EnemyHQFlee2State : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyHQFlee2State(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 104;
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
					h.ChangeStateNoCtr(h.runAnimation, isLoop: true, 0.03f);
				});
			});
		});
		TimeCnt = 0f;
	}

	public override void Execute()
	{
		float num = 5f;
		float num2 = 2f;
		float num3 = Mathf.Abs(base.Hero.gameObject.transform.parent.transform.position.x - BattleARPG.Instance._hero.gameObject.transform.parent.transform.position.x);
		if (num3 >= num)
		{
			base.FSM.ChangeState(110);
		}
		if (base.Hero.gameObject.transform.parent.transform.position.x > BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().max.x - 0.5f || base.Hero.gameObject.transform.parent.transform.position.x < BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().min.x + 0.5f)
		{
			base.FSM.ChangeState(110);
		}
		if (num3 > num2)
		{
			if (base.Hero.gameObject.transform.parent.transform.position.x > BattleARPG.Instance._hero.gameObject.transform.parent.transform.position.x)
			{
				base.Hero.transform.parent.gameObject.transform.Translate(Vector3.right * Time.deltaTime);
			}
			else
			{
				base.Hero.transform.parent.gameObject.transform.Translate(Vector3.left * Time.deltaTime);
			}
			base.Logic.Flip(forward: true);
		}
		else
		{
			base.FSM.ChangeState(105);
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
