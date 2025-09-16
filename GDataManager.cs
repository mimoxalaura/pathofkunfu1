using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using ActionFrame.Runtime;
using BattleScene;
using Cysharp.Threading.Tasks;
using ECA;
using Gamepad.Config;
using GProject;
using GProject.Data;
using ThreadPooling;
using UI.Data;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;
using WorldEvolution.Brothel.Data;

public class GDataManager : Singleton<GDataManager>
{
	public DebugConfig debugConfig;

	public Dictionary<string, SimpleLang> dic_LangCX;

	public Dictionary<long, GProject.Data.TaskData> dicTask_normal;

	public Dictionary<long, GProject.Data.TaskData> dicTask_sandbox;

	private Dictionary<int, List<GProject.Data.TaskData>> dictMapTask_noraml;

	private Dictionary<int, List<GProject.Data.TaskData>> dictMapTask_sandbox;

	public Dictionary<int, GEquipData> dicGEquipData;

	public List<GProject.Data.TaskData> listTaskData_normal;

	public List<GProject.Data.TaskData> listTaskData_sandbox;

	public List<GProject.Data.TaskData> listMainTaskData_normal;

	public List<GProject.Data.TaskData> listMainTaskData_sandbox;

	public Dictionary<int, GItemData> dicGItemData1;

	public Dictionary<int, GItemData> dicGItemData2;

	public Dictionary<int, GItemData> dicGItemData3;

	public Dictionary<int, GItemData> dicGItemData4;

	public Dictionary<int, GItemData> dicGItemData5;

	public Dictionary<int, GItemData> dicGItemData6;

	public Dictionary<int, GItemData> dicGItemData7;

	public Dictionary<int, GItemData> dicGItemData8;

	public Dictionary<int, GItemData> dicGItemData9;

	public Dictionary<int, GItemData> dicItemDataAll;

	public Dictionary<int, CurrencyData> dicCurrencyDataAll;

	public Dictionary<int, CookBookData> dicCookBookData;

	public Dictionary<int, CookLvData> dicCookLvDataAll;

	public Dictionary<int, WuxueData> dicWuxueData;

	public Dictionary<int, WuxueItemData> dicWuxueItemData;

	public Dictionary<int, WuxueLevelData> dicWuxueLevelData;

	public Dictionary<int, XinJueData> dicXinJueDataData;

	public Dictionary<int, LibraryData> listLibraryData;

	public Dictionary<int, LibraryAttributeGl> listLibraryAttributeGl;

	public Dictionary<string, LibraryAttributeText> dicLibraryAttributeText;

	public Dictionary<int, WuQiJiBenShuXingBai> wuQiJiBenShuXingBai;

	public Dictionary<int, LibraryMonsterQualityData> listLibraryMonsterQualityDic;

	public Dictionary<int, MonsterData> dicMonsterDataEasy;

	public Dictionary<int, MonsterData> dicMonsterData;

	public Dictionary<int, MonsterData> dicMonsterDataHard;

	public Dictionary<int, MonsterData> dicMonsterDataHardEX;

	public Dictionary<int, MonsterTeamData> dicMonsterTeamData;

	public Dictionary<int, MonsterAddSxData> dicMonsterAddSxData;

	public Dictionary<long, MonsterModleData> dicMonsterModleData;

	public Dictionary<int, MonsterLvData> dicMonsterLvData;

	public Dictionary<int, MonsterOtherRewardData> dicMonsterOtherRewardData;

	public Dictionary<string, GSpineAnimationData> dicGSpineAnimationData;

	public Dictionary<int, ShopData> dicShopData;

	public List<ShopItemData> listShopItemData;

	public Dictionary<int, LevelUPData> dicLevelUPData;

	public List<RealmData> listRealmData;

	public Dictionary<int, QualityColorData> dicQualityColorData;

	public Dictionary<string, LanguageData> languageDataText;

	public Dictionary<int, AvatarData> dicAvatarData;

	public Dictionary<int, NpcAgeAvatarData> dicNpcAgeAvatarData;

	public Dictionary<int, BattleHuXuData> dicBattleHuXuData;

	public Dictionary<int, WorldParameterData> m_worldParameterDataDic;

	public Dictionary<int, GangData> m_gangDataDic;

	public Dictionary<int, GangLvData> m_gangLvDataDic;

	public Dictionary<int, GangNameData> m_gangNameDataDic;

	public Dictionary<int, GangOrderData> m_gangOrderDataDic;

	public Dictionary<int, GangTaskData> m_gangTaskDataDic;

	public Dictionary<int, GangStationData> gangStationDict;

	public Dictionary<int, GangStationTypeData> gangStationTypeDict;

	public Dictionary<int, GangPropertyData> gangPropertyDict;

	public GangStationDialogData gangStationDialog;

	public Dictionary<string, ExplainData> m_explainDataDic;

	public Dictionary<string, ExplainData> m_paramMapDic;

	public Dictionary<int, SectData> m_sectDataDic;

	public Dictionary<int, BornData> m_bornDataDic;

	public Dictionary<int, LikeData> m_likeDataDic;

	public Dictionary<int, LichangData> m_lichangDataDic;

	public Dictionary<int, FameData> m_fameDataDic;

	public Dictionary<int, FriendsData> m_friendsDataDic;

	public Dictionary<int, CharacteristicData> m_characteristicDataDic;

	public Dictionary<int, DotData> m_dotDataDic;

	public Dictionary<int, CityData> m_cityDataDic;

	public Dictionary<int, KongDiData> m_kongDiDataDic;

	public Dictionary<int, SpawnData> m_spawnDataDic;

	public Dictionary<int, JobData> m_jobDataDic;

	public Dictionary<int, AttributeData> m_attributeDataDic;

	public Dictionary<int, WordNameData> m_anmeDataDic;

	public Dictionary<int, TipsData> m_tipsDataDic;

	public Dictionary<int, GetCjTaskData> m_getCjTaskDataDic;

	public Dictionary<int, CollateralsData> m_collateralsDataDic;

	public Dictionary<int, AcupointData> m_acupointDataDic;

	public Dictionary<int, AuxiliaryData> m_auxiliaryDataDic;

	public Dictionary<int, NpcXingWeiData> m_npcXingWeiDataDic;

	public Dictionary<int, NpcXingWeiTalkData> m_npcXingWeiTalkDataDic;

	public Dictionary<int, MiJuanData> m_miJuanDataDic;

	public Dictionary<int, MiJuanNewData> m_miJuanDataNewDic;

	public Dictionary<int, MiJuanCaoData> m_miJuanCaoDataDic;

	public Dictionary<int, MiJuanDataShuXing> m_miJuanCaoDataShuXingDic;

	public Dictionary<int, MilitaryAttacheData> m_militaryAttacheDataDic;

	public Dictionary<int, ShopData> m_dicShopData;

	public Dictionary<int, ShopItemData> m_listShopItemData;

	public Dictionary<string, AvatarPosData> dicAvatarPosData;

	public Dictionary<int, UIAwardData> dicUIAwardData;

	public Dictionary<string, SkillGrowData> dicSkillGrowData;

	public Dictionary<int, AptitudeData> dicAptitudeData;

	public Dictionary<int, ZbFjShuXingData> dicZbFjShuXingData;

	public Dictionary<int, ZbHouZuiData> dicZbHouZuiData;

	public Dictionary<int, ZbDiaoLuoData> dicZbDiaoLuoData;

	public List<WindowData> WindowData;

	public Dictionary<int, SettingData> SettingData;

	public Dictionary<int, GamepadEventConfig> GamepadEventConfigs;

	public Dictionary<string, KeyCodeConfig> KeyCodeConfigs;

	public List<SettingOtherData> SettingOtherData;

	public bool SettingDataLoaded;

	public Dictionary<int, WuqiTypeData> m_wuqiTypeData;

	public Dictionary<string, MapBufferData> m_mapBufferData;

	public Dictionary<int, MapTextData> m_mapTextData;

	public Dictionary<int, MapCameraData> m_mapCameraData;

	public Dictionary<int, RefreshTalkData> m_refreshTalkData;

	public Dictionary<int, RefreshData> m_refreshData;

	public Dictionary<int, TaskFreezeData> m_taskFreezeData_normal;

	public Dictionary<int, TaskFreezeData> m_taskFreezeData_sandbox;

	public Dictionary<int, ChangeHairData> dicChangeHairMaleData;

	public Dictionary<int, ChangeHairData> dicChangeHairFeMaleData;

	public Dictionary<int, NpcAiData> dicNpcAiData;

	public Dictionary<int, List<int>> m_changeHairMale = new Dictionary<int, List<int>>();

	public Dictionary<int, List<int>> m_changeHairFeMale = new Dictionary<int, List<int>>();

	public Dictionary<string, BattleTeXiaoFeMalePos> dicBattleTeXiaoFeMalePosData = new Dictionary<string, BattleTeXiaoFeMalePos>();

	public Dictionary<string, BattleTeXiaoFeMalePos> dicBattleTeXiaoMalePosData = new Dictionary<string, BattleTeXiaoFeMalePos>();

	public Dictionary<int, JingJieLvXiData> dicJingJieLvXiData;

	public Dictionary<int, JingJieLvData> dicJingJieLvData;

	public Dictionary<int, PassiveSkillData> passiveSkillDataDict;

	public Dictionary<int, EffectData> effectDataDict;

	public Dictionary<int, ECA.BuffData> buffDataDict;

	public Dictionary<int, FinshingData> FinshingDataDic;

	public Dictionary<int, SkinEquipData> allSkinEquipConfig;

	public Dictionary<int, TouchPosData> dicTouchPosData;

	public Dictionary<int, NpcSpawnGlobalConf> dicNpcSpawnGlobalConf;

	public Dictionary<int, NpcScoutGlobalConf> dicNpcScoutGlobalConf;

	public Dictionary<int, BetShopConfigData> dicBetShopConfigData;

	public Dictionary<int, BetShopTalkData> dicBetShopTalkData;

	public Dictionary<int, BetShopLipsData> dicBetShopLipsData;

	public Dictionary<int, BetShopBetData> dicBetShopBetData;

	public Dictionary<int, SkillTaskData> dicSkillTaskData;

	public Dictionary<int, SkillLv> dicSkillLvData;

	public Dictionary<int, SkillValue> dicSkillValueData;

	public Dictionary<int, SeartBattleData> dicSeartBattleData;

	public Dictionary<int, SeartRewardData> dicSeartRewardData;

	public int m_maleNowHairNum = 1;

	public int m_femMaleNowHairNum = 1;

	private List<string> allMaleNoShowImages = new List<string>();

	public Dictionary<int, List<string>> allMaleNoShowIndexImages = new Dictionary<int, List<string>>();

	public Dictionary<int, List<string>> allFeMaleNoShowIndexImages = new Dictionary<int, List<string>>();

	private List<string> allFeMaleNoShowImages = new List<string>();

	[HideInInspector]
	public Dictionary<int, TaskLabelName> dicTaskLabelName;

	public Dictionary<int, InbornData> m_inbornDataDic;

	[HideInInspector]
	public Dictionary<int, AwardData> dicAwardData;

	[SerializeField]
	public Transform[] transTips;

	public static string DataPath = null;

	public static string HeadPath = null;

	public static string IconPath = null;

	public static string HeadPathYuan = null;

	public static string HeadPathTalk = null;

	public static string AvatarPath = null;

	public static string AvatarSiwangPath = null;

	public static string BattleMapPath = null;

	public static string BattleMapPathNight = null;

	public string ExcelPath;

	public float time;

	public float serverTime;

	public LightTypeGMap m_currTianSe;

	[HideInInspector]
	public PlayerData playerData;

	[HideInInspector]
	public InfoSettingData infoSettingData;

	[HideInInspector]
	public List<TouchData> listTouchDatas_normal;

	[HideInInspector]
	public List<TouchData> listTouchDatas_sandbox;

	[HideInInspector]
	public Dictionary<int, TouchData> dicTouchData_normal = new Dictionary<int, TouchData>();

	[HideInInspector]
	public Dictionary<int, TouchData> dicTouchData_sandbox = new Dictionary<int, TouchData>();

	[HideInInspector]
	public Dictionary<int, TouchData> dicTouchData_normal_orignal;

	[HideInInspector]
	public Dictionary<int, TouchData> dicTouchData_sandbox_orignal;

	[HideInInspector]
	public Dictionary<int, TouchData> dicNpcFromTouchData_sandbox = new Dictionary<int, TouchData>();

	[HideInInspector]
	public Dictionary<string, EnvironmentSoundData> dicEnvironmentSoundData;

	[HideInInspector]
	public Dictionary<int, BoxData> dicBoxData;

	[HideInInspector]
	public Dictionary<int, BoxPointData> dicBoxPointData;

	[HideInInspector]
	public Dictionary<int, BoxShowStyle> dicBoxShowStyle;

	[HideInInspector]
	public Dictionary<int, MapConfig> dicMapConfig;

	[HideInInspector]
	public Dictionary<int, MapPathConfig> MapPathConfig;

	public Dictionary<int, MapPathCostConfig> mapPathCostConfig;

	[HideInInspector]
	public Dictionary<int, TeamData> dicTeamData;

	[HideInInspector]
	public Dictionary<int, SorceryData> dicSorceryData;

	[HideInInspector]
	public Dictionary<int, TalentData> dicTalentData;

	[HideInInspector]
	public Dictionary<int, FetterData> dicFetterData;

	[HideInInspector]
	public List<FetterData> listFetterData;

	[HideInInspector]
	public Dictionary<int, PartnerDataNew> dicPartnerDataNew;

	[HideInInspector]
	public Dictionary<int, CollectData> dicCollectData;

	private List<PartyData> listPartyData;

	[HideInInspector]
	public Dictionary<int, PartyData> dicPartyData;

	[HideInInspector]
	public Dictionary<int, TaskLibData> dicTaskLibData;

	private Dictionary<int, GProject.Data.BuffData> dicBuffData;

	private Dictionary<int, ReadData> dicReadData;

	private Dictionary<int, SkinData> dicSkinData;

	private Dictionary<int, GuideData> dicGuideData;

	private Dictionary<int, MallData> dicMallData;

	[HideInInspector]
	public List<MallData> listMallData;

	public Dictionary<string, BattleMethod> dicBattleMethod;

	private Dictionary<string, BattleAIData> dicBattleAIData;

	private Dictionary<string, BattleStateData> dicBattleStateData;

	private Dictionary<string, BattleConfigData> dicBattleConfigData;

	public Dictionary<int, BattleXinJueData> dicBattleXinJueData;

	public Dictionary<int, BattleQingjiSkillData> dicBattleQingjiData;

	public Dictionary<int, BattleZhongjiSkillData> dicBattleZhongjiData;

	public Dictionary<int, BattleSanxueSkillData> dicBattleSanxueData;

	private Dictionary<int, BattleBuffData> dicBattleBuffData;

	private Dictionary<int, BattleBuffTypeData> dicBattleBuffTypeData;

	private Dictionary<int, BattleFlyItemData> dicBattleFlyItemData;

	private Dictionary<int, BattleFlyItemDamageData> dicBattleFlyItemDamageData;

	public Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData;

	public Dictionary<int, BattleWuxueToSkillData> dicWeaponIdBattleWuxueToSkillData;

	public Dictionary<string, BattleSkillData> dicBattleSkillData;

	private Dictionary<string, BattleSkillData> dicBattleSkillDataKeyStateName;

	private Dictionary<int, BattleJiaoBenData> dicBattleJiaoBenData;

	[HideInInspector]
	public Dictionary<int, BattleResData> dicBattleResData;

	[NonSerialized]
	public Dictionary<int, BattleSceneData> dicBattleSceneData;

	[NonSerialized]
	public List<BattleSceneOpenArea> listBattleSceneOpenArea;

	[NonSerialized]
	public Dictionary<int, BattleSceneOpenArea> dicBattleSceneOpenArea;

	[NonSerialized]
	public List<BattleSceneData> listBattleSceneData;

	[NonSerialized]
	public List<BattleGroupData> listBattleGroupData;

	[NonSerialized]
	public Dictionary<int, BattleGroupData> dicBattleGroupData;

	[NonSerialized]
	public List<BattleTouchData> listBattleTouchData;

	[NonSerialized]
	public Dictionary<int, BattleTouchData> dicBattleTouchData;

	[NonSerialized]
	public Dictionary<int, BattleDungeonData> dictBattleDungeonData;

	[NonSerialized]
	public Dictionary<int, MapDungeonEntryData> dictMapDungeonEntryData;

	[NonSerialized]
	public Dictionary<int, MapPracticeRoomEntryData> dictMapPracticeRoomEntryData;

	[NonSerialized]
	public PracticeRoomSettingData practiceRoomSettingData;

	[NonSerialized]
	public Dictionary<string, AudioData> dicAudioData;

	[NonSerialized]
	public Dictionary<int, AudioMapData> dicAudioMapData;

	[NonSerialized]
	public List<ESkeletonAnimation> BattleNowCollisionData;

	[NonSerialized]
	public List<LevelRateData> listLevelRateData;

	[NonSerialized]
	public AreaPrestigeSettingData areaPrestigeSettingData;

	[NonSerialized]
	public Dictionary<int, PigeonMsgData> pigeonMsgDataDict;

	[NonSerialized]
	public Dictionary<int, EscortAgencyData> escortAgencyDataDict;

	[NonSerialized]
	public Dictionary<int, EscortTaskData> escortTaskDataDict;

	[NonSerialized]
	public Dictionary<int, EscortTaskLvData> escortTaskLvDataDict;

	[NonSerialized]
	public Dictionary<int, PrisonData> prisonDataDict;

	[NonSerialized]
	public Dictionary<int, PrisonCellData> prisonCellDataDict;

	[NonSerialized]
	public PrisonSettingData prisonSettingData;

	[NonSerialized]
	public Dictionary<int, KillerOrgNpcData> killerOrgNpcDataDict;

	[NonSerialized]
	public KillerOrgSettingData killerOrgSettingData;

	[NonSerialized]
	public Dictionary<int, KillerOrgTaskData> killerOrgTaskDataDict;

	public Dictionary<int, LoadingTipConfig> dicLoadingTipConfig;

	public Dictionary<string, Dictionary<int, ExQualitySellPriceData>> exQualitySellPriceDataDict;

	public Dictionary<int, StorageBoxData> storageBoxDataDict;

	public static readonly string ModeZhuJue = "zhujiao";

	public static readonly string ModeZhuJue_UI = "zhujiao_ui";

	private int myStartWeight;

	private int myStartHight;

	private int myStartIndex = 3;

	public ThreadPooling.ThreadPool threadPool;

	public string excelExtrNameOfLang = string.Empty;

	private const string PWDZip = "$GProject1_Dave6666*";

	private int needLoadCount = 6;

	private int loadCount;

	private bool isLoadMustResDataFinish;

	public List<SandBoxTransPos> listSandBoxTransPos = new List<SandBoxTransPos>();

	public Dictionary<int, SandBoxDefaultItem> dicSandBoxDefaultItem = new Dictionary<int, SandBoxDefaultItem>();

	public List<SandBoxPrelayer> listSandBoxPrelayer = new List<SandBoxPrelayer>();

	public List<SandBoxLight> listSandBoxLight = new List<SandBoxLight>();

	private List<TaskProcess> listTaskProcess_normal;

	private List<TaskProcess> listTaskProcess_sandbox;

	private Dictionary<long, TaskProcess> dicTaskProcess_normal;

	private Dictionary<long, TaskProcess> dicTaskProcess_sandbox;

	public Dictionary<long, TaskDes> dicTaskDes;

	public Dictionary<long, TaskZhiYing> dicTaskZhiYing;

	private Dictionary<int, List<TouchData>> dicMapTouchData_normal = new Dictionary<int, List<TouchData>>();

	private Dictionary<int, List<TouchData>> dicMapTouchData_sandbox = new Dictionary<int, List<TouchData>>();

	private Dictionary<int, List<FetterData>> dicListFetterData;

	private HashSet<string> jingjieXiNameList;

	[HideInInspector]
	public Dictionary<string, MapOperateData> dicMapOperate;

	[HideInInspector]
	public Dictionary<int, MapPathData> dicMapPaths;

	[HideInInspector]
	public Dictionary<int, WeatherData> dicWeather;

	[HideInInspector]
	public Dictionary<int, SitData> dicSit;

	[HideInInspector]
	public Dictionary<int, ExitData> dicExit;

	[HideInInspector]
	public Dictionary<int, HotelInfoData> dicHotelInfo;

	[HideInInspector]
	public Dictionary<int, StateControlData> dicStateControl;

	[HideInInspector]
	public Dictionary<string, FriendshipData> dicFriendship;

	[HideInInspector]
	public Dictionary<int, DialogData> dicInitDialog;

	[HideInInspector]
	public Dictionary<int, SelfActionConf> dicSelfAction;

	[HideInInspector]
	public Dictionary<int, Dictionary<int, SelfActionConf>> selfConfByMap = new Dictionary<int, Dictionary<int, SelfActionConf>>();

	[HideInInspector]
	public Dictionary<int, NpcActionConf> dicNpcAction;

	[HideInInspector]
	public Dictionary<int, PlayerActionConf> dicPlayerAction;

	[HideInInspector]
	public Dictionary<int, StoryActionData> dicStoryAction;

	[HideInInspector]
	public Dictionary<int, MultiActionConf> dicMultiAction;

	[HideInInspector]
	public Dictionary<int, SelfActionConf> dicProAction;

	[HideInInspector]
	public Dictionary<int, LipsData> dicLipsData;

	[HideInInspector]
	public Dictionary<int, PlayerEventData> dicPlayerEventData;

	[HideInInspector]
	public Dictionary<int, HouseData> dicHouseData;

	[HideInInspector]
	public Dictionary<int, DiaLogTerm> dicDialogTerm;

	[HideInInspector]
	public Dictionary<int, DialogChange> dicDialogChange;

	[HideInInspector]
	public Dictionary<int, WorldTimeData> dicWorldTime;

	[HideInInspector]
	public Dictionary<int, StealGlobalData> dicStealGlobal;

	[HideInInspector]
	public Dictionary<int, NpcDialogData> dicNpcDialog;

	[HideInInspector]
	public Dictionary<int, NpcDialogLipsData> dicNpcDialogLips;

	[HideInInspector]
	public Dictionary<int, BackroomData> dicBackRoom;

	[HideInInspector]
	public Dictionary<int, TouchRangeData> dicTouchRange;

	[HideInInspector]
	public Dictionary<int, StoryNpcData> dicStoryNpc;

	[HideInInspector]
	public Dictionary<int, NpcIdleAnimData> dicNpcIdleAnim;

	[HideInInspector]
	public Dictionary<int, NpcSingleIdleAnimData> dicNpcSingleIdleAnim;

	[HideInInspector]
	public Dictionary<int, SitOffsetData> dicSitOffset;

	[HideInInspector]
	public Dictionary<int, GymsMainConf> dicGymsMain;

	[HideInInspector]
	public Dictionary<int, GymsJobConf> dicGymsJob;

	[HideInInspector]
	public Dictionary<int, GymsGlobalConf> dicGymsGlobal;

	[HideInInspector]
	public Dictionary<int, GoOnPatrolConfig> dicGoOnPatrolConfig;

	[HideInInspector]
	public Dictionary<int, ArrestData> dicArrestConfig;

	[HideInInspector]
	public Dictionary<int, CaptureGlobalConf> dicCaptureGlobal;

	[HideInInspector]
	public Dictionary<int, BrothelConfig> dicBrothelConfig;

	[HideInInspector]
	public Dictionary<int, PoetryConfig> dicPoetryConfig;

	public AccountData accountData;

	private string KeyAccount = "AccountG";

	public string m_version = "0.5.1.2";

	public int m_archiveIndex;

	public int hostId = -1;

	public int canReadDangAn = 1;

	public List<NameData> listNameData;

	private int countFirstName;

	private int countLastNameMale;

	private int countFemale;

	public List<CreateRoleData> listCreateRoleData;

	private List<MonsterData> listPartner;

	[HideInInspector]
	public SettingComponent settingHelper
	{
		get
		{
			if (MyDataHelper.Instance == null)
			{
				return null;
			}
			return MyDataHelper.Instance.settingHelper;
		}
	}

	public Dictionary<long, GProject.Data.TaskData> dicTask
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return dicTask_normal;
			}
			return dicTask_sandbox;
		}
	}

	private Dictionary<int, List<GProject.Data.TaskData>> dictMapTask
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return dictMapTask_noraml;
			}
			return dictMapTask_sandbox;
		}
	}

	public List<GProject.Data.TaskData> listTaskData
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return listTaskData_normal;
			}
			return listTaskData_sandbox;
		}
	}

	public List<GProject.Data.TaskData> listMainTaskData
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return listMainTaskData_normal;
			}
			return listMainTaskData_sandbox;
		}
	}

	public Dictionary<int, TaskFreezeData> m_taskFreezeData
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return m_taskFreezeData_normal;
			}
			return m_taskFreezeData_sandbox;
		}
	}

	[HideInInspector]
	public List<TouchData> listTouchDatas
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return listTouchDatas_normal;
			}
			return listTouchDatas_sandbox;
		}
	}

	[HideInInspector]
	public Dictionary<int, TouchData> dicTouchData
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return dicTouchData_normal;
			}
			return dicTouchData_sandbox;
		}
	}

	[HideInInspector]
	public Dictionary<int, TouchData> dicTouchData_orignal
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return dicTouchData_normal_orignal;
			}
			return dicTouchData_sandbox_orignal;
		}
	}

	private List<TaskProcess> listTaskProcess
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return listTaskProcess_normal;
			}
			return listTaskProcess_sandbox;
		}
	}

	private Dictionary<long, TaskProcess> dicTaskProcess
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return dicTaskProcess_normal;
			}
			return dicTaskProcess_sandbox;
		}
	}

	private Dictionary<int, List<TouchData>> dicMapTouchData
	{
		get
		{
			if (!SandBoxManager.isSandBoxMode)
			{
				return dicMapTouchData_normal;
			}
			return dicMapTouchData_sandbox;
		}
	}

	public string SetExcelExtrNameOfLang()
	{
		switch (SteamHelper.GetCurrentGameLanguage())
		{
		case "schinese":
			excelExtrNameOfLang = string.Empty;
			break;
		case "tchinese":
			excelExtrNameOfLang = "_ft";
			break;
		case "english":
			excelExtrNameOfLang = "_en";
			break;
		case "japanese":
			excelExtrNameOfLang = "_ja";
			break;
		case "koreana":
			excelExtrNameOfLang = "_ko";
			break;
		case "vietnamese":
			excelExtrNameOfLang = "_vi";
			break;
		case "thai":
			excelExtrNameOfLang = "_th";
			break;
		case "german":
			excelExtrNameOfLang = "_de";
			break;
		case "french":
			excelExtrNameOfLang = "_fr";
			break;
		case "spanish":
			excelExtrNameOfLang = "_es";
			break;
		default:
			excelExtrNameOfLang = string.Empty;
			break;
		}
		return excelExtrNameOfLang;
	}

	public void Init()
	{
		SetExcelExtrNameOfLang();
		loadCount = 0;
		int num = Environment.ProcessorCount - 2;
		if (num < 4)
		{
			num = 4;
		}
		threadPool = new ThreadPooling.ThreadPool(num, "ThreadPool");
		bool flag = false;
		if (MapEditorUI.Instance != null)
		{
			DataPath = Application.dataPath.Replace('\\', '/');
			DataPath = DataPath.Substring(0, DataPath.LastIndexOf('/'));
			flag = true;
		}
		if (flag)
		{
			string text = DataPath + "/Res";
			ExcelPath = text + "/ExcelData";
			HeadPath = "file://" + text + "/header/";
			IconPath = "file://" + text + "/icons/";
			BattleMapPath = "file://" + text + "/Battlebackground/day/";
			BattleMapPathNight = "file://" + text + "/Battlebackground/night/";
			HeadPathYuan = HeadPath + "yuan/";
			HeadPathTalk = HeadPath + "talkHeader/";
			AvatarPath = "file://" + text + "/Avatar/";
			AvatarSiwangPath = "file://" + text + "/Avatar/siwang/";
		}
		else
		{
			string text2 = Application.streamingAssetsPath + "/resdata";
			DataPath = Application.streamingAssetsPath;
			ExcelPath = text2 + "/ExcelData";
			HeadPath = text2 + "/header/";
			IconPath = text2 + "/icons/";
			BattleMapPath = text2 + "/Battlebackground/day/";
			BattleMapPathNight = text2 + "/Battlebackground/night/";
			HeadPathYuan = HeadPath + "yuan/";
			HeadPathTalk = HeadPath + "talkHeader/";
			AvatarPath = text2 + "/Avatar/";
			AvatarSiwangPath = text2 + "/Avatar/siwang/";
		}
	}

	public void OnDestroy()
	{
		Singleton<GDataManager>._instance = null;
	}

	public void LoadRes()
	{
		string zipPath = Path.Combine(Application.streamingAssetsPath, "Res.zip");
		string persistentDataPath = Application.persistentDataPath;
		string filePath = Path.Combine(persistentDataPath, "Res.zip");
		HttpUtil.Instance.DownloadFile(zipPath, filePath, delegate(bool success)
		{
			if (success)
			{
				if (threadPool != null)
				{
					new Thread((ThreadStart)delegate
					{
						threadPool.EnqueueWorkItem(delegate
						{
							FileUtil.UnZip(filePath, "$GProject1_Dave6666*", persistentDataPath);
						});
						threadPool.WaitForEveryWorkerIdle();
						LoadData();
					}).Start();
				}
			}
			else
			{
				Debug.LogError("zipPath:" + zipPath);
			}
		});
	}

	public bool IsDataLoadOver()
	{
		if (loadCount < needLoadCount)
		{
			return false;
		}
		return true;
	}

	private void OnDataLoadOver()
	{
		threadPool.ShutDown();
	}

	private async UniTask CheckLoadOver()
	{
		while (!IsDataLoadOver())
		{
			await UniTask.Yield();
		}
		OnDataLoadOver();
	}

	public void LoadData(bool useThread = true)
	{
		if (useThread)
		{
			threadPool.EnqueueWorkItem(LoadData_Child1);
			threadPool.EnqueueWorkItem(LoadData_Child2);
			threadPool.EnqueueWorkItem(LoadData_Child3);
			threadPool.EnqueueWorkItem(LoadData_Child4);
			threadPool.EnqueueWorkItem(LoadData_Child5);
		}
		else
		{
			LoadData_Child1();
			LoadData_Child2();
			LoadData_Child3();
			LoadData_Child4();
			LoadData_Child5();
		}
		if (infoSettingData != null && infoSettingData.isFull)
		{
			Cursor.lockState = CursorLockMode.Confined;
		}
		else
		{
			Cursor.lockState = CursorLockMode.None;
		}
		LoadPrefabsByAb("skill_texiao_jian");
		LoadPrefabsByAb("skill_texiao_qiang");
		LoadPrefabsByAb("skill_texiao_qiangskill");
		LoadPrefabsByAb("skill_texiao_san");
		LoadPrefabsByAb("skill_texiao_shenbiao");
		LoadPrefabsByAb("skill_texiao_ssqr");
		LoadPrefabsByAb("skill_texiao_taijiquan");
		LoadPrefabsByAb("skill_texiao_zhongren");
		LoadPrefabsByAb("skill_texiao_qiang_jzzh");
		LoadPrefabsByAb("skill_texiao_taijiquan_2");
		LoadPrefabsByAb("skill_texiao_zhongren_2");
		CheckLoadOver().Forget();
	}

	public void LoadData_Child5()
	{
		LoadTaskProcess();
		LoadTaskData();
		LoadTaskDes();
		LoadItemData();
		LoadBattleSceneExcelData();
		LoadSandBoxExcelData();
		string text = "战斗属性计算公式";
		string text2 = null;
		dicBattleMethod = ExcelUtil.GetDictionary<string, BattleMethod>(text, text, "A2", "name");
		text2 = "境界系数";
		listLevelRateData = ExcelUtil.GetListOject<LevelRateData>(text, text2, "A2").FindAll((LevelRateData data) => data.level != 0 && data.rateZhenQi != 0);
		if (listLevelRateData != null && listLevelRateData.Count > 1)
		{
			listLevelRateData.Sort((LevelRateData a, LevelRateData b) => a.level - b.level);
		}
		text = "角色战斗AI";
		dicBattleAIData = ExcelUtil.GetDictionary<string, BattleAIData>(text, text, "A2", "name");
		text = "角色动作配置";
		dicBattleStateData = ExcelUtil.GetDictionary<string, BattleStateData>(text, text, "A2", "name");
		text = "角色战斗基础配置";
		dicBattleConfigData = ExcelUtil.GetDictionary<string, BattleConfigData>(text, text, "A2", "name");
		text = "SkillBattle";
		text2 = (WordManager.Singleton.Open ? "招式配置英文" : "招式配置");
		dicBattleSkillData = ExcelUtil.GetDictionary<string, BattleSkillData>(text, text2, "A2", "name");
		if (dicBattleSkillData != null)
		{
			int count = dicBattleSkillData.Count;
			if (count > 0)
			{
				count = 0;
				foreach (BattleSkillData value3 in dicBattleSkillData.Values)
				{
					if (!string.IsNullOrWhiteSpace(value3.stateName))
					{
						count++;
						if (!string.IsNullOrWhiteSpace(value3.stateName2))
						{
							count++;
						}
					}
				}
				dicBattleSkillDataKeyStateName = new Dictionary<string, BattleSkillData>(count);
				foreach (BattleSkillData value4 in dicBattleSkillData.Values)
				{
					if (!string.IsNullOrWhiteSpace(value4.stateName))
					{
						dicBattleSkillDataKeyStateName[value4.stateName] = value4;
						if (!string.IsNullOrWhiteSpace(value4.stateName2))
						{
							dicBattleSkillDataKeyStateName[value4.stateName2] = value4;
						}
					}
				}
			}
		}
		text = "SkillBattle";
		text2 = (WordManager.Singleton.Open ? "心诀配置英文" : "心诀配置");
		dicBattleXinJueData = ExcelUtil.GetDictionary<int, BattleXinJueData>(text, text2, "A2", "ID");
		text = "SkillBattle";
		text2 = (WordManager.Singleton.Open ? "轻击对应招式表英文" : "轻击对应招式表");
		dicBattleQingjiData = ExcelUtil.GetDictionary<int, BattleQingjiSkillData>(text, text2, "A2", "Id");
		text = "SkillBattle";
		text2 = (WordManager.Singleton.Open ? "重击对应招式表英文" : "重击对应招式表");
		dicBattleZhongjiData = ExcelUtil.GetDictionary<int, BattleZhongjiSkillData>(text, text2, "A2", "Id");
		text = "SkillBattle";
		text2 = (WordManager.Singleton.Open ? "散学对应招式表英文" : "散学对应招式表");
		dicBattleSanxueData = ExcelUtil.GetDictionary<int, BattleSanxueSkillData>(text, text2, "A2", "Id");
		text = "SkillBattle";
		text2 = "飞行道具配置";
		dicBattleFlyItemData = ExcelUtil.GetDictionary<int, BattleFlyItemData>(text, text2, "A2", "ID");
		text = "飞行道具伤害表";
		text2 = "飞行道具伤害表";
		dicBattleFlyItemDamageData = ExcelUtil.GetDictionary<int, BattleFlyItemDamageData>(text, text2, "A2", "ID");
		text = "SkillBattle";
		text2 = (WordManager.Singleton.Open ? "武学境界对应招式表英文" : "武学境界对应招式表");
		dicBattleWuxueToSkillData = ExcelUtil.GetDictionary<int, BattleWuxueToSkillData>(text, text2, "A2", "Id");
		if (dicBattleWuxueToSkillData != null)
		{
			dicWeaponIdBattleWuxueToSkillData = new Dictionary<int, BattleWuxueToSkillData>();
			int num = 0;
			foreach (BattleWuxueToSkillData value5 in dicBattleWuxueToSkillData.Values)
			{
				num = value5.GetWeaponId();
				if (!dicWeaponIdBattleWuxueToSkillData.ContainsKey(num))
				{
					dicWeaponIdBattleWuxueToSkillData[num] = value5;
				}
			}
		}
		text = "任务标签";
		dicTaskLabelName = ExcelUtil.GetDictionary<int, TaskLabelName>(text, text, "A2", "Id");
		text = "战斗脚本";
		dicBattleJiaoBenData = ExcelUtil.GetDictionary<int, BattleJiaoBenData>(text, text, "A2", "Id");
		if (WordManager.Singleton.Open)
		{
			dicCookBookData = ExcelUtil.GetDictionary<int, CookBookData>("Cook", "CookBookEnglish", "A2");
		}
		else
		{
			dicCookBookData = ExcelUtil.GetDictionary<int, CookBookData>("Cook", "CookBook", "A2");
		}
		if (WordManager.Singleton.Open)
		{
			dicCookLvDataAll = ExcelUtil.GetDictionary<int, CookLvData>("CookJingYing", "ConfigEnglish", "A2");
		}
		else
		{
			dicCookLvDataAll = ExcelUtil.GetDictionary<int, CookLvData>("CookJingYing", "Config", "A2");
		}
		List<AreaPrestigeSettingData> listOject = ExcelUtil.GetListOject<AreaPrestigeSettingData>("AreaPrestigeSettingData", "AreaPrestigeSettingData", "A2");
		areaPrestigeSettingData = listOject[0];
		areaPrestigeSettingData.OnInit();
		if (!WordManager.Singleton.Open)
		{
			pigeonMsgDataDict = ExcelUtil.GetDictionary<int, PigeonMsgData>("PigeonMsgData", "PigeonMsgData", "A2");
		}
		else
		{
			pigeonMsgDataDict = ExcelUtil.GetDictionary<int, PigeonMsgData>("PigeonMsgData", "PigeonMsgData2", "A2");
		}
		escortAgencyDataDict = ExcelUtil.GetDictionary<int, EscortAgencyData>("EscortAgencyData", "EscortAgencyData", "A2");
		foreach (KeyValuePair<int, EscortAgencyData> item in escortAgencyDataDict)
		{
			item.Value.OnInit();
		}
		escortTaskDataDict = ExcelUtil.GetDictionary<int, EscortTaskData>("EscortTaskData", "EscortTaskData", "A2");
		foreach (KeyValuePair<int, EscortTaskData> item2 in escortTaskDataDict)
		{
			item2.Value.OnInit();
		}
		escortTaskLvDataDict = ExcelUtil.GetDictionary<int, EscortTaskLvData>("EscortTaskLvData", "EscortTaskLvData", "A2");
		foreach (KeyValuePair<int, EscortTaskLvData> item3 in escortTaskLvDataDict)
		{
			item3.Value.OnInit();
		}
		prisonDataDict = ExcelUtil.GetDictionary<int, PrisonData>("PrisonData", "PrisonData", "A2");
		foreach (KeyValuePair<int, PrisonData> item4 in prisonDataDict)
		{
			item4.Value.OnInit();
		}
		prisonCellDataDict = ExcelUtil.GetDictionary<int, PrisonCellData>("PrisonCellData", "PrisonCellData", "A2");
		foreach (KeyValuePair<int, PrisonCellData> item5 in prisonCellDataDict)
		{
			item5.Value.OnInit();
		}
		List<PrisonSettingData> listOject2 = ExcelUtil.GetListOject<PrisonSettingData>("PrisonSettingData", "PrisonSettingData", "A2");
		prisonSettingData = listOject2[0];
		prisonSettingData.OnInit();
		Dictionary<int, ExQualitySellPriceData> dictionary = ExcelUtil.GetDictionary<int, ExQualitySellPriceData>("ExQualitySellPriceData", "ExQualitySellPriceData", "A2");
		exQualitySellPriceDataDict = new Dictionary<string, Dictionary<int, ExQualitySellPriceData>>();
		foreach (KeyValuePair<int, ExQualitySellPriceData> item6 in dictionary)
		{
			ExQualitySellPriceData value = item6.Value;
			if (!exQualitySellPriceDataDict.TryGetValue(value.type, out var value2))
			{
				value2 = new Dictionary<int, ExQualitySellPriceData>();
				exQualitySellPriceDataDict.Add(value.type, value2);
			}
			value2[value.qulity] = value;
		}
		storageBoxDataDict = ExcelUtil.GetDictionary<int, StorageBoxData>("StorageBoxData", "StorageBoxData", "A2");
		loadCount++;
		LogTool.TLog("++LoadData_Child5 - end<<-" + loadCount);
	}

	public void PreLoadConfData_Must(bool useThread = true)
	{
		InitSetingByPlayer();
		if (useThread)
		{
			threadPool.EnqueueWorkItem(LoadData_Must);
		}
		else
		{
			LoadData_Must();
		}
	}

	public void LoadData_Must()
	{
		dicTalentData = ExcelUtil.GetDictionary<int, TalentData>("天赋", "Talent", "A2");
		if (dicTalentData != null && dicTalentData.Count > 0)
		{
			dicTalentData.Remove(0);
		}
		dic_LangCX = ExcelUtil.GetDictionary<string, SimpleLang>("LangCX", "Lang", "A2", "Key");
		languageDataText = ExcelUtil.GetDictionary<string, LanguageData>("language", "language", "A2", "key");
		debugConfig = ExcelUtil.GetDictionary<int, DebugConfig>("Debuger", "config", "A2")[1];
		dicAvatarData = ExcelUtil.GetDictionary<int, AvatarData>("avatar", "body", "A2");
		dicBattleHuXuData = ExcelUtil.GetDictionary<int, BattleHuXuData>("avatarPos", "battleHuXu", "A2");
		if (WordManager.Singleton.Open)
		{
			dicMapConfig = ExcelUtil.GetDictionary<int, MapConfig>("地图表", "MapConfigEnglish", "A1", "地图ID");
		}
		else
		{
			dicMapConfig = ExcelUtil.GetDictionary<int, MapConfig>("地图表", "MapConfig", "A1", "地图ID");
		}
		MapPathConfig = ExcelUtil.GetDictionary<int, MapPathConfig>("地图表", "MapPath", "A2");
		foreach (int key in dicAvatarData.Keys)
		{
			if (dicAvatarData[key].noShowImageIndex != "0" && dicAvatarData[key].sex == 1)
			{
				List<string> list = new List<string>();
				list = list.GetNumList(dicAvatarData[key].noShowImage, ';');
				allMaleNoShowImages.AddRange(list);
				List<string> list2 = null;
				list2 = list2.GetNumList(dicAvatarData[key].noShowImageIndex, ';');
				allMaleNoShowIndexImages[key] = list2;
			}
		}
		foreach (int key2 in dicAvatarData.Keys)
		{
			if (dicAvatarData[key2].noShowImageIndex != "0" && dicAvatarData[key2].sex == 2)
			{
				List<string> list3 = new List<string>();
				list3 = list3.GetNumList(dicAvatarData[key2].noShowImage, ';');
				allFeMaleNoShowImages.AddRange(list3);
				List<string> list4 = null;
				list4 = list4.GetNumList(dicAvatarData[key2].noShowImageIndex, ';');
				allFeMaleNoShowIndexImages[key2] = list4;
			}
		}
		Singleton<CreateRoleDataManager>.Instance.InitMyData();
		InitSeting();
		InitMapData();
		LoadAllMustData();
		loadCount++;
		isLoadMustResDataFinish = true;
		LogTool.TLog("++LoadData_Must - end<<-" + loadCount);
	}

	public void LoadData_Child1()
	{
		LoadAllData();
		if (WordManager.Singleton.Open)
		{
			dicWuxueData = ExcelUtil.GetDictionary<int, WuxueData>("skill2", "武学配置", "A2");
			dicWuxueItemData = ExcelUtil.GetDictionary<int, WuxueItemData>("skill2", "招式配置", "A2");
			dicWuxueLevelData = ExcelUtil.GetDictionary<int, WuxueLevelData>("skill2", "武学等级配置", "A2");
			dicXinJueDataData = ExcelUtil.GetDictionary<int, XinJueData>("skill2", "心决", "A2");
			m_miJuanDataDic = ExcelUtil.GetDictionary<int, MiJuanData>("skill2", "密卷", "A2", "id", isClearZero: true);
			m_miJuanDataNewDic = ExcelUtil.GetDictionary<int, MiJuanNewData>("skill2", "mijuan", "A2", "id", isClearZero: true);
			m_miJuanCaoDataDic = ExcelUtil.GetDictionary<int, MiJuanCaoData>("skill2", "密卷槽开启", "A2", "id", isClearZero: true);
			m_militaryAttacheDataDic = ExcelUtil.GetDictionary<int, MilitaryAttacheData>("MilitaryAttache", "MilitaryAttache", "A2", "id", isClearZero: true);
			m_miJuanCaoDataShuXingDic = ExcelUtil.GetDictionary<int, MiJuanDataShuXing>("skill2", "三才书属性加成", "A2", "id", isClearZero: true);
		}
		else
		{
			dicWuxueData = ExcelUtil.GetDictionary<int, WuxueData>("skill", "武学配置", "A2");
			dicWuxueItemData = ExcelUtil.GetDictionary<int, WuxueItemData>("skill", "招式配置", "A2");
			dicWuxueLevelData = ExcelUtil.GetDictionary<int, WuxueLevelData>("skill", "武学等级配置", "A2");
			dicXinJueDataData = ExcelUtil.GetDictionary<int, XinJueData>("skill", "心决", "A2");
			m_miJuanDataDic = ExcelUtil.GetDictionary<int, MiJuanData>("skill", "密卷", "A2", "id", isClearZero: true);
			m_miJuanDataNewDic = ExcelUtil.GetDictionary<int, MiJuanNewData>("skill", "mijuan", "A2", "id", isClearZero: true);
			m_miJuanCaoDataDic = ExcelUtil.GetDictionary<int, MiJuanCaoData>("skill", "密卷槽开启", "A2", "id", isClearZero: true);
			m_militaryAttacheDataDic = ExcelUtil.GetDictionary<int, MilitaryAttacheData>("MilitaryAttache", "MilitaryAttache", "A2", "id", isClearZero: true);
			m_miJuanCaoDataShuXingDic = ExcelUtil.GetDictionary<int, MiJuanDataShuXing>("skill", "三才书属性加成", "A2", "id", isClearZero: true);
		}
		loadCount++;
		LogTool.TLog("++LoadData_Child1 - end<<-" + loadCount);
	}

	public void LoadData_Child2()
	{
		dicAwardData = new Dictionary<int, AwardData>();
		listLibraryAttributeGl = ExcelUtil.GetDictionary<int, LibraryAttributeGl>("Library", "装备附属出现概率", "A2");
		listLibraryData = ExcelUtil.GetDictionary<int, LibraryData>("Library", "装备附属属性库", "A2");
		dicLibraryAttributeText = ExcelUtil.GetDictionary<string, LibraryAttributeText>("Library", "属性翻译", "A1", "name");
		wuQiJiBenShuXingBai = ExcelUtil.GetDictionary<int, WuQiJiBenShuXingBai>("Library", "武器基本属性百分比", "A2");
		listLibraryMonsterQualityDic = ExcelUtil.GetDictionary<int, LibraryMonsterQualityData>("Library", "monster装备品质", "A2");
		dicGSpineAnimationData = ExcelUtil.GetDictionary<string, GSpineAnimationData>("Spine动画", "GSpineAnimation", "A1", "name");
		dicMonsterDataEasy = ExcelUtil.GetDictionary<int, MonsterData>("monster", "monster_easy");
		dicMonsterData = ExcelUtil.GetDictionary<int, MonsterData>("monster", "monster_normal");
		dicMonsterDataHard = ExcelUtil.GetDictionary<int, MonsterData>("monster", "monster_hard");
		dicMonsterDataHardEX = ExcelUtil.GetDictionary<int, MonsterData>("monster", "monster_hardEX");
		dicMonsterTeamData = ExcelUtil.GetDictionary<int, MonsterTeamData>("monster", "monster_team");
		dicMonsterAddSxData = ExcelUtil.GetDictionary<int, MonsterAddSxData>("monster", "加点方向", "A2");
		dicMonsterModleData = ExcelUtil.GetDictionary<long, MonsterModleData>("monster", "角色模组");
		dicMonsterLvData = ExcelUtil.GetDictionary<int, MonsterLvData>("monster", "最大等级限制", "A1", "怪物类型ID");
		dicMonsterOtherRewardData = ExcelUtil.GetDictionary<int, MonsterOtherRewardData>("monster", "额外修为奖励", "A1", "ID");
		dicBattleBuffData = ExcelUtil.GetDictionary<int, BattleBuffData>("monster", "buff组", "A2", "Id");
		dicBattleBuffTypeData = ExcelUtil.GetDictionary<int, BattleBuffTypeData>("monster", "buff类型", "A2", "Id");
		if (dicBattleBuffTypeData.ContainsKey(0))
		{
			dicBattleBuffTypeData.Remove(0);
		}
		dicBoxData = ExcelUtil.GetDictionary<int, BoxData>("box", "box", "A2");
		dicBoxShowStyle = ExcelUtil.GetDictionary<int, BoxShowStyle>("box", "宝箱表现形式", "A1", "ID");
		dicBoxPointData = ExcelUtil.GetDictionary<int, BoxPointData>("box", WordManager.Singleton.Open ? "boxpoint2" : "boxpoint", "A2");
		loadCount++;
		LogTool.TLog("++LoadData_Child2 - end<<-" + loadCount);
	}

	public void LoadData_Child3()
	{
		LoadInfoData();
		LoadTouchData();
		dicPartnerDataNew = ExcelUtil.GetDictionary<int, PartnerDataNew>("partner", "partner");
		if (dicPartnerDataNew != null && dicPartnerDataNew.Count > 0)
		{
			dicPartnerDataNew.Remove(0);
		}
		dicCollectData = ExcelUtil.GetDictionary<int, CollectData>("资源采集", "collect", "A2");
		if (dicCollectData != null && dicCollectData.Count > 0)
		{
			dicCollectData.Remove(0);
		}
		dicTaskLibData = ExcelUtil.GetDictionary<int, TaskLibData>("TaskLib", "TaskLib");
		if (dicTaskLibData != null && dicTaskLibData.Count > 0)
		{
			dicTaskLibData.Remove(0);
		}
		loadCount++;
		LogTool.TLog("++LoadData_Child3 - end<<-" + loadCount);
	}

	public void LoadData_Child4()
	{
		mapPathCostConfig = ExcelUtil.GetDictionary<int, MapPathCostConfig>("地图表", "PathCost", "A2", "path");
		dicBuffData = ExcelUtil.GetDictionary<int, GProject.Data.BuffData>("Buff", "Buff", "A2");
		dicReadData = ExcelUtil.GetDictionary<int, ReadData>("Read", WordManager.Singleton.Open ? "Sheet2" : "Sheet1", "A2");
		dicSkinData = ExcelUtil.GetDictionary<int, SkinData>("skin", "skin", "A2");
		if (WordManager.Singleton.Open)
		{
			dicGuideData = ExcelUtil.GetDictionary<int, GuideData>("引导表", "GuideEnglish", "A2");
		}
		else
		{
			dicGuideData = ExcelUtil.GetDictionary<int, GuideData>("引导表", "Guide", "A2");
		}
		dicEnvironmentSoundData = ExcelUtil.GetDictionary<string, EnvironmentSoundData>("EAX", "EnvironmentSound", "A2", "Value");
		dicMallData = ExcelUtil.GetDictionary<int, MallData>("mall", "mall", "A2");
		if (dicMallData != null && dicMallData.Count > 0)
		{
			dicMallData.Remove(0);
			listMallData = new List<MallData>(dicMallData.Values);
		}
		else
		{
			listMallData = new List<MallData>();
		}
		dicTeamData = ExcelUtil.GetDictionary<int, TeamData>("Team", "Team", "A2");
		dicSorceryData = ExcelUtil.GetDictionary<int, SorceryData>("秘术", "Sorcery", "A2");
		if (dicSorceryData != null && dicSorceryData.Count > 0)
		{
			dicSorceryData.Remove(0);
		}
		listFetterData = ExcelUtil.GetListOject<FetterData>("羁绊", "fetter", "A2");
		dicFetterData = ExcelUtil.GetDictionary<int, FetterData>(listFetterData);
		if (dicFetterData != null && dicFetterData.Count > 0)
		{
			dicFetterData.Remove(0);
		}
		loadCount++;
		LogTool.TLog("++LoadData_Child4 - end<<-" + loadCount);
	}

	public int CheckNpcAIID(int MonsterTypeID, int WuxueID)
	{
		return 0;
	}

	public void LoadBattleSceneExcelData()
	{
		dicBattleResData = ExcelUtil.GetDictionary<int, BattleResData>("战斗场景资源", "战斗场景资源", "A2", "Id");
		listBattleSceneData = ExcelUtil.GetListOject<BattleSceneData>("战斗场景", "战斗场景", "A2");
		dicBattleSceneData = ExcelUtil.GetDictionary<int, BattleSceneData>(listBattleSceneData);
		listBattleSceneOpenArea = ExcelUtil.GetListOject<BattleSceneOpenArea>("BattleSceneOpenArea", "BattleSceneOpenArea");
		dicBattleSceneOpenArea = ExcelUtil.GetDictionary<int, BattleSceneOpenArea>(listBattleSceneOpenArea);
		listBattleGroupData = ExcelUtil.GetListOject<BattleGroupData>("BattleGroupData", "BattleGroupData");
		dicBattleGroupData = ExcelUtil.GetDictionary<int, BattleGroupData>(listBattleGroupData);
		foreach (BattleGroupData listBattleGroupDatum in listBattleGroupData)
		{
			listBattleGroupDatum.OnInit();
		}
		listBattleTouchData = ExcelUtil.GetListOject<BattleTouchData>("BattleTouchData", "BattleTouchData");
		dicBattleTouchData = ExcelUtil.GetDictionary<int, BattleTouchData>(listBattleTouchData);
		foreach (BattleTouchData listBattleTouchDatum in listBattleTouchData)
		{
			listBattleTouchDatum.OnInit();
		}
		dictBattleDungeonData = ExcelUtil.GetDictionary<int, BattleDungeonData>("BattleDungeonData", "BattleDungeonData", "A2");
		foreach (KeyValuePair<int, BattleDungeonData> dictBattleDungeonDatum in dictBattleDungeonData)
		{
			dictBattleDungeonDatum.Value.OnInit();
		}
		dictMapDungeonEntryData = ExcelUtil.GetDictionary<int, MapDungeonEntryData>("MapDungeonEntryData", "MapDungeonEntryData", "A2");
		foreach (KeyValuePair<int, MapDungeonEntryData> dictMapDungeonEntryDatum in dictMapDungeonEntryData)
		{
			dictMapDungeonEntryDatum.Value.OnInit();
		}
		dictMapPracticeRoomEntryData = ExcelUtil.GetDictionary<int, MapPracticeRoomEntryData>("MapPracticeRoomEntryData", "MapPracticeRoomEntryData", "A2");
		foreach (KeyValuePair<int, MapPracticeRoomEntryData> dictMapPracticeRoomEntryDatum in dictMapPracticeRoomEntryData)
		{
			dictMapPracticeRoomEntryDatum.Value.OnInit();
		}
		List<PracticeRoomSettingData> listOject = ExcelUtil.GetListOject<PracticeRoomSettingData>("PracticeRoomSettingData", "PracticeRoomSettingData", "A2");
		practiceRoomSettingData = listOject[0];
		practiceRoomSettingData.OnInit();
	}

	public void LoadSandBoxExcelData()
	{
		m_taskFreezeData_sandbox = ExcelUtil.GetDictionary<int, TaskFreezeData>("SandBox_Pos", "FreezePos", "A1", "id", isClearZero: true);
		listSandBoxTransPos = ExcelUtil.GetListOject<SandBoxTransPos>("SandBox_Pos", "TransPos");
		listSandBoxPrelayer = ExcelUtil.GetListOject<SandBoxPrelayer>("SandBox_Pos", "Prelayer");
		listSandBoxLight = ExcelUtil.GetListOject<SandBoxLight>("SandBox_Pos", "Light");
		dicSandBoxDefaultItem = ExcelUtil.GetDictionary<int, SandBoxDefaultItem>("SandBox_Pos", "DefaultItems", "A2", "weaponType");
	}

	public bool LoadAllResData()
	{
		return loadCount >= needLoadCount;
	}

	public bool LoadMustResData()
	{
		return isLoadMustResDataFinish;
	}

	public float GetResDataLoadingProcess()
	{
		return (float)loadCount / (float)needLoadCount;
	}

	public void LoadTaskProcess()
	{
		if (listTaskProcess_normal != null)
		{
			return;
		}
		listTaskProcess_normal = ExcelUtil.GetListOject<TaskProcess>("TaskProcess" + excelExtrNameOfLang, "TaskProcess");
		listTaskProcess_sandbox = new List<TaskProcess>();
		foreach (TaskProcess item in listTaskProcess_normal)
		{
			string text = item.id.ToString();
			text = text.Substring(0, text.Length - 3);
			long.TryParse(text, out var result);
			item.taskTouchId = result;
		}
		dicTaskProcess_normal = ExcelUtil.GetDictionary<long, TaskProcess>(listTaskProcess);
		dicTaskProcess_sandbox = new Dictionary<long, TaskProcess>();
	}

	public void LoadTaskDes()
	{
		if (dicTaskDes == null && dicTaskZhiYing == null)
		{
			if (WordManager.Singleton.Open)
			{
				dicTaskDes = ExcelUtil.GetDictionary<long, TaskDes>("TaskDes", "TaskDesEnglish");
			}
			else
			{
				dicTaskDes = ExcelUtil.GetDictionary<long, TaskDes>("TaskDes", "TaskDes");
			}
			dicTaskZhiYing = ExcelUtil.GetDictionary<long, TaskZhiYing>("TaskDes", "TaskZhiYing", "A2");
		}
	}

	public TaskDes GetTaskDesById(long taskId)
	{
		TaskDes value = null;
		if (dicTaskDes != null)
		{
			dicTaskDes.TryGetValue(taskId, out value);
		}
		return value;
	}

	public TaskZhiYing GetTaskZhiYingById(long taskId)
	{
		TaskZhiYing value = null;
		if (dicTaskZhiYing != null)
		{
			dicTaskZhiYing.TryGetValue(taskId, out value);
		}
		return value;
	}

	public BattleSceneData GetBattleSceneDataById(int sceneId)
	{
		if (dicBattleSceneData == null)
		{
			return null;
		}
		BattleSceneData value = null;
		dicBattleSceneData.TryGetValue(sceneId, out value);
		return value;
	}

	public BattleResData GetBattleResDataById(int resId)
	{
		if (dicBattleResData == null)
		{
			return null;
		}
		BattleResData value = null;
		dicBattleResData.TryGetValue(resId, out value);
		return value;
	}

	public BattleSceneOpenArea GetBattleSceneOpenArea(int battleSceneId)
	{
		if (dicBattleSceneOpenArea == null)
		{
			return null;
		}
		BattleSceneOpenArea value = null;
		dicBattleSceneOpenArea.TryGetValue(battleSceneId, out value);
		return value;
	}

	public BattleTouchData GetBattleTouchData(int id)
	{
		if (dicBattleTouchData == null)
		{
			return null;
		}
		BattleTouchData value = null;
		dicBattleTouchData.TryGetValue(id, out value);
		return value;
	}

	public List<BattleTouchData> GetListBattleTouchDataById(int battleTeamId, int battleSceneId)
	{
		List<BattleTouchData> list = new List<BattleTouchData>();
		if (listBattleTouchData != null)
		{
			foreach (BattleTouchData listBattleTouchDatum in listBattleTouchData)
			{
				if (listBattleTouchDatum.belong == 0)
				{
					if (listBattleTouchDatum.bId == battleTeamId)
					{
						list.Add(listBattleTouchDatum);
					}
				}
				else if (listBattleTouchDatum.bId == battleSceneId)
				{
					list.Add(listBattleTouchDatum);
				}
			}
		}
		return list;
	}

	public void RemoveBattleTouchData(BattleTouchData data)
	{
		if (listBattleTouchData != null)
		{
			listBattleTouchData.Remove(data);
			dicBattleTouchData.Remove(data.id);
		}
	}

	public BattleGroupData GetBattleGroupDataById(int battleTeamId)
	{
		if (dicBattleGroupData == null)
		{
			return null;
		}
		BattleGroupData value = null;
		dicBattleGroupData.TryGetValue(battleTeamId, out value);
		return value;
	}

	public TaskLabelName GetTaskLabelName(int id)
	{
		TaskLabelName value = null;
		if (dicTaskLabelName != null)
		{
			dicTaskLabelName.TryGetValue(id, out value);
		}
		return value;
	}

	public BattleBuffData GetBattleBuffDataById(int id)
	{
		BattleBuffData value = null;
		if (dicBattleBuffData != null)
		{
			dicBattleBuffData.TryGetValue(id, out value);
		}
		return value;
	}

	public WuqiTypeData GetWuqiTypeData(int id)
	{
		WuqiTypeData value = null;
		if (m_wuqiTypeData != null)
		{
			m_wuqiTypeData.TryGetValue(id, out value);
		}
		return value;
	}

	public BattleJiaoBenData GetBattleJiaoBenData(int id)
	{
		BattleJiaoBenData value = null;
		if (dicBattleJiaoBenData != null)
		{
			dicBattleJiaoBenData.TryGetValue(id, out value);
		}
		return value;
	}

	public TaskProcess GetTaskProcessById(long id)
	{
		TaskProcess value = null;
		if (dicTaskProcess != null)
		{
			dicTaskProcess.TryGetValue(id, out value);
		}
		return value;
	}

	public List<long> GetTaskProcessByTouchId(long touchId)
	{
		List<long> list = new List<long>();
		string value = touchId.ToString();
		if (dicTaskProcess != null)
		{
			foreach (KeyValuePair<long, TaskProcess> item in dicTaskProcess)
			{
				if (!item.Value.mainTouch.Contains(value) && !item.Value.otherTouch.Contains(value))
				{
					continue;
				}
				long key = item.Key;
				if (key.ToString().Length >= 11)
				{
					key = long.Parse(key.ToString().Remove(8, 3));
					if (!list.Contains(key))
					{
						list.Add(key);
					}
				}
			}
		}
		return list;
	}

	public BattleMethod GetBattleMethodByName(string name)
	{
		BattleMethod value = null;
		if (dicBattleMethod != null)
		{
			dicBattleMethod.TryGetValue(name, out value);
		}
		return value;
	}

	public int GetZhenQiInit(int neiXi)
	{
		if (listLevelRateData == null || listLevelRateData.Count == 0)
		{
			return 0;
		}
		int count = listLevelRateData.Count;
		int result = 0;
		for (int i = 0; i < count && neiXi >= listLevelRateData[i].rateZhenQi; i++)
		{
			result = listLevelRateData[i].level;
		}
		return result;
	}

	public BattleAIData GetBattleAIDataByName(string name)
	{
		BattleAIData value = null;
		if (dicBattleAIData != null)
		{
			dicBattleAIData.TryGetValue(name, out value);
		}
		return value;
	}

	public BattleStateData GetBattleStateDataByName(string name)
	{
		if (name == null)
		{
			return null;
		}
		BattleStateData value = null;
		if (dicBattleStateData != null)
		{
			dicBattleStateData.TryGetValue(name, out value);
		}
		return value;
	}

	public BattleConfigData GetBattleConfigDataByName(string name = "battleConfig")
	{
		BattleConfigData value = null;
		if (dicBattleConfigData != null)
		{
			dicBattleConfigData.TryGetValue(name, out value);
		}
		return value;
	}

	public BattleSkillData GetBattleSkillDataByName(string name)
	{
		BattleSkillData value = null;
		if (dicBattleSkillData != null && name != null)
		{
			dicBattleSkillData.TryGetValue(name, out value);
		}
		return value;
	}

	public BattleXinJueData GetBattleXinJueData(int id)
	{
		BattleXinJueData value = null;
		if (dicBattleXinJueData != null)
		{
			dicBattleXinJueData.TryGetValue(id, out value);
		}
		return value;
	}

	public BattleFlyItemData GetBattleFlyItemData(int id)
	{
		BattleFlyItemData value = null;
		if (dicBattleFlyItemData != null)
		{
			dicBattleFlyItemData.TryGetValue(id, out value);
		}
		return value;
	}

	public BattleFlyItemDamageData GetBattleFlyItemDamageData(int id)
	{
		BattleFlyItemDamageData value = null;
		if (dicBattleFlyItemDamageData != null)
		{
			dicBattleFlyItemDamageData.TryGetValue(id, out value);
		}
		return value;
	}

	public BattleWuxueToSkillData GetBattleWuxueToSkillData(int id)
	{
		BattleWuxueToSkillData value = null;
		if (dicBattleWuxueToSkillData != null)
		{
			dicBattleWuxueToSkillData.TryGetValue(id, out value);
		}
		return value;
	}

	public int GetWuxueIdByWeaponId(int weaponId)
	{
		int result = 101003;
		BattleWuxueToSkillData value = null;
		if (dicWeaponIdBattleWuxueToSkillData != null)
		{
			dicWeaponIdBattleWuxueToSkillData.TryGetValue(weaponId, out value);
			if (value != null)
			{
				result = value.Id;
			}
		}
		return result;
	}

	public BattleSkillData GetBattleSkillDataByStateName(string stateName)
	{
		if (stateName == null)
		{
			return null;
		}
		BattleSkillData value = null;
		if (dicBattleSkillDataKeyStateName != null)
		{
			dicBattleSkillDataKeyStateName.TryGetValue(stateName, out value);
		}
		return value;
	}

	public bool CheckLeanSkillId(string skillId)
	{
		BattleSkillData battleSkillDataByName = GetBattleSkillDataByName(skillId);
		if (battleSkillDataByName == null)
		{
			return true;
		}
		return CheckLeanSkill(battleSkillDataByName.stateName);
	}

	public bool CheckLeanSkill(string stateName)
	{
		BattleSkillData battleSkillDataByStateName = GetBattleSkillDataByStateName(stateName);
		if (battleSkillDataByStateName == null)
		{
			return true;
		}
		return Singleton<PlayerDataManager>.Instance.CheckLearnZhaoshi(battleSkillDataByStateName.name);
	}

	public void LoadTaskData()
	{
		if (dicTask_normal != null)
		{
			return;
		}
		listTaskData_normal = ExcelUtil.GetListOject<GProject.Data.TaskData>("TaskNew" + excelExtrNameOfLang, "Task");
		listTaskData_sandbox = new List<GProject.Data.TaskData>();
		dicTask_normal = ExcelUtil.GetDictionary<long, GProject.Data.TaskData>(listTaskData_normal);
		dicTask_sandbox = new Dictionary<long, GProject.Data.TaskData>();
		listMainTaskData_normal = new List<GProject.Data.TaskData>(listTaskData_normal.Count);
		listMainTaskData_sandbox = new List<GProject.Data.TaskData>();
		dictMapTask_noraml = new Dictionary<int, List<GProject.Data.TaskData>>();
		dictMapTask_sandbox = new Dictionary<int, List<GProject.Data.TaskData>>();
		List<GProject.Data.TaskData> value = null;
		for (int num = listTaskData_normal.Count - 1; num >= 0; num--)
		{
			if (listTaskData_normal[num].IsMainTask())
			{
				listMainTaskData_normal.Add(listTaskData_normal[num]);
				listTaskData_normal.RemoveAt(num);
			}
			else
			{
				dictMapTask_noraml.TryGetValue(listTaskData_normal[num].mapId, out value);
				if (value == null)
				{
					value = new List<GProject.Data.TaskData>();
					dictMapTask_noraml[listTaskData_normal[num].mapId] = value;
				}
				value.Add(listTaskData_normal[num]);
			}
		}
		listMainTaskData_normal.Sort((GProject.Data.TaskData a, GProject.Data.TaskData b) => (int)(a.id - b.id));
	}

	public List<GProject.Data.TaskData> GetListTaskDataByMapId(int mapId)
	{
		List<GProject.Data.TaskData> list = null;
		if (dictMapTask != null)
		{
			List<GProject.Data.TaskData> value = null;
			dictMapTask.TryGetValue(mapId, out value);
			if (value != null)
			{
				list = new List<GProject.Data.TaskData>(value);
			}
		}
		if (list == null)
		{
			list = new List<GProject.Data.TaskData>(1);
		}
		return list;
	}

	public void LoadTouchData()
	{
		string excelName = "Touch" + excelExtrNameOfLang;
		string excelName2 = "SandBox_Touch" + excelExtrNameOfLang;
		listTouchDatas_normal = ExcelUtil.GetListOject<TouchData>(excelName, "Touch");
		listTouchDatas_sandbox = ExcelUtil.GetListOject<TouchData>(excelName2, "Touch");
		dicTouchData_normal = ExcelUtil.GetDictionary<int, TouchData>(listTouchDatas_normal);
		dicTouchData_sandbox = ExcelUtil.GetDictionary<int, TouchData>(listTouchDatas_sandbox);
		dicTouchData_normal_orignal = ExcelUtil.GetDictionary<int, TouchData>(excelName, "Touch");
		dicTouchData_sandbox_orignal = ExcelUtil.GetDictionary<int, TouchData>(excelName2, "Touch");
		dicNpcFromTouchData_sandbox = ExcelUtil.GetDictionary<int, TouchData>("SandBox_NpcFromTouch", "Touch");
		foreach (KeyValuePair<int, TouchData> item in dicNpcFromTouchData_sandbox)
		{
			dicTouchData_sandbox_orignal.TryAdd(item.Key, item.Value);
		}
		InitTouchOnMap(listTouchDatas_normal, dicMapTouchData_normal);
		InitTouchOnMap(listTouchDatas_sandbox, dicMapTouchData_sandbox);
	}

	private void InitTouchOnMap(List<TouchData> listTouchDatas, Dictionary<int, List<TouchData>> dicMapTouchData)
	{
		List<TouchData> value = null;
		int num = 0;
		TouchData touchData = null;
		TouchShowCondition touchShowCondition = null;
		List<TouchShowCondition> list = null;
		for (int num2 = listTouchDatas.Count - 1; num2 > -1; num2--)
		{
			touchData = listTouchDatas[num2];
			if (touchData != null)
			{
				list = touchData.GetListTouchShowConditionCanEmpty();
				if (list != null && list.Count > 0)
				{
					for (int i = 0; i < list.Count; i++)
					{
						touchShowCondition = list[i];
						if (touchShowCondition != null)
						{
							num = touchShowCondition.mapId;
							if (!dicMapTouchData.TryGetValue(num, out value))
							{
								value = (dicMapTouchData[num] = new List<TouchData>());
							}
							if (value != null && !value.Contains(touchData))
							{
								value.Add(touchData);
							}
						}
					}
				}
			}
		}
	}

	public SkinData GetSkinDataById(int id)
	{
		SkinData value = null;
		dicSkinData.TryGetValue(id, out value);
		return value;
	}

	public GProject.Data.BuffData GetBuffDataById(int id)
	{
		GProject.Data.BuffData value = null;
		dicBuffData.TryGetValue(id, out value);
		return value;
	}

	public ReadData GetReadDataById(int id)
	{
		ReadData value = null;
		dicReadData.TryGetValue(id, out value);
		return value;
	}

	public PartyData GetPartyDataByIndex(int index)
	{
		PartyData result = null;
		if (listPartyData != null && listPartyData.Count > index)
		{
			result = listPartyData[index];
		}
		return result;
	}

	public PartyData GetPartyDataById(int id)
	{
		PartyData value = null;
		dicPartyData.TryGetValue(id, out value);
		return value;
	}

	public TaskLibData GetTaskLibDataById(int id)
	{
		TaskLibData value = null;
		dicTaskLibData.TryGetValue(id, out value);
		return value;
	}

	public List<TouchData> GetTouchDatasByMapId(int mapId)
	{
		dicMapTouchData.TryGetValue(mapId, out var value);
		if (value == null)
		{
			return new List<TouchData>();
		}
		if (playerData.touchMoveMap != null)
		{
			foreach (int key in playerData.touchMoveMap.Keys)
			{
				if (playerData.touchMoveMap[key] != mapId)
				{
					continue;
				}
				for (int num = listTouchDatas.Count - 1; num > -1; num--)
				{
					if (key == listTouchDatas[num].id)
					{
						if (!value.Contains(listTouchDatas[num]))
						{
							value.Add(listTouchDatas[num]);
						}
						break;
					}
				}
			}
		}
		return value;
	}

	public TouchData GetTouchDataById(int id)
	{
		TouchData value = null;
		dicTouchData.TryGetValue(id, out value);
		return value;
	}

	public void LoadInfoData()
	{
		if (dicLevelUPData == null)
		{
			dicLevelUPData = ExcelUtil.GetDictionary<int, LevelUPData>("角色成长配置表", "LevelUp", "A2");
			dicQualityColorData = ExcelUtil.GetDictionary<int, QualityColorData>("色值相关", "装备品质");
			listRealmData = ExcelUtil.GetListOject<RealmData>("色值相关", "境界");
		}
	}

	public LevelUPData GetLevelUPDataById(int id)
	{
		LevelUPData value = null;
		dicLevelUPData.TryGetValue(id, out value);
		return value;
	}

	public QualityColorData GetQualityColorDataById(int id)
	{
		QualityColorData value = null;
		dicQualityColorData.TryGetValue(id, out value);
		if (value == null)
		{
			return dicQualityColorData[1];
		}
		return value;
	}

	public RealmData GetRealmDataByCombatPower(int combatPower)
	{
		RealmData result = null;
		for (int i = 1; i < listRealmData.Count; i++)
		{
			if (combatPower < listRealmData[i].battle)
			{
				return listRealmData[i - 1];
			}
		}
		return result;
	}

	public GSpineAnimationData GetGSpineAnimationDataByString(string spineName)
	{
		GSpineAnimationData value = null;
		dicGSpineAnimationData.TryGetValue(spineName, out value);
		return value;
	}

	public MonsterData GetMonsterDataById(int id)
	{
		MonsterData value = null;
		switch (playerData.gameLv)
		{
		case -1:
			dicMonsterDataEasy.TryGetValue(id, out value);
			break;
		case 0:
			dicMonsterData.TryGetValue(id, out value);
			break;
		case 1:
			dicMonsterDataHard.TryGetValue(id, out value);
			break;
		default:
			dicMonsterDataHardEX.TryGetValue(id, out value);
			break;
		}
		return value;
	}

	public Dictionary<int, MonsterData> GetMonsterDataList(int lv)
	{
		return lv switch
		{
			-1 => dicMonsterDataEasy, 
			0 => dicMonsterData, 
			1 => dicMonsterDataHard, 
			_ => dicMonsterDataHardEX, 
		};
	}

	public MonsterTeamData GetMonsterTeamDataById(int id)
	{
		MonsterTeamData value = null;
		dicMonsterTeamData.TryGetValue(id, out value);
		return value;
	}

	public BoxData GetBoxDataById(int id)
	{
		BoxData value = null;
		dicBoxData.TryGetValue(id, out value);
		return value;
	}

	public PartnerDataNew GetPartnerDataNewById(int id)
	{
		PartnerDataNew value = null;
		dicPartnerDataNew.TryGetValue(id, out value);
		return value;
	}

	public CollectData GetCollectDataById(int id)
	{
		CollectData value = null;
		dicCollectData.TryGetValue(id, out value);
		return value;
	}

	public TeamData GetTeamDataById(int id)
	{
		TeamData value = null;
		dicTeamData.TryGetValue(id, out value);
		return value;
	}

	public SorceryData GetSorceryDataById(int id)
	{
		SorceryData value = null;
		dicSorceryData.TryGetValue(id, out value);
		return value;
	}

	public TalentData GetATalentData()
	{
		if (dicTalentData != null && dicTalentData.Count > 0)
		{
			using Dictionary<int, TalentData>.ValueCollection.Enumerator enumerator = dicTalentData.Values.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return null;
	}

	public TalentData GetTalentDataById(int id)
	{
		TalentData value = null;
		dicTalentData.TryGetValue(id, out value);
		return value;
	}

	public FetterData GetFetterDataById(int id)
	{
		FetterData value = null;
		dicFetterData.TryGetValue(id, out value);
		return value;
	}

	public List<FetterData> GetListFetterDatasByPartnerId(int id)
	{
		List<FetterData> value = null;
		if (dicListFetterData == null)
		{
			dicListFetterData = new Dictionary<int, List<FetterData>>();
		}
		else
		{
			dicListFetterData.TryGetValue(id, out value);
		}
		if (value == null)
		{
			value = new List<FetterData>();
			if (listFetterData != null)
			{
				for (int i = 0; i < listFetterData.Count; i++)
				{
					if (listFetterData[i].partnerId == id)
					{
						value.Add(listFetterData[i]);
					}
				}
			}
			dicListFetterData[id] = value;
		}
		return value;
	}

	public MapConfig GetMapConfigById(int id)
	{
		MapConfig value = null;
		dicMapConfig.TryGetValue(id, out value);
		if (value == null && id != 999 && id != 0)
		{
			DeBugHelper.LogError($"找不到地图配置：{id}");
		}
		return value;
	}

	private void LoadItemData()
	{
		if (WordManager.Singleton.Open)
		{
			dicGEquipData = ExcelUtil.GetDictionary<int, GEquipData>("item", "装备英文");
			dicGItemData1 = ExcelUtil.GetDictionary<int, GItemData>("item", "药品英文");
			dicGItemData2 = ExcelUtil.GetDictionary<int, GItemData>("item", "食物英文");
			dicGItemData3 = new Dictionary<int, GItemData>();
			dicGItemData4 = ExcelUtil.GetDictionary<int, GItemData>("item", "艺能英文");
			dicGItemData5 = ExcelUtil.GetDictionary<int, GItemData>("item", "秘籍英文");
			dicGItemData6 = ExcelUtil.GetDictionary<int, GItemData>("item", "礼物");
			dicGItemData7 = ExcelUtil.GetDictionary<int, GItemData>("item", "材料英文");
			dicGItemData8 = ExcelUtil.GetDictionary<int, GItemData>("item", "任务英文");
			dicGItemData9 = ExcelUtil.GetDictionary<int, GItemData>("item", "其他英文");
		}
		else
		{
			dicGEquipData = ExcelUtil.GetDictionary<int, GEquipData>("item", "装备");
			dicGItemData1 = ExcelUtil.GetDictionary<int, GItemData>("item", "药品");
			dicGItemData2 = ExcelUtil.GetDictionary<int, GItemData>("item", "食物");
			dicGItemData3 = new Dictionary<int, GItemData>();
			dicGItemData4 = ExcelUtil.GetDictionary<int, GItemData>("item", "艺能");
			dicGItemData5 = ExcelUtil.GetDictionary<int, GItemData>("item", "秘籍");
			dicGItemData6 = ExcelUtil.GetDictionary<int, GItemData>("item", "礼物");
			dicGItemData7 = ExcelUtil.GetDictionary<int, GItemData>("item", "材料");
			dicGItemData8 = ExcelUtil.GetDictionary<int, GItemData>("item", "任务");
			dicGItemData9 = ExcelUtil.GetDictionary<int, GItemData>("item", "其他");
		}
		allSkinEquipConfig = ExcelUtil.GetDictionary<int, SkinEquipData>("SkinEquip", "Equip", "A2", "ID");
		if (allSkinEquipConfig.ContainsKey(0))
		{
			allSkinEquipConfig.Remove(0);
		}
		dicGEquipData.Remove(0);
		dicGItemData1.Remove(0);
		dicGItemData2.Remove(0);
		dicGItemData3.Remove(0);
		dicGItemData4.Remove(0);
		dicGItemData5.Remove(0);
		dicGItemData6.Remove(0);
		dicGItemData7.Remove(0);
		dicGItemData8.Remove(0);
		dicGItemData9.Remove(0);
		dicItemDataAll = new Dictionary<int, GItemData>(dicGItemData1.Count + dicGItemData2.Count + dicGItemData3.Count + dicGItemData4.Count + dicGItemData5.Count + dicGItemData6.Count + dicGItemData7.Count + dicGItemData8.Count + dicGItemData9.Count);
		foreach (KeyValuePair<int, GItemData> item in dicGItemData1)
		{
			dicItemDataAll.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, GItemData> item2 in dicGItemData2)
		{
			dicItemDataAll.Add(item2.Key, item2.Value);
		}
		foreach (KeyValuePair<int, GItemData> item3 in dicGItemData3)
		{
			dicItemDataAll.Add(item3.Key, item3.Value);
		}
		foreach (KeyValuePair<int, GItemData> item4 in dicGItemData4)
		{
			dicItemDataAll.Add(item4.Key, item4.Value);
		}
		foreach (KeyValuePair<int, GItemData> item5 in dicGItemData5)
		{
			dicItemDataAll.Add(item5.Key, item5.Value);
		}
		foreach (KeyValuePair<int, GItemData> item6 in dicGItemData6)
		{
			dicItemDataAll.Add(item6.Key, item6.Value);
		}
		foreach (KeyValuePair<int, GItemData> item7 in dicGItemData7)
		{
			dicItemDataAll.Add(item7.Key, item7.Value);
		}
		foreach (KeyValuePair<int, GItemData> item8 in dicGItemData8)
		{
			dicItemDataAll.Add(item8.Key, item8.Value);
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, GItemData> item9 in dicGItemData9)
		{
			if (dicItemDataAll.ContainsKey(item9.Key))
			{
				list.Add(item9.Key);
			}
			else
			{
				dicItemDataAll.Add(item9.Key, item9.Value);
			}
		}
		_ = list.Count;
		_ = 0;
	}

	public void LoadAllData()
	{
		InitWorldEvolutionData();
		InitDialog();
	}

	public void LoadAllMustData()
	{
		m_bornDataDic = ExcelUtil.GetDictionary<int, BornData>("WorldEvolution", "born", "A2", "id", isClearZero: true);
		m_likeDataDic = ExcelUtil.GetDictionary<int, LikeData>("WorldEvolution", WordManager.Singleton.Open ? "likeEnglish" : "like", "A2", "id", isClearZero: true);
		m_lichangDataDic = ExcelUtil.GetDictionary<int, LichangData>("WorldEvolution", "lichang", "A2", "id", isClearZero: true);
		m_friendsDataDic = ExcelUtil.GetDictionary<int, FriendsData>("WorldEvolution", "friends", "A2", "id", isClearZero: true);
		dicChangeHairMaleData = ExcelUtil.GetDictionary<int, ChangeHairData>("avatarPos", "hairMale", "A2", "id", isClearZero: true);
		dicChangeHairFeMaleData = ExcelUtil.GetDictionary<int, ChangeHairData>("avatarPos", "hairFeMale", "A2", "id", isClearZero: true);
		dicAvatarPosData = ExcelUtil.GetDictionary<string, AvatarPosData>("avatarPos", "body", "A2");
		if (WordManager.Singleton.Open)
		{
			dicAptitudeData = ExcelUtil.GetDictionary<int, AptitudeData>("aptitude", "ChanceEnglish", "A2", "id", isClearZero: true);
		}
		else
		{
			dicAptitudeData = ExcelUtil.GetDictionary<int, AptitudeData>("aptitude", "Chance", "A2", "id", isClearZero: true);
		}
		if (dicAvatarPosData.ContainsKey("0"))
		{
			dicAvatarPosData.Remove("0");
		}
		dicLoadingTipConfig = ExcelUtil.GetDictionary<int, LoadingTipConfig>("LoadingTip", "Config", "A2", "ID");
		listPartyData = ExcelUtil.GetListOject<PartyData>("门派表", "party", "A2").FindAll((PartyData data) => data.id != 0 && !string.IsNullOrEmpty(data.name));
		dicPartyData = ExcelUtil.GetDictionary<int, PartyData>(listPartyData);
		List<int> list = null;
		List<int> list2 = null;
		foreach (KeyValuePair<int, AvatarData> dicAvatarDatum in dicAvatarData)
		{
			if (dicAvatarDatum.Value.sex == 1)
			{
				if (dicAvatarDatum.Value.avatarId == 2)
				{
					list = list.GetNumList(dicAvatarDatum.Value.noShowImageIndex, ';');
				}
				else if (dicAvatarDatum.Value.avatarId == 3)
				{
					list2 = list2.GetNumList(dicAvatarDatum.Value.noShowImageIndex, ';');
				}
			}
		}
		for (int num = dicChangeHairMaleData.Count; num > 0; num--)
		{
			if (!list.Contains(dicChangeHairMaleData[num].qian))
			{
				List<int> list3 = null;
				list3 = list3.GetNumList(dicChangeHairMaleData[num].hou, ';');
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					if (list3.Contains(list2[num2]))
					{
						list3.Remove(list2[num2]);
					}
				}
				m_changeHairMale[dicChangeHairMaleData[num].qian] = list3;
			}
		}
		for (int num3 = 1; num3 < dicChangeHairFeMaleData.Count + 1; num3++)
		{
			List<int> list4 = null;
			list4 = list4.GetNumList(dicChangeHairFeMaleData[num3].hou, ';');
			m_changeHairFeMale[dicChangeHairFeMaleData[num3].qian] = list4;
		}
	}

	private void InitWorldEvolutionData()
	{
		m_worldParameterDataDic = ExcelUtil.GetDictionary<int, WorldParameterData>("WorldEvolution", "world", "A2", "id", isClearZero: true);
		if (WordManager.Singleton.Open)
		{
			m_gangDataDic = ExcelUtil.GetDictionary<int, GangData>("GangData2", "Gang", "A2", "id", isClearZero: true);
			m_gangLvDataDic = ExcelUtil.GetDictionary<int, GangLvData>("GangData2", "GangLv", "A2", "lv", isClearZero: true);
			m_gangNameDataDic = ExcelUtil.GetDictionary<int, GangNameData>("GangData2", "GangName", "A2", "id", isClearZero: true);
			m_gangOrderDataDic = ExcelUtil.GetDictionary<int, GangOrderData>("GangData2", "GangOrder", "A2", "lv", isClearZero: true);
			m_gangTaskDataDic = ExcelUtil.GetDictionary<int, GangTaskData>("GangData2", "GangTask", "A2", "id", isClearZero: true);
			gangStationDict = ExcelUtil.GetDictionary<int, GangStationData>("GangData2", "GangStation", "A2", "stationMapId", isClearZero: true);
			gangStationTypeDict = ExcelUtil.GetDictionary<int, GangStationTypeData>("GangData2", "GangStationType", "A2", "type", isClearZero: true);
			List<GangStationDialogData> listOject = ExcelUtil.GetListOject<GangStationDialogData>("GangData2", "GangStationDialog", "A2");
			gangStationDialog = listOject[0];
			gangPropertyDict = ExcelUtil.GetDictionary<int, GangPropertyData>("GangData2", "GangProperty", "A2", "id", isClearZero: true);
		}
		else
		{
			m_gangDataDic = ExcelUtil.GetDictionary<int, GangData>("GangData", "Gang", "A2", "id", isClearZero: true);
			m_gangLvDataDic = ExcelUtil.GetDictionary<int, GangLvData>("GangData", "GangLv", "A2", "lv", isClearZero: true);
			m_gangNameDataDic = ExcelUtil.GetDictionary<int, GangNameData>("GangData", "GangName", "A2", "id", isClearZero: true);
			m_gangOrderDataDic = ExcelUtil.GetDictionary<int, GangOrderData>("GangData", "GangOrder", "A2", "lv", isClearZero: true);
			m_gangTaskDataDic = ExcelUtil.GetDictionary<int, GangTaskData>("GangData", "GangTask", "A2", "id", isClearZero: true);
			gangStationDict = ExcelUtil.GetDictionary<int, GangStationData>("GangData", "GangStation", "A2", "stationMapId", isClearZero: true);
			gangStationTypeDict = ExcelUtil.GetDictionary<int, GangStationTypeData>("GangData", "GangStationType", "A2", "type", isClearZero: true);
			List<GangStationDialogData> listOject2 = ExcelUtil.GetListOject<GangStationDialogData>("GangData", "GangStationDialog", "A2");
			gangStationDialog = listOject2[0];
			gangPropertyDict = ExcelUtil.GetDictionary<int, GangPropertyData>("GangData", "GangProperty", "A2", "id", isClearZero: true);
		}
		m_explainDataDic = ExcelUtil.GetDictionary<string, ExplainData>("WorldEvolution", WordManager.Singleton.Open ? "explain2" : "explain", "A2", "key");
		m_paramMapDic = ExcelUtil.GetDictionary<string, ExplainData>("WorldEvolution", "paramMap", "A2", "key");
		m_sectDataDic = ExcelUtil.GetDictionary<int, SectData>("门派表", "sect", "A2", "id", isClearZero: true);
		m_fameDataDic = ExcelUtil.GetDictionary<int, FameData>("WorldEvolution", "fame", "A2", "id", isClearZero: true);
		m_characteristicDataDic = ExcelUtil.GetDictionary<int, CharacteristicData>("WorldEvolution", WordManager.Singleton.Open ? "characteristicEnglish" : "characteristic", "A2", "id", isClearZero: true);
		m_dotDataDic = ExcelUtil.GetDictionary<int, DotData>("WorldEvolution", "dot", "A2", "id", isClearZero: true);
		m_cityDataDic = ExcelUtil.GetDictionary<int, CityData>("WorldEvolution", "city", "A2", "id", isClearZero: true);
		m_kongDiDataDic = ExcelUtil.GetDictionary<int, KongDiData>("WorldEvolution", "kongDi", "A2", "id", isClearZero: true);
		m_spawnDataDic = ExcelUtil.GetDictionary<int, SpawnData>("WorldEvolution", "spawn", "A2", "id", isClearZero: true);
		m_jobDataDic = ExcelUtil.GetDictionary<int, JobData>("WorldEvolution", "job", "A2", "id", isClearZero: true);
		if (WordManager.Singleton.Open)
		{
			m_attributeDataDic = ExcelUtil.GetDictionary<int, AttributeData>("WorldEvolution", "attributeEnglish", "A2", "index", isClearZero: true);
		}
		else
		{
			m_attributeDataDic = ExcelUtil.GetDictionary<int, AttributeData>("WorldEvolution", "attribute", "A2", "index", isClearZero: true);
		}
		if (WordManager.Singleton.Open)
		{
			m_inbornDataDic = ExcelUtil.GetDictionary<int, InbornData>("inborn", "inbornEnglish", "A2", "id", isClearZero: true);
		}
		else
		{
			m_inbornDataDic = ExcelUtil.GetDictionary<int, InbornData>("inborn", "inborn", "A2", "id", isClearZero: true);
		}
		if (WordManager.Singleton.Open)
		{
			m_tipsDataDic = ExcelUtil.GetDictionary<int, TipsData>("WorldEvolution", "tipsEnglish", "A2", "id", isClearZero: true);
		}
		else
		{
			m_tipsDataDic = ExcelUtil.GetDictionary<int, TipsData>("WorldEvolution", "tips", "A2", "id", isClearZero: true);
		}
		m_getCjTaskDataDic = ExcelUtil.GetDictionary<int, GetCjTaskData>("WorldEvolution", "GetCjTask", "A2", "id", isClearZero: true);
		if (WordManager.Singleton.Open)
		{
			m_collateralsDataDic = ExcelUtil.GetDictionary<int, CollateralsData>("JingLuo", "collateralsEnglish", "A2", "id", isClearZero: true);
			m_acupointDataDic = ExcelUtil.GetDictionary<int, AcupointData>("JingLuo", "acupointEnglish", "A2", "id", isClearZero: true);
			m_auxiliaryDataDic = ExcelUtil.GetDictionary<int, AuxiliaryData>("JingLuo", "auxiliaryEnglish", "A2", "id", isClearZero: true);
		}
		else
		{
			m_collateralsDataDic = ExcelUtil.GetDictionary<int, CollateralsData>("JingLuo", "collaterals", "A2", "id", isClearZero: true);
			m_acupointDataDic = ExcelUtil.GetDictionary<int, AcupointData>("JingLuo", "acupoint", "A2", "id", isClearZero: true);
			m_auxiliaryDataDic = ExcelUtil.GetDictionary<int, AuxiliaryData>("JingLuo", "auxiliary", "A2", "id", isClearZero: true);
		}
		m_npcXingWeiDataDic = ExcelUtil.GetDictionary<int, NpcXingWeiData>("NPC", "NpcXingWei", "A2", "id", isClearZero: true);
		m_npcXingWeiTalkDataDic = ExcelUtil.GetDictionary<int, NpcXingWeiTalkData>("NPC", "NpcXingWeiTalk", "A2", "id", isClearZero: true);
		if (WordManager.Singleton.Open)
		{
			m_dicShopData = ExcelUtil.GetDictionary<int, ShopData>("shop2", "shop", "A2", "id", isClearZero: true);
			m_listShopItemData = ExcelUtil.GetDictionary<int, ShopItemData>("shop2", "wares", "A2", "id", isClearZero: true);
		}
		else
		{
			m_dicShopData = ExcelUtil.GetDictionary<int, ShopData>("shop", "shop", "A2", "id", isClearZero: true);
			m_listShopItemData = ExcelUtil.GetDictionary<int, ShopItemData>("shop", "wares", "A2", "id", isClearZero: true);
		}
		dicCurrencyDataAll = ExcelUtil.GetDictionary<int, CurrencyData>("currency", "currency", "A1", "ID", isClearZero: true);
		dicUIAwardData = ExcelUtil.GetDictionary<int, UIAwardData>("奖励组", "任务清单", "A1", "id", isClearZero: true);
		dicSkillGrowData = ExcelUtil.GetDictionary<string, SkillGrowData>("skillgrow", "Sheet1", "A2");
		dicZbFjShuXingData = ExcelUtil.GetDictionary<int, ZbFjShuXingData>("Library", "属性取值", "A3", "id", isClearZero: true);
		m_wuqiTypeData = ExcelUtil.GetDictionary<int, WuqiTypeData>("WuqiType", "body", "A2", "id", isClearZero: true);
		m_mapBufferData = ExcelUtil.GetDictionary<string, MapBufferData>("MapBuffer", WordManager.Singleton.Open ? "body2" : "body", "A2");
		m_mapCameraData = ExcelUtil.GetDictionary<int, MapCameraData>("MapCamera", "body", "A2", "id", isClearZero: true);
		if (WordManager.Singleton.Open)
		{
			m_refreshData = ExcelUtil.GetDictionary<int, RefreshData>("RefreshBoss", "Refresh2", "A2", "id", isClearZero: true);
			m_refreshTalkData = ExcelUtil.GetDictionary<int, RefreshTalkData>("RefreshBoss", "RefreshTalk2", "A2", "id", isClearZero: true);
		}
		else
		{
			m_refreshData = ExcelUtil.GetDictionary<int, RefreshData>("RefreshBoss", "Refresh", "A2", "id", isClearZero: true);
			m_refreshTalkData = ExcelUtil.GetDictionary<int, RefreshTalkData>("RefreshBoss", "RefreshTalk", "A2", "id", isClearZero: true);
		}
		m_taskFreezeData_normal = ExcelUtil.GetDictionary<int, TaskFreezeData>("TaskFreeze", "body", "A1", "id", isClearZero: true);
		dicNpcAiData = ExcelUtil.GetDictionary<int, NpcAiData>("monster", "RNPC", "A2", "level");
		dicBattleTeXiaoFeMalePosData = ExcelUtil.GetDictionary<string, BattleTeXiaoFeMalePos>("SkillTeXiaoPos", "femalePos", "A2");
		dicBattleTeXiaoMalePosData = ExcelUtil.GetDictionary<string, BattleTeXiaoFeMalePos>("SkillTeXiaoPos", "malePos", "A2");
		dicJingJieLvXiData = ExcelUtil.GetDictionary<int, JingJieLvXiData>("战斗属性计算公式", "境界等级系数", "A2", "id", isClearZero: true);
		dicZbHouZuiData = ExcelUtil.GetDictionary<int, ZbHouZuiData>("Library", "装备后缀", "A2", "ID", isClearZero: true);
		dicZbDiaoLuoData = ExcelUtil.GetDictionary<int, ZbDiaoLuoData>("装备随机掉落配置", "掉落基础配置", "A2", "id", isClearZero: true);
		dicJingJieLvData = ExcelUtil.GetDictionary<int, JingJieLvData>("战斗属性计算公式", "JingJieLv", "A2", "id", isClearZero: true);
		if (WordManager.Singleton.Open)
		{
			passiveSkillDataDict = ExcelUtil.GetDictionary<int, PassiveSkillData>("ECA_EN", "PassiveSkillData", "A2", "id", isClearZero: true);
			effectDataDict = ExcelUtil.GetDictionary<int, EffectData>("ECA_EN", "EffectData", "A2", "id", isClearZero: true);
			buffDataDict = ExcelUtil.GetDictionary<int, ECA.BuffData>("ECA_EN", "BuffData", "A2", "id", isClearZero: true);
		}
		else
		{
			passiveSkillDataDict = ExcelUtil.GetDictionary<int, PassiveSkillData>("ECA", "PassiveSkillData", "A2", "id", isClearZero: true);
			effectDataDict = ExcelUtil.GetDictionary<int, EffectData>("ECA", "EffectData", "A2", "id", isClearZero: true);
			buffDataDict = ExcelUtil.GetDictionary<int, ECA.BuffData>("ECA", "BuffData", "A2", "id", isClearZero: true);
		}
		dicTouchPosData = ExcelUtil.GetDictionary<int, TouchPosData>("TouchPos", "content", "A2", "id", isClearZero: true);
		dicNpcSpawnGlobalConf = ExcelUtil.GetDictionary<int, NpcSpawnGlobalConf>("NpcSpawn", "config", "A2", "id", isClearZero: true);
		dicNpcScoutGlobalConf = ExcelUtil.GetDictionary<int, NpcScoutGlobalConf>("NpcScout", "config", "A2", "id", isClearZero: true);
		if (WordManager.Singleton.Open)
		{
			dicBetShopConfigData = ExcelUtil.GetDictionary<int, BetShopConfigData>("BetShop2", "Config", "A2", "id", isClearZero: true);
			dicBetShopTalkData = ExcelUtil.GetDictionary<int, BetShopTalkData>("BetShop2", "Talk", "A2", "id", isClearZero: true);
			dicBetShopLipsData = ExcelUtil.GetDictionary<int, BetShopLipsData>("BetShop2", "Lips", "A2", "id", isClearZero: true);
			dicBetShopBetData = ExcelUtil.GetDictionary<int, BetShopBetData>("BetShop2", "Bet", "A2", "id", isClearZero: true);
			FinshingDataDic = ExcelUtil.GetDictionary<int, FinshingData>("fishing", "Config", "A2", "id", isClearZero: true);
			dicSkillTaskData = ExcelUtil.GetDictionary<int, SkillTaskData>("BetShop2", "SkillTask", "A2", "id", isClearZero: true);
			dicSkillLvData = ExcelUtil.GetDictionary<int, SkillLv>("BetShop2", "SkillLv", "A2", "id", isClearZero: true);
			dicSkillValueData = ExcelUtil.GetDictionary<int, SkillValue>("BetShop2", "SkillValue", "A2", "id", isClearZero: true);
			dicSeartBattleData = ExcelUtil.GetDictionary<int, SeartBattleData>("BetShop2", "SeartBattle", "A2", "id", isClearZero: true);
			dicSeartRewardData = ExcelUtil.GetDictionary<int, SeartRewardData>("BetShop2", "SeartReward", "A2", "id", isClearZero: true);
		}
		else
		{
			dicBetShopConfigData = ExcelUtil.GetDictionary<int, BetShopConfigData>("BetShop", "Config", "A2", "id", isClearZero: true);
			dicBetShopTalkData = ExcelUtil.GetDictionary<int, BetShopTalkData>("BetShop", "Talk", "A2", "id", isClearZero: true);
			dicBetShopLipsData = ExcelUtil.GetDictionary<int, BetShopLipsData>("BetShop", "Lips", "A2", "id", isClearZero: true);
			dicBetShopBetData = ExcelUtil.GetDictionary<int, BetShopBetData>("BetShop", "Bet", "A2", "id", isClearZero: true);
			FinshingDataDic = ExcelUtil.GetDictionary<int, FinshingData>("fishing", "Config", "A2", "id", isClearZero: true);
			dicSkillTaskData = ExcelUtil.GetDictionary<int, SkillTaskData>("BetShop", "SkillTask", "A2", "id", isClearZero: true);
			dicSkillLvData = ExcelUtil.GetDictionary<int, SkillLv>("BetShop", "SkillLv", "A2", "id", isClearZero: true);
			dicSkillValueData = ExcelUtil.GetDictionary<int, SkillValue>("BetShop", "SkillValue", "A2", "id", isClearZero: true);
			dicSeartBattleData = ExcelUtil.GetDictionary<int, SeartBattleData>("BetShop", "SeartBattle", "A2", "id", isClearZero: true);
			dicSeartRewardData = ExcelUtil.GetDictionary<int, SeartRewardData>("BetShop", "SeartReward", "A2", "id", isClearZero: true);
		}
		if (FinshingDataDic.ContainsKey(0))
		{
			FinshingDataDic.Remove(0);
		}
		if (dicSkillTaskData.ContainsKey(0))
		{
			dicSkillTaskData.Remove(0);
		}
		if (dicSkillLvData.ContainsKey(0))
		{
			dicSkillLvData.Remove(0);
		}
		if (dicSkillValueData.ContainsKey(0))
		{
			dicSkillValueData.Remove(0);
		}
		if (dicSeartBattleData.ContainsKey(0))
		{
			dicSkillLvData.Remove(0);
		}
		if (dicSeartRewardData.ContainsKey(0))
		{
			dicSkillValueData.Remove(0);
		}
		if (dicBetShopConfigData.ContainsKey(0))
		{
			dicBetShopConfigData.Remove(0);
		}
		if (dicBetShopTalkData.ContainsKey(0))
		{
			dicBetShopTalkData.Remove(0);
		}
		if (dicBetShopLipsData.ContainsKey(0))
		{
			dicBetShopLipsData.Remove(0);
		}
		if (dicBetShopBetData.ContainsKey(0))
		{
			dicBetShopBetData.Remove(0);
		}
		if (dicSkillGrowData.ContainsKey("0"))
		{
			dicSkillGrowData.Remove("0");
		}
		if (m_mapBufferData.ContainsKey("0"))
		{
			m_mapBufferData.Remove("0");
		}
		foreach (KeyValuePair<int, GangData> item in m_gangDataDic)
		{
			item.Value.OnInit();
		}
		foreach (KeyValuePair<int, GangTaskData> item2 in m_gangTaskDataDic)
		{
			item2.Value.OnInit();
		}
		foreach (KeyValuePair<int, GangOrderData> item3 in m_gangOrderDataDic)
		{
			item3.Value.OnInit();
		}
		foreach (KeyValuePair<int, GangStationTypeData> item4 in gangStationTypeDict)
		{
			item4.Value.OnInit();
		}
		gangStationDialog.OnInit();
		foreach (KeyValuePair<int, PassiveSkillData> item5 in passiveSkillDataDict)
		{
			item5.Value.OnInit();
		}
		foreach (KeyValuePair<int, EffectData> item6 in effectDataDict)
		{
			item6.Value.OnInit();
		}
		foreach (KeyValuePair<int, ECA.BuffData> item7 in buffDataDict)
		{
			item7.Value.OnInit();
		}
	}

	public float GetJingJieXiValue(string name, int jingJieLv)
	{
		foreach (KeyValuePair<int, JingJieLvData> dicJingJieLvDatum in dicJingJieLvData)
		{
			if (dicJingJieLvDatum.Value.level == jingJieLv && dicJingJieLvDatum.Value.name.Equals(name))
			{
				return dicJingJieLvDatum.Value.value;
			}
		}
		return 1f;
	}

	public HashSet<string> GetJingJieXiNameList()
	{
		if (jingjieXiNameList != null)
		{
			return jingjieXiNameList;
		}
		jingjieXiNameList = new HashSet<string>();
		foreach (KeyValuePair<int, JingJieLvData> dicJingJieLvDatum in dicJingJieLvData)
		{
			jingjieXiNameList.Add(dicJingJieLvDatum.Value.name);
		}
		return jingjieXiNameList;
	}

	public string GetWqHouZhui(MyEuipData myEuip, int attribute)
	{
		if (myEuip.zhuShuXingType == 0 || myEuip.itemConf.GetEquipType() != GProject.EquipType.武器)
		{
			return "";
		}
		foreach (KeyValuePair<int, ZbHouZuiData> dicZbHouZuiDatum in dicZbHouZuiData)
		{
			if (dicZbHouZuiDatum.Value.lvel == attribute && myEuip.zhuShuXingType == dicZbHouZuiDatum.Value.type)
			{
				return "·" + dicZbHouZuiDatum.Value.txt;
			}
		}
		return "";
	}

	public void InitNameData()
	{
		if (m_anmeDataDic == null || m_anmeDataDic.Count == 0)
		{
			if (WordManager.Singleton.Open)
			{
				m_anmeDataDic = ExcelUtil.GetDictionary<int, WordNameData>("WorldEvolution", "name2", "A2");
			}
			else
			{
				m_anmeDataDic = ExcelUtil.GetDictionary<int, WordNameData>("WorldEvolution", "name", "A2");
			}
			if (m_anmeDataDic.ContainsKey(0))
			{
				m_anmeDataDic.Remove(0);
			}
		}
	}

	public void InitMapData()
	{
		dicMapOperate = ExcelUtil.GetDictionary<string, MapOperateData>("MapOperate", "MapConfig", "A1", "key");
		dicMapPaths = ExcelUtil.GetDictionary<int, MapPathData>("MapPath", "MapConfig", "A1", "StartId");
		dicWeather = ExcelUtil.GetDictionary<int, WeatherData>("weather", "sceneweather", "A2", "mapId");
		dicSit = ExcelUtil.GetDictionary<int, SitData>("sit", "sit", "A2", "seatId");
		dicExit = ExcelUtil.GetDictionary<int, ExitData>("sit", "exit", "A2", "mapId");
		dicHotelInfo = ExcelUtil.GetDictionary<int, HotelInfoData>("WorldTime", "Hotel", "A2", "mapId");
		dicStateControl = ExcelUtil.GetDictionary<int, StateControlData>("WorldTime", "StateControl", "A2");
		dicFriendship = ExcelUtil.GetDictionary<string, FriendshipData>("friendship", "config", "A2", "property");
	}

	public void InitDialog()
	{
		if (WordManager.Singleton.Open)
		{
			dicInitDialog = ExcelUtil.GetDictionary<int, DialogData>("NPC_EN", "Dialog", "A2");
			dicSelfAction = ExcelUtil.GetDictionary<int, SelfActionConf>("NPC_EN", "SelfAction", "A2");
			dicProAction = ExcelUtil.GetDictionary<int, SelfActionConf>("NPC_EN", "proAction", "A2");
			dicNpcAction = ExcelUtil.GetDictionary<int, NpcActionConf>("NPC_EN", "NpcAction", "A2");
			dicPlayerAction = ExcelUtil.GetDictionary<int, PlayerActionConf>("NPC_EN", "PlayerAction", "A2");
			dicStoryAction = ExcelUtil.GetDictionary<int, StoryActionData>("NPC_EN", "storyAction", "A2");
			dicMultiAction = ExcelUtil.GetDictionary<int, MultiActionConf>("NPC_EN", "multiAction", "A2");
			dicLipsData = ExcelUtil.GetDictionary<int, LipsData>("NPC_EN", "ActionDialog", "A2");
			dicDialogTerm = ExcelUtil.GetDictionary<int, DiaLogTerm>("NPC_EN", "dialogTerm", "A2");
			dicDialogChange = ExcelUtil.GetDictionary<int, DialogChange>("NPC_EN", "dialogChange", "A2");
			dicNpcDialog = ExcelUtil.GetDictionary<int, NpcDialogData>("NPC_EN", "NpcDialog", "A2");
			dicNpcDialogLips = ExcelUtil.GetDictionary<int, NpcDialogLipsData>("NPC_EN", "NpcDialogLips", "A2");
			dicStoryNpc = ExcelUtil.GetDictionary<int, StoryNpcData>("NPC_EN", "NPC", "A2");
		}
		else
		{
			dicInitDialog = ExcelUtil.GetDictionary<int, DialogData>("NPC", "Dialog", "A2");
			dicSelfAction = ExcelUtil.GetDictionary<int, SelfActionConf>("NPC", "SelfAction", "A2");
			dicProAction = ExcelUtil.GetDictionary<int, SelfActionConf>("NPC", "proAction", "A2");
			dicNpcAction = ExcelUtil.GetDictionary<int, NpcActionConf>("NPC", "NpcAction", "A2");
			dicPlayerAction = ExcelUtil.GetDictionary<int, PlayerActionConf>("NPC", "PlayerAction", "A2");
			dicStoryAction = ExcelUtil.GetDictionary<int, StoryActionData>("NPC", "storyAction", "A2");
			dicMultiAction = ExcelUtil.GetDictionary<int, MultiActionConf>("NPC", "multiAction", "A2");
			dicLipsData = ExcelUtil.GetDictionary<int, LipsData>("NPC", "ActionDialog", "A2");
			dicDialogTerm = ExcelUtil.GetDictionary<int, DiaLogTerm>("NPC", "dialogTerm", "A2");
			dicDialogChange = ExcelUtil.GetDictionary<int, DialogChange>("NPC", "dialogChange", "A2");
			dicNpcDialog = ExcelUtil.GetDictionary<int, NpcDialogData>("NPC", "NpcDialog", "A2");
			dicNpcDialogLips = ExcelUtil.GetDictionary<int, NpcDialogLipsData>("NPC", "NpcDialogLips", "A2");
			dicStoryNpc = ExcelUtil.GetDictionary<int, StoryNpcData>("NPC", "NPC", "A2");
		}
		dicWorldTime = ExcelUtil.GetDictionary<int, WorldTimeData>("WorldTime", "config", "A2");
		dicBackRoom = ExcelUtil.GetDictionary<int, BackroomData>("dungeon", "config", "A2", "uid");
		dicTouchRange = ExcelUtil.GetDictionary<int, TouchRangeData>("TouchRange", "Range", "A2");
		dicPlayerEventData = ExcelUtil.GetDictionary<int, PlayerEventData>("WorldTime", "PlayerEvent", "A2");
		dicHouseData = ExcelUtil.GetDictionary<int, HouseData>("WorldEvolution", "house", "A2");
		dicNpcIdleAnim = ExcelUtil.GetDictionary<int, NpcIdleAnimData>("WorldTime", "IdleAnim", "A2");
		dicNpcSingleIdleAnim = ExcelUtil.GetDictionary<int, NpcSingleIdleAnimData>("WorldTime", "SingleAnim", "A2");
		dicSitOffset = ExcelUtil.GetDictionary<int, SitOffsetData>("sit", "offset", "A2");
		dicStealGlobal = ExcelUtil.GetDictionary<int, StealGlobalData>("Steal", "config", "A2");
		dicGymsMain = ExcelUtil.GetDictionary<int, GymsMainConf>("Gyms", "Main", "A2");
		dicGymsJob = ExcelUtil.GetDictionary<int, GymsJobConf>("Gyms", "Job", "A2");
		dicGymsGlobal = ExcelUtil.GetDictionary<int, GymsGlobalConf>("Gyms", "config", "A2");
		dicCaptureGlobal = ExcelUtil.GetDictionary<int, CaptureGlobalConf>("Capture", "config", "A2");
		dicGoOnPatrolConfig = ExcelUtil.GetDictionary<int, GoOnPatrolConfig>("GoOnPatrol", "Line", "A2", "ID");
		dicArrestConfig = ExcelUtil.GetDictionary<int, ArrestData>("GoOnPatrol", "Arrest", "A2", "ID");
		dicBrothelConfig = ExcelUtil.GetDictionary<int, BrothelConfig>("Brothel", "Config", "A2", "ID");
		dicPoetryConfig = ExcelUtil.GetDictionary<int, PoetryConfig>("Poetry", "Config", "A2", "ID");
		InitSelfActionConfByMap();
	}

	private void InitSelfActionConfByMap()
	{
		Dictionary<int, MapConfig>.KeyCollection keys = dicMapConfig.Keys;
		foreach (int item in keys)
		{
			selfConfByMap[item] = new Dictionary<int, SelfActionConf>();
		}
		foreach (SelfActionConf value in dicSelfAction.Values)
		{
			foreach (int item2 in keys)
			{
				if (NpcActionUtil.IsMatchMapReq(value.mapReq, item2))
				{
					selfConfByMap[item2].Add(value.id, value);
				}
			}
		}
	}

	public void InitSetingByPlayer()
	{
		if (Singleton<GameLocalDataManager>.Instance.GetJsonByName("SettingInfoJson") != null)
		{
			return;
		}
		if (infoSettingData == null)
		{
			infoSettingData = new InfoSettingData();
		}
		WindowData = ExcelUtil.GetListOject<WindowData>("setting", "window", "A2");
		Resolution currentResolution = Screen.currentResolution;
		Debug.LogError($"我电脑的分辨率是X===={currentResolution.width},Y======={currentResolution.height}");
		myStartIndex = -1;
		for (int i = 0; i < WindowData.Count; i++)
		{
			if (WindowData[i].weight == currentResolution.width && WindowData[i].hight == currentResolution.height)
			{
				myStartWeight = WindowData[i].weight;
				myStartHight = WindowData[i].hight;
				myStartIndex = i;
				Debug.LogError($"我分辨率下拉index是===={i}");
			}
		}
		if (myStartIndex < 0)
		{
			myStartIndex = Math.Min(3, WindowData.Count - 1);
			myStartWeight = WindowData[myStartIndex].weight;
			myStartHight = WindowData[myStartIndex].hight;
			Debug.LogError("初始分辨率获取失败，已使用默认1080p");
		}
		Screen.SetResolution(myStartWeight, myStartHight, fullscreen: true);
	}

	public void InitSeting()
	{
		WindowData = ExcelUtil.GetListOject<WindowData>("setting", "window", "A2");
		SettingOtherData = ExcelUtil.GetListOject<SettingOtherData>("setting", "other", "A2");
		SettingData = ExcelUtil.GetDictionary<int, SettingData>("setting", "key1", "A2");
		GamepadEventConfigs = ExcelUtil.GetDictionary<int, GamepadEventConfig>("setting", "GamepadEvent", "A2", "ActionID");
		KeyCodeConfigs = ExcelUtil.GetDictionary<string, KeyCodeConfig>("setting", "KeyCodeData", "A2", "KeyCode");
		string[] jsonByNameNew = Singleton<GameLocalDataManager>.Instance.GetJsonByNameNew("SettingInfoJson");
		if (infoSettingData == null)
		{
			infoSettingData = new InfoSettingData();
		}
		if (jsonByNameNew == null)
		{
			InitSettingInfoJson();
		}
		else
		{
			string[] array = jsonByNameNew[0].Split(',');
			if (array.Length <= 2)
			{
				InitSettingInfoJson();
				jsonByNameNew = Singleton<GameLocalDataManager>.Instance.GetJsonByNameNew("SettingInfoJson");
				array = jsonByNameNew[0].Split(',');
			}
			int num = 0;
			infoSettingData.weight = int.Parse(array[num++]);
			infoSettingData.height = int.Parse(array[num++]);
			infoSettingData.isFull = bool.Parse(array[num++]);
			infoSettingData.isOpenViolence = bool.Parse(array[num++]);
			infoSettingData.soundEffect = float.Parse(array[num++]);
			infoSettingData.soundVolume = float.Parse(array[num++]);
			infoSettingData.index = int.Parse(array[num++]);
			infoSettingData.skill1 = array[num++];
			infoSettingData.skill2 = array[num++];
			infoSettingData.skill3 = array[num++];
			infoSettingData.skill4 = array[num++];
			infoSettingData.skill5 = array[num++];
			infoSettingData.magic = array[num++];
			infoSettingData.qingKung = array[num++];
			infoSettingData.icon1 = array[num++];
			infoSettingData.icon2 = array[num++];
			infoSettingData.block = array[num++];
			infoSettingData.breakOut = array[num++];
			infoSettingData.jump = array[num++];
			infoSettingData.leap = array[num++];
			infoSettingData.putten = array[num++];
			infoSettingData.thump = array[num++];
			infoSettingData.up = array[num++];
			infoSettingData.down = array[num++];
			infoSettingData.left = array[num++];
			infoSettingData.right = array[num++];
			infoSettingData.idx = 0;
			if (array.Length >= num + 1)
			{
				infoSettingData.idx = int.Parse(array[num++]);
			}
		}
		SettingDataLoaded = true;
		if (dicAudioData == null)
		{
			dicAudioData = ExcelUtil.GetDictionary<string, AudioData>("Audio", "sounds", "A2");
		}
		if (dicAudioMapData == null)
		{
			dicAudioMapData = ExcelUtil.GetDictionary<int, AudioMapData>("Audio", "mapSound", "A2");
		}
		GetSettingJsonStrArray();
		void InitSettingInfoJson()
		{
			List<string> list = new List<string>();
			list.Clear();
			int num2 = ((myStartWeight != 0) ? myStartWeight : WindowData[0].weight);
			int num3 = ((myStartHight != 0) ? myStartHight : WindowData[0].hight);
			list.Add($"{num2},{num3}");
			list.Add(SettingOtherData[0].isFull + "," + SettingOtherData[0].isOpen + "," + SettingOtherData[0].music + "," + SettingOtherData[0].effect + "," + SettingOtherData[0].index);
			foreach (KeyValuePair<int, SettingData> settingDatum in SettingData)
			{
				if (SettingOtherData[0].index == 0)
				{
					list.Add(settingDatum.Value.key1);
				}
				else if (SettingOtherData[0].index == 1)
				{
					list.Add(settingDatum.Value.key2);
				}
				else if (SettingOtherData[0].index == 2)
				{
					list.Add(settingDatum.Value.key3);
				}
			}
			list.Add(myStartIndex.ToString());
			Singleton<GameLocalDataManager>.Instance.SaveJsonByName(list, "SettingInfoJson");
			infoSettingData.weight = myStartWeight;
			infoSettingData.height = myStartHight;
			infoSettingData.isFull = SettingOtherData[0].isFull;
			infoSettingData.isOpenViolence = SettingOtherData[0].isOpen;
			infoSettingData.soundEffect = SettingOtherData[0].effect;
			infoSettingData.soundVolume = SettingOtherData[0].music;
			infoSettingData.index = SettingOtherData[0].index;
			infoSettingData.idx = myStartIndex;
			DefaultSet(infoSettingData, SettingOtherData[0].index);
		}
	}

	public string[] GetSettingJsonStrArray()
	{
		string[] jsonByNameNew = Singleton<GameLocalDataManager>.Instance.GetJsonByNameNew("SettingJson");
		if (jsonByNameNew == null || jsonByNameNew.Length == 0)
		{
			InitSettingJson();
			jsonByNameNew = Singleton<GameLocalDataManager>.Instance.GetJsonByNameNew("SettingJson");
			return jsonByNameNew[0].Split(',');
		}
		string[] array = jsonByNameNew[0].Split(',');
		LogTool.TLog("游戏设置Json: " + jsonByNameNew[0]);
		if (array.Length <= 2)
		{
			InitSettingJson();
			jsonByNameNew = Singleton<GameLocalDataManager>.Instance.GetJsonByNameNew("SettingJson");
			array = jsonByNameNew[0].Split(',');
		}
		return array;
		void InitSettingJson()
		{
			int num = ((myStartWeight != 0) ? myStartWeight : WindowData[0].weight);
			int num2 = ((myStartHight != 0) ? myStartHight : WindowData[0].hight);
			_ = Singleton<GDataManager>.Instance.WindowData;
			Dictionary<int, SettingData> settingData = Singleton<GDataManager>.Instance.SettingData;
			List<SettingOtherData> settingOtherData = Singleton<GDataManager>.Instance.SettingOtherData;
			List<string> list = new List<string>();
			list.Clear();
			list.Add(num + "," + num2);
			list.Add(settingOtherData[0].isFull + "," + settingOtherData[0].isOpen + "," + settingOtherData[0].music + "," + settingOtherData[0].effect + "," + settingOtherData[0].index);
			foreach (KeyValuePair<int, SettingData> item in settingData)
			{
				list.Add(item.Value.key1);
			}
			foreach (KeyValuePair<int, SettingData> item2 in settingData)
			{
				list.Add(item2.Value.key2);
			}
			foreach (KeyValuePair<int, SettingData> item3 in settingData)
			{
				list.Add(item3.Value.key3);
			}
			list.Add(myStartIndex.ToString());
			Singleton<GameLocalDataManager>.Instance.SaveJsonByName(list, "SettingJson");
			infoSettingData.idx = myStartIndex;
			LogTool.TLog("初始化游戏设置");
		}
	}

	public void DefaultSet(InfoSettingData infoSettingData, int keyCodeIndex)
	{
		int num = 0;
		switch (keyCodeIndex)
		{
		case 0:
			infoSettingData.skill1 = SettingData[num++].key1;
			infoSettingData.skill2 = SettingData[num++].key1;
			infoSettingData.skill3 = SettingData[num++].key1;
			infoSettingData.skill4 = SettingData[num++].key1;
			infoSettingData.skill5 = SettingData[num++].key1;
			infoSettingData.magic = SettingData[num++].key1;
			infoSettingData.qingKung = SettingData[num++].key1;
			infoSettingData.icon1 = SettingData[num++].key1;
			infoSettingData.icon2 = SettingData[num++].key1;
			infoSettingData.block = SettingData[num++].key1;
			infoSettingData.breakOut = SettingData[num++].key1;
			infoSettingData.jump = SettingData[num++].key1;
			infoSettingData.leap = SettingData[num++].key1;
			infoSettingData.putten = SettingData[num++].key1;
			infoSettingData.thump = SettingData[num++].key1;
			infoSettingData.up = SettingData[num++].key1;
			infoSettingData.down = SettingData[num++].key1;
			infoSettingData.left = SettingData[num++].key1;
			infoSettingData.right = SettingData[num++].key1;
			break;
		case 1:
			infoSettingData.skill1 = SettingData[num++].key2;
			infoSettingData.skill2 = SettingData[num++].key2;
			infoSettingData.skill3 = SettingData[num++].key2;
			infoSettingData.skill4 = SettingData[num++].key2;
			infoSettingData.skill5 = SettingData[num++].key2;
			infoSettingData.magic = SettingData[num++].key2;
			infoSettingData.qingKung = SettingData[num++].key2;
			infoSettingData.icon1 = SettingData[num++].key2;
			infoSettingData.icon2 = SettingData[num++].key2;
			infoSettingData.block = SettingData[num++].key2;
			infoSettingData.breakOut = SettingData[num++].key2;
			infoSettingData.jump = SettingData[num++].key2;
			infoSettingData.leap = SettingData[num++].key2;
			infoSettingData.putten = SettingData[num++].key2;
			infoSettingData.thump = SettingData[num++].key2;
			infoSettingData.up = SettingData[num++].key2;
			infoSettingData.down = SettingData[num++].key2;
			infoSettingData.left = SettingData[num++].key2;
			infoSettingData.right = SettingData[num++].key2;
			break;
		case 2:
			infoSettingData.skill1 = SettingData[num++].key3;
			infoSettingData.skill2 = SettingData[num++].key3;
			infoSettingData.skill3 = SettingData[num++].key3;
			infoSettingData.skill4 = SettingData[num++].key3;
			infoSettingData.skill5 = SettingData[num++].key3;
			infoSettingData.magic = SettingData[num++].key3;
			infoSettingData.qingKung = SettingData[num++].key3;
			infoSettingData.icon1 = SettingData[num++].key3;
			infoSettingData.icon2 = SettingData[num++].key3;
			infoSettingData.block = SettingData[num++].key3;
			infoSettingData.breakOut = SettingData[num++].key3;
			infoSettingData.jump = SettingData[num++].key3;
			infoSettingData.leap = SettingData[num++].key3;
			infoSettingData.putten = SettingData[num++].key3;
			infoSettingData.thump = SettingData[num++].key3;
			infoSettingData.up = SettingData[num++].key3;
			infoSettingData.down = SettingData[num++].key3;
			infoSettingData.left = SettingData[num++].key3;
			infoSettingData.right = SettingData[num++].key3;
			break;
		}
	}

	public void ClearNameData()
	{
		m_anmeDataDic.Clear();
	}

	public LanguageData GetlanguageDataByKey(string key)
	{
		LanguageData value = null;
		languageDataText.TryGetValue(key, out value);
		return value;
	}

	public string GetLangText(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return string.Empty;
		}
		if (SteamHelper.IsGameLanguage(GameLanguage.schinese) || SteamHelper.IsGameLanguage(GameLanguage.tchinese))
		{
			return key;
		}
		if (!dic_LangCX.TryGetValue(key.TrimEnd().TrimStart(), out var value))
		{
			return key;
		}
		return value.En;
	}

	public AvatarData GetAvatarDataDataByKey(int avatarId, int sex)
	{
		AvatarData value = null;
		int num = 0;
		num = ((avatarId < 10) ? (avatarId + 1 + (sex - 1) * 10) : (20 + 2 * (avatarId - 10) + sex));
		dicAvatarData.TryGetValue(num, out value);
		return value;
	}

	public EnvironmentSoundData GetEnvironmentSoundDataByKey(string key)
	{
		EnvironmentSoundData value = null;
		if (dicEnvironmentSoundData != null)
		{
			dicEnvironmentSoundData.TryGetValue(key, out value);
		}
		return value;
	}

	public List<string> GetAllNoShowAvatarName()
	{
		return allMaleNoShowImages;
	}

	public GProject.Data.TaskData GetTaskDataById(long id)
	{
		GProject.Data.TaskData value = null;
		dicTask.TryGetValue(id, out value);
		return value;
	}

	public GProject.Data.TaskData GetNextMainTask(long id)
	{
		if (listMainTaskData != null)
		{
			for (int i = 0; i < listMainTaskData.Count; i++)
			{
				if (listMainTaskData[i].id > id)
				{
					return listMainTaskData[i];
				}
			}
		}
		return null;
	}

	public AvatarPosData GetAvatarPosDataByKey(string id)
	{
		AvatarPosData value = null;
		dicAvatarPosData.TryGetValue(id, out value);
		return value;
	}

	public AudioMapData GetSoundMapKey(int id)
	{
		AudioMapData value = null;
		dicAudioMapData.TryGetValue(id, out value);
		return value;
	}

	public GuideData GetGuideDataById(int id)
	{
		GuideData value = null;
		dicGuideData.TryGetValue(id, out value);
		return value;
	}

	public MallData GetMallDataById(int id)
	{
		MallData value = null;
		dicMallData.TryGetValue(id, out value);
		return value;
	}

	public CurrencyData GetCurrencyById(int id)
	{
		CurrencyData value = null;
		dicCurrencyDataAll.TryGetValue(id, out value);
		return value;
	}

	public GItemData GetGItemDataById(int id)
	{
		GItemData value = null;
		if (id <= 10000)
		{
			CurrencyData currencyById = Singleton<GDataManager>.Instance.GetCurrencyById(id);
			if (currencyById != null)
			{
				value = new GItemData();
				value.道具名 = currencyById.货币名;
			}
		}
		else
		{
			dicItemDataAll.TryGetValue(id, out value);
		}
		return value;
	}

	public void LoadShopData()
	{
		if (dicShopData == null)
		{
			dicShopData = ExcelUtil.GetDictionary<int, ShopData>("shop", "shop", "A1", "ID");
		}
		if (listShopItemData == null)
		{
			listShopItemData = ExcelUtil.GetListOject<ShopItemData>("shop", "wares");
		}
	}

	public ShopData GetShopDataById(int id)
	{
		ShopData value = null;
		dicShopData.TryGetValue(id, out value);
		return value;
	}

	public List<ShopItemData> GetListShopItem(int shopId)
	{
		if (listShopItemData == null || listShopItemData.Count == 0)
		{
			return new List<ShopItemData>();
		}
		return listShopItemData.FindAll((ShopItemData ItemData) => ItemData.所属商店 == shopId && !playerData.ContainShopItem(ItemData.商品ID));
	}

	public AccountData GetAccount()
	{
		if (settingHelper.HasSetting(KeyAccount))
		{
			accountData = settingHelper.GetObject<AccountData>(KeyAccount);
			return accountData;
		}
		accountData = null;
		return new AccountData(string.Empty, string.Empty);
	}

	public void SaveAccount(string account, string pwd)
	{
		accountData = new AccountData(account, pwd);
		settingHelper.SetObject(KeyAccount, accountData);
		settingHelper.Save();
	}

	public PlayerData GetPlayerData()
	{
		if (settingHelper == null)
		{
			return null;
		}
		settingHelper.SettingNum = m_archiveIndex;
		bool succ;
		PlayerData result = Singleton<PersistentManager>.Instance.GetObject<PlayerData>(m_archiveIndex, Encoding.UTF8, out succ);
		if (!succ)
		{
			result = Singleton<PersistentManager>.Instance.GetObject<PlayerData>(m_archiveIndex, Encoding.Unicode, out succ);
		}
		if (!succ)
		{
			return null;
		}
		return result;
	}

	public bool SavePlayerData(PlayerData playerData, long serverTime)
	{
		if (playerData == null)
		{
			return false;
		}
		playerData.saveTime = serverTime;
		return Singleton<PersistentManager>.Instance.SetObject(m_archiveIndex, playerData);
	}

	public void DeletePlayerData()
	{
		Singleton<PersistentManager>.Instance.PersistentDelete(m_archiveIndex);
	}

	public void LoadListNameData()
	{
		if (m_anmeDataDic != null)
		{
			return;
		}
		InitNameData();
		if (m_anmeDataDic == null || m_anmeDataDic.Count <= 0)
		{
			return;
		}
		countFirstName = 0;
		countLastNameMale = 0;
		countFemale = 0;
		foreach (int key in m_anmeDataDic.Keys)
		{
			if (!string.IsNullOrWhiteSpace(m_anmeDataDic[key].surnam))
			{
				countFirstName++;
			}
			if (!string.IsNullOrWhiteSpace(m_anmeDataDic[key].male))
			{
				countLastNameMale++;
			}
			if (!string.IsNullOrWhiteSpace(m_anmeDataDic[key].female))
			{
				countFemale++;
			}
		}
	}

	public void LoadListCreateRoleData()
	{
		if (listCreateRoleData == null)
		{
			listCreateRoleData = ExcelUtil.GetListOject<CreateRoleData>("创建角色", "创建角色");
		}
	}

	public (string, string) GetARangeName(bool isMale)
	{
		LoadListNameData();
		if (m_anmeDataDic != null)
		{
			string surnam = m_anmeDataDic[UnityEngine.Random.Range(1, countFirstName)].surnam;
			string item = ((!isMale) ? m_anmeDataDic[UnityEngine.Random.Range(1, countFemale)].female : m_anmeDataDic[UnityEngine.Random.Range(1, countLastNameMale)].male);
			return (surnam, item);
		}
		return (null, null);
	}

	public string GetAttributeText(string attribute)
	{
		attribute = attribute.ToLower();
		LibraryAttributeText value = null;
		dicLibraryAttributeText.TryGetValue(attribute, out value);
		if (value != null)
		{
			return value.cn;
		}
		return attribute;
	}

	public PartnerBattleAttributeType GetPartnerBattleAttributeTypeByText(string attribute)
	{
		LibraryAttributeText value = null;
		attribute = attribute.ToLower();
		if (dicLibraryAttributeText.TryGetValue(attribute, out value))
		{
			return value.GetPartnerBattleAttributeType();
		}
		return PartnerBattleAttributeType.未知;
	}

	public float GetWuQiJiBenShuXingBai(int attribute)
	{
		wuQiJiBenShuXingBai.TryGetValue(attribute, out var value);
		return value?.num ?? 1f;
	}

	public int GetMonsterQuality(int id)
	{
		int result = 1;
		listLibraryMonsterQualityDic.TryGetValue(id, out var value);
		if (value != null)
		{
			int num = value.white + value.green + value.blue + value.purple + value.orange + value.red;
			int num2 = UnityEngine.Random.Range(1, num + 1);
			int num3 = num - value.white;
			if (value.white != 0 && num2 >= num3)
			{
				return 2;
			}
			if (value.green != 0 && num2 < num3 && num2 >= num3 - value.green)
			{
				return 3;
			}
			num3 -= value.green;
			if (value.blue != 0 && num2 < num3 && num2 >= num3 - value.blue)
			{
				return 4;
			}
			num3 -= value.blue;
			if (value.purple != 0 && num2 < num3 && num2 >= num3 - value.purple)
			{
				return 5;
			}
			num3 -= value.purple;
			if (value.orange != 0 && num2 < num3 && num2 >= num3 - value.orange)
			{
				return 6;
			}
			num3 -= value.orange;
			if (value.red != 0 && num2 < num3 && num2 >= num3 - value.red)
			{
				return 7;
			}
		}
		return result;
	}

	public WuxueData GetWuxueData(int id)
	{
		WuxueData value = null;
		dicWuxueData.TryGetValue(id, out value);
		return value;
	}

	public AwardData GetAwardDataById(int id)
	{
		AwardData value = null;
		dicAwardData.TryGetValue(id, out value);
		return value;
	}

	public UIAwardData GetUIAwardDataById(int id)
	{
		UIAwardData value = null;
		dicUIAwardData.TryGetValue(id, out value);
		return value;
	}

	public WuxueLevelData GetWuxueLevelData(int id)
	{
		WuxueLevelData value = null;
		dicWuxueLevelData.TryGetValue(id, out value);
		return value;
	}

	public WuxueItemData GetWuxueItemData(int id)
	{
		WuxueItemData value = null;
		dicWuxueItemData.TryGetValue(id, out value);
		return value;
	}

	public GEquipData GetGEquipData(int id)
	{
		GEquipData value = null;
		dicGEquipData.TryGetValue(id, out value);
		return value;
	}

	public Dictionary<int, GEquipData> GetAllEuip()
	{
		return dicGEquipData;
	}

	public void ShowGetAwards(List<(ItemUseType, int, int)> listAwards)
	{
		if (listAwards == null || listAwards.Count <= 0 || listAwards == null || listAwards.Count <= 0)
		{
			return;
		}
		foreach (var listAward in listAwards)
		{
			ShowGetAward(listAward);
		}
	}

	public void ShowGetAward((ItemUseType, int, int) item)
	{
		if (playerData == null)
		{
			playerData = Singleton<GDataManager>.Instance.playerData;
		}
		if (listPartner == null)
		{
			listPartner = playerData.GetPartnerInBattle();
		}
		int num = 0;
		num = item.Item2;
		switch (item.Item1)
		{
		case ItemUseType.NULL:
			UIManager.Instance.ShowGetItemAddToList(null, "<color=red>未知奖励</color>", num);
			break;
		case ItemUseType.HP:
		{
			PartnerAttribute partnerAttribute3 = null;
			MonsterData monsterData2 = null;
			for (int j = 0; j < listPartner.Count; j++)
			{
				partnerAttribute3 = playerData.GetPartnerAttribute(listPartner[j].id);
				monsterData2 = playerData.GetBattlePartner(partnerAttribute3.id);
				if (num == 0)
				{
					num = monsterData2.GetTotalHP();
				}
				partnerAttribute3.AddHP(num, monsterData2.GetTotalHP());
				UIManager.Instance.ShowGetItemAddToList(null, listPartner[j].name + "<color=red>气血</color>", num);
			}
			break;
		}
		case ItemUseType.MP:
		{
			PartnerAttribute partnerAttribute4 = null;
			MonsterData monsterData3 = null;
			for (int k = 0; k < listPartner.Count; k++)
			{
				partnerAttribute4 = playerData.GetPartnerAttribute(listPartner[k].id);
				monsterData3 = playerData.GetBattlePartner(partnerAttribute4.id);
				if (num == 0)
				{
					num = monsterData3.GetTotalMP();
				}
				partnerAttribute4.AddMP(num, monsterData3.GetTotalMP());
				UIManager.Instance.ShowGetItemAddToList(null, listPartner[k].name + "<color=yellow>内力</color>", num);
			}
			break;
		}
		case ItemUseType.SP:
			playerData.SP += num;
			UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>体力</color>", num);
			break;
		case ItemUseType.Exp:
		{
			MonsterData monsterData = listPartner[0];
			PartnerAttribute partnerAttribute = playerData.GetPartnerAttribute(monsterData.id);
			LevelUPData levelUPData = null;
			PartnerAttribute partnerAttribute2 = null;
			for (int i = 0; i < 1; i++)
			{
				partnerAttribute2 = playerData.GetPartnerAttribute(listPartner[i].id);
				partnerAttribute2.EXP += num;
				UIManager.Instance.ShowGetItemAddToList(null, listPartner[i].name + "<color=yellow>经验值</color>", num);
				levelUPData = Singleton<GDataManager>.Instance.GetLevelUPDataById(partnerAttribute2.level);
				if (monsterData.id == partnerAttribute2.id)
				{
					if (levelUPData.EXP <= partnerAttribute2.EXP)
					{
						partnerAttribute.LevelUp(0);
					}
				}
				else if (levelUPData.EXP2 <= partnerAttribute2.EXP && partnerAttribute2.level < partnerAttribute.level)
				{
					partnerAttribute2.LevelUp(partnerAttribute.level);
				}
			}
			break;
		}
		case ItemUseType.YueLi:
			playerData.YueLi += num;
			UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>阅历</color>", num);
			break;
		case ItemUseType.silver:
			playerData.sliver += num;
			UIManager.Instance.ShowGetItemAddToList("item/silver", $"<color=yellow>银子</color> +{num}文", 0L);
			break;
		case ItemUseType.Sectcoin:
			playerData.sectcoin += num;
			UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>门派贡献</color>", num);
			break;
		case ItemUseType.item:
			playerData.AddItem(item.Item2, item.Item3);
			break;
		case ItemUseType.time:
		case ItemUseType.buff:
		case ItemUseType.skill:
			break;
		}
	}

	public void LoadHeaderTalk(Image image, string imgName, Action<Sprite> callback = null)
	{
		if (string.IsNullOrEmpty(imgName))
		{
			return;
		}
		HttpUtil.Instance.LoadSprite($"{HeadPathTalk}{imgName}.png", delegate(Sprite sprite)
		{
			if (image != null)
			{
				image.sprite = sprite;
			}
			callback?.Invoke(sprite);
		});
	}

	public void LoadAvatarPath(Image image, string imgName, Action<Sprite> callback = null)
	{
		if (!string.IsNullOrEmpty(imgName))
		{
			string url = $"{AvatarPath}{imgName}.png";
			HttpUtil.Instance.LoadSprite(url, delegate(Sprite sprite)
			{
				image.sprite = sprite;
			});
		}
	}

	public void LoadAvatarSiwangPath(Image image, string imgName, Action<Sprite> callback = null)
	{
		if (string.IsNullOrEmpty(imgName))
		{
			return;
		}
		string url = $"{AvatarSiwangPath}{imgName}.png";
		HttpUtil.Instance.LoadSprite(url, delegate(Sprite sprite)
		{
			if (!(sprite == null) && !(image == null))
			{
				image.sprite = sprite;
			}
		});
	}

	public void LoadPrefabsByAb(string prefabsName, Action<GameObject> callback = null)
	{
		if (!string.IsNullOrEmpty(prefabsName))
		{
			string arg = string.Concat(Application.streamingAssetsPath + "/resdata", "/prefabs/");
			string url = $"{arg}{prefabsName}.png";
			HttpUtil.Instance.DownloadPrefabsAb(url, delegate(GameObject obj)
			{
				callback?.Invoke(obj);
			});
		}
	}

	public void LoadResImage(Image image, string imgName, Action<Sprite> callback = null)
	{
		if (string.IsNullOrEmpty(imgName))
		{
			return;
		}
		if (!imgName.Contains("."))
		{
			imgName += ".png";
		}
		if (imgName.StartsWith("Res/", StringComparison.CurrentCultureIgnoreCase))
		{
			imgName = imgName.Replace("Res/", "resdata/");
		}
		HttpUtil.Instance.LoadSprite($"{DataPath}/{imgName}", delegate(Sprite sprite)
		{
			if (sprite != null)
			{
				if (image != null)
				{
					image.sprite = sprite;
				}
				callback?.Invoke(sprite);
			}
			else
			{
				Debug.LogError("物品图片找不到======" + imgName);
			}
		});
	}

	public void LoadHeaderYuan(Image image, string imgName, Action<Sprite> callback = null)
	{
		if (string.IsNullOrEmpty(imgName))
		{
			return;
		}
		string url = $"{HeadPathYuan}{imgName}.png";
		HttpUtil.Instance.LoadSprite(url, delegate(Sprite sprite)
		{
			if (sprite == null)
			{
				Debug.LogError("找不到场景头像:" + imgName + " url:" + url);
			}
			else
			{
				if (image != null)
				{
					image.sprite = sprite;
				}
				callback?.Invoke(sprite);
			}
		});
	}

	public void LoadHeader(Image image, string imgName, Action<Sprite> callback = null)
	{
		if (string.IsNullOrEmpty(imgName))
		{
			return;
		}
		HttpUtil.Instance.LoadSprite($"{HeadPath}{imgName}.png", delegate(Sprite sprite)
		{
			if (sprite == null)
			{
				Debug.LogError("LoadHeader====imgName==" + imgName);
			}
			else
			{
				if (image != null)
				{
					image.sprite = sprite;
				}
				callback?.Invoke(sprite);
			}
		});
	}

	public void LoadIcon(Image image, string imgName, Action<Sprite> callback = null)
	{
		if (image == null || string.IsNullOrEmpty(imgName))
		{
			return;
		}
		HttpUtil.Instance.LoadSprite($"{IconPath}{imgName}.png", delegate(Sprite sprite)
		{
			if (sprite != null)
			{
				if (image != null)
				{
					image.sprite = sprite;
				}
				callback?.Invoke(sprite);
			}
			else
			{
				Debug.LogError("物品图片找不到======" + imgName);
			}
		});
	}

	public void LoadBattleMap(string imgName, bool isDay, Action<Sprite> callback)
	{
		if (!string.IsNullOrEmpty(imgName))
		{
			HttpUtil.Instance.LoadSprite($"{(isDay ? BattleMapPath : BattleMapPathNight)}{imgName}.jpg", delegate(Sprite sprite)
			{
				callback?.Invoke(sprite);
			});
		}
	}

	public MapBufferData GetMapBufferData(string id)
	{
		if (Mod_World.AllModMapBufferDatas.TryGetValue(id, out var value))
		{
			return value;
		}
		m_mapBufferData.TryGetValue(id, out value);
		return value;
	}

	public int GetSkinEquipID(int sex, string avatarName, CreateRoleBodyDataStyle createRoleBodyDataStyle)
	{
		int avatarValue = Singleton<CreateRoleDataManager>.Instance.GetAvatarValue(avatarName, createRoleBodyDataStyle);
		List<SkinEquipData> list = Singleton<GDataManager>.Instance.allSkinEquipConfig.Values.ToList();
		int newSex = ((sex == 1) ? 1 : 0);
		list = list.FindAll((SkinEquipData s) => s.Sex == newSex);
		for (int num = 0; num < list.Count; num++)
		{
			if (list[num].SkinPlace == (int)(createRoleBodyDataStyle + 1) && list[num].SkinStyle == avatarValue)
			{
				return list[num].ID;
			}
		}
		return 0;
	}

	public void ExitGame()
	{
		GameManager.Instance.OnResetGame();
		GameManager.Instance.DelayLoadScene(0.1f, "Empty", delegate
		{
			UIMain uI = UIManager.Instance.GetUI<UIMain>();
			if (uI != null)
			{
				uI.ShowMainUI(active: false);
				uI.SetActiveTouchObjs(active: false);
			}
			GameManager.Instance.currentMapId = -1;
			playerData = null;
			if (UIManager.Instance != null)
			{
				UIManager.Instance.ShowUI<UILogin>();
			}
			UIManager.Instance.CloseUI("UISystemMenu");
			UIManager.Instance.CloseUI("UIWorldTime");
			WorldTime.ResetTime();
			MonoSingleton<ResManager>.Instance.OnReSetGame();
			SoundManager.Instance.StopAllSound();
		});
	}
}
