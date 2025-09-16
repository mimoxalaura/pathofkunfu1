using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using GProject;
using GProject.Data;
using IEvent;
using Manager;
using Newtonsoft.Json;
using UI.UIRoleAttribute;
using UI.UIRoleAttribute.Data;
using UnityEngine;

public class NPCData : IMotionable, IJiaoQingable, IWuXue_Zz, IPregnable
{
	private int _skinEquipID;

	private int _renQing;

	private int _health = 100;

	private int _obey = 50;

	public Dictionary<string, long> m_AddJQTimeDic = new Dictionary<string, long>();

	public Dictionary<int, Dictionary<int, bool>> m_sanCaiBookPosLockState;

	public Dictionary<int, Dictionary<int, int>> m_sanCaiBookData;

	public string dialogName;

	public string animationName;

	public string randomItemName = "理气丸";

	private Point _point;

	[JsonIgnore]
	public bool IsMotionPaused;

	[JsonIgnore]
	public bool isEvolutMotion;

	[JsonIgnore]
	public int runFrame;

	public int tileMoveFrames = 17;

	public int specifiedMoveFrames;

	private int reTryCheckFollowTargetTImes;

	private int reTryCheckFollowTargetTImeslimit = 8;

	private int reTryCheckFollowTargetMaxTImes = 8;

	[JsonIgnore]
	public RoleAttributeType lastRandomAttribute;

	public string _guid { get; set; }

	[JsonIgnore]
	public string guid
	{
		get
		{
			if (_guid == null)
			{
				_guid = Guid.NewGuid().ToString("N");
			}
			return _guid;
		}
		set
		{
		}
	}

	public int id { get; set; }

	public string tagIcon { get; set; }

	public bool isScouting { get; set; }

	public int battleId { get; set; }

	public int beRansomWeights { get; set; }

	public int touchId { get; set; }

	public int fatherId { get; set; }

	public int motherId { get; set; }

	public int partnerId { get; set; }

	public int battleTeamType { get; set; }

	public string name { get; set; }

	public string nameX { get; set; }

	public int nameXIndex { get; set; }

	public string nameM { get; set; }

	public string avatarName { get; set; }

	public int attribute { get; set; }

	public PlayerTeamType inTeam { get; set; }

	public int onceInTeam { get; set; }

	public Dictionary<int, List<string>> sectSkill { get; set; } = new Dictionary<int, List<string>>();

	public Dictionary<int, List<string>> gangSkill { get; set; } = new Dictionary<int, List<string>>();

	public Dictionary<int, List<string>> lakesSkill { get; set; } = new Dictionary<int, List<string>>();

	public Dictionary<int, List<string>> familySkill { get; set; } = new Dictionary<int, List<string>>();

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

	public int energy { get; set; }

	public int renQing
	{
		get
		{
			return _renQing;
		}
		set
		{
			value = Mathf.Clamp(value, -100, 100);
			int arg = value - _renQing;
			_renQing = value;
			EventSystem.Fire(EventName.NPCRenQingUpdate, this, arg);
		}
	}

	public int health
	{
		get
		{
			return _health;
		}
		set
		{
			value = Mathf.Clamp(value, 0, 100);
			int arg = value - _health;
			_health = value;
			EventSystem.Fire(EventName.NPCHealthUpdate, this, arg);
		}
	}

	public int obey
	{
		get
		{
			return _obey;
		}
		set
		{
			value = Mathf.Clamp(value, 0, 100);
			int arg = value - _obey;
			_obey = value;
			EventSystem.Fire(EventName.NPCObeyUpdate, this, arg);
		}
	}

	public int will { get; set; }

	public int satiety { get; set; }

	public int attributeNum { get; set; }

	public int attributeWl { get; set; }

	public int attributeWl_Start { get; set; }

	public int attributeSf { get; set; }

	public int attributeSf_Start { get; set; }

	public int attributeJg { get; set; }

	public int attributeJg_Start { get; set; }

	public int attributeNx { get; set; }

	public int attributeNx_Start { get; set; }

	public int attributeWx { get; set; }

	public int attributeWx_Start { get; set; }

	public int attributeWl_Other { get; set; }

	public int attributeWl_AllTime { get; set; }

	public int attributeSf_Other { get; set; }

	public int attributeSf_AllTime { get; set; }

	public int attributeJg_Other { get; set; }

	public int attributeJg_AllTime { get; set; }

	public int attributeNx_Other { get; set; }

	public int attributeNx_AllTime { get; set; }

	public int attributeWx_Other { get; set; }

	public int attributeWx_AllTime { get; set; }

	public int surplusAttributeNum { get; set; }

	public int yaoPinC { get; set; }

	public int yaoPinV { get; set; }

	public RoleAttributeData roleAttribute { get; set; } = new RoleAttributeData();

	public Dictionary<int, Dictionary<int, string>> m_myWxSkillList { get; set; } = new Dictionary<int, Dictionary<int, string>>();

	public Dictionary<int, List<string>> m_allSkillList { get; set; } = new Dictionary<int, List<string>>();

	public Dictionary<int, string> m_myNxSkillList { get; set; } = new Dictionary<int, string>();

	public Dictionary<int, string> m_myQgSkillList { get; set; } = new Dictionary<int, string>();

	public List<string> m_allOnSkillList { get; set; } = new List<string>();

	public List<string> m_allOpenSkillList { get; set; } = new List<string>();

	[JsonIgnore]
	public string m_tongyongR
	{
		get
		{
			WeaponTypeSmall weaponTypeSmall = GetWeaponTypeSmall();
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
			WeaponTypeSmall weaponTypeSmall = GetWeaponTypeSmall();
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

	public List<string> m_tongYongZhaoShi { get; set; }

	public List<int> m_allXinJue { get; set; }

	public Dictionary<int, int> m_myXinJue { get; set; }

	public Dictionary<int, Dictionary<int, int>> m_equipXJOfWuxue { get; set; }

	public Dictionary<int, Dictionary<int, string>> m_equipedTongshiByWeapon { get; set; }

	public List<string> m_sanxueLearned { get; set; }

	public List<string> m_sanxueEquip { get; set; }

	public Dictionary<int, List<string>> m_zhongjiLearned { get; set; }

	public Dictionary<int, string> m_zhongjiEquip { get; set; } = new Dictionary<int, string>();

	public Dictionary<int, Dictionary<int, string>> m_allQingji { get; set; }

	public Dictionary<int, string> m_myQingji { get; set; } = new Dictionary<int, string>();

	public List<string> m_aptitudeNameData { get; set; }

	public List<float> m_aptitudeData { get; set; }

	public List<string> m_chengWeiNowData { get; set; }

	public List<string> m_colorNowData { get; set; }

	public Dictionary<int, int> wqzy { get; set; } = new Dictionary<int, int>();

	public Dictionary<int, int> wqzyOther { get; set; }

	public List<int> acupointDataList { get; set; } = new List<int>();

	public Dictionary<int, int> acupointDataShunList { get; set; }

	public Dictionary<int, bool> m_auxiliaryState { get; set; }

	public List<int> acupointJlDataList { get; set; }

	public int WxNum { get; set; }

	public int MiJuanWuXingZhi { get; set; }

	public List<int> m_allMinJuan { get; set; }

	public int MiJuanCaoWei { get; set; }

	public Dictionary<int, int> MiJuanDic { get; set; }

	public int boss { get; set; }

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

	public Dictionary<int, int> m_gjOutNeiList { get; set; }

	public Dictionary<int, int> m_fyOutNeiList { get; set; }

	public List<MyEuipData> listMyEuipData { get; set; }

	public Dictionary<int, MyEuipData> listEquip { get; set; } = new Dictionary<int, MyEuipData>();

	public Dictionary<int, int> listDiaoEquip { get; set; }

	public int houseId { get; set; }

	public int spouse { get; set; }

	public int master { get; set; }

	public int apprentice { get; set; }

	public int born { get; set; }

	public List<int> like { get; set; }

	public List<int> hate { get; set; }

	public int friends { get; set; }

	public int lichang { get; set; } = 50;

	public int prestige { get; set; }

	public int good { get; set; }

	public int evil { get; set; }

	public int characteristic { get; set; }

	public List<int> characteristicNew { get; set; } = new List<int>();

	public int dotMax { get; set; }

	public int dotMin { get; set; }

	public int sect { get; set; }

	public int sectLv { get; set; }

	public int gang { get; set; }

	public int gangLv { get; set; }

	public int chaseGang { get; set; }

	public int gangCoin { get; set; }

	public int gangTaskId { get; set; }

	public int gangCaptivity { get; set; }

	public int gangCaptureIndex { get; set; }

	public int item { get; set; }

	public int money { get; set; }

	public int live { get; set; }

	public int imprison { get; set; }

	public int alive { get; set; } = 1;

	public int kidnapState { get; set; }

	public long destroyTime { get; set; }

	public int state { get; set; }

	public int xiuWei { get; set; }

	public Dictionary<int, int> itemList { get; set; } = new Dictionary<int, int>();

	public List<MyItemData> miJiitemList { get; set; }

	public int inTeamMapId { get; set; }

	public Point inTeamPoint { get; set; }

	public long lastPartnerWageTime { get; set; }

	public long lastJoinWagePartnerTime { get; set; }

	public int goldCoin { get; set; }

	public int love { get; set; }

	public Dictionary<int, int> npcLove { get; set; }

	public int friendsNum { get; set; }

	public int strange { get; set; }

	public int relationship { get; set; }

	public int level { get; set; }

	public string imageName { get; set; }

	public int battleAI { get; set; }

	public JiaoQingData m_jiaoQing { get; set; }

	public int tsNpc { get; set; }

	public int tsNpcNum { get; set; }

	public string battleHeader { get; set; }

	public string skinAnimal { get; set; }

	public string battleName { get; set; }

	public int atkDesire { get; set; }

	public int moveTime { get; set; }

	public int shanbiDesire { get; set; }

	public int gedangDesire { get; set; }

	public int tanfanDesire { get; set; }

	public List<LifeDate> lifes { get; set; } = new List<LifeDate>();

	public int dialogID { get; set; }

	public int dialogTsID { get; set; }

	public int dialogActionID { get; set; }

	public int dialogActionNcpID { get; set; }

	public Dictionary<string, long> mapBufferList { get; set; }

	public List<int> bufferList { get; set; } = new List<int>();

	public List<int> kithKin { get; set; } = new List<int>();

	public Dictionary<string, List<int>> JiaoQing { get; set; } = new Dictionary<string, List<int>>();

	public object recordItem { get; set; }

	public int followRole { get; set; }

	public int birthplace { get; set; }

	public int hometownId { get; set; }

	public Point hometownPoint { get; set; }

	public Point point
	{
		get
		{
			return _point;
		}
		set
		{
			if (value.X < 0 || value.Y < 0)
			{
				Debug.LogError("NPC位置设置异常" + value.ToString());
			}
			_point = value;
		}
	}

	[JsonIgnore]
	public NpcAction currAction
	{
		get
		{
			return currActionHandle.action;
		}
		set
		{
			currActionHandle.action = value;
		}
	}

	public NpcActionHandle currActionHandle { get; set; } = new NpcActionHandle();

	public Point destination { get; set; }

	public int destMapId { get; set; }

	public int nextMapId { get; set; }

	public int followTargetId { get; set; }

	[JsonIgnore]
	public IMotionable followTarget
	{
		get
		{
			if (followTargetId != 0)
			{
				if (followTargetId != 1)
				{
					return FunTool.GetNpcData(followTargetId);
				}
				return Singleton<GDataManager>.Instance.playerData;
			}
			return null;
		}
	}

	public List<Point> Path { get; set; }

	public int seatId { get; set; }

	[JsonIgnore]
	public NpcEntity entity { get; set; }

	[JsonIgnore]
	public NpcFollowType followType { get; set; }

	[JsonIgnore]
	public string firstName
	{
		get
		{
			return nameX;
		}
		set
		{
			nameX = value;
		}
	}

	[JsonIgnore]
	public int gymsOwnerId => GamePlaySingleton<GymsManager>.Instance.GetGymsDataByNpcData(this)?.ownerId ?? 0;

	[JsonIgnore]
	public int gymsDefierId => (GamePlaySingleton<GymsManager>.Instance.GetGymsDataByNpcData(this)?.GetStaffData(GymsStaffType.Defier))?.id ?? 0;

	[JsonIgnore]
	public int gymsStaffType => (int)(GamePlaySingleton<GymsManager>.Instance.GetGymsStaffDataByNpcData(this)?.staffType ?? ((GymsStaffType)0));

	[JsonIgnore]
	public bool isGymsGuarder => gymsStaffType == 5;

	[JsonIgnore]
	public int isSuiJi
	{
		get
		{
			if (!IsSuiJi())
			{
				return 0;
			}
			return 1;
		}
	}

	[JsonIgnore]
	public int isJuQing
	{
		get
		{
			if (!IsJuQing())
			{
				return 0;
			}
			return 1;
		}
	}

	[JsonIgnore]
	public int isServant
	{
		get
		{
			if (!IsServant())
			{
				return 0;
			}
			return 1;
		}
	}

	[JsonIgnore]
	public int isPartner
	{
		get
		{
			if (!IsPartner())
			{
				return 0;
			}
			return 1;
		}
	}

	[JsonIgnore]
	public bool isAdult => AgeState >= NpcAgeState.Adult;

	[JsonIgnore]
	public List<IStealble> allStealble => GetAllStealble();

	[JsonIgnore]
	public List<int> allSkillList
	{
		get
		{
			if (m_allSkillList != null)
			{
				return m_allSkillList.Keys.ToList();
			}
			return new List<int>();
		}
	}

	[JsonIgnore]
	public int isHideAttribute
	{
		get
		{
			if (!IsHideAttribute())
			{
				return 0;
			}
			return 1;
		}
	}

	[JsonIgnore]
	public int attributeDis => attribute - Singleton<GDataManager>.Instance.playerData.attribute;

	[JsonIgnore]
	public int PlayerArrestNum => Singleton<GDataManager>.Instance.playerData.ArrestNum;

	[JsonIgnore]
	public int jiaoQingId
	{
		get
		{
			if (id != 0)
			{
				return id;
			}
			return touchId;
		}
	}

	public int idFromTouch { get; set; }

	[JsonIgnore]
	public bool IsSjNpcFromTouch => idFromTouch != 0;

	public bool IsGoOutGangBattle { get; set; }

	public int workOnShopId { get; set; }

	[JsonIgnore]
	public bool IsWorkOnShop => workOnShopId != 0;

	public long birthDay { get; set; }

	public int birthMonth { get; set; } = 5;

	public int lifeSpan { get; set; }

	public NpcDeathType deathType { get; set; }

	[JsonIgnore]
	public int death => (int)deathType;

	public int generation { get; set; } = 1;

	[JsonIgnore]
	public NpcAgeState AgeState
	{
		get
		{
			if (age < NpcSpawnConfig.GetBabyEndAge())
			{
				return NpcAgeState.Baby;
			}
			if (age < NpcSpawnConfig.GetRealAdultAge())
			{
				return NpcAgeState.Child;
			}
			return NpcAgeState.Adult;
		}
	}

	public bool isModNpc { get; set; }

	public bool isTriggerMTask { get; set; }

	public int sex { get; set; }

	public int age { get; set; }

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

	[JsonIgnore]
	public string oldName { get; set; }

	public string GetName()
	{
		if (!string.IsNullOrEmpty(name))
		{
			return name;
		}
		if (string.IsNullOrEmpty(nameX) && string.IsNullOrEmpty(nameM))
		{
			return string.Empty;
		}
		name = GetOriginName();
		return name;
	}

	public string GetOriginName()
	{
		if (IsJuQing())
		{
			TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(touchId);
			if (touchDataById != null)
			{
				return touchDataById.name;
			}
		}
		if (string.IsNullOrEmpty(nameX) && string.IsNullOrEmpty(nameM) && !string.IsNullOrEmpty(name))
		{
			return name;
		}
		return $"{nameX}{nameM}";
	}

	public void SetObey(int baseValue)
	{
		obey += Mathf.CeilToInt((float)(baseValue * (100 - will)) / 100f);
	}

	public void LearnWugong(MyItemData myIData)
	{
		if (myIData == null)
		{
			return;
		}
		if (m_allSkillList == null)
		{
			m_allSkillList = new Dictionary<int, List<string>>();
		}
		if (!m_allSkillList.ContainsKey(myIData.skillId))
		{
			m_allSkillList[myIData.skillId] = new List<string>();
		}
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		foreach (string skillId in myIData.skillIdList)
		{
			if (m_allSkillList[myIData.skillId].Contains(skillId))
			{
				continue;
			}
			m_allSkillList[myIData.skillId].Add(skillId);
			if (!dicBattleSkillData.ContainsKey(skillId))
			{
				continue;
			}
			BattleSkillData battleSkillData = dicBattleSkillData[skillId];
			if (battleSkillData.attribute > attribute)
			{
				continue;
			}
			m_allOpenSkillList.Add(skillId);
			if (battleSkillData.ActiveType == BattleSkillActiveType.被动)
			{
				m_allOnSkillList.Add(skillId);
			}
			else
			{
				if (battleSkillData.ActiveType != BattleSkillActiveType.主动)
				{
					continue;
				}
				switch (int.Parse(dicBattleWuxueToSkillData[myIData.skillId].weapon))
				{
				case 7:
					m_myNxSkillList = new Dictionary<int, string>();
					m_myNxSkillList[myIData.skillId] = skillId;
					continue;
				case 8:
					m_myQgSkillList = new Dictionary<int, string>();
					m_myQgSkillList[myIData.skillId] = skillId;
					continue;
				}
				if (m_myWxSkillList == null)
				{
					m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
				}
				if (!m_myWxSkillList.ContainsKey(myIData.skillId))
				{
					m_myWxSkillList[myIData.skillId] = new Dictionary<int, string>();
				}
				if (!dicBattleWuxueToSkillData.ContainsKey(myIData.skillId))
				{
					continue;
				}
				List<string> zhudongId = myIData.zhudongId;
				for (int i = 0; i < zhudongId.Count; i++)
				{
					if (myIData.skillIdList.Contains(zhudongId[i]))
					{
						string text = zhudongId[i];
						if (!m_allSkillList[myIData.skillId].Contains(text))
						{
							m_allSkillList[myIData.skillId].Add(text);
						}
						if (m_allOnSkillList == null)
						{
							m_allOnSkillList = new List<string>();
						}
						if (!m_allOnSkillList.Contains(text))
						{
							m_allOnSkillList.Add(text);
						}
						m_myWxSkillList[myIData.skillId][i + 1] = zhudongId[i];
					}
				}
			}
		}
	}

	public void JQNPCLearnWugong(string skillId, List<string> zhaoshi)
	{
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		if (skillId.IsNullOrZero() || !int.TryParse(skillId, out var result) || !int.TryParse(skillId, out result))
		{
			return;
		}
		if (dicBattleWuxueToSkillData.ContainsKey(result))
		{
			if (m_myWxSkillList == null)
			{
				m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
			}
			if (!m_myWxSkillList.ContainsKey(result))
			{
				m_myWxSkillList[result] = new Dictionary<int, string>();
			}
			if (m_allSkillList == null)
			{
				m_allSkillList = new Dictionary<int, List<string>>();
			}
			if (!m_allSkillList.ContainsKey(result))
			{
				m_allSkillList[result] = new List<string>();
			}
			if (m_allOpenSkillList == null)
			{
				m_allOpenSkillList = new List<string>();
			}
		}
		if (zhaoshi == null)
		{
			return;
		}
		int num = 1;
		foreach (string item in zhaoshi)
		{
			if (!dicBattleSkillData.ContainsKey(item))
			{
				continue;
			}
			if (m_allSkillList.ContainsKey(result) && !m_allSkillList[result].Contains(item))
			{
				m_allSkillList[result].Add(item);
			}
			else if (!m_allSkillList.ContainsKey(result))
			{
				DeBugHelper.LogError($"为什么找不到这个武学=={result}");
			}
			if (m_allOnSkillList == null)
			{
				m_allOnSkillList = new List<string>();
			}
			if (!m_allOnSkillList.Contains(item))
			{
				m_allOnSkillList.Add(item);
			}
			if (!m_allOpenSkillList.Contains(item))
			{
				m_allOpenSkillList.Add(item);
			}
			if (dicBattleSkillData[item].ActiveType == BattleSkillActiveType.主动)
			{
				if (m_myWxSkillList.ContainsKey(result))
				{
					m_myWxSkillList[result][num] = item;
					num++;
				}
				else
				{
					DeBugHelper.LogError($"为什么找不到这个武学=={result}");
				}
			}
		}
	}

	public bool IsGetWeapon()
	{
		if (listEquip != null)
		{
			foreach (MyEuipData value in listEquip.Values)
			{
				if (value != null)
				{
					GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(value.quipId);
					if (gEquipData != null && gEquipData.GetEquipType() == GProject.EquipType.武器)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public WeaponTypeSmall GetWeaponTypeSmall()
	{
		GEquipData gEquipData = null;
		if (listEquip != null)
		{
			foreach (MyEuipData value in listEquip.Values)
			{
				if (value != null)
				{
					GEquipData gEquipData2 = Singleton<GDataManager>.Instance.GetGEquipData(value.quipId);
					if (gEquipData2 != null && gEquipData2.GetEquipType() == GProject.EquipType.武器)
					{
						gEquipData = gEquipData2;
						break;
					}
				}
			}
		}
		if (gEquipData != null)
		{
			int key = gEquipData.id;
			if (Singleton<GDataManager>.Instance.dicGEquipData != null && Singleton<GDataManager>.Instance.dicGEquipData.ContainsKey(key))
			{
				return (WeaponTypeSmall)Singleton<GDataManager>.Instance.dicGEquipData[key].子类;
			}
		}
		return WeaponTypeSmall.拳掌;
	}

	public void AutoEquipTongshi(string zsName)
	{
		if (string.IsNullOrEmpty(zsName))
		{
			return;
		}
		if (m_equipedTongshiByWeapon == null)
		{
			m_equipedTongshiByWeapon = new Dictionary<int, Dictionary<int, string>>();
		}
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		foreach (KeyValuePair<int, BattleWuxueToSkillData> item in dicBattleWuxueToSkillData)
		{
			if (string.IsNullOrEmpty(item.Value.Skill))
			{
				continue;
			}
			bool flag = false;
			string[] array = item.Value.Skill.Split(";");
			foreach (string text in array)
			{
				if (text == zsName)
				{
					int key = item.Value.weapon.ToInt();
					if (!m_equipedTongshiByWeapon.ContainsKey(key))
					{
						m_equipedTongshiByWeapon[key] = new Dictionary<int, string>();
					}
					if (dicBattleSkillData.ContainsKey(text))
					{
						int equipPos = dicBattleSkillData[text].EquipPos;
						m_equipedTongshiByWeapon[key][equipPos] = text;
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				break;
			}
		}
	}

	public void LearnTongshi(GItemData iData)
	{
		if (iData == null || iData.使用效果.IsNullOrZero())
		{
			return;
		}
		List<int> list = iData.使用效果.ToIntList(';');
		if (m_tongYongZhaoShi == null)
		{
			m_tongYongZhaoShi = new List<string>();
		}
		if (list != null && list.Count == 2 && list[0] == 4)
		{
			string zsName = list[1].ToString();
			if (!m_tongYongZhaoShi.Contains(zsName))
			{
				m_tongYongZhaoShi.Add(zsName);
				AutoEquipTongshi(zsName);
			}
		}
	}

	public void AutoLearnSanxue()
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
			string key = "";
			for (int i = 0; i < array.Length; i++)
			{
				if (!m_sanxueLearned.Contains(array[i]))
				{
					m_sanxueLearned.Add(array[i]);
				}
				if (i == 0)
				{
					key = array[i];
				}
			}
			bool flag = false;
			foreach (string item in m_sanxueEquip)
			{
				if (dicBattleSkillData[item].SanxueName == dicBattleSkillData[key].SanxueName)
				{
					flag = true;
					break;
				}
			}
			if (!flag && !m_sanxueEquip.Contains(key))
			{
				m_sanxueEquip.Add(key);
			}
		}
	}

	public void LearnSanxueZhaoshi(string zhaoshi, bool autoEquip = false)
	{
		if (m_sanxueLearned == null)
		{
			m_sanxueLearned = new List<string>();
		}
		if (m_sanxueEquip == null)
		{
			m_sanxueEquip = new List<string>();
		}
		if (Singleton<GDataManager>.Instance.dicBattleSkillData.ContainsKey(zhaoshi))
		{
			if (!m_sanxueLearned.Contains(zhaoshi))
			{
				m_sanxueLearned.Add(zhaoshi);
			}
			if (autoEquip && !m_sanxueEquip.Contains(zhaoshi))
			{
				m_sanxueEquip.Add(zhaoshi);
			}
		}
	}

	public void LearnZhongji(GItemData iData)
	{
		if (iData == null || iData.使用效果.IsNullOrZero())
		{
			return;
		}
		List<string> list = iData.使用效果.ToStringList(';');
		if (list == null || list.Count != 2 || list[0].ToInt() != 7)
		{
			return;
		}
		if (m_zhongjiLearned == null)
		{
			m_zhongjiLearned = new Dictionary<int, List<string>>();
		}
		string text = list[1];
		foreach (KeyValuePair<int, List<string>> item in m_zhongjiLearned)
		{
			if (item.Value.Contains(text))
			{
				return;
			}
		}
		foreach (BattleZhongjiSkillData value in Singleton<GDataManager>.Instance.dicBattleZhongjiData.Values)
		{
			string[] allZhaoshi = value.GetAllZhaoshi();
			if (allZhaoshi == null)
			{
				continue;
			}
			for (int i = 0; i < allZhaoshi.Length; i++)
			{
				if (allZhaoshi[i] == text)
				{
					int type = value.type;
					if (!m_zhongjiLearned.ContainsKey(type))
					{
						m_zhongjiLearned[type] = new List<string>();
					}
					m_zhongjiLearned[type].Add(text);
					string 自动学习招式 = iData.自动学习招式;
					m_zhongjiLearned[type].Add(自动学习招式);
					if (m_zhongjiEquip == null)
					{
						m_zhongjiEquip = new Dictionary<int, string>();
					}
					if (!m_zhongjiEquip.ContainsKey(type))
					{
						m_zhongjiEquip[type] = text;
					}
				}
			}
		}
	}

	public void LearnZhongjiZhaoshi(string zhaoshi)
	{
		if (m_zhongjiLearned == null)
		{
			m_zhongjiLearned = new Dictionary<int, List<string>>();
		}
		foreach (KeyValuePair<int, List<string>> item in m_zhongjiLearned)
		{
			if (item.Value.Contains(zhaoshi))
			{
				return;
			}
		}
		foreach (BattleZhongjiSkillData value in Singleton<GDataManager>.Instance.dicBattleZhongjiData.Values)
		{
			string[] allZhaoshi = value.GetAllZhaoshi();
			if (allZhaoshi == null)
			{
				continue;
			}
			for (int i = 0; i < allZhaoshi.Length; i++)
			{
				if (allZhaoshi[i] == zhaoshi)
				{
					int type = value.type;
					if (!m_zhongjiLearned.ContainsKey(type))
					{
						m_zhongjiLearned[type] = new List<string>();
					}
					m_zhongjiLearned[type].Add(zhaoshi);
					if (m_zhongjiEquip == null)
					{
						m_zhongjiEquip = new Dictionary<int, string>();
					}
					if (!m_zhongjiEquip.ContainsKey(type))
					{
						m_zhongjiEquip[type] = zhaoshi;
					}
				}
			}
		}
	}

	public void LearnAllZhongjiByWeapon(int wpTypeSmall)
	{
		foreach (BattleZhongjiSkillData value in Singleton<GDataManager>.Instance.dicBattleZhongjiData.Values)
		{
			if (value.type == wpTypeSmall)
			{
				string[] allZhaoshi = value.GetAllZhaoshi();
				foreach (string zhaoshi in allZhaoshi)
				{
					LearnZhongjiZhaoshi(zhaoshi);
				}
			}
		}
	}

	public string GetActiveZhongji()
	{
		string result = "";
		if (m_zhongjiEquip == null || m_zhongjiEquip.Count == 0)
		{
			return result;
		}
		WeaponTypeSmall weaponTypeSmall = GetWeaponTypeSmall();
		if (weaponTypeSmall != WeaponTypeSmall.None && weaponTypeSmall != WeaponTypeSmall.Max && m_zhongjiEquip.ContainsKey((int)weaponTypeSmall))
		{
			result = m_zhongjiEquip[(int)weaponTypeSmall];
		}
		return result;
	}

	public void LearnQingji(GItemData iData)
	{
		if (iData == null || iData.使用效果.IsNullOrZero())
		{
			return;
		}
		List<string> list = iData.使用效果.ToStringList(';');
		if (list == null || list.Count != 2 || list[0].ToInt() != 6)
		{
			return;
		}
		string text = list[1];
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
			string[] allZhaoshi = value.GetAllZhaoshi();
			if (allZhaoshi == null)
			{
				continue;
			}
			for (int i = 0; i < allZhaoshi.Length; i++)
			{
				if (!(allZhaoshi[i] == text))
				{
					continue;
				}
				if (!m_allQingji.ContainsKey(value.type))
				{
					m_allQingji[value.type] = new Dictionary<int, string>();
				}
				m_allQingji[value.type][i] = text;
				foreach (KeyValuePair<int, string> item in m_allQingji[value.type])
				{
					if (item.Value != "0")
					{
						m_myQingji[value.type] = item.Value;
						continue;
					}
					break;
				}
			}
		}
	}

	public void LearnQingjiZhaoshi(string zhaoshi)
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
			string[] allZhaoshi = value.GetAllZhaoshi();
			if (allZhaoshi == null)
			{
				continue;
			}
			for (int i = 0; i < allZhaoshi.Length; i++)
			{
				if (!(allZhaoshi[i] == zhaoshi))
				{
					continue;
				}
				if (!m_allQingji.ContainsKey(value.type))
				{
					m_allQingji[value.type] = new Dictionary<int, string>();
				}
				m_allQingji[value.type][i] = zhaoshi;
				foreach (KeyValuePair<int, string> item in m_allQingji[value.type])
				{
					if (item.Value != "0")
					{
						m_myQingji[value.type] = item.Value;
						continue;
					}
					break;
				}
			}
		}
	}

	public string GetActiveQingji()
	{
		string result = "";
		WeaponTypeSmall weaponTypeSmall = GetWeaponTypeSmall();
		if (weaponTypeSmall != WeaponTypeSmall.None && weaponTypeSmall != WeaponTypeSmall.Max && m_myQingji != null && m_myQingji.ContainsKey((int)weaponTypeSmall))
		{
			result = m_myQingji[(int)weaponTypeSmall];
		}
		return result;
	}

	public void LearnAllQingjiByWeapon(int wpTypeSmall)
	{
		foreach (BattleQingjiSkillData value in Singleton<GDataManager>.Instance.dicBattleQingjiData.Values)
		{
			if (value.type == wpTypeSmall)
			{
				string[] allZhaoshi = value.GetAllZhaoshi();
				foreach (string zhaoshi in allZhaoshi)
				{
					LearnQingjiZhaoshi(zhaoshi);
				}
			}
		}
	}

	public List<IStealble> GetAllStealble()
	{
		List<IStealble> list = new List<IStealble>();
		listMyEuipData = listMyEuipData ?? new List<MyEuipData>();
		foreach (MyEuipData listMyEuipDatum in listMyEuipData)
		{
			if (listMyEuipDatum.GetBuyPrice() > 0)
			{
				list.Add(listMyEuipDatum);
			}
		}
		miJiitemList = miJiitemList ?? new List<MyItemData>();
		foreach (MyItemData miJiitem in miJiitemList)
		{
			if (miJiitem.GetBuyPrice() > 0)
			{
				list.Add(miJiitem);
			}
		}
		itemList = itemList ?? new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in itemList)
		{
			MyItemData myItemData = new MyItemData();
			myItemData.itemId = item.Key;
			myItemData.count = item.Value;
			if (myItemData.GetBuyPrice() > 0)
			{
				list.Add(myItemData);
			}
		}
		return list;
	}

	public bool UpEquip(MyEuipData data)
	{
		if (data == null)
		{
			return false;
		}
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(data.quipId);
		if (listEquip == null)
		{
			listEquip = new Dictionary<int, MyEuipData>();
		}
		listEquip[(int)gEquipData.GetEquipType()] = data;
		return true;
	}

	public void AddMiji(MyItemData data)
	{
		if (data != null)
		{
			if (miJiitemList == null)
			{
				miJiitemList = new List<MyItemData>();
			}
			miJiitemList.Add(data);
		}
	}

	public MyItemData GetMijiItem(int itemId)
	{
		if (miJiitemList == null)
		{
			return null;
		}
		foreach (MyItemData miJiitem in miJiitemList)
		{
			if (miJiitem.itemId == itemId)
			{
				return miJiitem;
			}
		}
		return null;
	}

	public void IncItem(int itemId, int count)
	{
		if (Singleton<GDataManager>.Instance.GetGItemDataById(itemId) == null)
		{
			IncEuip(itemId, count);
		}
		else
		{
			AddItem(itemId, count);
		}
	}

	public void IncEuip(int id, int attribute)
	{
		if (Singleton<GDataManager>.Instance.dicGEquipData.TryGetValue(id, out var value))
		{
			AddEuip(value, attribute);
		}
	}

	public void AddItem(int itemId, int count, MyItemData myItem = null)
	{
		if (myItem != null && myItem.addEuip != null && listMyEuipData != null)
		{
			listMyEuipData.Add(myItem.addEuip);
			return;
		}
		if (itemList == null)
		{
			itemList = new Dictionary<int, int>();
		}
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(itemId);
		if (gItemDataById != null && gItemDataById.开放世界开放 != 0)
		{
			if (gItemDataById.类别 == "秘籍")
			{
				MyItemData myItemData = new MyItemData();
				myItemData.itemId = itemId;
				myItemData.count = 1;
				myItemData.AddSkillList();
				AddMiji(myItemData);
			}
			else if (itemList.ContainsKey(itemId))
			{
				itemList[itemId] += count;
			}
			else
			{
				itemList[itemId] = count;
			}
		}
	}

	public void AddEuip(GEquipData eqData, int attribute)
	{
		MyEuipData myEuipData = new MyEuipData();
		myEuipData.quipId = eqData.id;
		MyEuipData euipDAttributeBaseData = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(myEuipData, attribute);
		myEuipData.quality = euipDAttributeBaseData.quality;
		myEuipData.guid = MyEuipData.GetNewGuid();
		myEuipData.addAtributeZhu = euipDAttributeBaseData.addAtributeZhu;
		myEuipData.addAtributeFu = euipDAttributeBaseData.addAtributeFu;
		myEuipData.addAtributeFuShow = euipDAttributeBaseData.addAtributeFuShow;
		myEuipData.zhuShuXingType = euipDAttributeBaseData.zhuShuXingType;
		listMyEuipData = listMyEuipData ?? new List<MyEuipData>();
		listMyEuipData.Add(myEuipData);
	}

	public void AddItem(IStealble stealble, int count = 1)
	{
		if (stealble == null)
		{
			return;
		}
		IStealableData confData = stealble.GetConfData();
		if (confData == null || confData.开放世界开放 == 0)
		{
			return;
		}
		if (stealble.GetConfType() == ItemStyle.Item_Zb)
		{
			MyEuipData myEuipData = stealble as MyEuipData;
			listMyEuipData = listMyEuipData ?? new List<MyEuipData>();
			listMyEuipData.Add(myEuipData);
			return;
		}
		int confId = stealble.GetConfId();
		if (stealble.GetConfType() == ItemStyle.Item_Mj)
		{
			MyItemData data = stealble as MyItemData;
			AddMiji(data);
		}
		else if (itemList.ContainsKey(confId))
		{
			itemList[confId] += count;
		}
		else
		{
			itemList[confId] = count;
		}
	}

	public void DecItem(int itemId, int count)
	{
		RemoveItem(itemId, count);
	}

	public void RemoveItem(int itemId, int count, IStealble stealble = null)
	{
		if (stealble != null)
		{
			if (stealble.GetConfType() == ItemStyle.Item_Zb)
			{
				MyEuipData myEuipData = stealble as MyEuipData;
				listMyEuipData?.Remove(myEuipData);
				return;
			}
			if (stealble.GetConfType() == ItemStyle.Item_Mj)
			{
				MyItemData myItemData = stealble as MyItemData;
				miJiitemList?.Remove(myItemData);
				return;
			}
		}
		if (itemList != null && itemList.ContainsKey(itemId))
		{
			itemList[itemId] -= count;
			if (itemList[itemId] <= 0)
			{
				itemList.Remove(itemId);
			}
		}
	}

	public void RemoveItemNew(MyItemData myIData)
	{
		if (myIData == null)
		{
			return;
		}
		if (myIData.addEuip != null && listMyEuipData != null)
		{
			listMyEuipData.Remove(myIData.addEuip);
			return;
		}
		if (miJiitemList != null)
		{
			for (int i = 0; i < miJiitemList.Count; i++)
			{
				if (miJiitemList[i].itemId == myIData.itemId)
				{
					miJiitemList.RemoveAt(i);
					return;
				}
			}
		}
		if (itemList != null && itemList.ContainsKey(myIData.itemId))
		{
			itemList[myIData.itemId] -= myIData.count;
			if (itemList[myIData.itemId] <= 0)
			{
				itemList.Remove(myIData.itemId);
			}
		}
	}

	public void RemoveAllItems()
	{
		if (itemList != null)
		{
			itemList.Clear();
		}
		if (miJiitemList != null)
		{
			miJiitemList.Clear();
		}
	}

	public long GetCoin()
	{
		return goldCoin;
	}

	public long SetCoin(long value)
	{
		goldCoin = Math.Max(0, (int)value);
		return goldCoin;
	}

	public void AddLife(string life)
	{
		if (lifes == null)
		{
			lifes = new List<LifeDate>();
		}
		lifes.Add(new LifeDate
		{
			date = WorldTime.GetTimeString(),
			life = FunTool.ConvertText(life, this, FunTool.GetNpcData(dialogActionNcpID))
		});
		int npcLifeRecordLimit = NpcManager.npcLifeRecordLimit;
		if (lifes.Count > npcLifeRecordLimit)
		{
			lifes.RemoveRange(0, lifes.Count - npcLifeRecordLimit);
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
		if (JiaoQing[property].Count >= friendshipData.number || JiaoQing[property].Contains(id))
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (!playerData.isWorldGenEnd || playerData.m_nPCDataDic == null || playerData.m_touch == null || playerData.m_NRoundNpcDataDic == null || Singleton<NpcDataManager>.Instance.GetJiaoQingableById(id) != null)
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
			if (!silence && id == 1 && IsPartner() && property == "ChouDi" && (!IsDescendant(playerData) || isAdult))
			{
				GamePlaySingleton<CaptureManager>.Instance.SetToFreeFromServant(this);
				GamePlaySingleton<WorldEvolutionControl>.Instance.AddNpcLeaveRoleTeamTalk(this);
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

	public void RemoveAllMyJiaoQing()
	{
		foreach (KeyValuePair<string, List<int>> item in JiaoQing)
		{
			string key = item.Key;
			foreach (int item2 in item.Value)
			{
				FunTool.GetNpcData(item2)?.RemoveJiaoQing(key, id);
			}
		}
		JiaoQing.Clear();
		kithKin.Clear();
	}

	public void AddJQCdTime(string property)
	{
		FriendshipData friendshipData = Singleton<GDataManager>.Instance.dicFriendship[property];
		long value = TimeTool.NowSec() + friendshipData.cd;
		if (m_AddJQTimeDic.ContainsKey(property))
		{
			m_AddJQTimeDic[property] = value;
		}
		else
		{
			m_AddJQTimeDic.Add(property, value);
		}
	}

	private long GetJQCdTime(string property)
	{
		if (m_AddJQTimeDic.TryGetValue(property, out var value))
		{
			return value;
		}
		return 0L;
	}

	public bool CheckJQIsCD(string property)
	{
		long jQCdTime = GetJQCdTime(property);
		if (jQCdTime == 0L)
		{
			return false;
		}
		return TimeTool.NowSec() < jQCdTime;
	}

	public void AddLove(int id, int love)
	{
		if (npcLove == null)
		{
			npcLove = new Dictionary<int, int>();
		}
		if (npcLove.ContainsKey(id))
		{
			npcLove[id] += love;
		}
		else
		{
			npcLove.Add(id, love);
		}
	}

	public void SetLoveAtNpc(int delta)
	{
		SetNpcLove(delegate(NPCData data)
		{
			data.AddLove(id, delta);
		});
	}

	public void SetLoveAtPlayer(int delta)
	{
		SetNpcLove(delegate(NPCData data)
		{
			data.PlayerLove(delta);
		});
	}

	public void SetLoveAtPlayerToValue(int love)
	{
		SetNpcLove(delegate(NPCData data)
		{
			data.PlayerLoveToValue(love);
		});
	}

	public void SetNpcLove(Action<NPCData> action)
	{
		if (kithKin == null)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		foreach (int item in kithKin)
		{
			if (playerData.m_nPCDataDic.ContainsKey(item))
			{
				action(playerData.m_nPCDataDic[item]);
			}
			else if (playerData.m_touch.ContainsKey(item))
			{
				action(playerData.m_touch[item]);
			}
		}
	}

	public void SetChouDiLoveAtNpc(int love)
	{
		SetChouDiLove(delegate(NPCData data)
		{
			data.AddLove(id, love);
		});
	}

	public void SetChouDiLoveAtPlayer(int love)
	{
		SetChouDiLove(delegate(NPCData data)
		{
			data.PlayerLove(love);
		});
	}

	public void SetChouDiLoveAtPlayerToValue(int love)
	{
		SetChouDiLove(delegate(NPCData data)
		{
			data.PlayerLoveToValue(love);
		});
	}

	public void SetChouDiLove(Action<NPCData> action)
	{
		if (JiaoQing == null || kithKin == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<string, List<int>> item in JiaoQing)
		{
			foreach (int item2 in item.Value)
			{
				if (!kithKin.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		foreach (int item3 in list)
		{
			if (playerData.m_nPCDataDic.ContainsKey(item3))
			{
				action(playerData.m_nPCDataDic[item3]);
			}
			else if (playerData.m_touch.ContainsKey(item3))
			{
				action(playerData.m_touch[item3]);
			}
		}
	}

	public int GetLove(int id)
	{
		if (npcLove != null && npcLove.ContainsKey(id))
		{
			return npcLove[id];
		}
		return 0;
	}

	public void PlayerLoveToValue(int value)
	{
		if (value != love && (value <= 0 || love < value) && (value >= 0 || love > value))
		{
			PlayerLove(value - love);
		}
	}

	public void PlayerLove(int num)
	{
		PlayerLove(num, changeAreaPrestige: true);
	}

	public void PlayerLove(int num, bool changeAreaPrestige = true)
	{
		if (!IsAlive())
		{
			return;
		}
		if (num > 0 && IsJiaoQing(Singleton<GDataManager>.Instance.playerData, JiaoQinType.ChouDi))
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("ChouDiFobidLoveTipTxt"), 0L);
			return;
		}
		int num2 = love;
		love = Mathf.Clamp(love + num, -100, 100);
		string format = ((num > 0) ? Singleton<LanguageManager>.Instance.GetTextByKey("AddNpcLoveTipTxt") : Singleton<LanguageManager>.Instance.GetTextByKey("MinusNpcLoveTipTxt"));
		UIManager.Instance.ShowGetItemAddToList(null, string.Format(format, GetOriginName(), Math.Abs(num)), 0L);
		if (changeAreaPrestige && num2 != love)
		{
			AreaPrestigeHelper.TryChangeAreaPrestigeByNpcLove(num2, love);
		}
		if (!IsServant())
		{
			if (love < 10 && (IsPartner() || isGymsGuarder) && (!IsDescendant(Singleton<GDataManager>.Instance.playerData) || isAdult) && !GamePlaySingleton<GymsManager>.Instance.DoGymsGuardRemove(this))
			{
				GamePlaySingleton<CaptureManager>.Instance.SetToFreeFromServant(this);
				GamePlaySingleton<WorldEvolutionControl>.Instance.AddNpcLeaveRoleTeamTalk(this);
			}
			NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[(touchId == 0) ? 10005 : 10006];
			if (FunTool.ParamCompare(npcDialogLipsData.param, npcDialogLipsData.term, npcDialogLipsData.value, this, Singleton<GDataManager>.Instance.playerData))
			{
				string succParam = npcDialogLipsData.succParam;
				string succValue = npcDialogLipsData.succValue;
				object o = this;
				object o2 = Singleton<GDataManager>.Instance.playerData;
				FunTool.ParamChange(succParam, succValue, in o, in o2);
				if (IsAlive())
				{
					npcDialogLipsData.ShowSuccTips(this);
				}
			}
		}
		EventSystem.Fire(EventName.UpdateNpcLove);
		EventSystem.Fire(EventName.PlayerLove, this);
	}

	public void AddPlayerArrestNum(int num)
	{
		if (!MapManager.IsArrestNumMap(Singleton<GDataManager>.Instance.playerData.mapId))
		{
			return;
		}
		if (num > 0)
		{
			int num2 = Singleton<GDataManager>.Instance.playerData.gang;
			if (num2 != 0 && (num2 == gang || GamePlaySingleton<GangManager>.Instance.IsHostileGang(num2, gang)))
			{
				return;
			}
			int dis = Singleton<GDataManager>.Instance.dicWorldTime[1].arrestAlertDis;
			bool flag = WorldTime.GetDayStage() == DayStage.Night;
			if (flag)
			{
				dis = Singleton<GDataManager>.Instance.dicWorldTime[1].arrestAlertDisAtNight;
			}
			List<NpcEntity> npcEntitysByDistance = Singleton<NpcManager>.Instance.GetNpcEntitysByDistance(Singleton<GDataManager>.Instance.playerData.GetPoint(), dis);
			npcEntitysByDistance = npcEntitysByDistance.Where((NpcEntity e) => e.IsHuman() && e.npcData != this && e.npcData.IsAlive() && !e.npcData.IsPartner() && !e.npcData.IsCapture() && !e.npcData.IsCaptureOnGang() && !e.npcData.IsImprisoned() && !e.npcData.isGymsGuarder && !e.npcData.IsKithKin(Singleton<GDataManager>.Instance.playerData) && !e.npcData.IsDescendant(Singleton<GDataManager>.Instance.playerData)).ToList();
			if (npcEntitysByDistance.Count == 0)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey(flag ? "NoAddArrestTipTxt1" : "NoAddArrestTipTxt2"), 0L);
				return;
			}
			npcEntitysByDistance.Sort(delegate(NpcEntity a, NpcEntity b)
			{
				if (a == b)
				{
					return 0;
				}
				int directDis = FunTool.GetDirectDis(a.GetRealPoint(), GetRealPoint());
				int directDis2 = FunTool.GetDirectDis(b.GetRealPoint(), GetRealPoint());
				if (directDis2 == directDis)
				{
					return a.npcData.guid.CompareTo(b.npcData.guid);
				}
				return (directDis > directDis2) ? 1 : (-1);
			});
			GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(num, npcEntitysByDistance[0].npcData);
		}
		else
		{
			GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(num);
		}
	}

	public void AddPlayerArrestNum_Certain(int num)
	{
		GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(num);
	}

	public void RandomAttribute(int value)
	{
		List<RoleAttributeType> collection = Enum.GetValues(typeof(RoleAttributeType)).Cast<RoleAttributeType>().ToList();
		lastRandomAttribute = FunTool.GetRandomItemInCollection(collection);
		FunTool.SetNpcBaseAttributeValue(this, lastRandomAttribute, FunTool.GetNpcBaseAttributeValue(this, lastRandomAttribute) + value);
	}

	public void Wl(int value)
	{
		roleAttribute.attributeWl += value;
	}

	public void Sf(int value)
	{
		roleAttribute.attributeSf += value;
	}

	public void Jg(int value)
	{
		roleAttribute.attributeJg += value;
	}

	public void Nx(int value)
	{
		roleAttribute.attributeNx += value;
	}

	public void Wx(int value)
	{
		roleAttribute.attributeWx += value;
	}

	public void attack(int value)
	{
		roleAttribute.attack += value;
	}

	public void AddSkill(int id, int skill)
	{
		if (m_allSkillList == null)
		{
			m_allSkillList = new Dictionary<int, List<string>>();
		}
		if (!m_allSkillList.ContainsKey(id))
		{
			m_allSkillList.Add(id, new List<string> { skill.ToString() });
		}
		else if (!m_allSkillList[id].Contains(skill.ToString()))
		{
			m_allSkillList[id].Add(skill.ToString());
		}
	}

	public void NoActive(int v)
	{
		Kill();
	}

	public void Kill(int death)
	{
		Kill((NpcDeathType)death);
	}

	public void Kill(NpcDeathType deathType = NpcDeathType.Killed)
	{
		if (!IsAlive())
		{
			Debug.LogError("npc重复死亡");
			return;
		}
		alive = 2;
		dialogName = string.Empty;
		if (this.deathType == NpcDeathType.None)
		{
			this.deathType = deathType;
		}
		name += "(尸首)";
		dialogTsID = 107;
		if (deathType == NpcDeathType.Abandon)
		{
			destroyTime = Singleton<GDataManager>.Instance.dicWorldTime[1].disappearTime * 120 + Singleton<GDataManager>.Instance.playerData.gameTime;
		}
		else
		{
			destroyTime = Singleton<GDataManager>.Instance.playerData.gameTime;
		}
		entity?.OnDie();
		StopAction(finish: false);
		List<int> jiaoQingIdList = Singleton<NpcDataManager>.Instance.GetJiaoQingIdList(this, "PeiOu");
		for (int num = jiaoQingIdList.Count - 1; num >= 0; num--)
		{
			int num2 = jiaoQingIdList[num];
			IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(num2);
			if (jiaoQingableById != null)
			{
				jiaoQingableById.RemoveJiaoQing("PeiOu", id);
				jiaoQingableById.AddJiaoQing("PeiOu_Old", id);
			}
		}
		jiaoQingIdList = Singleton<NpcDataManager>.Instance.GetJiaoQingIdList(this, JiaoQinType.TuDi);
		for (int num3 = jiaoQingIdList.Count - 1; num3 >= 0; num3--)
		{
			int num4 = jiaoQingIdList[num3];
			IJiaoQingable jiaoQingableById2 = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(num4);
			if (jiaoQingableById2 != null)
			{
				jiaoQingableById2.RemoveJiaoQing(JiaoQinType.ShiFu, id);
				jiaoQingableById2.AddJiaoQing("ShiFu_Old", id);
			}
		}
		if (isGymsGuarder)
		{
			GamePlaySingleton<GymsManager>.Instance.DoGymsGuardRemove(this);
		}
		if (IsCapture())
		{
			GamePlaySingleton<CaptureManager>.Instance.OnCaptureDie(this);
		}
		if (IsPartner())
		{
			_ = 1;
		}
		if (IsWorkOnShop)
		{
			GamePlaySingleton<GangManager>.Instance.OnShopWorkerDie(this);
		}
		EventSystem.Fire(EventName.NpcDestroy, this);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		foreach (KeyValuePair<int, long> item in playerData.SkillerNetwork)
		{
			if (item.Value != id)
			{
				continue;
			}
			if (Singleton<GDataManager>.Instance.dicSkillTaskData.ContainsKey(item.Key))
			{
				List<int> list = Singleton<GDataManager>.Instance.dicSkillTaskData[item.Key].successReward1.ToIntList_2();
				if (list.Count >= 10)
				{
					Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, list[attribute]);
				}
				List<int> list2 = Singleton<GDataManager>.Instance.dicSkillTaskData[item.Key].successReward2.ToIntList_2();
				if (list2.Count >= 10)
				{
					Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.Skill_AreaPrestige, list2[attribute]);
					playerData.SkillerYueLi += list2[attribute];
				}
			}
			Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_14");
			playerData.SkillerNetworkZhuiSha = 0;
			playerData.SkillerNetwork.Clear();
			playerData.skillerNetworkTaslValue = 1;
		}
	}

	public void Kidnap(int k_id)
	{
		dialogTsID = 0;
		GamePlaySingleton<CaptureManager>.Instance.SetToBag(this);
	}

	public void RandomWuXueItem(int count)
	{
		Dictionary<int, GItemData> dicGItemData = Singleton<GDataManager>.Instance.dicGItemData5;
		List<GItemData> list = new List<GItemData>();
		foreach (KeyValuePair<int, GItemData> item in dicGItemData)
		{
			if (!string.IsNullOrEmpty(item.Value.使用效果) && item.Value.开放世界开放 == 1)
			{
				string[] array = item.Value.使用效果.Split(';');
				if (array.Length == 2 && array[0] == "1")
				{
					list.Add(item.Value);
				}
			}
		}
		int index = UnityEngine.Random.Range(0, list.Count);
		GItemData gItemData = list[index];
		randomItemName = gItemData.道具名;
		AddItem(gItemData.id, count);
	}

	public Dictionary<int, List<string>> GetSkillItem()
	{
		Dictionary<int, List<string>> dictionary = null;
		if (m_allSkillList != null)
		{
			int num = UnityEngine.Random.Range(0, m_allSkillList.Count);
			dictionary = new Dictionary<int, List<string>>();
			int num2 = 0;
			foreach (KeyValuePair<int, List<string>> allSkill in m_allSkillList)
			{
				if (num2 == num)
				{
					dictionary[allSkill.Key] = allSkill.Value;
					break;
				}
				num2++;
			}
		}
		return dictionary;
	}

	public void RandomWuXueGet(int count)
	{
		MyItemData myItemData = new MyItemData();
		if (miJiitemList == null || miJiitemList.Count == 0)
		{
			return;
		}
		myItemData.itemId = miJiitemList[UnityEngine.Random.Range(0, miJiitemList.Count)].itemId;
		myItemData.AddSkillList();
		if (m_allSkillList == null)
		{
			m_allSkillList = new Dictionary<int, List<string>>();
		}
		if (!m_allSkillList.ContainsKey(myItemData.skillId))
		{
			m_allSkillList[myItemData.skillId] = new List<string>();
		}
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		if (myItemData == null || myItemData.skillIdList == null)
		{
			return;
		}
		foreach (string skillId in myItemData.skillIdList)
		{
			if (m_allSkillList[myItemData.skillId].Contains(skillId))
			{
				continue;
			}
			m_allSkillList[myItemData.skillId].Add(skillId);
			if (!dicBattleSkillData.ContainsKey(skillId))
			{
				continue;
			}
			BattleSkillData battleSkillData = dicBattleSkillData[skillId];
			if (battleSkillData.attribute > attribute)
			{
				continue;
			}
			m_allOpenSkillList.Add(skillId);
			if (battleSkillData.ActiveType == BattleSkillActiveType.被动)
			{
				m_allOnSkillList.Add(skillId);
			}
			else if (battleSkillData.ActiveType == BattleSkillActiveType.主动)
			{
				if (m_myWxSkillList == null)
				{
					m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
				}
				int num = int.Parse(dicBattleWuxueToSkillData[myItemData.skillId].weapon);
				if (!m_myWxSkillList.ContainsKey(num))
				{
					m_myWxSkillList[num] = new Dictionary<int, string>();
				}
				if (!m_myWxSkillList[num].ContainsKey(myItemData.skillId))
				{
					m_myWxSkillList[num][myItemData.skillId] = skillId;
				}
				if (num == 7)
				{
					m_myNxSkillList = new Dictionary<int, string>();
					m_myNxSkillList[myItemData.skillId] = skillId;
				}
				if (num == 8)
				{
					m_myQgSkillList = new Dictionary<int, string>();
					m_myQgSkillList[myItemData.skillId] = skillId;
				}
			}
		}
	}

	public bool RemoveWuxue(int count)
	{
		if (m_allSkillList == null || count <= 0 || m_allSkillList.Count == 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<GDataManager>.Instance.m_explainDataDic["wuxueFail"].txt, 0L);
			return false;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, List<string>> allSkill in m_allSkillList)
		{
			list.Add(allSkill.Key);
		}
		List<int> randomNumberList = GamePlaySingleton<WorldEvolutionManager>.Instance.GetRandomNumberList(0, list.Count - 1, count);
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		if (randomNumberList != null && randomNumberList.Count > 0)
		{
			foreach (int item in randomNumberList)
			{
				int key = list[item];
				m_allSkillList.Remove(key);
				if (m_myWxSkillList != null && m_myWxSkillList.ContainsKey(key))
				{
					m_myWxSkillList.Remove(key);
				}
				if (m_myNxSkillList != null && m_myNxSkillList.ContainsKey(key))
				{
					m_myNxSkillList.Remove(key);
				}
				if (m_myQgSkillList != null && m_myQgSkillList.ContainsKey(key))
				{
					m_myQgSkillList.Remove(key);
				}
				if (!dicBattleWuxueToSkillData.ContainsKey(key))
				{
					continue;
				}
				BattleWuxueToSkillData battleWuxueToSkillData = dicBattleWuxueToSkillData[key];
				List<string> zhudongSkill = battleWuxueToSkillData.GetZhudongSkill();
				battleWuxueToSkillData.GetBeidongSkill();
				foreach (string item2 in zhudongSkill)
				{
					if (m_allOnSkillList != null && m_allOnSkillList.Contains(item2))
					{
						m_allOnSkillList.Remove(item2);
					}
					if (m_allOpenSkillList != null && m_allOpenSkillList.Contains(item2))
					{
						m_allOpenSkillList.Remove(item2);
					}
				}
			}
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<GDataManager>.Instance.m_explainDataDic["wuxueSucc"].txt, 0L);
			return true;
		}
		UIManager.Instance.ShowGetItemAddToList(null, Singleton<GDataManager>.Instance.m_explainDataDic["wuxueFail"].txt, 0L);
		return false;
	}

	public bool RemoveAcupoint(int count)
	{
		if (acupointDataList == null || count == 0 || acupointDataList.Count == 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<GDataManager>.Instance.m_explainDataDic["acupointFail"].txt, 0L);
			return false;
		}
		Dictionary<int, AcupointData> acupointDataDic = Singleton<GDataManager>.Instance.m_acupointDataDic;
		if (acupointDataList.Count > count)
		{
			List<int> randomNumberList = GamePlaySingleton<WorldEvolutionManager>.Instance.GetRandomNumberList(0, acupointDataList.Count - 1, count);
			if (randomNumberList != null && randomNumberList.Count > 0)
			{
				foreach (int item in randomNumberList)
				{
					if (acupointDataDic.ContainsKey(acupointDataList[item]))
					{
						UIManager.Instance.ShowGetItemAddToList(null, name + "的" + acupointDataDic[acupointDataList[item]].name + "穴已被废除", 0L);
						UIManager.Instance.ShowGetItemAddToList(null, Singleton<GDataManager>.Instance.m_explainDataDic["acupointSucc"].txt, 0L);
					}
					acupointDataList.RemoveAt(item);
				}
			}
		}
		else
		{
			acupointDataList.Clear();
		}
		return true;
	}

	public void GetRandomItem(int type, int count)
	{
		Dictionary<int, GItemData> dictionary = null;
		switch (type)
		{
		case 1:
		{
			Dictionary<int, GEquipData> dicGEquipData = Singleton<GDataManager>.Instance.dicGEquipData;
			for (int i = 0; i < dicGEquipData.Count; i++)
			{
				GEquipData value = dicGEquipData.ElementAt(UnityEngine.Random.Range(0, dicGEquipData.Count - 1)).Value;
				if (value.开放世界开放 == 1)
				{
					MyEuipData myEuipData = new MyEuipData();
					myEuipData.quipId = value.id;
					myEuipData.guid = MyEuipData.GetNewGuid();
					MyEuipData euipDAttributeBaseData = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(myEuipData, attribute);
					myEuipData.quality = euipDAttributeBaseData.quality;
					myEuipData.addAtributeZhu = euipDAttributeBaseData.addAtributeZhu;
					myEuipData.addAtributeFu = euipDAttributeBaseData.addAtributeFu;
					myEuipData.addAtributeFuShow = euipDAttributeBaseData.addAtributeFuShow;
					myEuipData.zhuShuXingType = euipDAttributeBaseData.zhuShuXingType;
					listMyEuipData = listMyEuipData ?? new List<MyEuipData>();
					listMyEuipData.Add(myEuipData);
					GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData.quipId);
					randomItemName = gEquipData.道具名;
					return;
				}
			}
			break;
		}
		case 2:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData1;
			break;
		case 3:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData2;
			break;
		case 4:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData4;
			break;
		case 5:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData5;
			break;
		case 6:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData7;
			break;
		case 7:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData8;
			break;
		case 8:
			dictionary = Singleton<GDataManager>.Instance.dicGItemData9;
			break;
		}
		if (dictionary == null)
		{
			return;
		}
		for (int j = 0; j < dictionary.Count; j++)
		{
			GItemData value2 = dictionary.ElementAt(UnityEngine.Random.Range(0, dictionary.Count - 1)).Value;
			if (value2.开放世界开放 == 1)
			{
				randomItemName = dictionary[value2.id].道具名;
				AddItem(value2.id, count);
				break;
			}
		}
	}

	public void GetRandomItemAtNpc(int id, int type, int count)
	{
		NPCData npcData = FunTool.GetNpcData(id);
		if (npcData.itemList.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in FunTool.UnorderedDictionary(npcData.itemList))
			{
				if (Singleton<GDataManager>.Instance.dicItemDataAll[item.Key].GetItemStyle() == (ItemStyle)type)
				{
					AddItem(item.Key, count);
					return;
				}
			}
		}
		GetRandomItem(type, count);
	}

	public void GetRandomItemAtPlayer(int type)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (type == 1)
		{
			if (playerData.listMyEuipData.Count > 0)
			{
				MyEuipData myEuipData = playerData.listMyEuipData[UnityEngine.Random.Range(0, playerData.listMyEuipData.Count)];
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData.quipId);
				UIManager.Instance.ShowGetItemAddToList(null, string.Format(Singleton<GDataManager>.Instance.m_explainDataDic["getPlayerItem"].txt, gEquipData.道具名), 0L);
				playerData.RemoveItemNew(myEuipData);
				listMyEuipData.Add(myEuipData);
				recordItem = myEuipData;
			}
		}
		else if (playerData.listMyItemData.Count > 0)
		{
			Dictionary<int, GItemData> dicItemDataAll = Singleton<GDataManager>.Instance.dicItemDataAll;
			MyItemData myItemData = playerData.listMyItemData[UnityEngine.Random.Range(0, playerData.listMyItemData.Count)];
			UIManager.Instance.ShowGetItemAddToList(null, string.Format(Singleton<GDataManager>.Instance.m_explainDataDic["getPlayerItem"].txt, dicItemDataAll.FirstOrDefault((KeyValuePair<int, GItemData> d) => d.Value.id == myItemData.itemId).Value.道具名), 0L);
			playerData.RemoveItemNew(myItemData);
			AddItem(myItemData.itemId, 1);
			recordItem = myItemData;
		}
	}

	public void ReturnItemAtPlayer(int id)
	{
		if (recordItem != null)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (recordItem is MyEuipData)
			{
				MyEuipData myEuipData = (MyEuipData)recordItem;
				Singleton<NpcManager>.Instance.AddEuipItemByNpc(new List<MyEuipData> { myEuipData }, null, null, showTip: true);
				listMyEuipData.Remove(myEuipData);
			}
			else if (recordItem is MyItemData)
			{
				MyItemData myIData = (MyItemData)recordItem;
				playerData.AddItem(myIData);
				RemoveItemNew(myIData);
			}
			recordItem = null;
		}
	}

	public void SetBuffer(int id)
	{
		if (bufferList == null)
		{
			bufferList = new List<int>();
		}
		if (!bufferList.Contains(id))
		{
			bufferList.Add(id);
		}
		Singleton<PlayerDataManager>.Instance.SetMapBuffer(id.ToString(), show: true, this);
	}

	public void PlayerAddBuffer(int id)
	{
		Singleton<PlayerDataManager>.Instance.SetMapBuffer(id.ToString(), show: true);
	}

	public void PlayerRemoveBuffer(int id)
	{
		Singleton<PlayerDataManager>.Instance.SetMapBuffer(id.ToString(), show: false);
		EventSystem.Fire(EventName.OnRemovePlayerMapBuff, id);
	}

	public void SetSP(int num)
	{
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(attribute);
		energy += num;
		if (energy < 0)
		{
			energy = 0;
		}
		else if (energy > jingjieData.energy)
		{
			energy = jingjieData.energy;
		}
	}

	public void ResetState(int weight)
	{
		if (state != 0 && Singleton<GDataManager>.Instance.dicStateControl[state].weight <= weight)
		{
			state = 0;
		}
	}

	public void ResetState()
	{
		state = 0;
	}

	public bool CheckLearnWuxueZhaoshi(string zsName)
	{
		if (string.IsNullOrEmpty(zsName))
		{
			return false;
		}
		if (m_allSkillList == null)
		{
			return false;
		}
		foreach (List<string> value in m_allSkillList.Values)
		{
			if (value.Contains(zsName))
			{
				return true;
			}
		}
		return false;
	}

	public void AddRandomAptitude()
	{
		List<string> list = new List<string>();
		List<float> list2 = new List<float>();
		m_chengWeiNowData = new List<string>();
		m_colorNowData = new List<string>();
		int num = 0;
		string connect = string.Empty;
		string connect2 = string.Empty;
		string connect3 = string.Empty;
		string connect4 = string.Empty;
		float num2 = 0f;
		float num3 = 0f;
		Dictionary<int, AptitudeData> dicAptitudeData = Singleton<GDataManager>.Instance.dicAptitudeData;
		foreach (int key in dicAptitudeData.Keys)
		{
			float num4 = (float)dicAptitudeData[key].min * 0.1f;
			list2.Add(num4);
			list.Add(dicAptitudeData[key].name);
			m_chengWeiNowData.Add("0");
			m_colorNowData.Add("0");
			num++;
			if (num == 1)
			{
				connect = dicAptitudeData[key].suiji;
				connect2 = dicAptitudeData[key].gaiLi;
				connect3 = ((!WordManager.Singleton.Open) ? dicAptitudeData[key].chengWei : dicAptitudeData[key].chengWei2);
				connect4 = dicAptitudeData[key].color;
				num2 = (float)dicAptitudeData[key].max * 0.1f;
				num3 = (float)dicAptitudeData[key].min * 0.1f;
				_ = dicAptitudeData[key].dmax;
			}
		}
		List<string> list3 = new List<string>();
		list3 = list3.GetNumList(connect, ';');
		List<int> list4 = new List<int>();
		list4 = list4.GetNumList(connect2, ';');
		List<string> list5 = new List<string>();
		list5 = list5.GetNumList(connect3, ';');
		List<string> list6 = new List<string>();
		list6 = list6.GetNumList(connect4, ';');
		List<int> list7 = new List<int>();
		List<bool> list8 = new List<bool>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num5 = 0;
		int num6 = 0;
		if (list3.Count > 1)
		{
			List<int> numList = new List<int>().GetNumList(list3[list3.Count - 1], ',');
			num5 = numList[0];
			num6 = numList[1];
			for (int i = 0; i < list2.Count; i++)
			{
				list7.Add(num5);
			}
		}
		int num7 = 0;
		for (int j = 0; j < list3.Count; j++)
		{
			list8.Add(item: false);
			if (j == list3.Count - 1)
			{
				continue;
			}
			int num8 = UnityEngine.Random.Range(0, 100);
			List<int> list9 = new List<int>();
			list9 = list9.GetNumList(list3[j], ',');
			if (list9.Count < 2)
			{
				continue;
			}
			list8[j] = ((num8 <= list4[j]) ? true : false);
			if (!list8[j])
			{
				continue;
			}
			do
			{
				int num9 = UnityEngine.Random.Range(0, list2.Count);
				if (list7[num9] == num5)
				{
					list7[num9] = list9[0];
					dictionary[num9] = j;
					break;
				}
				num7++;
			}
			while (num7 < 1000);
		}
		for (int k = 0; k < list7.Count; k++)
		{
			if (list7[k] == num5)
			{
				list2[k] = (float)UnityEngine.Random.Range(num5, num6) * 0.1f;
				m_chengWeiNowData[k] = "0";
				m_colorNowData[k] = "0";
			}
			else if (dictionary.ContainsKey(k))
			{
				for (int l = 0; l < list4.Count; l++)
				{
					if (dictionary[k] == l)
					{
						List<int> list10 = new List<int>();
						list10 = list10.GetNumList(list3[l], ',');
						if (list10.Count >= 2)
						{
							list2[k] = (float)UnityEngine.Random.Range(list10[0], list10[1] + 1) * 0.1f;
							m_chengWeiNowData[k] = list5[l];
							m_colorNowData[k] = list6[l];
							break;
						}
					}
				}
			}
			else
			{
				list2[k] = (float)UnityEngine.Random.Range(num5, num6) * 0.1f;
				m_chengWeiNowData[k] = "0";
				m_colorNowData[k] = "0";
			}
		}
		float num10 = (float)num5 * 0.1f;
		float num11 = (float)(num6 - 1) * 0.1f;
		float num12 = 0f;
		for (int m = 0; m < list2.Count; m++)
		{
			num12 += list2[m];
		}
		int num13 = 0;
		num7 = 0;
		while (Mathf.Abs(num2 - num12) > 0.1f)
		{
			float num14 = ((num2 > num12) ? 0.1f : (-0.1f));
			for (int n = 0; n < list2.Count; n++)
			{
				if (list2[n] > num10 && list2[n] < num11)
				{
					list2[n] += num14;
					num12 += num14;
					if (Mathf.Abs(num2 - num12) < 0.1f)
					{
						num13 = 1;
						break;
					}
				}
			}
			if (num13 == 1)
			{
				break;
			}
			num7++;
			if (num7 >= 1000)
			{
				break;
			}
		}
		for (int num15 = 0; num15 < list2.Count; num15++)
		{
			list2[num15] = NumTool.GetFloatNum(list2[num15], 1);
		}
		num12 = 0f;
		for (int num16 = 0; num16 < list2.Count; num16++)
		{
			list2[num16] = NumTool.GetFloatNum(list2[num16], 1);
			num12 += list2[num16];
		}
		if (num2 != num12)
		{
			float num17 = ((num2 > num12) ? 0.1f : (-0.1f));
			for (int num18 = 0; num18 < list2.Count; num18++)
			{
				if (list2[num18] >= num10 && list2[num18] < num11 && list2[num18] > num3)
				{
					list2[num18] += num17;
					break;
				}
			}
		}
		m_aptitudeData = new List<float>(list2);
		m_aptitudeNameData = new List<string>(list);
	}

	public bool IsOnPlayerTeam()
	{
		return inTeam == PlayerTeamType.Player;
	}

	public NpcEntity GetNpcEntity()
	{
		return entity;
	}

	public void MarkJuQingPos()
	{
		if (IsJuQing() && inTeamMapId == 0)
		{
			inTeamMapId = birthplace;
			inTeamPoint = point;
		}
	}

	public void LeavePlayerTeam(bool isJq = false)
	{
		if (isGymsGuarder || IsWorkOnShop)
		{
			return;
		}
		Point point = (isJq ? inTeamPoint : MapManager.Instance.Player.currentPoint);
		int mapId = (isJq ? inTeamMapId : MapManager.Instance.GetCurrMapId());
		if ((bool)entity && isJq)
		{
			GamePlaySingleton<WorldEvolutionManager>.Instance.SetNpcEvoloutMotion(this, state: true);
			entity.MoveTo(mapId, point, NpcMoveType.Run);
			return;
		}
		SetPoint(point, mapId, warpEntity: true);
		if (!isJq)
		{
			int mapId2 = (MapManager.IsBigMap(inTeamMapId) ? inTeamMapId : hometownId);
			if (!MapManager.IsBigMap(mapId2))
			{
				mapId2 = MapManager.Instance.GetCurrBigMapId();
			}
			Point point2 = (FunTool.IsPointValid(inTeamPoint) ? inTeamPoint : hometownPoint);
			if (!FunTool.IsPointValid(point2))
			{
				point2 = MapManager.GetMapDefaultPoint(mapId2);
			}
			if (!SetDestination(mapId2, point2))
			{
				SetPoint(point2, mapId2, warpEntity: true);
			}
		}
	}

	public void MakeEntityByJq(bool isJq = false)
	{
		if (!entity)
		{
			Point currentPoint = MapManager.Instance.Player.currentPoint;
			int mapId = MapManager.Instance?.GetCurrMapId() ?? 0;
			MakeNpcData data = new MakeNpcData
			{
				MyData = this,
				targetTran = MapManager.Instance.tran_npcRoot,
				WeaponType = WeaponType.拳,
				point = currentPoint,
				myDirection = Singleton<NpcDataManager>.Instance.GetJqNpcDefaultDirection(touchId),
				npcId_createType = (isJq ? ("jq_" + touchId) : ("sj_" + id)),
				mapId = mapId,
				jqNpc = isJq
			};
			Singleton<NpcManager>.Instance.MakeNpcEntity(data, !isJq);
		}
	}

	public dynamic DoAction(int actionId, NpcActionType actionType)
	{
		if (currAction != null)
		{
			Debug.LogError($"{name} DoAction异常， 已有正在执行的action:{currAction.ActionId}");
		}
		switch (actionType)
		{
		case NpcActionType.ActionSelf:
			currAction = new NpcAction_Self(actionId, id);
			break;
		case NpcActionType.ActionSelfPro:
			currAction = new NpcAction_SelfPro(actionId, id);
			break;
		case NpcActionType.ActionAB:
			currAction = new NpcAction_AB(actionId, id);
			break;
		case NpcActionType.ActionAP:
			currAction = new NpcAction_AP(actionId, id);
			break;
		case NpcActionType.ActionABCP:
			currAction = new NpcAction_ABCP(actionId, id);
			break;
		default:
			currAction = new NpcAction_Self(actionId, id);
			break;
		}
		currActionHandle.action = currAction;
		return currAction;
	}

	public void StopAction(int finish)
	{
		StopAction(finish == 1);
	}

	public void StopAction(bool finish)
	{
		if (finish)
		{
			currAction?.DoOnFinish();
		}
		currAction?.Release();
		currActionHandle.action = null;
		dialogActionNcpID = 0;
		StopMotion();
	}

	public void DoActionEnd(int actionId)
	{
		if (currAction != null)
		{
			if (actionId != currAction.ActionId)
			{
				Debug.LogError($"{name} DoActionEnd异常:{currAction.ActionId}->{actionId}");
			}
			currActionHandle.action = null;
		}
	}

	public bool IsOnAction()
	{
		if (currAction == null)
		{
			return dialogActionNcpID != 0;
		}
		return true;
	}

	public void Evolut()
	{
		EvolutMotion();
		bool flag = false;
		lock (ResManager.lockObject_savePlayerData)
		{
			flag = ResManager.IsSavingPlayerData;
		}
		if (!flag)
		{
			currAction?.Evolut();
		}
	}

	public void InitNpcAction()
	{
		if (currAction != null)
		{
			currAction.Init();
		}
	}

	public void EvolutMotion(int step = 1)
	{
		if (!IsMotionPaused && Path != null && Path.Count != 0)
		{
			runFrame += step;
			entity?.EvolutMotion(Path[0], (float)runFrame / (float)tileMoveFrames);
			if (runFrame >= tileMoveFrames)
			{
				runFrame = 0;
				Point point = Path[0];
				Path.RemoveAt(0);
				OnReachTile(point);
			}
		}
	}

	public void StopMotion()
	{
		if (currAction != null && !currAction.IsOverTime())
		{
			Debug.LogError(name + ",StopMotion的时候还要action未做完");
		}
		Path = null;
		SetFollowTarget(null);
		entity?.OnEndMove();
	}

	public void SetPauseMotion(bool pause)
	{
		IsMotionPaused = pause;
	}

	private void OnStartMove()
	{
		runFrame = 0;
		reTryCheckFollowTargetTImes = 0;
		reTryCheckFollowTargetTImeslimit = reTryCheckFollowTargetMaxTImes;
		SetPauseMotion(pause: false);
		if (Path.Count > 1 && Path[0] == point)
		{
			Path.RemoveAt(0);
		}
		entity?.OnStartMove();
		if (seatId != 0)
		{
			MapManager.Instance.RemoveSeatOccupy(seatId);
			seatId = 0;
		}
	}

	private void OnReachTile(Point point)
	{
		SetPoint(point);
		if (Path.Count == 0)
		{
			Path = null;
			OnPathEnd();
		}
		else if (followType == NpcFollowType.Sensitivity)
		{
			CheckFollowTarget();
		}
	}

	private void CheckFollowTarget()
	{
		if (reTryCheckFollowTargetTImes > reTryCheckFollowTargetTImeslimit)
		{
			SetFollowTarget(null);
		}
		else
		{
			if (followTarget == null)
			{
				return;
			}
			if (!SetFollowTarget(followTarget, GetMoveType(), followType))
			{
				reTryCheckFollowTargetTImes++;
				entity?.PauseMove(pause: true);
				WorldTime.OnTimeLaterTrigger(2, delegate
				{
					CheckFollowTarget();
				}).BindObject(this);
			}
			else
			{
				entity?.PauseMove(pause: false);
			}
		}
	}

	private void OnPathEnd()
	{
		if (destMapId == birthplace)
		{
			IMotionable motionable = followTarget;
			if (motionable == null || (birthplace == motionable.GetMapId() && point == motionable.GetPoint()))
			{
				OnArrive();
				return;
			}
			followType = NpcFollowType.Sensitivity;
			CheckFollowTarget();
		}
		else
		{
			if (nextMapId != birthplace)
			{
				Point transferPoint = NpcActionUtil.GetTransferPoint(nextMapId, birthplace);
				Transfer(nextMapId, transferPoint.X, transferPoint.Y);
			}
			SetDestination(destMapId, destination, GetMoveType());
		}
	}

	private void OnArrive()
	{
		OnMoveEnd();
		currAction?.DoOnArrive();
		entity?.OnEndMove();
	}

	private void OnMoveEnd()
	{
		followTargetId = 0;
		reTryCheckFollowTargetTImes = 0;
		Path = null;
		runFrame = 0;
		GamePlaySingleton<WorldEvolutionManager>.Instance.SetNpcEvoloutMotion(this, state: false);
		WorldTime.RemoveTimeTriggerOnObject(this);
	}

	public bool SetFollowTarget(IMotionable target, NpcMoveType moveType = NpcMoveType.Run, NpcFollowType npcFollowType = NpcFollowType.Sensitivity)
	{
		if (target == null)
		{
			OnMoveEnd();
			return true;
		}
		if (!target.CanMotion())
		{
			StopAction(finish: false);
			return true;
		}
		if (currAction != null && currAction.ActionType == NpcActionType.ActionAP)
		{
			if (!MapManager.IsOpenWorldMapForNpc(NpcActionUtil.GetCurMapId()))
			{
				StopAction(finish: false);
				return true;
			}
			if (Singleton<GDataManager>.Instance.playerData.doNotDisturb && WorldTime.IsMeditation && target.GetMapId() == birthplace && FunTool.GetDirectDis(target.GetPoint(), GetPoint()) < 3)
			{
				reTryCheckFollowTargetTImeslimit = 999;
				return false;
			}
		}
		followTargetId = target.id;
		followType = npcFollowType;
		int mapId = followTarget.GetMapId();
		Point point = followTarget.GetPoint();
		return SetDestination(mapId, point, moveType);
	}

	public bool SetDestination(int mapId, Point destination, NpcMoveType moveType = NpcMoveType.Walk)
	{
		if (mapId == 0)
		{
			Debug.LogError($"NPC SetDestination异常,mapId为0:{name}:{jiaoQingId}");
			return false;
		}
		SetMoveType(moveType);
		if (birthplace == 0)
		{
			Debug.LogError($"NPC 城市位置异常:{name}:{jiaoQingId}");
			birthplace = mapId;
		}
		destMapId = mapId;
		this.destination = destination;
		nextMapId = mapId;
		Point point = destination;
		int num = destMapId;
		if (destMapId != birthplace)
		{
			num = birthplace;
			if (!MapManager.IsBigMap(num))
			{
				nextMapId = MapManager.GetParentMapId(num);
			}
			else if (!MapManager.IsBigMap(destMapId) && MapManager.GetParentMapId(destMapId) != num)
			{
				nextMapId = MapManager.GetParentMapId(destMapId);
			}
			if (birthplace == 0)
			{
				birthplace = nextMapId;
			}
			point = NpcActionUtil.GetTransferPoint(birthplace, nextMapId);
		}
		if (this.point == point)
		{
			OnPathEnd();
			return true;
		}
		if (!MapManager.Instance.GetMapRectangle(num).Contains(this.point))
		{
			Debug.LogError($"SetDestination error, point out of map:  {num}:[{this.point.X},{this.point.Y}]");
			this.point = point;
		}
		Point start = this.point;
		Path = MapManager.Instance.FindPath(num, start, point, this);
		if (Path.Count < 1)
		{
			return false;
		}
		OnStartMove();
		return true;
	}

	public void SetPath(int mapId, Point[] points, NpcMoveType moveType = NpcMoveType.Walk)
	{
		if (points.Length < 1)
		{
			Debug.LogError("SetPath error, points length is 0");
			return;
		}
		SetMoveType(moveType);
		destMapId = mapId;
		destination = points[^1];
		Path = points.ToList();
		OnStartMove();
		if (DebugConfig.b_npcActionLog)
		{
			LogTool.lsm_logObject($"SetPath :dest:{destination}, mapId:{mapId}， Path：", Path);
		}
	}

	public void SetMoveType(NpcMoveType moveType = NpcMoveType.Run, int? specifiedMoveFrames = null)
	{
		this.specifiedMoveFrames = specifiedMoveFrames.GetValueOrDefault();
		tileMoveFrames = specifiedMoveFrames ?? GetWalkFrame(moveType);
	}

	public NpcMoveType GetMoveType()
	{
		if (((specifiedMoveFrames == 0) ? tileMoveFrames : specifiedMoveFrames) != GetWalkFrame())
		{
			return NpcMoveType.Walk;
		}
		return NpcMoveType.Run;
	}

	public int GetWalkFrame(NpcMoveType moveType = NpcMoveType.Run)
	{
		int num = Singleton<NpcManager>.Instance.GetNpcWalkFrame(moveType);
		if (!isAdult)
		{
			num *= 2;
		}
		return num;
	}

	public void Transfer(int mapId, int x, int y)
	{
		if (mapId == 0)
		{
			return;
		}
		int num = birthplace;
		birthplace = mapId;
		if (IsJuQing())
		{
			if (Singleton<GDataManager>.Instance.playerData.touchMoveMap == null)
			{
				Singleton<GDataManager>.Instance.playerData.touchMoveMap = new Dictionary<int, int>();
			}
			Singleton<GDataManager>.Instance.playerData.touchMoveMap[touchId] = mapId;
			List<int> arg = new List<int>(4) { touchId, mapId, x, y };
			EventSystem.Fire(EventName.UpdateTouchPos, arg, arg2: false);
		}
		if (!(MapManager.Instance == null) && !(MapManager.Instance.curretMapView == null) && !IsCapture() && !IsCaptureOnGang())
		{
			point = new Point(x, y);
			int loadingOrCurrMapId = MapManager.Instance.GetLoadingOrCurrMapId();
			bool flag = entity != null;
			if (DebugConfig.b_npcActionLog)
			{
				LogTool.lsm_log((object)$"{name} Transfer {num} to {mapId} (playeron:{loadingOrCurrMapId}), hasEntity:{flag} x:{point.X} y:{point.Y}");
			}
			if (mapId == loadingOrCurrMapId && !flag)
			{
				MakeNpcData data = new MakeNpcData
				{
					MyData = this,
					targetTran = MapManager.Instance.tran_npcRoot,
					WeaponType = WeaponType.拳,
					point = point,
					myDirection = MyDirection.Down,
					npcId_createType = (IsJuQing() ? ("jq_" + touchId) : ("sj_" + id)),
					mapId = mapId,
					touchId = touchId,
					jqNpc = IsJuQing()
				};
				Singleton<NpcManager>.Instance.MakeNpcEntity(data, IsSuiJi());
			}
			else if (mapId != loadingOrCurrMapId && flag)
			{
				Singleton<NpcManager>.Instance.DeleteNpcEntity(entity);
			}
		}
	}

	public int GetMapId()
	{
		return birthplace;
	}

	public bool CanMotion()
	{
		if (isAdult && IsAlive() && (!IsCapture() || IsFollowRole()) && !IsImprisoned() && !isGymsGuarder && !IsCaptureOnGang() && !IsGoOutGangBattle)
		{
			return !IsWorkOnShop;
		}
		return false;
	}

	public NpcEntity SetPoint(Point point, int mapId = 0, bool warpEntity = false, MyDirection direction = MyDirection.Down)
	{
		this.point = point;
		birthplace = ((mapId == 0) ? birthplace : mapId);
		if (IsJuQing() && Singleton<GDataManager>.Instance.playerData != null)
		{
			if (Singleton<GDataManager>.Instance.playerData.touchMoveMap == null)
			{
				Singleton<GDataManager>.Instance.playerData.touchMoveMap = new Dictionary<int, int>();
			}
			Singleton<GDataManager>.Instance.playerData.touchMoveMap[touchId] = birthplace;
			Singleton<GDataManager>.Instance.playerData.SaveTouchObjPos(touchId, birthplace, point.X, point.Y);
		}
		if (!warpEntity)
		{
			return null;
		}
		if (null == entity)
		{
			MakeNpcData data = new MakeNpcData
			{
				MyData = this,
				targetTran = MapManager.Instance.tran_npcRoot,
				point = point,
				myDirection = direction,
				npcId_createType = (IsJuQing() ? ("jq_" + touchId) : ("sj_" + id)),
				mapId = birthplace,
				touchId = touchId,
				jqNpc = IsJuQing()
			};
			Singleton<NpcManager>.Instance.MakeNpcEntity(data, IsSuiJi());
		}
		else
		{
			if (entity.isMoving)
			{
				StopMotion();
			}
			if (entity.IsFlying())
			{
				entity.StopFly();
			}
			if (entity.GetData().mapId == birthplace)
			{
				entity.SetPoint(point);
			}
			else
			{
				Singleton<NpcManager>.Instance.DeleteNpcEntity(entity);
			}
		}
		return entity;
	}

	public Point GetPoint()
	{
		if (!(entity == null))
		{
			return entity.GetPoint();
		}
		return point;
	}

	public Point GetRealPoint()
	{
		if (!(entity == null))
		{
			return entity.GetRealPoint();
		}
		return point;
	}

	public void ResetPoint(bool isReset = false)
	{
		Dictionary<int, SpawnData> spawnDataDic = Singleton<GDataManager>.Instance.m_spawnDataDic;
		if (birthplace == 0)
		{
			birthplace = FunTool.GetRandomItemInCollection(spawnDataDic.Keys);
		}
		if (spawnDataDic.ContainsKey(birthplace))
		{
			point = FunTool.RandomGetPoint(spawnDataDic[birthplace].point);
			if (isReset)
			{
				Singleton<NpcManager>.Instance.GetNpcEntity(id)?.SetPoint(point);
			}
		}
	}

	public bool IsSuiJi()
	{
		return Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.ContainsKey(id);
	}

	public bool IsJuQing()
	{
		if (!isModNpc)
		{
			return Singleton<GDataManager>.Instance.playerData.m_touch.ContainsKey(touchId);
		}
		return true;
	}

	public bool IsTouch()
	{
		if (touchId == 0)
		{
			return idFromTouch != 0;
		}
		return true;
	}

	public bool IsCapture()
	{
		return kidnapState != 0;
	}

	public bool IsOnBag()
	{
		return kidnapState == 1;
	}

	public bool IsOnCaptivity()
	{
		if (kidnapState == 2)
		{
			return !IsCaptureOnGang();
		}
		return false;
	}

	public bool IsServant()
	{
		return kidnapState == 3;
	}

	public bool IsPartner()
	{
		return IsOnPlayerTeam();
	}

	public string GetJqPartnerDialog()
	{
		if (!IsJuQing() || !IsPartner())
		{
			return null;
		}
		Singleton<GDataManager>.Instance.dicStoryNpc.TryGetValue(touchId, out var value);
		return value?.dialog_bePartner;
	}

	public bool IsAlive()
	{
		if (alive != 2)
		{
			return !StringTool.IsContainsShiTi(GetName());
		}
		return false;
	}

	public int GetRoleAvatarDieSign()
	{
		int result = -1;
		if (!IsAlive())
		{
			result = ((!isAdult) ? 2 : ((sex == 2) ? 1 : 0));
		}
		return result;
	}

	public bool IsFollowRole()
	{
		return followRole == 1;
	}

	public void SetFollowRole(bool follow)
	{
		followRole = (follow ? 1 : 0);
	}

	public bool CanFollowRole()
	{
		return AgeState > NpcAgeState.Baby;
	}

	public bool CanPauseMotion()
	{
		if (!IsJuQing() || IsFollowRole())
		{
			if (!(entity == null))
			{
				return !entity.IsFlying();
			}
			return true;
		}
		return false;
	}

	public bool CanJoinBattle()
	{
		if (isAdult && IsAlive() && !IsOnBag() && !IsOnCaptivity() && !IsImprisoned())
		{
			return !IsCaptureOnGang();
		}
		return false;
	}

	public bool IsOnBattleTeam()
	{
		if (Singleton<GDataManager>.Instance.playerData.m_allBattle == null)
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, NPCData> item in Singleton<GDataManager>.Instance.playerData.m_allBattle)
		{
			if (item.Value == null)
			{
				list.Add(item.Key);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				Singleton<GDataManager>.Instance.playerData.m_allBattle.Remove(item2);
			}
		}
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_allBattle.Values)
		{
			if (value.guid == guid)
			{
				return true;
			}
		}
		return false;
	}

	public int GetIndexOnBattleTeam()
	{
		foreach (KeyValuePair<int, NPCData> item in Singleton<GDataManager>.Instance.playerData.m_allBattle)
		{
			if (item.Value.guid == guid)
			{
				return item.Key;
			}
		}
		return -1;
	}

	public void SetPlayerAreaPrestige(int num)
	{
		AreaPrestigeHelper.ChangeCurrentAreaPrestige(num);
	}

	public bool IsImprisoned()
	{
		return GamePlaySingleton<PrisonManager>.Instance.IsImprisoned(id);
	}

	public bool IsHideAttribute()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (IsOnAttackPlayerGangAgent() || GangGroup.IsOnSameGangGroup(playerData, this) || !IsSuiJi() || IsPartner() || !IsAlive() || IsCapture() || IsImprisoned() || IsKithKin(playerData) || IsDescendant(playerData) || gymsOwnerId != 0 || isGymsGuarder || IsWorkOnShop || IsCaptureOnGang())
		{
			return false;
		}
		int myAttributeValue = FunTool.GetMyAttributeValue(RoleAttributeType.WuXing);
		float num = 1f / (float)Singleton<GDataManager>.Instance.dicWorldTime[1].attributeHideDis;
		return (float)attributeDis > Mathf.Floor((float)myAttributeValue * num);
	}

	public string GetAttributeName(bool mustShow = false)
	{
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(attribute);
		if (jingjieData == null)
		{
			return string.Empty;
		}
		if (mustShow || !IsHideAttribute())
		{
			return jingjieData.name;
		}
		return "?";
	}

	public void ShowLeaveTeamTalk()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (uI.GetIsTalkIng())
		{
			return;
		}
		uI.m_npcTalk.SetUiData(this, entity);
		int num = 105;
		string dialogContent = null;
		if (IsJuQing())
		{
			Singleton<GDataManager>.Instance.dicStoryNpc.TryGetValue(touchId, out var value);
			if (value != null)
			{
				dialogContent = value.dialog_whenLeaveTeam;
			}
		}
		uI.m_npcTalk.ShowNpcDialog(num, isBackDialog: false, dialogContent);
	}

	public void ShowUIAnim(int type)
	{
		Singleton<PlayerDataManager>.Instance.ShowUICollect((SliderType)type, 3f, delegate
		{
			UIManager.Instance.CloseUI<UICollect>();
		});
	}

	public bool IsLikeItem(IStealble item)
	{
		if (like != null)
		{
			return like.Contains(item.GetConfData().喜好分类);
		}
		return false;
	}

	public bool IsHateItem(IStealble item)
	{
		if (hate != null)
		{
			return hate.Contains(item.GetConfData().喜好分类);
		}
		return false;
	}

	public void SetTagIcon(string name)
	{
		tagIcon = name;
	}

	public void SentMsg2Player(int msgId)
	{
		PigeonMsgHelper.SendPigeonMsg(msgId, this);
	}

	public void GiveItem2Player(string itemstr)
	{
		if (string.IsNullOrEmpty(itemstr))
		{
			return;
		}
		List<string> list = itemstr.ToStringList('#');
		if (list.Count == 0)
		{
			return;
		}
		List<string> list2 = FunTool.GetRandomItemInCollection(list).ToStringList('|');
		List<(int, int)> list3 = new List<(int, int)>();
		foreach (string item in list2)
		{
			(int, int) tuple = item.ToIntValueTuple('_');
			list3.Add(tuple);
		}
		foreach (var item2 in list3)
		{
			Singleton<GDataManager>.Instance.playerData.AddItem(item2.Item1, item2.Item2);
		}
	}

	public void ShowDetailView()
	{
		RoleAttributeViewData data = new RoleAttributeViewData
		{
			NpcData = this,
			PageIndex = 0,
			OpenType = 2
		};
		if (IsPartner())
		{
			UIManager.Instance.OpenUI<UIRoleAttribute>(data);
		}
		else
		{
			UIManager.Instance.OpenUI<UIRoleAttributeNpc>(data);
		}
	}

	public void InitTouchNpcPos()
	{
		if (touchId == 0 || birthplace != 0)
		{
			return;
		}
		Singleton<GDataManager>.Instance.dicTouchData.TryGetValue(touchId, out var value);
		if (value == null)
		{
			return;
		}
		List<TouchShowCondition> listTouchShowCondition = value.GetListTouchShowCondition();
		if (listTouchShowCondition.Count > 0)
		{
			TouchShowCondition touchShowCondition = listTouchShowCondition[0];
			if (Singleton<GDataManager>.Instance.playerData.touchMoveMap != null && Singleton<GDataManager>.Instance.playerData.touchMoveMap.ContainsKey(touchId))
			{
				birthplace = Singleton<GDataManager>.Instance.playerData.touchMoveMap[touchId];
			}
			else
			{
				birthplace = touchShowCondition.mapId;
			}
			point = new Point(touchShowCondition.x, touchShowCondition.y);
		}
	}

	public bool CanJoinWuLin()
	{
		if (!CanJoinBattle())
		{
			return false;
		}
		Singleton<GDataManager>.Instance.dicStoryNpc.TryGetValue(touchId, out var value);
		if (value != null && value.canJoinWulin == 0)
		{
			return false;
		}
		if (MapManager.Instance.IsMapObstaclePoint(birthplace, point))
		{
			return false;
		}
		if (!MapManager.Instance.GetMapRectangle(birthplace).Contains(point))
		{
			return false;
		}
		return true;
	}

	public string GetSjNpcFromTouchDialog()
	{
		if (!IsSjNpcFromTouch)
		{
			return null;
		}
		Singleton<GDataManager>.Instance.dicNpcFromTouchData_sandbox.TryGetValue(idFromTouch, out var value);
		return value?.sandboxTalkLib;
	}

	public GangGroup GetMyGangGroup()
	{
		return GangGroup.Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gang));
	}

	public bool IsCaptureOnGang()
	{
		return gangCaptivity != 0;
	}

	public bool IsOnAttackPlayerGangAgent()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.gang == 0)
		{
			return false;
		}
		foreach (GangAttackAgentInfo attackPlayerGangAgent in playerData.attackPlayerGangAgents)
		{
			if (attackPlayerGangAgent != null && (GangGroup.IsSameGangGroup(attackPlayerGangAgent.gangId_dest, playerData.gang) || GangGroup.IsSameGangGroup(attackPlayerGangAgent.gangId_src, playerData.gang)))
			{
				if (attackPlayerGangAgent.members_dest.Contains(jiaoQingId))
				{
					return true;
				}
				if (attackPlayerGangAgent.members_src.Contains(jiaoQingId))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ReleaseOnGang()
	{
		if (IsCaptureOnGang())
		{
			GamePlaySingleton<GangManager>.Instance.GetGangById(gangCaptivity).ReleaseCaptivityMember(this);
		}
	}

	public int GetTouchOwnerGangId()
	{
		if (touchId == 0)
		{
			return 0;
		}
		return GamePlaySingleton<GangManager>.Instance.GetOwnPropertyTouchGangId(this);
	}

	public string GetEntityExtraNameDesc()
	{
		string touchOwnerDesc = GetTouchOwnerDesc();
		if (!string.IsNullOrEmpty(touchOwnerDesc))
		{
			return touchOwnerDesc;
		}
		if (IsWorkOnShop)
		{
			return Singleton<LanguageManager>.Instance.GetTextByKey("GangShopPartnerWorkerExtraName");
		}
		return null;
	}

	public string GetTouchOwnerDesc()
	{
		int touchOwnerGangId = GetTouchOwnerGangId();
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(touchOwnerGangId);
		if (gangById == null || gangById.isEmpty || gangById.isDisuse)
		{
			return null;
		}
		GangGroup gangGroup = GangGroup.Get(gangById);
		if (gangById == null || gangById.isDisuse)
		{
			return null;
		}
		return Singleton<LanguageManager>.Instance.GetTextByKey("GangPropertyOwnerDesc", gangGroup.Name);
	}

	public bool IsOnGang_PlayerOwn()
	{
		if (gang == 0)
		{
			return false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.gangLv != 1)
		{
			return false;
		}
		return playerData.gang == gang;
	}

	public bool IsOnGang_PlayerJoin()
	{
		if (gang == 0)
		{
			return false;
		}
		return Singleton<GDataManager>.Instance.playerData.gang == gang;
	}

	public bool IsTagNpc()
	{
		if (!IsJuQing())
		{
			return false;
		}
		Singleton<GDataManager>.Instance.dicStoryNpc.TryGetValue(touchId, out var value);
		if (value != null && !string.IsNullOrEmpty(value.tagIcon))
		{
			return true;
		}
		return false;
	}

	public bool IsPregnancy()
	{
		return pregnancyData != null;
	}

	public void TryPregnancy(int target)
	{
		GamePlaySingleton<NpcSpawnManager>.Instance.TryPregnancy(this, target);
	}

	public void Pregnancy(int fatherId)
	{
		GamePlaySingleton<NpcSpawnManager>.Instance.OnPregnant(this, fatherId);
	}

	public void ChildBirth()
	{
		GamePlaySingleton<NpcSpawnManager>.Instance.ChildBirth(this);
	}

	public bool IsDescendant(IJiaoQingable target)
	{
		if (fatherId == 0 || motherId == 0)
		{
			return false;
		}
		if (fatherId == target.id || motherId == target.id)
		{
			return true;
		}
		NPCData npcData = FunTool.GetNpcData(fatherId);
		if (npcData != null && npcData.IsDescendant(target))
		{
			return true;
		}
		NPCData npcData2 = FunTool.GetNpcData(motherId);
		if (npcData2 != null && npcData2.IsDescendant(target))
		{
			return true;
		}
		return false;
	}

	public bool IsFakeParent()
	{
		if (Singleton<GDataManager>.Instance.playerData.m_NRoundNpcDataDic != null)
		{
			return Singleton<GDataManager>.Instance.playerData.m_NRoundNpcDataDic.ContainsKey(id);
		}
		return false;
	}

	public void SignParent(int fatherId, int motherId)
	{
		AddFakeParent(fatherId, 1);
		AddFakeParent(motherId, 2);
	}

	private void AddFakeParent(int parentId, int sex)
	{
		Dictionary<int, NPCData> nRoundNpcDataDic = Singleton<GDataManager>.Instance.playerData.m_NRoundNpcDataDic;
		NPCData value = null;
		if (nRoundNpcDataDic.TryGetValue(parentId, out value))
		{
			value.AddJiaoQing("ZiNv", id);
			AddJiaoQing("FuMu", value.id);
			return;
		}
		value = new NPCData();
		value.id = parentId;
		nRoundNpcDataDic.Add(value.id, value);
		(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(sex == 1);
		value.sex = sex;
		NPCData nPCData = value;
		string text;
		if (sex != 1)
		{
			(text, _) = aRangeName;
		}
		else
		{
			text = nameX;
		}
		nPCData.nameX = text;
		value.nameM = aRangeName.Item2;
		value.name = value.nameX + value.nameM;
		value.avatarName = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(value.sex);
		value.AddJiaoQing("ZiNv", id);
		Dictionary<int, LichangData> lichangDataDic = Singleton<GDataManager>.Instance.m_lichangDataDic;
		value.lichang = UnityEngine.Random.Range(1, lichangDataDic.Count + 1);
		value.attribute = UnityEngine.Random.Range(1, 5);
		value.age = UnityEngine.Random.Range(age + 10, age + 20);
		AddJiaoQing("FuMu", value.id);
	}

	public bool CanReName()
	{
		if (IsSuiJi() && IsAlive())
		{
			return IsPartner();
		}
		return false;
	}

	public void ReName(string _nameX, string _nameM)
	{
		oldName = GetOriginName();
		if (!string.IsNullOrEmpty(_nameX))
		{
			nameX = _nameX;
		}
		if (!string.IsNullOrEmpty(_nameM))
		{
			nameM = _nameM;
		}
		name = nameX + nameM;
		if (!oldName.Equals(name))
		{
			AddLife(Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_NpcReNamedLife", oldName, name));
			EventSystem.Fire(EventName.OnNpcReName, this);
			EventSystem.Fire(EventName.OnUpDataTouch);
		}
	}

	public void RepairHomeTownId()
	{
		if (hometownId <= 0)
		{
			if (birthplace > 0)
			{
				hometownId = MapManager.GetParentMapId(birthplace);
				hometownPoint = MapManager.GetMapDefaultPoint(hometownId);
			}
		}
		else if (!MapManager.IsBigMap(hometownId))
		{
			hometownId = MapManager.GetParentMapId(hometownId);
			hometownPoint = MapManager.GetMapDefaultPoint(hometownId);
		}
	}

	public string GetFirstLife()
	{
		if (lifes == null || lifes.Count == 0)
		{
			return string.Empty;
		}
		return lifes[0].life;
	}

	public void SetFirstLife(string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			LifeDate lifeDate = new LifeDate();
			lifeDate.life = str;
			lifeDate.date = "出身";
			lifes.Clear();
			lifes.Add(lifeDate);
		}
	}
}
