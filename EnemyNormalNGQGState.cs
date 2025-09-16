using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalNGQGState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	private int NGQGID;

	public EnemyNormalNGQGState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 79;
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
		NGQGID = base.Logic.UseNGQGID;
		base.Logic.UseNGQGID = 0;
		TimeCnt = 0f;
		DeBugHelper.T("即将释放的内功轻功AI：" + Data_AI_NGQG.Singleton.GetAnimationName(NGQGID));
		base.Hero.ChangeStateWithMix(base.Hero.m_DefaultState.GetAnimationNamePrefix() + Data_AI_NGQG.Singleton.GetAnimationName(NGQGID), isLoop: false, 0.03f, base.Hero.FrameTime);
		base.Hero.AddBtnKeyCD(Data_AI_NGQG.Singleton.GetCardID(NGQGID).ToString(), Data_AI_NGQG.Singleton.GetReleaseCDNeed(NGQGID));
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		if (TimeCnt > (float)Data_AI_NGQG.Singleton.GetNextToStateFrame(NGQGID) * 0.033f)
		{
			switch (Data_AI_NGQG.Singleton.GetEndToState(NGQGID))
			{
			case 1:
				base.FSM.ChangeState(EnemyState.NormalAttackChase);
				break;
			case 2:
				base.FSM.ChangeState(EnemyState.NormalAttack);
				break;
			case 3:
				base.FSM.ChangeState(EnemyState.NormalIdle);
				break;
			}
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
	}
}
