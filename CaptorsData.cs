using System.Collections.Generic;
using UnityEngine;

public class CaptorsData
{
	public string guid;

	public int type;

	public int goOnPatrolID;

	public int againstPoint;

	public int followUpPoint;

	public NPCData npcData;

	public bool isCatch = true;

	public void UpdateNpcData(GoOnPatrolConfig config)
	{
		Singleton<GDataManager>.Instance.LoadListNameData();
		int num = Random.Range(1, 2);
		(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(num == 1);
		Dictionary<CreateRoleBodyDataStyle, int> dictionary = new Dictionary<CreateRoleBodyDataStyle, int>();
		if (!string.IsNullOrEmpty(config.CaptorsStyle))
		{
			List<string> list = config.CaptorsStyle.ToStringList('|');
			for (int i = 0; i < list.Count; i++)
			{
				if (!string.IsNullOrEmpty(list[i]))
				{
					List<int> list2 = list[i].ToIntList('_');
					dictionary.Add((CreateRoleBodyDataStyle)list2[0], list2[1]);
				}
			}
		}
		NpcTempData npcTempData = new NpcTempData
		{
			id = Random.Range(1, config.CaptorsNum) * Random.Range(100, 1000) + config.ID,
			name = (aRangeName.Item1 + aRangeName.Item2).GetCaptorsName(),
			sex = num,
			attribute = config.CaptorsAttribute,
			map = config.MapID,
			outfitValue = dictionary
		};
		NPCData temporarilyNpcData = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcTempData);
		temporarilyNpcData.nameM = aRangeName.Item2;
		temporarilyNpcData.nameX = aRangeName.Item1;
		temporarilyNpcData.dialogTsID = 300;
		npcData = temporarilyNpcData;
	}

	public void SetDieState()
	{
		npcData.name += "(尸首)";
		npcData.dialogTsID = 107;
		npcData.alive = 2;
		npcData.deathType = NpcDeathType.Killed;
	}
}
