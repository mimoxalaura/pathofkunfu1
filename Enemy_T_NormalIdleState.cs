using ActionFrame.Runtime;
using UnityEngine;

public class Enemy_T_NormalIdleState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	private Transform Player;

	public Enemy_T_NormalIdleState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 51;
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
				cs.StateName.If((string name) => !name.Contains("Idle"), delegate
				{
					h.ChangeStateWithMix(h.idleAnimation, isLoop: true, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		TimeCnt = 0f;
		Player = GameObject.FindGameObjectWithTag("Player").transform;
		base.Hero.CurAttackTarget = Player.GetComponent<ESkeletonAnimation>();
	}

	public override void Execute()
	{
		base.Logic.Flip(forward: false);
		TimeCnt += Time.deltaTime;
		if (Vector3.Distance(base.Target.position, Player.position) <= base.Logic.MaxAlertRadius && Vector3.Distance(base.Target.position, Player.position) >= base.Logic.MinAlertRadius)
		{
			base.FSM.ChangeState(54);
		}
		else if (Vector3.Distance(base.Target.position, Player.position) <= base.Logic.MinAlertRadius)
		{
			base.FSM.ChangeState(58);
		}
		else
		{
			base.FSM.ChangeState(52);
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
			case 2:
				Debug.LogError("Wand_B——Hurt");
				base.FSM.ChangeState(53);
				break;
			case 4:
				Debug.LogError("Wand_B——Defend");
				base.FSM.ChangeState(55);
				break;
			}
		}
	}
}
