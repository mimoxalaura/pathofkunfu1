using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Cysharp.Threading.Tasks;
using GProject;
using GProject.Data;
using IEvent;
using UnityEngine;

public class WorldEvolutionControl : GamePlaySingleton<WorldEvolutionControl>
{
	public float m_highMove = 8f;

	public float m_mapRunControlDeltaTime = 2f;

	public float npcSpineDeltaTime = 0.03f;

	private List<NPCData> NpcLeaveRoleTeamTalkList = new List<NPCData>();

	protected override void Awake()
	{
		EventSystem.Bind<NPCData>(EventName.NpcDestroy, NpcDestroy);
		EventSystem.Bind(EventName.UpDateMapBoss, UpdateBossList);
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
	}

	protected override void OnDestroy()
	{
		EventSystem.UnBind<NPCData>(EventName.NpcDestroy, NpcDestroy);
		EventSystem.UnBind(EventName.UpDateMapBoss, UpdateBossList);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
	}

	private void OnEndLoadMap(int arg1, int x, int y)
	{
		StartAllRunTask();
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		StopAllRunTask();
	}

	public void StopAllRunTask()
	{
		StopCoroutine("MapRunControl");
	}

	public void StartAllRunTask()
	{
		StopCoroutine("MapRunControl");
		StartCoroutine("MapRunControl");
	}

	private IEnumerator MapRunControl()
	{
		while (true)
		{
			if (!GamePlaySingleton<WorldEvolutionManager>.Instance.IsRunWorldTime())
			{
				yield return null;
				continue;
			}
			yield return new WaitForSecondsRealtime(m_mapRunControlDeltaTime);
			EventSystem.Fire(EventName.OnUpdateTouchTips);
		}
	}

	private void LateUpdate()
	{
	}

	private void NpcDestroy(NPCData data)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.setTaskFail == null)
		{
			playerData.setTaskFail = new List<long>();
		}
		if (data != null && data.touchId != 0 && !data.isModNpc)
		{
			SetFailTaskList(playerData, data.touchId).Forget();
		}
	}

	private async UniTaskVoid SetFailTaskList(PlayerData playerData, long touchId)
	{
		await UniTask.SwitchToThreadPool();
		await GoFailTaskList(playerData, touchId);
	}

	private async UniTask GoFailTaskList(PlayerData playerData, long touchId)
	{
		List<long> tasks = Singleton<GDataManager>.Instance.GetTaskProcessByTouchId(touchId);
		await UniTask.SwitchToMainThread();
		if (playerData.m_deathNpcTouchId == null)
		{
			playerData.m_deathNpcTouchId = new List<long>();
		}
		if (!playerData.m_deathNpcTouchId.Contains(touchId))
		{
			playerData.m_deathNpcTouchId.Add(touchId);
		}
		bool flag = false;
		foreach (long item in tasks)
		{
			if (!playerData.setTaskFail.Contains(item))
			{
				GamePlaySingleton<TaskManager>.Instance.RemoveRunningTask(item);
				playerData.setTaskFail.Add(item);
				TaskDes taskDesById = Singleton<GDataManager>.Instance.GetTaskDesById(item);
				if (taskDesById != null)
				{
					UIManager.Instance.ShowGetItemAddToList(null, "任务《" + taskDesById.name + "》失败!", 0L);
				}
				EventSystem.Fire(EventName.TaskFail, item);
				flag = true;
			}
		}
		if (flag)
		{
			EventSystem.Fire(EventName.OnUpDataTouch);
			EventSystem.Fire(EventName.OnUpdateTaskTip);
		}
		await UniTask.Yield();
	}

	public string GetBangJiaTip(long taskId, int taskValue)
	{
		return "";
	}

	public void GoTestWx(TestDropdownWuXue wxType)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			return;
		}
		playerData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		switch (wxType)
		{
		case TestDropdownWuXue.双手轻刃_拔刀术:
		{
			dictionary[1] = "1100101";
			dictionary[2] = "1100103";
			dictionary[3] = "1100105";
			playerData.m_myWxSkillList[110001] = dictionary;
			List<string> value3 = new List<string> { "1100101", "1100103", "1100105" };
			playerData.m_allSkillList = new Dictionary<int, List<string>>();
			playerData.m_allSkillList[110001] = value3;
			playerData.AutoEquipTongshi("1100001");
			playerData.AutoEquipTongshi("1100002");
			playerData.m_tongYongZhaoShi = new List<string>();
			playerData.m_tongYongZhaoShi.Add("1100001");
			playerData.m_tongYongZhaoShi.Add("1100002");
			playerData.m_allQingji = new Dictionary<int, Dictionary<int, string>>();
			playerData.m_zhongjiLearned = new Dictionary<int, List<string>>();
			Dictionary<int, string> dictionary3 = new Dictionary<int, string>();
			dictionary3[0] = "9100001";
			dictionary3[1] = "9100002";
			dictionary3[2] = "9100003";
			playerData.m_allQingji[10] = dictionary3;
			List<string> value4 = new List<string> { "9100011", "9100012" };
			playerData.m_zhongjiLearned[10] = value4;
			playerData.m_myNxSkillList = new Dictionary<int, string>();
			playerData.m_myQgSkillList = new Dictionary<int, string>();
			playerData.m_myNxSkillList[201006] = "2010601";
			playerData.m_myQgSkillList[301006] = "3010601";
			playerData.m_allOnSkillList = new List<string>();
			playerData.m_allOnSkillList.Add("2010601");
			playerData.m_allOnSkillList.Add("3010601");
			playerData.m_allOnSkillList.Add("2010602");
			playerData.m_allOnSkillList.Add("2010603");
			playerData.m_allOnSkillList.Add("2010604");
			playerData.m_allOnSkillList.Add("2010605");
			playerData.m_allOnSkillList.Add("3010602");
			playerData.m_allOnSkillList.Add("3010603");
			playerData.m_allOnSkillList.Add("3010604");
			playerData.m_allOnSkillList.Add("3010605");
			break;
		}
		case TestDropdownWuXue.腿法:
		{
			dictionary[1] = "1090101";
			dictionary[2] = "1090103";
			dictionary[3] = "1090105";
			playerData.m_myWxSkillList[109001] = dictionary;
			List<string> value = new List<string> { "1090101", "1090103", "1090105" };
			playerData.m_allSkillList = new Dictionary<int, List<string>>();
			playerData.m_allSkillList[109001] = value;
			playerData.AutoEquipTongshi("1090001");
			playerData.AutoEquipTongshi("1090002");
			playerData.m_tongYongZhaoShi = new List<string>();
			playerData.m_tongYongZhaoShi.Add("1090001");
			playerData.m_tongYongZhaoShi.Add("1090002");
			playerData.m_allQingji = new Dictionary<int, Dictionary<int, string>>();
			playerData.m_zhongjiLearned = new Dictionary<int, List<string>>();
			Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
			dictionary2[0] = "9090001";
			dictionary2[1] = "9090002";
			dictionary2[2] = "9090003";
			dictionary2[3] = "9090004";
			playerData.m_allQingji[9] = dictionary2;
			List<string> value2 = new List<string> { "9090011", "9090012" };
			playerData.m_zhongjiLearned[9] = value2;
			break;
		}
		}
		if (playerData.m_touch == null || playerData.m_touch.Count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (int key in playerData.m_touch.Keys)
		{
			num++;
			if (num == 50)
			{
				if (playerData.m_touch[key].roleAttribute == null)
				{
					playerData.m_touch[key].roleAttribute = new RoleAttributeData();
				}
				playerData.m_touch[key].battleAI = 0;
				playerData.m_touch[key].atkDesire = 0;
				playerData.m_touch[key].roleAttribute.attributeJg = 10000;
				playerData.m_touch[key].m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
				Dictionary<int, string> dictionary4 = new Dictionary<int, string>();
				dictionary4[1] = "1020301";
				dictionary4[2] = "1020303";
				dictionary4[3] = "1020305";
				playerData.m_touch[key].m_myWxSkillList[102002] = dictionary4;
				playerData.m_touch[key].m_tongyongR = "1020001";
				playerData.m_touch[key].m_tongyongF = "1020002";
				Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(playerData.m_touch[key], jqNpc: true, delegate
				{
				});
				break;
			}
		}
	}

	private void UpdateBossList()
	{
		if (GameManager.Instance.GetLoadingMapId() != -1)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null || MapManager.Instance == null || MapManager.Instance.curretMapView == null)
		{
			return;
		}
		if (playerData.mapBossList == null)
		{
			playerData.mapBossList = new Dictionary<int, MapBossData>();
		}
		foreach (KeyValuePair<int, MapBossData> mapBoss in playerData.mapBossList)
		{
			if (mapBoss.Value.mapId != MapManager.Instance.GetCurrMapId())
			{
				continue;
			}
			NpcEntity npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(mapBoss.Value.id, "yw_");
			if (mapBoss.Value.isLive != 1)
			{
				if (npcEntity != null)
				{
					Singleton<NpcManager>.Instance.DeleteNpcEntity(npcEntity);
				}
			}
			else if (npcEntity == null)
			{
				MakeNpcData makeNpcData = new MakeNpcData();
				makeNpcData.MyData.name = mapBoss.Value.name;
				makeNpcData.MyData.avatarName = mapBoss.Value.avatarName;
				makeNpcData.targetTran = MapManager.Instance.tran_npcRoot;
				makeNpcData.WeaponType = WeaponType.拳;
				makeNpcData.point = new Point(mapBoss.Value.posX, mapBoss.Value.posY);
				makeNpcData.myDirection = MyDirection.Down;
				int id = mapBoss.Value.id;
				makeNpcData.mapId = mapBoss.Value.mapId;
				makeNpcData.npcId_createType = "yw_" + id;
				makeNpcData.touchId = id;
				makeNpcData.jqNpc = true;
				makeNpcData.roleType = mapBoss.Value.species;
				makeNpcData.imageShow = mapBoss.Value.icon;
				Singleton<NpcManager>.Instance.MakeNpcEntity(makeNpcData);
			}
		}
	}

	public void SetSkillZosYi(string id, NPCData npcData)
	{
	}

	public void AddNpcLeaveRoleTeamTalk(NPCData npcData)
	{
		NpcLeaveRoleTeamTalkList.Add(npcData);
		if (NpcLeaveRoleTeamTalkList.Count == 1)
		{
			StartCoroutine(WaitShowNpcLeaveRoleTeamTalk());
		}
	}

	private IEnumerator WaitShowNpcLeaveRoleTeamTalk()
	{
		while (GameManager.Instance.IsOnTalk || UIManager.Instance.HaveOpenOtherUI())
		{
			yield return 30;
		}
		ShowNextNpcLeaveRoleTeamTalk();
	}

	private void ShowNextNpcLeaveRoleTeamTalk()
	{
		if (NpcLeaveRoleTeamTalkList.Count != 0)
		{
			NPCData nPCData = NpcLeaveRoleTeamTalkList[0];
			NpcLeaveRoleTeamTalkList.RemoveAt(0);
			nPCData.ShowLeaveTeamTalk();
			if (NpcLeaveRoleTeamTalkList.Count != 0)
			{
				StartCoroutine(WaitShowNpcLeaveRoleTeamTalk());
			}
		}
	}
}
