public class AttackBuff : BattleBuffBase
{
	public int value;

	public AttackBuff()
	{
		ResetBuff();
		showName = "攻";
	}

	public override bool IsActiveBuff()
	{
		return value > 0;
	}
}
