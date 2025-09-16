using ActionFrame.Runtime;

public class CheckEffectBuff : BattleBuffBase
{
	public CheckEffectBuff()
	{
		ResetBuff();
		showName = null;
		aliveTime = 1f;
		IsAliveAllTime = true;
	}

	public override bool IsActiveBuff()
	{
		return true;
	}

	public override void UpdateTime(ref float time, ESkeletonAnimation hero)
	{
		if (hero.IsWudi())
		{
			hero.AddGhostCompomentBaoTi(hero._gameObject, isBati: false);
		}
		else if (hero.IsBati())
		{
			hero.AddGhostCompomentBaoTi(hero._gameObject);
		}
		else
		{
			hero.HideGhostBaoTiAndWudi();
		}
	}

	public override void OnRemoveBuff(ESkeletonAnimation hero)
	{
		base.OnRemoveBuff(hero);
		hero.RemoveGhostBaoTi();
	}
}
