using System.Collections.Generic;
using System.Linq;
using Gamepad.GamepadEventSystem;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIGangTask : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Btn_Bg")]
	private Button btn_Bg;

	[SerializeField]
	[BindField("Trans_Content")]
	private Transform trans_Content;

	[SerializeField]
	[BindField("Btn_Close")]
	private Button btn_Close;

	private RuntimeGangData runtimeGangData;

	private GangTaskItem curSelectItem;

	private List<GangTaskItem> allItems = new List<GangTaskItem>();

	private void Start()
	{
		btn_Bg.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UIGangTask");
		});
		btn_Close.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UIGangTask");
		});
	}

	private void OnEnable()
	{
		EventSystem.Bind(EventName.RefreshGangTaskItemListState, RefreshItemListState);
	}

	private void OnDisable()
	{
		EventSystem.UnBind(EventName.RefreshGangTaskItemListState, RefreshItemListState);
	}

	public void RefreshView(int gangId)
	{
		runtimeGangData = GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(gangId);
		if (runtimeGangData == null)
		{
			Debug.LogError($"帮派id不正确:{gangId}");
		}
		else
		{
			RefreshItemList();
		}
	}

	private void RefreshItemList()
	{
		List<GangTask> taskList = runtimeGangData.taskDict.Values.ToList();
		taskList.Sort((GangTask x, GangTask y) => y.isRankUp.CompareTo(x.isRankUp));
		allItems.Clear();
		trans_Content.SimplePool(taskList.Count, delegate(Transform transItem, int index)
		{
			GangTask task = taskList[index];
			GangTaskItem item = transItem.GetComponent<GangTaskItem>();
			allItems.Add(item);
			item.RefreshItem(task, delegate
			{
				OnItemClick(item);
			});
		});
	}

	private void OnItemClick(GangTaskItem item)
	{
		SelectItem(item);
		switch (item.task.state)
		{
		case GangTask.State.NotGet:
		{
			UITip uITip = UIManager.Instance.ShowUI<UITip>();
			string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("Tips");
			GangOrderData gangOrderData = Singleton<GDataManager>.Instance.m_gangOrderDataDic[Singleton<GDataManager>.Instance.playerData.gangLv];
			string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("GetTaskTips", gangOrderData.taskCount);
			textByKey3 = string.Format(textByKey3, item.task.Data.award);
			uITip.ShowTip(textByKey2, textByKey3, delegate
			{
				item.task.OnGet();
				item.RefreshNpcPos();
				item.RefreshRemainFailedTime();
				RefreshItemListState();
				string textByKey4 = Singleton<LanguageManager>.Instance.GetTextByKey("GetTaskSuccessTips");
				UIManager.Instance.ShowGetItemAddToList(null, textByKey4, 0L);
			}, null, hideCancelBtn: false, isUp: false, null, item.gameObject);
			break;
		}
		case GangTask.State.Doing:
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("TaskGotTips");
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			break;
		}
		}
	}

	private void RefreshItemListState()
	{
		foreach (GangTaskItem allItem in allItems)
		{
			allItem.RefreshState();
		}
		if (allItems.Count > 0)
		{
			GameEventManager.Instance.SetSelectGameObject(allItems[0].gameObject);
		}
	}

	private void SelectItem(GangTaskItem item)
	{
		if (!(item == curSelectItem))
		{
			if (curSelectItem != null)
			{
				curSelectItem.OnSelect(isSelected: false);
			}
			item.OnSelect(isSelected: true);
			curSelectItem = item;
		}
	}
}
