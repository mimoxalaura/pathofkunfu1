public class AddAttackSpeedBZhaoBuff : BattleBuffBase
{
	public float rate;

	public override bool IsActiveBuff()
	{
		return rate > 0f;
	}
}
