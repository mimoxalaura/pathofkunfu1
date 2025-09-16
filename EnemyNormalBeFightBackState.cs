using ActionFrame.Runtime;
using ECA;
using UnityEngine;

public class EnemyNormalBeFightBackState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalBeFightBackState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 60;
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
				cs.StateName.If((string name) => !name.Contains("弹反"), delegate
				{
					h.ChangeStateWithMix(h.beitanfanAnimation, isLoop: false, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		TimeCnt = 0f;
		base.Logic.AtkTimeCnt = base.Logic.AtkTime;
		if (base.Logic.MaxMor != 0f)
		{
			base.Logic.CurMor -= base.Logic.MaxMor * 0.1f;
			if (base.Logic.CurMor <= 0f)
			{
				base.Logic.CurMor = 0f;
				base.FSM.ChangeState(EnemyState.NormalMorHurt);
			}
		}
		GamePlaySingleton<BuffManager>.Instance.AddBuff(base.Hero, 50000104);
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 1f)
		{
			base.FSM.ChangeState(51);
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
	}
}
