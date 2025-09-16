using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalMorDefend2State : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalMorDefend2State(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 205;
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
		base.Logic.DefendDurationTime = 0f;
		if (base.Hero.transform.parent.gameObject.name.Contains("动物"))
		{
			return;
		}
		if (base.Logic.CurMor <= 0f)
		{
			base.FSM.ChangeState(EnemyState.NormalMorHurt);
		}
		base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
		{
			h.CurrentState.IfNotNull(delegate(StateData cs)
			{
				cs.StateName.If((string name) => !name.Contains("MorRecovery_Def_2"), delegate
				{
					h.ChangeStateWithMix(h.MorDefendAnimation2, isLoop: false, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		base.Hero.AttachNormalSpeed(Vector2.zero);
		base.Hero.CurAnimProcess.SpeedRootY = 0f;
		base.Hero.CurAnimProcess.SpeedSelfY = 0f;
		TimeCnt = 0f;
		SkillEffectController.Singleton.CreateEffect(279, base.Hero);
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 0.75f)
		{
			base.FSM.ChangeState(51);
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
