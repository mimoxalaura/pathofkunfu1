using System.Collections.Generic;
using ActionFrame.Runtime;

public struct BattleDungeonInitParams
{
	public enum Mode
	{
		SingeBattleRoom,
		Dungeon,
		PracticeRoom
	}

	public Mode mode;

	public int xiuweiReward;

	public int otherZbReward;

	public List<int> otherZbJingJieList;

	public int battleSceneId;

	public int monsterTeamId;

	public List<BattleData> battleDataList;

	public int dungeonId;
}
