using System.Collections;
using System.Collections.Generic;
using Gamepad.GamepadEventSystem;
using GProject.Data;
using IEvent;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class UIMainTask : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("panel_Task")]
	private GameObject panel_Task;

	[SerializeField]
	[BindField("toggle_Show")]
	private Toggle toggle_Show;

	[SerializeField]
	[BindField("toggle_Show/Background/go_Close")]
	private GameObject go_Close;

	[SerializeField]
	[BindField("panel_Task/ScrollViewTask/Viewport/trans_Content")]
	private Transform trans_Content;

	[SerializeField]
	[BindField("panel_Task/ScrollViewTask/Viewport/trans_Content/item_Task")]
	private GameObject item_Task;

	private Vector3 hidePos = new Vector3(800f, 0f, 0f);

	private Vector3 showPos = new Vector3(-227f, 0f, 0f);

	private float animTime = 0.5f;

	private void Start()
	{
		if (SandBoxManager.isSandBoxMode)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		EventSystem.Bind(EventName.TraceTask, UpdateTaskList);
		EventSystem.Bind<bool>(EventName.WorldTimePause, ClosePanel);
		EventSystem.Bind<bool>(EventName.OnTalkTouch, ClosePanel);
		EventSystem.Bind<bool>(EventName.UIWorldTime, ShowPanel);
		EventSystem.Bind<long>(EventName.TaskFail, OnTaskFail);
		EventSystem.Bind<long>(EventName.TaskFinish, OnTaskFinish);
		EventSystem.Bind<long, int>(EventName.TaskProcessUpdate, OnTaskProcessChange);
		GameEventManager.Instance.AddButtonDownInputEvent(TaskOpenOrClose, GameEventManager.Instance.GamePlayEvents[8]);
		InitUI();
		UpdateTaskList();
	}

	private void OnDestroy()
	{
		EventSystem.UnBind(EventName.TraceTask, UpdateTaskList);
		EventSystem.UnBind<bool>(EventName.WorldTimePause, ClosePanel);
		EventSystem.UnBind<bool>(EventName.OnTalkTouch, ClosePanel);
		EventSystem.UnBind<bool>(EventName.UIWorldTime, ShowPanel);
		EventSystem.UnBind<long>(EventName.TaskFail, OnTaskFail);
		EventSystem.UnBind<long>(EventName.TaskFinish, OnTaskFinish);
		EventSystem.UnBind<long, int>(EventName.TaskProcessUpdate, OnTaskProcessChange);
		if (!(GameEventManager.Instance == null))
		{
			GameEventManager.Instance.RemoveInputEvent(TaskOpenOrClose);
		}
	}

	private void TaskOpenOrClose(InputActionEventData eventData)
	{
		if ((bool)MapManager.Instance && MapManager.Instance.IsShowFlyChoose)
		{
			return;
		}
		bool isOn = toggle_Show.isOn;
		go_Close.SetActive(!isOn);
		toggle_Show.interactable = false;
		if (!isOn)
		{
			panel_Task.transform.DoLocalMovePosition(showPos, animTime, delegate
			{
				toggle_Show.isOn = true;
				toggle_Show.interactable = true;
			});
		}
		else
		{
			panel_Task.transform.DoLocalMovePosition(hidePos, animTime, delegate
			{
				toggle_Show.isOn = false;
				toggle_Show.interactable = true;
			});
		}
	}

	private void OnEnable()
	{
		StopCoroutine(UpDataTaskGuide());
		StartCoroutine(UpDataTaskGuide());
	}

	private void InitUI()
	{
		toggle_Show.onValueChanged.RemoveAllListeners();
		toggle_Show.onValueChanged.AddListener(delegate(bool isOn)
		{
			go_Close.SetActive(!isOn);
			toggle_Show.interactable = false;
			if (isOn)
			{
				panel_Task.transform.DoLocalMovePosition(showPos, animTime, delegate
				{
					toggle_Show.interactable = true;
				});
			}
			else
			{
				panel_Task.transform.DoLocalMovePosition(hidePos, animTime, delegate
				{
					toggle_Show.interactable = true;
				});
			}
		});
		go_Close.SetActive(value: false);
		item_Task.SetActive(value: false);
		toggle_Show.isOn = true;
		toggle_Show.onValueChanged.Invoke(arg0: true);
	}

	private void ShowPanel(bool isShow)
	{
		panel_Task.SetActive(isShow);
		toggle_Show.gameObject.SetActive(isShow);
	}

	private void ClosePanel(bool bClose)
	{
		if (panel_Task.activeInHierarchy)
		{
			UpdateTaskList();
		}
	}

	public void UpdateTaskList()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<MyTaskData> taskList = new List<MyTaskData>(Singleton<PlayerDataManager>.Instance.GetTraceTasks());
		List<MyTaskData> listDidTask = playerData.GetListDidTask();
		List<long> setTaskFail = playerData.setTaskFail;
		for (int num = taskList.Count - 1; num >= 0; num--)
		{
			bool flag = false;
			if (taskList[num].finish)
			{
				taskList.RemoveAt(num);
			}
			else
			{
				if (setTaskFail != null)
				{
					foreach (long item in setTaskFail)
					{
						if (item == taskList[num].taskId)
						{
							taskList.RemoveAt(num);
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					if (playerData.IsTaskClose(taskList[num].taskId))
					{
						taskList.RemoveAt(num);
						flag = true;
					}
					if (!flag)
					{
						foreach (MyTaskData item2 in listDidTask)
						{
							if (item2.taskId == taskList[num].taskId)
							{
								taskList.RemoveAt(num);
								break;
							}
						}
					}
				}
			}
		}
		Dictionary<long, bool> jingJieTaskData = Singleton<PlayerDataManager>.Instance.GetJingJieTaskData();
		List<(long, bool)> list = new List<(long, bool)>();
		if (Singleton<GDataManager>.Instance.playerData.m_bTraceWudao && jingJieTaskData != null)
		{
			foreach (KeyValuePair<long, bool> v in jingJieTaskData)
			{
				if (!v.Value && v.Key < 1000)
				{
					list.Add((v.Key, v.Value));
				}
				else
				{
					if (v.Key <= 1000)
					{
						continue;
					}
					foreach (MyTaskData item3 in taskList)
					{
						if (item3.taskId == v.Key)
						{
							taskList.Remove(item3);
							break;
						}
					}
					List<MyTaskData> list2 = Singleton<GDataManager>.Instance.playerData.listTraceTask;
					if (list2 == null)
					{
						list2 = new List<MyTaskData>();
					}
					if (list2.Find((MyTaskData data) => data.taskId == v.Key) == null)
					{
						list2.Add(new MyTaskData
						{
							taskId = v.Key
						});
					}
					bool flag2 = false;
					if (listDidTask != null)
					{
						foreach (MyTaskData item4 in listDidTask)
						{
							if (item4.taskId == v.Key)
							{
								flag2 = true;
								break;
							}
						}
					}
					if (!flag2)
					{
						list.Add((v.Key, v.Value));
					}
				}
			}
		}
		if (taskList == null)
		{
			return;
		}
		Dictionary<int, CollateralsData> collateralsDataDic = Singleton<GDataManager>.Instance.m_collateralsDataDic;
		Dictionary<long, TaskDes> dicTaskDes = Singleton<GDataManager>.Instance.dicTaskDes;
		string txtContentW = string.Empty;
		string firstWuDaoShow = string.Empty;
		bool flag3 = true;
		long wuDaoTask = 0L;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			(long, bool) tuple = list[num2];
			if (tuple.Item1 < 1000)
			{
				CollateralsData collateralsData = collateralsDataDic[(int)tuple.Item1];
				if (flag3)
				{
					flag3 = false;
					firstWuDaoShow = "开启" + collateralsData.name + ":";
				}
				else
				{
					txtContentW = txtContentW + "<color=#D8B572>开启" + collateralsData.name + ":</color>\n";
				}
				txtContentW = txtContentW + collateralsData.taskText + "\n";
				continue;
			}
			if (!dicTaskDes.ContainsKey(tuple.Item1))
			{
				DeBugHelper.LogError($"这个任务为什么找不到!! 任务id == {tuple.Item1}");
				return;
			}
			TaskDes taskDes = dicTaskDes[tuple.Item1];
			(wuDaoTask, _) = tuple;
			if (flag3)
			{
				flag3 = false;
				firstWuDaoShow = taskDes.name + ":";
			}
			else
			{
				txtContentW = txtContentW + "<color=#D8B572>" + taskDes.name + ":</color>\n";
			}
			bool flag4 = false;
			List<MyTaskData> listDoTask = Singleton<GDataManager>.Instance.playerData.GetListDoTask();
			if (listDoTask != null)
			{
				foreach (MyTaskData item5 in listDoTask)
				{
					GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(item5.taskId);
					if (taskDataById != null && taskDataById.id == taskDes.id)
					{
						List<(MyTaskData, GProject.Data.TaskData)> list3 = new List<(MyTaskData, GProject.Data.TaskData)>();
						list3.Add((item5, taskDataById));
						TaskProcess taskProcessByIndex = list3[0].Item2.GetTaskProcessByIndex(list3[0].Item1.taskValue);
						if (taskProcessByIndex != null)
						{
							string text = taskProcessByIndex.tip + GamePlaySingleton<WorldEvolutionControl>.Instance.GetBangJiaTip(list3[0].Item1.taskId, list3[0].Item1.taskValue);
							txtContentW = txtContentW + text + "\n";
						}
						flag4 = true;
					}
				}
			}
			if (flag4)
			{
				continue;
			}
			TaskDes taskDesById = Singleton<GDataManager>.Instance.GetTaskDesById(tuple.Item1);
			bool flag5 = true;
			if (taskDesById == null)
			{
				continue;
			}
			List<MyTaskData> listDidTask2 = Singleton<GDataManager>.Instance.playerData.GetListDidTask();
			if (listDidTask2 != null)
			{
				foreach (MyTaskData item6 in listDidTask2)
				{
					if (item6.taskId == tuple.Item1)
					{
						txtContentW = txtContentW + taskDesById.introduction + "(已完成)\n";
						flag5 = false;
						break;
					}
				}
			}
			if (flag5)
			{
				txtContentW = txtContentW + taskDesById.introduction + "\n";
			}
		}
		int wudaoTraceNum = Mathf.Clamp(list.Count, 0, 1);
		List<long> jingJieWuDaoTask = Singleton<PlayerDataManager>.Instance.GetJingJieWuDaoTask();
		for (int num3 = taskList.Count - 1; num3 >= 0; num3--)
		{
			if (jingJieWuDaoTask.Contains(taskList[num3].taskId))
			{
				taskList.RemoveAt(num3);
			}
		}
		trans_Content.SimplePool(taskList.Count + wudaoTraceNum, delegate(Transform item, int idx)
		{
			Text component = item.FindChildByName("txt_Wudao").GetComponent<Text>();
			Text component2 = item.FindChildByName("txt_WudaoTitle").GetComponent<Text>();
			Text component3 = item.FindChildByName("txt_Tittle").GetComponent<Text>();
			Text component4 = item.FindChildByName("txt_Content").GetComponent<Text>();
			component.text = string.Empty;
			component2.text = string.Empty;
			component3.text = string.Empty;
			component4.text = string.Empty;
			if (idx < wudaoTraceNum)
			{
				component.gameObject.SetActive(value: true);
				component.text = "【武道之路】";
				component4.text = txtContentW;
				component2.text = firstWuDaoShow;
				component4.GetComponentInChildren<UITaskZhiYing>().SetUIData(wuDaoTask);
			}
			else
			{
				idx -= wudaoTraceNum;
				component.gameObject.SetActive(value: true);
				component2.gameObject.SetActive(value: true);
				component3.gameObject.SetActive(value: true);
				long taskId = taskList[idx].taskId;
				GProject.Data.TaskData taskDataById2 = Singleton<GDataManager>.Instance.GetTaskDataById(taskId);
				if (taskDataById2 == null)
				{
					item.gameObject.SetActive(value: false);
				}
				else
				{
					component.text = $"【{(TaskLabel)taskDataById2.labelId}】";
					if (WordManager.Singleton.Open)
					{
						component.text = component.text.Replace("江湖恩仇", "Jianghu Enmity").Replace("情字难舍", "Love and Passion").Replace("世间奇遇2", "World Adventure2")
							.Replace("世间奇遇", "World Adventure")
							.Replace("营生委托", "Livelihood Commission")
							.Replace("人物志", "Character Chronicles")
							.Replace("帮派任务", "Gang Missions");
					}
					component4.GetComponentInChildren<UITaskZhiYing>().SetUIData(taskId);
					GProject.Data.TaskData taskDataById3 = Singleton<GDataManager>.Instance.GetTaskDataById(taskId);
					if (taskDataById3 != null)
					{
						component3.text = GamePlaySingleton<TaskManager>.Instance.GetTaskName(taskDataById3) + "：";
						component2.text = component3.text;
						component4.text = "";
					}
					if (taskList[idx].finish)
					{
						TaskDes taskDesById2 = Singleton<GDataManager>.Instance.GetTaskDesById(taskId);
						if (taskDesById2 != null)
						{
							component4.text = taskDesById2.finishDes;
						}
					}
					else if (taskList[idx].fail)
					{
						TaskDes taskDesById3 = Singleton<GDataManager>.Instance.GetTaskDesById(taskId);
						if (taskDesById3 != null)
						{
							component4.text = taskDesById3.failDes;
						}
					}
					else if (playerData.GetDoingTask(taskId) != null)
					{
						TaskProcess taskProcessByIndex2 = taskDataById3.GetTaskProcessByIndex(taskList[idx].taskValue);
						if (taskProcessByIndex2 != null)
						{
							component4.text = taskProcessByIndex2.tip + GamePlaySingleton<WorldEvolutionControl>.Instance.GetBangJiaTip(taskId, taskList[idx].taskValue);
						}
					}
					else
					{
						PlayerData playerData2 = Singleton<GDataManager>.Instance.playerData;
						if (playerData2.m_zhiYingTipShow.ContainsKey(taskId))
						{
							TaskZhiYing taskZhiYingById = Singleton<GDataManager>.Instance.GetTaskZhiYingById(taskId);
							if (taskZhiYingById != null)
							{
								component4.text = taskZhiYingById.des;
							}
							else
							{
								List<string> list4 = playerData2.m_zhiYingTipShow[taskId].ToStringList_2();
								if (list4.Count >= 2)
								{
									component4.text = list4[1];
								}
							}
						}
						else if (Singleton<GDataManager>.Instance.GetTaskDataById(taskId).taskType == 0)
						{
							TaskProcess taskProcessByIndex3 = taskDataById3.GetTaskProcessByIndex(taskList[idx].taskValue);
							if (taskProcessByIndex3 != null)
							{
								component4.text = taskProcessByIndex3.tip + GamePlaySingleton<WorldEvolutionControl>.Instance.GetBangJiaTip(taskId, taskList[idx].taskValue);
							}
						}
					}
					component4.gameObject.SetActive(value: true);
					if (component4.text.Length <= 15)
					{
						component4.text += "\n";
					}
				}
			}
		});
	}

	private void OnTaskFinish(long taskId)
	{
		MyTaskData tracedTask = GetTracedTask(taskId);
		if (tracedTask != null)
		{
			tracedTask.finish = true;
			UpdateTaskList();
		}
	}

	private void OnTaskProcessChange(long taskId, int taskValue)
	{
		MyTaskData tracedTask = GetTracedTask(taskId);
		if (tracedTask != null)
		{
			tracedTask.taskValue = taskValue;
			UpdateTaskList();
		}
	}

	private void OnTaskFail(long taskId)
	{
		MyTaskData tracedTask = GetTracedTask(taskId);
		if (tracedTask != null)
		{
			tracedTask.fail = true;
			UpdateTaskList();
		}
	}

	private MyTaskData GetTracedTask(long taskId)
	{
		List<MyTaskData> listTraceTask = Singleton<GDataManager>.Instance.playerData.listTraceTask;
		if (listTraceTask != null)
		{
			for (int i = 0; i < listTraceTask.Count; i++)
			{
				if (listTraceTask[i].taskId == taskId)
				{
					return listTraceTask[i];
				}
			}
		}
		return null;
	}

	private IEnumerator UpDataTaskGuide()
	{
		while (true)
		{
			yield return new WaitForSeconds(1f);
		}
	}
}
