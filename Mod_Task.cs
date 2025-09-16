using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using IEvent;
using UnityEngine;
using XNode;

public class Mod_Task : Mod
{
	public const string TaskGraphFileName = "TaskGraph";

	public const string TaskGraphSuffixName = ".graph";

	public const int ModNpcTouchIdStart = 2000000000;

	public static Mod_Task CurrActiveMainTaskMod;

	private int NeedLoadCount;

	public List<ModTaskUnitInfo> TaskUnitInfos { get; set; } = new List<ModTaskUnitInfo>();

	public List<NPCData> NPCDataList { get; set; } = new List<NPCData>();

	public Mod_Task(ModHandle handle)
		: base(handle)
	{
	}

	public override void Init()
	{
	}

	public int GetNewTaskUnitId()
	{
		int id;
		for (id = 0; id < 9999 && TaskUnitInfos.Find((ModTaskUnitInfo d) => d.id == id) != null; id++)
		{
		}
		return id;
	}

	public override bool IsLoadFinish()
	{
		return NeedLoadCount <= 0;
	}

	public override void Load()
	{
		NeedLoadCount = 0;
		if (TaskUnitInfos.Count == 0)
		{
			return;
		}
		string text = base.Handle.Path_dir + "/TaskGraph/";
		if (!FileUtil.IsExistsDirectory(text))
		{
			FileUtil.CreateDirectory(text);
		}
		foreach (ModTaskUnitInfo taskUnitInfo in TaskUnitInfos)
		{
			if (IsOnProjEdit() || taskUnitInfo.isActive)
			{
				string path = string.Format("{0}/{1}_{2}{3}", text, "TaskGraph", taskUnitInfo.id, ".graph");
				if (FileUtil.IsExistsFile(path))
				{
					bool succ;
					SGraph sGraph = Singleton<PersistentManager>.Instance.GetObject<SGraph>(path, Encoding.UTF8, out succ, !IsOnProjEdit(), !IsOnProjEdit());
					taskUnitInfo.taskGraph = sGraph;
				}
			}
		}
		if (base.guid != null)
		{
			CurrActiveMainTaskMod = this;
		}
	}

	public override void Save()
	{
		if (TaskUnitInfos.Count == 0)
		{
			return;
		}
		string text = base.Handle.Path_dir + "/TaskGraph/";
		if (!FileUtil.IsExistsDirectory(text))
		{
			FileUtil.CreateDirectory(text);
		}
		foreach (ModTaskUnitInfo taskUnitInfo in TaskUnitInfos)
		{
			TaskGraph taskGraph = taskUnitInfo.taskGraph;
			string path = string.Format("{0}/{1}_{2}{3}", text, "TaskGraph", taskUnitInfo.id, ".graph");
			SGraph obj = taskGraph;
			Singleton<PersistentManager>.Instance.SetObject(path, obj, compress: false, verify: false);
		}
	}

	public override void Dispose()
	{
		CurrActiveMainTaskMod = null;
		foreach (ModTaskUnitInfo taskUnitInfo in TaskUnitInfos)
		{
			TaskGraph taskGraph = taskUnitInfo.taskGraph;
			if (taskGraph == null)
			{
				continue;
			}
			foreach (Node node in taskGraph.nodes)
			{
				node.OnDispose();
			}
		}
	}

	public ModTaskUnitInfo CreateTaskUnitInfo()
	{
		ModTaskUnitInfo modTaskUnitInfo = new ModTaskUnitInfo();
		modTaskUnitInfo.guid = Guid.NewGuid().ToString("N");
		modTaskUnitInfo.id = GetNewTaskUnitId();
		modTaskUnitInfo.name = $"任务{TaskUnitInfos.Count}";
		modTaskUnitInfo.isActive = true;
		TaskUnitInfos.Add(modTaskUnitInfo);
		return modTaskUnitInfo;
	}

	public void DelTaskUnitInfo(ModTaskUnitInfo info)
	{
		TaskUnitInfos.Remove(info);
	}

	public NPCData CreateNpc()
	{
		Singleton<GDataManager>.Instance.LoadListNameData();
		int num = UnityEngine.Random.Range(1, 3);
		(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(num == 1);
		NpcTempData npcData = new NpcTempData
		{
			id = 0,
			name = aRangeName.Item1 + aRangeName.Item2,
			sex = num,
			attribute = 1,
			map = 12000,
			point = new Point(8, 8)
		};
		NPCData temporarilyNpcData = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcData);
		temporarilyNpcData._guid = Guid.NewGuid().ToString("N");
		temporarilyNpcData.isModNpc = true;
		temporarilyNpcData.nameM = aRangeName.Item2;
		temporarilyNpcData.nameX = aRangeName.Item1;
		temporarilyNpcData.avatarName = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(num);
		temporarilyNpcData.dialogTsID = 104;
		NPCDataList.Add(temporarilyNpcData);
		EventSystem.Fire(EventName.ModEditor_OnCreateNpc, temporarilyNpcData);
		return temporarilyNpcData;
	}

	public void DelNpc(NPCData npcData)
	{
		NPCDataList.Remove(npcData);
		EventSystem.Fire(EventName.ModEditor_OnDelNpc, npcData);
	}
}
