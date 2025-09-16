using ActionFrame.Runtime;
using UnityEngine;

public class HuiXueRateBuff : BattleBuffBase
{
	public string strValue;

	public float rate;

	public HuiXueRateBuff()
	{
		ResetBuff();
		showName = null;
	}

	public override bool IsActiveBuff()
	{
		return rate >= 0f;
	}

	public override void InitValue(ESkeletonAnimation hero)
	{
		base.InitValue(hero);
		SetRate(hero);
		if (IsAliveAllTime)
		{
			showName = null;
			Debug.LogError("Error:配置了一个永久 回血buff");
		}
	}

	public void SetRate(ESkeletonAnimation hero)
	{
		rate = 0f;
		if (hero != null && !string.IsNullOrWhiteSpace(strValue))
		{
			rate = hero.battleDataBehaviour.battleData.GetValueFloat(strValue);
			if (rate > 10f)
			{
				rate *= 0.01f;
			}
		}
	}

	public override void ResetBuff()
	{
		strValue = null;
		IsAliveAllTime = false;
	}
}
