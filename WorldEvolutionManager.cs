using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using GProject;
using GProject.Data;
using IEvent;
using Manager;
using Unity.Mathematics;
using UnityEngine;
using WorldEvolution.Brothel;
using WorldEvolution.Characteristics;

public class WorldEvolutionManager : GamePlaySingleton<WorldEvolutionManager>
{
	[Header("世界广播消息显示数量上限")]
	public int worldMsgLimit = 100;

	[Header("世界时间一秒等于真实时间多少秒")]
	public float m_worldEvolutionDeltaTime = 1f;

	public int NpcWalkFrame_Walk = 68;

	public int NpcWalkFrame_Run = 20;

	public int PlayerWalkFrame_Walk = 50;

	public int PlayerWalkFrame_Run = 20;

	public int WalkAnimStandardFrame_Walk = 50;

	public int WalkAnimStandardFrame_Run = 20;

	private int m_worldEvolutionSteps;

	private Dictionary<int, NPCData> m_allNpcData = new Dictionary<int, NPCData>();

	private Dictionary<int, NPCData> m_allNpcFedData = new Dictionary<int, NPCData>();

	private Dictionary<int, AllSectData> m_allSectData = new Dictionary<int, AllSectData>();

	private Dictionary<int, List<int>> m_allMaleNameList = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> m_allFeMaleNameList = new Dictionary<int, List<int>>();

	private Dictionary<int, WuxueData> dicWuxueData = new Dictionary<int, WuxueData>();

	private Dictionary<string, WuxueItemData> dicWuxueItemData = new Dictionary<string, WuxueItemData>();

	private Dictionary<int, AttributeData> dicAttributeData = new Dictionary<int, AttributeData>();

	private List<int> xueNpcId = new List<int>();

	private bool isGoGame;

	private bool isStartWorldTime;

	private const int m_firstNpcAncestor = 1000000;

	private int m_gameDayStyle;

	private bool m_jqNpcState = true;

	private int m_makeRoleFirst = 1;

	private float firstRoleNumXue;

	private int firstRoleNumXueMin;

	private int firstRoleNumXueMax;

	private float firstRoleNumXueSexMale;

	private float firstRoleSpouseNum;

	private HashSet<int> extraEvolutMotionNpcNeedRemove = new HashSet<int>();

	private bool isCheckWorldRevise;

	private List<int> maleNpcList = new List<int>();

	private List<int> feMaleNpcList = new List<int>();

	private List<int> npcId = new List<int>();

	private Dictionary<int, NPCData> genNpcDic = new Dictionary<int, NPCData>();

	private int maxTempGenNpcId;

	private int maxTempParentNpcId;

	public int GameDay
	{
		get
		{
			return m_gameDayStyle;
		}
		set
		{
			m_gameDayStyle = value;
		}
	}

	public bool GamejqNpcState
	{
		get
		{
			return m_jqNpcState;
		}
		set
		{
			m_jqNpcState = value;
		}
	}

	public int MakeRoleFirst
	{
		get
		{
			return m_makeRoleFirst;
		}
		set
		{
			m_makeRoleFirst = value;
		}
	}

	public string GetSectName(int id)
	{
		PartyData sectData = GetSectData(id);
		if ((SteamHelper.GetCurrentGameLanguage()?.ToLower() ?? "schinese") != "schinese")
		{
			if (sectData == null)
			{
				return "None";
			}
		}
		else if (sectData == null)
		{
			return Singleton<LanguageManager>.Instance.GetTextByKey("RansomJiaoQingTip_default2");
		}
		return sectData.name;
	}

	public PartyData GetSectData(int id)
	{
		return Singleton<GDataManager>.Instance.GetPartyDataById(id);
	}

	private void FixedUpdate()
	{
		if (!isGoGame || !IsRunWorldTime())
		{
			return;
		}
		foreach (NPCData item in m_allNpcData?.Values)
		{
			item.isEvolutMotion = true;
			item.Evolut();
		}
		if (Singleton<GDataManager>.Instance.playerData == null)
		{
			return;
		}
		if (extraEvolutMotionNpcNeedRemove.Count > 0)
		{
			foreach (int item2 in extraEvolutMotionNpcNeedRemove)
			{
				Singleton<GDataManager>.Instance.playerData.extraEvolutMotionNpc.Remove(item2);
			}
			extraEvolutMotionNpcNeedRemove.Clear();
		}
		foreach (int item3 in Singleton<GDataManager>.Instance.playerData.extraEvolutMotionNpc)
		{
			FunTool.GetNpcData(item3)?.Evolut();
		}
	}

	public void SetNpcEvoloutMotion(NPCData npc, bool state)
	{
		if (Singleton<GDataManager>.Instance.playerData != null && !m_allNpcData.ContainsKey(npc.jiaoQingId))
		{
			if (state)
			{
				npc.isEvolutMotion = true;
				Singleton<GDataManager>.Instance.playerData.extraEvolutMotionNpc.Add(npc.jiaoQingId);
			}
			else if (Singleton<GDataManager>.Instance.playerData.extraEvolutMotionNpc.Contains(npc.jiaoQingId))
			{
				extraEvolutMotionNpcNeedRemove.Add(npc.jiaoQingId);
				npc.isEvolutMotion = false;
			}
		}
	}

	private IEnumerator CheckEnterGame()
	{
		while (Singleton<GDataManager>.Instance.playerData == null)
		{
			yield return null;
		}
		InitData();
		CheckWorldRevise();
		yield return null;
	}

	private void CheckWorldRevise()
	{
		if (!isCheckWorldRevise)
		{
			InitTerrain();
			CheckAllCityNpcPopulation();
			AssignHouse();
			StartCoroutine("InitGoOnPatrolData");
			isCheckWorldRevise = true;
		}
	}

	public void CheckAllCityNpcPopulation()
	{
		foreach (int key in Singleton<GDataManager>.Instance.m_spawnDataDic.Keys)
		{
			CheckCityNpcPopulation(key);
		}
	}

	public int CheckCityNpcPopulation(int cityId)
	{
		int cityGenNpcNum = GetCityGenNpcNum(cityId);
		if (cityGenNpcNum <= 0)
		{
			return 0;
		}
		int nPCNumOnHometownMap = FunTool.GetNPCNumOnHometownMap(cityId);
		if (MapManager.GetParentMapId(cityId) == 12000 && (Singleton<GDataManager>.Instance.playerData.GetFinisthTask(51000004L) != null || Singleton<GDataManager>.Instance.playerData.GetFinisthTask(120001002L) != null))
		{
			return 0;
		}
		if (nPCNumOnHometownMap > cityGenNpcNum / 2)
		{
			return 0;
		}
		int a = cityGenNpcNum / 2 + UnityEngine.Random.Range(-2, 3);
		a = Mathf.Max(a, 2);
		List<NPCData> list = GenCityNpc(cityId, isWolrdGen: false, a);
		if (cityId == MapManager.Instance.GetCurrMapId())
		{
			foreach (NPCData item in list)
			{
				item.SetPoint(item.point, item.birthplace, warpEntity: true);
			}
		}
		return a;
	}

	private void OnEnable()
	{
		StopCoroutine("StartWorldTime");
		StartCoroutine("StartWorldTime");
		EventSystem.Bind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.Bind<bool>(EventName.OnEnterGame, OnEnterGame);
	}

	private void OnDisable()
	{
		StopCoroutine("StartWorldTime");
		EventSystem.UnBind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.UnBind<bool>(EventName.OnEnterGame, OnEnterGame);
	}

	private void OnEnterGame(bool isFirst)
	{
	}

	private void OnBeginLoadMap(int arg1, int x, int y)
	{
		if (isGoGame)
		{
			OpenWorldTime(isStart: false);
		}
	}

	private void OnEndLoadMap(int arg1, int x, int y)
	{
		if (isGoGame)
		{
			OpenWorldTime(isStart: true);
		}
		StartCoroutine("CheckEnterGame");
	}

	private void OnReSetGame()
	{
		isGoGame = false;
	}

	private void OnReLogin()
	{
		InitData();
	}

	private void InitData()
	{
		if (isGoGame)
		{
			return;
		}
		isGoGame = true;
		dicAttributeData = Singleton<GDataManager>.Instance.m_attributeDataDic;
		firstRoleNumXue = Singleton<GDataManager>.Instance.m_worldParameterDataDic[3].c1;
		firstRoleNumXueMin = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[3].c2;
		firstRoleNumXueMax = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[3].c3;
		firstRoleNumXueSexMale = Singleton<GDataManager>.Instance.m_worldParameterDataDic[2].c1;
		firstRoleSpouseNum = Singleton<GDataManager>.Instance.m_worldParameterDataDic[4].c1;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_nPCDataDic != null)
		{
			m_allNpcData = playerData.m_nPCDataDic;
		}
		if (playerData.m_allSectDataDic != null)
		{
			m_allSectData = playerData.m_allSectDataDic;
		}
		if (playerData.m_nPCFedDataDic != null)
		{
			m_allNpcFedData = playerData.m_nPCFedDataDic;
		}
		if (playerData.m_allMaleNameList != null)
		{
			m_allMaleNameList = playerData.m_allMaleNameList;
		}
		if (playerData.m_allFeMaleNameList != null)
		{
			m_allFeMaleNameList = playerData.m_allFeMaleNameList;
		}
		dicWuxueData.Clear();
		dicWuxueItemData.Clear();
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		foreach (int key in dicBattleWuxueToSkillData.Keys)
		{
			if (!string.IsNullOrEmpty(dicBattleWuxueToSkillData[key].Skill))
			{
				WuxueData wuxueData = new WuxueData();
				wuxueData.id = key;
				wuxueData.childIds = dicBattleWuxueToSkillData[key].Skill;
				wuxueData.tip = dicBattleWuxueToSkillData[key].tipType;
				wuxueData.tip1 = dicBattleWuxueToSkillData[key].tipSect;
				wuxueData.NomalSkill = dicBattleWuxueToSkillData[key].NomalSkill;
				wuxueData.weapon = dicBattleWuxueToSkillData[key].weapon;
				wuxueData.name = dicBattleWuxueToSkillData[key].name;
				dicWuxueData[key] = wuxueData;
			}
		}
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		foreach (string key2 in dicBattleSkillData.Keys)
		{
			WuxueItemData wuxueItemData = new WuxueItemData();
			wuxueItemData.ID = key2;
			wuxueItemData.attribute = dicBattleSkillData[key2].attribute;
			if (dicBattleSkillData[key2].ActiveType == BattleSkillActiveType.主动)
			{
				wuxueItemData.ActiveType = "主动";
			}
			else
			{
				wuxueItemData.ActiveType = "被动";
			}
			dicWuxueItemData[key2] = wuxueItemData;
		}
	}

	public void OpenWorldTime(bool isStart)
	{
		isStartWorldTime = isStart;
		EventSystem.Fire(EventName.GameTimeShow, isStart);
	}

	public bool IsRunWorldTime()
	{
		return isStartWorldTime;
	}

	private IEnumerator StartWorldTime()
	{
		while (true)
		{
			if (isGoGame && IsRunWorldTime())
			{
				Singleton<GDataManager>.Instance.playerData.gameTime++;
				try
				{
					WorldTime.Evolve();
				}
				catch (Exception ex)
				{
					Debug.LogError("<color=#EDAC5C>世界时间驱动异常</color>. stackTrace:\n" + ex.StackTrace + "; \nmsg:" + ex.Message + " ");
				}
				Singleton<PlayerDataManager>.Instance.CheckMapBuffer();
				Singleton<PlayerDataManager>.Instance.CheckPaiMaiJiShou();
			}
			yield return new WaitForSeconds(m_worldEvolutionDeltaTime);
		}
	}

	public AllSectData GetAllSectData(int id)
	{
		if (m_allSectData.ContainsKey(id))
		{
			return m_allSectData[id];
		}
		return null;
	}

	[ContextMenu("进行世界生成单次", false)]
	public void GoWorldEvolution()
	{
		m_worldEvolutionSteps = 0;
		dicWuxueData.Clear();
		dicWuxueItemData.Clear();
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		foreach (int key in dicBattleWuxueToSkillData.Keys)
		{
			if (!string.IsNullOrEmpty(dicBattleWuxueToSkillData[key].Skill) && dicBattleWuxueToSkillData[key].open_would != 0)
			{
				WuxueData wuxueData = new WuxueData();
				wuxueData.id = key;
				wuxueData.childIds = dicBattleWuxueToSkillData[key].Skill;
				wuxueData.NomalSkill = dicBattleWuxueToSkillData[key].NomalSkill;
				wuxueData.tip = dicBattleWuxueToSkillData[key].tipType;
				wuxueData.tip1 = dicBattleWuxueToSkillData[key].tipSect;
				wuxueData.weapon = dicBattleWuxueToSkillData[key].weapon;
				dicWuxueData[key] = wuxueData;
			}
		}
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		foreach (string key2 in dicBattleSkillData.Keys)
		{
			WuxueItemData wuxueItemData = new WuxueItemData();
			wuxueItemData.ID = key2;
			wuxueItemData.attribute = dicBattleSkillData[key2].attribute;
			if (dicBattleSkillData[key2].ActiveType == BattleSkillActiveType.主动)
			{
				wuxueItemData.ActiveType = "主动";
			}
			else
			{
				wuxueItemData.ActiveType = "被动";
			}
			dicWuxueItemData[key2] = wuxueItemData;
		}
		StartCoroutine("WorldEvolution");
	}

	[ContextMenu("进行世界生成多次", false)]
	public void GoWorldEvolutionS()
	{
		StartCoroutine("CesWorldEvolution");
	}

	private IEnumerator CesWorldEvolution()
	{
		for (int k = 0; k < 100; k++)
		{
			GoWorldEvolution();
			yield return new WaitForSeconds(2f);
		}
	}

	public void StopWorldEvolution()
	{
		StopCoroutine("WorldEvolution");
		StopCoroutine("GetGangData");
		StopCoroutine("MakeFirstRole");
		StopCoroutine("MakeSecondRole");
		StopCoroutine("MakeSectGangData");
		StopCoroutine("MakeMasterData");
		StopCoroutine("MakeGymsData");
		StopCoroutine("InitGoOnPatrolData");
	}

	public int MaxWorldEvolutionBar()
	{
		return 5;
	}

	public int CurrectWorldEvolutionBar()
	{
		return m_worldEvolutionSteps;
	}

	public bool WorldEvolutionIsOver()
	{
		return m_worldEvolutionSteps >= 5;
	}

	private IEnumerator WorldEvolution()
	{
		Debug.LogError("BeginTimer=" + Time.time);
		xueNpcId.Clear();
		yield return StartCoroutine("GetGangData");
		m_worldEvolutionSteps++;
		yield return StartCoroutine("MakeFirstRole");
		m_worldEvolutionSteps++;
		m_allNpcFedData.Clear();
		yield return StartCoroutine("MakeSecondRole");
		m_worldEvolutionSteps++;
		yield return StartCoroutine("MakeSectGangData");
		m_worldEvolutionSteps++;
		yield return StartCoroutine("MakeMasterData");
		m_worldEvolutionSteps++;
		Debug.LogError("EndTimer=" + Time.time);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		foreach (int key in m_allNpcFedData.Keys)
		{
			m_allNpcFedData[key].battleAI = UnityEngine.Random.Range(1, 100);
		}
		PlayerData playerData2 = Singleton<GDataManager>.Instance.playerData;
		playerData2.m_nPCDataDic = new Dictionary<int, NPCData>(m_allNpcData);
		foreach (KeyValuePair<int, NPCData> allNpcFedDatum in m_allNpcFedData)
		{
			playerData2.m_nPCDataDic.Add(allNpcFedDatum.Key, allNpcFedDatum.Value);
		}
		playerData2.m_allSectDataDic = new Dictionary<int, AllSectData>(m_allSectData);
		playerData2.m_allMaleNameList = new Dictionary<int, List<int>>(m_allMaleNameList);
		playerData2.m_allFeMaleNameList = new Dictionary<int, List<int>>(m_allFeMaleNameList);
		if (playerData.m_NRoundNpcDataDic == null)
		{
			playerData.m_NRoundNpcDataDic = new Dictionary<int, NPCData>();
		}
		if (playerData.depotEuipDataDic == null)
		{
			playerData.depotEuipDataDic = new Dictionary<int, List<MyEuipData>>();
		}
		if (playerData.depotItemDataDic == null)
		{
			playerData.depotItemDataDic = new Dictionary<int, List<MyItemData>>();
		}
		InitSjNpcFromTouch();
		AssignHouse();
		InitJob();
		InitTerrain();
		m_worldEvolutionSteps++;
		GamePlaySingleton<BattleDungeonManager>.Instance.GenMapDungeonEntry();
		GamePlaySingleton<EscortAgencyManager>.Instance.GenEscortAgency();
		GamePlaySingleton<PrisonManager>.Instance.GenPrisonTouch();
		GamePlaySingleton<BrothelManager>.Instance.GeneratorBrothel();
		GamePlaySingleton<GangManager>.Instance.SafeRefreshTask();
		GamePlaySingleton<StorageBoxManager>.Instance.GenBoxTouch();
		yield return StartCoroutine("MakeGymsData");
		yield return StartCoroutine("InitGoOnPatrolData");
		m_worldEvolutionSteps++;
		playerData.isWorldGenEnd = true;
		EventSystem.Fire(EventName.OnWorldGenEnd);
	}

	private void SetNpcChuSheng(NPCData npc)
	{
		int minInclusive = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[17].c1;
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[17].c2;
		int minInclusive2 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[12].c1;
		int num2 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[12].c2;
		int minInclusive3 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[13].c1;
		int num3 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[13].c2;
		int minInclusive4 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[14].c1;
		int num4 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[14].c2;
		int minInclusive5 = 0;
		int num5 = 0;
		Dictionary<int, FriendsData> friendsDataDic = Singleton<GDataManager>.Instance.m_friendsDataDic;
		foreach (int key in friendsDataDic.Keys)
		{
			if (key == 1)
			{
				minInclusive5 = friendsDataDic[key].min;
			}
			else if (key == friendsDataDic.Count)
			{
				num5 = friendsDataDic[key].max;
			}
		}
		int count = Singleton<GDataManager>.Instance.m_likeDataDic.Count;
		npc.age = UnityEngine.Random.Range(minInclusive4, num4 + 1);
		npc.birthMonth = UnityEngine.Random.Range(1, 13);
		npc.lifeSpan = UnityEngine.Random.Range(minInclusive, num + 1);
		int getCount = UnityEngine.Random.Range(minInclusive2, num2 + 1);
		int num6 = UnityEngine.Random.Range(minInclusive3, num3 + 1);
		npc.like = new List<int>();
		npc.hate = new List<int>();
		List<int> randomNumberList = GetRandomNumberList(1, count, getCount);
		for (int i = 0; i < randomNumberList.Count; i++)
		{
			if (i < num6)
			{
				npc.like.Add(randomNumberList[i]);
			}
			else
			{
				npc.hate.Add(randomNumberList[i]);
			}
		}
		npc.friends = UnityEngine.Random.Range(minInclusive5, num5 + 1);
		npc.AddRandomAptitude();
		npc.imprison = 0;
		npc.alive = 1;
		npc.spouse = 0;
		npc.health = UnityEngine.Random.Range(80, 101);
		npc.will = UnityEngine.Random.Range(0, 101);
		npc.obey = 50;
		npc.bufferList = new List<int>();
		npc.lakesSkill = new Dictionary<int, List<string>>();
		npc.sectSkill = new Dictionary<int, List<string>>();
		npc.gangSkill = new Dictionary<int, List<string>>();
		npc.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
		npc.m_allSkillList = new Dictionary<int, List<string>>();
		npc.m_myNxSkillList = new Dictionary<int, string>();
		npc.m_myQgSkillList = new Dictionary<int, string>();
		npc.m_allOnSkillList = new List<string>();
		npc.m_allOpenSkillList = new List<string>();
		npc.m_myNxSkillList = new Dictionary<int, string>();
		npc.m_myQgSkillList = new Dictionary<int, string>();
		npc.lifes = new List<LifeDate>();
	}

	public void SetSuiJiNpcShuXing(NPCData npcdata, bool isLinShiNpc = false)
	{
		Dictionary<int, AttributeData> attributeDataDic = Singleton<GDataManager>.Instance.m_attributeDataDic;
		foreach (int key in attributeDataDic.Keys)
		{
			if (npcdata.attribute != key - 1)
			{
				continue;
			}
			npcdata.energy = attributeDataDic[key].energy;
			int num = attributeDataDic[key].attribute;
			int num2 = 5;
			int num3 = 0;
			int num4 = 0;
			for (int i = 1; i < 6; i++)
			{
				if (i == 5)
				{
					SetAttributeData(npcdata, i, num);
					SetAttributeDataStart(npcdata, i, num2);
					continue;
				}
				num3 = UnityEngine.Random.Range(0, num);
				num -= num3;
				if (num <= 0)
				{
					num = 0;
				}
				SetAttributeData(npcdata, i, num3);
				num4 = UnityEngine.Random.Range(0, num2);
				num2 -= num4;
				if (num2 <= 0)
				{
					num2 = 0;
				}
				SetAttributeDataStart(npcdata, i, num4);
			}
			npcdata.roleAttribute.attributeWl += npcdata.attributeWl_Start;
			npcdata.roleAttribute.attributeSf += npcdata.attributeSf_Start;
			npcdata.roleAttribute.attributeJg += npcdata.attributeJg_Start;
			npcdata.roleAttribute.attributeNx += npcdata.attributeNx_Start;
			npcdata.roleAttribute.attributeWx += npcdata.attributeWx_Start;
			break;
		}
	}

	public void SetNpcBattleAI(NPCData npc)
	{
		int key = 0;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData != null)
		{
			key = playerData.gameLv;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 100;
		int num4 = 80;
		int num5 = 2;
		if (Singleton<GDataManager>.Instance.dicNpcAiData.ContainsKey(key))
		{
			num = Singleton<GDataManager>.Instance.dicNpcAiData[key].MechanismMin;
			num2 = Singleton<GDataManager>.Instance.dicNpcAiData[key].MechanismMax;
			NpcAiData npcAiData = Singleton<GDataManager>.Instance.dicNpcAiData[key];
			num3 = UnityEngine.Random.Range(npcAiData.battleAIMin, npcAiData.battleAIMax);
			num4 = UnityEngine.Random.Range(npcAiData.atkDesireMin, npcAiData.atkDesireMax);
			num5 = UnityEngine.Random.Range(npcAiData.moveTimeMin, npcAiData.moveTimeMax);
		}
		else
		{
			num = Singleton<GDataManager>.Instance.dicNpcAiData[0].MechanismMin;
			num2 = Singleton<GDataManager>.Instance.dicNpcAiData[0].MechanismMax;
			NpcAiData npcAiData2 = Singleton<GDataManager>.Instance.dicNpcAiData[0];
			num3 = UnityEngine.Random.Range(npcAiData2.battleAIMin, npcAiData2.battleAIMax);
			num4 = UnityEngine.Random.Range(npcAiData2.atkDesireMin, npcAiData2.atkDesireMax);
			num5 = UnityEngine.Random.Range(npcAiData2.moveTimeMin, npcAiData2.moveTimeMax);
		}
		npc.battleAI = num3;
		npc.atkDesire = num4;
		npc.moveTime = num5;
		int[] attackConfig = FunTool.GetAttackConfig(num, num2);
		npc.gedangDesire = attackConfig[0];
		npc.shanbiDesire = attackConfig[1];
		npc.tanfanDesire = attackConfig[2];
	}

	public void SetNpcUpZb(NPCData npc)
	{
		Dictionary<int, GEquipData> allEuip = Singleton<GDataManager>.Instance.GetAllEuip();
		npc.listMyEuipData = new List<MyEuipData>();
		npc.listEquip = new Dictionary<int, MyEuipData>();
		npc.listDiaoEquip = new Dictionary<int, int>();
		int num = UnityEngine.Random.Range(5, 8);
		List<int> randomNumberList = GetRandomNumberList(0, 6, num);
		int num2 = 0;
		foreach (KeyValuePair<int, GEquipData> item in allEuip)
		{
			if (item.Value.开放世界开放 == 0 || npc.attribute != item.Value.等级限制 || item.Value.类别.Contains("腰带"))
			{
				continue;
			}
			GProject.EquipType equipType = (GProject.EquipType)Enum.Parse(typeof(GProject.EquipType), item.Value.类别);
			int num3 = (int)equipType;
			bool flag = true;
			if (item.Value.类别 == GProject.EquipType.武器.ToString())
			{
				foreach (int key in npc.m_myWxSkillList.Keys)
				{
					flag = key != 0 && dicWuxueData.ContainsKey(key) && dicWuxueData[key].weapon == item.Value.子类.ToString();
				}
				if (!flag)
				{
					continue;
				}
			}
			else if (num3 > 7 && !randomNumberList.Contains(num3))
			{
				continue;
			}
			if (equipType != GProject.EquipType.武器 && !npc.listEquip.ContainsKey(num3))
			{
				MyEuipData myEuipData = new MyEuipData();
				myEuipData.quipId = item.Value.id;
				MyEuipData euipDAttributeBaseData = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(myEuipData, npc.attribute);
				myEuipData.quality = euipDAttributeBaseData.quality;
				myEuipData.guid = MyEuipData.GetNewGuid();
				myEuipData.addAtributeZhu = euipDAttributeBaseData.addAtributeZhu;
				myEuipData.addAtributeFu = euipDAttributeBaseData.addAtributeFu;
				myEuipData.addAtributeFuShow = euipDAttributeBaseData.addAtributeFuShow;
				myEuipData.zhuShuXingType = euipDAttributeBaseData.zhuShuXingType;
				npc.listEquip[num3] = myEuipData;
				npc.listDiaoEquip[num3] = 50;
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
	}

	private void SetNpcJm(NPCData npc)
	{
		Dictionary<int, CollateralsData> collateralsDataDic = Singleton<GDataManager>.Instance.m_collateralsDataDic;
		npc.acupointDataList = new List<int>();
		npc.acupointDataShunList = new Dictionary<int, int>();
		foreach (int key in collateralsDataDic.Keys)
		{
			if (collateralsDataDic[key].open <= npc.attribute && key != 0)
			{
				string[] array = collateralsDataDic[key].acupointId.Split(";");
				for (int i = 0; i < array.Length; i++)
				{
					int num = int.Parse(array[i]);
					npc.acupointDataList.Add(num);
					npc.acupointDataShunList[num] = 0;
				}
			}
		}
	}

	private void InitTerrain()
	{
		foreach (KeyValuePair<int, BackroomData> item in Singleton<GDataManager>.Instance.dicBackRoom)
		{
			Point point = FunTool.GetPoint(item.Value.touchPoint);
			TouchData specialTouchData = Singleton<PlayerDataManager>.Instance.GetSpecialTouchData(item.Value.id, AddTouchDataType.AddTouchData_BackRoom, point, item.Value.uid.ToString());
			if (specialTouchData == null)
			{
				specialTouchData = Singleton<PlayerDataManager>.Instance.GetSpecialTouchData(item.Value.id, AddTouchDataType.AddTouchData_BackRoom, point, item.Value.mapID.ToString());
				if (specialTouchData != null)
				{
					specialTouchData.specialCs = item.Value.uid.ToString();
					continue;
				}
				LimitMapPos limitMapPos = new LimitMapPos();
				Point point2 = FunTool.GetPoint(item.Value.resistPoint);
				limitMapPos.map = item.Value.id;
				limitMapPos.x = point2.X;
				limitMapPos.y = point2.Y;
				limitMapPos.direction = 15;
				Singleton<GDataManager>.Instance.playerData.AddLimitMapPos(limitMapPos);
				Singleton<PlayerDataManager>.Instance.AddTouchData(item.Value.touchName, item.Value.touchId, AddTouchDataType.AddTouchData_BackRoom, item.Value.uid.ToString(), item.Value.id, point.X, point.Y);
				Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(item.Value.id, item.Value.close, show: true);
				Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(item.Value.id, item.Value.open, show: true);
			}
		}
		foreach (CaptureData item2 in GamePlaySingleton<CaptureManager>.Instance.GetAllCaptureOnState(CaptureState.OnCaptivity))
		{
			if (item2.captivityId == 0)
			{
				item2.captivityId = CaptureConfig.GetCaptivityIdByInPoint(item2.mapId, item2.npcData.point);
			}
		}
	}

	private void AssignHouse()
	{
		Dictionary<int, HouseData> dicHouseData = Singleton<GDataManager>.Instance.dicHouseData;
		List<int> assign = new List<int>();
		foreach (HouseData house in dicHouseData.Values)
		{
			if (house.id == 0 || (Singleton<GDataManager>.Instance.playerData.houseIdList != null && Singleton<GDataManager>.Instance.playerData.houseIdList.Contains(house.id)))
			{
				continue;
			}
			Point point = FunTool.GetPoint(house.touchPoint);
			if (Singleton<PlayerDataManager>.Instance.GetSpecialTouchData(house.mapId, AddTouchDataType.AddTouchData_House, point, house.id.ToString()) != null)
			{
				continue;
			}
			int num = ((!Singleton<GDataManager>.Instance.playerData.isSandBoxMode) ? 1 : 2);
			if (house.activateMode == 0 || house.activateMode == num)
			{
				NPCData randomItemInCollection = FunTool.GetRandomItemInCollection(m_allNpcData.Values, (NPCData d) => house.mapId == d.birthplace && d.tsNpc == 0 && d.gang == 0 && d.houseId == 0 && !assign.Contains(d.id));
				if (randomItemInCollection == null)
				{
					Debug.LogError($"开放世界房子创建异常：{house.id}, 在{MapManager.GetMapName(house.mapId)}找不到合适的npc入住该房子");
				}
				else
				{
					assign.Add(randomItemInCollection.id);
					randomItemInCollection.houseId = house.id;
					randomItemInCollection.AddItem(house.keyId, 1);
				}
				LimitMapPos limitMapPos = new LimitMapPos();
				Point point2 = FunTool.GetPoint(house.point);
				limitMapPos.map = house.mapId;
				limitMapPos.x = point2.X;
				limitMapPos.y = point2.Y;
				limitMapPos.direction = 15;
				Singleton<GDataManager>.Instance.playerData.AddLimitMapPos(limitMapPos);
				TsTouchData tsdata = new TsTouchData
				{
					touchScenePosX = house.offsetX,
					touchScenePosY = house.offsetY,
					sortingOrder = house.iconSort
				};
				Singleton<PlayerDataManager>.Instance.AddTouchData(house.name, house.touchId, AddTouchDataType.AddTouchData_House, house.id.ToString(), MapManager.GetRealMapId(house.mapId), point.X, point.Y, house.icon, tsdata);
			}
		}
	}

	private void InitJob()
	{
		Dictionary<int, WordNameData> dictionary = ExcelUtil.GetDictionary<int, WordNameData>("WorldEvolution", "name", "A2");
		foreach (KeyValuePair<int, JobData> item in Singleton<GDataManager>.Instance.m_jobDataDic)
		{
			NpcTempData npcData = new NpcTempData
			{
				id = Singleton<NpcDataManager>.Instance.GetNextNpcId(),
				name = dictionary[UnityEngine.Random.Range(1, 353)].surnam + dictionary[UnityEngine.Random.Range(1, dictionary.Count - 1)].male + item.Value.name,
				sex = 1,
				attribute = 1,
				map = item.Value.mapId,
				point = FunTool.GetPoint(item.Value.point)
			};
			NPCData temporarilyNpcData = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcData);
			temporarilyNpcData.gang = 0;
			temporarilyNpcData.dialogID = -1;
			temporarilyNpcData.JiaoQing = new Dictionary<string, List<int>>();
			temporarilyNpcData.m_jiaoQing = new JiaoQingData();
			temporarilyNpcData.dialogTsID = item.Value.dialogId;
			temporarilyNpcData.avatarName = (string.IsNullOrEmpty(item.Value.avatar) ? temporarilyNpcData.avatarName : item.Value.avatar);
			Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Add(temporarilyNpcData.id, temporarilyNpcData);
		}
	}

	private void AssignSkillItem()
	{
		foreach (KeyValuePair<int, NPCData> allNpcDatum in m_allNpcData)
		{
			AssignSkillItem(allNpcDatum.Value);
			AssignXingL(allNpcDatum.Value);
		}
	}

	private void AssignXingL(NPCData npc)
	{
		foreach (GItemData item in GetRandomItemByStyle(ItemStyle.ITem_Yn, 1))
		{
			if (item.开放世界开放 != 0)
			{
				npc.AddItem(item.id, 1);
			}
		}
		int[] array = new int[7] { 3, 4, 5, 7, 0, 1, 6 };
		foreach (int sWpType in array)
		{
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				continue;
			}
			foreach (GEquipData item2 in GetRandomZb((GProject.EquipType)sWpType))
			{
				if (item2.开放世界开放 == 1)
				{
					npc.AddEuip(item2, npc.attribute);
				}
			}
		}
		foreach (GItemData item3 in GetRandomItemByStyle(ItemStyle.Item_Yp, UnityEngine.Random.Range(1, 10)))
		{
			if (item3.开放世界开放 != 0)
			{
				npc.AddItem(item3.id, UnityEngine.Random.Range(1, 6));
			}
		}
		foreach (GItemData item4 in GetRandomItemByStyle(ItemStyle.Item_Sw, UnityEngine.Random.Range(1, 10)))
		{
			if (item4.开放世界开放 != 0)
			{
				npc.AddItem(item4.id, 1);
			}
		}
		foreach (GItemData item5 in GetRandomItemByStyle(ItemStyle.Item_Cl, UnityEngine.Random.Range(5, 20)))
		{
			if (item5.开放世界开放 != 0)
			{
				npc.AddItem(item5.id, UnityEngine.Random.Range(1, 6));
			}
		}
	}

	private void AssignXingLByConfig(NPCData npc)
	{
		if (npc == null)
		{
			return;
		}
		Singleton<GDataManager>.Instance.dicStoryNpc.TryGetValue(npc.touchId, out var value);
		if (value == null || string.IsNullOrEmpty(value.randomItems))
		{
			return;
		}
		List<List<List<int>>> list = value.randomItems.ToIntList3();
		foreach (List<List<int>> item in list)
		{
			if (item.Count != 4)
			{
				Debug.LogError($"npc randomItems 配置错误， id:{npc.touchId}：{list}");
				continue;
			}
			ItemStyle itemStyle = (ItemStyle)item[0][0];
			List<int> attributeRange = item[1];
			List<int> list2 = item[2];
			List<int> list3 = item[3];
			int num = UnityEngine.Random.Range(list2[0], list2[1] + 1);
			if (num <= 0)
			{
				continue;
			}
			if (itemStyle == ItemStyle.Item_Zb)
			{
				foreach (GEquipData item2 in GetRandomWeapon(num, CheckFunc))
				{
					npc.AddEuip(item2, npc.attribute);
				}
				continue;
			}
			foreach (GItemData item3 in GetRandomItemByStyle(itemStyle, num, CheckFunc))
			{
				int num2 = UnityEngine.Random.Range(list3[0], list3[1] + 1);
				if (num2 > 0)
				{
					npc.AddItem(item3.id, Mathf.Min(item3.最大叠加, num2));
				}
			}
			bool CheckFunc(IStealableData d)
			{
				if (d.开放世界开放 == 1 && d.等级限制 >= attributeRange[0])
				{
					return d.等级限制 <= attributeRange[1];
				}
				return false;
			}
		}
	}

	private void AssignSkillItem(NPCData npcdata)
	{
		List<int> weaponTypes = new List<int> { 1, 2, 3, 4, 5, 6, 9, 10, 11 };
		MyItemData myItemData = AssignSkillItemInternal(npcdata, weaponTypes);
		string str = string.Empty;
		int attackType = 0;
		if (myItemData != null)
		{
			Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
			str = dicBattleWuxueToSkillData[gItemDataById.使用效果.ToIntList(';')[1]].weapon;
			attackType = dicBattleWuxueToSkillData[gItemDataById.使用效果.ToIntList(';')[1]].attackType;
			List<int> weaponTypes2 = new List<int> { str.ToInt() };
			List<GItemData> randomWugong = GetRandomWugong(weaponTypes2, ESkillTypeSmall.Tongshi);
			if (randomWugong != null && randomWugong.Count > 0)
			{
				GItemData gItemData = randomWugong[0];
				npcdata.AddItem(gItemData.id, 1);
				npcdata.LearnTongshi(gItemData);
			}
			randomWugong = GetRandomWugong(weaponTypes2, ESkillTypeSmall.Qingji);
			if (randomWugong != null && randomWugong.Count > 0)
			{
				GItemData gItemData2 = randomWugong[0];
				npcdata.AddItem(gItemData2.id, 1);
				npcdata.LearnAllQingjiByWeapon(str.ToInt());
			}
			randomWugong = GetRandomWugong(weaponTypes2, ESkillTypeSmall.Zhongji);
			if (randomWugong != null && randomWugong.Count > 0)
			{
				GItemData gItemData3 = randomWugong[0];
				npcdata.AddItem(gItemData3.id, 1);
				npcdata.LearnAllZhongjiByWeapon(str.ToInt());
			}
		}
		npcdata.AutoLearnSanxue();
		List<int> weaponTypes3 = new List<int> { 7 };
		AssignSkillItemInternal(npcdata, weaponTypes3);
		List<int> weaponTypes4 = new List<int> { 8 };
		AssignSkillItemInternal(npcdata, weaponTypes4);
		List<GEquipData> randomWeapon = GetRandomWeapon((WeaponTypeSmall)str.ToInt(), npcdata.attribute);
		if (randomWeapon.Count == 0)
		{
			randomWeapon = GetRandomWeapon((WeaponTypeSmall)str.ToInt(), npcdata.attribute - 1);
		}
		foreach (GEquipData item in randomWeapon)
		{
			if (item.开放世界开放 == 1)
			{
				MyEuipData myEuipData = new MyEuipData();
				myEuipData.quipId = item.id;
				MyEuipData euipDAttributeBaseData = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(myEuipData, npcdata.attribute, 0, attackType);
				myEuipData.quality = euipDAttributeBaseData.quality;
				myEuipData.guid = MyEuipData.GetNewGuid();
				myEuipData.addAtributeZhu = euipDAttributeBaseData.addAtributeZhu;
				myEuipData.addAtributeFu = euipDAttributeBaseData.addAtributeFu;
				myEuipData.addAtributeFuShow = euipDAttributeBaseData.addAtributeFuShow;
				myEuipData.zhuShuXingType = euipDAttributeBaseData.zhuShuXingType;
				npcdata.UpEquip(myEuipData);
			}
		}
		foreach (KeyValuePair<int, MyEuipData> item2 in npcdata.listEquip)
		{
			if (item2.Value != null && item2.Key != 2)
			{
				MyEuipData euipDAttributeBaseData2 = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(item2.Value, npcdata.attribute, 0, attackType);
				item2.Value.quality = euipDAttributeBaseData2.quality;
				item2.Value.guid = MyEuipData.GetNewGuid();
				item2.Value.addAtributeZhu = euipDAttributeBaseData2.addAtributeZhu;
				item2.Value.addAtributeFu = euipDAttributeBaseData2.addAtributeFu;
				item2.Value.addAtributeFuShow = euipDAttributeBaseData2.addAtributeFuShow;
				item2.Value.zhuShuXingType = euipDAttributeBaseData2.zhuShuXingType;
			}
		}
		SetZaoyiData(npcdata);
	}

	private MyItemData AssignSkillItemInternal(NPCData npcdata, List<int> weaponTypes, int count = 1)
	{
		if (npcdata == null)
		{
			return null;
		}
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		List<GItemData> randomWugong = GetRandomWugong(weaponTypes, ESkillTypeSmall.Zongzhang, count);
		GItemData gItemData = null;
		if (randomWugong.Count > 0)
		{
			gItemData = randomWugong[0];
		}
		if (gItemData == null)
		{
			return null;
		}
		MyItemData myItemData = new MyItemData();
		myItemData.itemId = gItemData.id;
		myItemData.count = 1;
		myItemData.AddSkillList();
		int num = ((Singleton<GDataManager>.Instance.playerData == null) ? 1 : Singleton<GDataManager>.Instance.playerData.npcNum);
		WorldParameterData worldParameterData = Singleton<GDataManager>.Instance.m_worldParameterDataDic[49];
		if (FunTool.Prob((int)(num switch
		{
			2 => worldParameterData.c2, 
			1 => worldParameterData.c1, 
			_ => worldParameterData.c3, 
		})))
		{
			npcdata.AddMiji(myItemData);
		}
		npcdata.LearnWugong(myItemData);
		foreach (KeyValuePair<int, Dictionary<int, string>> myWxSkill in npcdata.m_myWxSkillList)
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
			if (gItemDataById == null)
			{
				continue;
			}
			string[] array = gItemDataById.自动学习招式.Split(";");
			int num2 = 0;
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (dicBattleSkillData.ContainsKey(text))
				{
					npcdata.m_myWxSkillList[myWxSkill.Key][num2] = text;
					if (npcdata.m_allSkillList.ContainsKey(myWxSkill.Key))
					{
						npcdata.m_allSkillList[myWxSkill.Key].Add(text);
					}
					else
					{
						List<string> value = new List<string> { text };
						npcdata.m_allSkillList.Add(myWxSkill.Key, value);
					}
					npcdata.m_allOpenSkillList.Add(text);
					num2++;
				}
			}
		}
		return myItemData;
	}

	private bool IsSectWuxue(int skillId)
	{
		if (!Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData.TryGetValue(skillId, out var value))
		{
			return false;
		}
		return !value.tipSect.Equals("江湖武学", StringComparison.Ordinal);
	}

	private List<GItemData> GetRandomWugong(List<int> weaponTypes, ESkillTypeSmall skillType, int quality = 1, int count = 1)
	{
		List<GItemData> list = new List<GItemData>();
		if (weaponTypes == null || weaponTypes.Count == 0)
		{
			return list;
		}
		Dictionary<int, GItemData> dicGItemData = Singleton<GDataManager>.Instance.dicGItemData5;
		List<GItemData> list2 = new List<GItemData>();
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<int, BattleQingjiSkillData> dicBattleQingjiData = Singleton<GDataManager>.Instance.dicBattleQingjiData;
		Dictionary<int, BattleZhongjiSkillData> dicBattleZhongjiData = Singleton<GDataManager>.Instance.dicBattleZhongjiData;
		foreach (KeyValuePair<int, GItemData> item in dicGItemData)
		{
			if (string.IsNullOrEmpty(item.Value.使用效果))
			{
				continue;
			}
			List<int> list3 = item.Value.使用效果.ToIntList(';');
			if (list3 == null || list3.Count != 2 || list3[0] != (int)skillType || item.Value.开放世界开放 != 1 || item.Value.品质 < quality || IsSectWuxue(list3[1]))
			{
				continue;
			}
			switch (skillType)
			{
			case ESkillTypeSmall.Zongzhang:
				if (dicBattleWuxueToSkillData.ContainsKey(list3[1]) && weaponTypes.Contains(dicBattleWuxueToSkillData[list3[1]].weapon.ToInt()))
				{
					list2.Add(item.Value);
				}
				break;
			case ESkillTypeSmall.Qingji:
			{
				int num3 = list3[1];
				foreach (BattleQingjiSkillData value in dicBattleQingjiData.Values)
				{
					if (!weaponTypes.Contains(value.type))
					{
						continue;
					}
					string[] allZhaoshi = value.GetAllZhaoshi();
					for (int i = 0; i < allZhaoshi.Length; i++)
					{
						if (allZhaoshi[i] == num3.ToString())
						{
							list2.Add(item.Value);
						}
					}
				}
				break;
			}
			case ESkillTypeSmall.Zhongji:
			{
				int num2 = list3[1];
				foreach (BattleZhongjiSkillData value2 in dicBattleZhongjiData.Values)
				{
					if (!weaponTypes.Contains(value2.type))
					{
						continue;
					}
					string[] allZhaoshi = value2.GetAllZhaoshi();
					for (int i = 0; i < allZhaoshi.Length; i++)
					{
						if (allZhaoshi[i] == num2.ToString())
						{
							list2.Add(item.Value);
						}
					}
				}
				break;
			}
			case ESkillTypeSmall.Tongshi:
			{
				int num = list3[1];
				foreach (BattleWuxueToSkillData value3 in dicBattleWuxueToSkillData.Values)
				{
					if (value3.weapon.ToInt() != 0 && weaponTypes.Contains(value3.weapon.ToInt()) && value3.Skill.ToStringList(';').Contains(num.ToString()))
					{
						list2.Add(item.Value);
					}
				}
				break;
			}
			default:
				return list;
			}
		}
		if (dicGItemData == null || list2.Count == 0)
		{
			return list;
		}
		if (list2.Count == 1)
		{
			list.Add(list2[0]);
		}
		else
		{
			foreach (int randomNumber in GetRandomNumberList(0, list2.Count - 1, count))
			{
				list.Add(list2[randomNumber]);
			}
		}
		return list;
	}

	private List<GEquipData> GetRandomZb(GProject.EquipType sWpType, int count = 1)
	{
		_ = Singleton<GDataManager>.Instance.dicGEquipData;
		return GetRandomWeapon(count, (GEquipData v) => v.可丢弃 && v.GetEquipType() == sWpType);
	}

	private List<GEquipData> GetRandomWeapon(WeaponTypeSmall sWpType, int attribute, int count = 1)
	{
		_ = Singleton<GDataManager>.Instance.dicGEquipData;
		List<GEquipData> randomWeapon = GetRandomWeapon(count, (GEquipData v) => v.开放世界开放 == 1 && v.可丢弃 && v.GetEquipType() == GProject.EquipType.武器 && v.子类 == (int)sWpType && v.等级限制 <= attribute);
		if (randomWeapon.Count == 0)
		{
			DeBugHelper.LogError($"武器{sWpType}境界为{attribute}的找不到一个装备？");
		}
		return randomWeapon;
	}

	private List<GEquipData> GetRandomWeapon(int count = 1, Func<GEquipData, bool> checkFunc = null)
	{
		return FunTool.GetRandomItemListInCollection(Singleton<GDataManager>.Instance.dicGEquipData.Values, count, checkFunc);
	}

	private List<GItemData> GetRandomItemByStyle(ItemStyle style, int count)
	{
		if (style == ItemStyle.Item_Mj)
		{
			return GetRandomItemByStyle(style, count, delegate(GItemData v)
			{
				if (!string.IsNullOrEmpty(v.使用效果))
				{
					string[] array = v.使用效果.Split(';');
					if (array.Length == 2)
					{
						return array[0] == "1";
					}
					return false;
				}
				return false;
			});
		}
		return GetRandomItemByStyle(style, count, null);
	}

	private List<GItemData> GetRandomItemByStyle(ItemStyle style, int count = 1, Func<GItemData, bool> checkFunc = null)
	{
		Dictionary<int, GItemData> dictionary = null;
		List<GItemData> result = new List<GItemData>();
		switch (style)
		{
		case ItemStyle.Item_Yp:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData1;
			break;
		case ItemStyle.Item_Sw:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData2;
			break;
		case ItemStyle.ITem_Yn:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData4;
			break;
		case ItemStyle.Item_Mj:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData5;
			break;
		case ItemStyle.Item_Cl:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData7;
			break;
		case ItemStyle.Item_Rw:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData8;
			break;
		case ItemStyle.Item_Qt:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData9;
			break;
		}
		if (dictionary == null)
		{
			return result;
		}
		return FunTool.GetRandomItemListInCollection(dictionary.Values, count, checkFunc);
	}

	private void AssignSkillItem(Dictionary<int, List<string>> skills, NPCData npcData)
	{
		Dictionary<int, GItemData> dicGItemData = Singleton<GDataManager>.Instance.dicGItemData5;
		if (skills == null || skills.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, List<string>> skill in skills)
		{
			foreach (KeyValuePair<int, GItemData> item in dicGItemData)
			{
				if (item.Value.使用效果 == null || item.Value.使用效果 == string.Empty || item.Value.使用效果.Length == 0)
				{
					continue;
				}
				if (item.Value.使用效果.Contains(skill.Key.ToString()))
				{
					npcData.AddItem(item.Value.id, 1);
					break;
				}
				if (item.Value.自动学习招式 == null || item.Value.自动学习招式 == string.Empty || item.Value.自动学习招式.Length == 0 || skill.Value == null)
				{
					continue;
				}
				foreach (string item2 in skill.Value)
				{
					if (item.Value.自动学习招式.Contains(item2))
					{
						npcData.AddItem(item.Value.id, 1);
					}
				}
			}
		}
	}

	private IEnumerator GetGangData()
	{
		GamePlaySingleton<GangManager>.Instance.GenGangData(dicWuxueData);
		yield return null;
	}

	private IEnumerator MakeFirstRole()
	{
		m_allNpcData.Clear();
		foreach (int key in Singleton<GDataManager>.Instance.m_spawnDataDic.Keys)
		{
			GenCityNpc(key, isWolrdGen: true);
		}
		yield return null;
		MakeAllJiaoQing();
	}

	private void MakeAllJiaoQing()
	{
		MakeJiaoQing_Xue();
		MakkJiaoQing_ShiTu();
		SignNpcParent();
		maleNpcList.Clear();
		feMaleNpcList.Clear();
		npcId.Clear();
		genNpcDic.Clear();
		xueNpcId.Clear();
	}

	private void SignNpcParent()
	{
		foreach (NPCData value in genNpcDic.Values)
		{
			value.SignParent(value.fatherId, value.motherId);
		}
	}

	private void MakeJiaoQing_Xue()
	{
		int count = genNpcDic.Count;
		int num = (int)(firstRoleNumXue * (float)count);
		int num2 = 0;
		while (num > firstRoleNumXueMax)
		{
			int num3 = UnityEngine.Random.Range(firstRoleNumXueMin, firstRoleNumXueMax + 1);
			num2++;
			MakeXueRole(num2, npcId, num3, xueNpcId);
			num -= num3;
		}
		if (num > 1)
		{
			num2++;
			MakeXueRole(num2, npcId, num, xueNpcId);
		}
		for (int i = 0; i < xueNpcId.Count; i++)
		{
			if (maleNpcList.Contains(xueNpcId[i]))
			{
				maleNpcList.Remove(xueNpcId[i]);
			}
			if (feMaleNpcList.Contains(xueNpcId[i]))
			{
				feMaleNpcList.Remove(xueNpcId[i]);
			}
		}
		int num4 = (int)(firstRoleSpouseNum * (float)count) / 2;
		int num5 = 0;
		for (int j = 0; j < xueNpcId.Count; j++)
		{
			if (num5 >= num4)
			{
				break;
			}
			int key = xueNpcId[j];
			int num6 = 0;
			if (genNpcDic[xueNpcId[j]].sex == 1)
			{
				num6 = feMaleNpcList[num5];
				genNpcDic[key].spouse = genNpcDic[num6].id;
				genNpcDic[num6].spouse = genNpcDic[key].id;
				genNpcDic[key].AddJiaoQing("PeiOu", genNpcDic[num6].id);
				genNpcDic[num6].AddJiaoQing("PeiOu", genNpcDic[key].id);
				feMaleNpcList.Remove(num6);
				num5++;
			}
			else
			{
				num6 = maleNpcList[num5];
				genNpcDic[key].spouse = genNpcDic[num6].id;
				genNpcDic[num6].spouse = genNpcDic[key].id;
				genNpcDic[key].AddJiaoQing("PeiOu", genNpcDic[num6].id);
				genNpcDic[num6].AddJiaoQing("PeiOu", genNpcDic[key].id);
				maleNpcList.Remove(num6);
				num5++;
			}
		}
		if (maleNpcList.Count >= feMaleNpcList.Count)
		{
			for (int k = 0; k < feMaleNpcList.Count; k++)
			{
				if (num5 >= num4)
				{
					break;
				}
				int key2 = feMaleNpcList[k];
				int key3 = maleNpcList[k];
				genNpcDic[key2].spouse = genNpcDic[key3].id;
				genNpcDic[key3].spouse = genNpcDic[key2].id;
				genNpcDic[key2].AddJiaoQing("PeiOu", genNpcDic[key3].id);
				genNpcDic[key3].AddJiaoQing("PeiOu", genNpcDic[key2].id);
				num5++;
			}
			return;
		}
		for (int l = 0; l < maleNpcList.Count; l++)
		{
			if (num5 >= num4)
			{
				break;
			}
			int key4 = maleNpcList[l];
			int key5 = feMaleNpcList[l];
			genNpcDic[key4].spouse = genNpcDic[key5].id;
			genNpcDic[key5].spouse = genNpcDic[key4].id;
			genNpcDic[key4].AddJiaoQing("PeiOu", genNpcDic[key5].id);
			genNpcDic[key5].AddJiaoQing("PeiOu", genNpcDic[key4].id);
			num5++;
		}
	}

	private void MakkJiaoQing_ShiTu()
	{
		int count = genNpcDic.Count;
		float c = Singleton<GDataManager>.Instance.m_worldParameterDataDic[10].c1;
		List<int> list = new List<int>();
		foreach (int key in genNpcDic.Keys)
		{
			if (!xueNpcId.Contains(key))
			{
				list.Add(key);
			}
		}
		int num = (int)((float)count * c);
		num /= 2;
		List<int> list2 = new List<int>();
		int num2 = 0;
		for (int i = 0; i < xueNpcId.Count; i++)
		{
			if (num2 >= num)
			{
				break;
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (!list2.Contains(list[j]))
				{
					if (UnityEngine.Random.Range(0, 2) == 0)
					{
						genNpcDic[xueNpcId[i]].apprentice = list[j];
						genNpcDic[list[j]].master = xueNpcId[i];
						genNpcDic[list[j]].AddJiaoQing("ShiFu", xueNpcId[i]);
					}
					else
					{
						genNpcDic[xueNpcId[i]].master = list[j];
						genNpcDic[xueNpcId[i]].AddJiaoQing("ShiFu", list[j]);
						genNpcDic[list[j]].apprentice = xueNpcId[i];
					}
					num2++;
					list2.Add(list[j]);
					break;
				}
			}
		}
	}

	public int GetCityGenNpcNum(int cityId)
	{
		int npcNum = Singleton<GDataManager>.Instance.playerData.npcNum;
		Dictionary<int, SpawnData> spawnDataDic = Singleton<GDataManager>.Instance.m_spawnDataDic;
		foreach (int key in spawnDataDic.Keys)
		{
			if (key == cityId)
			{
				List<int> list = spawnDataDic[key].population.ToIntList('_');
				if (list.Count == 3)
				{
					return list[npcNum];
				}
				Debug.LogError($"地图人口配置错误：{key}");
			}
		}
		return 0;
	}

	public List<NPCData> GenCityNpc(int mapId, bool isWolrdGen = false, int population = 0)
	{
		InitData();
		Dictionary<int, SpawnData> spawnDataDic = Singleton<GDataManager>.Instance.m_spawnDataDic;
		int endNum = 5;
		Dictionary<int, DotData> dotDataDic = Singleton<GDataManager>.Instance.m_dotDataDic;
		int count = Singleton<GDataManager>.Instance.m_bornDataDic.Count;
		int minInclusive = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[21].c1;
		int maxExclusive = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[21].c2;
		int minInclusive2 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[22].c1;
		int maxExclusive2 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[22].c2;
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (int key in dicAttributeData.Keys)
		{
			List<int> list = new List<int>();
			if (!string.IsNullOrEmpty(dicAttributeData[key].items))
			{
				string[] array = dicAttributeData[key].items.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					int result = 0;
					int.TryParse(array[i], out result);
					list.Add(result);
				}
			}
			dictionary[key - 1] = list;
		}
		if (population == 0)
		{
			population = GetCityGenNpcNum(mapId);
		}
		List<NPCData> list2 = new List<NPCData>();
		for (int j = 0; j < population; j++)
		{
			NPCData nPCData = new NPCData();
			nPCData.generation = 1;
			nPCData.id = GetNextGenNpcId();
			nPCData.fatherId = GetNextParentNpcId();
			nPCData.motherId = GetNextParentNpcId();
			nPCData.sex = (((float)UnityEngine.Random.Range(0, 100) < firstRoleNumXueSexMale * 100f) ? 1 : 2);
			(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(nPCData.sex == 1);
			nPCData.nameM = aRangeName.Item2;
			nPCData.nameX = aRangeName.Item1;
			nPCData.name = nPCData.nameX + nPCData.nameM;
			SetNpcChuSheng(nPCData);
			nPCData.avatarName = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(nPCData.sex);
			List<int> randomNumberList = GetRandomNumberList(1, endNum, 2);
			if (randomNumberList.Count >= 2)
			{
				foreach (int key2 in dotDataDic.Keys)
				{
					if (dotDataDic[key2].direction == randomNumberList[0] && dotDataDic[key2].style == 1)
					{
						nPCData.dotMax = dotDataDic[key2].id;
					}
					if (dotDataDic[key2].direction == randomNumberList[1] && dotDataDic[key2].style == 2)
					{
						nPCData.dotMin = dotDataDic[key2].id;
					}
				}
			}
			nPCData.birthplace = mapId;
			nPCData.hometownId = nPCData.birthplace;
			nPCData.point = FunTool.RandomGetPoint(spawnDataDic[nPCData.birthplace].point);
			nPCData.hometownPoint = nPCData.point;
			nPCData.born = UnityEngine.Random.Range(1, count + 1);
			int num = FunTool.WeightValueInt(spawnDataDic[nPCData.hometownId].attribute);
			nPCData.attribute = Mathf.Max(num, 1);
			SetNpcBattleAI(nPCData);
			SetSuiJiNpcShuXing(nPCData, isLinShiNpc: true);
			SetNpcUpZb(nPCData);
			SetNpcJm(nPCData);
			AssignSkillItem(nPCData);
			AssignXingL(nPCData);
			if (dictionary[num].Count > 0)
			{
				int getCount = UnityEngine.Random.Range(minInclusive, maxExclusive);
				List<int> randomNumberList2 = GetRandomNumberList(0, dictionary[num].Count - 1, getCount);
				for (int k = 0; k < randomNumberList2.Count; k++)
				{
					int count2 = UnityEngine.Random.Range(minInclusive2, maxExclusive2);
					int itemId = dictionary[num][randomNumberList2[k]];
					nPCData.AddItem(itemId, count2);
				}
			}
			int goldCoin = UnityEngine.Random.Range(dicAttributeData[num + 1].goldCoinMin, dicAttributeData[num + 1].goldCoinMax);
			nPCData.goldCoin = goldCoin;
			Singleton<CharacteristicsManager>.Instance.GeneratorNpcRandomCharacteristics(nPCData, 2);
			genNpcDic.Add(nPCData.id, nPCData);
			m_allNpcData[nPCData.id] = nPCData;
			if (nPCData.sex == 1)
			{
				maleNpcList.Add(nPCData.id);
			}
			else
			{
				feMaleNpcList.Add(nPCData.id);
			}
			npcId.Add(nPCData.id);
		}
		list2.AddRange(genNpcDic.Values);
		if (!isWolrdGen)
		{
			MakeAllJiaoQing();
		}
		return list2;
	}

	private int GetNextGenNpcId()
	{
		if (Singleton<GDataManager>.Instance.playerData == null)
		{
			return 2000000;
		}
		if (Singleton<GDataManager>.Instance.playerData.m_nPCDataDic == null || Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Count == 0)
		{
			maxTempGenNpcId = Mathf.Max(2000000, maxTempGenNpcId);
			maxTempGenNpcId++;
			return maxTempGenNpcId;
		}
		maxTempGenNpcId = Mathf.Max(Singleton<NpcDataManager>.Instance.GetNextNpcId(), maxTempGenNpcId + 1);
		return maxTempGenNpcId;
	}

	private int GetNextParentNpcId()
	{
		if (Singleton<GDataManager>.Instance.playerData == null)
		{
			return 1000000;
		}
		if (Singleton<GDataManager>.Instance.playerData.m_NRoundNpcDataDic == null || Singleton<GDataManager>.Instance.playerData.m_NRoundNpcDataDic.Count == 0)
		{
			maxTempParentNpcId = Mathf.Max(1000000, maxTempParentNpcId);
			maxTempParentNpcId++;
			return maxTempParentNpcId;
		}
		maxTempParentNpcId = Mathf.Max(Singleton<GDataManager>.Instance.playerData.m_NRoundNpcDataDic.Keys.Max(), maxTempParentNpcId);
		maxTempParentNpcId++;
		return maxTempParentNpcId;
	}

	private IEnumerator MakeSecondRole()
	{
		float c = Singleton<GDataManager>.Instance.m_worldParameterDataDic[5].c1;
		int minInclusive = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[5].c2;
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[5].c3;
		float c2 = Singleton<GDataManager>.Instance.m_worldParameterDataDic[4].c1;
		int count = m_allNpcData.Count;
		int minInclusive2 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[17].c1;
		int num2 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[17].c2;
		int minInclusive3 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[12].c1;
		int num3 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[12].c2;
		int minInclusive4 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[13].c1;
		int num4 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[13].c2;
		int count2 = Singleton<GDataManager>.Instance.m_likeDataDic.Count;
		Singleton<GDataManager>.Instance.InitNameData();
		Dictionary<int, WordNameData> anmeDataDic = Singleton<GDataManager>.Instance.m_anmeDataDic;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		foreach (int key in anmeDataDic.Keys)
		{
			if (anmeDataDic[key].surnam != null)
			{
				list.Add(anmeDataDic[key].surnam);
			}
			if (anmeDataDic[key].male != null)
			{
				list2.Add(anmeDataDic[key].male);
			}
			if (anmeDataDic[key].female != null)
			{
				list3.Add(anmeDataDic[key].female);
			}
		}
		GetRandomNumberList(0, list2.Count - 1, 1200);
		GetRandomNumberList(0, list3.Count - 1, 1200);
		int minInclusive5 = 0;
		int num5 = 0;
		Dictionary<int, FriendsData> friendsDataDic = Singleton<GDataManager>.Instance.m_friendsDataDic;
		foreach (int key2 in friendsDataDic.Keys)
		{
			if (key2 == 1)
			{
				minInclusive5 = friendsDataDic[key2].min;
			}
			else if (key2 == friendsDataDic.Count)
			{
				num5 = friendsDataDic[key2].max;
			}
		}
		_ = Singleton<GDataManager>.Instance.m_lichangDataDic;
		_ = Singleton<GDataManager>.Instance.m_characteristicDataDic.Count;
		int endNum = 5;
		Dictionary<int, DotData> dotDataDic = Singleton<GDataManager>.Instance.m_dotDataDic;
		Dictionary<int, CityData> cityDataDic = Singleton<GDataManager>.Instance.m_cityDataDic;
		_ = cityDataDic.Count;
		List<int> list4 = new List<int>();
		foreach (int key3 in cityDataDic.Keys)
		{
			list4.Add(key3);
		}
		_ = Singleton<GDataManager>.Instance.m_bornDataDic.Count;
		int num6 = (int)(c2 * (float)count * c) / 2;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<string> list5 = new List<string>();
		foreach (int key4 in m_allNpcData.Keys)
		{
			if (m_allNpcData[key4].spouse != 0 && m_allNpcData[key4].sex == 1)
			{
				dictionary[key4] = m_allNpcData[key4].spouse;
			}
			list5.Add(m_allNpcData[key4].name);
		}
		int num7 = 0;
		foreach (int key5 in dictionary.Keys)
		{
			if (num7 >= num6)
			{
				break;
			}
			int num8 = UnityEngine.Random.Range(minInclusive, num + 1);
			for (int i = 0; i < num8; i++)
			{
				NPCData nPCData = new NPCData();
				nPCData.generation = m_allNpcData[key5].generation + 1;
				nPCData.id = 1000000 * (m_allNpcData[key5].generation + 2) + num7 * 10 + i;
				nPCData.fatherId = m_allNpcData[key5].id;
				nPCData.motherId = m_allNpcData[dictionary[key5]].id;
				nPCData.sex = UnityEngine.Random.Range(1, 3);
				(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(nPCData.sex == 1);
				nPCData.nameM = aRangeName.Item2;
				nPCData.nameX = aRangeName.Item1;
				nPCData.name = nPCData.nameX + nPCData.nameM;
				nPCData.age = 1;
				nPCData.birthMonth = UnityEngine.Random.Range(1, 13);
				nPCData.avatarName = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(nPCData.sex);
				nPCData.lifeSpan = UnityEngine.Random.Range(minInclusive2, num2 + 1);
				int getCount = UnityEngine.Random.Range(minInclusive3, num3 + 1);
				int num9 = UnityEngine.Random.Range(minInclusive4, num4 + 1);
				nPCData.like = new List<int>();
				nPCData.hate = new List<int>();
				List<int> randomNumberList = GetRandomNumberList(1, count2, getCount);
				for (int j = 0; j < randomNumberList.Count; j++)
				{
					if (j < num9)
					{
						nPCData.like.Add(randomNumberList[j]);
					}
					else
					{
						nPCData.hate.Add(randomNumberList[j]);
					}
				}
				nPCData.friends = UnityEngine.Random.Range(minInclusive5, num5 + 1);
				Singleton<CharacteristicsManager>.Instance.GeneratorNpcRandomCharacteristics(nPCData, 2);
				nPCData.AddRandomAptitude();
				List<int> randomNumberList2 = GetRandomNumberList(1, endNum, 2);
				if (randomNumberList2.Count >= 2)
				{
					foreach (int key6 in dotDataDic.Keys)
					{
						if (dotDataDic[key6].direction == randomNumberList2[0] && dotDataDic[key6].style == 1)
						{
							nPCData.dotMax = dotDataDic[key6].id;
						}
						if (dotDataDic[key6].direction == randomNumberList2[1] && dotDataDic[key6].style == 2)
						{
							nPCData.dotMin = dotDataDic[key6].id;
						}
					}
				}
				nPCData.birthplace = m_allNpcData[key5].birthplace;
				nPCData.hometownId = nPCData.birthplace;
				nPCData.born = m_allNpcData[key5].born;
				nPCData.imprison = 0;
				nPCData.alive = 1;
				nPCData.spouse = 0;
				nPCData.lakesSkill = new Dictionary<int, List<string>>();
				nPCData.sectSkill = new Dictionary<int, List<string>>();
				nPCData.gangSkill = new Dictionary<int, List<string>>();
				nPCData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
				nPCData.m_allSkillList = new Dictionary<int, List<string>>();
				nPCData.m_myNxSkillList = new Dictionary<int, string>();
				nPCData.m_myQgSkillList = new Dictionary<int, string>();
				nPCData.m_allOnSkillList = new List<string>();
				nPCData.m_allOpenSkillList = new List<string>();
				nPCData.m_myNxSkillList = new Dictionary<int, string>();
				nPCData.m_myQgSkillList = new Dictionary<int, string>();
				m_allNpcFedData[nPCData.id] = nPCData;
			}
			num7++;
		}
		yield return null;
	}

	private int MakeLichangLv()
	{
		int num = 0;
		foreach (LichangData value in Singleton<GDataManager>.Instance.m_lichangDataDic.Values)
		{
			num += value.weightOnWorld;
		}
		int num2 = UnityEngine.Random.Range(0, num);
		num = 0;
		foreach (LichangData value2 in Singleton<GDataManager>.Instance.m_lichangDataDic.Values)
		{
			num += value2.weightOnWorld;
			if (num > num2)
			{
				return value2.id;
			}
		}
		return UnityEngine.Random.Range(1, Singleton<GDataManager>.Instance.m_lichangDataDic.Count + 1);
	}

	private void MakeXueRole(int xueNum, List<int> npcId, int nowRoles, List<int> xueNpcId)
	{
		List<int> randomNumberList = GetRandomNumberList(0, npcId.Count - 1, nowRoles);
		NPCData nPCData = new NPCData();
		List<int> list = new List<int>();
		List<NPCData> list2 = new List<NPCData>();
		for (int i = 0; i < nowRoles; i++)
		{
			int index = randomNumberList[i];
			NPCData nPCData2 = genNpcDic[npcId[index]];
			if (i == 0)
			{
				nPCData = genNpcDic[npcId[index]];
			}
			else
			{
				nPCData2.nameX = nPCData.nameX;
				nPCData2.name = nPCData.nameX + nPCData2.nameM;
				nPCData2.fatherId = nPCData.fatherId;
				nPCData2.born = nPCData.born;
				nPCData2.birthplace = nPCData.birthplace;
				nPCData2.hometownId = nPCData.birthplace;
				nPCData2.point = nPCData.point;
				nPCData2.hometownPoint = nPCData2.point;
			}
			xueNpcId.Add(npcId[index]);
			list.Add(npcId[index]);
			list2.Add(nPCData2);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			for (int k = 0; k < list2.Count; k++)
			{
				if (list2[j] != list2[k])
				{
					list2[j].AddJiaoQing("TongHuai", list2[k].id);
				}
			}
		}
		for (int l = 0; l < list.Count; l++)
		{
			npcId.Remove(list[l]);
		}
	}

	private IEnumerator MakeSectGangData()
	{
		m_allSectData.Clear();
		int count = genNpcDic.Count;
		float c = Singleton<GDataManager>.Instance.m_worldParameterDataDic[6].c1;
		int num = (int)((float)count * c);
		List<int> sectList = new List<int>();
		List<int> otherList = new List<int>();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		List<int> list5 = new List<int>();
		foreach (int key in m_allNpcData.Keys)
		{
			list.Add(key);
			if (m_allNpcData[key].spouse != 0)
			{
				if (m_allNpcData[key].sex == 1)
				{
					list2.Add(m_allNpcData[key].id);
				}
				else
				{
					list3.Add(m_allNpcData[key].id);
				}
			}
			else if (m_allNpcData[key].sex == 1)
			{
				list4.Add(m_allNpcData[key].id);
			}
			else
			{
				list5.Add(m_allNpcData[key].id);
			}
		}
		Dictionary<int, SectData> sectDataDic = Singleton<GDataManager>.Instance.m_sectDataDic;
		List<int> list6 = new List<int>();
		foreach (int key2 in sectDataDic.Keys)
		{
			if (!list6.Contains(sectDataDic[key2].style) && sectDataDic[key2].style != 0)
			{
				list6.Add(sectDataDic[key2].style);
			}
		}
		for (int i = 0; i < list6.Count; i++)
		{
			AllSectData allSectData = new AllSectData();
			allSectData.SectStyle = list6[i];
			foreach (int key3 in sectDataDic.Keys)
			{
				if (sectDataDic[key3].style == list6[i])
				{
					allSectData.SectName = sectDataDic[key3].name;
					allSectData.id = sectDataDic[key3].id;
					allSectData.City = sectDataDic[key3].cjId;
					allSectData.CityKongId = sectDataDic[key3].kongId;
					allSectData.skill = sectDataDic[key3].skill;
					allSectData.sex = sectDataDic[key3].sex;
					allSectData.married = sectDataDic[key3].married;
					allSectData.lichang.Add(sectDataDic[key3].lichang);
					allSectData.rolesLvNum.Add(sectDataDic[key3].lvNum);
					allSectData.rolesLvName.Add(sectDataDic[key3].lvName);
					allSectData.rolesLvAttributeLv.Add(sectDataDic[key3].attributeLv);
				}
			}
			m_allSectData[list6[i]] = allSectData;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		List<int> list7 = new List<int>();
		foreach (int key4 in m_allSectData.Keys)
		{
			AllSectData allSectData2 = m_allSectData[key4];
			for (int num6 = allSectData2.rolesLvNum.Count - 1; num6 >= 0; num6--)
			{
				if (num6 != 0 && num2 + num3 + num4 + num5 < num)
				{
					list7.Clear();
					if (allSectData2.sex == 1)
					{
						if (allSectData2.married == 0)
						{
							list7.AddRange(list4);
						}
						else
						{
							list7.AddRange(list4);
							list7.AddRange(list2);
						}
					}
					else if (allSectData2.sex == 2)
					{
						if (allSectData2.married == 0)
						{
							list7.AddRange(list5);
						}
						else
						{
							list7.AddRange(list5);
							list7.AddRange(list3);
						}
					}
					else if (allSectData2.married == 0)
					{
						list7.AddRange(list4);
						list7.AddRange(list5);
					}
					else
					{
						list7.AddRange(list4);
						list7.AddRange(list5);
						list7.AddRange(list2);
						list7.AddRange(list3);
					}
					if (list7.Count > 0)
					{
						int index = UnityEngine.Random.Range(0, list7.Count);
						int item = list7[index];
						SetSectData(item, m_allSectData[key4].SectStyle, num6 + 1, sectList, allSectData2);
						if (allSectData2.sex == 1)
						{
							if (allSectData2.married == 0)
							{
								list4.Remove(item);
								num4++;
							}
							else if (list4.Remove(item))
							{
								num4++;
							}
							else
							{
								list2.Remove(item);
								num2++;
							}
						}
						else if (allSectData2.sex == 2)
						{
							if (allSectData2.married == 0)
							{
								list5.Remove(item);
								num5++;
							}
							else if (list5.Remove(item))
							{
								num5++;
							}
							else
							{
								list3.Remove(item);
								num3++;
							}
						}
						else if (allSectData2.married == 0)
						{
							if (list4.Remove(item))
							{
								num4++;
							}
							else
							{
								list5.Remove(item);
								num5++;
							}
						}
						else if (list4.Remove(item))
						{
							num4++;
						}
						else if (list2.Remove(item))
						{
							num2++;
						}
						else if (list5.Remove(item))
						{
							num5++;
						}
						else
						{
							list3.Remove(item);
							num3++;
						}
					}
				}
			}
		}
		int num7 = num - (num2 + num3 + num4 + num5);
		for (int j = 0; j < num7; j++)
		{
			foreach (int key5 in m_allSectData.Keys)
			{
				AllSectData allSectData3 = m_allSectData[key5];
				list7.Clear();
				if (allSectData3.sex == 1)
				{
					if (allSectData3.married == 0)
					{
						list7.AddRange(list4);
					}
					else
					{
						list7.AddRange(list4);
						list7.AddRange(list2);
					}
				}
				else if (allSectData3.sex == 2)
				{
					if (allSectData3.married == 0)
					{
						list7.AddRange(list5);
					}
					else
					{
						list7.AddRange(list5);
						list7.AddRange(list3);
					}
				}
				else if (allSectData3.married == 0)
				{
					list7.AddRange(list4);
					list7.AddRange(list5);
				}
				else
				{
					list7.AddRange(list4);
					list7.AddRange(list5);
					list7.AddRange(list2);
					list7.AddRange(list3);
				}
				if (list7.Count <= 0)
				{
					continue;
				}
				int index2 = UnityEngine.Random.Range(0, list7.Count);
				int item2 = list7[index2];
				SetSectData(item2, m_allSectData[key5].SectStyle, 1, sectList, allSectData3);
				if (allSectData3.sex == 1)
				{
					if (allSectData3.married == 0)
					{
						list4.Remove(item2);
						continue;
					}
					if (list4.Remove(item2))
					{
						num4++;
						continue;
					}
					list2.Remove(item2);
					num2++;
				}
				else if (allSectData3.sex == 2)
				{
					if (allSectData3.married == 0)
					{
						list5.Remove(item2);
						num5++;
					}
					else if (list5.Remove(item2))
					{
						num5++;
					}
					else
					{
						list3.Remove(item2);
						num3++;
					}
				}
				else if (allSectData3.married == 0)
				{
					if (list4.Remove(item2))
					{
						num4++;
						continue;
					}
					list5.Remove(item2);
					num5++;
				}
				else if (list4.Remove(item2))
				{
					num4++;
				}
				else if (list2.Remove(item2))
				{
					num2++;
				}
				else if (list5.Remove(item2))
				{
					num5++;
				}
				else
				{
					list3.Remove(item2);
					num3++;
				}
			}
		}
		yield return null;
		foreach (int key6 in m_allNpcData.Keys)
		{
			if (m_allNpcData[key6].sect == 0)
			{
				otherList.Add(m_allNpcData[key6].id);
			}
		}
		List<int> list8 = new List<int>();
		List<int> list9 = new List<int>();
		List<string> list10 = new List<string>();
		List<int> list11 = new List<int>();
		List<string> list12 = new List<string>();
		foreach (int key7 in dicWuxueData.Keys)
		{
			if (dicWuxueData[key7].tip.Contains("内功"))
			{
				list11.Add(dicWuxueData[key7].id);
				list12.Add(dicWuxueData[key7].childIds);
			}
			if (dicWuxueData[key7].tip.Contains("轻功"))
			{
				list9.Add(dicWuxueData[key7].id);
				list10.Add(dicWuxueData[key7].childIds);
			}
			if (!string.IsNullOrEmpty(dicWuxueData[key7].weapon))
			{
				list8.Add(dicWuxueData[key7].id);
			}
		}
		GenGangNpcParams param = new GenGangNpcParams
		{
			sectNpcIdList = sectList,
			otherNpcIdList = otherList,
			wuXueDataDict = dicWuxueData,
			wuXueItemDataDict = dicWuxueItemData,
			flyingSkillList = list9,
			flyingSkillChildList = list10,
			internalSkillList = list11,
			internalSkillChildList = list12
		};
		GamePlaySingleton<GangManager>.Instance.AllowGangNpc(param);
		yield return null;
	}

	private void SetSectData(int npcId, int sectId, int sectLv, List<int> sectList, AllSectData sectData)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<string> list3 = new List<string>();
		List<int> list4 = new List<int>();
		List<string> list5 = new List<string>();
		foreach (int key3 in dicWuxueData.Keys)
		{
			if (dicWuxueData[key3].tip.Contains("内功"))
			{
				list4.Add(dicWuxueData[key3].id);
				list5.Add(dicWuxueData[key3].childIds);
			}
			if (dicWuxueData[key3].tip.Contains("轻功"))
			{
				list2.Add(dicWuxueData[key3].id);
				list3.Add(dicWuxueData[key3].childIds);
			}
			if (!string.IsNullOrEmpty(dicWuxueData[key3].weapon))
			{
				list.Add(dicWuxueData[key3].id);
			}
		}
		m_allNpcData[npcId].sect = sectId;
		m_allNpcData[npcId].sectLv = sectLv;
		if (m_allNpcData[npcId].sectSkill == null)
		{
			m_allNpcData[npcId].sectSkill = new Dictionary<int, List<string>>();
		}
		for (int i = 0; i < sectData.lichang.Count; i++)
		{
			if (i + 1 == sectLv)
			{
				if (sectData.lichang[i] == null)
				{
					Debug.LogError("为什么帮派立场数据是空的？");
				}
				break;
			}
		}
		for (int j = 0; j < sectData.rolesLvAttributeLv.Count; j++)
		{
			if (j + 1 != sectLv)
			{
				continue;
			}
			if (sectData.rolesLvAttributeLv[j] == null)
			{
				Debug.LogError("为什么帮派立场数据是空的？");
				break;
			}
			string[] array = sectData.rolesLvAttributeLv[j].Split(',');
			if (array.Length > 1)
			{
				int num = UnityEngine.Random.Range(0, array.Length);
				m_allNpcData[npcId].attribute = int.Parse(array[num]);
			}
			else
			{
				m_allNpcData[npcId].attribute = int.Parse(array[0]);
			}
			string childIds = dicWuxueData[sectData.skill].childIds;
			string[] array2 = childIds.Split(';');
			List<string> list6 = new List<string>();
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			int num2 = 0;
			foreach (string text in array2)
			{
				if (string.IsNullOrEmpty(text) || !dicWuxueItemData.ContainsKey(text))
				{
					Debug.LogError("招式名称有误!=" + childIds);
					continue;
				}
				if (dicWuxueItemData[text].attribute <= m_allNpcData[npcId].attribute)
				{
					list6.Add(text);
				}
				if (dicWuxueItemData[text].ActiveType.Contains("主动"))
				{
					dictionary[num2] = text;
					num2++;
				}
			}
			int num3 = UnityEngine.Random.Range(0, 2);
			string value = "";
			if (num3 == 1)
			{
				int index = UnityEngine.Random.Range(0, list2.Count);
				int key = list2[index];
				string[] array3 = list3[index].Split(';');
				foreach (string text2 in array3)
				{
					if (!string.IsNullOrEmpty(text2) && dicWuxueItemData.ContainsKey(text2) && dicWuxueItemData[text2].attribute <= m_allNpcData[npcId].attribute && dicWuxueItemData[text2].ActiveType.Contains("主动"))
					{
						value = text2;
					}
				}
				m_allNpcData[npcId].m_myQgSkillList[key] = value;
			}
			int num4 = UnityEngine.Random.Range(0, 2);
			string value2 = "";
			if (num4 != 1)
			{
				break;
			}
			int index2 = UnityEngine.Random.Range(0, list4.Count);
			int key2 = list4[index2];
			string[] array4 = list5[index2].Split(';');
			foreach (string text3 in array4)
			{
				if (string.IsNullOrEmpty(text3) || !dicWuxueItemData.ContainsKey(text3))
				{
					Debug.LogError("招式名称有误!=" + childIds);
				}
				else if (dicWuxueItemData[text3].attribute <= m_allNpcData[npcId].attribute && dicWuxueItemData[text3].ActiveType.Contains("主动"))
				{
					value2 = text3;
				}
			}
			m_allNpcData[npcId].m_myNxSkillList[key2] = value2;
			break;
		}
		if (sectLv != 4)
		{
			sectList.Add(npcId);
		}
	}

	private IEnumerator MakeMasterData()
	{
		Dictionary<int, TouchData> dicTouchData = Singleton<GDataManager>.Instance.dicTouchData;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		playerData.m_touch = new Dictionary<int, NPCData>();
		foreach (int key in dicTouchData.Keys)
		{
			if (key.ToString().Length >= 10)
			{
				NPCData nPCData = new NPCData();
				nPCData.attribute = -1;
				nPCData.name = dicTouchData[key].name;
				nPCData.avatarName = dicTouchData[key].avatarData;
				nPCData.touchId = dicTouchData[key].id;
				nPCData.InitTouchNpcPos();
				playerData.m_touch[dicTouchData[key].id] = nPCData;
			}
		}
		yield return SetAllJqNpcData();
		yield return null;
	}

	private IEnumerator MakeGymsData()
	{
		yield return GamePlaySingleton<GymsManager>.Instance.GenerateAllGymsData();
	}

	private IEnumerator InitGoOnPatrolData()
	{
		yield return GamePlaySingleton<CaptorsManager>.Instance.GeneratorMapAllLineCaptors();
	}

	public void CheckOneTimesTouchData()
	{
		Dictionary<int, NPCData> dictionary = Singleton<GDataManager>.Instance.playerData.m_touch;
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, NPCData>();
		}
		bool flag = false;
		Dictionary<int, TouchData> dicTouchData = Singleton<GDataManager>.Instance.dicTouchData;
		foreach (int key in dicTouchData.Keys)
		{
			if (key.ToString().Length < 10)
			{
				continue;
			}
			if (!dictionary.ContainsKey(dicTouchData[key].id))
			{
				NPCData nPCData = new NPCData();
				nPCData.attribute = -1;
				nPCData.name = dicTouchData[key].name;
				nPCData.avatarName = dicTouchData[key].avatarData;
				nPCData.touchId = dicTouchData[key].id;
				dictionary[dicTouchData[key].id] = nPCData;
				nPCData.InitTouchNpcPos();
				flag = true;
			}
			else if (dicTouchData[key].id == 1200009953)
			{
				if (dictionary[dicTouchData[key].id].mapBufferList == null)
				{
					dictionary[dicTouchData[key].id].mapBufferList = new Dictionary<string, long>();
				}
				List<MyTaskData> list = (from a in Singleton<GDataManager>.Instance.playerData.GetListDidTask()
					where a.taskId == 200009905
					select a).ToList();
				if (list != null && list.Count > 0 && !dictionary[dicTouchData[key].id].mapBufferList.ContainsKey("10024"))
				{
					dictionary[dicTouchData[key].id].mapBufferList["10024"] = -1L;
				}
			}
		}
		if (flag)
		{
			GoSetAllJqNpcData();
		}
	}

	public int GenNpcId(int tempId)
	{
		if (m_allNpcData != null && !m_allNpcData.ContainsKey(tempId))
		{
			return tempId;
		}
		while (m_allNpcData != null && m_allNpcData.ContainsKey(tempId))
		{
			tempId++;
		}
		return tempId;
	}

	public void GoSetAllJqNpcData(bool changeZb = false)
	{
		StartCoroutine(SetAllJqNpcDataLoad(changeZb));
	}

	private IEnumerator SetAllJqNpcDataLoad(bool changeZb = false)
	{
		while (!m_jqNpcState)
		{
			yield return null;
		}
		StartCoroutine(SetAllJqNpcData(changeZb));
	}

	public void InitSjNpcFromTouch()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (!playerData.isSandBoxMode || Singleton<GDataManager>.Instance.playerData.m_nPCDataDic == null)
		{
			return;
		}
		List<NPCData> list = new List<NPCData>();
		Dictionary<int, MonsterData> monsterDataList = Singleton<GDataManager>.Instance.GetMonsterDataList(playerData.gameLv);
		List<int> list2 = new List<int>();
		foreach (int key in dicWuxueData.Keys)
		{
			list2.Add(dicWuxueData[key].id);
		}
		Dictionary<int, TouchData> dicNpcFromTouchData_sandbox = Singleton<GDataManager>.Instance.dicNpcFromTouchData_sandbox;
		Dictionary<int, TouchData> dicTouchData_normal = Singleton<GDataManager>.Instance.dicTouchData_normal;
		foreach (TouchData item in dicNpcFromTouchData_sandbox.Values)
		{
			if (Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values.Any((NPCData d) => d.idFromTouch == item.id) || Singleton<GDataManager>.Instance.playerData.m_DeadNpcDataDic.Values.Any((NPCData d) => d.idFromTouch == item.id))
			{
				continue;
			}
			if (Singleton<GDataManager>.Instance.dicTouchData.ContainsKey(item.id))
			{
				Debug.LogError($"touch npc:{item.id}同时存在剧情和开放世界!");
				continue;
			}
			MonsterData monsterData = new MonsterData();
			foreach (MonsterData value3 in monsterDataList.Values)
			{
				if (value3.model == item.id.ToString())
				{
					monsterData = value3;
					break;
				}
			}
			if (monsterData != null)
			{
				dicTouchData_normal.TryGetValue(item.id, out var value);
				NPCData nPCData = new NPCData();
				nPCData.name = ((value != null) ? value.name : item.name);
				nPCData.avatarName = item.avatarData;
				nPCData.touchId = item.id;
				SetJqNpcData(nPCData, playerData, list2, monsterData);
				List<TouchShowCondition> listTouchShowCondition = item.GetListTouchShowCondition();
				if (listTouchShowCondition.Count > 0)
				{
					TouchShowCondition touchShowCondition = listTouchShowCondition[0];
					nPCData.birthplace = touchShowCondition.mapId;
					nPCData.point = new Point(touchShowCondition.x, touchShowCondition.y);
				}
				nPCData.touchId = 0;
				nPCData.idFromTouch = item.id;
				Singleton<NpcDataManager>.Instance.AddNpcData(nPCData);
				list.Add(nPCData);
			}
		}
		foreach (NPCData item3 in list)
		{
			Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			foreach (KeyValuePair<string, List<int>> item4 in item3.JiaoQing)
			{
				foreach (int item5 in item4.Value)
				{
					if (FunTool.GetNpcData(item5) == null)
					{
						if (!dictionary.TryGetValue(item4.Key, out var value2))
						{
							List<int> list3 = (dictionary[item4.Key] = new List<int>());
							value2 = list3;
						}
						value2.Add(item5);
					}
				}
			}
			foreach (KeyValuePair<string, List<int>> item6 in dictionary)
			{
				foreach (int item7 in item6.Value)
				{
					item3.RemoveJiaoQing(item6.Key, item7);
				}
			}
		}
		if (playerData.monsterZbSuijI != 1 || playerData.isWorldGenEnd)
		{
			return;
		}
		playerData.isWorldGenEnd = true;
		foreach (TouchData item2 in dicNpcFromTouchData_sandbox.Values)
		{
			NPCData npcData = FunTool.GetNpcData(item2.id);
			if (npcData != null)
			{
				MonsterData monsterData2 = monsterDataList.Values.FirstOrDefault((MonsterData d) => d.model == item2.id.ToString());
				if (monsterData2 != null)
				{
					SetJqNpcData(npcData, playerData, list2, monsterData2, isLinShi: true);
				}
			}
		}
	}

	private IEnumerator SetAllJqNpcData(bool changeZb = false)
	{
		m_jqNpcState = false;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, NPCData> touch = playerData.m_touch;
		Dictionary<int, MonsterData> monsterDataList = Singleton<GDataManager>.Instance.GetMonsterDataList(playerData.gameLv);
		List<int> list = new List<int>();
		foreach (int key in dicWuxueData.Keys)
		{
			list.Add(dicWuxueData[key].id);
		}
		if (touch != null)
		{
			foreach (int key2 in touch.Keys)
			{
				new MonsterData();
				MonsterData monsterData = null;
				foreach (int key3 in monsterDataList.Keys)
				{
					if (monsterDataList[key3].model == key2.ToString())
					{
						monsterData = monsterDataList[key3];
						break;
					}
				}
				if (monsterData != null)
				{
					SetJqNpcData(touch[key2], playerData, list, monsterData, isLinShi: false, 0, changeZb);
				}
			}
		}
		playerData.monsterZbSuijI = 1;
		m_jqNpcState = true;
		yield return null;
	}

	public NPCData SetJqNpcData(NPCData npcData, PlayerData player, List<int> wuXueList, MonsterData data, bool isLinShi = false, int battleAttribute = 0, bool changeZb = false)
	{
		if (npcData.onceInTeam == 1 && npcData.IsJuQing())
		{
			return npcData;
		}
		Dictionary<int, MonsterAddSxData> dicMonsterAddSxData = Singleton<GDataManager>.Instance.dicMonsterAddSxData;
		Dictionary<int, CollateralsData> collateralsDataDic = Singleton<GDataManager>.Instance.m_collateralsDataDic;
		if (player == null)
		{
			player = Singleton<GDataManager>.Instance.playerData;
		}
		if (data != null && data.境界 < 100)
		{
			npcData.attribute = math.clamp(npcData.attribute, 0, data.动态境界上限);
		}
		if (npcData.attribute != player.attribute || isLinShi)
		{
			bool flag = false;
			if (battleAttribute == 0)
			{
				if (data.境界 >= 100)
				{
					npcData.attribute = data.境界 - 100;
					flag = true;
				}
				else
				{
					npcData.attribute = player.attribute + data.境界;
					npcData.attribute = math.clamp(npcData.attribute, 1, data.动态境界上限);
				}
				if (!flag || npcData.attribute != 10 || data.Boss != 1)
				{
					int b = 7;
					Dictionary<int, MonsterLvData> dicMonsterLvData = Singleton<GDataManager>.Instance.dicMonsterLvData;
					if (dicMonsterLvData.ContainsKey(data.Boss + 1))
					{
						b = dicMonsterLvData[data.Boss + 1].等级上限;
					}
					npcData.attribute = math.clamp(npcData.attribute, 1, b);
				}
			}
			else
			{
				npcData.attribute = battleAttribute;
			}
			npcData.roleAttribute = new RoleAttributeData();
			if (StringTool.IsNoNullOrEmptyOrZero(data.buff组))
			{
				npcData.roleAttribute.bufferList = new List<int>();
				List<int> list = new List<int>();
				list = list.GetNumList(data.buff组, ';');
				npcData.roleAttribute.bufferList.AddRange(list);
			}
			int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[25].c1;
			if (data.加点方向 == 0)
			{
				AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(npcData.attribute);
				int num2 = 0;
				int[] array = new int[5];
				if (jingjieData != null)
				{
					num2 = jingjieData.attribute + num;
					for (int i = 0; i < 5; i++)
					{
						if (num2 > 0)
						{
							if (i == 4)
							{
								array[i] = num2;
							}
							else
							{
								array[i] = UnityEngine.Random.Range(1, num2 + 1);
								num2 -= array[i];
							}
						}
						array[i] = ((array[i] > 0) ? array[i] : 0);
					}
					npcData.roleAttribute.attributeWl = array[0];
					npcData.roleAttribute.attributeJg = array[1];
					npcData.roleAttribute.attributeSf = array[2];
					npcData.roleAttribute.attributeNx = array[3];
					npcData.roleAttribute.attributeWx = array[4];
				}
			}
			else
			{
				foreach (int key in dicMonsterAddSxData.Keys)
				{
					if (key == data.加点方向)
					{
						AttributeData jingjieData2 = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(npcData.attribute);
						int num3 = 0;
						int num4 = 0;
						int num5 = 0;
						int num6 = 0;
						int num7 = 0;
						int num8 = 0;
						if (jingjieData2 != null)
						{
							num3 = jingjieData2.attribute;
						}
						int num9 = 0;
						num9 = ((dicMonsterAddSxData[key].wlMin != dicMonsterAddSxData[key].wlMax) ? UnityEngine.Random.Range((int)(dicMonsterAddSxData[key].wlMin * 100f), (int)(dicMonsterAddSxData[key].wlMax * 100f)) : ((int)(dicMonsterAddSxData[key].wlMin * 100f)));
						num4 = (int)((float)num9 * 0.01f * (float)num + 0.5f);
						int num10 = (int)((float)num9 * 0.01f * (float)num3 + 0.5f);
						npcData.roleAttribute.attributeWl = num10 + num4;
						int num11 = 0;
						num11 = ((dicMonsterAddSxData[key].jgMin != dicMonsterAddSxData[key].jgMax) ? UnityEngine.Random.Range((int)(dicMonsterAddSxData[key].jgMin * 100f), (int)(dicMonsterAddSxData[key].jgMax * 100f)) : ((int)(dicMonsterAddSxData[key].jgMin * 100f)));
						num5 = (int)((float)num11 * 0.01f * (float)num + 0.5f);
						int num12 = (int)((float)num11 * 0.01f * (float)num3 + 0.5f);
						npcData.roleAttribute.attributeJg = num12 + num5;
						int num13 = 0;
						num13 = ((dicMonsterAddSxData[key].sfMin != dicMonsterAddSxData[key].sfMxn) ? UnityEngine.Random.Range((int)(dicMonsterAddSxData[key].sfMin * 100f), (int)(dicMonsterAddSxData[key].sfMxn * 100f)) : ((int)(dicMonsterAddSxData[key].sfMin * 100f)));
						num6 = (int)((float)num13 * 0.01f * (float)num + 0.5f);
						int num14 = (int)((float)num13 * 0.01f * (float)num3 + 0.5f);
						npcData.roleAttribute.attributeSf = num14 + num6;
						int num15 = 0;
						num15 = ((dicMonsterAddSxData[key].nxMin != dicMonsterAddSxData[key].nxMax) ? UnityEngine.Random.Range((int)(dicMonsterAddSxData[key].nxMin * 100f), (int)(dicMonsterAddSxData[key].nxMax * 100f)) : ((int)(dicMonsterAddSxData[key].nxMin * 100f)));
						num7 = (int)((float)num15 * 0.01f * (float)num + 0.5f);
						int num16 = (int)((float)num15 * 0.01f * (float)num3 + 0.5f);
						npcData.roleAttribute.attributeNx = num16 + num7;
						int num17 = num - num4 - num5 - num6 - num7 - num8;
						int num18 = num3 - num10 - num12 - num14 - num16;
						num18 = ((num18 > 0) ? num18 : 0);
						num17 = ((num17 > 0) ? num17 : 0);
						npcData.roleAttribute.attributeWx = num18 + num17;
						break;
					}
				}
			}
			if (npcData.m_aptitudeNameData == null && data.武学造诣 != "0")
			{
				SetNpcZzData(npcData, data.武学造诣);
			}
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			if (data.装备 != null && data.装备 != "0")
			{
				data.装备 = data.装备.Replace("\n", "");
				data.装备 = data.装备.Replace("\\n", "");
				list2 = list2.GetNumList(data.装备, ';');
				if (!string.IsNullOrEmpty(data.装备掉落概率))
				{
					list3 = list2.GetNumList(data.装备掉落概率, ';', hasZero: true);
				}
			}
			npcData.listMyEuipData = new List<MyEuipData>();
			npcData.listEquip = new Dictionary<int, MyEuipData>();
			npcData.listDiaoEquip = new Dictionary<int, int>();
			if (!data.应用武功.IsNullOrZero() && !data.应用武学招式.IsNullOrZero())
			{
				data.应用武学招式 = data.应用武学招式.ReplaceLineBreaks();
				npcData.JQNPCLearnWugong(data.应用武功, data.应用武学招式.ToStringList(';'));
			}
			else
			{
				npcData.JQNPCLearnWugong(data.应用武功, null);
			}
			Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
			int num19 = 0;
			if (npcData.m_myWxSkillList == null)
			{
				npcData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
			}
			foreach (KeyValuePair<int, Dictionary<int, string>> myWxSkill in npcData.m_myWxSkillList)
			{
				num19 = dicBattleWuxueToSkillData[myWxSkill.Key].attackType;
			}
			for (int j = 0; j < list2.Count; j++)
			{
				int num20 = 0;
				num20 = ((!StringTool.IsNoNullOrEmptyOrZero(data.是否固定装备) || !data.是否固定装备.Contains("1")) ? (list2[j] + npcData.attribute + data.更换装备规则) : list2[j]);
				if (num20 == 0)
				{
					continue;
				}
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(num20);
				if (gEquipData == null || gEquipData.开放世界开放 == 0)
				{
					for (int k = 1; k < 10; k++)
					{
						num20--;
						gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(num20);
						if (gEquipData != null && gEquipData.开放世界开放 != 0)
						{
							break;
						}
					}
				}
				if (gEquipData == null)
				{
					num20 = list2[j];
					gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(num20);
				}
				if (changeZb && player.monsterZbSuijI == 1)
				{
					gEquipData = null;
				}
				if (gEquipData == null)
				{
					continue;
				}
				int equipTypeNew = (int)gEquipData.GetEquipTypeNew();
				if (!(npcData.listEquip.ContainsKey(equipTypeNew) && npcData.listEquip[equipTypeNew] != null && flag))
				{
					MyEuipData myEuipData = new MyEuipData();
					myEuipData.quipId = num20;
					MyEuipData myEuipData2 = new MyEuipData();
					if (data.装备品质范围 == 0)
					{
						myEuipData2 = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(myEuipData, npcData.attribute, 0, num19);
					}
					else
					{
						int monsterQuality = Singleton<GDataManager>.Instance.GetMonsterQuality(data.装备品质范围);
						UIRoleAttributeDataManager uIRoleAttributeDataManager = Singleton<UIRoleAttributeDataManager>.Instance;
						int attribute = npcData.attribute;
						int attackType = num19;
						myEuipData2 = uIRoleAttributeDataManager.GetEuipDAttributeBaseData(myEuipData, attribute, monsterQuality, attackType);
					}
					myEuipData.quality = myEuipData2.quality;
					myEuipData.guid = MyEuipData.GetNewGuid();
					myEuipData.addAtributeZhu = myEuipData2.addAtributeZhu;
					myEuipData.addAtributeFu = myEuipData2.addAtributeFu;
					myEuipData.addAtributeFuShow = myEuipData2.addAtributeFuShow;
					myEuipData.zhuShuXingType = myEuipData2.zhuShuXingType;
					npcData.listEquip[equipTypeNew] = myEuipData;
					if (list3.Count > j)
					{
						npcData.listDiaoEquip[equipTypeNew] = list3[j];
					}
					else
					{
						npcData.listDiaoEquip[equipTypeNew] = 0;
					}
				}
			}
			npcData.battleAI = data.战斗智力;
			npcData.atkDesire = data.攻击欲望;
			npcData.skinAnimal = data.动物皮肤;
			npcData.moveTime = data.游走时间;
			npcData.gedangDesire = data.格挡欲望;
			npcData.shanbiDesire = data.闪避欲望;
			npcData.tanfanDesire = data.弹反欲望;
			npcData.battleHeader = data.战斗头像;
			if (!data.应用通用招式.IsNullOrZero())
			{
				data.应用通用招式 = data.应用通用招式.ReplaceLineBreaks();
				int mySkill = 0;
				Dictionary<int, string> skillZsByMonster = GetSkillZsByMonster(npcData, wuXueList, mySkill, data.应用通用招式, isTongYong: true);
				foreach (int key2 in skillZsByMonster.Keys)
				{
					switch (key2)
					{
					case 3:
						npcData.m_tongyongR = skillZsByMonster[key2];
						break;
					case 4:
						npcData.m_tongyongF = skillZsByMonster[key2];
						break;
					}
				}
			}
			if (!data.应用内功.IsNullOrZero() && !data.应用内功招式.IsNullOrZero())
			{
				data.应用内功招式 = data.应用内功招式.ReplaceLineBreaks();
				List<string> list4 = data.应用内功招式.ToStringList(';');
				int num21 = int.Parse(data.应用内功);
				npcData.m_myNxSkillList = new Dictionary<int, string>();
				GetSkillZsByMonster(npcData, wuXueList, num21, data.应用内功招式, isTongYong: false, isQingOrNei: true);
				if (list4 != null && list4.Count > 0)
				{
					npcData.m_myNxSkillList[num21] = list4[0];
				}
			}
			if (!data.应用轻功.IsNullOrZero() && !data.应用轻功招式.IsNullOrZero())
			{
				data.应用轻功招式 = data.应用轻功招式.ReplaceLineBreaks();
				List<string> list5 = data.应用轻功招式.ToStringList(';');
				int num22 = int.Parse(data.应用轻功);
				npcData.m_myQgSkillList = new Dictionary<int, string>();
				GetSkillZsByMonster(npcData, wuXueList, num22, data.应用轻功招式, isTongYong: false, isQingOrNei: true);
				if (list5 != null && list5.Count > 0)
				{
					npcData.m_myQgSkillList[num22] = list5[0];
				}
			}
			if (!data.应用轻击.IsNullOrZero())
			{
				List<string> list6 = data.应用轻击.ReplaceLineBreaks().ToStringList(';');
				if (list6 != null && list6.Count > 0)
				{
					foreach (string item in list6)
					{
						npcData.LearnQingjiZhaoshi(item);
					}
				}
			}
			if (!data.应用重击.IsNullOrZero())
			{
				List<string> list7 = data.应用重击.ReplaceLineBreaks().ToStringList(';');
				if (list7 != null && list7.Count > 0)
				{
					foreach (string item2 in list7)
					{
						npcData.LearnZhongjiZhaoshi(item2);
					}
				}
			}
			if (!data.应用格挡.IsNullOrZero())
			{
				List<string> list8 = data.应用格挡.ReplaceLineBreaks().ToStringList(';');
				if (list8 != null && list8.Count > 0)
				{
					for (int l = 0; l < list8.Count; l++)
					{
						npcData.LearnSanxueZhaoshi(list8[l], l == 0);
					}
				}
			}
			if (!data.应用闪避.IsNullOrZero())
			{
				List<string> list9 = data.应用闪避.ReplaceLineBreaks().ToStringList(';');
				if (list9 != null && list9.Count > 0)
				{
					for (int m = 0; m < list9.Count; m++)
					{
						npcData.LearnSanxueZhaoshi(list9[m], m == 0);
					}
				}
			}
			if (!data.应用纵跃.IsNullOrZero())
			{
				List<string> list10 = data.应用纵跃.ReplaceLineBreaks().ToStringList(';');
				if (list10 != null && list10.Count > 0)
				{
					for (int n = 0; n < list10.Count; n++)
					{
						npcData.LearnSanxueZhaoshi(list10[n], n == 0);
					}
				}
			}
			npcData.wqzy = new Dictionary<int, int>();
			for (int num23 = 0; num23 < 30; num23++)
			{
				npcData.wqzy[num23 + 1] = 0;
			}
			if (npcData.m_allOpenSkillList != null && data.武学造诣 != "0")
			{
				SetZaoyiData(npcData);
			}
			if (!data.应用心决.IsNullOrZero())
			{
				npcData.m_myXinJue = new Dictionary<int, int>();
				List<int> list11 = new List<int>();
				list11 = list11.GetNumList(data.应用心决, ';');
				for (int num24 = 0; num24 < list11.Count && num24 <= 2; num24++)
				{
					npcData.m_myXinJue[num24 + 1] = list11[num24];
				}
			}
			npcData.boss = data.Boss;
			npcData.acupointDataList = new List<int>();
			npcData.acupointDataShunList = new Dictionary<int, int>();
			foreach (int key3 in collateralsDataDic.Keys)
			{
				if (collateralsDataDic[key3].open <= npcData.attribute && key3 != 0)
				{
					string[] array2 = collateralsDataDic[key3].acupointId.Split(";");
					for (int num25 = 0; num25 < array2.Length; num25++)
					{
						int num26 = int.Parse(array2[num25]);
						npcData.acupointDataList.Add(num26);
						npcData.acupointDataShunList[num26] = 0;
					}
				}
			}
		}
		StoryNpcData value = null;
		Singleton<GDataManager>.Instance.dicStoryNpc.TryGetValue(npcData.touchId, out value);
		if (value != null)
		{
			npcData.sex = value.sex;
			TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(npcData.touchId);
			if (touchDataById != null && touchDataById.roleType == 2)
			{
				npcData.sex = 1;
			}
			npcData.age = value.age;
			npcData.lifeSpan = value.lifeSpan;
			npcData.good = value.kindness;
			npcData.evil = value.evil;
			npcData.satiety = value.satisfied;
			npcData.energy = value.energy;
			npcData.sect = value.sect;
			npcData.sectLv = value.sectLv;
			npcData.money = value.money;
			npcData.live = value.live;
			AssignStoryJiaoQing(npcData, value);
			npcData.like = new List<int>();
			if (!string.IsNullOrEmpty(value.likeList))
			{
				string[] array3 = value.likeList.Split(";");
				for (int attackType = 0; attackType < array3.Length; attackType++)
				{
					int.TryParse(array3[attackType], out var result);
					if (result == 0)
					{
						result = 1;
					}
					npcData.like.Add(result);
				}
			}
			npcData.hate = new List<int>();
			if (!string.IsNullOrEmpty(value.hateList))
			{
				string[] array3 = value.hateList.Split(";");
				for (int attackType = 0; attackType < array3.Length; attackType++)
				{
					int.TryParse(array3[attackType], out var result2);
					if (result2 == 0)
					{
						result2 = 1;
					}
					npcData.hate.Add(result2);
				}
			}
			if (!string.IsNullOrEmpty(value.itemList))
			{
				string[] array3 = value.itemList.Split(";");
				foreach (string text in array3)
				{
					if (!string.IsNullOrEmpty(text))
					{
						npcData.AddItem(int.Parse(text), 1);
					}
				}
			}
			else
			{
				npcData.itemList = new Dictionary<int, int>();
			}
			AssignXingLByConfig(npcData);
			npcData.characteristicNew = new List<int>(value.characteristic.ToIntList(';'));
		}
		return npcData;
	}

	public void AssignStoryJiaoQing(NPCData npcData, StoryNpcData storyData)
	{
		if (storyData.fId != 0)
		{
			npcData.AddJiaoQing("FuMu", storyData.fId);
		}
		if (storyData.mId != 0)
		{
			npcData.AddJiaoQing("FuMu", storyData.mId);
		}
		if (storyData.teacherId != 0)
		{
			npcData.AddJiaoQing("ShiFu", storyData.teacherId);
		}
		if (storyData.mateId != 0)
		{
			npcData.AddJiaoQing("PeiOu", storyData.mateId);
		}
		if (StringTool.IsNoNullOrEmptyOrZero(storyData.apprenticeId))
		{
			string[] array = storyData.apprenticeId.Split(";");
			foreach (string s in array)
			{
				npcData.AddJiaoQing("TuDi", int.Parse(s));
			}
		}
		if (StringTool.IsNoNullOrEmptyOrZero(storyData.kidsId))
		{
			string[] array = storyData.kidsId.Split(";");
			foreach (string s2 in array)
			{
				npcData.AddJiaoQing("ZiNv", int.Parse(s2));
			}
		}
		if (StringTool.IsNoNullOrEmptyOrZero(storyData.siblingsId))
		{
			string[] array = storyData.siblingsId.Split(";");
			foreach (string s3 in array)
			{
				npcData.AddJiaoQing("TongHuai", int.Parse(s3));
			}
		}
		if (StringTool.IsNoNullOrEmptyOrZero(storyData.spouseId))
		{
			string[] array = storyData.spouseId.Split(";");
			foreach (string s4 in array)
			{
				npcData.AddJiaoQing("JuanLv", int.Parse(s4));
			}
		}
		if (StringTool.IsNoNullOrEmptyOrZero(storyData.partnerId))
		{
			string[] array = storyData.partnerId.Split(";");
			foreach (string s5 in array)
			{
				npcData.AddJiaoQing("JinLan", int.Parse(s5));
			}
		}
		if (StringTool.IsNoNullOrEmptyOrZero(storyData.enemyId))
		{
			string[] array = storyData.enemyId.Split(";");
			foreach (string s6 in array)
			{
				npcData.AddJiaoQing("ChouDi", int.Parse(s6));
			}
		}
	}

	public void SetZaoyiData(NPCData npcData)
	{
	}

	public void SetNpcZzData(NPCData npcData, string str)
	{
		if (npcData.touchId == 1200001063)
		{
			DeBugHelper.LogError("ddddddddddddddddddddddddddddddd");
		}
		npcData.m_aptitudeNameData = new List<string>();
		npcData.m_aptitudeData = new List<float>();
		npcData.m_chengWeiNowData = new List<string>();
		npcData.m_colorNowData = new List<string>();
		string connect = "";
		string connect2 = "";
		string connect3 = "";
		string connect4 = "";
		Dictionary<int, AptitudeData> dicAptitudeData = Singleton<GDataManager>.Instance.dicAptitudeData;
		int num = 0;
		foreach (int key in dicAptitudeData.Keys)
		{
			npcData.m_aptitudeNameData.Add(dicAptitudeData[key].name);
			npcData.m_chengWeiNowData.Add("0");
			npcData.m_colorNowData.Add("0");
			num++;
			if (num == 1)
			{
				connect = dicAptitudeData[key].suiji;
				connect2 = dicAptitudeData[key].gaiLi;
				connect3 = ((!WordManager.Singleton.Open) ? dicAptitudeData[key].chengWei : dicAptitudeData[key].chengWei2);
				connect4 = dicAptitudeData[key].color;
			}
		}
		List<string> list = new List<string>();
		list = list.GetNumList(connect, ';');
		new List<int>().GetNumList(connect2, ';');
		List<string> list2 = new List<string>();
		list2 = list2.GetNumList(connect3, ';');
		List<string> list3 = new List<string>();
		list3 = list3.GetNumList(connect4, ';');
		int num2 = 0;
		int num3 = 0;
		if (list.Count > 1)
		{
			List<int> numList = new List<int>().GetNumList(list[list.Count - 1], ',');
			num2 = numList[0];
			num3 = numList[1];
		}
		List<string> list4 = new List<string>();
		List<float> list5 = new List<float>();
		if (str != null && str != "0")
		{
			str = str.Replace("\n", "");
			str = str.Replace("\\n", "");
			list4 = list4.GetNumList(str, ';');
			for (int i = 0; i < list4.Count; i++)
			{
				List<float> list6 = new List<float>();
				list6 = list6.GetNumList(list4[i], ',');
				if (list6.Count >= 2)
				{
					list5.Add(list6[1]);
					if (list6[1] >= (float)num2 * 0.1f && list6[1] <= (float)num3 * 0.1f)
					{
						continue;
					}
					for (int j = 0; j < list.Count; j++)
					{
						List<int> list7 = new List<int>();
						list7 = list7.GetNumList(list[j], ',');
						if (list7.Count >= 2 && list6[1] >= (float)list7[0] * 0.1f && list6[1] <= (float)list7[1] * 0.1f)
						{
							npcData.m_chengWeiNowData[i] = list2[j];
							npcData.m_colorNowData[i] = list3[j];
							break;
						}
					}
				}
				else
				{
					list5.Add(0f);
				}
			}
		}
		npcData.m_aptitudeData.AddRange(list5);
	}

	public List<int> GetWuXueList()
	{
		List<int> list = new List<int>();
		foreach (int key in dicWuxueData.Keys)
		{
			list.Add(dicWuxueData[key].id);
		}
		return list;
	}

	public NPCData GetBattleNpcData(int attribute, int wuxue = 0, string name = "", int sex = 1, string avatar = "", int bAl = 0)
	{
		NPCData nPCData = new NPCData();
		nPCData.attribute = attribute;
		List<int> list = new List<int>();
		foreach (int key in dicWuxueData.Keys)
		{
			if (!string.IsNullOrEmpty(dicWuxueData[key].weapon))
			{
				list.Add(dicWuxueData[key].id);
			}
		}
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		if (nPCData.m_myWxSkillList == null)
		{
			nPCData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
		}
		if (wuxue == 0)
		{
			int zhudDongSuiJiSkill = GetZhudDongSuiJiSkill();
			nPCData.m_myWxSkillList[zhudDongSuiJiSkill] = GetSkillZsBySuiJi(nPCData, list, zhudDongSuiJiSkill);
			Dictionary<int, string> tySkillZsBySuiJi = GetTySkillZsBySuiJi(dicBattleWuxueToSkillData[zhudDongSuiJiSkill]);
			foreach (int key2 in tySkillZsBySuiJi.Keys)
			{
				switch (key2)
				{
				case 1:
					nPCData.m_tongyongR = tySkillZsBySuiJi[key2];
					break;
				case 2:
					nPCData.m_tongyongF = tySkillZsBySuiJi[key2];
					break;
				}
			}
		}
		else
		{
			nPCData.m_myWxSkillList[wuxue] = GetSkillZsBySuiJi(nPCData, list, wuxue);
			Dictionary<int, string> tySkillZsBySuiJi2 = GetTySkillZsBySuiJi(dicBattleWuxueToSkillData[wuxue]);
			foreach (int key3 in tySkillZsBySuiJi2.Keys)
			{
				switch (key3)
				{
				case 1:
					nPCData.m_tongyongR = tySkillZsBySuiJi2[key3];
					break;
				case 2:
					nPCData.m_tongyongF = tySkillZsBySuiJi2[key3];
					break;
				}
			}
		}
		nPCData.sex = sex;
		if (string.IsNullOrEmpty(name))
		{
			(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(sex == 1);
			nPCData.name = aRangeName.Item1 + aRangeName.Item2;
		}
		else
		{
			nPCData.name = name;
		}
		if (string.IsNullOrEmpty(avatar))
		{
			nPCData.avatarName = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(sex);
		}
		else
		{
			nPCData.avatarName = avatar;
		}
		if (bAl == 0)
		{
			nPCData.battleAI = UnityEngine.Random.Range(1, 100);
			nPCData.atkDesire = UnityEngine.Random.Range(1, 100);
			nPCData.moveTime = UnityEngine.Random.Range(1, 100);
		}
		else
		{
			nPCData.battleAI = bAl;
		}
		return nPCData;
	}

	private int GetZhudDongSuiJiSkill()
	{
		List<int> list = new List<int>();
		foreach (int key in dicWuxueData.Keys)
		{
			if (!string.IsNullOrEmpty(dicWuxueData[key].weapon))
			{
				list.Add(dicWuxueData[key].id);
			}
		}
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		int num = 0;
		if (true)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			num = list[index];
			if (dicBattleWuxueToSkillData[num].weapon != "7")
			{
				_ = dicBattleWuxueToSkillData[num].weapon != "8";
			}
		}
		return num;
	}

	private Dictionary<int, string> GetSkillZsByMonster(NPCData npc, List<int> wuXueList, int mySkill, string zsList, bool isTongYong = false, bool isQingOrNei = false)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<string> list = new List<string>();
		list = list.GetNumList(zsList, ';');
		int num = (isTongYong ? 3 : 0);
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		if (npc.m_allOpenSkillList == null)
		{
			npc.m_allOpenSkillList = new List<string>();
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (!dicBattleSkillData.ContainsKey(list[i]) || (!playerData.isSandBoxMode && playerData.attribute < dicBattleSkillData[list[i]].attribute))
			{
				continue;
			}
			if (dicBattleSkillData[list[i]].ActiveType == BattleSkillActiveType.主动)
			{
				dictionary[num] = list[i];
				num++;
				if (isTongYong)
				{
					num = ((num > 4) ? 3 : num);
				}
				else if (isQingOrNei)
				{
					dictionary[0] = list[i];
				}
				else
				{
					num = ((num <= 2) ? num : 0);
				}
			}
			else if (dicBattleSkillData[list[i]].ActiveType == BattleSkillActiveType.被动)
			{
				list3.Add(list[i]);
				npc.m_allOpenSkillList.Add(list[i]);
			}
			if (!isTongYong)
			{
				list2.Add(list[i]);
				npc.m_allOpenSkillList.Add(list[i]);
			}
		}
		if (npc.m_allSkillList == null)
		{
			npc.m_allSkillList = new Dictionary<int, List<string>>();
		}
		if (npc.m_allOnSkillList == null)
		{
			npc.m_allOnSkillList = new List<string>();
		}
		npc.m_allOnSkillList.AddRange(list3);
		npc.m_allSkillList[mySkill] = list2;
		return dictionary;
	}

	private Dictionary<int, string> GetSkillZsBySuiJi(NPCData npc, List<int> wuXueList, int mySkill)
	{
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		List<string> list = new List<string>();
		string childIds = dicWuxueData[mySkill].childIds;
		string[] array = childIds.Split(';');
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int i = 0; i < array.Length; i++)
		{
			if (dicBattleSkillData.ContainsKey(array[i]))
			{
				if (dicBattleSkillData[array[i]].attribute > npc.attribute)
				{
					break;
				}
				string text = array[i];
				if (string.IsNullOrEmpty(text) || !dicWuxueItemData.ContainsKey(text))
				{
					Debug.LogError("招式名称有误!=" + childIds);
				}
				else if (dicWuxueItemData[text].ActiveType.Contains("主动"))
				{
					list.Add(text);
				}
			}
		}
		if (list.Count > 3)
		{
			List<int> randomNumberList = GetRandomNumberList(0, list.Count, 3);
			for (int j = 0; j < randomNumberList.Count; j++)
			{
				dictionary[j + 1] = list[randomNumberList[j]];
			}
		}
		else
		{
			for (int k = 1; k < list.Count + 1; k++)
			{
				dictionary[k] = list[k - 1];
			}
		}
		return dictionary;
	}

	private string GetSkillZsByQingGong(NPCData npc, List<int> wuXueList, int mySkill)
	{
		List<string> list = new List<string>();
		string childIds = dicWuxueData[mySkill].childIds;
		string[] array = childIds.Split(';');
		for (int i = 0; i < array.Length && i <= npc.attribute; i++)
		{
			string text = array[i];
			if (string.IsNullOrEmpty(text) || !dicWuxueItemData.ContainsKey(text))
			{
				Debug.LogError("招式名称有误!=" + childIds);
			}
			else if (dicWuxueItemData[text].IsActiveType())
			{
				list.Add(text);
			}
		}
		if (list.Count >= 1)
		{
			return list[0];
		}
		return null;
	}

	private Dictionary<int, string> GetTySkillZsBySuiJi(BattleWuxueToSkillData wuXueData)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		string[] array = wuXueData.NomalSkill.Split(';');
		if (array.Length > 2)
		{
			List<int> randomNumberList = GetRandomNumberList(0, array.Length, 2);
			for (int i = 0; i < randomNumberList.Count; i++)
			{
				dictionary[i + 1] = array[randomNumberList[i]];
			}
		}
		else
		{
			for (int j = 1; j < array.Length + 1; j++)
			{
				dictionary[j] = array[j - 1];
			}
		}
		return dictionary;
	}

	public void SetAttributeData(NPCData npcData, int style, int nums)
	{
		if (npcData.roleAttribute == null)
		{
			npcData.roleAttribute = new RoleAttributeData();
		}
		switch (style)
		{
		case 1:
			npcData.attributeWl = nums;
			npcData.roleAttribute.attributeWl += nums;
			break;
		case 2:
			npcData.attributeSf = nums;
			npcData.roleAttribute.attributeSf += nums;
			break;
		case 3:
			npcData.attributeJg = nums;
			npcData.roleAttribute.attributeJg += nums;
			break;
		case 4:
			npcData.attributeNx = nums;
			npcData.roleAttribute.attributeNx += nums;
			break;
		case 5:
			npcData.attributeWx = nums;
			npcData.roleAttribute.attributeWx += nums;
			break;
		}
	}

	public void SetAttributeDataStart(NPCData npcData, int style, int nums)
	{
		switch (style)
		{
		case 1:
			npcData.attributeWl_Start += nums;
			break;
		case 2:
			npcData.attributeSf_Start += nums;
			break;
		case 3:
			npcData.attributeJg_Start += nums;
			break;
		case 4:
			npcData.attributeNx_Start += nums;
			break;
		case 5:
			npcData.attributeWx_Start += nums;
			break;
		}
	}

	public List<int> GetRandomNumberList(int beginNum, int endNum, int getCount)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = beginNum; i <= endNum; i++)
		{
			list2.Add(i);
		}
		int count = list2.Count;
		int num = 0;
		int num2 = count;
		int num3 = 0;
		for (int j = 0; j < getCount; j++)
		{
			num = UnityEngine.Random.Range(0, num2);
			if (list2.Count <= num)
			{
				DeBugHelper.Log($"随机数量不对===beginNum:{beginNum},endNum:{endNum},getCount:{getCount}");
				return list;
			}
			list.Add(list2[num]);
			if (num != num2 - 1)
			{
				num3 = list2[num];
				list2[num] = list2[num2 - 1];
				list2[num2 - 1] = num3;
			}
			num2--;
			if (num2 <= 0)
			{
				break;
			}
		}
		return list;
	}

	public NPCData GetNpcData(int npcId)
	{
		m_allNpcData.TryGetValue(npcId, out var value);
		return value;
	}

	public NPCData GetNpcDataByTemporarily(NpcTempData npcData)
	{
		NPCData nPCData = new NPCData();
		nPCData.attribute = npcData.attribute;
		nPCData.sex = npcData.sex;
		nPCData.name = npcData.name;
		nPCData.birthplace = npcData.map;
		nPCData.hometownId = npcData.map;
		nPCData.point = new Point(npcData.point.X, npcData.point.Y);
		nPCData.hometownPoint = nPCData.point;
		nPCData.avatarName = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(nPCData.sex);
		nPCData.id = npcData.id;
		if (npcData.outfitValue != null)
		{
			foreach (KeyValuePair<CreateRoleBodyDataStyle, int> item in npcData.outfitValue)
			{
				nPCData.avatarName = Singleton<CreateRoleDataManager>.Instance.ReplaceAvatar(nPCData.avatarName, item.Key, item.Value);
			}
		}
		SetNpcChuSheng(nPCData);
		SetNpcBattleAI(nPCData);
		SetSuiJiNpcShuXing(nPCData, isLinShiNpc: true);
		SetNpcUpZb(nPCData);
		SetNpcJm(nPCData);
		AssignSkillItem(nPCData);
		AssignXingL(nPCData);
		return nPCData;
	}

	public void UpdateNpcAttribute(NPCData npcData, int attribute)
	{
		if (npcData != null && npcData.attribute != attribute)
		{
			npcData.attribute = attribute;
			SetNpcBattleAI(npcData);
			SetSuiJiNpcShuXing(npcData);
			SetNpcUpZb(npcData);
			SetNpcJm(npcData);
		}
	}
}
