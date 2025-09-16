using System;
using ActionFrame.Runtime;
using Spine;
using UnityEngine;

public class EnemyAttack4State : FiniteState, IEventAIListener
{
	public EnemyAttack4State(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 7;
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
				cs.StateName.If((string name) => !name.Contains("A4"), delegate
				{
					h.ChangeStateNoCtr(h.A4_Animation, isLoop: false, 0.03f);
				});
			});
		});
		base.Hero.state.Complete += Complete;
	}

	public void Complete(TrackEntry track)
	{
		if (!track.Animation.Name.EndsWith('1'))
		{
			base.FSM.ChangeState(EnemyState.Defend);
		}
	}

	private string GetFirstSubstring(string inputString, string delimiter)
	{
		string[] array = inputString.Split(new string[1] { delimiter }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return "";
		}
		return array[0];
	}

	public override void Execute()
	{
	}

	public override void Exit()
	{
		base.Hero.state.Complete -= Complete;
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (base.ID == base.Logic.FSM.CurState.ID && !(e.hero != base.Hero) && e.EventID == 2)
		{
			base.FSM.ChangeState(999);
		}
	}
}
