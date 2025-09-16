using ActionFrame.Runtime;

public class BigAttackOnHurtBuff : BattleBuffBase
{
	public BattleBuffBase buffAdd;

	public BigAttackOnHurtBuff()
	{
		ResetBuff();
		showName = "重";
	}

	public override bool IsActiveBuff()
	{
		if (buffAdd != null)
		{
			return buffAdd.IsActiveBuff();
		}
		return true;
	}

	public void OnBigAttackOnHurt(ESkeletonAnimation hero)
	{
		if (!(hero == null) && buffAdd != null)
		{
			hero.AddBuff(buffAdd.Copy());
		}
	}
}
