using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalDefendState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalDefendState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 55;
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
		if (base.Hero.battleDataBehaviour.battleData.武器类型Id == 11 || base.Hero.battleDataBehaviour.battleData.武器类型Id == 12 || base.Hero.battleDataBehaviour.battleData.武器类型Id == 14 || base.Hero.battleDataBehaviour.battleData.武器类型Id == 6 || base.Hero.transform.parent.gameObject.name.Contains("动物"))
		{
			return;
		}
		base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
		{
			h.CurrentState.IfNotNull(delegate(StateData cs)
			{
				cs.StateName.If((string name) => !name.Contains("1"), delegate
				{
					h.ChangeStateWithMix(h.gedangHurtNewAnimation, isLoop: false, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		TimeCnt = 0f;
		if (base.Logic.MaxMor != 0f)
		{
			base.Logic.DelayMorCnt = 0f;
		}
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		base.Logic.DefendDurationTime += Time.deltaTime;
		if (base.Logic.DefendDurationTime > base.Logic.DefendDurationMaxTime)
		{
			base.FSM.ChangeState(51);
		}
		if (TimeCnt > 4f)
		{
			Debug.LogError("格挡异常！");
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
