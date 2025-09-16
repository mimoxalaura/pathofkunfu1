using System.Collections.Generic;
using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalAttackChaseState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	private float distanceX;

	private float distance;

	private Vector3 TargetPos;

	public EnemyNormalAttackChaseState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 76;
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
				cs.StateName.If((string name) => !name.Contains("Run"), delegate
				{
					h.ChangeStateWithMix(h.runAnimation, isLoop: true, 0.03f, base.Hero.FrameTime);
				});
			});
		});
		if (base.Hero.CurAttackTarget == null)
		{
			return;
		}
		if (base.Hero.CurAttackTarget.CurrentState.StateName.Contains("弹地") || base.Hero.CurAttackTarget.CurrentState.StateName.Contains("倒地") || base.Hero.CurAttackTarget.CurrentState.StateName.Contains("起身"))
		{
			base.FSM.ChangeState(EnemyState.NormalIdle);
		}
		if (base.Logic.NG != 0 && base.Logic.QG != 0 && !base.Hero.IsKeyOnCD(Data_AI_NGQG.Singleton.GetCardID(base.Logic.NG).ToString()) && !base.Hero.IsKeyOnCD(Data_AI_NGQG.Singleton.GetCardID(base.Logic.QG).ToString()))
		{
			DeBugHelper.T("同时携带内功轻功且都不在CD");
			if (BattleController.Singleton.CalcRate(0.5f))
			{
				DeBugHelper.T("尝试释放内功");
				base.Logic.ReleaseNG_OnAttackChase(IsNG: true);
			}
			else
			{
				DeBugHelper.T("尝试释放轻功");
				base.Logic.ReleaseNG_OnAttackChase(IsNG: false);
			}
			base.Logic.OpenRamdomNGQG = true;
		}
		else if (!base.Logic.OpenRamdomNGQG)
		{
			base.Logic.ReleaseNG_OnAttackChase(IsNG: true);
			base.Logic.ReleaseNG_OnAttackChase(IsNG: false);
		}
		TimeCnt = 0f;
		base.Logic.AtkTimeCnt = 0f;
		distanceX = base.Target.position.x - base.Hero.CurAttackTarget.transform.position.x;
		TargetPos = ((distanceX > 0f) ? new Vector3(base.Logic.AttackDistance, 0f, 0f) : new Vector3(0f - base.Logic.AttackDistance, 0f, 0f));
		base.Logic.UseAttackType = 1;
		base.Logic.NeedResetAIData.IfTrue(delegate
		{
			base.Logic.GetData();
		}, delegate
		{
		});
	}

	private float DistanceFromPointToLine(Vector3 point, Vector2 lineStart, Vector2 lineEnd)
	{
		return Mathf.Abs((lineEnd.y - lineStart.y) * point.x - (lineEnd.x - lineStart.x) * point.y + lineEnd.x * lineStart.y - lineEnd.y * lineStart.x) / Mathf.Sqrt(Mathf.Pow(lineEnd.y - lineStart.y, 2f) + Mathf.Pow(lineEnd.x - lineStart.x, 2f));
	}

	public bool isbound()
	{
		List<(Vector2, Vector2)> edgeList = base.Logic.edgeList;
		int edgeNearMeIndex = base.Logic.EdgeNearMeIndex;
		(Vector2, Vector2) tuple = edgeList[edgeNearMeIndex];
		_ = (tuple.Item2 - tuple.Item1).normalized;
		if (DistanceFromPointToLine(base.Target.transform.position, tuple.Item1, tuple.Item2) < 0.4f)
		{
			return true;
		}
		return false;
	}

	public void Action1()
	{
		base.Logic.Flip(forward: false);
		if (base.Hero.CurAttackTarget == null)
		{
			return;
		}
		distance = Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.parent.position);
		if (distance >= 0.2f)
		{
			Vector3 vector = (base.Hero.CurAttackTarget.transform.parent.position - base.Target.position).normalized * base.Logic.AttackChaseSpeed;
			base.Target.Translate(vector * Time.deltaTime);
			if (Mathf.Abs(base.Target.position.x - base.Hero.CurAttackTarget.transform.position.x) < base.Logic.AttackDistance && Mathf.Abs(base.Target.position.y - base.Hero.CurAttackTarget.transform.position.y) < 0.3f)
			{
				base.Hero.CurrentState.StateName.If((string name) => !name.Contains("受创"), delegate
				{
					base.FSM.ChangeState(EnemyState.NormalAttack);
				});
			}
		}
		else
		{
			base.Hero.CurrentState.StateName.If((string name) => !name.Contains("受创"), delegate
			{
				base.FSM.ChangeState(EnemyState.NormalAttack);
			});
		}
	}

	public void Action()
	{
		if (base.Hero.CurAttackTarget == null)
		{
			return;
		}
		float num = Vector3.Distance(base.Target.position, base.Hero.CurAttackTarget.transform.parent.position);
		float num2 = Mathf.Abs(base.Target.position.x - base.Hero.CurAttackTarget.transform.parent.position.x);
		float num3 = Mathf.Abs(base.Target.position.y - base.Hero.CurAttackTarget.transform.parent.position.y);
		if (base.Hero.isYuancheng && Mathf.Abs(base.Target.position.y - base.Hero.CurAttackTarget.transform.parent.position.y) > 0.3f)
		{
			float y = base.Hero.CurAttackTarget.transform.parent.position.y - base.Target.position.y;
			float x = ((!base.Logic.IsRectangleWithTolerance(base.Logic.edgeList)) ? ((BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().xMin + BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().xMax) / 2f - base.Target.position.x) : 0f);
			Vector3 vector = new Vector3(x, y, 0f).normalized * base.Logic.AttackChaseSpeed;
			if (!base.Logic.IsRectangleWithTolerance(base.Logic.edgeList))
			{
				base.Logic.Flip(forward: false, vector);
			}
			base.Target.Translate(vector * Time.deltaTime);
		}
		else if (base.Logic.HasSecondAttack && num2 > Data_AI.Singleton.GetAttackDistance(base.Logic.AIID) && num2 < Data_AI.Singleton.GetAttackDistance2(base.Logic.AIID) && num3 <= 0.3f)
		{
			DeBugHelper.T("有第二套攻击逻辑：\n当前最大距离：" + Data_AI.Singleton.GetAttackDistance2(base.Logic.AIID) + "\n当前最小距离:" + Data_AI.Singleton.GetAttackDistance(base.Logic.AIID));
			base.Logic.UseAttackType = 2;
			base.Hero.CurrentState.StateName.If((string name) => !name.Contains("受创"), delegate
			{
				base.FSM.ChangeState(EnemyState.NormalAttack);
			});
		}
		else if (num >= 0.2f)
		{
			base.Logic.Flip(forward: false);
			Vector3 vector2 = (base.Hero.CurAttackTarget.transform.parent.position - base.Target.position).normalized * base.Logic.AttackChaseSpeed;
			base.Target.Translate(vector2 * Time.deltaTime);
			if (Mathf.Abs(base.Target.position.x - base.Hero.CurAttackTarget.transform.parent.position.x) < base.Logic.AttackDistance && Mathf.Abs(base.Target.position.y - base.Hero.CurAttackTarget.transform.parent.position.y) < 0.3f)
			{
				base.Hero.CurrentState.StateName.If((string name) => !name.Contains("受创"), delegate
				{
					base.FSM.ChangeState(EnemyState.NormalAttack);
				});
			}
		}
		else
		{
			base.Hero.CurrentState.StateName.If((string name) => !name.Contains("受创"), delegate
			{
				base.FSM.ChangeState(EnemyState.NormalAttack);
			});
		}
	}

	public void ActionOPT()
	{
	}

	public override void Execute()
	{
		Action();
	}

	public Rect GetMapBound()
	{
		Rect curRoomOpenAreaRect = BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect();
		float num = curRoomOpenAreaRect.width * 0.97f;
		float num2 = curRoomOpenAreaRect.height * 0.97f;
		float x = curRoomOpenAreaRect.x + (curRoomOpenAreaRect.width - num) / 2f;
		float y = curRoomOpenAreaRect.y + (curRoomOpenAreaRect.height - num2) / 2f;
		return new Rect(x, y, num, num2);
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
