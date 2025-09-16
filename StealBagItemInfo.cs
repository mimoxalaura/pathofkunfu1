using GProject;
using UnityEngine;

public class StealBagItemInfo
{
	public int index;

	public Vector2 pos;

	public StealBagItemState state = StealBagItemState.Unknow;

	public StealBagItemResult result = StealBagItemResult.Empty;

	public IStealble stealble;
}
