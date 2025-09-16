public struct ScriptTalkData
{
	public enum Type
	{
		None,
		EscortCart,
		Prison,
		RandomBox,
		PracticeRoom
	}

	public Type type;

	public EscortCartTalkData escortCartTalkData;

	public PrisonTalkData prisonTalkData;

	public RandomBoxTalkData randomBoxTalkData;

	public PracticeRoomTalkData practiceRoomTalkData;

	public ScriptTalkData(Type type)
	{
		this = default(ScriptTalkData);
		this.type = type;
	}
}
