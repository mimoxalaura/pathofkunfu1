using System;
using System.Collections.Generic;
using GProject;
using Newtonsoft.Json;

[Serializable]
public class ImprisonInfo
{
	public int prisonId;

	public int cellId;

	public int npcId;

	public long imprisonTimeStamp;

	public bool isDeathPenalty;

	public int recordArrestNum;

	public List<int> togetherImprisonTeamNpcIdList = new List<int>();

	public List<MyItemData> takeItemOnImprisonList = new List<MyItemData>();

	public List<string> takeEquipGuidOnImprisonList = new List<string>();

	public List<MyItemData> takeMiJiItemOnImprisonList = new List<MyItemData>();

	public Dictionary<string, int> takeBodyEquipGuidOnImprisonDict = new Dictionary<string, int>();

	public string npcAvatarName;

	[JsonIgnore]
	public PrisonData PrisonData => Singleton<GDataManager>.Instance.prisonDataDict[prisonId];

	[JsonIgnore]
	public PrisonCellData CellData => Singleton<GDataManager>.Instance.prisonCellDataDict[cellId];

	public ImprisonInfo(int prisonId, int cellId, int npcId, long imprisonTimeStamp, bool isDeathPenalty)
	{
		this.prisonId = prisonId;
		this.cellId = cellId;
		this.npcId = npcId;
		this.imprisonTimeStamp = imprisonTimeStamp;
		this.isDeathPenalty = isDeathPenalty;
	}
}
