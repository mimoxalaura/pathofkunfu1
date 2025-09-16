using System;
using System.Collections.Generic;
using UnityEngine;

public class NpcBehaviorBaseManager : MonoSingleton<NpcBehaviorBaseManager>
{
	public NpcBehaviorData StartGoNpcBehavior(NPCData npcData, NpcBehaviorStyle style, NpcBehaviorData data)
	{
		NpcBehaviorData result = new NpcBehaviorData();
		switch (style)
		{
		case NpcBehaviorStyle.NpcBehavior_Xt:
			result = GoNpcBehaviorXt(npcData, data);
			break;
		case NpcBehaviorStyle.NpcBehavior_jq:
			result = GoNpcBehaviorJw(npcData, data);
			break;
		case NpcBehaviorStyle.NpcBehavior_Ys:
			result = GoNpcBehaviorYs(npcData, data);
			break;
		case NpcBehaviorStyle.NpcBehavior_Dd:
			result = GoNpcBehaviorDd(npcData, data);
			break;
		}
		return result;
	}

	private NpcBehaviorData GoNpcBehaviorXt(NPCData npcData, NpcBehaviorData behaviorData)
	{
		if (behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_HtJt)
		{
			NpcBehaviorData npcBehaviorData = new NpcBehaviorData();
			int num = UnityEngine.Random.Range(0, 2);
			npcBehaviorData.Style = NpcBehaviorDataStyle.NpcBehaviorData_HtJt;
			npcBehaviorData.State = ((num == 0) ? 1 : 2);
			npcBehaviorData.isNpc = !behaviorData.isNpc;
			return npcBehaviorData;
		}
		return null;
	}

	private NpcBehaviorData GoNpcBehaviorJw(NPCData npcData, NpcBehaviorData behaviorData)
	{
		_ = Singleton<GDataManager>.Instance.playerData;
		if (behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_YjJL || behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_QsAy || behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_GjLl || behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_YjJL_Qj || behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_QsAy_Fhxy || behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_YjJL_Qj || behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_GjLl_Qj || behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_GjLl_Fhxy)
		{
			return new NpcBehaviorData
			{
				Style = behaviorData.Style,
				State = ((npcData.love >= GetNpcXingWeiData(behaviorData.Style).loveNum) ? 1 : 2),
				isNpc = !behaviorData.isNpc
			};
		}
		if (behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_YjJL_Gpdy || behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_QsAy_Fs || behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_GjLl_Xs)
		{
			return new NpcBehaviorData
			{
				Style = behaviorData.Style,
				State = 1,
				isNpc = !behaviorData.isNpc
			};
		}
		return null;
	}

	private NpcBehaviorData GoNpcBehaviorYs(NPCData npcData, NpcBehaviorData behaviorData)
	{
		_ = Singleton<GDataManager>.Instance.playerData;
		return null;
	}

	private NpcBehaviorData GoNpcBehaviorDd(NPCData npcData, NpcBehaviorData behaviorData)
	{
		_ = Singleton<GDataManager>.Instance.playerData;
		if (behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_CfDm)
		{
			return new NpcBehaviorData
			{
				Style = behaviorData.Style,
				State = ((npcData.love >= GetNpcXingWeiData(behaviorData.Style).loveNum) ? 1 : 2),
				isNpc = !behaviorData.isNpc
			};
		}
		if (behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_TqDx)
		{
			return new NpcBehaviorData
			{
				Style = behaviorData.Style,
				State = ((npcData.love >= GetNpcXingWeiData(behaviorData.Style).loveNum) ? 1 : 2),
				isNpc = !behaviorData.isNpc
			};
		}
		if (behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_QdDx)
		{
			return new NpcBehaviorData
			{
				Style = behaviorData.Style,
				State = 1,
				isNpc = !behaviorData.isNpc
			};
		}
		if (behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_XjDx)
		{
			return new NpcBehaviorData
			{
				Style = behaviorData.Style,
				State = 1,
				isNpc = !behaviorData.isNpc
			};
		}
		if (behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_QrDm)
		{
			int num = UnityEngine.Random.Range(0, 2);
			return new NpcBehaviorData
			{
				Style = behaviorData.Style,
				State = ((num == 0) ? 1 : 2),
				isNpc = !behaviorData.isNpc
			};
		}
		if (behaviorData.Style == NpcBehaviorDataStyle.NpcBehaviorData_XwQs)
		{
			int num2 = UnityEngine.Random.Range(0, 2);
			return new NpcBehaviorData
			{
				Style = behaviorData.Style,
				State = ((num2 == 0) ? 1 : 2),
				isNpc = !behaviorData.isNpc
			};
		}
		return null;
	}

	[Obsolete("旧版开放事件的")]
	public NpcXingWeiTalkData GetNpcXingWeiTalk(NpcBehaviorDataStyle style)
	{
		Dictionary<int, NpcXingWeiData> npcXingWeiDataDic = Singleton<GDataManager>.Instance.m_npcXingWeiDataDic;
		Dictionary<int, NpcXingWeiTalkData> npcXingWeiTalkDataDic = Singleton<GDataManager>.Instance.m_npcXingWeiTalkDataDic;
		if (npcXingWeiDataDic.ContainsKey((int)style))
		{
			int talkId = npcXingWeiDataDic[(int)style].talkId;
			if (npcXingWeiTalkDataDic.ContainsKey(talkId))
			{
				return npcXingWeiTalkDataDic[talkId];
			}
		}
		return null;
	}

	[Obsolete("旧版开放事件的")]
	public NpcXingWeiTalkData GetNpcXingWeiTalk(int talkId)
	{
		Dictionary<int, NpcXingWeiTalkData> npcXingWeiTalkDataDic = Singleton<GDataManager>.Instance.m_npcXingWeiTalkDataDic;
		if (npcXingWeiTalkDataDic.ContainsKey(talkId))
		{
			return npcXingWeiTalkDataDic[talkId];
		}
		return null;
	}

	public NpcXingWeiData GetNpcXingWeiData(NpcBehaviorDataStyle style)
	{
		Dictionary<int, NpcXingWeiData> npcXingWeiDataDic = Singleton<GDataManager>.Instance.m_npcXingWeiDataDic;
		if (npcXingWeiDataDic.ContainsKey((int)style))
		{
			return npcXingWeiDataDic[(int)style];
		}
		return null;
	}

	public List<NpcXingWeiData> GetNpcXingWeiDataList(int NowStyle, int MuStyle)
	{
		List<NpcXingWeiData> list = new List<NpcXingWeiData>();
		Dictionary<int, NpcXingWeiData> npcXingWeiDataDic = Singleton<GDataManager>.Instance.m_npcXingWeiDataDic;
		foreach (int key in npcXingWeiDataDic.Keys)
		{
			if (npcXingWeiDataDic[key].type == NowStyle && npcXingWeiDataDic[key].typeM == MuStyle)
			{
				list.Add(npcXingWeiDataDic[key]);
			}
		}
		return list;
	}
}
