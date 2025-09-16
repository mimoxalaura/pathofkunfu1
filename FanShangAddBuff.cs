using ActionFrame.Runtime;
using UnityEngine;

public class FanShangAddBuff : BattleBuffBase
{
	public int value;

	public FanShangAddBuff()
	{
		ResetBuff();
		showName = null;
	}

	public override bool IsActiveBuff()
	{
		return true;
	}

	public override void InitValue(ESkeletonAnimation hero)
	{
		base.InitValue(hero);
		if (value > 0)
		{
			hero.battleDataBehaviour.battleData.反伤 += value;
		}
		Debug.LogError($"buff:  反伤加减：{value}  反伤：{hero.battleDataBehaviour.battleData.反伤}");
	}
}
