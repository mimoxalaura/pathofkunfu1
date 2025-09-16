using MiniExcelLibs.Attributes;

public class DebugConfig
{
	public int id { get; set; }

	public int npcActionLog { get; set; }

	public int playerMoveLog { get; set; }

	public int timePauseLog { get; set; }

	[ExcelIgnore(true)]
	public static bool b_npcActionLog => GetConfig().npcActionLog == 1;

	[ExcelIgnore(true)]
	public static bool b_playerMoveLog => GetConfig().playerMoveLog == 1;

	[ExcelIgnore(true)]
	public static bool b_timePauseLog => GetConfig().timePauseLog == 1;

	private static DebugConfig GetConfig()
	{
		return Singleton<GDataManager>.Instance.debugConfig;
	}
}
