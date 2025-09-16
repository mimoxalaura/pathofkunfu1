using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalIdleState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	private Transform CurTarget;

	public EnemyNormalIdleState(Transform _Target, FiniteStateMachine _FSM)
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

	public void FindTarget1()
	{
		if (!base.Hero.IsPlayer && !base.Hero.IsPlayerSide)
		{
			if (BattleController.Singleton.PartnerList != null && BattleController.Singleton.PartnerList.Count != 0)
			{
				if (Random.Range(0f, 1f) < 0.3f)
				{
					ESkeletonAnimation eSkeletonAnimation = new ESkeletonAnimation();
					if (base.Hero.CurAttackTarget != null)
					{
						eSkeletonAnimation = base.Hero.CurAttackTarget;
					}
					base.Hero.CurAttackTarget = GameObject.FindGameObjectWithTag("Player").GetComponent<ESkeletonAnimation>();
					if (eSkeletonAnimation.hurtAnimation != "")
					{
						eSkeletonAnimation.CurWillAttackTarget.Remove(base.Hero);
					}
					if (!GameObject.FindGameObjectWithTag("Player").GetComponent<ESkeletonAnimation>().CurWillAttackTarget.Contains(base.Hero))
					{
						GameObject.FindGameObjectWithTag("Player").GetComponent<ESkeletonAnimation>().CurWillAttackTarget.Add(base.Hero);
					}
				}
				else
				{
					ESkeletonAnimation eSkeletonAnimation2 = new ESkeletonAnimation();
					if (base.Hero.CurAttackTarget != null)
					{
						eSkeletonAnimation2 = base.Hero.CurAttackTarget;
					}
					int index = Random.Range(0, BattleARPG.Instance.FindPartners().Count);
					base.Hero.CurAttackTarget = BattleARPG.Instance.FindPartners()[index];
					if (eSkeletonAnimation2.hurtAnimation != "")
					{
						eSkeletonAnimation2.CurWillAttackTarget.Remove(base.Hero);
					}
					if (!BattleARPG.Instance.FindPartners()[index].CurWillAttackTarget.Contains(base.Hero))
					{
						BattleARPG.Instance.FindPartners()[index].CurWillAttackTarget.Add(base.Hero);
					}
				}
			}
		}
		else
		{
			_ = base.Hero.battleDataBehaviour.battleData.IsPartner;
		}
		CurTarget = base.Hero.CurAttackTarget.transform;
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
		base.Hero.CurAttackTarget = BattleController.Singleton.FindTarget(base.Hero);
		if (base.FSM.LastState.ID == 77)
		{
			base.Logic.AtkTimeCnt = 0f;
		}
		else
		{
			_ = base.FSM.LastState.ID;
			_ = 53;
		}
		base.Hero.DelHeroStatus(HeroStatus.浮空继续);
		base.Hero.DelHeroStatus(HeroStatus.浮空);
	}

	public override void Execute()
	{
		if (base.Logic.AIID <= 0 || !base.Logic.Play || base.Hero.CurAttackTarget == null)
		{
			return;
		}
		base.Logic.Flip(forward: false);
		TimeCnt += Time.deltaTime;
		if (BattleARPG.Instance.Dungeon.DungeonRuntimeData.GetCurBattleRoomId() != 730)
		{
			if (Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.position) <= base.Logic.MaxAlertRadius && Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.position) >= base.Logic.MinAlertRadius)
			{
				base.FSM.ChangeState(54);
			}
			else if (Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.position) <= base.Logic.MinAlertRadius)
			{
				base.FSM.ChangeState(58);
			}
			else
			{
				base.FSM.ChangeState(52);
			}
		}
		else if (Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.position) > 6f)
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
