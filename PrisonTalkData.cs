using System.Collections.Generic;

public struct PrisonTalkData
{
	public enum Type
	{
		None,
		CellDoor,
		CellDoorOutSide,
		PrisonGuard,
		BuyPrisonKey,
		PrisonGuard_Catch,
		Box,
		LastMeal,
		BeforeExecution,
		NpcBreakExecution,
		AfterExecution,
		PlayerBreakExecution,
		PlayerBreakExecution_GiveWeapon
	}

	public Type type;

	public int id;

	public CaptorsData captorsData;

	public List<int> teamNpcIdList;

	public List<NpcEntity> executionPrisonGuardList;

	public List<int> breakExecutionNpcIdList;

	public int recordArrestNum;

	public PrisonTalkData(Type type, int id, CaptorsData captorsData = null, List<int> teamNpcIdList = null, List<NpcEntity> executionPrisonGuardList = null, List<int> breakExecutionNpcIdList = null, int recordArrestNum = 0)
	{
		this.type = type;
		this.id = id;
		this.captorsData = captorsData;
		this.teamNpcIdList = teamNpcIdList;
		this.executionPrisonGuardList = executionPrisonGuardList;
		this.breakExecutionNpcIdList = breakExecutionNpcIdList;
		this.recordArrestNum = recordArrestNum;
	}
}
