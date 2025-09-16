using System;
using System.Collections.Generic;

public class StealInfo
{
	public int level;

	public int unlockSize = 3;

	public float timeLimit = 10f;

	public float _timePast;

	public List<StealBagItemInfo> bagItemList;

	public NPCData target;

	public UIStealBagItem currSelectedItem;

	public Action cb_succ;

	public Action cb_fail;

	public bool isOnOpening;

	public float timePast
	{
		get
		{
			return _timePast;
		}
		set
		{
			_timePast = Math.Min(value, timeLimit);
		}
	}
}
