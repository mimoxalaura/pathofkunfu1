public struct EscortCartTalkData
{
	public enum Type
	{
		None,
		PlayerRob,
		HandleEscortNpc,
		AbandonKill,
		GetEscortTask,
		NpcRob,
		HandleRobNpc
	}

	public Type type;

	public EscortCart cart;

	public int agencyId;

	public EscortCartTalkData(Type type, EscortCart cart, int agencyId)
	{
		this.type = type;
		this.cart = cart;
		this.agencyId = agencyId;
	}
}
