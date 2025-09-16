public class AttackRateBuff : BattleBuffBase
{
	public float rate;

	public AttackRateBuff()
	{
		ResetBuff();
		showName = "攻";
	}

	public override bool IsActiveBuff()
	{
		return rate > 0f;
	}
}
