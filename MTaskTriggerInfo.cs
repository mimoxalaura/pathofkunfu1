using System;
using System.Collections.Generic;
using Newtonsoft.Json;

[Serializable]
public class MTaskTriggerInfo
{
	public List<int> params_int;

	public MTaskTriggerMode _triggerMode;

	[JsonIgnore]
	public MTaskTriggerMode triggerMode
	{
		get
		{
			return _triggerMode;
		}
		set
		{
			bool num = _triggerMode != value;
			_triggerMode = value;
			if (num)
			{
				ResetParams();
			}
		}
	}

	[JsonIgnore]
	public int map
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
	public SIntVector2 position
	{
		get
		{
			InitParams();
			return new SIntVector2(params_int[1], params_int[2]);
		}
		set
		{
			InitParams();
			params_int[1] = value.x;
			params_int[2] = value.y;
		}
	}

	[JsonIgnore]
	public int npcIndex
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

	public MTaskTriggerInfo()
	{
		triggerMode = MTaskTriggerMode.Position;
	}

	public bool CheckTrigger(MTaskTriggerMode eve, List<int> eveparams_int)
	{
		if (eve != triggerMode)
		{
			return false;
		}
		switch (eve)
		{
		case MTaskTriggerMode.Position:
			if (eveparams_int[0] == map && eveparams_int[1] == position.x)
			{
				return eveparams_int[2] == position.y;
			}
			return false;
		case MTaskTriggerMode.Touch:
			return eveparams_int[0] == npcIndex;
		default:
			return false;
		}
	}

	private void InitParams()
	{
		if (params_int == null)
		{
			ResetParams();
		}
	}

	private void ResetParams()
	{
		switch (_triggerMode)
		{
		case MTaskTriggerMode.Position:
			params_int = new List<int> { 12000, 8, 8, 0, 0 };
			break;
		case MTaskTriggerMode.Touch:
			params_int = new List<int> { 0, 0, 0, 0, 0 };
			break;
		default:
			params_int = new List<int> { 0, 0, 0, 0, 0 };
			break;
		}
	}
}
