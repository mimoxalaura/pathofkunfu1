using ActionFrame.Runtime;
using UnityEngine;

public class EnemyDefendState : FiniteState, IEventAIListener
{
	private Transform Player;

	private float wanderSpeed = 1.5f;

	private Vector3 targetPosition;

	private float executionTimer;

	private const float executionTimeLimit = 4f;

	private float ChaseRate = 0.25f;

	public EnemyDefendState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 3;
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
		executionTimer = 0f;
		Player = GameObject.FindGameObjectWithTag("Player").transform;
		base.Hero.ChangeStateNoCtr(base.Hero.youzouAnimation, isLoop: true);
		SetNewTargetPosition();
	}

	public override void Execute()
	{
		executionTimer += Time.deltaTime;
		if (executionTimer >= 4f)
		{
			if (Random.Range(0f, 1f) > 1f - ChaseRate)
			{
				base.FSM.ChangeState(EnemyState.Chase);
			}
			else
			{
				executionTimer = 0f;
			}
			return;
		}
		if (Player.position.x > base.Target.position.x)
		{
			if (base.Hero.skeleton.ScaleX < 0f)
			{
				base.Hero.skeleton.ScaleX = 0f - base.Hero.skeleton.ScaleX;
			}
		}
		else if (base.Hero.skeleton.ScaleX > 0f)
		{
			base.Hero.skeleton.ScaleX = 0f - base.Hero.skeleton.ScaleX;
		}
		if (Vector3.Distance(base.Target.position, targetPosition) > 0.1f)
		{
			Vector3 vector = (targetPosition - base.Target.position).normalized * wanderSpeed;
			base.Target.Translate(vector * Time.deltaTime);
		}
		else
		{
			SetNewTargetPosition();
		}
	}

	private void SetNewTargetPosition()
	{
		float y = targetPosition.y;
		float num = ((!(Random.value > 0.5f)) ? Random.Range(2f, 5f) : Random.Range(-5f, -2f));
		float num2 = Random.Range(-4f, 4f);
		if (((num < 0f && targetPosition.x > 0f) || (num > 0f && targetPosition.x < 0f)) && ((num2 > 0f && y < 0f) || (num2 < 0f && y > 0f)))
		{
			num2 = 0f - num2;
		}
		targetPosition = Player.position + new Vector3(num, num2, 0f);
		targetPosition.x = Mathf.Clamp(targetPosition.x, BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().min.x, BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().max.x);
		targetPosition.y = Mathf.Clamp(targetPosition.y, BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().min.y, BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().max.y);
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
		if (base.ID == base.Logic.FSM.CurState.ID && !(e.hero != base.Hero) && e.EventID == 2)
		{
			base.FSM.ChangeState(999);
		}
	}
}
