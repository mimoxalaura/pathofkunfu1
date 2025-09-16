using ActionFrame.Runtime;
using UnityEngine;
using UnityEngine.UI;

public abstract class FiniteState
{
	public int ID { get; set; }

	public string ExtraData { get; set; }

	public bool Paused { get; set; }

	public Transform Target { get; set; }

	public Text AnimText { get; set; }

	public FiniteStateMachine FSM { get; set; }

	public EnemyLogic Logic { get; set; }

	public ESkeletonAnimation Hero { get; set; }

	public int Level { get; set; }

	public virtual void Enter()
	{
		Paused = false;
	}

	public virtual void Execute()
	{
		_ = Paused;
	}

	public virtual void PhyExecute()
	{
		_ = Paused;
	}

	public virtual void Exit()
	{
	}

	public virtual void ControlAnimPara()
	{
	}

	public virtual void SwitchState()
	{
	}
}
