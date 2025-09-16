using ActionFrame.Runtime;
using UnityEngine;

public class EnemyHQFlee3State : FiniteState, IEventAIListener
{
	private float TimeCnt;

	private float TimeCnt2;

	private float Speed = 2f;

	private float FinalTargetPosY;

	private bool MoveUp = true;

	public EnemyHQFlee3State(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 105;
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
		TimeCnt2 = 0f;
		MoveUp = base.Hero.gameObject.transform.parent.transform.position.y - BattleARPG.Instance._hero.gameObject.transform.parent.transform.position.y > 0f;
		if (Mathf.Abs(base.Hero.gameObject.transform.parent.transform.position.y - BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().max.y) < 0.2f)
		{
			MoveUp = false;
		}
		else if (Mathf.Abs(base.Hero.gameObject.transform.parent.transform.position.y - BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().min.y) < 0.2f)
		{
			MoveUp = true;
		}
		if (MoveUp)
		{
			FinalTargetPosY = Random.Range(base.Hero.gameObject.transform.parent.transform.position.y, BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().max.y);
		}
		else
		{
			FinalTargetPosY = Random.Range(BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().min.y, base.Hero.gameObject.transform.parent.transform.position.y);
		}
	}

	public override void Execute()
	{
		if (base.Hero.gameObject.transform.parent.transform.position.y > BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().max.y - 0.5f || base.Hero.gameObject.transform.parent.transform.position.y < BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().min.y + 0.5f)
		{
			if (TimeCnt > 0.5f)
			{
				TimeCnt = 0f;
				base.FSM.ChangeState(110);
			}
			else
			{
				TimeCnt += Time.deltaTime;
			}
		}
		if (Mathf.Abs(base.Hero.gameObject.transform.parent.transform.position.y - FinalTargetPosY) < 0.2f)
		{
			if (TimeCnt2 > 0.07f)
			{
				TimeCnt2 = 0f;
				base.FSM.ChangeState(110);
			}
			else
			{
				TimeCnt2 += Time.deltaTime;
			}
		}
		if (MoveUp)
		{
			base.Hero.transform.parent.gameObject.transform.Translate(Vector3.up * Time.deltaTime * Speed);
		}
		else
		{
			base.Hero.transform.parent.gameObject.transform.Translate(Vector3.down * Time.deltaTime * Speed);
		}
		base.Logic.Flip(forward: false);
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
