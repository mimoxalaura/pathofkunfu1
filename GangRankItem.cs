using System;
using System.Collections.Generic;
using Manager;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class GangRankItem : ViewMonoBehaviour, IRecyclableScrollRectDataSource
{
	[SerializeField]
	[BindField("Txt_RankName")]
	private Text txt_RankName;

	[SerializeField]
	[BindField("Trans_Content")]
	private Transform trans_Content;

	[SerializeField]
	[BindField("Scroll_Item")]
	private RecyclableScrollRect _recyclableScrollRect;

	public Transform tran_tipWin;

	public RectTransform rectTran_tipWin;

	public RectTransform rectTran_tipCenter;

	public float TipFadeInDelay = 0.1f;

	public float TipFadeOutDelay = 0.1f;

	private static bool enterTipWin;

	private Coroutine co_delay;

	private int gangId;

	private int rank;

	private List<int> npcIdList;

	private bool inited;

	public void Init()
	{
		_recyclableScrollRect = base.transform.Find("Scroll_Item").GetComponent<RecyclableScrollRect>();
		_recyclableScrollRect.DataSource = this;
		inited = true;
	}

	public void RefreshView(int gangId, int rank, List<int> npcIdList)
	{
		this.gangId = gangId;
		this.rank = rank;
		this.npcIdList = npcIdList;
		enterTipWin = false;
		if (!inited)
		{
			Init();
		}
		GetComponent<UIRankItemDragHandle>().Set(_recyclableScrollRect, trans_Content, rank, _isItem: false).SetDragEnable(can: false);
		RefreshName();
		_recyclableScrollRect.ReloadData();
	}

	private void RefreshName()
	{
		string gangRankName = GamePlaySingleton<GangManager>.Instance.GetGangRankName(gangId, rank);
		txt_RankName.text = gangRankName;
	}

	public int GetItemCount()
	{
		return npcIdList.Count;
	}

	public void SetCell(ICell cell, int index)
	{
		UIGangRankMemberItem uIGangRankMemberItem = cell as UIGangRankMemberItem;
		if (!(uIGangRankMemberItem == null))
		{
			uIGangRankMemberItem.Init(index, npcIdList[index], rank, gangId, _recyclableScrollRect, trans_Content, this);
		}
	}

	private void OnEnterTipWin()
	{
		enterTipWin = true;
	}

	private void OnExitTipWin()
	{
		enterTipWin = false;
		FadeOutTipWin();
	}

	public void OnClickMember(int id)
	{
		if (id != 1)
		{
			FunTool.GetNpcData(id)?.ShowDetailView();
		}
	}

	public void OnEnterMember(int id, Transform m_target)
	{
		if (!enterTipWin)
		{
			IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(id);
			if (jiaoQingableById != null)
			{
				FadeInTipWin();
				SetTipWinContent(jiaoQingableById);
				SetTipWinPos(m_target.position);
			}
		}
	}

	public void OnExitMember(int id)
	{
		if (!enterTipWin)
		{
			FadeOutTipWin();
		}
	}

	public void OnBeginDragMember()
	{
		tran_tipWin.gameObject.SetActive(value: false);
	}

	private void FadeInTipWin()
	{
		DelayDoTip(TipFadeInDelay, delegate
		{
			OpenTipWin();
		});
	}

	private void FadeOutTipWin()
	{
		DelayDoTip(TipFadeOutDelay, delegate
		{
			if (!enterTipWin)
			{
				CloseTipWin();
			}
		});
	}

	private void OpenTipWin()
	{
		tran_tipWin.gameObject.SetActive(value: true);
		ButtonExtension.Get(rectTran_tipCenter).RemoveEnter(OnExitTipWin).RemoveExit(OnExitTipWin);
		ButtonExtension.Get(rectTran_tipCenter).AddEnter(OnEnterTipWin).AddExit(OnExitTipWin);
	}

	private void CloseTipWin()
	{
		tran_tipWin.gameObject.SetActive(value: false);
		enterTipWin = false;
	}

	private void DelayDoTip(float delay, Action callback)
	{
		if (co_delay != null)
		{
			StopCoroutine(co_delay);
		}
		co_delay = this.DelayDoSomething(delay, callback);
	}

	private void SetTipWinContent(IJiaoQingable data)
	{
		bool flag = data.id == 1;
		tran_tipWin.Find("Center/Title/Text_name").GetComponent<Text>().text = data.GetOriginName();
		tran_tipWin.Find("Center/Content/Text").GetComponent<Text>().text = Singleton<LanguageManager>.Instance.GetTextByKey("GangRankMemberContentTip1", data.GetAttributeName());
		int gangMemberSalary = GangOrderData.GetGangMemberSalary(data);
		tran_tipWin.Find("Center/Content/Text (1)").GetComponent<Text>().text = Singleton<LanguageManager>.Instance.GetTextByKey("GangRankMemberContentTip2", (gangMemberSalary == 0) ? "无" : NumTool.GetGoldShow2(gangMemberSalary));
		Text component = tran_tipWin.Find("Center/Content/Text (2)").GetComponent<Text>();
		component.gameObject.SetActive(!flag);
		if (!flag)
		{
			component.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangRankMemberContentTip3", (data as NPCData).love);
		}
		Text component2 = tran_tipWin.Find("Center/State").GetComponent<Text>();
		Button component3 = tran_tipWin.Find("Center/Button1").GetComponent<Button>();
		Button component4 = tran_tipWin.Find("Center/Button2").GetComponent<Button>();
		Button component5 = tran_tipWin.Find("Center/Button3").GetComponent<Button>();
		Button component6 = tran_tipWin.Find("Center/Button4").GetComponent<Button>();
		Button component7 = tran_tipWin.Find("Center/Button5").GetComponent<Button>();
		Button component8 = tran_tipWin.Find("Center/Button6").GetComponent<Button>();
		GameObject gameObject = tran_tipWin.Find("Center/BtnMask").gameObject;
		bool isGangRuler = Singleton<GDataManager>.Instance.playerData.IsGangRuler;
		bool flag2 = data.chaseGang == gangId;
		bool flag3 = data.IsCaptureOnGang();
		gameObject.SetActive(!isGangRuler);
		component3.gameObject.SetActive(!flag);
		component4.gameObject.SetActive(!flag2 && !flag3 && !flag && !data.IsPartner());
		component5.gameObject.SetActive(!flag2 && !flag && !data.IsPartner());
		component6.gameObject.SetActive(flag2 && !flag);
		component7.gameObject.SetActive(flag3 && !flag);
		component8.gameObject.SetActive(isGangRuler && !flag && rank <= 5);
		if (isGangRuler)
		{
			component3.onClick.RemoveAllListeners();
			component3.onClick.AddListener(delegate
			{
				TryExpelMember(data);
			});
			component4.onClick.RemoveAllListeners();
			component4.onClick.AddListener(delegate
			{
				TryChaseMember(data);
			});
			component5.onClick.RemoveAllListeners();
			component5.onClick.AddListener(delegate
			{
				TryCaptivityMember(data);
			});
			component6.onClick.RemoveAllListeners();
			component6.onClick.AddListener(delegate
			{
				UndoChaseMember(data);
			});
			component7.onClick.RemoveAllListeners();
			component7.onClick.AddListener(delegate
			{
				ReleaseCaptivityMember(data);
			});
			component8.onClick.RemoveAllListeners();
			component8.onClick.AddListener(delegate
			{
				GangAbdicate(data);
			});
		}
		else
		{
			ButtonExtension.Get(gameObject).RemoveAllClick().AddClick(delegate
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangRulerLimitTip"), 0L);
			});
		}
		component2.gameObject.SetActive(flag2 || flag3);
		if (flag2)
		{
			component2.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangChaseMemberNpcState");
		}
		else if (flag3)
		{
			component2.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangCaptivityMemberNpcState");
		}
	}

	private void SetTipWinPos(Vector3 targetPos)
	{
		Vector2 vector = new Vector2(targetPos.x / (float)Screen.width, targetPos.y / (float)Screen.height);
		rectTran_tipWin.pivot = new Vector2(MathF.Round(vector.x), MathF.Round(vector.y));
		tran_tipWin.position = targetPos;
	}

	private void TryExpelMember(IJiaoQingable data)
	{
		if (data.IsGoOutGangBattle)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangGoOutBattleMemberClickTip", data.GetOriginName()), 0L);
			return;
		}
		RuntimeGangData main = GangGroup.Get(gangId).GetMainGang();
		UIManager.Instance.ShowUI<UITip>().ShowTip("", Singleton<LanguageManager>.Instance.GetTextByKey("GangExpelMemberConfirm"), delegate
		{
			main.RemoveMember(data, addLife: true);
			UIGang.OnRankMemberUpdate(rank);
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangExpelMemberTip", data.GetOriginName()), 0L);
			(data as NPCData).PlayerLoveToValue(0);
		}, null);
	}

	private void TryChaseMember(IJiaoQingable data)
	{
		if (data.IsGoOutGangBattle)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangGoOutBattleMemberClickTip", data.GetOriginName()), 0L);
			return;
		}
		GangGroup.Get(gangId).GetMainGang().ChaseMember(data);
		UIGang.OnRankMemberUpdate(rank);
		UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangChaseMemberTip", data.GetOriginName()), 0L);
		CloseTipWin();
	}

	private void UndoChaseMember(IJiaoQingable data)
	{
		GangGroup.Get(gangId).GetMainGang().UndoChaseMember(data);
		UIGang.OnRankMemberUpdate(rank);
		UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangUndoChaseMemberTip", data.GetOriginName()), 0L);
		CloseTipWin();
	}

	private void TryCaptivityMember(IJiaoQingable data)
	{
		if (data.IsGoOutGangBattle)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangGoOutBattleMemberClickTip", data.GetOriginName()), 0L);
			return;
		}
		RuntimeGangData mainGang = GangGroup.Get(gangId).GetMainGang();
		if (FunTool.Prob(100 * data.attribute / mainGang.gangLv))
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangCaptivityMemberFailTip", data.GetOriginName()), 0L);
			mainGang.ChaseMember(data);
			mainGang.RemoveMember(data, addLife: true);
		}
		else
		{
			mainGang.CaptivityMember(data);
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangCaptivityMemberSuccTip", data.GetOriginName()), 0L);
		}
		UIGang.OnRankMemberUpdate(rank);
		CloseTipWin();
	}

	private void ReleaseCaptivityMember(IJiaoQingable data)
	{
		GangGroup.Get(gangId).GetMainGang().ReleaseCaptivityMember(data);
		UIGang.OnRankMemberUpdate(rank);
		UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangReleaseCaptivityMemberTip", data.GetOriginName()), 0L);
		CloseTipWin();
	}

	private void GangAbdicate(IJiaoQingable data)
	{
		RuntimeGangData main = GangGroup.Get(gangId).GetMainGang();
		UIManager.Instance.ShowUI<UITip>().ShowTip("", Singleton<LanguageManager>.Instance.GetTextByKey("GangAbdicateConfirm", data.GetOriginName()), delegate
		{
			main.GangAbdicate(data);
			UIGang.OnRankMemberUpdate(rank);
			UIGang.OnRankMemberUpdate(1);
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangAbdicateTip", data.GetOriginName(), main.GangName), 0L);
			(data as NPCData).PlayerLoveToValue(100);
		}, null);
	}
}
