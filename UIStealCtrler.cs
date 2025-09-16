using System;
using System.Collections.Generic;
using System.Linq;
using GProject;
using UnityEngine;

public static class UIStealCtrler
{
	private static StealGlobalData _stealGlobalConf;

	private static List<int> _conf_levelRange;

	private static List<int> _conf_timeLimit;

	private static List<int> _conf_unlockSize;

	private static List<List<int>> _conf_resultQuota;

	private static List<int> _conf_resultCostTime;

	private static float? _conf_OpenTime;

	private static List<int> _conf_priceLevel;

	private static List<List<int>> _conf_priceQuota;

	public static StealInfo currStealInfo;

	public static StealGlobalData stealGlobalConf
	{
		get
		{
			_stealGlobalConf = _stealGlobalConf ?? Singleton<GDataManager>.Instance.dicStealGlobal?[1];
			return _stealGlobalConf;
		}
	}

	public static List<int> conf_levelRange
	{
		get
		{
			_conf_levelRange = _conf_levelRange ?? stealGlobalConf.AttrValue.ToIntList('_');
			return _conf_levelRange;
		}
	}

	public static int levelMax => conf_levelRange.Count - 1;

	public static List<int> conf_timeLimit
	{
		get
		{
			if (_conf_timeLimit == null)
			{
				_conf_timeLimit = stealGlobalConf.TimeLimit.ToIntList('_');
				if (_conf_timeLimit.Count <= levelMax)
				{
					Debug.LogError("stealGlobalConf.TimeLimit 配置错误");
				}
				foreach (int item in _conf_timeLimit)
				{
					if (item <= 0)
					{
						Debug.LogError("stealGlobalConf.TimeLimit 配置错误");
					}
				}
			}
			return _conf_timeLimit;
		}
	}

	public static List<int> conf_unlockSize
	{
		get
		{
			if (_conf_unlockSize == null)
			{
				_conf_unlockSize = stealGlobalConf.UnlockSize.ToIntList('_');
				if (_conf_unlockSize.Count <= levelMax)
				{
					Debug.LogError("stealGlobalConf.UnlockSize 配置错误");
				}
				foreach (int item in _conf_unlockSize)
				{
					if (item <= 0)
					{
						Debug.LogError("stealGlobalConf.UnlockSize 配置错误");
					}
				}
			}
			return _conf_unlockSize;
		}
	}

	public static List<List<int>> conf_resultQuota
	{
		get
		{
			if (_conf_resultQuota == null)
			{
				List<string> list = stealGlobalConf.ResultQuota.ToStringList('|');
				if (list.Count <= levelMax)
				{
					Debug.LogError("stealGlobalConf.ResultQuota 配置错误");
				}
				_conf_resultQuota = new List<List<int>>();
				for (int i = 0; i < list.Count; i++)
				{
					List<int> list2 = list[i].ToIntList('_');
					if (list2.Count != Enum.GetNames(typeof(StealBagItemResult)).Length)
					{
						Debug.LogError("stealGlobalConf.ResultQuota 栏位类型配置错误:" + i);
					}
					_conf_resultQuota.Add(list2);
				}
			}
			return _conf_resultQuota;
		}
	}

	public static List<int> conf_resultCostTime
	{
		get
		{
			if (_conf_resultCostTime == null)
			{
				_conf_resultCostTime = stealGlobalConf.ResultCostTime.ToIntList('_');
				if (_conf_resultCostTime.Count != Enum.GetNames(typeof(StealBagItemResult)).Length)
				{
					Debug.LogError("stealGlobalConf.ResultCostTime 配置长度与类型数量不匹配");
				}
			}
			return _conf_resultCostTime;
		}
	}

	public static float conf_OpenTime
	{
		get
		{
			if (!_conf_OpenTime.HasValue)
			{
				_conf_OpenTime = (float)stealGlobalConf.OpenTime * 0.001f;
			}
			return _conf_OpenTime ?? 1f;
		}
	}

	public static List<int> conf_priceLevel
	{
		get
		{
			if (_conf_priceLevel == null)
			{
				_conf_priceLevel = stealGlobalConf.PriceLevel.ToIntList('_');
				int num = 0;
				for (int i = 0; i < _conf_priceLevel.Count; i++)
				{
					int num2 = _conf_priceLevel[i];
					if (num2 < num || num2 > 100 || num2 < 0)
					{
						Debug.LogError("stealGlobalConf.PriceLevel 配置错误");
					}
					num = num2;
				}
			}
			return _conf_priceLevel;
		}
	}

	public static List<List<int>> conf_priceQuota
	{
		get
		{
			if (_conf_priceQuota != null)
			{
				return _conf_priceQuota;
			}
			List<string> list = stealGlobalConf.PriceQuota.ToStringList('|');
			if (list.Count <= levelMax)
			{
				Debug.LogError("stealGlobalConf.PriceQuota 配置错误");
			}
			_conf_priceQuota = new List<List<int>>();
			for (int i = 0; i < list.Count; i++)
			{
				List<int> list2 = list[i].ToIntList('_');
				if (list2.Count != conf_priceLevel.Count)
				{
					Debug.LogError("stealGlobalConf.PriceQuota 价值区间长度不匹配:" + i);
				}
				for (int j = 0; j < list2.Count; j++)
				{
					if (j > 0)
					{
						list2[j] += list2[j - 1];
					}
				}
				_conf_priceQuota.Add(list2);
			}
			return _conf_priceQuota;
		}
	}

	public static void StartSteal(NPCData target, Action cb_succ, Action cb_fail)
	{
		currStealInfo = CreateStealInfo(target);
		currStealInfo.cb_succ = cb_succ;
		currStealInfo.cb_fail = cb_fail;
		if (currStealInfo == null)
		{
			Debug.LogError("StartSteal error");
		}
		else
		{
			UIManager.Instance.OpenUI("UISteal");
		}
	}

	public static void EndSteal(StealResult stealResult)
	{
		UIManager.Instance.CloseUI("UISteal");
		if (currStealInfo == null)
		{
			return;
		}
		if (stealResult == StealResult.Succeed)
		{
			currStealInfo.cb_succ?.Invoke();
			foreach (StealBagItemInfo bagItem in currStealInfo.bagItemList)
			{
				if (bagItem.state == StealBagItemState.Open && bagItem.result == StealBagItemResult.Item)
				{
					currStealInfo.target.RemoveItem(bagItem.stealble.GetConfId(), 1, bagItem.stealble);
					AddStealbleToPlayer(bagItem.stealble);
				}
			}
		}
		else
		{
			currStealInfo.cb_fail?.Invoke();
		}
		currStealInfo = null;
	}

	private static int GetStealLevel(NPCData target)
	{
		int result = 0;
		RoleAttributeType attrType = (RoleAttributeType)stealGlobalConf.AttrType;
		int myAttributeValue = FunTool.GetMyAttributeValue(attrType);
		int npcAttributeValue = FunTool.GetNpcAttributeValue(target, attrType);
		if (npcAttributeValue == 0)
		{
			return levelMax;
		}
		int num = myAttributeValue * 100 / npcAttributeValue;
		for (int num2 = levelMax; num2 >= 0; num2--)
		{
			int num3 = conf_levelRange[num2];
			if (num >= num3)
			{
				result = num2;
				break;
			}
		}
		return result;
	}

	private static int GetPriceLevelByQuota(int quotaProb, int level)
	{
		List<int> list = conf_priceQuota[level];
		for (int i = 0; i < list.Count; i++)
		{
			int num = list[i];
			if (quotaProb < num)
			{
				return i;
			}
		}
		return list.Count - 1;
	}

	private static (int start, int end) GetPriceLevelIndexRange(int total, int priceLv)
	{
		int value = conf_priceLevel[priceLv];
		int value2 = ((priceLv + 1 < conf_priceLevel.Count) ? conf_priceLevel[priceLv + 1] : 99);
		value2 = Math.Clamp(value2, 0, 99);
		value = Math.Clamp(value, 0, value2);
		return (start: (int)MathF.Floor((float)(total * value) * 0.01f), end: (int)MathF.Floor((float)(total * value2) * 0.01f));
	}

	private static StealInfo CreateStealInfo(NPCData target)
	{
		int stealLevel = GetStealLevel(target);
		List<IStealble> allStealble = target.GetAllStealble();
		allStealble = allStealble.OrderByDescending((IStealble x) => x.GetBuyPrice()).ToList();
		StealInfo stealInfo = new StealInfo();
		stealInfo.level = stealLevel;
		stealInfo.target = target;
		stealInfo.timeLimit = (float)conf_timeLimit[stealLevel] * 0.001f;
		stealInfo.timePast = 0f;
		stealInfo.unlockSize = conf_unlockSize[stealLevel];
		stealInfo.bagItemList = new List<StealBagItemInfo>();
		List<int> list = conf_resultQuota[stealLevel];
		List<StealResultQuotaInfo> list2 = new List<StealResultQuotaInfo>();
		int val = list[0];
		val = Math.Min(val, allStealble.Count);
		for (int num = 0; num < val; num++)
		{
			int quotaProb = UnityEngine.Random.Range(1, 100);
			int priceLevelByQuota = GetPriceLevelByQuota(quotaProb, stealLevel);
			(int start, int end) priceLevelIndexRange = GetPriceLevelIndexRange(allStealble.Count, priceLevelByQuota);
			int item = priceLevelIndexRange.start;
			int item2 = priceLevelIndexRange.end;
			quotaProb = UnityEngine.Random.Range(item, item2);
			IStealble stealble = allStealble[quotaProb];
			allStealble.RemoveAt(quotaProb);
			StealResultQuotaInfo item3 = new StealResultQuotaInfo(StealBagItemResult.Item, stealble);
			list2.Add(item3);
		}
		val = list[2];
		for (int num2 = 0; num2 < val; num2++)
		{
			StealResultQuotaInfo item4 = new StealResultQuotaInfo(StealBagItemResult.Alert);
			list2.Add(item4);
		}
		val = stealInfo.unlockSize * stealInfo.unlockSize - list2.Count;
		for (int num3 = 0; num3 < val; num3++)
		{
			StealResultQuotaInfo item5 = new StealResultQuotaInfo(StealBagItemResult.Empty);
			list2.Add(item5);
		}
		int num4 = 0;
		int num5 = (int)Mathf.Floor((float)stealInfo.unlockSize * 0.5f);
		for (int num6 = -3; num6 <= 3; num6++)
		{
			for (int num7 = -3; num7 <= 3; num7++)
			{
				StealBagItemInfo stealBagItemInfo = new StealBagItemInfo();
				num4 = (stealBagItemInfo.index = num4 + 1);
				stealBagItemInfo.pos = new Vector2(num6, num7);
				stealBagItemInfo.state = StealBagItemState.Unknow;
				if (Math.Abs(num6) > num5 || Math.Abs(num7) > num5)
				{
					stealBagItemInfo.state = StealBagItemState.Lock;
				}
				stealBagItemInfo.result = StealBagItemResult.Empty;
				if (stealBagItemInfo.state != StealBagItemState.Lock)
				{
					if (list2.Count == 0)
					{
						Debug.LogError("配额表数量与有效栏位数量不匹配");
						break;
					}
					StealResultQuotaInfo item6 = FunTool.GetRandomItemListInCollection(list2, 1)[0];
					list2.Remove(item6);
					stealBagItemInfo.result = item6.result;
					stealBagItemInfo.stealble = item6.stealble;
				}
				stealInfo.bagItemList.Add(stealBagItemInfo);
			}
		}
		return stealInfo;
	}

	public static string GetStealResultStateTip(StealBagItemInfo info, NPCData target)
	{
		return info.result switch
		{
			StealBagItemResult.Item => Singleton<LanguageManager>.Instance.GetTextByKey("UISteal_StateTip_Item", info.stealble.GetConfName()), 
			StealBagItemResult.Empty => Singleton<LanguageManager>.Instance.GetTextByKey("UISteal_StateTip_Empty", target.name), 
			StealBagItemResult.Alert => Singleton<LanguageManager>.Instance.GetTextByKey("UISteal_StateTip_Alert", target.name), 
			_ => string.Empty, 
		};
	}

	public static float GetStealResultCostTime(StealBagItemResult result)
	{
		return (float)conf_resultCostTime[(int)result] * 0.001f;
	}

	private static void AddStealbleToPlayer(IStealble stealble, int num = 1)
	{
		if (stealble == null)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData != null)
		{
			if (stealble.GetConfType() == ItemStyle.Item_Zb)
			{
				MyEuipData item = stealble as MyEuipData;
				playerData.listMyEuipData = playerData.listMyEuipData ?? new List<MyEuipData>();
				playerData.listMyEuipData.Add(item);
			}
			else
			{
				MyItemData myItemData = stealble as MyItemData;
				Singleton<PlayerDataManager>.Instance.AddItem(myItemData.GetConfId(), num, 0, showTip: true, null, myItemData);
			}
		}
	}
}
