using System.Collections;
using System.Collections.Generic;
using GProject.Data;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIDefaultPigeonMsgContent : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Txt_NpcName")]
	private Text txt_NpcName;

	[SerializeField]
	[BindField("Txt_Relation")]
	private Text txt_Relation;

	[SerializeField]
	[BindField("Txt_Love")]
	private Text txt_Love;

	[SerializeField]
	[BindField("Txt_Content")]
	private Text txt_Content;

	[SerializeField]
	[BindField("txtMap")]
	private Text txt_map;

	[SerializeField]
	[BindField("txtMap/img/txtPoint")]
	private Text txt_point;

	[SerializeField]
	[BindField("Btn_Delete")]
	private Button btn_Delete;

	private SetRoleAvatar avatar;

	private ScrollRect scroll;

	private PigeonMsg msg;

	private UIPigeonMsg uiPigeonMsg;

	private GameObject parentContent;

	private void Awake()
	{
		avatar = GetComponentInChildren<SetRoleAvatar>();
		scroll = GetComponentInChildren<ScrollRect>();
		EventSystem.Bind<List<PigeonMsg>>(EventName.OnBatchDeletePigeonMsg, OnBatchDeletePigeonMsg);
		EventSystem.Bind<PigeonMsg>(EventName.OnReadPigeonMsg, OnReadPigeonMsg);
	}

	private void Start()
	{
		scroll.onValueChanged.AddListener(delegate
		{
			TryShowBtnDelete();
		});
		btn_Delete.onClick.AddListener(delegate
		{
			UITip uITip = UIManager.Instance.ShowUI<UITip>();
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Tips");
			string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("DeleteTips");
			uITip.ShowTip(textByKey, textByKey2, delegate
			{
				PigeonMsgHelper.RemovePigeonMsg(msg);
				SetActive(isActive: false);
				uiPigeonMsg.RefreshView();
			}, null);
		});
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<List<PigeonMsg>>(EventName.OnBatchDeletePigeonMsg, OnBatchDeletePigeonMsg);
		EventSystem.UnBind<PigeonMsg>(EventName.OnReadPigeonMsg, OnReadPigeonMsg);
	}

	private void SetActive(bool isActive)
	{
		if (parentContent != null)
		{
			parentContent.SetActive(isActive);
		}
		else
		{
			base.gameObject.SetActive(isActive);
		}
	}

	private void OnBatchDeletePigeonMsg(List<PigeonMsg> list)
	{
		if (list.Contains(msg))
		{
			SetActive(isActive: false);
		}
	}

	private void OnReadPigeonMsg(PigeonMsg msg)
	{
		if (msg == this.msg)
		{
			AddTask();
		}
	}

	public void RefreshView(PigeonMsg msg, UIPigeonMsg uiPigeonMsg, GameObject parentContent = null)
	{
		this.msg = msg;
		this.uiPigeonMsg = uiPigeonMsg;
		this.parentContent = parentContent;
		RefreshNpc();
		RefreshContent();
		StartCoroutine(ResetScroll());
	}

	private void RefreshNpc()
	{
		PigeonMsg.SenderNpcData senderNpcData = msg.senderNpcData;
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("None");
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("Relation");
		string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("Love");
		if (senderNpcData.name == null)
		{
			avatar.gameObject.SetActive(value: false);
			txt_map.gameObject.SetActive(value: false);
			txt_NpcName.text = textByKey;
			txt_Relation.text = textByKey2 + ":" + textByKey;
			txt_Love.text = textByKey3 + ":" + textByKey;
			return;
		}
		avatar.gameObject.SetActive(value: true);
		string avatarName = senderNpcData.avatarName;
		string text = senderNpcData.name;
		avatar.SetData(avatarName, RoleAvatarShowStrle.HeadFrame_5);
		NPCData npcData = FunTool.GetNpcData(senderNpcData.jiaoQingId);
		if (npcData != null)
		{
			ButtonExtension.Get(avatar).RemoveAllClick().AddClick(npcData.ShowDetailView);
		}
		txt_NpcName.text = text;
		if (string.IsNullOrEmpty(senderNpcData.jiaoQingName))
		{
			txt_Relation.text = textByKey2 + ":" + textByKey;
		}
		else
		{
			string jiaoQingName = senderNpcData.jiaoQingName;
			txt_Relation.text = textByKey2 + ":" + jiaoQingName;
		}
		txt_Love.text = $"{textByKey3}:{senderNpcData.love}";
		string text2 = ((npcData == null) ? string.Empty : MapManager.GetMapFullName(npcData.birthplace));
		if (text2.Equals(string.Empty))
		{
			txt_map.gameObject.SetActive(value: false);
			return;
		}
		txt_map.gameObject.SetActive(value: true);
		txt_map.text = text2;
		txt_point.text = $"{npcData.point.X},{npcData.point.Y}";
	}

	private void RefreshContent()
	{
		string talk = msg.content;
		GProject.Data.TalkData.ReplaceTalkNames(ref talk);
		txt_Content.text = talk;
	}

	private void AddTask()
	{
		if (msg.taskId == 0)
		{
			return;
		}
		foreach (MyTaskData item in Singleton<GDataManager>.Instance.playerData.GetListDoTask())
		{
			if (item.taskId == msg.taskId)
			{
				return;
			}
		}
		GamePlaySingleton<TaskManager>.Instance.AddRunningTask(msg.taskId);
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GetTask");
		GProject.Data.TaskData taskData = Singleton<GDataManager>.Instance.dicTask[msg.taskId];
		textByKey = textByKey + ":" + taskData.name;
		UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
	}

	private IEnumerator ResetScroll()
	{
		btn_Delete.gameObject.SetActive(value: false);
		scroll.verticalNormalizedPosition = 1f;
		yield return null;
		TryShowBtnDelete();
	}

	private void TryShowBtnDelete()
	{
		if (txt_Content.text.Length <= 200 || scroll.verticalNormalizedPosition <= 0f || scroll.verticalNormalizedPosition - 0f <= float.Epsilon)
		{
			btn_Delete.gameObject.SetActive(value: true);
		}
	}
}
