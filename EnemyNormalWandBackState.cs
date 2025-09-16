using System.Collections.Generic;
using ActionFrame.Runtime;
using UnityEngine;

public class EnemyNormalWandBackState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public Transform Player;

	private float WandSpeed = 1f;

	private Vector3 direction;

	private Vector3 randomDirection;

	public EnemyNormalWandBackState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 58;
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
		if (base.Hero.CurAttackTarget != null)
		{
			Player = base.Hero.CurAttackTarget.transform.parent.transform;
			SetInitPos();
		}
	}

	public void SetInitPosOPT()
	{
		direction = base.Target.position - Player.position;
		randomDirection = Vector3.zero;
		float x = ((direction.x >= 0f) ? 1 : (-1));
		randomDirection = new Vector3(x, Random.Range(-1f, 1f), 0f).normalized;
	}

	public void SetInitPos()
	{
		direction = base.Target.position - Player.position;
		randomDirection = Vector3.zero;
		if (direction.x >= 0f && direction.y >= 0f)
		{
			randomDirection = new Vector3(1f, Random.Range(-1f, 1f), 0f).normalized;
		}
		else if (direction.x < 0f && direction.y >= 0f)
		{
			randomDirection = new Vector3(-1f, Random.Range(-1f, 1f), 0f).normalized;
		}
		else if (direction.x < 0f && direction.y < 0f)
		{
			randomDirection = new Vector3(-1f, Random.Range(-1f, 1f), 0f).normalized;
		}
		else if (direction.x >= 0f && direction.y < 0f)
		{
			randomDirection = new Vector3(1f, Random.Range(-1f, 1f), 0f).normalized;
		}
	}

	public bool IsWithinMapBoundary(Vector3 characterPosition)
	{
		Vector2 point = new Vector2(characterPosition.x, characterPosition.y);
		return GetMapBound().Contains(point);
	}

	public int IsInMapBound(Vector3 characterPosition, List<(Vector2, Vector2)> bounds)
	{
		Vector2 vector = new Vector2(characterPosition.x, characterPosition.y);
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		foreach (var bound in bounds)
		{
			num = Mathf.Min(num, bound.Item1.x, bound.Item2.x);
			num2 = Mathf.Max(num2, bound.Item1.x, bound.Item2.x);
			num3 = Mathf.Min(num3, bound.Item1.y, bound.Item2.y);
			num4 = Mathf.Max(num4, bound.Item1.y, bound.Item2.y);
		}
		if (vector.y > num4)
		{
			return 1;
		}
		if (vector.y < num3)
		{
			return 2;
		}
		if (vector.x < num)
		{
			return 3;
		}
		if (vector.x > num2)
		{
			return 4;
		}
		int num5 = 0;
		for (int i = 0; i < bounds.Count; i++)
		{
			var (vector2, vector3) = bounds[i];
			if (vector2.y > vector.y != vector3.y > vector.y && vector.x < (vector3.x - vector2.x) * (vector.y - vector2.y) / (vector3.y - vector2.y) + vector2.x)
			{
				num5++;
			}
		}
		_ = num5 % 2;
		return 0;
	}

	public Rect GetMapBound()
	{
		Rect curRoomOpenAreaRect = BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect();
		float num = curRoomOpenAreaRect.width * 1f;
		float num2 = curRoomOpenAreaRect.height * 1f;
		float x = curRoomOpenAreaRect.x + (curRoomOpenAreaRect.width - num) / 2f;
		float y = curRoomOpenAreaRect.y + (curRoomOpenAreaRect.height - num2) / 2f;
		return new Rect(x, y, num, num2);
	}

	public override void Execute()
	{
		if (BattleARPG.Instance.Dungeon.DungeonRuntimeData.GetCurBattleRoomId() != 730)
		{
			ActionOPT();
		}
		else
		{
			ActionOPT2();
		}
	}

	public void ActionOPT2()
	{
		if (base.Hero.CurAttackTarget == null || Player == null)
		{
			return;
		}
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
		if (!base.Hero.CurAttackTarget.CurrentState.StateName.Contains("倒地"))
		{
			base.Logic.AtkTimeCnt += Time.deltaTime;
		}
		if (base.Logic.AtkTimeCnt >= base.Logic.AtkTime)
		{
			if (base.Hero.CurAttackTarget.IsPlayer)
			{
				if (BattleController.Singleton.CurAttackPlayerCount() <= BattleController.Singleton.Level + 1)
				{
					if (Vector3.Distance(base.Target.position, Player.position) < 6f)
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
			Vector3.Distance(base.Target.position, Player.position).IfTrue((float distance) => distance < base.Logic.MaxAlertRadius, delegate
			{
				Move2();
			}, delegate
			{
			});
		}
	}

	public void Action()
	{
		if (base.Hero.CurAttackTarget == null || Player == null)
		{
			return;
		}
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
		if (!base.Hero.CurAttackTarget.CurrentState.StateName.Contains("倒地"))
		{
			base.Logic.AtkTimeCnt += Time.deltaTime;
		}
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
		if (Vector3.Distance(base.Target.position, Player.position) > base.Logic.MaxAlertRadius)
		{
			base.FSM.ChangeState(54);
		}
		Vector3.Distance(base.Target.position, Player.position).IfTrue((float distance) => distance < base.Logic.MaxAlertRadius, delegate
		{
			if (IsWithinMapBoundary(base.Target.transform.position))
			{
				base.Target.Translate(randomDirection * base.Logic.WandSpeed * Time.deltaTime);
			}
			else
			{
				Vector3 position = base.Target.transform.position;
				if (base.Target.transform.position.y > GetMapBound().max.y || base.Target.transform.position.y < GetMapBound().min.y)
				{
					float num = ((base.Target.transform.position.x > Player.position.x) ? 1 : (-1));
					position.x += num * base.Logic.WandSpeed * Time.deltaTime;
				}
				if (base.Target.transform.position.x > GetMapBound().max.x || base.Target.transform.position.x < GetMapBound().min.x)
				{
					float num2 = ((base.Target.transform.position.y > Player.position.y) ? 1 : (-1));
					position.y += num2 * base.Logic.WandSpeed * Time.deltaTime;
				}
				if ((base.Target.transform.position.x > GetMapBound().max.x || base.Target.transform.position.x < GetMapBound().min.x) && (base.Target.transform.position.y > GetMapBound().max.y || base.Target.transform.position.y < GetMapBound().min.y) && base.Logic.TimeEvaCDCnt <= 0f)
				{
					base.FSM.ChangeState(EnemyState.NormalEvaForward);
				}
				base.Target.transform.position = position;
			}
		}, delegate
		{
		});
	}

	public void ActionOPT()
	{
		if (base.Hero.CurAttackTarget == null || Player == null)
		{
			return;
		}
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
		if (!base.Hero.CurAttackTarget.CurrentState.StateName.Contains("倒地"))
		{
			base.Logic.AtkTimeCnt += Time.deltaTime;
		}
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
		else if (Vector3.Distance(base.Target.position, Player.position) > base.Logic.MaxAlertRadius)
		{
			base.FSM.ChangeState(54);
		}
		else
		{
			Vector3.Distance(base.Target.position, Player.position).IfTrue((float distance) => distance < base.Logic.MaxAlertRadius, delegate
			{
				Move2();
			}, delegate
			{
			});
		}
	}

	public void Move()
	{
		if (IsWithinMapBoundary(base.Target.transform.position))
		{
			base.Target.Translate(randomDirection * base.Logic.WandSpeed * Time.deltaTime);
			return;
		}
		Vector3 position = base.Target.transform.position;
		if (base.Target.transform.position.y > GetMapBound().max.y || base.Target.transform.position.y < GetMapBound().min.y)
		{
			float num = ((base.Target.transform.position.x > Player.position.x) ? 1 : (-1));
			position.x += num * base.Logic.WandSpeed * Time.deltaTime;
		}
		if (base.Target.transform.position.x > GetMapBound().max.x || base.Target.transform.position.x < GetMapBound().min.x)
		{
			float num2 = ((base.Target.transform.position.y > Player.position.y) ? 1 : (-1));
			position.y += num2 * base.Logic.WandSpeed * Time.deltaTime;
		}
		if ((base.Target.transform.position.x > GetMapBound().max.x || base.Target.transform.position.x < GetMapBound().min.x) && (base.Target.transform.position.y > GetMapBound().max.y || base.Target.transform.position.y < GetMapBound().min.y) && base.Logic.TimeEvaCDCnt <= 0f)
		{
			base.FSM.ChangeState(EnemyState.NormalEvaForward);
		}
		base.Target.transform.position = position;
	}

	public void Move2()
	{
		List<(Vector2, Vector2)> edgeList = base.Logic.edgeList;
		int edgeNearMeIndex = base.Logic.EdgeNearMeIndex;
		(Vector2, Vector2) tuple = edgeList[edgeNearMeIndex];
		Vector2 normalized = (tuple.Item2 - tuple.Item1).normalized;
		if (DistanceFromPointToLine(base.Target.transform.position, tuple.Item1, tuple.Item2) < 0.4f)
		{
			if (base.Target.transform.position.x > GetMapBound().max.x)
			{
				base.Target.Translate(Vector3.left * base.Logic.WandSpeed * Time.deltaTime);
			}
			else if (base.Target.transform.position.x < GetMapBound().min.x)
			{
				base.Target.Translate(Vector3.right * base.Logic.WandSpeed * Time.deltaTime);
			}
			Vector3 vector = new Vector3(normalized.x, normalized.y, 0f);
			base.Target.Translate(vector * base.Logic.WandSpeed * Time.deltaTime);
		}
		else
		{
			base.Target.Translate(randomDirection * base.Logic.WandSpeed * Time.deltaTime);
		}
	}

	private float DistanceFromPointToLine(Vector3 point, Vector2 lineStart, Vector2 lineEnd)
	{
		return Mathf.Abs((lineEnd.y - lineStart.y) * point.x - (lineEnd.x - lineStart.x) * point.y + lineEnd.x * lineStart.y - lineEnd.y * lineStart.x) / Mathf.Sqrt(Mathf.Pow(lineEnd.y - lineStart.y, 2f) + Mathf.Pow(lineEnd.x - lineStart.x, 2f));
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
				base.FSM.ChangeState(53);
				break;
			case 4:
				base.FSM.ChangeState(55);
				break;
			}
		}
	}
}
