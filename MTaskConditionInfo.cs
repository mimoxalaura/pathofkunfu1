using System.Collections.Generic;
using System.Linq;
using Manager;
using Newtonsoft.Json;

public class MTaskConditionInfo
{
	public List<int> params_int { get; set; }

	public MCompareLogical compareLogical { get; set; }

	public string falseTip { get; set; }

	[JsonIgnore]
	private List<MCompareLogical> _compareLogical_allowList { get; set; }

	[JsonIgnore]
	public List<MCompareLogical> compareLogical_allowList
	{
		get
		{
			SetLogicAllowList();
			return _compareLogical_allowList;
		}
	}

	public MTaskConditionType _conditionMode { get; set; } = MTaskConditionType.RoleSex;

	[JsonIgnore]
	public MTaskConditionType conditionMode
	{
		get
		{
			return _conditionMode;
		}
		set
		{
			bool num = _conditionMode != value;
			_conditionMode = value;
			if (num)
			{
				OnChangeType();
			}
		}
	}

	[JsonIgnore]
	public int reqRoleSex
	{
		get
		{
			InitParams();
			return params_int[0];
		}
		set
		{
			InitParams();
			params_int[0] = value;
		}
	}

	[JsonIgnore]
	public int reqNpcIndex
	{
		get
		{
			InitParams();
			return params_int[0];
		}
		set
		{
			InitParams();
			params_int[0] = value;
		}
	}

	[JsonIgnore]
	public int reqNpcLove
	{
		get
		{
			InitParams();
			return params_int[1];
		}
		set
		{
			InitParams();
			params_int[1] = value;
		}
	}

	[JsonIgnore]
	public int reqNpcJiaoQing
	{
		get
		{
			InitParams();
			return params_int[1];
		}
		set
		{
			InitParams();
			params_int[1] = value;
		}
	}

	[JsonIgnore]
	public int reqTaskStartNodeIndexOnGraph
	{
		get
		{
			InitParams();
			return params_int[0];
		}
		set
		{
			InitParams();
			params_int[0] = value;
		}
	}

	[JsonIgnore]
	public TaskStartNodeOptionState reqTaskStartNodeOptionState
	{
		get
		{
			InitParams();
			return (TaskStartNodeOptionState)params_int[1];
		}
		set
		{
			InitParams();
			params_int[1] = (int)value;
		}
	}

	public static MTaskConditionInfo New(MTaskConditionType conditionMode)
	{
		return new MTaskConditionInfo
		{
			_conditionMode = conditionMode
		};
	}

	public static string GetLogicSign(MCompareLogical compareLogical, MLogicSignStyle mLogicSignStyle = MLogicSignStyle.Math)
	{
		switch (compareLogical)
		{
		case MCompareLogical.Equal:
			return mLogicSignStyle switch
			{
				MLogicSignStyle.CnLogic => "等于", 
				MLogicSignStyle.CnInclude => "是", 
				_ => "=", 
			};
		case MCompareLogical.UnEqual:
			return mLogicSignStyle switch
			{
				MLogicSignStyle.CnLogic => "不等于", 
				MLogicSignStyle.CnInclude => "不是", 
				_ => "!=", 
			};
		case MCompareLogical.GreaterEqual:
			if (mLogicSignStyle != MLogicSignStyle.CnLogic)
			{
				return ">=";
			}
			return "大于等于";
		case MCompareLogical.LesserEqual:
			if (mLogicSignStyle != MLogicSignStyle.CnLogic)
			{
				return "<=";
			}
			return "小于等于";
		default:
			return "logic";
		}
	}

	private void InitParams()
	{
		if (params_int == null)
		{
			OnChangeType();
		}
	}

	private void OnChangeType()
	{
		ResetParams();
		_compareLogical_allowList = null;
		SetLogicAllowList();
		if (_compareLogical_allowList != null && _compareLogical_allowList.Count > 0)
		{
			compareLogical = _compareLogical_allowList[0];
		}
	}

	private void ResetParams()
	{
		switch (_conditionMode)
		{
		case MTaskConditionType.RoleSex:
			params_int = new List<int> { 1, 0, 0, 0, 0 };
			break;
		case MTaskConditionType.NpcLove:
			params_int = new List<int> { 1, 50, 0, 0, 0 };
			break;
		case MTaskConditionType.RoleAttributeLv:
			params_int = new List<int> { 1, 0, 0, 0, 0 };
			break;
		case MTaskConditionType.RoleBattleAttr:
			params_int = new List<int> { 1, 1, 0, 0, 0 };
			break;
		case MTaskConditionType.OwnItems:
			params_int = new List<int> { 1002, 100, 0, 0, 0 };
			break;
		case MTaskConditionType.JiaoQing:
			params_int = new List<int> { 1, 12, 1, 0, 0 };
			break;
		case MTaskConditionType.StartNodeState:
			params_int = new List<int> { 0, 3, 0, 0, 0 };
			break;
		default:
			params_int = new List<int> { 1, 0, 0, 0, 0 };
			break;
		}
	}

	private void SetLogicAllowList()
	{
		if (_compareLogical_allowList == null)
		{
			switch (_conditionMode)
			{
			case MTaskConditionType.RoleSex:
				_compareLogical_allowList = new List<MCompareLogical> { MCompareLogical.Equal };
				break;
			case MTaskConditionType.NpcLove:
				_compareLogical_allowList = new List<MCompareLogical>
				{
					MCompareLogical.GreaterEqual,
					MCompareLogical.LesserEqual
				};
				break;
			case MTaskConditionType.RoleAttributeLv:
				_compareLogical_allowList = new List<MCompareLogical>
				{
					MCompareLogical.Equal,
					MCompareLogical.UnEqual,
					MCompareLogical.GreaterEqual,
					MCompareLogical.LesserEqual
				};
				break;
			case MTaskConditionType.RoleBattleAttr:
				_compareLogical_allowList = new List<MCompareLogical>
				{
					MCompareLogical.GreaterEqual,
					MCompareLogical.LesserEqual
				};
				break;
			case MTaskConditionType.OwnItems:
				_compareLogical_allowList = new List<MCompareLogical>
				{
					MCompareLogical.Equal,
					MCompareLogical.UnEqual,
					MCompareLogical.GreaterEqual,
					MCompareLogical.LesserEqual
				};
				break;
			case MTaskConditionType.JiaoQing:
				_compareLogical_allowList = new List<MCompareLogical>
				{
					MCompareLogical.Equal,
					MCompareLogical.UnEqual
				};
				break;
			case MTaskConditionType.StartNodeState:
				_compareLogical_allowList = new List<MCompareLogical> { MCompareLogical.Equal };
				break;
			default:
				_compareLogical_allowList = new List<MCompareLogical>
				{
					MCompareLogical.Equal,
					MCompareLogical.UnEqual,
					MCompareLogical.GreaterEqual,
					MCompareLogical.LesserEqual
				};
				break;
			}
		}
	}

	public bool CheckCondition()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		switch (conditionMode)
		{
		case MTaskConditionType.RoleSex:
			return reqRoleSex == playerData.sex;
		case MTaskConditionType.NpcLove:
		{
			NPCData npcDataByIndex2 = MTaskManager.GetNpcDataByIndex(reqNpcIndex);
			if (npcDataByIndex2 != null)
			{
				return Compare(npcDataByIndex2.love, reqNpcLove);
			}
			return false;
		}
		case MTaskConditionType.StartNodeState:
		{
			MTaskNodeData mTaskNodeData = playerData.mTaskData.MTaskNodeDataDic.Values.FirstOrDefault((MTaskNodeData d) => d.indexOnGraph == reqTaskStartNodeIndexOnGraph);
			if (mTaskNodeData == null)
			{
				return true;
			}
			return reqTaskStartNodeOptionState switch
			{
				TaskStartNodeOptionState.Open => mTaskNodeData.isActive, 
				TaskStartNodeOptionState.Close => !mTaskNodeData.isActive, 
				TaskStartNodeOptionState.UnFinish => !mTaskNodeData.isFinish, 
				TaskStartNodeOptionState.Finish => mTaskNodeData.isFinish, 
				_ => false, 
			};
		}
		case MTaskConditionType.JiaoQing:
		{
			NPCData npcDataByIndex = MTaskManager.GetNpcDataByIndex(reqNpcIndex);
			if (npcDataByIndex == null)
			{
				return false;
			}
			bool flag = compareLogical == MCompareLogical.Equal;
			int num = reqNpcJiaoQing - 2;
			switch (num)
			{
			case -2:
				return flag == !Singleton<NpcDataManager>.Instance.HasAnyJiaoQing(npcDataByIndex, playerData);
			case -1:
				return flag == npcDataByIndex.IsKithKin(playerData);
			default:
			{
				bool flag2 = npcDataByIndex.IsJiaoQing(playerData, (JiaoQinType)num);
				return flag == flag2;
			}
			}
		}
		default:
			return false;
		}
	}

	public bool Compare(int val, int req)
	{
		return compareLogical switch
		{
			MCompareLogical.Equal => val == req, 
			MCompareLogical.UnEqual => val != req, 
			MCompareLogical.GreaterEqual => val >= req, 
			MCompareLogical.LesserEqual => val <= req, 
			_ => false, 
		};
	}
}
