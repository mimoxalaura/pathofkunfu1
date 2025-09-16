using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Gamepad.Selectable;
using GProject.Data;
using IEvent;
using Manager;
using UnityEngine;
using UnityEngine.UI;

public class UITask : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("panel_List/Viewport/toggleGroup_TaskType")]
	private Transform taskTran;

	public List<Toggle> m_myAllToggle;

	private string tmptxt1 = "修习吐纳：";

	private string tmptxt2 = "突境破界，方为入武，依杜颜白所言，村东北寒潭处，或能有所奇缘.....(需先打通手太阴经，手阳明经。)";

	private TaskState curTaskState;

	private UnityEngine.Color colorDoing = new UnityEngine.Color(0.5f, 0.5f, 0.5f);

	private UnityEngine.Color colorFailed = new UnityEngine.Color(0.5f, 0.5f, 0.5f);

	private UnityEngine.Color colorFinished = new UnityEngine.Color(0f, 0f, 0f);

	public override void OnAwake()
	{
		if (Singleton<GDataManager>.Instance.playerData.listTraceTask == null)
		{
			Singleton<GDataManager>.Instance.playerData.listTraceTask = new List<MyTaskData>();
		}
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			int index = i;
			m_myAllToggle[i].onValueChanged.RemoveAllListeners();
			m_myAllToggle[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(m_myAllToggle[index], isOn, index);
			});
		}
	}

	public override void OnShow(ViewData data = null)
	{
		base.gameObject.SetActive(value: true);
		curTaskState = TaskState.Doing;
		InitTaskData();
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
		}
		m_myAllToggle[0].GetComponent<ToggleItem>().SetTextShow(isShow: true);
	}

	public override void OnHide()
	{
		base.gameObject.SetActive(value: false);
	}

	private void OnToggleClick(Toggle toggle, bool isOn, int index)
	{
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
			if (isOn && index == i)
			{
				m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: true);
				curTaskState = (TaskState)(i + 1);
				InitTaskData();
			}
		}
	}

	private void InitTaskData()
	{
		taskTran.SimplePool(0, null);
		List<(MyTaskData, GProject.Data.TaskData)> showTaskList = GetShowTaskList();
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		if (player.m_zhiYingTipShow.Count > 0 && curTaskState == TaskState.Doing)
		{
			foreach (KeyValuePair<long, string> item in player.m_zhiYingTipShow)
			{
				if (!player.IsTaskClose(item.Key) && player.GetFinisthTask(item.Key) == null)
				{
					MyTaskData myTaskData = new MyTaskData();
					myTaskData.finish = false;
					myTaskData.taskId = item.Key;
					myTaskData.taskValue = 1;
					GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(item.Key);
					showTaskList.Add((myTaskData, taskDataById));
				}
			}
		}
		Dictionary<int, List<(MyTaskData, GProject.Data.TaskData)>> allTask = new Dictionary<int, List<(MyTaskData, GProject.Data.TaskData)>>();
		for (int i = 1; i < 8; i++)
		{
			List<(MyTaskData, GProject.Data.TaskData)> list = new List<(MyTaskData, GProject.Data.TaskData)>();
			foreach (var item2 in showTaskList)
			{
				if (item2.Item2 != null && item2.Item2.labelId == i)
				{
					list.Add(item2);
				}
			}
			allTask[i] = list;
		}
		int otherNum = 0;
		if (curTaskState == TaskState.Doing)
		{
			otherNum = 1;
		}
		List<long> wuDaoTask = new List<long>();
		int count = 8 + otherNum - 1;
		taskTran.SimplePool(count, delegate(Transform itemTask, int taskIdx)
		{
			if (otherNum == 1)
			{
				if (taskIdx >= 2 && taskIdx <= 5)
				{
					itemTask.gameObject.SetActive(value: false);
					return;
				}
			}
			else if (taskIdx >= 1 && taskIdx <= 4)
			{
				itemTask.gameObject.SetActive(value: false);
				return;
			}
			Text component = itemTask.Find("name").GetComponent<Text>();
			Transform transPar = itemTask.Find("trans_TaskList").transform;
			Button Zhan = itemTask.Find("Background/zhan").GetComponent<Button>();
			Button Shou = itemTask.Find("Background/shou").GetComponent<Button>();
			GameObject obj = itemTask.Find("Background").gameObject;
			SubmitBySelectable component2 = itemTask.Find("name/Selectable").GetComponent<SubmitBySelectable>();
			if (component2 != null)
			{
				component2.OnSubmitClick.RemoveAllListeners();
				component2.OnSubmitClick.AddListener(delegate
				{
					if (Zhan.gameObject.activeInHierarchy)
					{
						transPar.gameObject.SetActive(value: true);
						Zhan.gameObject.SetActive(value: false);
						Shou.gameObject.SetActive(value: true);
					}
					else
					{
						transPar.gameObject.SetActive(value: false);
						Zhan.gameObject.SetActive(value: true);
						Shou.gameObject.SetActive(value: false);
					}
				});
			}
			Zhan.onClick.RemoveAllListeners();
			Zhan.onClick.AddListener(delegate
			{
				transPar.gameObject.SetActive(value: true);
				Zhan.gameObject.SetActive(value: false);
				Shou.gameObject.SetActive(value: true);
			});
			Shou.onClick.RemoveAllListeners();
			Shou.onClick.AddListener(delegate
			{
				transPar.gameObject.SetActive(value: false);
				Zhan.gameObject.SetActive(value: true);
				Shou.gameObject.SetActive(value: false);
			});
			Zhan.gameObject.SetActive(value: false);
			Shou.gameObject.SetActive(value: false);
			obj.gameObject.SetActive(value: true);
			if (otherNum > 0 && taskIdx == 0)
			{
				if (Singleton<GDataManager>.Instance.playerData.attribute >= 10)
				{
					itemTask.gameObject.SetActive(value: false);
				}
				else if (taskIdx == 2)
				{
					itemTask.gameObject.SetActive(value: false);
				}
				else
				{
					component.text = (WordManager.Singleton.Open ? "New Path:" : "【武道之路】");
					Shou.gameObject.SetActive(value: true);
					Dictionary<long, bool> dic = Singleton<PlayerDataManager>.Instance.GetJingJieTaskData();
					Dictionary<int, CollateralsData> cfgs = Singleton<GDataManager>.Instance.m_collateralsDataDic;
					Dictionary<long, TaskDes> cfgTasks = Singleton<GDataManager>.Instance.dicTaskDes;
					if (dic != null)
					{
						transPar.SimplePool(dic.Count, delegate(Transform item, int index)
						{
							Button component3 = item.Find("btn_trace").GetComponent<Button>();
							GameObject traceGo = item.Find("btn_trace/go_trace").gameObject;
							Text component4 = item.Find("txt_tittle").GetComponent<Text>();
							Text component5 = item.Find("txt_content").GetComponent<Text>();
							KeyValuePair<long, bool> keyValuePair = dic.ElementAt(index);
							component4.color = colorFailed;
							component5.color = colorFailed;
							traceGo.SetActive(Singleton<GDataManager>.Instance.playerData.m_bTraceWudao);
							component3.gameObject.SetActive(value: true);
							if (index != 0)
							{
								component3.gameObject.SetActive(value: false);
							}
							else
							{
								component3.onClick.RemoveAllListeners();
								component3.onClick.AddListener(delegate
								{
									Singleton<GDataManager>.Instance.playerData.m_bTraceWudao = !Singleton<GDataManager>.Instance.playerData.m_bTraceWudao;
									EventSystem.Fire(EventName.TraceTask);
									traceGo.SetActive(Singleton<GDataManager>.Instance.playerData.m_bTraceWudao);
								});
							}
							if (keyValuePair.Key < 1000)
							{
								CollateralsData collateralsData = cfgs[(int)keyValuePair.Key];
								if (WordManager.Singleton.Open)
								{
									component4.text = "Open" + collateralsData.name + "：";
								}
								else
								{
									component4.text = "开启" + collateralsData.name + "：";
								}
								component5.text = collateralsData.taskText;
								if (keyValuePair.Value)
								{
									component4.color = colorDoing;
									component5.color = colorDoing;
									component5.text += (WordManager.Singleton.Open ? "completed" : "(已完成)");
								}
							}
							else if (!cfgTasks.ContainsKey(keyValuePair.Key))
							{
								DeBugHelper.LogError($"这个任务为什么找不到!! 任务id == {keyValuePair.Key}");
							}
							else
							{
								wuDaoTask.Add(keyValuePair.Key);
								TaskDes taskDes = cfgTasks[keyValuePair.Key];
								component4.text = taskDes.name + "：";
								bool flag = false;
								List<MyTaskData> listDoTask = Singleton<GDataManager>.Instance.playerData.GetListDoTask();
								if (listDoTask != null)
								{
									foreach (MyTaskData item3 in listDoTask)
									{
										GProject.Data.TaskData taskDataById2 = Singleton<GDataManager>.Instance.GetTaskDataById(item3.taskId);
										if (taskDataById2 != null && taskDataById2.id == taskDes.id)
										{
											List<(MyTaskData, GProject.Data.TaskData)> list2 = new List<(MyTaskData, GProject.Data.TaskData)> { (item3, taskDataById2) };
											TaskProcess taskProcessByIndex = list2[0].Item2.GetTaskProcessByIndex(list2[0].Item1.taskValue);
											if (taskProcessByIndex != null)
											{
												component5.text = taskProcessByIndex.tip + GamePlaySingleton<WorldEvolutionControl>.Instance.GetBangJiaTip(list2[0].Item1.taskId, list2[0].Item1.taskValue);
											}
											flag = true;
										}
									}
								}
								if (!flag)
								{
									TaskDes taskDesById = Singleton<GDataManager>.Instance.GetTaskDesById(keyValuePair.Key);
									if (taskDesById != null)
									{
										component5.text = taskDesById.introduction;
									}
									List<MyTaskData> listDidTask = Singleton<GDataManager>.Instance.playerData.GetListDidTask();
									if (listDidTask != null)
									{
										foreach (MyTaskData item4 in listDidTask)
										{
											if (item4.taskId == keyValuePair.Key)
											{
												component4.color = colorDoing;
												component5.color = colorDoing;
												component5.text += (WordManager.Singleton.Open ? "completed" : "(已完成)");
												break;
											}
										}
									}
								}
							}
						});
						transPar.gameObject.SetActive(value: true);
					}
				}
			}
			else if (taskIdx + 1 - otherNum == 7)
			{
				component.text = $"【{TaskLabel.帮派任务}】";
				if (WordManager.Singleton.Open)
				{
					component.text = $"【{TaskLabel.帮派任务}】".Replace("帮派任务", "GangTask");
				}
				Shou.gameObject.SetActive(value: true);
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				if (playerData.gang == 0)
				{
					transPar.SimplePool(0, null);
				}
				else
				{
					RuntimeGangData myGroupMainGang = playerData.GetMyGroupMainGang();
					GangTask.State state = GangTask.State.NotGet;
					switch (curTaskState)
					{
					case TaskState.Doing:
						state = GangTask.State.Doing;
						break;
					case TaskState.Failed:
						state = GangTask.State.Failed;
						break;
					case TaskState.Finished:
						state = GangTask.State.Success;
						break;
					}
					List<GangTask> showTaskList2 = new List<GangTask>();
					foreach (KeyValuePair<int, GangTask> item5 in myGroupMainGang.taskDict)
					{
						GangTask value = item5.Value;
						if (value.state == state)
						{
							showTaskList2.Add(value);
						}
					}
					string remainRefreshTime = GamePlaySingleton<GangManager>.Instance.GetTaskRemainRefreshTime(myGroupMainGang);
					transPar.SimplePool(showTaskList2.Count, delegate(Transform transItem, int index)
					{
						GangTask gangTask = showTaskList2[index];
						Text component3 = transItem.Find("txt_tittle").GetComponent<Text>();
						Text component4 = transItem.Find("txt_content").GetComponent<Text>();
						component3.text = gangTask.name + ":";
						string text = gangTask.desc;
						if (gangTask.param.npcId != 0)
						{
							NPCData npcData = FunTool.GetNpcData(gangTask.param.npcId);
							if (npcData != null)
							{
								text = text.Replace("npcName", npcData.name, StringComparison.Ordinal);
								Point point = (npcData.IsPartner() ? Singleton<GDataManager>.Instance.playerData.GetPoint() : npcData.point);
								text = text.Replace(npcData.name, $"\u00a0{npcData.name}【{MapManager.GetMapFullName(npcData.birthplace)}({point.X},{point.Y})】", StringComparison.Ordinal);
							}
						}
						component4.text = text;
						if (gangTask.state == GangTask.State.Doing && !gangTask.isRankUp)
						{
							component4.text += remainRefreshTime;
						}
						transItem.Find("btn_trace").GetComponent<Button>().gameObject.SetActive(value: false);
					});
				}
			}
			else
			{
				int nowIndex = taskIdx;
				if (otherNum == 0)
				{
					nowIndex = taskIdx + 1;
				}
				Shou.gameObject.SetActive(value: true);
				component.text = $"【{(TaskLabel)nowIndex}】";
				if (WordManager.Singleton.Open)
				{
					component.text = $"【{(TaskLabel)nowIndex}】".Replace("江湖恩仇", "Jianghu Feuds").Replace("情字难舍", "Love and Longing").Replace("世间奇遇", "Worldly Adventures")
						.Replace("世间奇遇2", "Worldly Adventures 2")
						.Replace("营生委托", "Livelihood Requests")
						.Replace("人物志", "Character Chronicles")
						.Replace("帮派任务", "Gang Missions");
				}
				transPar.SimplePool(0, delegate
				{
				});
				if (allTask.ContainsKey(nowIndex) && allTask[nowIndex].Count > 0)
				{
					transPar.gameObject.SetActive(value: true);
					transPar.SimplePool(allTask[nowIndex].Count, delegate(Transform transform, int index)
					{
						Button component3 = transform.Find("btn_trace").GetComponent<Button>();
						GameObject traceGo = transform.Find("btn_trace/go_trace").gameObject;
						Text component4 = transform.Find("txt_tittle").GetComponent<Text>();
						Text component5 = transform.Find("txt_content").GetComponent<Text>();
						(MyTaskData, GProject.Data.TaskData) task = allTask[nowIndex][index];
						if (wuDaoTask.Contains(task.Item1.taskId))
						{
							transform.gameObject.SetActive(value: false);
						}
						else
						{
							bool flag = Singleton<PlayerDataManager>.Instance.IsTaskTraced(task.Item1.taskId);
							traceGo.SetActive(flag);
							if (flag)
							{
								traceGo.SetActive(flag);
							}
							if (curTaskState != TaskState.Doing)
							{
								component3.gameObject.SetActive(value: false);
							}
							else
							{
								component3.gameObject.SetActive(value: true);
								component3.onClick.RemoveAllListeners();
								component3.onClick.AddListener(delegate
								{
									if (Singleton<PlayerDataManager>.Instance.IsTaskTraced(task.Item1.taskId))
									{
										traceGo.SetActive(value: false);
										Singleton<PlayerDataManager>.Instance.RemoveTraceTask(task.Item1.taskId);
									}
									else if (Singleton<PlayerDataManager>.Instance.ZhuiZhongTaskIsFull())
									{
										Singleton<LanguageManager>.Instance.ShowLanguageTips("Task_Tip_1");
									}
									else
									{
										List<MyTaskData> listTraceTask = Singleton<GDataManager>.Instance.playerData.listTraceTask;
										traceGo.SetActive(value: true);
										listTraceTask.Add(task.Item1);
										(int, int, int) taskProcessMapId = Singleton<PlayerDataManager>.Instance.GetTaskProcessMapId(task.Item1.taskId);
										Singleton<PlayerDataManager>.Instance.SetZhuiZhongTaskPos(task.Item1.taskId, taskProcessMapId.Item1, taskProcessMapId.Item2, taskProcessMapId.Item3);
										EventSystem.Fire(EventName.TraceTask);
									}
								});
							}
							string text = "";
							switch (curTaskState)
							{
							case TaskState.Doing:
							{
								component4.color = colorDoing;
								component5.color = colorDoing;
								TaskProcess taskProcessByIndex = task.Item2.GetTaskProcessByIndex(task.Item1.taskValue);
								if (taskProcessByIndex != null)
								{
									text = taskProcessByIndex.tip + GamePlaySingleton<WorldEvolutionControl>.Instance.GetBangJiaTip(task.Item1.taskId, task.Item1.taskValue);
								}
								break;
							}
							case TaskState.Failed:
							{
								component4.color = colorFailed;
								component5.color = colorFailed;
								TaskDes taskDesById2 = Singleton<GDataManager>.Instance.GetTaskDesById(task.Item1.taskId);
								if (taskDesById2 != null)
								{
									text = taskDesById2.failDes;
								}
								break;
							}
							case TaskState.Finished:
							{
								component4.color = colorFinished;
								component5.color = colorFinished;
								TaskDes taskDesById = Singleton<GDataManager>.Instance.GetTaskDesById(task.Item1.taskId);
								if (taskDesById != null)
								{
									text = taskDesById.finishDes;
								}
								break;
							}
							}
							if (player.m_zhiYingTipShow.ContainsKey(task.Item1.taskId) && curTaskState == TaskState.Doing)
							{
								TaskZhiYing taskZhiYingById = Singleton<GDataManager>.Instance.GetTaskZhiYingById(task.Item1.taskId);
								if (taskZhiYingById != null)
								{
									component4.text = taskZhiYingById.title + "：";
									component5.text = taskZhiYingById.des;
									Debug.LogError(component5.text);
								}
								else
								{
									List<string> list2 = player.m_zhiYingTipShow[task.Item1.taskId].ToStringList_2();
									if (list2.Count >= 2)
									{
										component4.text = list2[0] + "：";
										component5.text = list2[1];
									}
								}
							}
							else
							{
								component4.text = GamePlaySingleton<TaskManager>.Instance.GetTaskName(task.Item2) + "：";
								component5.text = text;
							}
						}
					});
				}
			}
		});
	}

	private void OnDestroy()
	{
	}

	private List<(MyTaskData, GProject.Data.TaskData)> GetShowTaskList()
	{
		List<(MyTaskData, GProject.Data.TaskData)> list = new List<(MyTaskData, GProject.Data.TaskData)>();
		switch (curTaskState)
		{
		case TaskState.Doing:
		{
			List<MyTaskData> listDoTask = Singleton<GDataManager>.Instance.playerData.GetListDoTask();
			if (listDoTask == null)
			{
				break;
			}
			foreach (MyTaskData item in listDoTask)
			{
				GProject.Data.TaskData taskDataById2 = Singleton<GDataManager>.Instance.GetTaskDataById(item.taskId);
				if (taskDataById2 != null)
				{
					list.Add((item, taskDataById2));
				}
			}
			break;
		}
		case TaskState.Failed:
		{
			List<long> setTaskFail = Singleton<GDataManager>.Instance.playerData.setTaskFail;
			if (setTaskFail == null)
			{
				break;
			}
			foreach (long item2 in setTaskFail)
			{
				GProject.Data.TaskData taskDataById3 = Singleton<GDataManager>.Instance.GetTaskDataById(item2);
				if (taskDataById3 != null)
				{
					MyTaskData myTaskData = new MyTaskData();
					myTaskData.taskId = item2;
					list.Add((myTaskData, taskDataById3));
				}
			}
			break;
		}
		case TaskState.Finished:
		{
			List<MyTaskData> listDidTask = Singleton<GDataManager>.Instance.playerData.GetListDidTask();
			if (listDidTask == null)
			{
				break;
			}
			foreach (MyTaskData item3 in listDidTask)
			{
				GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(item3.taskId);
				List<long> allJingJieTaskData = Singleton<PlayerDataManager>.Instance.GetAllJingJieTaskData();
				if (taskDataById != null && !allJingJieTaskData.Contains(item3.taskId))
				{
					list.Add((item3, taskDataById));
				}
			}
			break;
		}
		}
		list.AddRange(GetMainTaskList());
		if (curTaskState != TaskState.Failed)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (Singleton<GDataManager>.Instance.playerData.IsTaskClose(list[num].Item1.taskId))
				{
					list.RemoveAt(num);
				}
			}
		}
		list.Sort(delegate((MyTaskData, GProject.Data.TaskData) a, (MyTaskData, GProject.Data.TaskData) b)
		{
			bool flag = Singleton<PlayerDataManager>.Instance.IsTaskTraced(a.Item1.taskId);
			bool flag2 = Singleton<PlayerDataManager>.Instance.IsTaskTraced(b.Item1.taskId);
			if (flag && flag2)
			{
				return 0;
			}
			if (!flag2 && !flag)
			{
				return 0;
			}
			if (flag && !flag2)
			{
				return -1;
			}
			return (flag2 && !flag) ? 1 : 0;
		});
		return list;
	}

	private List<(MyTaskData, GProject.Data.TaskData)> GetMainTaskList()
	{
		List<(MyTaskData, GProject.Data.TaskData)> list = new List<(MyTaskData, GProject.Data.TaskData)>();
		MyTaskData mainTask = Singleton<GDataManager>.Instance.playerData.mainTask;
		GProject.Data.TaskData taskData = ((mainTask != null) ? Singleton<GDataManager>.Instance.GetTaskDataById(mainTask.taskId) : null);
		switch (curTaskState)
		{
		case TaskState.Doing:
			if (mainTask != null && !mainTask.finish)
			{
				list.Add((mainTask, taskData));
			}
			break;
		case TaskState.Finished:
		{
			List<long> allJingJieTaskData = Singleton<PlayerDataManager>.Instance.GetAllJingJieTaskData();
			if (taskData != null)
			{
				List<GProject.Data.TaskData> listMainTaskData = Singleton<GDataManager>.Instance.listMainTaskData;
				for (int i = 0; i < listMainTaskData.Count && (listMainTaskData[i].id != taskData.id || mainTask.finish); i++)
				{
					MyTaskData myTaskData = new MyTaskData();
					myTaskData.finish = true;
					myTaskData.taskId = listMainTaskData[i].id;
					if (!allJingJieTaskData.Contains(myTaskData.taskId))
					{
						list.Add((myTaskData, listMainTaskData[i]));
					}
				}
				break;
			}
			List<GProject.Data.TaskData> listMainTaskData2 = Singleton<GDataManager>.Instance.listMainTaskData;
			for (int j = 0; j < listMainTaskData2.Count; j++)
			{
				MyTaskData myTaskData2 = new MyTaskData();
				myTaskData2.finish = true;
				myTaskData2.taskId = listMainTaskData2[j].id;
				if (!allJingJieTaskData.Contains(myTaskData2.taskId))
				{
					list.Add((myTaskData2, listMainTaskData2[j]));
				}
			}
			break;
		}
		}
		return list;
	}
}
