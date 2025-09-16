using ActionFrame.Runtime;
using GProject.Data;

public class BattleBuffBase
{
	public string showName;

	public BuffActiveType buffType = BuffActiveType.buff;

	public BossBuffType bossBuffType;

	public float myBloodShowBuffer;

	public bool IsAliveAllTime;

	public float aliveTime;

	public BattleBuffBase()
	{
		ResetBuff();
	}

	public virtual void ResetBuff()
	{
		buffType = BuffActiveType.buff;
		IsAliveAllTime = false;
	}

	public virtual void InitValue(ESkeletonAnimation hero)
	{
	}

	public virtual void OnRemoveBuff(ESkeletonAnimation hero)
	{
	}

	public virtual void UpdateTime(ref float time, ESkeletonAnimation hero)
	{
		if (!IsAliveAllTime)
		{
			aliveTime -= time;
		}
	}

	public virtual bool IsAlive()
	{
		if (IsAliveAllTime)
		{
			return IsAliveAllTime;
		}
		return aliveTime > float.Epsilon;
	}

	public virtual bool IsActiveBuff()
	{
		return buffType == BuffActiveType.buff;
	}
}
