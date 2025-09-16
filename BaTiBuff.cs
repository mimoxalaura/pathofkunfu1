public class BaTiBuff : BattleBuffBase
{
	public BaTiBuff()
	{
		ResetBuff();
		showName = "霸";
	}

	public override bool IsActiveBuff()
	{
		return true;
	}
}
