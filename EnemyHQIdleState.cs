using ActionFrame.Runtime;
using UnityEngine;

public class EnemyHQIdleState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	private float x = 5f;

	private float a = 2f;

	private float b = 8.5f;

	private float h = 15.5f;

	public EnemyHQIdleState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 101;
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
	}

	public override void Execute()
	{
		float num = Mathf.Abs(base.Hero.gameObject.transform.parent.transform.position.x - BattleARPG.Instance._hero.gameObject.transform.parent.transform.position.x);
		float num2 = Mathf.Abs(base.Hero.gameObject.transform.parent.transform.position.y - BattleARPG.Instance._hero.gameObject.transform.parent.transform.position.y);
		float num3 = Mathf.Abs(Vector3.Distance(base.Hero.gameObject.transform.parent.transform.position, BattleARPG.Instance._hero.gameObject.transform.parent.transform.position));
		if (base.Hero.GunBulletCounts == 0 && Mathf.Abs(num3) < Mathf.Sqrt(x * x + a * a))
		{
			if (base.Hero.battleDataBehaviour.battleData.移动速度 > BattleARPG.Instance._hero.battleDataBehaviour.battleData.移动速度)
			{
				base.FSM.ChangeState(103);
			}
			else
			{
				base.FSM.ChangeState(104);
			}
		}
		else if (num < 15.5f && (base.Hero.GunBulletCounts >= 2 || (base.Hero.GunBulletCounts == 1 && (float)BattleARPG.Instance._hero.battleDataBehaviour.battleData.hp / (float)BattleARPG.Instance._hero.battleDataBehaviour.battleData.最大气血 <= 0.5f)))
		{
			base.FSM.ChangeState(102);
		}
		else if ((base.Hero.GunBulletCounts == 0 && num3 > Mathf.Sqrt(x * x + a * a)) || (base.Hero.GunBulletCounts == 1 && num > b && (num > h || BattleARPG.Instance._hero.CheckCurHpSatify(0.5f, up: true))) || (base.Hero.GunBulletCounts >= 2 && num > h))
		{
			base.FSM.ChangeState(110);
		}
		else if (num < b && base.Hero.GunBulletCounts > 0 && num2 < 0.3f)
		{
			base.FSM.ChangeState(108);
		}
		else if (num > h && base.Hero.GunBulletCounts == base.Hero.GunBulletMaxCounts)
		{
			base.FSM.ChangeState(109);
		}
		else
		{
			Debug.Log("AI闪避");
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (base.ID == base.Logic.FSM.CurState.ID && !(e.hero != base.Hero))
		{
			switch (e.EventID)
			{
			case 2:
				base.FSM.ChangeState(106);
				break;
			case 3:
				base.FSM.ChangeState(112);
				break;
			}
		}
	}
}
