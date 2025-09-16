using System;
using System.Collections.Generic;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIRankItemDragHandle : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public Vector2 originalPosition;

	public Vector2 offsetPosition;

	private Transform parentTransform;

	private CanvasGroup canvasGroup;

	public Transform tempParentTransform;

	public Transform itemRoot;

	public int rankIndex;

	private int itemIndex;

	public bool canDrag;

	public bool isItem;

	private RecyclableScrollRect _recyclableScrollRect;

	private UIRankItemDragHandle targetHandle;

	private Action onBeginDrag;

	private Dictionary<int, List<int>> allNpc => UIGang.GetCuttViewGangData().GroupAllNpc;

	public UIRankItemDragHandle Set(RecyclableScrollRect scrollRect, Transform _itemRoot, int _rankIndex, bool _isItem = true, int _itemIndex = -1)
	{
		itemRoot = _itemRoot;
		isItem = _isItem;
		rankIndex = _rankIndex;
		itemIndex = _itemIndex;
		onBeginDrag = null;
		parentTransform = base.transform.parent;
		originalPosition = base.transform.position;
		_recyclableScrollRect = scrollRect;
		if (isItem)
		{
			tempParentTransform = scrollRect.transform.parent.parent.parent;
		}
		return this;
	}

	public UIRankItemDragHandle SetDragEnable(bool can)
	{
		canDrag = can;
		return this;
	}

	public UIRankItemDragHandle SetOnBeginDragCall(Action _onBeginDrag)
	{
		onBeginDrag = _onBeginDrag;
		return this;
	}

	private void Awake()
	{
		canvasGroup = GetComponent<CanvasGroup>();
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (isItem && canDrag)
		{
			offsetPosition = (Vector2)base.transform.position - eventData.position;
			base.transform.SetParent(tempParentTransform, worldPositionStays: true);
			canvasGroup.blocksRaycasts = false;
			_recyclableScrollRect.enabled = false;
			onBeginDrag?.Invoke();
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (isItem && canDrag && rankIndex != 1)
		{
			base.transform.position = eventData.position + offsetPosition;
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (!isItem || !canDrag)
		{
			return;
		}
		if (isItem && rankIndex == 1)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangSwapMemberLimitTip"), 0L);
			Cancel();
			return;
		}
		targetHandle = eventData.pointerCurrentRaycast.gameObject?.GetComponentInParent<UIRankItemDragHandle>();
		if (targetHandle == null)
		{
			Cancel();
			return;
		}
		if (targetHandle.isItem && targetHandle.rankIndex == 1)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangSwapMemberLimitTip"), 0L);
			Cancel();
			return;
		}
		if (rankIndex == targetHandle.rankIndex)
		{
			Cancel();
			return;
		}
		if (targetHandle.isItem)
		{
			UIManager.Instance.ShowUI<UITip>().ShowTip("", Singleton<LanguageManager>.Instance.GetTextByKey("GangSwapMemberRankPosTip"), Swap, Cancel);
		}
		else
		{
			int num = rankIndex;
			int index = itemIndex;
			int num2 = targetHandle.rankIndex;
			int activeChildCount = targetHandle.itemRoot.GetActiveChildCount();
			Cancel();
			int gangRankLimitNum = GamePlaySingleton<GangManager>.Instance.GetGangRankLimitNum(UIGang.GetCuttViewGangData(), num2);
			if (gangRankLimitNum > 0 && allNpc[num2].Count >= gangRankLimitNum)
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "该位阶人数已满", 0L);
				return;
			}
			int num3 = allNpc[num][index];
			allNpc[num].RemoveAt(index);
			allNpc[num2].Insert(activeChildCount, num3);
			OnNpcChangeRank(num3, num, num2);
			UIGang.RefreshSingleGangRankItem(num);
			UIGang.RefreshSingleGangRankItem(num2);
			UIGang.OnMemberRankUpdate();
		}
		canvasGroup.blocksRaycasts = true;
	}

	private void OnNpcChangeRank(int npcId, int rank_s, int rank_d)
	{
		if (rank_s != rank_d)
		{
			NPCData npcData = FunTool.GetNpcData(npcId);
			npcData.gangLv = rank_d;
			int num = rank_s - rank_d;
			npcData.PlayerLove(num * 10);
			if (rank_d == 6)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangSwapMemberToSixRankTip", npcData.GetOriginName(), GamePlaySingleton<GangManager>.Instance.GetGangRankName(npcData.gang, 5)), 0L);
			}
		}
	}

	private void Cancel()
	{
		base.transform.SetParent(parentTransform);
		base.transform.SetSiblingIndex(itemIndex);
		base.transform.position = originalPosition;
		canvasGroup.blocksRaycasts = true;
		_recyclableScrollRect.enabled = true;
		_recyclableScrollRect.ReloadData();
	}

	private void Swap()
	{
		int num = rankIndex;
		int num2 = targetHandle.rankIndex;
		int index = itemIndex;
		int index2 = targetHandle.itemIndex;
		Cancel();
		int num3 = allNpc[num][index];
		int num4 = allNpc[num2][index2];
		allNpc[num].RemoveAt(index);
		allNpc[num2].RemoveAt(index2);
		allNpc[num].Insert(index, num4);
		allNpc[num2].Insert(index2, num3);
		OnNpcChangeRank(num3, num, num2);
		OnNpcChangeRank(num4, num2, num);
		UIGang.RefreshSingleGangRankItem(num);
		UIGang.RefreshSingleGangRankItem(num2);
		UIGang.OnMemberRankUpdate();
	}
}
