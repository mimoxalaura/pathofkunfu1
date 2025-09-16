using System.Collections.Generic;

public class FiniteStateMachine
{
	public Dictionary<int, FiniteState> StateDict = new Dictionary<int, FiniteState>();

	public FiniteState CurState { get; set; }

	public FiniteState LastState { get; set; }

	public bool CouldChange { get; set; } = true;

	public FiniteState GetState(int _ID)
	{
		if (StateDict.ContainsKey(_ID))
		{
			return StateDict[_ID];
		}
		return null;
	}

	public void AddState(FiniteState _NewState)
	{
		int iD = _NewState.ID;
		if (!StateDict.ContainsKey(iD))
		{
			StateDict.Add(iD, _NewState);
		}
	}

	public void RemoveState(int _ID)
	{
		if (StateDict.ContainsKey(_ID))
		{
			StateDict.Remove(_ID);
		}
	}

	public void SetInitState(int _ID)
	{
		if (CurState == null)
		{
			CurState = StateDict[_ID];
			LastState = CurState;
			CurState.Enter();
		}
	}

	public void ChangeState(int _ID)
	{
		if (CouldChange)
		{
			ChangeState(_ID, "");
		}
	}

	public void ChangeState(EnemyState state)
	{
		if (CouldChange)
		{
			ChangeState((int)state, "");
		}
	}

	public void ChangeState(int _ID, string _Extra)
	{
		if (CouldChange)
		{
			CurState.Exit();
		}
		LastState = CurState;
		CurState = StateDict[_ID];
		CurState.ExtraData = _Extra;
		CurState.Enter();
	}

	public void ExecuteState()
	{
		CurState.Execute();
	}

	public bool CheckState(int _ID)
	{
		return CurState.ID == _ID;
	}
}
