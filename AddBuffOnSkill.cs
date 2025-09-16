using System.Collections.Generic;
using ActionFrame.Runtime;
using GProject.Data;

public class AddBuffOnSkill : BattleBuffBase
{
	public string skillId;

	private List<string> listStrAddBuff;

	public AddBuffOnSkill()
	{
		buffType = BuffActiveType.buff;
		showName = "技";
	}

	public override bool IsAlive()
	{
		return true;
	}

	public void SetListStrAddBuff(List<string> _listStrAddBuff)
	{
		listStrAddBuff = _listStrAddBuff;
	}

	public void OnSkill(ESkeletonAnimation hero, BattleSkillData battleSkillData)
	{
		if (battleSkillData != null && battleSkillData.name.Equals(skillId))
		{
			BattleBuffBase battleBuffBase = BattleBuffFactory.CreateBuffByStringList(listStrAddBuff, hero);
			if (hero != null && battleBuffBase != null)
			{
				hero.AddBuff(battleBuffBase);
			}
		}
	}
}
