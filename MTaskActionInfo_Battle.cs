using System;
using Newtonsoft.Json;

public class MTaskActionInfo_Battle : MTaskActionInfo
{
	public int npcIndex;

	public int battleId;

	[JsonIgnore]
	public Action<bool> callback_battleResult;

	public MTaskActionInfo_Battle()
	{
		base.mTaskActionType = MTaskActionType.None;
	}

	public override void DoAction()
	{
		NPCData npcDataByIndex = MTaskManager.GetNpcDataByIndex(npcIndex);
		if (npcDataByIndex != null)
		{
			Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(npcDataByIndex, jqNpc: false, delegate(bool isWin)
			{
				callback_battleResult?.Invoke(isWin);
			}, isDropGear: false, GetAttackSceneId(), isNoPartner: true);
		}
	}

	private int GetAttackSceneId()
	{
		if (MapManager.Instance == null)
		{
			return 0;
		}
		TileView tileView = MapManager.Instance.GetTileView(MapManager.Instance.Player.currentPoint);
		if (tileView == null)
		{
			return 0;
		}
		string customAttributeByKey = tileView.GetCustomAttributeByKey("Fightbackground");
		if (!(customAttributeByKey == string.Empty))
		{
			return int.Parse(customAttributeByKey);
		}
		return 0;
	}
}
