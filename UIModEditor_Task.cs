using System;
using System.Collections.Generic;
using System.Linq;
using IEvent;
using UnityEngine;
using UnityEngine.UI;
using XNode;

public class UIModEditor_Task : ViewMonoBehaviour
{
	public static UIModEditor_Task Instance;

	private static Mod_Task modInfo;

	public static ModTaskUnitInfo currEditorTaskUnitInfo;

	public Button btn_close;

	public Text txt_tip;

	public Text txt_currTaskName;

	public RuntimeTaskGraph runtimeGraph;

	public Transform taskListRoot;

	public Button btn_createTask;

	public Transform npcListRoot;

	public Button btn_createNpc;

	private Transform tran_graphScale;

	private RectTransform recttran_graphScale;

	private Vector3 mouseLocalPoint = Vector3.zero;

	private float targetScale;

	public static UIModEditor_Task OpenView(Mod_Task _modInfo)
	{
		modInfo = _modInfo;
		Instance = UIManager.Instance.OpenUI<UIModEditor_Task>().GetComponent<UIModEditor_Task>();
		return Instance;
	}

	public static UIModEditor_Task OpenView()
	{
		return OpenView(modInfo);
	}

	public static void CloseView(bool destory = true)
	{
		UIManager.Instance.CloseUI<UIModEditor_Task>(destory);
		if (destory)
		{
			Instance = null;
		}
	}

	public static Mod_Task GetCurrEditorTaskModInfo()
	{
		return modInfo;
	}

	public static List<string> GetCurrNpcNames(bool incluedPlayer = false)
	{
		List<string> list = new List<string>();
		if (incluedPlayer)
		{
			list.Add("玩家");
		}
		list.Add("无");
		foreach (NPCData nPCData in modInfo.NPCDataList)
		{
			list.Add(nPCData.GetOriginName());
		}
		return list;
	}

	public static List<TaskStartNode> GetCurrTaskStartNodes()
	{
		return (from n in currEditorTaskUnitInfo.taskGraph.nodes
			where n is TaskStartNode
			select n as TaskStartNode).ToList();
	}

	private void Awake()
	{
		currEditorTaskUnitInfo = null;
	}

	private void Start()
	{
		targetScale = 1f;
		btn_close.onClick.AddListener(OnClickClose);
		btn_createTask.onClick.AddListener(OnClickCreateTask);
		btn_createNpc.onClick.AddListener(OnClickCreateNpc);
		tran_graphScale = runtimeGraph.transform.Find("Scroll View/Viewport/Content/NodeRoot");
		recttran_graphScale = tran_graphScale.GetComponent<RectTransform>();
	}

	private void Update()
	{
		if (runtimeGraph.isActiveAndEnabled)
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			OnGraphWinScroll(axis);
			UpdateGrapWinScale();
		}
	}

	private void OnEnable()
	{
		UpdateTaskListShow(isInit: true);
		UpdateRuntimeGraph();
		UpdateNpcListShow();
		EventSystem.Bind<ModTaskUnitInfo>(EventName.ModEditor_ChangeTaskUnitSelect, OnChangeSelect);
		EventSystem.Bind<NPCData>(EventName.ModEditor_OnEditorNpcBase, OnEditorNpcBase);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<ModTaskUnitInfo>(EventName.ModEditor_ChangeTaskUnitSelect, OnChangeSelect);
		EventSystem.UnBind<NPCData>(EventName.ModEditor_OnEditorNpcBase, OnEditorNpcBase);
	}

	private void OnGraphWinScroll(float delta)
	{
		if (delta != 0f)
		{
			delta = Mathf.Sign(delta);
			if (delta < 0f)
			{
				targetScale *= 0.85f;
			}
			if (delta > 0f)
			{
				targetScale *= 1.15f;
			}
			targetScale = Mathf.Clamp(targetScale, RuntimeTaskGraph.graphScaleLimit.x, RuntimeTaskGraph.graphScaleLimit.y);
			mouseLocalPoint = recttran_graphScale.InverseTransformPoint(Input.mousePosition);
		}
	}

	private void UpdateGrapWinScale()
	{
		float x = tran_graphScale.localScale.x;
		if (!Mathf.Approximately(x, targetScale))
		{
			float num = Mathf.Lerp(x, targetScale, 0.5f);
			tran_graphScale.localScale = Vector3.one * num;
			Vector3 vector = mouseLocalPoint * (x - num);
			runtimeGraph.scrollRect.content.localPosition += vector;
		}
	}

	private void UpdateRuntimeGraph()
	{
		txt_currTaskName.text = ((currEditorTaskUnitInfo == null) ? string.Empty : currEditorTaskUnitInfo.name);
		runtimeGraph.gameObject.SetActive(currEditorTaskUnitInfo != null);
		if (currEditorTaskUnitInfo != null)
		{
			if (currEditorTaskUnitInfo.taskGraph == null)
			{
				currEditorTaskUnitInfo.taskGraph = NewGraph();
			}
			runtimeGraph.graph = currEditorTaskUnitInfo.taskGraph;
			runtimeGraph.Refresh();
		}
	}

	private void OnChangeSelect(ModTaskUnitInfo info)
	{
		bool num = currEditorTaskUnitInfo != info;
		currEditorTaskUnitInfo = info;
		if (num)
		{
			UpdateRuntimeGraph();
		}
	}

	private void OnClickClose()
	{
		CloseView();
	}

	private TaskGraph NewGraph()
	{
		TaskGraph taskGraph = runtimeGraph.graph_empty.Copy() as TaskGraph;
		foreach (Node node in taskGraph.nodes)
		{
			node.guid = Guid.NewGuid().ToString("N");
		}
		return taskGraph;
	}

	private void OnClickCreateTask()
	{
		ModTaskUnitInfo modTaskUnitInfo = modInfo.CreateTaskUnitInfo();
		modTaskUnitInfo.taskGraph = NewGraph();
		UpdateTaskListShow();
		EventSystem.Fire(EventName.ModEditor_ChangeTaskUnitSelect, modTaskUnitInfo);
	}

	public void OnDelTaskUnit(ModTaskUnitInfo taskUnitInfo)
	{
		UpdateTaskListShow();
		if (currEditorTaskUnitInfo == taskUnitInfo)
		{
			EventSystem.Fire<ModTaskUnitInfo>(EventName.ModEditor_ChangeTaskUnitSelect, null);
		}
	}

	private void UpdateTaskListShow(bool isInit = false)
	{
		int count = modInfo.TaskUnitInfos.Count;
		taskListRoot.SimplePool(count, delegate(Transform tran, int index)
		{
			UIModEditor_TaskUnitItem uIModEditor_TaskUnitItem = tran.GetComponent<UIModEditor_TaskUnitItem>().SetInfo(modInfo, modInfo.TaskUnitInfos[index], index);
			if (isInit && index == count - 1)
			{
				uIModEditor_TaskUnitItem.SetSelectState(state: true);
			}
		});
		if (isInit && count > 0)
		{
			OnChangeSelect(modInfo.TaskUnitInfos[count - 1]);
		}
	}

	private void OnClickCreateNpc()
	{
		UIModEditor_Npc.OpenView(modInfo.CreateNpc());
		UpdateNpcListShow();
	}

	public void DelNpc(NPCData npc)
	{
		modInfo.DelNpc(npc);
		UIModEditor_Npc.CloseView();
		UpdateNpcListShow();
	}

	private void OnEditorNpcBase(NPCData npc)
	{
		UpdateNpcListShow();
	}

	private void UpdateNpcListShow()
	{
		int count = modInfo.NPCDataList.Count;
		npcListRoot.SimplePool(count, delegate(Transform tran, int index)
		{
			NPCData npc = modInfo.NPCDataList[index];
			tran.Find("name").GetComponent<Text>().text = npc.GetOriginName();
			ButtonExtension.Get(tran).RemoveAllClick();
			ButtonExtension.Get(tran).AddClick(delegate
			{
				UIModEditor_Npc.OpenView(npc);
			});
		});
	}
}
