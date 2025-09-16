using System.Collections.Generic;
using MiniExcelLibs.Attributes;

public class PracticeRoomSettingData
{
	public string attributeRangeStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> attributeRange { get; set; }

	public string countdownRangeStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> countdownRange { get; set; }

	public int battleSceneId { get; set; }

	public string monsterTeamIdListStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> monsterTeamIdList { get; set; }

	public float comboBreakInterval { get; set; }

	public void OnInit()
	{
		attributeRange = attributeRangeStr.ToIntList();
		countdownRange = countdownRangeStr.ToIntList();
		monsterTeamIdList = monsterTeamIdListStr.ToIntList();
	}
}
