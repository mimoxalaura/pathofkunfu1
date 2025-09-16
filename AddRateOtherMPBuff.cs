using ActionFrame.Runtime;

public class AddRateOtherMPBuff : BattleBuffBase
{
	public string strValue;

	public float rate;

	public AddRateOtherMPBuff()
	{
		ResetBuff();
		showName = "内";
	}

	public override bool IsActiveBuff()
	{
		return rate >= 0f;
	}

	public override void InitValue(ESkeletonAnimation hero)
	{
		base.InitValue(hero);
		SetRate(hero);
	}

	public void SetRate(ESkeletonAnimation hero)
	{
		rate = 0f;
		if (hero != null && !string.IsNullOrWhiteSpace(strValue))
		{
			rate = hero.battleDataBehaviour.battleData.GetValueFloat(strValue);
		}
	}

	public override void ResetBuff()
	{
		strValue = null;
		IsAliveAllTime = false;
	}
}
