using System.Collections.Generic;
using GProject;
using GProject.Data;
using UnityEngine;
using UnityEngine.UI;

public class UITaskZhiYing : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("YesMap")]
	private GameObject yesMap;

	[SerializeField]
	[BindField("YesMap/obj/jian")]
	private GameObject jian;

	[SerializeField]
	[BindField("NoMap")]
	private GameObject noMap;

	[SerializeField]
	[BindField("YesMap/tip")]
	private Text yesMapTip;

	[SerializeField]
	[BindField("mapName")]
	private Text mapName;

	[SerializeField]
	[BindField("mapPos")]
	private Text mapPos;

	private long myTaskId;

	private PlayerData player;

	private void Awake()
	{
		player = Singleton<GDataManager>.Instance.playerData;
	}

	public void SetUIData(long taskId)
	{
		if (taskId == 0L || myTaskId != taskId)
		{
			yesMap.SetActive(value: false);
			noMap.SetActive(value: true);
			myTaskId = taskId;
		}
	}

	private void Update()
	{
		List<long> allJingJieTaskData = Singleton<PlayerDataManager>.Instance.GetAllJingJieTaskData();
		player = Singleton<GDataManager>.Instance.playerData;
		if (myTaskId == 0L || !MapManager.Instance || (!player.m_traceTaskMapId.ContainsKey(myTaskId) && !allJingJieTaskData.Contains(myTaskId)))
		{
			return;
		}
		if (player.listTaskOpenOnTime != null && player.listTaskOpenOnTime.Count > 0)
		{
			for (int num = player.listTaskOpenOnTime.Count - 1; num > -1; num--)
			{
				(long, long) tuple = player.listTaskOpenOnTime[num];
				if (player.taskTimeShowDic.ContainsKey(tuple.Item1) && player.taskTimeShowDic[tuple.Item1] == myTaskId)
				{
					GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(myTaskId);
					if (taskDataById == null)
					{
						break;
					}
					Text component = base.transform.parent.FindChildByName("txt_WudaoTitle").GetComponent<Text>();
					long num2 = tuple.Item2 - player.gameTime;
					if (component != null && num2 > 0)
					{
						string spendTimeString_ = WorldTime.GetSpendTimeString_2(num2 + 120);
						if (spendTimeString_ != string.Empty)
						{
							component.text = GamePlaySingleton<TaskManager>.Instance.GetTaskName(taskDataById) + "：<color=red>等待" + spendTimeString_ + "后触发</color>";
						}
						else
						{
							component.text = GamePlaySingleton<TaskManager>.Instance.GetTaskName(taskDataById) ?? "";
						}
					}
					else
					{
						component.text = GamePlaySingleton<TaskManager>.Instance.GetTaskName(taskDataById) ?? "";
					}
					break;
				}
			}
		}
		else if (!allJingJieTaskData.Contains(myTaskId))
		{
			Text component2 = base.transform.parent.FindChildByName("txt_WudaoTitle").GetComponent<Text>();
			GProject.Data.TaskData taskDataById2 = Singleton<GDataManager>.Instance.GetTaskDataById(myTaskId);
			if (taskDataById2 != null)
			{
				component2.text = GamePlaySingleton<TaskManager>.Instance.GetTaskName(taskDataById2) ?? "";
			}
		}
		bool flag = false;
		int item = Singleton<PlayerDataManager>.Instance.GetTaskProcessMapId(myTaskId).Item1;
		flag = ((item != 0) ? (item == MapManager.Instance.GetCurrMapId()) : (player.m_traceTaskMapId[myTaskId] == MapManager.Instance.GetCurrMapId()));
		bool flag2 = player.zhiYingTaskNoShow.Contains(myTaskId);
		yesMap.SetActive(flag && !flag2);
		noMap.SetActive(!flag || flag2);
		if (flag)
		{
			if (player.m_traceTaskMapId.ContainsKey(myTaskId))
			{
				mapName.text = Singleton<GDataManager>.Instance.GetMapConfigById(player.m_traceTaskMapId[myTaskId])?.地图名称;
			}
		}
		else
		{
			mapName.text = string.Empty;
			List<MyTaskData> listDoTask = player.GetListDoTask();
			long num3 = myTaskId * 1000;
			foreach (MyTaskData item2 in listDoTask)
			{
				if (item2.taskId == myTaskId)
				{
					num3 = item2.taskId * 1000;
					num3 += item2.taskValue;
					break;
				}
			}
			if (num3 > 0)
			{
				TaskProcess taskProcessById = Singleton<GDataManager>.Instance.GetTaskProcessById(num3);
				if (taskProcessById != null)
				{
					List<TaskProcessTouch> listTouchsMain = taskProcessById.GetListTouchsMain();
					for (int i = 0; i < listTouchsMain.Count; i++)
					{
						if (i != 0)
						{
							continue;
						}
						int result = 0;
						List<string> list = listTouchsMain[i].triggerValue.ToStringList();
						if (list.Count >= 2)
						{
							int.TryParse(list[1], out result);
							if (listTouchsMain[i].triggerType == 0)
							{
								if (player.dicSaveTouchObjPos.ContainsKey(result))
								{
									result = player.dicSaveTouchObjPos[result].mapId;
								}
								else
								{
									TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(result);
									if (touchDataById != null)
									{
										List<TouchShowCondition> listTouchShowCondition = touchDataById.GetListTouchShowCondition();
										if (listTouchShowCondition.Count > 0)
										{
											result = listTouchShowCondition[0].mapId;
										}
									}
								}
							}
							else if (listTouchsMain[i].triggerType == 6)
							{
								GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(result);
								if (gItemDataById != null)
								{
									result = gItemDataById.UsderMapId;
								}
							}
						}
						if (result > 0)
						{
							MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(result);
							if (mapConfigById != null)
							{
								mapName.text = mapConfigById.地图名称;
							}
						}
					}
				}
			}
		}
		if (!flag)
		{
			return;
		}
		Vector2 vector = new Vector2(player.posX, player.posY);
		if (player.m_traceTaskMapPos.ContainsKey(myTaskId))
		{
			Vector2 vector2 = new Vector2(player.m_traceTaskMapPos[myTaskId].X, player.m_traceTaskMapPos[myTaskId].Y);
			if (vector2.x >= 990f)
			{
				yesMap.SetActive(value: false);
				noMap.SetActive(value: true);
				return;
			}
			mapPos.text = Vector2.Distance(vector, vector2).ToString("N1");
			Vector2 normalized = (vector2 - vector).normalized;
			float num4 = Vector2.Angle(normalized, Vector2.up);
			int num5 = ((!(normalized.x < 0f)) ? 1 : (-1));
			jian.transform.localEulerAngles = new Vector3(0f, 0f, num4 * (float)num5);
		}
	}
}
