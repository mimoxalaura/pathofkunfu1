using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalMorResetState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalMorResetState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 204;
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
		base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
		{
			h.CurrentState.IfNotNull(delegate(StateData cs)
			{
				cs.StateName.If((string name) => !name.Contains("MorRecovery_Res"), delegate
				{
					h.ChangeStateWithMix(h.MorReset, isLoop: false, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		TimeCnt = 0f;
		base.Hero.AttachNormalSpeed(Vector2.zero);
		base.Hero.CurAnimProcess.SpeedRootY = 0f;
		base.Hero.CurAnimProcess.SpeedSelfY = 0f;
		base.Logic.MorResetTrig = true;
		base.FSM.CouldChange = false;
	}

	public override void Execute()
	{
		if (base.Hero.battleDataBehaviour.battleData != null && (int)base.Hero.battleDataBehaviour.hp <= 0)
		{
			base.FSM.CouldChange = true;
			base.FSM.ChangeState(50);
		}
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 1.2f)
		{
			base.FSM.CouldChange = true;
			base.FSM.ChangeState(51);
		}
	}

	public override void Exit()
	{
		base.Logic.CurMor = base.Logic.MaxMor;
		base.Logic.CouldResetMor = false;
		base.Logic.ResetMorCnt = 0f;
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
