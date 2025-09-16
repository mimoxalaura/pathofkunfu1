using System.Collections.Generic;
using System.Drawing;
using IEvent;
using Newtonsoft.Json;

public class MTaskTriggerHandle
{
	private List<int> params_int;

	private IMTaskTriggerable trigger;

	[JsonIgnore]
	public string guid => trigger.guid;

	public MTaskTriggerHandle(IMTaskTriggerable trigger)
	{
		this.trigger = trigger;
		params_int = new List<int>();
	}

	public bool NeedShowMTaskTriggerTip()
	{
		return trigger.showTriggerTip;
	}

	public void AddListener()
	{
		if (trigger != null)
		{
			switch (trigger.triggerInfo.triggerMode)
			{
			case MTaskTriggerMode.Position:
				EventSystem.Bind<Point>(EventName.OnPlayerSetPos, OnEvent_Position);
				break;
			case MTaskTriggerMode.Touch:
				EventSystem.Bind<NPCData>(EventName.MTask_OnTouchNpc, OnEvent_Touch);
				break;
			}
		}
	}

	public void RemoveListener()
	{
		EventSystem.UnBind<Point>(EventName.OnPlayerSetPos, OnEvent_Position);
		EventSystem.UnBind<NPCData>(EventName.MTask_OnTouchNpc, OnEvent_Touch);
	}

	private void OnEvent_Position(Point point)
	{
		if (trigger.CanTrigger())
		{
			params_int.Clear();
			params_int.Add(MapManager.Instance.GetCurrMapId());
			params_int.Add(point.X);
			params_int.Add(point.Y);
			if (trigger.triggerInfo.CheckTrigger(MTaskTriggerMode.Position, params_int))
			{
				trigger.Evolut();
			}
		}
	}

	private void OnEvent_Touch(NPCData npc)
	{
		if (npc.isModNpc && trigger.CanTrigger())
		{
			params_int.Clear();
			params_int.Add(MTaskManager.GetNpcIndexByData(npc));
			if (trigger.triggerInfo.CheckTrigger(MTaskTriggerMode.Touch, params_int))
			{
				npc.isTriggerMTask = true;
				trigger.Evolut();
			}
		}
	}

	public Point GetTriggerPos()
	{
		switch (trigger.triggerInfo.triggerMode)
		{
		case MTaskTriggerMode.Position:
			return trigger.triggerInfo.position;
		case MTaskTriggerMode.Touch:
		{
			NPCData npcDataByIndex = MTaskManager.GetNpcDataByIndex(trigger.triggerInfo.npcIndex);
			if (npcDataByIndex != null)
			{
				return npcDataByIndex.point;
			}
			break;
		}
		}
		return default(Point);
	}

	public int GetTriggerMap()
	{
		switch (trigger.triggerInfo.triggerMode)
		{
		case MTaskTriggerMode.Position:
			return trigger.triggerInfo.map;
		case MTaskTriggerMode.Touch:
		{
			NPCData npcDataByIndex = MTaskManager.GetNpcDataByIndex(trigger.triggerInfo.npcIndex);
			if (npcDataByIndex != null)
			{
				return npcDataByIndex.birthplace;
			}
			break;
		}
		}
		return 0;
	}

	public NPCData GetTriggerNpc()
	{
		return MTaskManager.GetNpcDataByIndex(trigger.triggerInfo.npcIndex);
	}
}
