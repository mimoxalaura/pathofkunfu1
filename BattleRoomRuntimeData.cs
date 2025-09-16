using System.Collections.Generic;
using BattleScene;

public class BattleRoomRuntimeData
{
	public bool IsClear;

	public int ID { get; private set; }

	public bool IsBossRoom { get; private set; }

	public HashSet<BattleGetItem> NotGetAwardSet { get; private set; } = new HashSet<BattleGetItem>();

	public Dictionary<int, int> TouchLifeObjHpDict { get; private set; } = new Dictionary<int, int>();

	public BattleRoomPreloadAssets PreloadAssets { get; private set; }

	public Dictionary<int, MapPortData> MapPortDataDict { get; private set; }

	public void Init(int id, bool isBossRoom, Dictionary<int, MapPortData> mapPortDataDict)
	{
		ID = id;
		IsBossRoom = isBossRoom;
		MapPortDataDict = mapPortDataDict;
		PreloadAssets = new BattleRoomPreloadAssets();
	}
}
