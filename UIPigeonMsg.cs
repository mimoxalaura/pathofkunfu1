using System;
using System.Collections.Generic;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIPigeonMsg : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Btn_Bg")]
	private Button btn_Bg;

	[SerializeField]
	[BindField("Toggle_Unread")]
	private Toggle toggle_Unread;

	[SerializeField]
	[BindField("Toggle_AlreadyRead")]
	private Toggle toggle_AlreadyRead;

	[SerializeField]
	[BindField("Btn_Close")]
	private Button btn_Close;

	[SerializeField]
	[BindField("Trans_PigeonMsgItemParent")]
	private Transform trans_PigeonMsgItemParent;

	[SerializeField]
	[BindField("Btn_BatchDelete")]
	private Button Btn_BatchDelete;

	[SerializeField]
	[BindField("Btn_ConfirmDelete")]
	private Button Btn_ConfirmDelete;

	[SerializeField]
	[BindField("Btn_Cancel")]
	private Button Btn_Cancel;

	[SerializeField]
	[BindField("Trans_ContentParent")]
	private Transform trans_ContentParent;

	private List<PigeonMsg> msgList = new List<PigeonMsg>();

	private List<PigeonMsgItem> itemList = new List<PigeonMsgItem>();

	private List<PigeonMsg> needShowInAlreadReadMsgList = new List<PigeonMsg>();

	private List<PigeonMsg> batchDeleteMsgList = new List<PigeonMsg>();

	private void Start()
	{
		btn_Bg.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UIPigeonMsg");
		});
		toggle_Unread.onValueChanged.AddListener(delegate(bool isOn)
		{
			toggle_Unread.GetComponent<ToggleItem>().SetTextShow(isOn);
			if (isOn)
			{
				RefreshView(isAlreadyRead: false);
			}
		});
		toggle_AlreadyRead.onValueChanged.AddListener(delegate(bool isOn)
		{
			toggle_AlreadyRead.GetComponent<ToggleItem>().SetTextShow(isOn);
			if (isOn)
			{
				RefreshView(isAlreadyRead: true);
			}
		});
		btn_Close.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UIPigeonMsg");
		});
		Btn_BatchDelete.onClick.AddListener(delegate
		{
			RefreshBatchDelete(isBatchDelete: true);
		});
		Btn_ConfirmDelete.onClick.AddListener(delegate
		{
			UITip uITip = UIManager.Instance.ShowUI<UITip>();
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Tips");
			string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("BatchDeleteTips");
			uITip.ShowTip(textByKey, textByKey2, delegate
			{
				foreach (PigeonMsg batchDeleteMsg in batchDeleteMsgList)
				{
					PigeonMsgHelper.RemovePigeonMsg(batchDeleteMsg);
				}
				EventSystem.Fire(EventName.OnBatchDeletePigeonMsg, batchDeleteMsgList);
				RefreshBatchDelete(isBatchDelete: false);
				RefreshView();
			}, null);
		});
		Btn_Cancel.onClick.AddListener(delegate
		{
			RefreshBatchDelete(isBatchDelete: false);
		});
	}

	private void OnEnable()
	{
		DefaultPigeonMsgContentHandler.Bind();
		GetAwardPigeonMsgContentHandler.Bind();
		KillerOrgTaskPigeonMsgContentHandler.Bind();
		toggle_Unread.isOn = true;
		toggle_AlreadyRead.isOn = false;
		RefreshView(isAlreadyRead: false);
	}

	private void OnDisable()
	{
		DefaultPigeonMsgContentHandler.UnBind();
		GetAwardPigeonMsgContentHandler.UnBind();
		KillerOrgTaskPigeonMsgContentHandler.UnBind();
		foreach (PigeonMsg needShowInAlreadReadMsg in needShowInAlreadReadMsgList)
		{
			needShowInAlreadReadMsg.isShowInAlreadyReadTab = needShowInAlreadReadMsg.isAlreadyRead;
		}
		needShowInAlreadReadMsgList.Clear();
		GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.PigeonMsg);
	}

	public void RefreshView()
	{
		RefreshView(toggle_AlreadyRead.isOn);
	}

	private void RefreshView(bool isAlreadyRead)
	{
		trans_ContentParent.gameObject.SetActive(value: false);
		RefreshPigeonItemList(isAlreadyRead);
		RefreshBatchDelete(isBatchDelete: false);
	}

	private void RefreshPigeonItemList(bool isAlreadyRead)
	{
		msgList.Clear();
		foreach (KeyValuePair<int, PigeonMsg> item2 in Singleton<GDataManager>.Instance.playerData.pigeonMsgDict)
		{
			if (item2.Value.isShowInAlreadyReadTab == isAlreadyRead)
			{
				msgList.Add(item2.Value);
			}
		}
		msgList.Sort((PigeonMsg msg1, PigeonMsg msg2) => (msg1.timeStamp != msg2.timeStamp) ? (-msg1.timeStamp.CompareTo(msg2.timeStamp)) : string.Compare(msg1.title, msg2.title, StringComparison.Ordinal));
		itemList.Clear();
		trans_PigeonMsgItemParent.SimplePool(msgList.Count, delegate(Transform transItem, int index)
		{
			PigeonMsg msg = msgList[index];
			PigeonMsgItem item = transItem.GetComponent<PigeonMsgItem>();
			item.RefreshView(msg);
			Button component = item.GetComponent<Button>();
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(delegate
			{
				RefreshContent(msg);
				if (!msg.isAlreadyRead)
				{
					msg.isAlreadyRead = true;
					needShowInAlreadReadMsgList.Add(msg);
					item.UpdateRedPoint();
					EventSystem.Fire(EventName.OnReadPigeonMsg, msg);
				}
			});
			item.SetToggleCallback(delegate(bool isOn)
			{
				if (isOn)
				{
					batchDeleteMsgList.Add(msg);
				}
				else
				{
					batchDeleteMsgList.Remove(msg);
				}
			});
			itemList.Add(item);
		});
	}

	private void RefreshContent(PigeonMsg msg)
	{
		trans_ContentParent.gameObject.SetActive(value: true);
		EventSystem.Fire(EventName.RefreshPigeonMsgContent, msg, this, trans_ContentParent);
	}

	private void RefreshBatchDelete(bool isBatchDelete)
	{
		Btn_BatchDelete.gameObject.SetActive(!isBatchDelete);
		Btn_ConfirmDelete.gameObject.SetActive(isBatchDelete);
		Btn_Cancel.gameObject.SetActive(isBatchDelete);
		if (isBatchDelete)
		{
			ShowAllItemToggle(isShow: true);
			return;
		}
		ShowAllItemToggle(isShow: false);
		batchDeleteMsgList.Clear();
	}

	private void ShowAllItemToggle(bool isShow)
	{
		foreach (PigeonMsgItem item in itemList)
		{
			item.ShowToggle(isShow);
		}
	}
}
