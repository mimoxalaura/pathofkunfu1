using ActionFrame.Runtime;
using Spine;
using UnityEngine;

public class EnemyHQReloadRepeat2State : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyHQReloadRepeat2State(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 111;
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
				cs.StateName.If((string name) => !name.Contains("B6"), delegate
				{
					h.ChangeStateWithMix(h.B6_Animation, isLoop: false, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		TimeCnt = 0f;
		base.Hero.state.Complete += Complete;
	}

	public void Complete(TrackEntry track)
	{
		if (base.Hero.GunBulletCounts >= base.Hero.GunBulletMaxCounts)
		{
			base.FSM.ChangeState(101);
		}
		else
		{
			base.FSM.ChangeState(110);
		}
	}

	public override void Execute()
	{
		float num = 2f;
		float num2 = Mathf.Abs(base.Hero.gameObject.transform.parent.transform.position.x - BattleARPG.Instance._hero.gameObject.transform.parent.transform.position.x);
		float num3 = Mathf.Abs(base.Hero.gameObject.transform.parent.transform.position.y - BattleARPG.Instance._hero.gameObject.transform.parent.transform.position.y);
		if ((num2 <= num && num3 <= 0.5f) || (num2 <= num && num3 <= 0.5f))
		{
			TimeCnt += Time.deltaTime;
			if (TimeCnt > 0.5f)
			{
				base.FSM.ChangeState(105);
			}
		}
		else
		{
			TimeCnt = 0f;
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
