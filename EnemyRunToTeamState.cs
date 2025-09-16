using ActionFrame.Runtime;
using UnityEngine;

public class EnemyRunToTeamState : FiniteState, IEventAIListener
{
	private Vector3 AnimPos;

	private float ChaseSpeed = 5f;

	public EnemyRunToTeamState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 1003;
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
		int num = BattleStoryController.Singleton.EnemyLogicList.FindIndex((EnemyLogic enemy) => enemy.Equals(base.Logic));
		Debug.LogError(num + "：" + base.Hero.battleDataBehaviour.battleData.Id);
		AnimPos = new Vector3(num * 3, -10 + num * 2, 0f);
		new Vector3(num * 3, -10f, 0f);
		new Vector3(num * 3, -8f, 0f);
		new Vector3((num - 2) * 3, -6f, 0f);
		base.Hero.ChangeStateNoCtr(base.Hero.runAnimation, isLoop: true);
		BattleEffectManager.Instance.ShowTalk("列阵！", base.Target);
	}

	public override void Execute()
	{
		Vector3 normalized = (AnimPos - base.Target.position).normalized;
		if (Vector3.Distance(base.Target.position, AnimPos) > 0.2f)
		{
			base.Target.position += normalized * ChaseSpeed * Time.deltaTime;
		}
		else
		{
			base.FSM.ChangeState(EnemyState.Idle);
		}
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (base.ID == base.Logic.FSM.CurState.ID && !(e.hero != base.Hero))
		{
			_ = e.EventID;
		}
	}
}
