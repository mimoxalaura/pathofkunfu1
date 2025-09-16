using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using IEvent;

public class NpcFollowManager : GamePlaySingleton<NpcFollowManager>
{
	public NpcMoveType DefaultFollowMoveType = NpcMoveType.Run;

	public int StartFollowDis = 1;

	public float FollowDelayTime = 0.5f;

	public int MaxFollowCount = 5;

	public List<NpcFollowHandler> allNpcFollowHandler = new List<NpcFollowHandler>();

	public static WorldTimeData worldTimeConfig => Singleton<GDataManager>.Instance?.dicWorldTime?[1];

	public int CurrFollowerCount => GetNpcFollowDataList().Count;

	private PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	public List<NPCData> GetNpcFollowDataList()
	{
		if (playerData.allNpcDataList == null)
		{
			return new List<NPCData>();
		}
		return playerData.allNpcDataList.Where((NPCData d) => d.IsFollowRole()).ToList();
	}

	public bool IsFollowNumLimit()
	{
		int currFollowerCount = CurrFollowerCount;
		int maxFollowCount = MaxFollowCount;
		return currFollowerCount >= maxFollowCount;
	}

	public bool IsNewPartnerAutoSetFollow()
	{
		if (playerData.m_TeamNpc.Count < MaxFollowCount)
		{
			return !IsFollowNumLimit();
		}
		return false;
	}

	public bool SetNpcFollowRole(NPCData data, bool follow)
	{
		if (follow && IsFollowNumLimit())
		{
			return false;
		}
		if (data.IsFollowRole() == follow)
		{
			return follow;
		}
		data.SetFollowRole(follow);
		if (follow)
		{
			AddFollowHandler(data);
		}
		else
		{
			RemoveFollowHandler(data);
		}
		return true;
	}

	private void AddFollowHandler(NPCData data)
	{
		NpcFollowHandler npcFollowHandler = NpcFollowHandler.Add(data);
		if ((bool)npcFollowHandler)
		{
			allNpcFollowHandler.Add(npcFollowHandler);
		}
	}

	private void RemoveFollowHandler(NPCData data)
	{
		NpcFollowHandler npcFollowHandler = NpcFollowHandler.Remove(data);
		if ((bool)npcFollowHandler)
		{
			allNpcFollowHandler.Remove(npcFollowHandler);
		}
	}

	private void Start()
	{
		InitConfigValue();
	}

	private void InitConfigValue()
	{
		if (worldTimeConfig != null)
		{
			StartFollowDis = worldTimeConfig.npcStartFollowDis;
			FollowDelayTime = worldTimeConfig.npcFollowDelayTime;
			MaxFollowCount = worldTimeConfig.npcMaxFollowCount;
		}
	}

	private void OnReSetGame()
	{
		NpcFollowHandler.Reset();
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
		UpdateFollowNpcList();
	}

	private void OnBeginLoadMap(int mapId, int x, int y)
	{
		foreach (NpcFollowHandler item in allNpcFollowHandler)
		{
			item.OnBeginLoadMap();
		}
	}

	private void UpdateFollowNpcList()
	{
		allNpcFollowHandler.Clear();
		NpcFollowHandler.Reset();
		foreach (NPCData npcFollowData in GetNpcFollowDataList())
		{
			AddFollowHandler(npcFollowData);
		}
	}

	private void OnPlayerSetPos(Point point)
	{
		if (NpcFollowHandler.headHandler != null)
		{
			NpcFollowHandler.headHandler.StartFollow();
		}
	}

	private void OnReleaseServant(NPCData data)
	{
		RemoveFollowHandler(data);
	}

	private void OnEnable()
	{
		EventSystem.Bind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.Bind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		EventSystem.Bind<NPCData>(EventName.ReleaseServant, OnReleaseServant);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.UnBind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		EventSystem.UnBind<NPCData>(EventName.ReleaseServant, OnReleaseServant);
	}
}
