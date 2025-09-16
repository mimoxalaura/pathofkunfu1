public class DefenseBuff : BattleBuffBase
{
	public int value;

	public DefenseBuff()
	{
		ResetBuff();
		showName = "防";
	}

	public override bool IsActiveBuff()
	{
		return value > 0;
	}
}
