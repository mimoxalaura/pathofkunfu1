using ActionFrame.Runtime;
using UnityEngine;

public class CszqAddBuff : BattleBuffBase
{
	public int value;

	public CszqAddBuff()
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
			hero.battleDataBehaviour.battleData.真气 += value;
		}
		Debug.LogError($"buff:  初始真气加减：{value}  初始真气为：{hero.battleDataBehaviour.battleData.真气}");
	}
}
