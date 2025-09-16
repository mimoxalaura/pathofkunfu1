using System.Collections.Generic;

public struct GenGangNpcParams
{
	public List<int> sectNpcIdList;

	public List<int> otherNpcIdList;

	public Dictionary<int, WuxueData> wuXueDataDict;

	public Dictionary<string, WuxueItemData> wuXueItemDataDict;

	public List<int> flyingSkillList;

	public List<string> flyingSkillChildList;

	public List<int> internalSkillList;

	public List<string> internalSkillChildList;
}
