using System;
using System.Drawing;
using IEvent;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GangTaskItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Go_Selected")]
	private GameObject go_Selected;

	[SerializeField]
	[BindField("Txt_TaskName")]
	private Text txt_TaskName;

	[SerializeField]
	[BindField("Txt_TaskRank")]
	private Text txt_TaskRank;

	[SerializeField]
	[BindField("Txt_TaskDesc")]
	private Text txt_TaskDesc;

	[SerializeField]
	[BindField("Txt_NpcPos")]
	private Text txt_NpcPos;

	[SerializeField]
	[BindField("Txt_GangCoin")]
	private Text txt_GangCoin;

	[SerializeField]
	[BindField("Txt_RemainRefreshTime")]
	private Text txt_RemainRefreshTime;

	[SerializeField]
	[BindField("Txt_RemainFailedTime")]
	private Text txt_RemainFailedTime;

	[SerializeField]
	[BindField("Txt_State")]
	private Text txt_State;

	[SerializeField]
	[BindField("Btn_Inactive")]
	private Button btn_Inactive;

	[SerializeField]
	[BindField("Go_Success")]
	private GameObject go_Success;

	[SerializeField]
	[BindField("Go_Failed")]
	private GameObject go_Failed;

	[SerializeField]
	[BindField("Remove")]
	private Button btn_remove;

	private Button btn;

	public GangTask task;

	private void Awake()
	{
		btn = GetComponent<Button>();
	}

	private void Start()
	{
		btn_remove.onClick.AddListener(OnRemove);
		btn_Inactive.onClick.AddListener(delegate
		{
			if (task.state == GangTask.State.NotGet)
			{
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				if (!task.isRankUp && playerData.gangLv > task.Data.rank)
				{
					string itemName = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GangTaskGotFailed"), playerData.gangLv, task.Data.rank);
					UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
				}
				else
				{
					GangOrderData gangOrderData = Singleton<GDataManager>.Instance.m_gangOrderDataDic[playerData.gangLv];
					if (GamePlaySingleton<GangManager>.Instance.GetPlayerDoingTaskCount() >= gangOrderData.taskCount)
					{
						string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GetTaskFailedTips");
						UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
					}
				}
			}
		});
	}

	public void RefreshItem(GangTask task, UnityAction onClick)
	{
		this.task = task;
		btn.onClick.RemoveAllListeners();
		btn.onClick.AddListener(onClick);
		txt_TaskName.text = task.name;
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("RankTask");
		txt_TaskRank.text = $"{task.Data.rank}{textByKey}";
		UnityEngine.Color color = default(UnityEngine.Color);
		switch (task.Data.rank)
		{
		case 1:
			color = new UnityEngine.Color(255f, 165f, 0f);
			break;
		case 2:
			color = new UnityEngine.Color(128f, 0f, 128f);
			break;
		case 3:
			color = UnityEngine.Color.blue;
			break;
		case 4:
			color = UnityEngine.Color.green;
			break;
		case 5:
			color = UnityEngine.Color.white;
			break;
		}
		txt_TaskRank.color = color;
		string text = task.desc;
		NPCData npcData = FunTool.GetNpcData(task.param.npcId);
		if (npcData != null)
		{
			text = task.desc.Replace("npcName", npcData.GetOriginName(), StringComparison.Ordinal);
		}
		txt_TaskDesc.text = text ?? "";
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("GangCoin");
		txt_GangCoin.text = $"{textByKey2}<color=#199b00>+{task.Data.award}</color>";
		RefreshNpcPos();
		RefreshRemainRefreshTime();
		RefreshRemainFailedTime();
		RefreshState();
		OnSelect(isSelected: false);
	}

	public void RefreshNpcPos()
	{
		if (task.param.npcId == 0)
		{
			txt_NpcPos.gameObject.SetActive(value: false);
			return;
		}
		if (task.state == GangTask.State.NotGet)
		{
			txt_NpcPos.gameObject.SetActive(value: false);
			return;
		}
		NPCData npcData = FunTool.GetNpcData(task.param.npcId);
		if (npcData != null)
		{
			txt_NpcPos.gameObject.SetActive(value: true);
			Point point = (npcData.IsPartner() ? Singleton<GDataManager>.Instance.playerData.GetPoint() : npcData.point);
			string text = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GangTaskNpcPos"), MapManager.GetMapFullName(npcData.birthplace), point.X, point.Y);
			txt_NpcPos.text = text;
		}
	}

	private void RefreshRemainRefreshTime()
	{
		txt_RemainRefreshTime.gameObject.SetActive(!task.isRankUp && task.state != GangTask.State.Doing);
		if (!task.isRankUp)
		{
			RuntimeGangData runtimeGangData = GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(task.gangId);
			txt_RemainRefreshTime.text = GamePlaySingleton<GangManager>.Instance.GetTaskRemainRefreshTime(runtimeGangData);
		}
	}

	public void OnSubmit()
	{
		if (btn_Inactive.gameObject.activeInHierarchy)
		{
			btn_Inactive.onClick?.Invoke();
		}
		else
		{
			btn.onClick?.Invoke();
		}
	}

	public void OnRemove()
	{
		UIManager.Instance.ShowUI<UITip>().ShowTip(Singleton<LanguageManager>.Instance.GetTextByKey("key4"), Singleton<LanguageManager>.Instance.GetTextByKey("GangTaskRemoveTips"), delegate
		{
			task.Failed();
			EventSystem.Fire(EventName.RefreshGangTaskItemListState);
		}, null, hideCancelBtn: false, isUp: false, null, base.gameObject);
	}

	public void RefreshRemainFailedTime()
	{
		if (task.isRankUp)
		{
			txt_RemainFailedTime.gameObject.SetActive(value: false);
			return;
		}
		if (task.state != GangTask.State.Doing)
		{
			txt_RemainFailedTime.gameObject.SetActive(value: false);
			return;
		}
		if (task.Data.time == 0)
		{
			txt_RemainFailedTime.gameObject.SetActive(value: false);
			return;
		}
		txt_RemainFailedTime.gameObject.SetActive(value: true);
		long time = task.faildTimeStamp - Singleton<GDataManager>.Instance.playerData.gameTime;
		int num = WorldTime.GetTimeAtTime(time, TimeUnit.D) - 1;
		int timeAtTime = WorldTime.GetTimeAtTime(time, TimeUnit.S);
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("RemainFailedTime");
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("Day");
		string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("ShiChen");
		txt_RemainFailedTime.text = $"{textByKey}：{num}{textByKey2}{timeAtTime}{textByKey3}";
	}

	public void RefreshState()
	{
		if (task.type == GangTask.Type.CollectItem && task.state == GangTask.State.Doing)
		{
			task.CheckItem();
		}
		btn_Inactive.gameObject.SetActive(value: false);
		go_Success.SetActive(value: false);
		go_Failed.SetActive(value: false);
		btn_remove.gameObject.SetActive(!task.isRankUp && task.state == GangTask.State.Doing);
		txt_RemainRefreshTime.gameObject.SetActive(!task.isRankUp && task.state != GangTask.State.Doing);
		switch (task.state)
		{
		case GangTask.State.NotGet:
		{
			txt_State.text = "[<color=#199B00>" + Singleton<LanguageManager>.Instance.GetTextByKey("TaskNotGot") + "</color>]";
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			GangOrderData gangOrderData = Singleton<GDataManager>.Instance.m_gangOrderDataDic[playerData.gangLv];
			if (!task.isRankUp && playerData.gangLv > task.Data.rank)
			{
				btn_Inactive.gameObject.SetActive(value: true);
			}
			else if (GamePlaySingleton<GangManager>.Instance.GetPlayerDoingTaskCount() >= gangOrderData.taskCount)
			{
				btn_Inactive.gameObject.SetActive(value: true);
			}
			break;
		}
		case GangTask.State.Doing:
			txt_State.text = "[<color=#199B00>" + Singleton<LanguageManager>.Instance.GetTextByKey("TaskGot") + "</color>]";
			break;
		case GangTask.State.Success:
			btn_Inactive.gameObject.SetActive(value: true);
			go_Success.SetActive(value: true);
			txt_State.text = "[<color=#199B00>" + Singleton<LanguageManager>.Instance.GetTextByKey("TaskSuccess") + "</color>]";
			break;
		case GangTask.State.Failed:
			btn_Inactive.gameObject.SetActive(value: true);
			go_Failed.SetActive(value: true);
			txt_State.text = "[<color=#FE2600>" + Singleton<LanguageManager>.Instance.GetTextByKey("TaskFailed") + "</color>]";
			break;
		}
	}

	public void OnSelect(bool isSelected)
	{
		go_Selected.SetActive(isSelected);
	}
}
