using GProject.Data;

public class DebuffHurtBuff : BattleBuffBase
{
	public int hurt;

	public DebuffHurtBuff()
	{
		buffType = BuffActiveType.buff;
		IsAliveAllTime = false;
		showName = "负";
	}
}
