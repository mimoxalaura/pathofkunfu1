using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalHurtState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	private float TimeCnt2;

	private bool DeclineAttackTime = true;

	private bool CouldBoom = true;

	public EnemyNormalHurtState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 53;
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
		TimeCnt = 0f;
		TimeCnt2 = 0f;
		DeclineAttackTime = true;
		CouldBoom = true;
		if (base.Logic.MaxMor != 0f)
		{
			base.Logic.DelayMorCnt = 0f;
		}
	}

	public override void Execute()
	{
		TimeCnt += Time.deltaTime;
		if (TimeCnt > 0.5f)
		{
			if (base.Hero.battleDataBehaviour.battleData.IsBoss && base.Logic.MaxMor == 0f)
			{
				if (base.Hero.CurrentState.StateName.Contains("起身") && base.Hero.CurrentState.StateName.Contains("前趴"))
				{
					if (!base.Logic.IsDie)
					{
						base.FSM.ChangeState(EnemyState.NormalQishen);
						return;
					}
				}
				else if (base.Hero.CurrentState.StateName.Contains("起身") && base.Hero.CurrentState.StateName.Contains("后仰") && !base.Logic.IsDie)
				{
					base.FSM.ChangeState(EnemyState.NormalQishen2);
					return;
				}
			}
			if (base.Logic.BoomRate != 0f && base.Logic.MinBoomComboCount < base.Hero.CurCombo_Behit && BattleController.Singleton.CalcRate(base.Logic.BoomRate) && base.Hero.curFrame == 1 && (base.Hero.CurrentState.StateName.Contains("后仰击飞受创") || base.Hero.CurrentState.StateName.Contains("后仰空中受创") || base.Hero.CurrentState.StateName.Contains("前趴击飞受创") || base.Hero.CurrentState.StateName.Contains("前趴空中受创")) && (float)base.Hero.battleDataBehaviour.HP / (float)base.Hero.battleDataBehaviour.hpMax > 0.2f)
			{
				if (base.Logic.ResetMorCnt == 0f)
				{
					base.FSM.ChangeState(EnemyState.NormalBoom);
				}
				return;
			}
			if (base.Hero.CurrentState.StateName.Contains("倒地"))
			{
				DeclineAttackTime = false;
			}
			if (base.Hero.CurrentState.StateName.Contains("受创") || base.Hero.CurrentState.StateName.Contains("击飞") || base.Hero.CurrentState.StateName.Contains("浮空") || base.Hero.CurrentState.StateName.Contains("倒地") || base.Hero.CurrentState.StateName.Contains("受击") || base.Hero.CurrentState.StateName.Contains("格挡") || base.Hero.CurrentState.StateName.Contains("击倒") || base.Hero.CurrentState.StateName.Contains("xuanyun") || base.Hero.CurrentState.StateName.Contains("起身技"))
			{
				return;
			}
			if (DeclineAttackTime)
			{
				base.Logic.AtkTimeCnt += base.Logic.AtkTime - 0.7f;
			}
			if (!base.Logic.CouldResetMor)
			{
				base.FSM.ChangeState(51);
			}
			else
			{
				base.FSM.ChangeState(203);
			}
		}
		if (base.Hero.CurrentState.StateName.Contains("格挡"))
		{
			TimeCnt2 += Time.deltaTime;
			if (TimeCnt2 > 3f)
			{
				base.FSM.ChangeState(EnemyState.NormalIdle);
			}
		}
	}

	public override void Exit()
	{
		if (base.Logic.AIID > 0)
		{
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
