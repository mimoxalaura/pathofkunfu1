using System.Collections.Generic;
using ActionFrame.Runtime;

public class BaoJiSkillAttackNumBuff : BattleBuffBase
{
	public string strValue;

	public string skillId;

	public List<int> listAttackNum;

	public float rate;

	public BaoJiSkillAttackNumBuff()
	{
		ResetBuff();
		showName = null;
	}

	public void InitBuff(string skillId, string strValue, string strAttackNums)
	{
		RestListAttackNum();
		this.skillId = skillId;
		this.strValue = strValue;
		if (!string.IsNullOrWhiteSpace(strAttackNums))
		{
			listAttackNum = strAttackNums.ToIntList('|');
		}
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
		RestListAttackNum();
	}

	private void RestListAttackNum()
	{
		if (listAttackNum != null)
		{
			listAttackNum.Clear();
			listAttackNum = null;
		}
	}

	internal bool ContainsAttackIndex(int attackIndex)
	{
		if (listAttackNum == null)
		{
			return false;
		}
		return listAttackNum.Contains(attackIndex);
	}
}
