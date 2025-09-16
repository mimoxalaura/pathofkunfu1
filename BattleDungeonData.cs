using BattleScene;
using MiniExcelLibs.Attributes;

public class BattleDungeonData
{
	public int id { get; set; }

	public int firstBattleGroupId { get; set; }

	public int finalBattleGroupId { get; set; }

	public string firstBattleGroupPosStr { get; set; }

	[ExcelIgnore(true)]
	public Pos firstBattleGroupPos { get; set; }

	public int unlockAttribute { get; set; }

	public int recommendAttribute { get; set; }

	public long cd { get; set; }

	public void OnInit()
	{
		firstBattleGroupPos = firstBattleGroupPosStr;
	}
}
