public class DefenseRateBuff : BattleBuffBase
{
	public float rate;

	public DefenseRateBuff()
	{
		ResetBuff();
		showName = "防";
	}

	public override bool IsActiveBuff()
	{
		return rate > 0f;
	}
}
