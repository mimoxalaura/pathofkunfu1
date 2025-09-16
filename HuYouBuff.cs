using ActionFrame.Runtime;

public class HuYouBuff : BattleBuffBase
{
	private float rate;

	private bool hasGui;

	public HuYouBuff()
	{
		ResetBuff();
		showName = null;
		hasGui = false;
	}

	public override bool IsActiveBuff()
	{
		return true;
	}

	public override void InitValue(ESkeletonAnimation hero)
	{
		base.InitValue(hero);
	}

	public override void UpdateTime(ref float time, ESkeletonAnimation hero)
	{
		base.UpdateTime(ref time, hero);
	}
}
