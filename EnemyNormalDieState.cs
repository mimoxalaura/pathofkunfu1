using System;
using ActionFrame.Runtime;
using ECA;
using IEvent;
using UnityEngine;

public class EnemyNormalDieState : FiniteState, IEventAIListener
{
	private float TimeCnt;

	public EnemyNormalDieState(Transform _Target, FiniteStateMachine _FSM)
	{
		base.ID = 50;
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
		EventSystem.Fire(EventName.OnDungeonActorDead, base.Hero);
		if (!base.Logic.IsDie)
		{
			base.Hero.IfNotNull(delegate(ESkeletonAnimation h)
			{
				h.CurrentState.IfNotNull(delegate(StateData cs)
				{
					cs.StateName.If((string name) => !name.Contains("死亡"), delegate
					{
						h.ChangeStateNoCtr(h.DieAnimation, isLoop: false, 0.03f, base.Hero.FrameTime);
					});
				});
			});
			base.Logic.IsDie = true;
		}
		if (!base.Hero.CurrentState.StateName.Contains("倒地") && !base.Hero.CurrentState.StateName.Contains("死亡"))
		{
			base.Hero.ChangeStateNoCtr(base.Hero.DieAnimation, isLoop: false, 0.03f, base.Hero.FrameTime);
		}
		base.Hero.CurrentState.NextStateName = "";
		if (base.Logic.Type == EnemyType.Partner)
		{
			BattleController.Singleton.RemoveAnPartner(base.Hero);
		}
		if (base.Logic.Type == EnemyType.Enemy)
		{
			BattleController.Singleton.RemoveAnEnemy(base.Hero);
		}
		try
		{
			NGQGPrefab[] componentsInChildren = base.Logic.gameObject.GetComponentsInChildren<NGQGPrefab>();
			for (int num = 0; num < componentsInChildren.Length; num++)
			{
				componentsInChildren[num].gameObject.SetActive(value: false);
			}
		}
		catch (Exception)
		{
		}
		if (base.Logic.Type == EnemyType.Partner && BattleController.Singleton.Player.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2010508"))
		{
			Debug.LogError("伙伴死亡，给玩家提供了" + (int)((float)BattleController.Singleton.Player.battleDataBehaviour.battleData.外功攻击 * 0.05f) + "点外功攻击");
			Debug.LogError("伙伴死亡，给玩家提供了" + (int)((float)BattleController.Singleton.Player.battleDataBehaviour.battleData.内功攻击 * 0.05f) + "点内功攻击");
			BattleController.Singleton.Player.battleDataBehaviour.battleData.外功攻击 += (int)((float)BattleController.Singleton.Player.battleDataBehaviour.battleData.外功攻击 * 0.05f);
			BattleController.Singleton.Player.battleDataBehaviour.battleData.内功攻击 += (int)((float)BattleController.Singleton.Player.battleDataBehaviour.battleData.内功攻击 * 0.05f);
			GamePlaySingleton<BuffManager>.Instance.AddBuff(BattleController.Singleton.Player, 20105080).BuffTips = "<color=green>外功攻击+" + (int)((float)BattleController.Singleton.Player.battleDataBehaviour.battleData.外功攻击 * 0.05f) + "</color>\n<color=green>内功攻击+" + (int)((float)BattleController.Singleton.Player.battleDataBehaviour.battleData.内功攻击 * 0.05f) + "</color>";
		}
		BattleARPG.Instance.DelayDoSomething(0.1f, delegate
		{
			if (!base.Hero.CurrentState.StateName.Contains("倒地") && !base.Hero.CurrentState.StateName.Contains("死亡"))
			{
				base.Hero.ChangeStateNoCtr(base.Hero.DieAnimation, isLoop: false, 0.03f, base.Hero.FrameTime);
			}
			base.FSM.CouldChange = false;
		});
	}

	public void CheckDieAgine()
	{
	}

	public override void Execute()
	{
	}

	public override void Exit()
	{
	}

	public void OnEventAITrigger(EventAI e)
	{
	}
}
