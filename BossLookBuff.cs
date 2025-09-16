using ActionFrame.Runtime;

public class BossLookBuff : BattleBuffBase
{
	public BossLookBuff()
	{
		ResetBuff();
		showName = "观";
		aliveTime = 1f;
		IsAliveAllTime = true;
	}

	public override bool IsActiveBuff()
	{
		return true;
	}

	public override void InitValue(ESkeletonAnimation hero)
	{
		base.InitValue(hero);
		WuDiBuff wuDiBuff = BattleBuffFactory.CreateBattleBuff<WuDiBuff>();
		if (wuDiBuff != null)
		{
			wuDiBuff.aliveTime = 1f;
			wuDiBuff.IsAliveAllTime = true;
			hero.AddBuff(wuDiBuff);
		}
	}

	public override void OnRemoveBuff(ESkeletonAnimation hero)
	{
		base.OnRemoveBuff(hero);
		WuDiBuff buff = hero.GetBuff<WuDiBuff>();
		if (buff != null)
		{
			hero.RemoveBuff(buff);
		}
	}

	public override void UpdateTime(ref float time, ESkeletonAnimation hero)
	{
		base.UpdateTime(ref time, hero);
		if (BattleARPG.Instance.IsLittleEnemyDied(hero))
		{
			hero.RemoveBuff(this);
		}
	}
}
