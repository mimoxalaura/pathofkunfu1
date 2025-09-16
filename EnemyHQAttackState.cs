using ActionFrame.Runtime;
using Spine;
using UnityEngine;

public class EnemyHQAttackState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyHQAttackState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 108;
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
		TimeCnt = 0f;
		base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
		{
			h.CurrentState.IfNotNull(delegate(StateData cs)
			{
				cs.StateName.If((string name) => !name.Contains("A1"), delegate
				{
					h.ChangeStateNoCtr(h.A1_Animation, isLoop: false, 0.03f);
				});
			});
		});
		base.Hero.state.Complete += Complete;
	}

	public void Complete(TrackEntry track)
	{
		if (BattleARPG.Instance._hero.gameObject.transform.position.x - base.Target.transform.position.x > 0f)
		{
			if (base.Hero.skeleton.ScaleX < 0f)
			{
				base.Hero.skeleton.ScaleX = 0f - base.Hero.skeleton.ScaleX;
			}
		}
		else if (BattleARPG.Instance._hero.gameObject.transform.position.x - base.Target.transform.position.x < 0f && base.Hero.skeleton.ScaleX > 0f)
		{
			base.Hero.skeleton.ScaleX = 0f - base.Hero.skeleton.ScaleX;
		}
		base.FSM.ChangeState(101);
	}

	public override void Execute()
	{
		if (BattleARPG.Instance._hero.gameObject.transform.position.x - base.Target.transform.position.x > 0f)
		{
			if (base.Hero.skeleton.ScaleX < 0f)
			{
				base.Hero.skeleton.ScaleX = 0f - base.Hero.skeleton.ScaleX;
			}
		}
		else if (BattleARPG.Instance._hero.gameObject.transform.position.x - base.Target.transform.position.x < 0f && base.Hero.skeleton.ScaleX > 0f)
		{
			base.Hero.skeleton.ScaleX = 0f - base.Hero.skeleton.ScaleX;
		}
	}

	public override void Exit()
	{
		base.Hero.state.Complete -= Complete;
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
