public class RefreshData
{
	public int id { get; set; }

	public string name { get; set; }

	public int map { get; set; }

	public int lv { get; set; }

	public string icon { get; set; }

	public int species { get; set; }

	public int number { get; set; }

	public string pos { get; set; }

	public int talkId { get; set; }

	public int monsterTeamId { get; set; }

	public int monsterId { get; set; }

	public long time { get; set; }

	public string Style { get; set; }

	public int gameMode { get; set; }

	public bool IsMatchGameMode()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			return false;
		}
		if (playerData.isSandBoxMode)
		{
			return gameMode != 1;
		}
		return gameMode != 2;
	}
}
