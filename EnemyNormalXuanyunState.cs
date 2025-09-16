using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalXuanyunState : FiniteState, IEventAIListener
{
	public EnemyNormalXuanyunState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 63;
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
		base.Hero.ChangeStateNoCtr(base.Hero.xuanyunAnimation, isLoop: true, base.Hero.FrameTime, base.Hero.FrameTime);
		base.Hero.XuanyunTimeCnt = 0f;
		base.FSM.CouldChange = false;
	}

	public override void Execute()
	{
		base.Hero.XuanyunTimeCnt += Time.deltaTime;
		if (base.Hero.XuanyunTimeCnt > base.Hero.XuanyunTime && base.Hero.transform.localPosition.y == 0f)
		{
			base.FSM.CouldChange = true;
			base.FSM.ChangeState(51);
		}
		if (base.Hero.XuanyunTimeCnt > 5f)
		{
			base.FSM.CouldChange = true;
			base.FSM.ChangeState(51);
		}
	}

	public override void Exit()
	{
		if (base.Logic.AIID > 0)
		{
			base.Hero.XuanyunTime = base.Hero.InitXuanyunTime;
			if ((bool)base.Logic.gameObject.transform.Find("BattleEffectNew"))
			{
				base.Logic.gameObject.transform.Find("BattleEffectNew").gameObject.SetActive(value: false);
			}
			if (base.Hero.CurrentState.StateName.Contains("倒地"))
			{
				base.Logic.ResetData();
			}
			base.Logic.CouldTurnHurt = true;
		}
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (!(e.hero != base.Hero) && base.ID == base.Logic.FSM.CurState.ID && e.EventID == 2)
		{
			base.FSM.ChangeState(53);
		}
	}
}
