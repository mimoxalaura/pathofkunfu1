using System.Drawing;

public class MTaskActionInfo_NpcMotion : MTaskActionInfo
{
	public int npcIndex;

	public int map = 12000;

	public SIntVector2 position;

	public NpcMoveType moveType;

	public MTaskActionInfo_NpcMotion()
	{
		base.mTaskActionType = MTaskActionType.NpcMotion;
		position = new SIntVector2();
	}

	public override void DoAction()
	{
		NPCData npcDataByIndex = MTaskManager.GetNpcDataByIndex(npcIndex);
		if (npcDataByIndex != null)
		{
			_ = map;
			if (map == 0)
			{
				_ = npcDataByIndex.birthplace;
			}
			Point point = position;
			switch (moveType)
			{
			case NpcMoveType.Blink:
				npcDataByIndex.SetPoint(point, map, warpEntity: true);
				break;
			case NpcMoveType.Fly:
				npcDataByIndex.entity?.PlayFlyStart(point);
				break;
			case NpcMoveType.Walk:
				npcDataByIndex.SetDestination(map, point, moveType);
				break;
			case NpcMoveType.Run:
				npcDataByIndex.SetDestination(map, point, moveType);
				break;
			}
		}
	}
}
