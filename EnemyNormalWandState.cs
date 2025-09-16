using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalWandState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public Transform Player;

	public EnemyNormalWandState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 54;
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
				cs.StateName.If((string name) => !name.EndsWith("游走"), delegate
				{
					h.ChangeStateWithMix(h.youzouAnimation, isLoop: true, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		TimeCnt = 0f;
		Player = base.Hero.CurAttackTarget.transform.parent.transform;
	}

	public override void Execute()
	{
		base.Logic.Flip(forward: false);
		if (base.Hero.CurAttackTarget == null)
		{
			return;
		}
		base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
		{
			h.CurrentState.IfNotNull(delegate(StateData cs)
			{
				cs.StateName.If((string name) => !name.EndsWith("游走"), delegate
				{
					h.ChangeStateWithMix(h.youzouAnimation, isLoop: true, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		if (!base.Hero.CurAttackTarget.CurrentState.StateName.Contains("倒地"))
		{
			base.Logic.AtkTimeCnt += Time.deltaTime;
		}
		TimeCnt += Time.deltaTime;
		if (base.Logic.AtkTimeCnt >= base.Logic.AtkTime)
		{
			if (base.Hero.CurAttackTarget.IsPlayer)
			{
				if (BattleController.Singleton.CurAttackPlayerCount() <= BattleController.Singleton.Level + 1)
				{
					Vector3.Distance(base.Target.position, Player.position).IfTrue((float distance) => distance >= 1f, delegate
					{
						base.FSM.ChangeState(76);
					}, delegate
					{
						base.FSM.ChangeState(77);
					});
				}
				else
				{
					base.Logic.AtkTimeCnt = base.Logic.AtkTimeCnt / (float)Random.Range(2, 5);
				}
			}
			else
			{
				Vector3.Distance(base.Target.position, Player.position).IfTrue((float distance) => distance >= 1f, delegate
				{
					base.FSM.ChangeState(76);
				}, delegate
				{
					base.FSM.ChangeState(77);
				});
			}
		}
		else
		{
			if (Vector3.Distance(base.Target.position, Player.position) >= base.Logic.MaxAlertRadius && TimeCnt > 1f)
			{
				base.FSM.ChangeState(52);
			}
			if (Vector3.Distance(base.Target.position, Player.position) <= base.Logic.MinAlertRadius)
			{
				base.FSM.ChangeState(58);
			}
			Vector3.Distance(base.Target.position, Player.position).IfTrue((float distance) => distance >= 0.3f, delegate
			{
				Vector3 vector = (Player.position - base.Target.position).normalized * base.Logic.WandSpeed;
				base.Target.Translate(vector * Time.deltaTime);
			}, delegate
			{
			});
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
