using System;
using System.Collections.Generic;
using System.Linq;
using Gamepad.GamepadEventSystem;
using GProject;
using IEvent;
using Manager;
using UnityEngine;
using UnityEngine.UI;

public class UIRansomView : ViewMonoBehaviour
{
	public class RansomInfo
	{
		public NPCData selfNpcData;

		public Action cb_succ;

		public Action cb_fail;

		public RansomType type;
	}

	public class TipInfo
	{
		public IJiaoQingable m_myData;

		public Transform m_target;

		public void SetFocus(bool focus)
		{
			m_target.Find("focus")?.gameObject.SetActive(focus);
		}

		public bool Equals(TipInfo desc)
		{
			return desc?.m_target == m_target;
		}
	}

	private const string viewName = "UIRansom";

	[SerializeField]
	[BindField("Win/ButtonClose")]
	[Tooltip("关闭按钮")]
	public Button btn_close;

	[SerializeField]
	[BindField("Win/Dialog")]
	[Tooltip("对话框")]
	public Transform tran_dialog;

	[SerializeField]
	[BindField("Win/Dialog/Image/Text")]
	[Tooltip("对话框内容")]
	public Text text_dialog;

	[SerializeField]
	[BindField("Win/Center/Self/Text_name")]
	[Tooltip("人质名字")]
	public Text text_selfName;

	[SerializeField]
	[BindField("Win/Center/Self/CommonRoleAvatar")]
	[Tooltip("人质头像")]
	public SetRoleAvatar avator_self;

	[SerializeField]
	[BindField("Win/Center/AllJiaoQing/Grid")]
	[Tooltip("每种交情关系列表")]
	public Transform tran_listGrid;

	[SerializeField]
	[BindField("Win/TipWin")]
	[Tooltip("小浮窗")]
	public Transform tran_tipWin;

	[SerializeField]
	[BindField("Win/TipWin")]
	[Tooltip("小浮窗")]
	public RectTransform rectTran_tipWin;

	[SerializeField]
	[BindField("Win/TipWin/Center")]
	[Tooltip("小浮窗")]
	public Transform rectTran_tipCenter;

	[SerializeField]
	[BindField("Win/TipWin/Center/Title/Text_name")]
	[Tooltip("浮窗标题")]
	public Text text_tipTitle;

	[SerializeField]
	[BindField("Win/TipWin/Center/Content/Text")]
	[Tooltip("浮窗内容")]
	public Text text_content1;

	[SerializeField]
	[BindField("Win/TipWin/Center/Content/Text (1)")]
	[Tooltip("浮窗内容")]
	public Text text_content2;

	[SerializeField]
	[BindField("Win/TipWin/Center/Content/Text (2)")]
	[Tooltip("浮窗内容")]
	public Text text_content3;

	[SerializeField]
	[BindField("Win/TipWin/Center/Button1")]
	[Tooltip("浮窗按钮")]
	public Button btn_tipLeft;

	[SerializeField]
	[BindField("Win/TipWin/Center/Button2")]
	[Tooltip("浮窗按钮")]
	public Button btn_tipRight;

	[SerializeField]
	[BindField("Win/TipWin/Center/Button1/Text")]
	[Tooltip("浮窗按钮文本")]
	public Text text_tipBtnLeft;

	[SerializeField]
	[BindField("Win/TipWin/Center/Button2/Text")]
	[Tooltip("浮窗按钮文本")]
	public Text text_tipBtnRight;

	[SerializeField]
	[BindField("Win/TipWin/Center/CaptureTip")]
	[Tooltip("浮窗俘虏提示")]
	public Text text_tipCapture;

	public float TipFadeInDelay = 0.3f;

	public float TipFadeOutDelay = 0.3f;

	private static RansomInfo currRansomInfo;

	private bool enterTipWin;

	private TipInfo currTipInfo;

	private Coroutine co_delay;

	public static UIRansomView OpenView(NPCData npcData, Action cb_succ, Action cb_fail)
	{
		if (npcData == null)
		{
			Debug.LogError("勒索失败，人质npc 异常:");
		}
		currRansomInfo = new RansomInfo
		{
			selfNpcData = npcData,
			cb_succ = cb_succ,
			cb_fail = cb_fail,
			type = RansomType.None
		};
		return UIManager.Instance.OpenUI("UIRansom").GetComponent<UIRansomView>();
	}

	public static void CloseView()
	{
		UIManager.Instance.CloseUI("UIRansom");
	}

	public static void DoRanSomGold(int num, NPCData npcData)
	{
		if (num <= 0)
		{
			return;
		}
		if (currRansomInfo == null)
		{
			Debug.LogError("勒索银两错误");
			return;
		}
		npcData.AddPlayerArrestNum_Certain(8);
		int goldCoin = npcData.goldCoin;
		if (goldCoin <= 0 || FunTool.ProbLong(100L * (long)(num / goldCoin)))
		{
			currRansomInfo.cb_fail?.Invoke();
		}
		else
		{
			npcData.goldCoin -= num;
			Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, num);
			currRansomInfo.cb_succ?.Invoke();
		}
		npcData.beRansomWeights++;
		CloseView();
	}

	public void DoRanSomItem(MyItemData item, NPCData npcData)
	{
		if (currRansomInfo == null)
		{
			Debug.LogError("勒索道具错误");
			return;
		}
		bool flag = true;
		int num = 0;
		if (item != null)
		{
			num = item.GetBuyPrice();
			if (num >= 0)
			{
				flag = FunTool.Prob((int)Mathf.Min(99f, Mathf.Sqrt(num) + (float)Mathf.Min(80, npcData.beRansomWeights)));
			}
		}
		npcData.AddPlayerArrestNum_Certain(8);
		if (flag)
		{
			currRansomInfo.cb_fail?.Invoke();
			npcData.beRansomWeights++;
		}
		else
		{
			Singleton<GDataManager>.Instance.playerData.AddItem(item);
			npcData.RemoveItemNew(item);
			npcData.beRansomWeights += (int)Mathf.Max(1f, Mathf.Sqrt(num) / 10f);
			currRansomInfo.cb_succ?.Invoke();
		}
		CloseView();
	}

	public static List<JiaoQingInfo> GeRansomJiaoQingInfoList(NPCData npcData)
	{
		List<JiaoQingInfo> list = new List<JiaoQingInfo>();
		foreach (KeyValuePair<string, FriendshipData> item2 in Singleton<GDataManager>.Instance.dicFriendship)
		{
			if (item2.Value.CanRansom == 1)
			{
				JiaoQingInfo item = new JiaoQingInfo
				{
					name = item2.Value.txt,
					sortOrder = item2.Value.array,
					npcIds = Singleton<NpcDataManager>.Instance.GetJiaoQingIdList_Show(npcData, item2.Value.property).FindAll((int d) => d != 1)
				};
				list.Add(item);
			}
		}
		return list.OrderBy((JiaoQingInfo d) => d.sortOrder).ToList();
	}

	public override void HandleEsc()
	{
		CloseView();
	}

	public void OnSubmit()
	{
		if ((bool)GameEventManager.Instance.CurrentSelectGameObject)
		{
			_ = GameEventManager.Instance.CurrentSelectGameObject.transform.parent;
		}
	}

	private void InitView()
	{
		NPCData nPCData = currRansomInfo?.selfNpcData;
		if (nPCData != null)
		{
			avator_self.SetData(nPCData.avatarName, RoleAvatarShowStrle.HeadFrame_3);
			text_selfName.text = nPCData.name;
			InitAllJiaoQingList();
			InitTipWin();
			text_dialog.text = string.Empty;
			this.DelayDoSomething(0.5f, delegate
			{
				UpdateDialogContent();
			});
		}
	}

	private void UpdateDialogContent(NPCData npcData = null)
	{
		string dialogContent = GetDialogContent(npcData);
		text_dialog.TypeText(dialogContent);
	}

	private string GetDialogContent(NPCData npcData = null)
	{
		if (currRansomInfo == null)
		{
			return Singleton<LanguageManager>.Instance.GetTextByKey("RansomDialogContent_default");
		}
		return currRansomInfo.type switch
		{
			RansomType.Gold => FunTool.GetDialog((npcData != null) ? ((object)npcData) : ((object)Singleton<GDataManager>.Instance.playerData), currRansomInfo.selfNpcData, 19), 
			RansomType.Item => FunTool.GetDialog((npcData != null) ? ((object)npcData) : ((object)Singleton<GDataManager>.Instance.playerData), currRansomInfo.selfNpcData, 20), 
			_ => FunTool.GetDialog(Singleton<GDataManager>.Instance.playerData, currRansomInfo.selfNpcData, 18), 
		};
	}

	private void InitAllJiaoQingList()
	{
		List<JiaoQingInfo> list_all = GeRansomJiaoQingInfoList(currRansomInfo.selfNpcData);
		if (list_all.Count != 5)
		{
			Debug.LogError("勒索的交情关系类型数量不匹配,界面目前是固定显示5种关系");
		}
		tran_listGrid.SimplePool(list_all.Count, delegate(Transform tran, int index)
		{
			InitJiaoQingList(tran, list_all[index]);
		});
	}

	private void InitJiaoQingList(Transform root, JiaoQingInfo info)
	{
		root.Find("Text_type").GetComponent<Text>().text = info.name;
		root.Find("Scroll View/Viewport/Content").SimplePool(info.npcIds.Count, delegate(Transform tran, int index)
		{
			InitJiaoQingNpc(tran, info.npcIds[index]);
		});
	}

	private void InitJiaoQingNpc(Transform tran, int id)
	{
		IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(id);
		if (jiaoQingableById == null)
		{
			Debug.LogError("交情NPC没有数据");
			return;
		}
		tran.GetComponent<SetRoleAvatar>().SetData(jiaoQingableById.avatarName, RoleAvatarShowStrle.HeadFrame_5, (!jiaoQingableById.IsAlive()) ? 1 : (-1));
		TipInfo tipInfo = new TipInfo
		{
			m_myData = jiaoQingableById,
			m_target = tran
		};
		tran.SetUIGray(!jiaoQingableById.IsAlive());
		Transform com = tran.Find("GoBtn");
		ButtonExtension.Get(com).RemoveAllEnter().AddEnter(delegate
		{
			OnEnterJiaoQing(tipInfo);
		});
		ButtonExtension.Get(com).RemoveAllExit().AddExit(OnExitJiaoQing);
		Text component = tran.Find("name").GetComponent<Text>();
		component.gameObject.SetActive(value: true);
		component.text = jiaoQingableById.GetName();
	}

	private void DelayDoTip(float delay, Action callback)
	{
		if (co_delay != null)
		{
			StopCoroutine(co_delay);
		}
		co_delay = this.DelayDoSomething(delay, callback);
	}

	private void OnEnterJiaoQing(TipInfo tipInfo)
	{
		if (!enterTipWin)
		{
			FadeInTipWin(tipInfo);
		}
	}

	private void OnExitJiaoQing()
	{
		if (!enterTipWin)
		{
			FadeOutTipWin();
		}
	}

	private void InitTipWin()
	{
		tran_tipWin.gameObject.SetActive(value: false);
		btn_tipLeft.onClick.RemoveAllListeners();
		btn_tipRight.onClick.RemoveAllListeners();
		btn_tipLeft.onClick.AddListener(OnClickTipLeft);
		btn_tipRight.onClick.AddListener(OnClickTipRight);
		text_tipBtnLeft.text = Singleton<LanguageManager>.Instance.GetTextByKey("RansomButton_1");
		text_tipBtnRight.text = Singleton<LanguageManager>.Instance.GetTextByKey("RansomButton_2");
	}

	private void FadeInTipWin(TipInfo tipInfo)
	{
		DelayDoTip(TipFadeInDelay, delegate
		{
			if (!tipInfo.Equals(currTipInfo))
			{
				currTipInfo?.SetFocus(focus: false);
			}
			currTipInfo = tipInfo;
			SetTipWin();
		});
	}

	private void FadeOutTipWin()
	{
		DelayDoTip(TipFadeOutDelay, delegate
		{
			if (!enterTipWin)
			{
				currTipInfo?.SetFocus(focus: false);
				currTipInfo = null;
				SetTipWin();
			}
		});
	}

	private void SetTipWin()
	{
		if (currTipInfo == null)
		{
			tran_tipWin.gameObject.SetActive(value: false);
			return;
		}
		currTipInfo.SetFocus(focus: true);
		tran_tipWin.gameObject.SetActive(value: true);
		SetTipWinContent(currTipInfo.m_myData);
		SetTipWinPos(currTipInfo.m_target.position);
	}

	private void SetTipWinContent(IJiaoQingable data)
	{
		bool flag = data.IsCapture();
		bool flag2 = data.IsAlive();
		btn_tipLeft.gameObject.SetActive(!flag && flag2);
		btn_tipRight.gameObject.SetActive(!flag && flag2);
		text_tipCapture.gameObject.SetActive(flag || !flag2);
		if (!flag2)
		{
			text_tipCapture.text = Singleton<LanguageManager>.Instance.GetTextByKey("RansomTip_Dead");
		}
		else if (flag)
		{
			text_tipCapture.text = Singleton<LanguageManager>.Instance.GetTextByKey(data.IsServant() ? "RansomTip_Servant" : "RansomTip_Capture");
		}
		text_tipTitle.text = data.GetName();
		text_content1.text = Singleton<LanguageManager>.Instance.GetTextByKey("RansomJiaoQingTip_1", data.GetAttributeName());
		string sectName = GamePlaySingleton<WorldEvolutionManager>.Instance.GetSectName(data.sect);
		text_content2.text = Singleton<LanguageManager>.Instance.GetTextByKey("RansomJiaoQingTip_2", sectName);
		text_content3.text = "";
	}

	private void SetTipWinPos(Vector3 targetPos)
	{
		Vector2 vector = new Vector2(targetPos.x / (float)Screen.width, targetPos.y / (float)Screen.height);
		rectTran_tipWin.pivot = new Vector2(MathF.Round(vector.x), MathF.Round(vector.y));
		tran_tipWin.position = targetPos;
	}

	private void OnClickTipLeft()
	{
		currRansomInfo.type = RansomType.Gold;
		NPCData npcData = (NPCData)currTipInfo.m_myData;
		if (npcData.IsFakeParent())
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("RansomJiaoQingLimitTip"), 0L);
			return;
		}
		UISelectNum.OpenView(new UISelectNum.SelectNumInfo
		{
			action_callback = delegate(int num)
			{
				LogTool.lsm_log((object)"进行银两勒索", (object)num);
				DoRanSomGold(num, npcData);
			},
			pressStepNum = 10,
			titleStr = Singleton<LanguageManager>.Instance.GetTextByKey("Ransom_SelectGoldTilte"),
			nameStr = Singleton<LanguageManager>.Instance.GetTextByKey("Ransom_SelectGoldNameStr"),
			comfirmStr = Singleton<LanguageManager>.Instance.GetTextByKey("Ransom_SelectGoldComfirmStr"),
			defaultNum = 1
		});
		UpdateDialogContent(npcData);
	}

	private void OnClickTipRight()
	{
		currRansomInfo.type = RansomType.Item;
		NPCData npcData = (NPCData)currTipInfo.m_myData;
		if (npcData.IsFakeParent())
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("RansomJiaoQingLimitTip"), 0L);
			return;
		}
		TipWinData data = new TipWinData();
		data.WinStyle = TipWinStyle.WinStyle_XingLiang;
		data.PrefabName = "UIXingLiangShow";
		data.NpcData = npcData;
		data.CansNum = 1f;
		data.CansNum_1 = 1f;
		data.backType = NpcBackType.Record;
		data.callback = delegate(object o)
		{
			EventSystem.Fire(EventName.OnCloseTipsWin, data.PrefabName);
			MyItemData item = (MyItemData)o;
			DoRanSomItem(item, npcData);
		};
		EventSystem.Fire(EventName.OnCommonTipsShowOther, data);
		UpdateDialogContent(npcData);
	}

	private void OnEnable()
	{
		InitView();
		ButtonExtension.Get(rectTran_tipCenter).AddEnter(OnEnterTipWin).AddExit(OnExitTipWin);
		ButtonExtension.Get(btn_close).AddClick(CloseView);
	}

	private void OnDisable()
	{
		ButtonExtension.Get(rectTran_tipCenter).RemoveEnter(OnEnterTipWin).RemoveExit(OnExitTipWin);
		ButtonExtension.Get(btn_close).RemoveClick(CloseView);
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
}
