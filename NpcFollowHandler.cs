using System.Collections;
using System.Drawing;
using UnityEngine;

public class NpcFollowHandler : MonoBehaviour
{
	public static NpcFollowHandler headHandler;

	public static int Count;

	public int index = -1;

	public NPCData npcData;

	public NpcFollowHandler preHandler;

	public NpcFollowHandler nextHandler;

	public static Role Player => MapManager.Instance.Player;

	public static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	public bool needFollow
	{
		get
		{
			if (npcData != null)
			{
				return npcData.IsFollowRole();
			}
			return false;
		}
	}

	public static NpcFollowHandler Add(NPCData npcData)
	{
		CreatEntity(npcData);
		NpcFollowHandler npcFollowHandler = Get(npcData);
		if (npcFollowHandler == null)
		{
			return null;
		}
		npcFollowHandler.npcData = npcData;
		if (headHandler == null)
		{
			npcFollowHandler.index = 0;
			headHandler = npcFollowHandler;
		}
		else
		{
			NpcFollowHandler npcFollowHandler2 = headHandler;
			while (npcFollowHandler2 != npcFollowHandler && npcFollowHandler2.nextHandler != null)
			{
				npcFollowHandler2 = npcFollowHandler2.nextHandler;
			}
			npcFollowHandler.index = npcFollowHandler2.index + 1;
			npcFollowHandler2.nextHandler = npcFollowHandler;
			npcFollowHandler.preHandler = npcFollowHandler2;
		}
		Count++;
		npcFollowHandler.enabled = true;
		return npcFollowHandler;
	}

	public static void Remove(NpcFollowHandler handler)
	{
		if (!(handler == null))
		{
			if (handler.index == 0)
			{
				headHandler = handler.nextHandler;
			}
			if ((bool)handler.preHandler)
			{
				handler.preHandler.nextHandler = handler.nextHandler;
			}
			if ((bool)handler.nextHandler)
			{
				handler.nextHandler.preHandler = handler.preHandler;
			}
			NpcFollowHandler npcFollowHandler = handler.nextHandler;
			while (npcFollowHandler != null && npcFollowHandler != handler)
			{
				npcFollowHandler.index--;
				npcFollowHandler = npcFollowHandler.nextHandler;
			}
			Count--;
			handler.preHandler = null;
			handler.nextHandler = null;
			handler.npcData = null;
			handler.enabled = false;
		}
	}

	public static NpcFollowHandler Remove(NPCData npcData)
	{
		NpcFollowHandler npcFollowHandler = Get(npcData);
		if (npcFollowHandler == null || npcFollowHandler.npcData == null)
		{
			return null;
		}
		Remove(npcFollowHandler);
		npcData.StopAction(finish: false);
		if (npcData.IsPartner())
		{
			DestroyEntity(npcData);
		}
		return npcFollowHandler;
	}

	public static void Reset()
	{
		headHandler = null;
		Count = 0;
	}

	public static NpcFollowHandler Get(int index)
	{
		if (index < 0 || index >= Count || headHandler == null)
		{
			return null;
		}
		NpcFollowHandler npcFollowHandler = headHandler;
		NpcFollowHandler npcFollowHandler2 = null;
		while (npcFollowHandler != null && npcFollowHandler != npcFollowHandler2 && npcFollowHandler.index != index)
		{
			if (npcFollowHandler2 == null)
			{
				npcFollowHandler2 = npcFollowHandler;
			}
			npcFollowHandler = npcFollowHandler.nextHandler;
		}
		return npcFollowHandler;
	}

	public static NpcFollowHandler Get(NPCData npcData)
	{
		NpcEntity entity = npcData.entity;
		if (entity == null)
		{
			return null;
		}
		return entity.gameObject.GetComponent<NpcFollowHandler>() ?? entity.gameObject.AddComponent<NpcFollowHandler>();
	}

	public static NpcEntity CreatEntity(NPCData npcData)
	{
		int num = MapManager.Instance?.GetCurrMapId() ?? 0;
		if (num == 0)
		{
			return null;
		}
		Point point = Player.GetPoint();
		npcData.StopAction(finish: false);
		NpcEntity npcEntity = npcData.entity;
		if (npcEntity == null)
		{
			npcEntity = npcData.SetPoint(point, num, warpEntity: true);
		}
		else
		{
			npcData.Transfer(num, point.X, point.Y);
		}
		return npcEntity;
	}

	public static void DestroyEntity(NPCData npcData)
	{
		if ((bool)npcData.entity)
		{
			Singleton<NpcManager>.Instance.DeleteNpcEntity(npcData);
		}
	}

	public bool NeedMove()
	{
		return FunTool.GetDirectDis(playerData.GetPoint(), npcData.GetPoint()) > GamePlaySingleton<NpcFollowManager>.Instance.StartFollowDis;
	}

	public void StartFollow()
	{
		StopCoroutine("Follow");
		if (NeedMove())
		{
			npcData.entity.SetActive(active: true);
			StartCoroutine(Follow());
		}
	}

	private IEnumerator Follow()
	{
		NpcFollowHandler next = nextHandler;
		while (npcData.runFrame != 0 && npcData.entity != null && npcData.entity.isMoving)
		{
			yield return null;
		}
		if (needFollow)
		{
			if (NeedMove())
			{
				IMotionable followTarget = GetFollowTarget();
				int directDis = FunTool.GetDirectDis(playerData.GetPoint(), npcData.GetPoint());
				if (!npcData.SetFollowTarget(followTarget, (directDis > 2) ? NpcMoveType.Run : NpcMoveType.Walk))
				{
					npcData.entity?.PlayFlyStart(playerData.GetPoint());
				}
			}
			next = nextHandler;
			yield return new WaitForSeconds(GamePlaySingleton<NpcFollowManager>.Instance.FollowDelayTime);
			if ((bool)this && needFollow)
			{
				next = nextHandler;
			}
			if (next != null)
			{
				yield return next.Follow();
			}
		}
		else if (next != null)
		{
			yield return next.Follow();
		}
	}

	private IMotionable GetFollowTarget()
	{
		return playerData;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	public void OnBeginLoadMap()
	{
		npcData?.StopMotion();
	}
}
