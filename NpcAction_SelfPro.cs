public class NpcAction_SelfPro : NpcAction_Self
{
	public NpcAction_SelfPro(int actionId, int npcId)
		: base(actionId, npcId)
	{
		base.ActionType = NpcActionType.ActionSelfPro;
	}

	public override dynamic GetActionConf()
	{
		if (!Singleton<GDataManager>.Instance.dicProAction.TryGetValue(base.ActionId, out var value))
		{
			OnConfError();
		}
		return value;
	}
}
