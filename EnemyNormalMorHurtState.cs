using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalMorHurtState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalMorHurtState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 202;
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
		if (base.Hero.transform.parent.gameObject.name.Contains("动物"))
		{
			return;
		}
		BattleARPG.Instance.DelayDoSomething(0.03f, delegate
		{
			base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
			{
				h.CurrentState.IfNotNull(delegate(StateData cs)
				{
					cs.StateName.If((string name) => !name.Contains("MorRecovery_Hurt"), delegate
					{
						h.ChangeStateWithMix(h.MorHurt, isLoop: false, 0.03f, base.Hero.FrameTime);
					});
				});
			});
		});
		TimeCnt = 0f;
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 0.5f)
		{
			base.FSM.ChangeState(203);
		}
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
			case 4:
				base.Logic.DefendRate *= 1f - base.Logic.DefendMaxRate;
				TimeCnt = 0f;
				break;
			case 2:
				base.FSM.ChangeState(53);
				break;
			}
		}
	}
}
