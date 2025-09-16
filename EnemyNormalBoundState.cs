using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalBoundState : FiniteState
{
	private float TimeCnt;

	public EnemyNormalBoundState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 61;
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
		base.Logic.Flip(forward: false);
		base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
		{
			h.CurrentState.IfNotNull(delegate(StateData cs)
			{
				cs.StateName.If((string name) => !name.Contains("游走2"), delegate
				{
					h.ChangeStateWithMix(h.youzouAnimation2, isLoop: true, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		TimeCnt = 0f;
		Debug.Log(base.Logic.edgeList[base.Logic.EdgeNearMeIndex]);
		if (base.Hero.transform.position.x > (BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().xMax + BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().xMin) / 2f)
		{
			if (base.Hero.skeleton.ScaleX > 0f)
			{
				base.Hero.skeleton.ScaleX = 0f - base.Hero.skeleton.ScaleX;
			}
		}
		else if (base.Hero.skeleton.ScaleX < 0f)
		{
			base.Hero.skeleton.ScaleX = 0f - base.Hero.skeleton.ScaleX;
		}
		if (base.Logic.TimeEvaCDCnt <= 0f)
		{
			base.FSM.ChangeState(EnemyState.NormalEvaForward);
		}
	}

	public override void Execute()
	{
	}

	public override void Exit()
	{
	}
}
