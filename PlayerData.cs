using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using GProject;
using GProject.Data;
using IEvent;
using Manager;
using Newtonsoft.Json;
using Steamworks;
using UnityEngine;
using WorldEvolution.Brothel.Data;
using XNode;

[Serializable]
public class PlayerData : IJiaoQingable, IMotionable, IPregnable, IWuXue_Zz
{
	public int m_isFirstGoGame;

	private string _name;

	[Obsolete("旧版绑架数据, 新版数据见 m_captureGlobalData")]
	public List<int> kidnaps;

	private Dictionary<int, bool> _dicOnceOwnedItem;

	private Dictionary<int, MonsterData> dicBattlePartner;

	private WuxueLevelData levelData;

	private MyWuxueData myWuxueData;

	private PartnerBattleAttributeType partnerBattleAttributeType;

	private List<WuxueItemData> listWuxueItemData;

	private WuxueItemData wuxueItemData;

	private Dictionary<PartnerBattleAttributeType, string> dicBattleAttributeType;

	private string tempStr;

	private int addNum;

	private int tempNum;

	private Dictionary<int, PartnerAttribute> dicPartnerAttributeTemp;

	private int second;

	private int totalSecond;

	private bool onBattle;

	private bool changeMapTouch;

	private List<TouchObjPos> listTouchObjPos;

	public int depotId = -1;

	public Dictionary<int, List<MyEuipData>> depotEuipDataDic;

	public Dictionary<int, List<MyItemData>> depotItemDataDic;

	public WulinModel WulinModel;

	public bool giveDLCItems;

	public List<int> extraEvolutMotionNpc = new List<int>();

	public Dictionary<int, bool> m_auxiliaryState;

	public List<GangGroup> gangGroups;

	public List<GangAttackAgentInfo> attackPlayerGangAgents = new List<GangAttackAgentInfo>();

	public long attackPlayerGangAgentCdTime;

	public long lastFullnessReduceTime;

	public long lastHungerReduceSpTime;

	public string m_version { get; set; }

	public string m_createrVersion { get; set; }

	public int level { get; set; }

	public string firstName { get; set; }

	public string lastName { get; set; }

	public string avatar { get; set; }

	public string avatarData { get; set; }

	public string avatarArchiveData { get; set; }

	public List<int> m_myTfList { get; set; } = new List<int>();

	public int surplusAttributeNum { get; set; }

	public int attributeWl_Start { get; set; }

	public int attributeWl_Other { get; set; }

	public int attributeWl_AllTime { get; set; }

	public int attributeSf_Start { get; set; }

	public int attributeSf_Other { get; set; }

	public int attributeSf_AllTime { get; set; }

	public int attributeJg_Start { get; set; }

	public int attributeJg_Other { get; set; }

	public int attributeJg_AllTime { get; set; }

	public int attributeNx_Start { get; set; }

	public int attributeNx_Other { get; set; }

	public int attributeNx_AllTime { get; set; }

	public int attributeWx_Start { get; set; }

	public int attributeWx_Other { get; set; }

	public int attributeWx_AllTime { get; set; }

	public int lichang { get; set; }

	public int day { get; set; }

	public int sjNpcOver { get; set; }

	public int jqNpcOver { get; set; }

	public int jqNpcSkill { get; set; }

	public int npcNum { get; set; }

	public int pregnancyTime { get; set; } = 1;

	public int teamCount { get; set; }

	public int npcGrowTimeOption { get; set; } = 1;

	public int gameLv { get; set; }

	public int attribute { get; set; }

	public int sect { get; set; }

	public long lastJoinSectTime { get; set; }

	public int sectLv { get; set; }

	public int gang { get; set; }

	public int gangLv { get; set; }

	[JsonIgnore]
	public bool IsGangRuler => gangLv == 1;

	public int chaseGang { get; set; }

	public long gangCoin { get; set; }

	public List<int> houseIdList { get; set; }

	public int ager { get; set; }

	public int span { get; set; }

	public int prestige { get; set; }

	public int friends { get; set; }

	public int friendsSan { get; set; }

	public int friendsEr { get; set; }

	public int baoShi { get; set; }

	public int WxNum { get; set; }

	public Dictionary<int, int> MiJuanDic { get; set; }

	public int MiJuanCaoWei { get; set; }

	public Dictionary<int, bool> HeTuCaoWei { get; set; }

	public Dictionary<int, int> HeTuCaoWeiZb { get; set; }

	public Dictionary<int, bool> LuoshuCaoWei { get; set; }

	public Dictionary<int, int> LuoshuCaoWeiZb { get; set; }

	public int MiJuanWuXingZhi { get; set; }

	public Dictionary<int, int> wqzy { get; set; }

	public RoleAttributeData startRoleAttribute { get; set; }

	public RoleAttributeData roleAttribute { get; set; }

	public Dictionary<int, MyEuipData> myEuipList { get; set; }

	public Dictionary<int, HashSet<string>> dicMapOpenLightName { get; set; }

	public Dictionary<int, HashSet<string>> dicMapCloseLightName { get; set; }

	public int yaoPinC { get; set; }

	public int yaoPinV { get; set; }

	public string des { get; set; }

	public long sliver { get; set; }

	public int gold { get; set; }

	public long sectcoin { get; set; }

	public long gameTime { get; set; }

	public List<int> acupointDataList { get; set; }

	public Dictionary<int, int> acupointDataShunList { get; set; }

	public List<int> acupointJlDataList { get; set; }

	public long xiuWei { get; set; }

	public int mapId { get; set; }

	public int posX { get; set; }

	public int posY { get; set; }

	public long saveTime { get; set; }

	public long taskLibUpdateTime { get; set; }

	public Dictionary<int, int> dicTaskLib { get; set; }

	public Dictionary<int, NPCData> m_nPCDataDic { get; set; }

	public Dictionary<int, NPCData> m_nPCFedDataDic { get; set; }

	public Dictionary<int, NPCData> m_touch { get; set; }

	public Dictionary<int, RuntimeGangData> m_allGangDataDic { get; set; }

	public Dictionary<int, AllSectData> m_allSectDataDic { get; set; }

	public Dictionary<int, List<int>> m_allMaleNameList { get; set; }

	public Dictionary<int, List<int>> m_allFeMaleNameList { get; set; }

	public Dictionary<int, int> m_gjOutList { get; set; }

	public Dictionary<int, int> m_fyOutList { get; set; }

	public Dictionary<int, int> m_qxsxList { get; set; }

	public Dictionary<int, int> m_mzList { get; set; }

	public Dictionary<int, int> m_sdList { get; set; }

	public Dictionary<int, int> m_sbList { get; set; }

	public Dictionary<int, int> m_tizzList { get; set; }

	public Dictionary<int, int> m_tihfList { get; set; }

	public Dictionary<int, int> m_njzzList { get; set; }

	public Dictionary<int, int> m_cszqList { get; set; }

	public Dictionary<int, int> m_baojiList { get; set; }

	public Dictionary<int, int> m_mbaoList { get; set; }

	public Dictionary<int, int> m_mqxhfList { get; set; }

	public Dictionary<int, int> m_zqsxfList { get; set; }

	public Dictionary<int, int> m_bjshfList { get; set; }

	public Dictionary<int, int> m_bjjmfList { get; set; }

	public Dictionary<int, int> m_xixuefList { get; set; }

	public Dictionary<int, int> m_fanshangfList { get; set; }

	public Dictionary<int, List<string>> m_allSkillList { get; set; }

	public List<string> m_allOnSkillList { get; set; }

	public Dictionary<int, List<string>> m_tongyongWuXue { get; set; }

	public Dictionary<int, string> m_myNxSkillList { get; set; }

	public Dictionary<int, string> m_myQgSkillList { get; set; }

	public Dictionary<int, Dictionary<int, string>> m_myWxSkillList { get; set; }

	[JsonIgnore]
	public string m_tongyongR
	{
		get
		{
			WeaponTypeSmall weaponTypeSmall = Singleton<PlayerDataManager>.Instance.GetWeaponTypeSmall();
			if (m_equipedTongshiByWeapon == null)
			{
				m_equipedTongshiByWeapon = new Dictionary<int, Dictionary<int, string>>();
				return "";
			}
			if (!m_equipedTongshiByWeapon.ContainsKey((int)weaponTypeSmall))
			{
				return "";
			}
			if (!m_equipedTongshiByWeapon[(int)weaponTypeSmall].ContainsKey(4))
			{
				return "";
			}
			return m_equipedTongshiByWeapon[(int)weaponTypeSmall][4];
		}
		set
		{
			AutoEquipTongshi(value);
		}
	}

	[JsonIgnore]
	public string m_tongyongF
	{
		get
		{
			WeaponTypeSmall weaponTypeSmall = Singleton<PlayerDataManager>.Instance.GetWeaponTypeSmall();
			if (m_equipedTongshiByWeapon == null)
			{
				m_equipedTongshiByWeapon = new Dictionary<int, Dictionary<int, string>>();
				return "";
			}
			if (!m_equipedTongshiByWeapon.ContainsKey((int)weaponTypeSmall))
			{
				return "";
			}
			if (!m_equipedTongshiByWeapon[(int)weaponTypeSmall].ContainsKey(5))
			{
				return "";
			}
			return m_equipedTongshiByWeapon[(int)weaponTypeSmall][5];
		}
		set
		{
			AutoEquipTongshi(value);
		}
	}

	public List<int> m_allXinJue { get; set; }

	public Dictionary<int, int> m_myXinJue { get; set; }

	public Dictionary<int, Dictionary<int, int>> m_equipXJOfWuxue { get; set; }

	public List<string> m_tongYongZhaoShi { get; set; }

	public Dictionary<int, Dictionary<int, string>> m_equipedTongshiByWeapon { get; set; }

	public List<string> m_sanxueLearned { get; set; }

	public List<string> m_sanxueEquip { get; set; }

	public Dictionary<int, List<string>> m_zhongjiLearned { get; set; }

	public Dictionary<int, string> m_zhongjiEquip { get; set; }

	public Dictionary<int, Dictionary<int, string>> m_allQingji { get; set; }

	public Dictionary<int, string> m_myQingji { get; set; }

	public List<string> m_listZhaoshiNew { get; set; }

	public Dictionary<int, string[]> m_allLift { get; set; }

	public Dictionary<int, Dictionary<int, int>> m_militaryAttacheData { get; set; }

	public Dictionary<int, long> m_militaryTime { get; set; }

	public Dictionary<int, Dictionary<int, int>> m_militarySy { get; set; }

	public Dictionary<int, int> m_allShopItemData { get; set; }

	public Dictionary<int, long> m_allShopUpDataTime { get; set; }

	public List<int> m_allMapId { get; set; }

	public Dictionary<int, Dictionary<string, bool>> m_allMapFrontImageShow { get; set; }

	public List<string> m_aptitudeNameData { get; set; }

	public List<float> m_aptitudeData { get; set; }

	public List<string> m_chengWeiNowData { get; set; }

	public List<string> m_colorNowData { get; set; }

	public Dictionary<int, List<LimitMapPos>> dicNoFlyMapPos { get; set; }

	public Dictionary<int, int> touchMoveMap { get; set; }

	public Dictionary<string, long> mapBufferList { get; set; }

	public Dictionary<int, MapBossData> mapBossList { get; set; }

	public Dictionary<int, NPCData> mapBossDataList { get; set; }

	public Dictionary<int, NPCData> mapBossDataLinShiList { get; set; }

	public Dictionary<int, List<TouchData>> addNewTouchData { get; set; }

	public Dictionary<ECookType, List<int>> dicCookBook { get; set; }

	public JiaoQingData m_jiaoQing { get; set; }

	public int relationship { get; set; }

	public List<int> kithKin { get; set; }

	public Dictionary<string, List<int>> JiaoQing { get; set; } = new Dictionary<string, List<int>>();

	public HashSet<long> setTaskClose { get; set; }

	public List<long> setTaskFail { get; set; }

	public List<long> setTaskDongJie { get; set; }

	public List<(int touchId, long time, List<int> listInt)> listChangeTouch { get; set; }

	public List<(long, long)> listTaskOpenOnTime { get; set; }

	public HashSet<int> setNPCDead { get; set; }

	public HashSet<int> setNPCKidnap { get; set; }

	public Dictionary<int, List<(ItemUseType, int, int)>> dicBoxAwards { get; set; }

	public Dictionary<int, List<BoxPointData>> dicMapBoxPointData { get; set; }

	public List<int> getMapBoxList { get; set; }

	public int getMapBoxNum { get; set; }

	public long lastRandomBoxRefreshTime { get; set; }

	public int YueLi { get; set; }

	public int JingYan { get; set; }

	public int SP { get; set; }

	public float BigWorldStrength { get; set; }

	public int HP { get; set; }

	public MyTime myTime { get; set; }

	public MyTaskData mainTask { get; set; }

	public List<MyTaskData> listDidTask { get; set; }

	public List<MyTaskData> listTraceTask { get; set; }

	public List<MyTaskData> listDoTask { get; set; }

	public List<MyEuipData> listMyEuipData { get; set; }

	public List<MyItemData> listMyItemData { get; set; }

	[JsonIgnore]
	public Dictionary<int, bool> dicOnceOwnedItem
	{
		get
		{
			if (_dicOnceOwnedItem == null)
			{
				_dicOnceOwnedItem = new Dictionary<int, bool>();
			}
			return _dicOnceOwnedItem;
		}
	}

	public List<MySorcery> listMySorcery { get; set; }

	public Dictionary<int, List<LimitMapPos>> dicLimitMapPos { get; set; }

	public List<MonsterData> listPartner { get; set; }

	public List<PartnerAttribute> listPartnerAttribute { get; set; }

	public List<MapBattleUpdate> listMapBattleUpdate { get; set; }

	public List<MapCollectUpdate> listMapCollectUpdate { get; set; }

	public Dictionary<int, List<int>> dicMapOpenPos { get; set; }

	public int teamId { get; set; }

	public List<int> listTeamIds { get; set; }

	public Dictionary<int, List<int>> dicTeam { get; set; }

	public Dictionary<int, SaveShopData> dicSaveShopData { get; set; }

	public List<int> listOnlyShopItem { get; set; }

	public Dictionary<int, TouchObjPos> dicSaveTouchObjPos { get; set; }

	public long moonthCardTime { get; set; }

	public long moonthCardUpdateTime { get; set; }

	public bool GuideHP { get; set; }

	public bool GuideLevelUP { get; set; }

	public bool GuideSkill { get; set; }

	public bool GuideAutoSkill { get; set; }

	public bool GuideAddHP { get; set; }

	public bool GuideEquipWeapon { get; set; }

	public bool GuideEquipWuxue { get; set; }

	public Dictionary<int, bool> dicAutoSkill { get; set; }

	public List<long> m_deathNpcTouchId { get; set; }

	public List<int> m_BeenMapIds { get; set; }

	public bool m_bTraceWudao { get; set; }

	public List<long> m_npcGoOpenWorldList { get; set; }

	public AlPrestigeData allPrestige { get; set; }

	public Dictionary<int, NPCData> m_NRoundNpcDataDic { get; set; }

	public Dictionary<int, NPCData> m_DeadNpcDataDic { get; set; } = new Dictionary<int, NPCData>();

	public Dictionary<int, long> lastBeatDungeonTimeStampDict { get; set; }

	public Dictionary<int, int> sectPrestige { get; set; }

	public GymsGlobalData m_gymsGlobalData { get; set; }

	public Dictionary<int, long> areaPrestigeDict { get; set; }

	public Dictionary<int, PigeonMsg> pigeonMsgDict { get; set; }

	[JsonIgnore]
	public int MSkinEquipID
	{
		get
		{
			if (!string.IsNullOrEmpty(avatarName))
			{
				_skinEquipID = Singleton<GDataManager>.Instance.GetSkinEquipID(sex, avatarName, CreateRoleBodyDataStyle.Clothes);
			}
			return _skinEquipID;
		}
		set
		{
			_skinEquipID = value;
		}
	}

	private int _skinEquipID { get; set; }

	public bool fullLengthShowState { get; set; } = true;

	public bool doNotDisturb { get; set; }

	public Dictionary<int, NPCData> m_allBattle { get; set; } = new Dictionary<int, NPCData>();

	public List<int> m_allMinJuan { get; set; }

	public Dictionary<int, Dictionary<int, bool>> m_sanCaiBookPosLockState { get; set; } = new Dictionary<int, Dictionary<int, bool>>();

	public Dictionary<int, Dictionary<int, int>> m_sanCaiBookData { get; set; } = new Dictionary<int, Dictionary<int, int>>();

	public List<long> taskLinShiShowList { get; set; }

	public Dictionary<int, int> m_gjOutNeiList { get; set; }

	public Dictionary<int, int> m_fyOutNeiList { get; set; }

	public CaptureGlobalData m_captureGlobalData { get; set; }

	public Dictionary<int, EscortCart> escortCartDict { get; set; }

	public Dictionary<int, long> lastGenEscortCartTimeStampDict { get; set; }

	public Dictionary<int, int> escortAgencyPrestigeDict { get; set; }

	public Dictionary<int, NPCData> escortAgencyBossDict { get; set; }

	public Dictionary<int, List<ImprisonInfo>> imprisonInfoListDict { get; set; }

	public bool isFirstPrisonRandomEventMode { get; set; }

	public long firstPrisonRandomEventTriggerTime { get; set; }

	public bool isNormalPrisonRandomEventMode { get; set; }

	public int nextCheckPrisonRandomEventDayNum { get; set; }

	public bool havePrisonCellKey { get; set; }

	public PrisonManager.NpcRandomExecutionInfo npcRandomExecutionInfo { get; set; }

	public Dictionary<int, GoOnPatrolData> m_allMapGoOnPatrolData { get; set; }

	public int ArrestNum { get; set; }

	public List<int> battleGroupFirstStateDic { get; set; }

	public NpcActionGlobalData npcActionGlobalData { get; set; }

	public List<int> seatOccupyList { get; set; } = new List<int>();

	public int seatId { get; set; }

	public NpcTalkGlobalData npcTalkGlobalData { get; set; }

	public Dictionary<int, BrothelData> allMapBrothelData { get; set; }

	public Dictionary<long, int> m_traceTaskMapId { get; set; }

	public Dictionary<long, int> m_traceTaskMapIdTemp { get; set; }

	public Dictionary<long, Point> m_traceTaskMapPos { get; set; }

	public Dictionary<long, Point> m_traceTaskMapPosTemp { get; set; }

	public bool AcupointTipStack { get; set; }

	public Dictionary<int, int> purchaseLimitRecordDict { get; set; }

	public KillerOrgInfo killerOrgInfo { get; set; }

	public Dictionary<string, bool> redItemList { get; set; }

	public Dictionary<string, bool> redEquipList { get; set; }

	public List<string> bagItemRedDic { get; set; } = new List<string>();

	public Dictionary<string, bool> bagItemRedDic_new { get; set; }

	public List<long> zhiYingTaskNoShow { get; set; }

	public Dictionary<long, string> m_zhiYingTipShow { get; set; }

	public float m_xiuWeiOther { get; set; }

	public Dictionary<long, long> taskTimeShowDic { get; set; }

	public GProject.Data.WeatherType weather { get; set; }

	public long weatherEndTime { get; set; }

	public int monsterZbSuijI { get; set; }

	public Dictionary<long, NPCData> betShopNpcList { get; set; }

	public Dictionary<int, int> cookLv { get; set; }

	public Dictionary<int, int> cookExp { get; set; }

	public Dictionary<int, PaiMaiHang> jiShowItemList { get; set; }

	public int IsInSkillerNetwork { get; set; }

	public int skillerNetworkTaslValue { get; set; }

	public Dictionary<int, long> SkillerNetwork { get; set; }

	public long SkillerNetworkNoJieTask { get; set; }

	public long SkillerNetworkTime { get; set; }

	public NPCData SkillerNetworkNpc { get; set; }

	public int SkillerNetworkZhuiSha { get; set; }

	public Dictionary<long, long> buySkillData { get; set; }

	public int buySkillDays { get; set; }

	public NPCData buySkillNpc { get; set; }

	public long buySkillMoney { get; set; }

	public long SkillerYueLi { get; set; }

	public long SkillerShengWang { get; set; }

	public Dictionary<int, int> jiaRuSeartList { get; set; }

	public List<int> SeartTalkIdList { get; set; }

	public int noCanKuaiSuChuanSong { get; set; }

	public List<PlayerActiveModInfo> activeModList { get; set; } = new List<PlayerActiveModInfo>();

	public MTaskData mTaskData { get; set; } = new MTaskData();

	public bool repairNpcAvatarData_11 { get; set; }

	[JsonIgnore]
	public int jiaoQingId => id;

	[JsonIgnore]
	public string avatarName => avatarData;

	[JsonIgnore]
	private Role playerEntity => MapManager.Instance.Player;

	public bool IsGoOutGangBattle { get; set; }

	[JsonIgnore]
	public int id { get; set; } = 1;

	[JsonIgnore]
	public int touchId { get; set; } = 1;

	[JsonIgnore]
	public int CaptureOnBag => GamePlaySingleton<CaptureManager>.Instance.CurrCaptureOnBag;

	[JsonIgnore]
	public int CaptureOnBagLimited
	{
		get
		{
			if (!GamePlaySingleton<CaptureManager>.Instance.CaptureOnBagLimited)
			{
				return 0;
			}
			return 1;
		}
	}

	[JsonIgnore]
	public List<NPCData> allNpcDataList
	{
		get
		{
			List<NPCData> list = new List<NPCData>(m_nPCDataDic.Values);
			list.AddRange(m_touch.Values);
			return list;
		}
	}

	[JsonIgnore]
	public List<NPCData> m_TeamNpc => allNpcDataList.Where((NPCData a) => a.IsOnPlayerTeam()).ToList();

	[JsonIgnore]
	public int fatherId { get; set; }

	[JsonIgnore]
	public int motherId { get; set; }

	[JsonIgnore]
	public int born { get; set; }

	[JsonIgnore]
	public NpcAgeState AgeState => NpcAgeState.Adult;

	[JsonIgnore]
	public int houseId { get; set; }

	[JsonIgnore]
	public List<int> characteristicNew { get; set; } = new List<int>();

	[JsonIgnore]
	public string followNpcGuid { get; set; }

	[JsonIgnore]
	public List<int> bufferList
	{
		get
		{
			if (mapBufferList == null)
			{
				return new List<int>();
			}
			return mapBufferList.Select((KeyValuePair<string, long> d) => int.Parse(d.Key)).ToList();
		}
	}

	[JsonIgnore]
	public int gangJoinedCDRemain
	{
		get
		{
			if (joinGangTime == 0L)
			{
				return 0;
			}
			return Singleton<GDataManager>.Instance.dicWorldTime[1].gangJoinCD - (int)(gameTime - joinGangTime) / WorldTime.Standard_day;
		}
	}

	[JsonIgnore]
	public int gangOnJoinCD
	{
		get
		{
			if (gangJoinedCDRemain <= 0)
			{
				return 0;
			}
			return 1;
		}
	}

	[JsonIgnore]
	public long joinGangTime
	{
		get
		{
			if (gang == 0)
			{
				return 0L;
			}
			return GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(gang)?.lastPlayerJoinTime ?? 0;
		}
	}

	[JsonIgnore]
	public int sectJoinCDRemain
	{
		get
		{
			if (lastJoinSectTime == 0L)
			{
				return 0;
			}
			return Singleton<GDataManager>.Instance.dicWorldTime[1].sectJoinCD - (int)(gameTime - lastJoinSectTime) / WorldTime.Standard_day;
		}
	}

	[JsonIgnore]
	public int sectOnJoinCD
	{
		get
		{
			if (sectJoinCDRemain <= 0)
			{
				return 0;
			}
			return 1;
		}
	}

	public int sex { get; set; }

	public int age
	{
		get
		{
			return ager;
		}
		set
		{
			ager = value;
		}
	}

	public PregnancyData pregnancyData { get; set; }

	[JsonIgnore]
	public int isPregnancy
	{
		get
		{
			if (!IsPregnancy())
			{
				return 0;
			}
			return 1;
		}
	}

	public int ChildCount => Singleton<NpcDataManager>.Instance.GetJiaoQingIdList(this, JiaoQinType.ZiNv).Count;

	public bool isSandBoxMode { get; set; }

	public bool isSandBoxModeGuideEnd { get; set; }

	public bool isWorldGenEnd { get; set; }

	public int workOnShopId { get; set; }

	[JsonIgnore]
	public bool IsWorkOnShop => workOnShopId != 0;

	public int hunger { get; set; }

	[JsonIgnore]
	public int fullness
	{
		get
		{
			return 100 - hunger;
		}
		set
		{
			hunger = Mathf.Clamp(100 - value, 0, 100);
		}
	}

	[JsonIgnore]
	public bool IsHunger => lastHungerReduceSpTime != 0;

	public string GetName()
	{
		if (_name != null)
		{
			return _name;
		}
		if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
		{
			return string.Empty;
		}
		_name = GetOriginName();
		return _name;
	}

	public string GetOriginName()
	{
		return $"{firstName}{lastName}";
	}

	public MyEuipData GetEuipOnWear(EquipType equipType)
	{
		if (myEuipList == null || myEuipList.Count == 0)
		{
			return null;
		}
		MyEuipData value = null;
		myEuipList.TryGetValue((int)equipType, out value);
		return value;
	}

	public int GetWeaponId()
	{
		MyEuipData euipOnWear = GetEuipOnWear(EquipType.武器);
		if (euipOnWear != null)
		{
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(euipOnWear.quipId);
			if (gEquipData != null)
			{
				return gEquipData.GetWeaponId();
			}
		}
		return 1;
	}

	public int GetWeaponWuXueId()
	{
		int weaponId = 1;
		MyEuipData euipOnWear = GetEuipOnWear(EquipType.武器);
		if (euipOnWear != null)
		{
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(euipOnWear.quipId);
			if (gEquipData != null)
			{
				weaponId = gEquipData.GetWeaponId();
			}
		}
		return Singleton<GDataManager>.Instance.GetWuxueIdByWeaponId(weaponId);
	}

	public bool IsCloseMapLight(int mapId, string lightName)
	{
		if (dicMapCloseLightName != null)
		{
			HashSet<string> value = null;
			if (dicMapCloseLightName.TryGetValue(mapId, out value))
			{
				return value.Contains(lightName);
			}
		}
		return false;
	}

	public bool IsOpenMapLight(int mapId, string lightName)
	{
		if (dicMapOpenLightName != null)
		{
			HashSet<string> value = null;
			if (dicMapOpenLightName.TryGetValue(mapId, out value))
			{
				return value.Contains(lightName);
			}
		}
		return false;
	}

	public void OpenMapLight(int mapId, string lightName)
	{
		if (lightName != null)
		{
			HashSet<string> value = null;
			if (dicMapOpenLightName == null)
			{
				dicMapOpenLightName = new Dictionary<int, HashSet<string>>();
			}
			if (!dicMapOpenLightName.TryGetValue(mapId, out value))
			{
				value = new HashSet<string>();
			}
			value.Add(lightName);
			dicMapOpenLightName[mapId] = value;
			if (dicMapCloseLightName != null && dicMapCloseLightName.TryGetValue(mapId, out value) && value.Contains(lightName))
			{
				value.Remove(lightName);
			}
		}
	}

	public void CloseMapLight(int mapId, string lightName)
	{
		if (lightName != null)
		{
			HashSet<string> value = null;
			if (dicMapCloseLightName == null)
			{
				dicMapCloseLightName = new Dictionary<int, HashSet<string>>();
			}
			if (!dicMapCloseLightName.TryGetValue(mapId, out value))
			{
				value = new HashSet<string>();
			}
			value.Add(lightName);
			dicMapCloseLightName[mapId] = value;
			if (dicMapOpenLightName != null && dicMapOpenLightName.TryGetValue(mapId, out value) && value.Contains(lightName))
			{
				value.Remove(lightName);
			}
		}
	}

	public void RemoveLightFromContrl(int mapId, string lightName)
	{
		if (lightName != null)
		{
			HashSet<string> value = null;
			if (dicMapOpenLightName != null && dicMapOpenLightName.TryGetValue(mapId, out value) && value.Contains(lightName))
			{
				value.Remove(lightName);
			}
			if (dicMapCloseLightName != null && dicMapCloseLightName.TryGetValue(mapId, out value) && value.Contains(lightName))
			{
				value.Remove(lightName);
			}
		}
	}

	public long GetCoin()
	{
		return sliver;
	}

	public long SetCoin(long value)
	{
		value = Math.Max(0, (int)value);
		long num = value - sliver;
		Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, num);
		return value;
	}

	public int GetMaxAttribute()
	{
		return 10;
	}

	public void AutoEquipTongshi(string zsName)
	{
		if (m_equipedTongshiByWeapon == null)
		{
			m_equipedTongshiByWeapon = new Dictionary<int, Dictionary<int, string>>();
		}
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		foreach (KeyValuePair<int, BattleWuxueToSkillData> item in dicBattleWuxueToSkillData)
		{
			if (string.IsNullOrEmpty(item.Value.NomalSkill))
			{
				continue;
			}
			bool flag = false;
			string[] array = item.Value.NomalSkill.Split(";");
			foreach (string text in array)
			{
				if (text == zsName)
				{
					int key = item.Value.weapon.ToInt();
					if (!m_equipedTongshiByWeapon.ContainsKey(key))
					{
						m_equipedTongshiByWeapon[key] = new Dictionary<int, string>();
					}
					int equipPos = dicBattleSkillData[text].EquipPos;
					m_equipedTongshiByWeapon[key][equipPos] = text;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
	}

	private void AutoLearnSanxue(bool bReset = false)
	{
		if (m_sanxueLearned == null)
		{
			m_sanxueLearned = new List<string>();
		}
		if (m_sanxueEquip == null)
		{
			m_sanxueEquip = new List<string>();
		}
		Dictionary<int, BattleSanxueSkillData> dicBattleSanxueData = Singleton<GDataManager>.Instance.dicBattleSanxueData;
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		foreach (BattleSanxueSkillData value in dicBattleSanxueData.Values)
		{
			if (string.IsNullOrEmpty(value.AutoSkill))
			{
				continue;
			}
			string[] array = value.AutoSkill.Split(';');
			string text = "";
			for (int i = 0; i < array.Length; i++)
			{
				if (!m_sanxueLearned.Contains(array[i]))
				{
					m_sanxueLearned.Add(array[i]);
				}
				if (i == 0)
				{
					text = array[i];
				}
			}
			bool flag = false;
			foreach (string item in m_sanxueEquip)
			{
				if (dicBattleSkillData[item].SanxueName == dicBattleSkillData[text].SanxueName)
				{
					flag = true;
					break;
				}
			}
			if (!flag && !m_sanxueEquip.Contains(text))
			{
				m_sanxueEquip.Add(text);
			}
		}
	}

	public void AutoLearnDefaultSkill()
	{
		AutoLearnSanxue();
		if (!SandBoxManager.isSandBoxMode)
		{
			AutoLearnQingji();
			AutoLearnZhongji();
		}
	}

	public void AutoLearnZhongji(int WeaponId = -1)
	{
		Dictionary<int, BattleZhongjiSkillData> dicBattleZhongjiData = Singleton<GDataManager>.Instance.dicBattleZhongjiData;
		int num = 2;
		if (WeaponId >= 0)
		{
			num = WeaponId;
		}
		foreach (BattleZhongjiSkillData value in dicBattleZhongjiData.Values)
		{
			if (value.type != num)
			{
				continue;
			}
			if (m_zhongjiLearned == null)
			{
				m_zhongjiLearned = new Dictionary<int, List<string>>();
			}
			if (!m_zhongjiLearned.ContainsKey(num))
			{
				m_zhongjiLearned[num] = new List<string>();
			}
			if (m_zhongjiEquip == null)
			{
				m_zhongjiEquip = new Dictionary<int, string>();
			}
			string[] allZhaoshi = value.GetAllZhaoshi();
			if (allZhaoshi == null || allZhaoshi.Length == 0)
			{
				break;
			}
			for (int i = 0; i < allZhaoshi.Length; i++)
			{
				if (!m_zhongjiLearned[num].Contains(allZhaoshi[i]))
				{
					m_zhongjiLearned[num].Add(allZhaoshi[i]);
				}
				if (i == 0)
				{
					m_zhongjiEquip[num] = allZhaoshi[i];
				}
			}
			break;
		}
	}

	public string GetActiveZhongji()
	{
		string result = "";
		if (m_zhongjiEquip == null || m_zhongjiEquip.Count == 0)
		{
			return result;
		}
		WeaponTypeSmall weaponTypeSmall = Singleton<PlayerDataManager>.Instance.GetWeaponTypeSmall();
		if (weaponTypeSmall != WeaponTypeSmall.None && weaponTypeSmall != WeaponTypeSmall.Max && m_zhongjiEquip.ContainsKey((int)weaponTypeSmall))
		{
			result = m_zhongjiEquip[(int)weaponTypeSmall];
		}
		return result;
	}

	public string GetActiveQingji()
	{
		string result = "";
		WeaponTypeSmall weaponTypeSmall = Singleton<PlayerDataManager>.Instance.GetWeaponTypeSmall();
		if (weaponTypeSmall != WeaponTypeSmall.None && weaponTypeSmall != WeaponTypeSmall.Max && m_myQingji.ContainsKey((int)weaponTypeSmall))
		{
			result = m_myQingji[(int)weaponTypeSmall];
		}
		return result;
	}

	public void AutoLearnQingji(int WeaponId = -1)
	{
		if (m_allQingji == null)
		{
			m_allQingji = new Dictionary<int, Dictionary<int, string>>();
		}
		if (m_myQingji == null)
		{
			m_myQingji = new Dictionary<int, string>();
		}
		foreach (BattleQingjiSkillData value in Singleton<GDataManager>.Instance.dicBattleQingjiData.Values)
		{
			if (!m_allQingji.ContainsKey(value.type))
			{
				m_allQingji[value.type] = new Dictionary<int, string>();
			}
			string[] allZhaoshi = value.GetAllZhaoshi();
			if (allZhaoshi == null)
			{
				continue;
			}
			for (int i = 0; i < allZhaoshi.Length; i++)
			{
				if (value.type == 2 || value.type == 1 || value.type == WeaponId)
				{
					m_allQingji[value.type][i] = allZhaoshi[i];
					m_myQingji[value.type] = allZhaoshi[0];
				}
			}
		}
	}

	public void AddJiaoQing(string property, int id, bool silence = false)
	{
		if (JiaoQing == null)
		{
			JiaoQing = new Dictionary<string, List<int>>();
		}
		if (!JiaoQing.ContainsKey(property))
		{
			JiaoQing.Add(property, new List<int>());
		}
		FriendshipData friendshipData = Singleton<GDataManager>.Instance.dicFriendship[property];
		if (JiaoQing[property].Count < friendshipData.number && !JiaoQing[property].Contains(id) && (m_nPCDataDic == null || m_touch == null || m_NRoundNpcDataDic == null || Singleton<NpcDataManager>.Instance.GetJiaoQingableById(id) != null))
		{
			JiaoQing[property].Add(id);
			if (kithKin == null)
			{
				kithKin = new List<int>();
			}
			if (friendshipData.kithKin == 1 && !kithKin.Contains(id))
			{
				kithKin.Add(id);
			}
		}
	}

	public void AddJiaoQing(string property, int id)
	{
		AddJiaoQing(property, id, silence: false);
	}

	public void AddJiaoQing(JiaoQinType jiaoQinType, int id)
	{
		AddJiaoQing(Enum.GetName(typeof(JiaoQinType), jiaoQinType), id);
	}

	public void RemoveJiaoQing(string property, int id)
	{
		if (JiaoQing != null && JiaoQing.ContainsKey(property) && JiaoQing[property].Contains(id))
		{
			JiaoQing[property].Remove(id);
			if (kithKin != null && !IsKithKin(Singleton<NpcDataManager>.Instance.GetJiaoQingableById(id)))
			{
				kithKin.Remove(id);
			}
		}
	}

	public void RemoveJiaoQing(JiaoQinType jiaoQinType, int id)
	{
		RemoveJiaoQing(Enum.GetName(typeof(JiaoQinType), jiaoQinType), id);
	}

	public string GetJiaoQing(IJiaoQingable target)
	{
		foreach (KeyValuePair<string, List<int>> item in JiaoQing)
		{
			string key = item.Key;
			foreach (int item2 in item.Value)
			{
				if (target.jiaoQingId == item2)
				{
					return key;
				}
			}
		}
		return null;
	}

	public bool IsJiaoQing(IJiaoQingable target, JiaoQinType jiaoQinType)
	{
		return Singleton<NpcDataManager>.Instance.IsJiaoQing(this, target, jiaoQinType);
	}

	public bool IsKithKin(IJiaoQingable target)
	{
		return Singleton<NpcDataManager>.Instance.IsKithKin(this, target);
	}

	private void SetTaskClose()
	{
		if (setTaskClose == null)
		{
			setTaskClose = new HashSet<long>();
		}
	}

	public bool CloseTask(long taskId)
	{
		SetTaskClose();
		return setTaskClose.Add(taskId);
	}

	public bool IsTaskClose(long taskId)
	{
		SetTaskClose();
		return setTaskClose.Contains(taskId);
	}

	public bool OpenTask(long taskId)
	{
		SetTaskClose();
		RemoveDidTask(taskId);
		return setTaskClose.Remove(taskId);
	}

	public void DelayTimeChangeTouchPos(int touchId, long time, List<int> listInt)
	{
		if (listChangeTouch == null)
		{
			listChangeTouch = new List<(int, long, List<int>)>();
		}
		(int, long, List<int>) item = (touchId, time, listInt);
		listChangeTouch.Add(item);
		ExcuteTaskChangeTouchPos(touchId, time, listInt);
	}

	public void ExcuteAllDelayTask()
	{
		ExcuteAllTaskDelayTimeChangeTouchPos();
		ExcuteOpenAllTaskByTime();
	}

	public void ExcuteAllTaskDelayTimeChangeTouchPos()
	{
		if (listChangeTouch != null)
		{
			int count = listChangeTouch.Count;
			for (int i = 0; i < count; i++)
			{
				(int, long, List<int>) tuple = listChangeTouch[i];
				ExcuteTaskChangeTouchPos(tuple.Item1, tuple.Item2, tuple.Item3);
			}
		}
	}

	private void ExcuteTaskChangeTouchPos(int touchId, long time, List<int> listInt)
	{
		WorldTime.OnTimeTrigger(time, delegate
		{
			EventSystem.Fire(EventName.UpdateTouchPos, listInt, arg2: false);
			if (listChangeTouch != null)
			{
				for (int num = listChangeTouch.Count - 1; num >= 0; num--)
				{
					(int, long, List<int>) tuple = listChangeTouch[num];
					if (tuple.Item1 == touchId && tuple.Item2 == time)
					{
						listChangeTouch.RemoveAt(num);
					}
				}
			}
		});
	}

	public void OpenTaskByTime(long taskId, long time)
	{
		if (listTaskOpenOnTime == null)
		{
			listTaskOpenOnTime = new List<(long, long)>();
		}
		listTaskOpenOnTime.Add((taskId, time));
		DoOpenTaskByTime(taskId, time);
	}

	public void RemoveTaskOpenOnTime(long taskId)
	{
		if (listTaskOpenOnTime == null)
		{
			return;
		}
		for (int num = listTaskOpenOnTime.Count - 1; num > -1; num--)
		{
			if (listTaskOpenOnTime[num].Item1 == taskId)
			{
				listTaskOpenOnTime.RemoveAt(num);
			}
		}
	}

	public void DoOpenTaskByTime(long taskId, long time)
	{
		WorldTime.OnTimeTrigger(time, delegate
		{
			int num = listTaskOpenOnTime.Count - 1;
			bool flag = false;
			for (int num2 = num; num2 > -1; num2--)
			{
				(long, long) tuple = listTaskOpenOnTime[num2];
				if (tuple.Item1 == taskId && tuple.Item2 == time)
				{
					flag = true;
					listTaskOpenOnTime.RemoveAt(num2);
				}
			}
			if (flag)
			{
				OpenTask(taskId);
				EventSystem.Fire(EventName.OnUpdateTaskTip);
				EventSystem.Fire(EventName.TraceTask);
			}
		});
	}

	public void ExcuteOpenAllTaskByTime()
	{
		if (listTaskOpenOnTime != null && listTaskOpenOnTime.Count > 0)
		{
			for (int num = listTaskOpenOnTime.Count - 1; num > -1; num--)
			{
				(long, long) tuple = listTaskOpenOnTime[num];
				DoOpenTaskByTime(tuple.Item1, tuple.Item2);
			}
		}
	}

	private void SetNPCDead()
	{
		if (setNPCDead == null)
		{
			setNPCDead = new HashSet<int>();
		}
	}

	public bool NPCDead(int npcId)
	{
		SetNPCDead();
		return setNPCDead.Add(npcId);
	}

	public bool IsNPCDead(int npcId)
	{
		SetNPCDead();
		return setNPCDead.Contains(npcId);
	}

	public bool RemoveNPCDead(int npcId)
	{
		SetNPCDead();
		return setNPCDead.Remove(npcId);
	}

	private void SetNPCKidnap()
	{
		if (setNPCKidnap == null)
		{
			setNPCKidnap = new HashSet<int>();
		}
	}

	public bool NPCKidnap(int npcId)
	{
		SetNPCKidnap();
		return setNPCKidnap.Add(npcId);
	}

	public bool IsNPCKidnap(int npcId)
	{
		SetNPCKidnap();
		return setNPCKidnap.Contains(npcId);
	}

	public bool RemoveNPCKidnap(int npcId)
	{
		SetNPCKidnap();
		return setNPCKidnap.Remove(npcId);
	}

	public int GetFinishTaskCount(int taskLibId)
	{
		int value = 0;
		if (dicTaskLib != null)
		{
			dicTaskLib.TryGetValue(taskLibId, out value);
		}
		return value;
	}

	public void AddTaskLibFinishCount(GProject.Data.TaskData taskData)
	{
		if (taskData == null)
		{
			return;
		}
		GProject.Data.TaskType taskType = taskData.GetTaskType();
		if (taskType == GProject.Data.TaskType.主线任务 || taskType == GProject.Data.TaskType.副本任务)
		{
			return;
		}
		int libId = taskData.libId;
		TaskLibData taskLibDataById = Singleton<GDataManager>.Instance.GetTaskLibDataById(libId);
		if (taskLibDataById != null && taskLibDataById.GetListTaskIds().Contains(taskData.id))
		{
			int num = GetFinishTaskCount(libId) + 1;
			GetDicTaskLib();
			if (num == 1 && dicTaskLib.Count == 0)
			{
				taskLibUpdateTime = taskLibDataById.GetNextUpdateTime();
			}
			dicTaskLib[libId] = num;
		}
	}

	public Dictionary<int, int> GetDicTaskLib()
	{
		if (dicTaskLib == null)
		{
			dicTaskLib = new Dictionary<int, int>();
		}
		return dicTaskLib;
	}

	public Dictionary<int, List<(ItemUseType, int, int)>> GetDicBoxAwards()
	{
		if (dicBoxAwards == null)
		{
			dicBoxAwards = new Dictionary<int, List<(ItemUseType, int, int)>>();
		}
		return dicBoxAwards;
	}

	public List<(ItemUseType, int, int)> GetBoxAwardsById(int boxId)
	{
		GetDicBoxAwards();
		List<(ItemUseType, int, int)> value = null;
		if (dicBoxAwards != null)
		{
			dicBoxAwards.TryGetValue(boxId, out value);
		}
		return value;
	}

	public int GetMaxSP()
	{
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(attribute);
		int num = 0;
		if (jingjieData != null)
		{
			if (m_myTfList != null)
			{
				Dictionary<int, InbornData> inbornDataDic = Singleton<GDataManager>.Instance.m_inbornDataDic;
				for (int i = 0; i < m_myTfList.Count; i++)
				{
					if (m_myTfList[i] == 2004)
					{
						string[] array = inbornDataDic[m_myTfList[i]].c1.Split(",");
						if (array.Length >= 2)
						{
							num = (int)((float)jingjieData.energy * array[1].ToFloat());
						}
					}
				}
			}
			return jingjieData.energy + num;
		}
		return 110;
	}

	public void LessenSP(int num)
	{
		if (num == 0)
		{
			return;
		}
		int sP = SP;
		SP += num;
		SP = Mathf.Clamp(SP, 0, GetMaxSP());
		int num2 = SP - sP;
		if (num2 != 0)
		{
			if (num2 > 0)
			{
				UIManager.Instance.ShowGetItemAddToList(null, string.Format(Singleton<GDataManager>.Instance.m_explainDataDic["addSP"].txt, num2), 0L);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, string.Format(Singleton<GDataManager>.Instance.m_explainDataDic["lessSP"].txt, Math.Abs(num2)), 0L);
			}
			EventSystem.Fire(EventName.UpDataJingLi);
		}
	}

	public List<MyTaskData> GetListDidTask()
	{
		if (listDidTask == null)
		{
			listDidTask = new List<MyTaskData>();
		}
		return listDidTask;
	}

	private void RemoveDidTask(long taskId = 20000008L)
	{
		GamePlaySingleton<TaskManager>.Instance.RemoveDidTask(taskId);
	}

	public List<MyTaskData> GetListDoTask()
	{
		if (listDoTask == null)
		{
			listDoTask = new List<MyTaskData>();
		}
		return listDoTask;
	}

	public List<MyItemData> GetListMyItemData()
	{
		if (listMyItemData == null)
		{
			listMyItemData = new List<MyItemData>();
		}
		return listMyItemData;
	}

	public List<MyItemData> GetListMyItemDataByType(GProject.ItemType itemType)
	{
		if (listMyItemData == null || listMyItemData.Count == 0)
		{
			return new List<MyItemData>(1);
		}
		List<MyItemData> list = new List<MyItemData>();
		GItemData gItemData = null;
		MyItemData myItemData = null;
		for (int i = 0; i < listMyItemData.Count; i++)
		{
			myItemData = listMyItemData[i];
			gItemData = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
			if (gItemData != null && gItemData.GetItemType() == itemType)
			{
				list.Add(myItemData);
			}
		}
		return list;
	}

	public List<MyItemData> GetListMyDepotItemDataByType(int depotId, GProject.ItemType itemType)
	{
		if (!depotItemDataDic.TryGetValue(depotId, out var value))
		{
			depotItemDataDic.Add(depotId, new List<MyItemData>());
		}
		if (value == null || value.Count == 0)
		{
			return new List<MyItemData>(1);
		}
		List<MyItemData> list = new List<MyItemData>();
		GItemData gItemData = null;
		MyItemData myItemData = null;
		for (int i = 0; i < value.Count; i++)
		{
			myItemData = value[i];
			gItemData = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
			if (gItemData != null && gItemData.GetItemType() == itemType)
			{
				list.Add(myItemData);
			}
		}
		return list;
	}

	public List<MySorcery> GetListMySorcery()
	{
		if (listMySorcery == null)
		{
			listMySorcery = new List<MySorcery>();
		}
		return listMySorcery;
	}

	public List<SorceryData> GetListSorceryByWearId(int partnerId)
	{
		GetListMySorcery();
		List<SorceryData> list = new List<SorceryData>();
		SorceryData sorceryData = null;
		for (int i = 0; i < listMySorcery.Count; i++)
		{
			if (listMySorcery[i].wear == partnerId)
			{
				sorceryData = Singleton<GDataManager>.Instance.GetSorceryDataById(listMySorcery[i].id);
				if (sorceryData != null)
				{
					list.Add(sorceryData);
				}
			}
		}
		return list;
	}

	public void AddSorcery(int id)
	{
		GetListMySorcery();
		MySorcery mySorcery = new MySorcery();
		mySorcery.id = id;
		mySorcery.wear = 0;
		listMySorcery.Add(mySorcery);
	}

	public Dictionary<int, List<LimitMapPos>> GetDicLimitMapPos()
	{
		if (dicLimitMapPos == null)
		{
			dicLimitMapPos = new Dictionary<int, List<LimitMapPos>>();
		}
		return dicLimitMapPos;
	}

	public void AddLimitMapPos(LimitMapPos limitMapPos)
	{
		GetDicLimitMapPos();
		List<LimitMapPos> value = null;
		dicLimitMapPos.TryGetValue(limitMapPos.map, out value);
		if (value == null)
		{
			value = new List<LimitMapPos>();
		}
		if (!value.Contains(limitMapPos))
		{
			value.Add(limitMapPos);
			dicLimitMapPos[limitMapPos.map] = value;
		}
	}

	public void DeleteLimitMapPos(int map, int x, int y)
	{
		if (dicLimitMapPos == null || dicLimitMapPos.Count == 0)
		{
			return;
		}
		List<LimitMapPos> value = null;
		dicLimitMapPos.TryGetValue(map, out value);
		new List<int>();
		if (value == null)
		{
			return;
		}
		int count = value.Count;
		for (int i = 0; i < count; i++)
		{
			for (int j = 0; j < value.Count; j++)
			{
				if (value[j].EqualsPos(map, x, y))
				{
					value.RemoveAt(j);
					break;
				}
			}
		}
	}

	public LimitMapPos GetLimitMapPos(int map, int x, int y)
	{
		if (dicLimitMapPos == null || dicLimitMapPos.Count == 0)
		{
			return null;
		}
		List<LimitMapPos> value = null;
		dicLimitMapPos.TryGetValue(map, out value);
		if (value != null)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].EqualsPos(map, x, y))
				{
					return value[i];
				}
			}
		}
		return null;
	}

	public List<MonsterData> GetPartnerInBattle()
	{
		List<MonsterData> list = new List<MonsterData>(8);
		List<MonsterData> partners = GetPartners();
		if (teamId <= 0)
		{
			GetListTeamIds();
		}
		List<int> listTeamByTeamId = GetListTeamByTeamId(teamId);
		if (partners != null && partners.Count > 0)
		{
			for (int i = 0; i < partners.Count; i++)
			{
				if (listTeamByTeamId.Contains(partners[i].id))
				{
					list.Add(partners[i]);
				}
			}
		}
		return list;
	}

	public MonsterData GetPartner(int id)
	{
		List<MonsterData> partners = GetPartners();
		if (partners != null && partners.Count > 0)
		{
			if (id == 1)
			{
				return partners[0];
			}
			for (int i = 0; i < partners.Count; i++)
			{
				if (partners[i].id == id)
				{
					return partners[i];
				}
			}
		}
		return null;
	}

	public MonsterData GetMainPartner()
	{
		return GetPartner(1);
	}

	public TalentData GetTalentByPartnerId(int id)
	{
		if (id <= 2)
		{
			return Singleton<GDataManager>.Instance.GetTalentDataById(10003);
		}
		PartnerDataNew partnerDataNewById = Singleton<GDataManager>.Instance.GetPartnerDataNewById(id);
		if (partnerDataNewById != null)
		{
			return Singleton<GDataManager>.Instance.GetTalentDataById(partnerDataNewById.天赋);
		}
		return null;
	}

	public MonsterData GetBattlePartner(int id, Dictionary<PartnerAttributeType, int> dicAttributeAdd = null, MonsterData partner = null)
	{
		if (dicBattlePartner == null)
		{
			dicBattlePartner = new Dictionary<int, MonsterData>();
		}
		if (partner == null)
		{
			partner = GetPartner(id);
		}
		MonsterData value = null;
		if (!dicBattlePartner.TryGetValue(id, out value))
		{
			value = partner.Copy();
			dicBattlePartner[id] = value;
		}
		value.ResetValue();
		PartnerAttribute partnerAttribute = GetPartnerAttribute(id);
		value.AddMonsterData(partner);
		value.AddPartnerAttribute(partnerAttribute);
		if (dicAttributeAdd != null)
		{
			value.AddAttribute(dicAttributeAdd);
		}
		Dictionary<PartnerBattleAttributeType, int> dictionaryAddBattleAttribute = value.GetDictionaryAddBattleAttribute();
		if (dictionaryAddBattleAttribute.Count > 0)
		{
			dictionaryAddBattleAttribute.Clear();
		}
		List<GEquipData> allMyEuipOnBody = GetAllMyEuipOnBody(id);
		for (int i = 0; i < allMyEuipOnBody.Count; i++)
		{
			dictionaryAddBattleAttribute.AddDictionary(allMyEuipOnBody[i].GetDicPartnerBattleAttributeType());
		}
		List<int> listWuXue = partnerAttribute.GetListWuXue();
		bool flag = GetPartner(partnerAttribute.id) != null;
		for (int j = 0; j < listWuXue.Count; j++)
		{
			if (listWuXue[j] <= 0)
			{
				continue;
			}
			myWuxueData = partnerAttribute.GetMyWuxueData(listWuXue[j]);
			if (myWuxueData == null)
			{
				continue;
			}
			if (flag)
			{
				WuxueData wuxueData = Singleton<GDataManager>.Instance.GetWuxueData(myWuxueData.id);
				if (wuxueData == null)
				{
					continue;
				}
				if (wuxueData.GetWuxueType() == WuxueType.武功)
				{
					GEquipData myEuipOnBody = GetMyEuipOnBody(partnerAttribute.id, GProject.EquipType.武器);
					if (myEuipOnBody == null || (myEuipOnBody.GetWeaponType() != wuxueData.GetWeaponType() && myEuipOnBody.GetWeaponTypeSmall() != wuxueData.GetWeaponTypeSmall()))
					{
						continue;
					}
				}
			}
			int num = myWuxueData.id * 100 + myWuxueData.level;
			levelData = Singleton<GDataManager>.Instance.GetWuxueLevelData(num);
			if (levelData != null)
			{
				dictionaryAddBattleAttribute.AddDictionary(levelData.GetDicPartnerBattleAttributeType());
			}
		}
		addNum = 0;
		for (int k = 0; k < listWuXue.Count; k++)
		{
			if (listWuXue[k] <= 0)
			{
				continue;
			}
			myWuxueData = partnerAttribute.GetMyWuxueData(listWuXue[k]);
			if (myWuxueData == null)
			{
				continue;
			}
			WuxueData wuxueData = Singleton<GDataManager>.Instance.GetWuxueData(myWuxueData.id);
			if (wuxueData == null)
			{
				continue;
			}
			if (flag && wuxueData.GetWuxueType() == WuxueType.武功)
			{
				GEquipData myEuipOnBody2 = GetMyEuipOnBody(partnerAttribute.id, GProject.EquipType.武器);
				if (myEuipOnBody2 == null || (myEuipOnBody2.GetWeaponType() != wuxueData.GetWeaponType() && myEuipOnBody2.GetWeaponTypeSmall() != wuxueData.GetWeaponTypeSmall()))
				{
					continue;
				}
			}
			listWuxueItemData = myWuxueData.GetOpenWuxueItem();
			for (int l = 0; l < listWuxueItemData.Count; l++)
			{
				wuxueItemData = listWuxueItemData[l];
				if (wuxueItemData.IsActiveType())
				{
					continue;
				}
				dicBattleAttributeType = wuxueItemData.GetDictionaryBattleAttributeEffect();
				if (dicBattleAttributeType == null || dicBattleAttributeType.Count <= 0)
				{
					continue;
				}
				foreach (KeyValuePair<PartnerBattleAttributeType, string> item in dicBattleAttributeType)
				{
					if (item.Key == PartnerBattleAttributeType.未知)
					{
						continue;
					}
					tempStr = item.Value;
					if (int.TryParse(tempStr, out addNum))
					{
						dictionaryAddBattleAttribute.AddKeyValue(item.Key, addNum);
						continue;
					}
					MatchCollection matchCollection = tempStr.RegexMatchsZiMu();
					for (int m = 0; m < matchCollection.Count; m++)
					{
						partnerBattleAttributeType = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(matchCollection[m].Value);
						if (partnerBattleAttributeType != PartnerBattleAttributeType.未知)
						{
							addNum = value.GetBattleAttributeType(partnerBattleAttributeType, isOnlyBaseAttribute: true);
							tempStr = tempStr.ReplaceTrueStr(matchCollection[m].Value, addNum.ToString());
						}
					}
					addNum = tempStr.ComputeInt();
					dictionaryAddBattleAttribute.AddKeyValue(item.Key, addNum);
				}
			}
		}
		List<SorceryData> listSorceryByWearId = GetListSorceryByWearId(id);
		SorceryData sorceryData = null;
		for (int n = 0; n < listSorceryByWearId.Count; n++)
		{
			sorceryData = listSorceryByWearId[n];
			dicBattleAttributeType = sorceryData.GetEffect();
			if (dicBattleAttributeType == null || dicBattleAttributeType.Count <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<PartnerBattleAttributeType, string> item2 in dicBattleAttributeType)
			{
				if (item2.Key == PartnerBattleAttributeType.未知)
				{
					continue;
				}
				tempStr = item2.Value;
				if (int.TryParse(tempStr, out addNum))
				{
					dictionaryAddBattleAttribute.AddKeyValue(item2.Key, addNum);
					continue;
				}
				MatchCollection matchCollection2 = tempStr.RegexMatchsZiMu();
				for (int num2 = 0; num2 < matchCollection2.Count; num2++)
				{
					partnerBattleAttributeType = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(matchCollection2[num2].Value);
					if (partnerBattleAttributeType != PartnerBattleAttributeType.未知)
					{
						addNum = value.GetBattleAttributeType(partnerBattleAttributeType, isOnlyBaseAttribute: true);
						tempStr = tempStr.ReplaceTrueStr(matchCollection2[num2].Value, addNum.ToString());
					}
				}
				addNum = tempStr.ComputeInt();
				dictionaryAddBattleAttribute.AddKeyValue(item2.Key, addNum);
			}
		}
		TalentData talentByPartnerId = GetTalentByPartnerId(id);
		if (talentByPartnerId != null)
		{
			dicBattleAttributeType = talentByPartnerId.GetEffect();
			if (dicBattleAttributeType != null && dicBattleAttributeType.Count > 0)
			{
				foreach (KeyValuePair<PartnerBattleAttributeType, string> item3 in dicBattleAttributeType)
				{
					if (item3.Key == PartnerBattleAttributeType.未知)
					{
						continue;
					}
					tempStr = item3.Value;
					if (int.TryParse(tempStr, out addNum))
					{
						dictionaryAddBattleAttribute.AddKeyValue(item3.Key, addNum);
						continue;
					}
					MatchCollection matchCollection3 = tempStr.RegexMatchsZiMu();
					for (int num3 = 0; num3 < matchCollection3.Count; num3++)
					{
						partnerBattleAttributeType = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(matchCollection3[num3].Value);
						if (partnerBattleAttributeType != PartnerBattleAttributeType.未知)
						{
							addNum = value.GetBattleAttributeType(partnerBattleAttributeType, isOnlyBaseAttribute: true);
							tempStr = tempStr.ReplaceTrueStr(matchCollection3[num3].Value, addNum.ToString());
						}
					}
					addNum = tempStr.ComputeInt();
					dictionaryAddBattleAttribute.AddKeyValue(item3.Key, addNum);
				}
			}
		}
		value.SetDictionaryAddBattleAttribute(dictionaryAddBattleAttribute);
		return value;
	}

	public int GetHurt(MonsterData monsterData, MonsterData targetData, WuxueItemData wuxueItemDataUse = null)
	{
		addNum = 0;
		tempNum = 0;
		PartnerAttribute partnerAttribute = GetPartnerAttribute(monsterData.id);
		List<int> listWuXue = partnerAttribute.GetListWuXue();
		for (int i = 0; i < listWuXue.Count; i++)
		{
			if (listWuXue[i] <= 0)
			{
				continue;
			}
			myWuxueData = partnerAttribute.GetMyWuxueData(listWuXue[i]);
			if (myWuxueData == null)
			{
				continue;
			}
			listWuxueItemData = myWuxueData.GetOpenWuxueItem();
			for (int j = 0; j < listWuxueItemData.Count; j++)
			{
				wuxueItemData = listWuxueItemData[j];
				if (wuxueItemData.IsActiveType() && (wuxueItemDataUse == null || wuxueItemData != wuxueItemDataUse))
				{
					continue;
				}
				tempStr = wuxueItemData.GetSkillHurt();
				if (tempStr == null)
				{
					continue;
				}
				if (int.TryParse(tempStr, out tempNum))
				{
					addNum += tempNum;
					continue;
				}
				MatchCollection matchCollection = tempStr.RegexMatchs("(?<![a-zA-Z])target[a-zA-Z]+");
				if (matchCollection != null)
				{
					for (int k = 0; k < matchCollection.Count; k++)
					{
						partnerBattleAttributeType = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(matchCollection[k].Value.Substring(6));
						if (partnerBattleAttributeType != PartnerBattleAttributeType.未知)
						{
							tempNum = targetData.GetBattleAttributeType(partnerBattleAttributeType);
							tempStr = tempStr.ReplaceTrueStr(matchCollection[k].Value, tempNum.ToString());
						}
					}
				}
				MatchCollection matchCollection2 = tempStr.RegexMatchsZiMu();
				if (matchCollection2 != null)
				{
					for (int l = 0; l < matchCollection2.Count; l++)
					{
						partnerBattleAttributeType = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(matchCollection2[l].Value);
						if (partnerBattleAttributeType != PartnerBattleAttributeType.未知)
						{
							tempNum = monsterData.GetBattleAttributeType(partnerBattleAttributeType);
							tempStr = tempStr.ReplaceTrueStr(matchCollection2[l].Value, tempNum.ToString());
						}
					}
				}
				addNum += tempStr.ComputeInt();
			}
		}
		return addNum;
	}

	public bool StudyWuXue(int id, int partnerId = 1)
	{
		WuxueData wuxueData = Singleton<GDataManager>.Instance.GetWuxueData(id);
		if (wuxueData != null)
		{
			MonsterData partner = GetPartner(partnerId);
			if (partner == null)
			{
				return false;
			}
			PartnerAttribute partnerAttribute = GetPartnerAttribute(partnerId);
			if (partnerAttribute.GetMyWuxueData(id) != null)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>" + partner.name + "</color>曾经学会过" + wuxueData.GetWuxueType().ToString() + "<color=red>" + wuxueData.name + "</color>", 0L);
				return false;
			}
			MyWuxueData myWuxueData = new MyWuxueData();
			myWuxueData.id = id;
			myWuxueData.level = 1;
			UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>" + partner.name + "</color>学会" + wuxueData.GetWuxueType().ToString() + "<color=green>" + wuxueData.name + "</color>", 0L);
			partnerAttribute.GetListMyWuxueData().Add(myWuxueData);
			AddPointWuxueZaoYi(partnerAttribute, myWuxueData);
		}
		else
		{
			UIManager.Instance.ShowGetItemAddToList(null, $"不存在的武学：{id}", 0L);
		}
		return true;
	}

	public void AddPointWuxueZaoYi(PartnerAttribute partnerAttribute, MyWuxueData myWuxueData)
	{
		WuxueLevelData wuxueLevelData = Singleton<GDataManager>.Instance.GetWuxueLevelData(myWuxueData.id * 100 + myWuxueData.level);
		if (wuxueLevelData != null)
		{
			List<int> addPoint = wuxueLevelData.GetAddPoint();
			if (addPoint[1] != 0)
			{
				WuxueZaoYiType wuxueZaoYiType = (WuxueZaoYiType)addPoint[0];
				partnerAttribute.AddZaoYi(wuxueZaoYiType, addPoint[1]);
				UIManager.Instance.ShowGetItemAddToList(null, "武学造诣:<color=red>" + wuxueZaoYiType.ToString() + "</color>", addPoint[1]);
			}
		}
	}

	public void AddPointWuxueZaoYiOnInit(PartnerAttribute partnerAttribute, MyWuxueData myWuxueData)
	{
		for (int i = 1; i <= myWuxueData.level; i++)
		{
			WuxueLevelData wuxueLevelData = Singleton<GDataManager>.Instance.GetWuxueLevelData(myWuxueData.id * 100 + i);
			if (wuxueLevelData != null)
			{
				List<int> addPoint = wuxueLevelData.GetAddPoint();
				if (addPoint[1] != 0)
				{
					WuxueZaoYiType wuxueZaoYiType = (WuxueZaoYiType)addPoint[0];
					partnerAttribute.AddZaoYi(wuxueZaoYiType, addPoint[1]);
				}
			}
		}
	}

	public PartnerAttribute GetPartnerAttributeEnemy(int id)
	{
		if (dicPartnerAttributeTemp == null)
		{
			dicPartnerAttributeTemp = new Dictionary<int, PartnerAttribute>();
		}
		PartnerAttribute value = null;
		dicPartnerAttributeTemp.TryGetValue(id, out value);
		if (value == null)
		{
			value = new PartnerAttribute();
			value.id = id;
			value.level = 1;
			dicPartnerAttributeTemp[id] = value;
		}
		return value;
	}

	public PartnerAttribute AddPartnerAttribute(int id)
	{
		if (listPartnerAttribute == null)
		{
			listPartnerAttribute = new List<PartnerAttribute>();
		}
		PartnerAttribute partnerAttribute = new PartnerAttribute();
		partnerAttribute.id = id;
		partnerAttribute.level = 1;
		listPartnerAttribute.Add(partnerAttribute);
		return partnerAttribute;
	}

	public PartnerAttribute GetPartnerAttribute(int id)
	{
		if (listPartnerAttribute == null || listPartnerAttribute.Count == 0)
		{
			return AddPartnerAttribute(id);
		}
		for (int i = 0; i < listPartnerAttribute.Count; i++)
		{
			if (listPartnerAttribute[i].id == id)
			{
				if (listPartnerAttribute[i].level < 1)
				{
					listPartnerAttribute[i].level = 1;
				}
				return listPartnerAttribute[i];
			}
		}
		return AddPartnerAttribute(id);
	}

	public void AddPartner(MonsterData monsterData)
	{
		GetPartners();
		if (monsterData != null)
		{
			listPartner.Add(monsterData);
		}
	}

	public List<MonsterData> GetPartners()
	{
		if (listPartner == null || listPartner.Count == 0)
		{
			listPartner = new List<MonsterData>();
			MonsterData monsterData = new MonsterData();
			monsterData.id = 1;
			monsterData.icon = "1";
			monsterData.model = GDataManager.ModeZhuJue;
			listPartner.Add(monsterData);
		}
		if (listPartner.Count > 0)
		{
			listPartner[0].name = Singleton<GDataManager>.Instance.playerData.GetName();
			MonsterData monsterData2 = listPartner[0];
			if (monsterData2.id == 0)
			{
				monsterData2.id = 1;
				monsterData2.icon = "1";
			}
		}
		return listPartner;
	}

	public List<MonsterData> GetRealPartners()
	{
		return listPartner;
	}

	public void Test_AddHPAndMP()
	{
		GetPartners();
		MonsterData monsterData = null;
		for (int i = 0; i < listPartner.Count; i++)
		{
			monsterData = listPartner[i];
			PartnerAttribute partnerAttribute = Singleton<GDataManager>.Instance.playerData.GetPartnerAttribute(monsterData.id);
			if (partnerAttribute != null)
			{
				MonsterData battlePartner = Singleton<GDataManager>.Instance.playerData.GetBattlePartner(monsterData.id);
				if (battlePartner != null)
				{
					int totalHP = battlePartner.GetTotalHP();
					partnerAttribute.AddHP(totalHP, totalHP);
					totalHP = battlePartner.GetTotalMP();
					partnerAttribute.AddMP(totalHP, totalHP);
				}
			}
		}
	}

	public bool ContainsTask(long taskId)
	{
		if (GetFinisthTask(taskId) != null || GetDoingTask(taskId) != null)
		{
			return true;
		}
		return false;
	}

	public MyTaskData GetDoingTaskOrFinisthTask(long taskId)
	{
		MyTaskData finisthTask = GetFinisthTask(taskId);
		if (finisthTask != null)
		{
			return finisthTask;
		}
		finisthTask = GetDoingTask(taskId);
		if (finisthTask != null)
		{
			return finisthTask;
		}
		return null;
	}

	public MyTaskData GetDoingTask(long taskId)
	{
		if (listDoTask != null)
		{
			for (int i = 0; i < listDoTask.Count; i++)
			{
				if (listDoTask[i].taskId == taskId)
				{
					return listDoTask[i];
				}
			}
		}
		return null;
	}

	public MyTaskData GetFinisthTask(long taskId)
	{
		if (listDidTask != null)
		{
			for (int i = 0; i < listDidTask.Count; i++)
			{
				if (listDidTask[i].taskId == taskId)
				{
					return listDidTask[i];
				}
			}
		}
		return null;
	}

	public void UpdateSecond()
	{
		changeMapTouch = false;
		if (listMapCollectUpdate != null && listMapCollectUpdate.Count > 0)
		{
			CollectData collectData = null;
			for (int num = listMapCollectUpdate.Count - 1; num >= 0; num--)
			{
				if (listMapCollectUpdate[num].seconds > 0)
				{
					listMapCollectUpdate[num].seconds--;
					if (listMapCollectUpdate[num].seconds == 0)
					{
						collectData = Singleton<GDataManager>.Instance.GetCollectDataById(listMapCollectUpdate[num].collectId);
						if (collectData != null)
						{
							if (listMapCollectUpdate[num].collectCount < collectData.count)
							{
								listMapCollectUpdate[num].AddCollectCount();
								if (listMapCollectUpdate[num].collectCount == 1 && mapId == listMapCollectUpdate[num].map)
								{
									changeMapTouch = true;
								}
							}
							else
							{
								listMapCollectUpdate.RemoveAt(num);
							}
						}
					}
				}
			}
		}
		if (listMapBattleUpdate != null && listMapBattleUpdate.Count > 0)
		{
			for (int num2 = listMapBattleUpdate.Count - 1; num2 >= 0; num2--)
			{
				if (listMapBattleUpdate[num2].seconds > 0)
				{
					listMapBattleUpdate[num2].seconds--;
					if (listMapBattleUpdate[num2].seconds == 0)
					{
						if (mapId == listMapBattleUpdate[num2].map)
						{
							changeMapTouch = true;
						}
						listMapBattleUpdate.RemoveAt(num2);
					}
				}
			}
		}
		if (changeMapTouch)
		{
			EventSystem.Fire(EventName.OnUpdateTouchs);
		}
		if (listPartner != null && listPartner.Count > 0)
		{
			onBattle = Battle.Instance != null;
			if (!onBattle)
			{
				totalSecond++;
			}
			for (int i = 0; i < listPartner.Count; i++)
			{
				MonsterData monsterData = listPartner[i];
				MonsterData monsterData2 = null;
				if (monsterData == null)
				{
					continue;
				}
				PartnerAttribute partnerAttribute = GetPartnerAttribute(monsterData.id);
				partnerAttribute.UpdateSecond();
				if (onBattle)
				{
					continue;
				}
				if (totalSecond % 5 == 0)
				{
					monsterData2 = GetBattlePartner(monsterData.id);
					partnerAttribute.AddHP(1, monsterData2.GetTotalHP());
				}
				if ((totalSecond & 0xA) == 10)
				{
					totalSecond = 0;
					if (monsterData2 == null)
					{
						monsterData2 = GetBattlePartner(monsterData.id);
					}
					partnerAttribute.AddMP(1, monsterData2.GetTotalMP());
				}
			}
		}
		if (dicTaskLib != null && dicTaskLib.Count > 0 && GameManager.Instance.GetCurrentServerTime() >= taskLibUpdateTime)
		{
			dicTaskLib.Clear();
		}
	}

	public void UpdateShopData(int shopId)
	{
		if (dicSaveShopData == null || dicSaveShopData.Count <= 0)
		{
			return;
		}
		long currentServerTime = GameManager.Instance.GetCurrentServerTime();
		List<int> list = null;
		foreach (SaveShopData value in dicSaveShopData.Values)
		{
			if (value.UpdateServerTime(currentServerTime))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(value.shopId);
			}
		}
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != shopId)
			{
				dicSaveShopData.Remove(list[i]);
			}
			else
			{
				GetSaveShopDataById(list[i])?.TimeToUpdateShop();
			}
		}
	}

	public MapCollectUpdate GetMapCollect(int map, int x, int y, int clollctId)
	{
		if (listMapCollectUpdate == null || listMapCollectUpdate.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < listMapCollectUpdate.Count; i++)
		{
			if (listMapCollectUpdate[i].EqualsPos(map, x, y, clollctId))
			{
				return listMapCollectUpdate[i];
			}
		}
		return null;
	}

	public MapCollectUpdate CreateMapCollect(int map, int x, int y, CollectData collectData)
	{
		MapCollectUpdate mapCollectUpdate = new MapCollectUpdate();
		mapCollectUpdate.map = map;
		mapCollectUpdate.x = x;
		mapCollectUpdate.y = y;
		mapCollectUpdate.collectId = collectData.id;
		mapCollectUpdate.collectCount = collectData.count;
		mapCollectUpdate.seconds = 0;
		if (listMapCollectUpdate == null)
		{
			listMapCollectUpdate = new List<MapCollectUpdate>();
		}
		listMapCollectUpdate.Add(mapCollectUpdate);
		return mapCollectUpdate;
	}

	public bool ContainsBattle(int map, int x, int y)
	{
		if (listMapBattleUpdate == null || listMapBattleUpdate.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < listMapBattleUpdate.Count; i++)
		{
			if (listMapBattleUpdate[i].EqualsPos(map, x, y))
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveItem(object data, int count = 1)
	{
		if (data is MyEuipData)
		{
			MyEuipData item = (MyEuipData)data;
			if (listMyEuipData != null && listMyEuipData.Count > 0)
			{
				listMyEuipData.Remove(item);
			}
		}
		else if (data is MyItemData)
		{
			MyItemData myItemData = (MyItemData)data;
			if (myItemData.count > count)
			{
				myItemData.count -= count;
			}
			else if (listMyItemData != null && listMyItemData.Count > 0)
			{
				listMyItemData.Remove(myItemData);
			}
		}
	}

	public int RemoveItemNew(object data, int count = 1, bool toDepot = false)
	{
		if (data is MyEuipData)
		{
			MyEuipData myEuipData = (MyEuipData)data;
			if (listMyEuipData != null && listMyEuipData.Count > 0)
			{
				GamePlaySingleton<RedPointManager>.Instance.UpDataXingLiangRedData(myEuipData.guid);
				listMyEuipData.Remove(myEuipData);
				return 0;
			}
		}
		else if (data is MyItemData)
		{
			MyItemData myItemData = (MyItemData)data;
			if (myItemData.addEuip != null)
			{
				GamePlaySingleton<RedPointManager>.Instance.UpDataXingLiangRedData(myItemData._guid);
				listMyEuipData.Remove(myItemData.addEuip);
				return 0;
			}
			MyItemData myItemData2 = listMyItemData.Find((MyItemData d) => myItemData._guid != null && d._guid == myItemData._guid);
			if (myItemData2 == null)
			{
				myItemData2 = listMyItemData.Find((MyItemData d) => d.itemId == myItemData.itemId);
			}
			if (myItemData2 != null)
			{
				if (myItemData.kidnapInfo == null)
				{
					if (count >= myItemData2.count)
					{
						GamePlaySingleton<RedPointManager>.Instance.UpDataXingLiangRedData(myItemData2._guid);
						listMyItemData.Remove(myItemData2);
						return 0;
					}
					myItemData2.count -= count;
					return myItemData2.count;
				}
				if (myItemData2.kidnapInfo != null && myItemData.kidnapInfo.npcId == myItemData2.kidnapInfo.npcId)
				{
					GamePlaySingleton<RedPointManager>.Instance.UpDataXingLiangRedData(myItemData2._guid);
					listMyItemData.Remove(myItemData2);
					GamePlaySingleton<CaptureManager>.Instance.CheckDelServantDeedItem(myItemData, toDepot);
				}
			}
		}
		Singleton<PlayerDataManager>.Instance.UpDataBagUI();
		return -1;
	}

	public void AddGold(int num)
	{
		gold += num;
		if (gold < 0)
		{
			gold = 0;
		}
		UIManager.Instance.ShowGetItemAddToList("item/gold", "<color=yellow>元宝</color>", num);
	}

	public void AddItem(int id, long num = 1L, int wearId = 0, bool showTip = true, MyKidnapInfo kidnap = null, MyItemData myIData = null, int quality = 0)
	{
		Singleton<PlayerDataManager>.Instance.AddItem(id, num, wearId, showTip, kidnap, myIData, quality);
	}

	public void AddItem(MyItemData myIData)
	{
		if (myIData != null)
		{
			if (myIData.addEuip != null)
			{
				List<MyEuipData> list = new List<MyEuipData>();
				list.Add(myIData.addEuip);
				Singleton<NpcManager>.Instance.AddEuipItemByNpc(list, null, null, showTip: true);
			}
			else
			{
				Singleton<PlayerDataManager>.Instance.AddItem(myIData.itemId, myIData.count, 0, showTip: true, null, myIData);
			}
		}
	}

	public MyItemData GetMyItemData(int id, bool lackFirst = false)
	{
		MyItemData result = null;
		if (listMyItemData == null)
		{
			GetListMyItemData();
			return result;
		}
		for (int i = 0; i < listMyItemData.Count; i++)
		{
			if (listMyItemData[i].itemId == id && (!lackFirst || listMyItemData[i].itemConf.最大叠加 > listMyItemData[i].count))
			{
				result = listMyItemData[i];
				break;
			}
		}
		return result;
	}

	public MyItemData GetMyDepotItemData(int id)
	{
		MyItemData result = null;
		List<MyItemData> depotItemDataList = GetDepotItemDataList(depotId);
		if (depotItemDataList == null || depotItemDataList.Count == 0)
		{
			return result;
		}
		for (int i = 0; i < depotItemDataList.Count; i++)
		{
			if (depotItemDataList[i].itemId == id)
			{
				result = depotItemDataList[i];
				break;
			}
		}
		return result;
	}

	public MyEuipData GetMyEuipData(int id)
	{
		MyEuipData result = null;
		if (listMyEuipData == null)
		{
			return null;
		}
		for (int i = 0; i < listMyEuipData.Count; i++)
		{
			if (listMyEuipData[i].quipId == id)
			{
				result = listMyEuipData[i];
				break;
			}
		}
		return result;
	}

	public int GetCountCanUseItem(int id)
	{
		int num = 0;
		if (listMyItemData == null)
		{
			GetListMyItemData();
			return num;
		}
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(id);
		if (gItemDataById != null)
		{
			foreach (MyItemData listMyItemDatum in listMyItemData)
			{
				if (listMyItemDatum.itemId == gItemDataById.id)
				{
					num += listMyItemDatum.count;
				}
			}
		}
		else
		{
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(id);
			if (gEquipData != null && listMyEuipData != null)
			{
				foreach (MyEuipData listMyEuipDatum in listMyEuipData)
				{
					if (listMyEuipDatum.quipId == gEquipData.id && listMyEuipDatum.wearId == 0)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	public bool HaveItem(int itemId, int num, int wearId = 0)
	{
		if (Singleton<GDataManager>.Instance.GetGEquipData(itemId) != null)
		{
			return GetCountMyQuipData(itemId, wearId) >= num;
		}
		return GetCountMyItemData(itemId) >= num;
	}

	public int GetCountMyQuipData(int id, int wearId = 0)
	{
		int num = 0;
		if (listMyEuipData != null)
		{
			for (int i = 0; i < listMyEuipData.Count; i++)
			{
				if (listMyEuipData[i].quipId == id && (wearId == -1 || listMyEuipData[i].wearId == wearId))
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetCountMyItemData(int id)
	{
		MyItemData myItemData = null;
		if (listMyItemData == null)
		{
			GetListMyItemData();
			return 0;
		}
		int num = 0;
		for (int i = 0; i < listMyItemData.Count; i++)
		{
			if (listMyItemData[i].itemId == id)
			{
				myItemData = listMyItemData[i];
				num += myItemData.count;
			}
		}
		return num;
	}

	public void WearEquip(string guid, int id)
	{
		if (listMyEuipData == null || listMyEuipData.Count == 0)
		{
			return;
		}
		for (int i = 0; i < listMyEuipData.Count; i++)
		{
			if (listMyEuipData[i].guid.Equals(guid))
			{
				listMyEuipData[i].wearId = id;
				break;
			}
		}
	}

	public void UseItem(MyItemData itemData, int num)
	{
		if (listMyItemData == null || listMyItemData.Count == 0 || !listMyItemData.Contains(itemData) || itemData.count < num)
		{
			return;
		}
		itemData.count -= num;
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(itemData.itemId);
		if (gItemDataById != null)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "使用" + gItemDataById.道具名 + " ", 0L);
			if (!string.IsNullOrEmpty(gItemDataById.按钮音效))
			{
				SoundManager.Instance.PlaySound(gItemDataById.按钮音效);
			}
		}
	}

	public List<MyEuipData> GetMyEuipByType(GProject.EquipType equipType)
	{
		List<MyEuipData> list = new List<MyEuipData>();
		if (listMyEuipData != null && listMyEuipData.Count > 0)
		{
			for (int i = 0; i < listMyEuipData.Count; i++)
			{
				if (listMyEuipData[i].wearId != 0)
				{
					continue;
				}
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(listMyEuipData[i].quipId);
				if (gEquipData != null)
				{
					if (gEquipData.GetEquipType() == equipType)
					{
						list.Add(listMyEuipData[i]);
					}
				}
				else
				{
					Debug.LogErrorFormat("装备在数据表中不存在 id:{0}", listMyEuipData[i].quipId);
				}
			}
		}
		return list;
	}

	public MyEuipData GetEuipDataByGuid(string guid)
	{
		if (listMyEuipData != null && listMyEuipData.Count > 0)
		{
			for (int i = 0; i < listMyEuipData.Count; i++)
			{
				if (listMyEuipData[i].guid == guid)
				{
					return listMyEuipData[i];
				}
			}
		}
		return null;
	}

	public List<MyEuipData> GetMySkinByType(GProject.SkinType skinType)
	{
		List<MyEuipData> list = new List<MyEuipData>();
		if (listMyEuipData != null && listMyEuipData.Count > 0)
		{
			for (int i = 0; i < listMyEuipData.Count; i++)
			{
				if (listMyEuipData[i].wearId != 0)
				{
					continue;
				}
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(listMyEuipData[i].quipId);
				if (gEquipData != null)
				{
					if (gEquipData.GetSkinType() == skinType)
					{
						list.Add(listMyEuipData[i]);
					}
				}
				else
				{
					Debug.LogErrorFormat("装备在数据表中不存在 id:{0}", listMyEuipData[i].quipId);
				}
			}
		}
		return list;
	}

	public List<MyEuipData> GetListMyEuipData()
	{
		if (listMyEuipData == null)
		{
			listMyEuipData = new List<MyEuipData>();
		}
		return listMyEuipData;
	}

	public List<MyEuipData> GetAllMyEuip(GProject.EquipType? type = null)
	{
		List<MyEuipData> list = new List<MyEuipData>();
		if (listMyEuipData != null && listMyEuipData.Count > 0)
		{
			for (int i = 0; i < listMyEuipData.Count; i++)
			{
				if ((!type.HasValue || listMyEuipData[i].itemConf.GetEquipType() == type.Value) && listMyEuipData[i].wearId == 0)
				{
					if (Singleton<GDataManager>.Instance.GetGEquipData(listMyEuipData[i].quipId) != null)
					{
						list.Add(listMyEuipData[i]);
						continue;
					}
					Debug.LogErrorFormat("装备在数据表中不存在 id:{0}", listMyEuipData[i].quipId);
				}
			}
		}
		return list;
	}

	public GEquipData GetMyEuipOnBody(int wearId, GProject.EquipType equipType)
	{
		if (listMyEuipData != null && listMyEuipData.Count > 0)
		{
			for (int i = 0; i < listMyEuipData.Count; i++)
			{
				if (listMyEuipData[i].wearId != wearId)
				{
					continue;
				}
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(listMyEuipData[i].quipId);
				if (gEquipData != null)
				{
					if (gEquipData.GetEquipType() == equipType)
					{
						return gEquipData;
					}
				}
				else
				{
					Debug.LogErrorFormat("装备在数据表中不存在 id:{0}", listMyEuipData[i].quipId);
				}
			}
		}
		return null;
	}

	public MyEuipData GetMyEuipDataOnBody(int wearId, GProject.SkinType skinType)
	{
		if (listMyEuipData != null && listMyEuipData.Count > 0)
		{
			int num = -1;
			for (int i = 0; i < listMyEuipData.Count; i++)
			{
				if (listMyEuipData[i].quipId <= 0)
				{
					num = i;
				}
				else
				{
					if (listMyEuipData[i].wearId != wearId)
					{
						continue;
					}
					GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(listMyEuipData[i].quipId);
					if (gEquipData != null)
					{
						if (gEquipData.GetSkinType() == skinType)
						{
							return listMyEuipData[i];
						}
					}
					else
					{
						Debug.LogErrorFormat("装备在数据表中不存在 id:{0}", listMyEuipData[i].quipId);
					}
				}
			}
			if (num > -1)
			{
				listMyEuipData.RemoveAt(num);
			}
		}
		return null;
	}

	public GEquipData GetSkinOnBody(int wearId, GProject.SkinType skinType)
	{
		if (listMyEuipData != null && listMyEuipData.Count > 0)
		{
			for (int i = 0; i < listMyEuipData.Count; i++)
			{
				if (listMyEuipData[i].wearId != wearId)
				{
					continue;
				}
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(listMyEuipData[i].quipId);
				if (gEquipData != null)
				{
					if (gEquipData.GetSkinType() == skinType)
					{
						return gEquipData;
					}
				}
				else
				{
					Debug.LogErrorFormat("装备在数据表中不存在 id:{0}", listMyEuipData[i].quipId);
				}
			}
		}
		return null;
	}

	public WeaponType GetWeaponType()
	{
		return GetMyEuipOnBody(listPartner[0].id, GProject.EquipType.武器)?.GetWeaponTypeSmall() ?? WeaponType.拳;
	}

	public List<GEquipData> GetAllMyEuipOnBody(int wearId)
	{
		List<GEquipData> list = new List<GEquipData>();
		if (listMyEuipData != null && listMyEuipData.Count > 0)
		{
			for (int i = 0; i < listMyEuipData.Count; i++)
			{
				if (listMyEuipData[i].wearId == wearId)
				{
					GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(listMyEuipData[i].quipId);
					if (gEquipData != null)
					{
						list.Add(gEquipData);
						continue;
					}
					Debug.LogErrorFormat("装备在数据表中不存在 id:{0}", listMyEuipData[i].quipId);
				}
			}
		}
		return list;
	}

	public MyEuipData GetMyEuipDataOnBody(int wearId, GProject.EquipType equipType)
	{
		if (listMyEuipData != null && listMyEuipData.Count > 0)
		{
			int num = -1;
			for (int i = 0; i < listMyEuipData.Count; i++)
			{
				if (listMyEuipData[i].quipId <= 0)
				{
					num = i;
				}
				else
				{
					if (listMyEuipData[i].wearId != wearId)
					{
						continue;
					}
					GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(listMyEuipData[i].quipId);
					if (gEquipData != null)
					{
						if (gEquipData.GetEquipType() == equipType)
						{
							return listMyEuipData[i];
						}
					}
					else
					{
						Debug.LogErrorFormat("装备在数据表中不存在 id:{0}", listMyEuipData[i].quipId);
					}
				}
			}
			if (num > -1)
			{
				listMyEuipData.RemoveAt(num);
			}
		}
		return null;
	}

	public bool WearItemOnBody(int wearId, int itemId, int _count)
	{
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(itemId);
		if (gEquipData != null)
		{
			MyEuipData myEuipDataOnBody = GetMyEuipDataOnBody(wearId, gEquipData.GetEquipType());
			if (myEuipDataOnBody != null && myEuipDataOnBody.quipId == itemId)
			{
				return true;
			}
		}
		else
		{
			if (Singleton<GDataManager>.Instance.GetGItemDataById(itemId) != null)
			{
				return GetCountMyItemData(itemId) >= _count;
			}
			UIManager.Instance.ShowGetItemAddToList(null, $"携带判断：不存在的道具id:<color=red>{itemId}</color>", 0L);
		}
		return false;
	}

	public void AddItems()
	{
	}

	public Point GetSavePoint(int pos)
	{
		int x = pos >> 16;
		int y = pos << 16 >> 16;
		return new Point(x, y);
	}

	public int ConvertToPosInt(int x, int y)
	{
		return (x << 16) + y;
	}

	public List<int> GetListOpenPos(int mapId, int mapSize)
	{
		List<int> value = null;
		if (dicMapOpenPos == null)
		{
			dicMapOpenPos = new Dictionary<int, List<int>>();
		}
		else
		{
			dicMapOpenPos.TryGetValue(mapId, out value);
		}
		if (value == null)
		{
			value = new List<int>(mapSize);
			dicMapOpenPos[mapId] = value;
		}
		return value;
	}

	public bool IsFogTile(int mapId, Point point)
	{
		if (mapId <= 0)
		{
			return false;
		}
		if (!Singleton<GDataManager>.Instance.GetMapConfigById(mapId).fog)
		{
			return false;
		}
		if (dicMapOpenPos == null || !dicMapOpenPos.TryGetValue(mapId, out var value))
		{
			return true;
		}
		if (value == null)
		{
			return false;
		}
		int item = ConvertToPosInt(point.X, point.Y);
		return !value.Contains(item);
	}

	public List<int> GetListTeamIds()
	{
		if (listTeamIds == null)
		{
			listTeamIds = new List<int>();
			teamId = 1000001;
			listTeamIds.Add(teamId);
		}
		return listTeamIds;
	}

	public List<int> GetListTeamByTeamId(int _teamId)
	{
		if (teamId == 0)
		{
			GetListTeamIds();
			_teamId = teamId;
		}
		List<int> value = null;
		if (dicTeam == null)
		{
			dicTeam = new Dictionary<int, List<int>>();
		}
		else
		{
			dicTeam.TryGetValue(_teamId, out value);
		}
		if (value == null)
		{
			value = GetListTeamDefault();
			dicTeam[_teamId] = value;
		}
		return value;
	}

	private List<int> GetListTeamDefault()
	{
		return new List<int>(8) { 0, 0, 0, 1, 0, 0, 0, 0 };
	}

	public SaveShopData GetSaveShopDataById(int shopId)
	{
		SaveShopData value = null;
		if (dicSaveShopData == null)
		{
			dicSaveShopData = new Dictionary<int, SaveShopData>();
		}
		else
		{
			dicSaveShopData.TryGetValue(shopId, out value);
		}
		if (value == null)
		{
			value = new SaveShopData();
			value.shopId = shopId;
			value.TimeToUpdateShop();
			dicSaveShopData.Add(shopId, value);
		}
		return value;
	}

	public bool ContainShopItem(int shopItem)
	{
		if (listOnlyShopItem != null)
		{
			return listOnlyShopItem.Contains(shopItem);
		}
		return false;
	}

	public void AddOnlyShopItem(int shopItem)
	{
		if (listOnlyShopItem == null)
		{
			listOnlyShopItem = new List<int>();
		}
		listOnlyShopItem.Add(shopItem);
	}

	public void AddDepotItem(object data, int count = 1)
	{
		if (depotId == -1)
		{
			return;
		}
		if (data is MyEuipData)
		{
			MyEuipData item = (MyEuipData)data;
			if (depotEuipDataDic == null)
			{
				depotEuipDataDic = new Dictionary<int, List<MyEuipData>>();
			}
			if (!depotEuipDataDic.TryGetValue(depotId, out var value))
			{
				value = new List<MyEuipData>();
				depotEuipDataDic.Add(depotId, value);
			}
			value.Add(item);
		}
		else
		{
			if (!(data is MyItemData))
			{
				return;
			}
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(((MyItemData)data).itemId);
			if (gItemDataById == null)
			{
				return;
			}
			MyItemData myDepotItemData = GetMyDepotItemData(gItemDataById.id);
			MyItemData myItemData = (MyItemData)data;
			if (myDepotItemData != null && gItemDataById.最大叠加 >= myDepotItemData.count + count)
			{
				myDepotItemData.count += count;
				return;
			}
			if (depotItemDataDic == null)
			{
				depotItemDataDic = new Dictionary<int, List<MyItemData>>();
			}
			if (!depotItemDataDic.TryGetValue(depotId, out var value2))
			{
				value2 = new List<MyItemData>();
				depotItemDataDic.Add(depotId, value2);
			}
			myDepotItemData = new MyItemData();
			myDepotItemData.itemId = gItemDataById.id;
			myDepotItemData.count = count;
			myDepotItemData.skillList = myItemData.skillList;
			myDepotItemData.skillIdList = myItemData.skillIdList;
			myDepotItemData.skillId = myItemData.skillId;
			myDepotItemData.zhudongId = myItemData.zhudongId;
			myDepotItemData.kidnapInfo = myItemData.kidnapInfo;
			value2.Add(myDepotItemData);
		}
	}

	public List<MyEuipData> GetDepotEuipDataList(int depotId)
	{
		if (depotEuipDataDic == null)
		{
			return new List<MyEuipData>();
		}
		if (depotEuipDataDic.TryGetValue(depotId, out var value))
		{
			return value;
		}
		return new List<MyEuipData>();
	}

	public List<MyItemData> GetDepotItemDataList(int depotId)
	{
		if (depotEuipDataDic == null)
		{
			return new List<MyItemData>();
		}
		if (depotItemDataDic.TryGetValue(depotId, out var value))
		{
			return value;
		}
		return new List<MyItemData>();
	}

	public void RemoveDepotItem(object data, int count = 1)
	{
		if (depotId == -1)
		{
			return;
		}
		if (data is MyEuipData)
		{
			MyEuipData item = (MyEuipData)data;
			if (depotEuipDataDic.TryGetValue(depotId, out var value) && value != null && value.Count > 0)
			{
				value.Remove(item);
			}
		}
		else if (data is MyItemData)
		{
			MyItemData myItemData = (MyItemData)data;
			List<MyItemData> value2;
			if (myItemData.count > count)
			{
				myItemData.count -= count;
			}
			else if (depotItemDataDic.TryGetValue(depotId, out value2) && value2 != null && value2.Count > 0)
			{
				value2.Remove(myItemData);
			}
		}
	}

	public bool IsItemOnDepot(MyItemData myItemData)
	{
		if (depotItemDataDic == null)
		{
			return false;
		}
		foreach (List<MyItemData> value in depotItemDataDic.Values)
		{
			if (value.Contains(myItemData))
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveDepotItem(int itemId, int count = 1)
	{
		if (!depotItemDataDic.TryGetValue(depotId, out var value) || value == null || value.Count == 0)
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			MyItemData myItemData = value[num];
			if (myItemData.itemId == itemId)
			{
				if (myItemData.count > count)
				{
					myItemData.count -= count;
					break;
				}
				if (myItemData.count == count)
				{
					value.RemoveAt(num);
					break;
				}
				value.RemoveAt(num);
				count -= myItemData.count;
			}
		}
	}

	public void RemoveDepotEquip(string guid)
	{
		if (!depotEuipDataDic.TryGetValue(depotId, out var value) || value == null || value.Count == 0)
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value[i].guid == guid)
			{
				value.RemoveAt(i);
				break;
			}
		}
	}

	public bool ContainsTouchId(int touchId)
	{
		if (dicSaveTouchObjPos == null)
		{
			return false;
		}
		return dicSaveTouchObjPos.ContainsKey(touchId);
	}

	public List<TouchObjPos> GetTouchObjPos(int mapId)
	{
		if (listTouchObjPos == null)
		{
			listTouchObjPos = new List<TouchObjPos>();
		}
		else
		{
			listTouchObjPos.Clear();
		}
		if (dicSaveTouchObjPos != null && dicSaveTouchObjPos.Count > 0)
		{
			foreach (TouchObjPos value in dicSaveTouchObjPos.Values)
			{
				if (value.mapId == mapId)
				{
					listTouchObjPos.Add(value);
				}
			}
			if (listTouchObjPos.Count > 0)
			{
				listTouchObjPos.Sort((TouchObjPos a, TouchObjPos b) => (int)(b.time - a.time));
			}
		}
		return listTouchObjPos;
	}

	public void SaveTouchObjPos(int touchId, int mapId, int x, int y)
	{
		TouchObjPos value = null;
		if (dicSaveTouchObjPos == null)
		{
			dicSaveTouchObjPos = new Dictionary<int, TouchObjPos>();
		}
		else
		{
			dicSaveTouchObjPos.TryGetValue(touchId, out value);
		}
		if (value == null)
		{
			value = new TouchObjPos();
		}
		value.id = touchId;
		value.mapId = mapId;
		value.x = x;
		value.y = y;
		value.time = GameManager.Instance.GetCurrentServerTime();
		dicSaveTouchObjPos[touchId] = value;
	}

	public GProject.Data.TaskData GetDoingTaskIsTaskLib(TaskLibData taskLibData)
	{
		GProject.Data.TaskData result = null;
		List<long> listTaskIds = taskLibData.GetListTaskIds();
		if (listTaskIds.Count == 0)
		{
			return result;
		}
		GetListDoTask();
		MyTaskData myTaskData = null;
		for (int i = 0; i < listDoTask.Count; i++)
		{
			myTaskData = listDoTask[i];
			if (listTaskIds.Contains(myTaskData.taskId))
			{
				return Singleton<GDataManager>.Instance.GetTaskDataById(myTaskData.taskId);
			}
		}
		return result;
	}

	public bool IsMoonthCardValid()
	{
		if (moonthCardTime == 0L)
		{
			return false;
		}
		if (GameManager.Instance != null && moonthCardTime < GameManager.Instance.GetCurrentServerTime())
		{
			moonthCardTime = 0L;
			moonthCardUpdateTime = 0L;
			return false;
		}
		return true;
	}

	public void GetMoonthCard()
	{
		moonthCardUpdateTime = GameManager.Instance.GetCurrentServerTime();
		moonthCardTime = 2592000000u + moonthCardUpdateTime;
	}

	public void UpdateMooshCard()
	{
		if (IsMoonthCardValid())
		{
			DateTime currentServerDateTime = GameManager.Instance.GetCurrentServerDateTime();
			DateTime dateTimeByMilliseconds = TimeUtil.GetDateTimeByMilliseconds(moonthCardUpdateTime);
			if (currentServerDateTime.DayOfYear != dateTimeByMilliseconds.DayOfYear)
			{
				moonthCardUpdateTime = GameManager.Instance.GetCurrentServerTime();
				gold += 30;
				UIManager.Instance.ShowGetItemAddToList("item/gold", "【月卡奖励】<color=yellow>元宝</color>", 30L);
				SP += 20;
				UIManager.Instance.ShowGetItemAddToList(null, "【月卡奖励】<color=yellow>精力</color>", 20L);
				sliver += 2000L;
				UIManager.Instance.ShowGetItemAddToList("item/silver", "【月卡奖励】<color=yellow>银子</color> +2两", 0L);
			}
		}
	}

	public bool GetAutoSkillById(int partnerId)
	{
		bool value = false;
		if (dicAutoSkill != null)
		{
			dicAutoSkill.TryGetValue(partnerId, out value);
		}
		return value;
	}

	public void SetAutoSkill(int partnerId, bool autoSkill)
	{
		if (dicAutoSkill == null)
		{
			dicAutoSkill = new Dictionary<int, bool>();
		}
		dicAutoSkill[partnerId] = autoSkill;
	}

	public void InitPlayerMTaskModData(Mod_Task mainTaskMod)
	{
		if (mainTaskMod == null)
		{
			return;
		}
		mTaskData.modGuid = mainTaskMod.guid;
		mTaskData.updatedTime = mainTaskMod.Handle.UpdatedTime;
		foreach (NPCData nPCData in mainTaskMod.NPCDataList)
		{
			mTaskData.NPCDataList.Add(nPCData.Copy());
		}
		foreach (ModTaskUnitInfo taskUnitInfo in mainTaskMod.TaskUnitInfos)
		{
			if (!taskUnitInfo.isActive || taskUnitInfo.taskGraph == null)
			{
				continue;
			}
			foreach (Node node in taskUnitInfo.taskGraph.nodes)
			{
				if (node is TaskStartNode)
				{
					TaskStartNode taskStartNode = node as TaskStartNode;
					mTaskData.AddMTaskNodeData(taskUnitInfo, taskStartNode);
				}
			}
		}
	}

	public void InitPlayerModDataOnWorldGenEnd()
	{
		try
		{
			InitPlayerMTaskNpcData();
			UpdateNpcFullLengthData();
		}
		catch (Exception ex)
		{
			Debug.LogError("InitPlayerModDataOnWorldGenEnd error:" + ex.Message);
		}
	}

	public void UpdatePlayerModDataOnEnterGame()
	{
		try
		{
			if (activeModList.Count == 0 && m_touch != null)
			{
				MonoSingleton<ModActiveManager>.Instance.InitNewPlayerActiveModInfos(this);
				mTaskData.finishNpcDataInit = true;
				InitPlayerMTaskNpcData();
			}
			UpdatePlayerMTaskModData();
			UpdateNpcFullLengthData();
		}
		catch (Exception ex)
		{
			Debug.LogError("InitPlayerModDataOnWorldGenEnd error:" + ex.Message);
		}
	}

	public void InitPlayerMTaskNpcData()
	{
		if (m_touch == null)
		{
			Debug.LogError("模组NPC 初始化失败，时机不对");
			mTaskData.finishNpcDataInit = true;
			return;
		}
		int num = 2000000000;
		foreach (NPCData nPCData in mTaskData.NPCDataList)
		{
			nPCData.touchId = num++;
			if (m_touch.ContainsKey(nPCData.touchId))
			{
				Debug.LogError($"模组NPC id与内置npc重复, touchId:{nPCData.touchId}");
			}
			else
			{
				m_touch.Add(nPCData.touchId, nPCData);
			}
		}
		mTaskData.finishNpcDataInit = true;
	}

	public void UpdatePlayerMTaskModData()
	{
		if (mTaskData == null || !mTaskData.finishNpcDataInit)
		{
			return;
		}
		Mod_Task currActiveMainTaskMod = Mod_Task.CurrActiveMainTaskMod;
		if (currActiveMainTaskMod == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(mTaskData.modGuid) && !string.IsNullOrEmpty(currActiveMainTaskMod.guid))
		{
			InitPlayerMTaskModData(currActiveMainTaskMod);
			InitPlayerMTaskNpcData();
			PlayerActiveModInfo info = new PlayerActiveModInfo();
			info.publishedFileId = (currActiveMainTaskMod.Handle.ActiveInfo.isDebugMod ? currActiveMainTaskMod.Handle.ActiveInfo.publishedFileId : PublishedFileId_t.Invalid);
			if (currActiveMainTaskMod.Handle.ActiveInfo.isDebugMod)
			{
				info.name = ModProjManager.currDebugModProj.name;
			}
			else
			{
				MonoSingleton<SteamWorkshop>.Instance.ReqQuerySingleWorkshopItemDetail(currActiveMainTaskMod.Handle.ActiveInfo.publishedFileId, delegate(SteamUGCDetails_t detail)
				{
					info.name = detail.m_rgchTitle;
				});
			}
			info.isMainTaskMod = true;
			activeModList.Add(info);
		}
		else
		{
			if (mTaskData.modGuid != currActiveMainTaskMod.guid)
			{
				return;
			}
			int num = ((mTaskData.NPCDataList.Count > 0) ? mTaskData.NPCDataList.Select((NPCData d) => d.touchId).Max() : 2000000000);
			foreach (NPCData npc in currActiveMainTaskMod.NPCDataList)
			{
				if (mTaskData.NPCDataList.Find((NPCData d) => d.guid == npc.guid) == null)
				{
					NPCData nPCData = npc.Copy();
					num = (nPCData.touchId = num + 1);
					if (m_touch.ContainsKey(nPCData.touchId))
					{
						Debug.LogError($"模组NPC id与内置npc重复, touchId:{npc.touchId}");
						continue;
					}
					m_touch.Add(nPCData.touchId, nPCData);
					mTaskData.NPCDataList.Add(nPCData);
				}
			}
			if (mTaskData.updatedTime != currActiveMainTaskMod.Handle.UpdatedTime)
			{
				for (int num3 = mTaskData.NPCDataList.Count - 1; num3 >= 0; num3--)
				{
					NPCData npc2 = mTaskData.NPCDataList[num3];
					NPCData nPCData2 = currActiveMainTaskMod.NPCDataList.Find((NPCData d) => d.guid == npc2.guid);
					if (nPCData2 != null)
					{
						if (npc2.touchId <= 0)
						{
							num = (nPCData2.touchId = num + 1);
						}
						else
						{
							nPCData2.touchId = npc2.touchId;
							nPCData2.inTeam = npc2.inTeam;
						}
						mTaskData.NPCDataList[num3] = nPCData2.Copy();
						m_touch[nPCData2.touchId] = mTaskData.NPCDataList[num3];
					}
				}
				mTaskData.updatedTime = currActiveMainTaskMod.Handle.UpdatedTime;
			}
			foreach (ModTaskUnitInfo taskUnitInfo in currActiveMainTaskMod.TaskUnitInfos)
			{
				if (!taskUnitInfo.isActive || taskUnitInfo.taskGraph == null)
				{
					continue;
				}
				foreach (Node node in taskUnitInfo.taskGraph.nodes)
				{
					if (node is TaskStartNode && node.guid != null && !mTaskData.MTaskNodeDataDic.ContainsKey(node.guid))
					{
						TaskStartNode taskStartNode = node as TaskStartNode;
						mTaskData.AddMTaskNodeData(taskUnitInfo, taskStartNode);
					}
				}
			}
		}
	}

	public void UpdateNpcFullLengthData()
	{
		if (m_touch == null)
		{
			return;
		}
		TouchData value;
		foreach (KeyValuePair<int, NPCData> item in m_touch)
		{
			if (Singleton<GDataManager>.Instance.dicTouchData_orignal.TryGetValue(item.Key, out value))
			{
				string text = item.Value.avatarName;
				int originalStoryNpcFullLengthIndex = MonoSingleton<ModResManager>.Instance.GetOriginalStoryNpcFullLengthIndex(item.Key);
				string text2 = MonoSingleton<ModResManager>.Instance.ModifyAvatarStrByFullLenthIndex(text, originalStoryNpcFullLengthIndex);
				item.Value.avatarName = text2;
			}
		}
		if (isSandBoxMode)
		{
			List<NPCData> list = m_nPCDataDic.Values.Where((NPCData d) => d.IsSjNpcFromTouch).ToList();
			IEnumerable<NPCData> collection = m_DeadNpcDataDic.Values.Where((NPCData d) => d.IsSjNpcFromTouch);
			list.AddRange(collection);
			foreach (NPCData item2 in list)
			{
				if (Singleton<GDataManager>.Instance.dicTouchData_orignal.TryGetValue(item2.idFromTouch, out value))
				{
					string text3 = item2.avatarName;
					int originalStoryNpcFullLengthIndex2 = MonoSingleton<ModResManager>.Instance.GetOriginalStoryNpcFullLengthIndex(item2.idFromTouch);
					string text4 = MonoSingleton<ModResManager>.Instance.ModifyAvatarStrByFullLenthIndex(text3, originalStoryNpcFullLengthIndex2);
					item2.avatarName = text4;
				}
			}
		}
		foreach (KeyValuePair<int, int> item3 in Mod_Avatar.CurrAllStoryNpcFullLengthMap)
		{
			int touchId = item3.Key;
			int value2 = item3.Value;
			m_touch.TryGetValue(touchId, out var value3);
			if (isSandBoxMode && value3 == null)
			{
				value3 = m_nPCDataDic.Values.FirstOrDefault((NPCData d) => d.idFromTouch == touchId);
			}
			if (value3 != null)
			{
				string text5 = MonoSingleton<ModResManager>.Instance.ModifyAvatarStrByFullLenthIndex(value3.avatarName, value2);
				value3.avatarName = text5;
			}
		}
	}

	public bool IsCapture()
	{
		return false;
	}

	public bool IsServant()
	{
		return false;
	}

	public bool IsAlive()
	{
		return true;
	}

	public bool IsPartner()
	{
		return false;
	}

	public bool IsOnBattleTeam()
	{
		return false;
	}

	public bool CanJoinBattle()
	{
		return true;
	}

	public bool IsCaptureOnGang()
	{
		return false;
	}

	public Point GetPoint()
	{
		return playerEntity.GetPoint();
	}

	public int GetMapId()
	{
		return mapId;
	}

	public bool CanMotion()
	{
		return true;
	}

	public void AddLife(string life)
	{
	}

	public void AddPlayerArrestNum(int num)
	{
		GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(num);
	}

	public void SetPlayerAreaPrestige(int num)
	{
		AreaPrestigeHelper.ChangeCurrentAreaPrestige(num);
	}

	public string GetAttributeName(bool mustShow = false)
	{
		return Singleton<UIRoleAttributeDataManager>.Instance.GetAttributeName(attribute);
	}

	public bool IsOnMyHouse()
	{
		if (houseIdList == null)
		{
			return false;
		}
		Point point = GetPoint();
		Dictionary<int, HouseData> dicHouseData = Singleton<GDataManager>.Instance.dicHouseData;
		foreach (int houseId in houseIdList)
		{
			if (dicHouseData.TryGetValue(houseId, out var value) && value.mapId == MapManager.Instance.GetCurrMapId() && FunTool.GetDirectDis(FunTool.GetPoint(value.point), point) <= value.safeRange)
			{
				return true;
			}
		}
		return false;
	}

	public void RepairJiaoQing()
	{
		if (JiaoQing == null)
		{
			return;
		}
		foreach (KeyValuePair<string, List<int>> item in JiaoQing)
		{
			string key = item.Key;
			if (key != "ChouDi" || item.Value == null)
			{
				continue;
			}
			foreach (int item2 in item.Value)
			{
				Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item2)?.AddJiaoQing(key, 1, silence: true);
			}
		}
	}

	public void GiveDLCItems()
	{
		if (SteamHelper.HasDLC_deluxe() && !giveDLCItems)
		{
			AddItem(908236, 1L);
			AddItem(908237, 1L);
			giveDLCItems = true;
		}
	}

	public bool IsPregnancy()
	{
		if (pregnancyData != null)
		{
			return !pregnancyData.IsDefault();
		}
		return false;
	}

	public bool IsDescendant(IJiaoQingable target)
	{
		return false;
	}

	public void Pregnancy(int fatherId)
	{
		GamePlaySingleton<NpcSpawnManager>.Instance.OnPregnant(this, fatherId);
	}

	public void ChildBirth()
	{
		GamePlaySingleton<NpcSpawnManager>.Instance.ChildBirth(this);
	}

	public void AddFullness(int delta, bool tip = true)
	{
		int num = fullness;
		fullness += delta;
		int num2 = fullness - num;
		if (num2 != 0)
		{
			EventSystem.Fire(EventName.OnPlayerFullnessChange, num2);
			if (tip && num2 != 0)
			{
				string text = ((num2 > 0) ? $"+{num2}" : num2.ToString());
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("PlayerFullnessChangeTip", text), 0L);
			}
			int hungerThreshold = NpcActionUtil.worldTimeConfig.hungerThreshold;
			if (num2 < 0 && fullness <= hungerThreshold)
			{
				(int, int) fullnessReduceConf = NpcActionUtil.worldTimeConfig.GetFullnessReduceConf();
				long num3 = WorldTime.CurrTime - (delta + num) * fullnessReduceConf.Item1 / fullnessReduceConf.Item2;
				lastHungerReduceSpTime = num3;
				Singleton<PlayerDataManager>.Instance.SetMapBuffer(SandBoxManager.HungerBuffId, show: true);
			}
			if (num2 > 0 && fullness > hungerThreshold)
			{
				lastHungerReduceSpTime = 0L;
				Singleton<PlayerDataManager>.Instance.SetMapBuffer(SandBoxManager.HungerBuffId, show: false);
			}
		}
	}

	public bool IsMyGroupGang(int targetGangId)
	{
		return GangGroup.IsSameGangGroup(targetGangId, gang);
	}

	public GangGroup GetMyGangGroup()
	{
		return GangGroup.Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gang));
	}

	public RuntimeGangData GetMyGroupMainGang()
	{
		return GangGroup.Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gang))?.GetMainGang() ?? null;
	}
}
