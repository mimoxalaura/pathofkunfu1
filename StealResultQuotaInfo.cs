using GProject;

public struct StealResultQuotaInfo
{
	public StealBagItemResult result;

	public IStealble stealble;

	public StealResultQuotaInfo(StealBagItemResult result, IStealble stealble = null)
	{
		this.result = result;
		this.stealble = stealble;
	}
}
