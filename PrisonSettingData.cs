using System.Collections.Generic;
using MiniExcelLibs.Attributes;

public class PrisonSettingData
{
	[ExcelIgnore(true)]
	public (int love, int arrest) breakPrisonAddValue;

	public int buyPrisonKeyPrice { get; set; }

	public int buyPrisonBoxItemPrice { get; set; }

	public string prisonTermListStr { get; set; }

	[ExcelIgnore(true)]
	public List<int> prisonTermList { get; set; }

	public int deathPenaltyTime { get; set; }

	public int monsterTeamId { get; set; }

	public int playerExecutionBattleVectoryArrest { get; set; }

	public int relationshipNpcPrisonDenominator { get; set; }

	public int relationshipNpcPrisonTerm { get; set; }

	public string breakPrisonAddValueStr { get; set; }

	public int relationshipNpcDeathPenaltyDenominator { get; set; }

	public int breakExecutionFailedArrest { get; set; }

	public int randomEventCheckInterval { get; set; }

	public int randomEventCD { get; set; }

	public int randomEventNumLimit { get; set; }

	public void OnInit()
	{
		prisonTermList = prisonTermListStr.ToIntList();
		List<int> list = breakPrisonAddValueStr.ToIntList();
		breakPrisonAddValue.love = list[0];
		breakPrisonAddValue.arrest = list[1];
	}
}
