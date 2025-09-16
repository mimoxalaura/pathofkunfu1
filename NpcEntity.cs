using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using GProject;
using GProject.Data;
using IEvent;
using Manager;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;
using WorldEvolution.Brothel;

public class NpcEntity : MonoBehaviour
{
	[SerializeField]
	[BindField("Light 2D")]
	private GameObject m_objLight2D;

	[SerializeField]
	[BindField("zheng")]
	private GameObject m_obj_zheng;

	[SerializeField]
	[BindField("hou")]
	private GameObject m_obj_hou;

	[SerializeField]
	[BindField("Canvas/ShenL")]
	private GameObject m_commonSeriesAnmation;

	[SerializeField]
	[BindField("Canvas/ShenLTou")]
	private GameObject m_commonSeriesAnmationTou;

	[SerializeField]
	[BindField("zheng")]
	private SkeletonAnimation m_skeletonAnimation_zheng;

	[SerializeField]
	[BindField("hou")]
	private SkeletonAnimation m_skeletonAnimation_hou;

	[SerializeField]
	[BindField("Square")]
	public Transform m_transShadow;

	[SerializeField]
	[BindField("Canvas/Avatar/Name")]
	private Text m_name;

	[SerializeField]
	[BindField("Canvas/Avatar/ChengHao")]
	private Text m_chengHao;

	[SerializeField]
	[BindField("NpcAvatarControl/BattleMale")]
	private SkeletonAnimation m_spineMale;

	[SerializeField]
	[BindField("NpcAvatarControl/imgAgainst")]
	private Transform m_imgAgainst;

	[SerializeField]
	[BindField("NpcAvatarControl")]
	private NpcAvatarControl m_npcAvatar;

	[SerializeField]
	[BindField("NpcXiaoHai")]
	private GameObject m_npcXiaoHa;

	[SerializeField]
	[BindField("NpcXiaoHai")]
	private SkeletonAnimation m_spineXiaoHai;

	[SerializeField]
	[BindField("Canvas/CommonRoleAvatar")]
	private SetRoleAvatar m_setRoleAvatar;

	[SerializeField]
	[BindField("NpcAvatarControlFemale")]
	private GameObject m_npcFemale;

	[SerializeField]
	[BindField("NpcAvatarControlFemale/BattleFemale")]
	private SkeletonAnimation m_spineNpcFemale;

	[SerializeField]
	[BindField("NpcAvatarControlFemale")]
	private NpcAvatarControl m_npcAvatarFemale;

	[SerializeField]
	[BindField("Monster")]
	private GameObject m_monster;

	[SerializeField]
	[BindField("Canvas/Avatar/boss")]
	private GameObject m_boss;

	[SerializeField]
	[BindField("Canvas/Avatar/jingying")]
	private GameObject m_jingying;

	[SerializeField]
	[BindField("Canvas/Avatar/tag")]
	private UnityEngine.UI.Image m_tagImage;

	[SerializeField]
	[BindField("Canvas/Avatar/tag1")]
	private UnityEngine.UI.Image m_tagSkillImage;

	[SerializeField]
	public Shader outlineShader;

	[SerializeField]
	public Shader spineShader;

	[SerializeField]
	[BindField("Canvas")]
	private Canvas m_uiCanvas;

	private SkeletonAnimation m_spineMonster;

	private bool usderPtDaiji;

	private Dictionary<WeaponType, string> dicAnimationRun = new Dictionary<WeaponType, string>(10) { 
	{
		WeaponType.拳,
		"daditu/paobu_z"
	} };

	private Dictionary<WeaponType, string> dicAnimationIdle = new Dictionary<WeaponType, string>(10) { 
	{
		WeaponType.拳,
		"daditu/npc_daiji_z"
	} };

	private Dictionary<WeaponType, string> dicAnimationRunBack = new Dictionary<WeaponType, string>(10) { 
	{
		WeaponType.拳,
		"daditu/paobu_b"
	} };

	private Dictionary<WeaponType, string> dicAnimationIdleBack = new Dictionary<WeaponType, string>(10) { 
	{
		WeaponType.拳,
		"daditu/npc_daiji_b"
	} };

	private string dicAnimationRunXiaoHai = "run_z";

	private string dicAnimationIdleXiaoHai = "idle_z";

	private string dicAnimationRunBackXiaoHai = "run_b";

	private string dicAnimationIdleBackXiaoHai = "idle_b";

	private string dicAnimationRunNpcFemale = "daditu/paobu_z";

	private string dicAnimationIdleNpcFemale = "daditu/npc_daiji_z";

	private string dicAnimationRunBackNpcFemale = "daditu/paobu_b";

	private string dicAnimationIdleBackNpcFemale = "daditu/npc_daiji_b";

	private string dicAnimationRunMonster = "run";

	private string dicAnimationIdleMonster = "idle";

	private string dicAnimationRunBackMonster = "run";

	private string dicAnimationIdleBackMonster = "idle";

	private string dicAnimationDieNpcMale_z = "daditu/siwang_z2";

	private string dicAnimationDieNpcMale_b = "daditu/siwang_b2";

	private string dicAnimationDieNpcXiaoHai_z = "die_z2";

	private string dicAnimationDieNpcXiaoHai_b = "die_b2";

	private string dicAnimationDieNpcFemale_z = "daditu/siwang_z";

	private string dicAnimationDieNpcFemale_b = "daditu/siwang_b";

	private string dicAnimationDieMonster_z = "siwang";

	private string dicAnimationDieMonster_b = "siwang";

	private Dictionary<int, string> dicAnimationFly = new Dictionary<int, string>(3)
	{
		{ 1, "daditu/yubei_1_z" },
		{ 2, "daditu/tiao_2_z" },
		{ 3, "daditu/luodi_3_z" }
	};

	private Dictionary<int, string> dicAnimationFlyBack = new Dictionary<int, string>(3)
	{
		{ 1, "daditu/yubei_1_b" },
		{ 2, "daditu/tiao_2_b" },
		{ 3, "daditu/luodi_3_b" }
	};

	private WeaponType weaponType = WeaponType.拳;

	[SerializeField]
	private SkeletonAnimation[] skeletonAnimation;

	private Renderer[] renderers;

	private Spine.AnimationState.TrackEntryDelegate preOnComplete;

	private int layerDefalut;

	private Vector3 defaultScaleShadow;

	private MyDirection myDirction = MyDirection.Left;

	private MakeNpcData m_myData;

	public NpcStandStyle m_myStandStyle = NpcStandStyle.Stand_Left;

	private Skeleton m_skeletonXiaoHai;

	private SkeletonData m_skeletonDataXiaoHai;

	private BoxCollider boxCollider;

	private bool noStand;

	private string m_upAnimationName = "";

	private int m_upPlane;

	private bool m_nameShow = true;

	private int touchId;

	private string _guid;

	private Transform scaleTran;

	public bool isOnView = true;

	public bool fixedStandStyle;

	private SkeletonAnimation spineAnim;

	private NpcAvatarControl avatar;

	private SkeletonAnimationFixedTimestep animUpdateHandler;

	private BoneFollower[] allSpineBoneFollower;

	private SkeletonAnimationFixedTimestep[] allAnimUpdateHandler;

	private NpcEntityRoleType npcType = NpcEntityRoleType.NpcEntityRoleType_Female;

	private bool KeepSipneAnimRenderer;

	private bool KeepSipneAnimFullUpdate;

	private bool? isActiveState;

	private bool? isRendererEnable;

	public bool IsPlayIdle;

	public CaptorsData targetCaptorsData;

	private bool isGoOnPatroling;

	private List<Point> goOnPatrolPoint;

	private int targetIndex;

	private Action goOnPatrolStopEvent;

	private bool isAgainsting;

	private bool isFollowUping;

	private List<Point> againstPoint;

	private int followUpFram;

	private bool isTalking;

	private bool isFlying;

	private int flySpeed;

	private Action flyEndCallBack;

	private int runFrame;

	private bool? isCommonSeriesAnmationState;

	private bool? b_isMyShowState;

	private bool? touState;

	public Point m_currentPoint = new Point(-1, -1);

	public Point m_toPoint = new Point(-1, -1);

	public Vector3 m_targetPos;

	public Vector3 m_lastPos;

	public Vector3 m_speedPos;

	public bool isMoving;

	public bool IsSit;

	private Tweener tweener_moveOffset;

	public bool StandStyleInited;

	private List<NpcEntity> tileNpcEntitys;

	private Dictionary<NpcStandStyle, NpcEntity> npcStandDic = new Dictionary<NpcStandStyle, NpcEntity>();

	private List<NpcEntity> MidNpcEntity = new List<NpcEntity>();

	public string guid
	{
		get
		{
			return _guid;
		}
		set
		{
			if (_guid == null)
			{
				_guid = value;
			}
		}
	}

	public bool IsMotionPaused => npcData.IsMotionPaused;

	public NPCData npcData => GetData().MyData;

	public Action moveEndCallback { get; set; }

	public Action moveEndCallbackTask { get; set; }

	private void OnEnable()
	{
		EventSystem.Bind<Point>(EventName.OnPlayerSetPos, OnPlayerPointUpdate);
		EventSystem.Bind(EventName.OnCameraOrthographicSizeUpdate, OnCameraOrthographicSizeUpdate);
		EventSystem.Bind<bool>(EventName.WorldTimePause, OnWorldTimePause);
		EventSystem.Bind<NPCData>(EventName.UpDataAvatarShowSpine, OnUpDataAvatarShow);
		EventSystem.Bind<bool, AccelType>(EventName.TimeAccel, OnTimeAccel);
		EventSystem.Bind<NPCData>(EventName.OnNpcReName, OnNpcReName);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<bool>(EventName.WorldTimePause, OnWorldTimePause);
		EventSystem.UnBind<Point>(EventName.OnPlayerSetPos, OnPlayerPointUpdate);
		EventSystem.UnBind(EventName.OnCameraOrthographicSizeUpdate, OnCameraOrthographicSizeUpdate);
		EventSystem.UnBind<NPCData>(EventName.UpDataAvatarShowSpine, OnUpDataAvatarShow);
		EventSystem.UnBind<bool, AccelType>(EventName.TimeAccel, OnTimeAccel);
		EventSystem.UnBind<NPCData>(EventName.OnNpcReName, OnNpcReName);
	}

	private void OnUpDataAvatarShow(NPCData npc)
	{
		if (npc == m_myData.MyData)
		{
			int avatarValue = Singleton<CreateRoleDataManager>.Instance.GetAvatarValue(npc.avatarName, CreateRoleBodyDataStyle.Clothes);
			string text = ((npc.sex == 1) ? (110000 + avatarValue).ToString() : (210000 + avatarValue).ToString());
			avatar.SetCloths("yifu/" + text);
			avatar?.UpdateOutfit();
		}
	}

	private void OnWorldTimePause(bool pause)
	{
		if (IsMoving() && IsMotionPaused != pause && npcData.CanPauseMotion())
		{
			PauseMove(pause);
		}
	}

	private void OnPlayerPointUpdate(Point point)
	{
		UpdateRendererStateByDisToPlayer();
	}

	private void OnCameraOrthographicSizeUpdate()
	{
		UpdateRendererStateByDisToPlayer();
	}

	private void OnTimeAccel(bool isShow, AccelType type)
	{
		UpdateAnimUpdateDeltaTime();
	}

	private void UpdateAnimUpdateDeltaTime()
	{
		float targetCamSize = MapManager.Instance.TargetCamSize;
		if ((bool)animUpdateHandler)
		{
			if (Time.timeScale > 1f)
			{
				float t = (targetCamSize - MapManager.cameraSize_min) / (MapManager.cameraSize_max - MapManager.cameraSize_min);
				float b = GamePlaySingleton<WorldEvolutionControl>.Instance.npcSpineDeltaTime * Time.timeScale;
				animUpdateHandler.frameDeltaTime = Mathf.Lerp(GamePlaySingleton<WorldEvolutionControl>.Instance.npcSpineDeltaTime, b, t);
				animUpdateHandler.maxFrameSkip = 12;
			}
			else
			{
				animUpdateHandler.frameDeltaTime = GamePlaySingleton<WorldEvolutionControl>.Instance.npcSpineDeltaTime;
				animUpdateHandler.maxFrameSkip = 8;
			}
		}
	}

	private void UpdateRendererStateByDisToPlayer()
	{
		Point point = MapManager.Instance.Player.GetPoint();
		Point point2 = GetPoint();
		int num = Math.Abs(point.X - point2.X) + Math.Abs(point.Y - point2.Y);
		isOnView = num <= MapManager.Instance.ManhattanDisOnCurrCameraSize;
		bool flag = MapManager.IsCurrMapFogTile(point2);
		SetRendererEnable(isOnView && !flag);
	}

	private void Awake()
	{
		boxCollider = GetComponent<BoxCollider>() ?? base.gameObject.AddComponent<BoxCollider>();
		boxCollider.isTrigger = true;
		boxCollider.enabled = true;
	}

	private void OnDestroy()
	{
		Singleton<NpcManager>.Instance.OnNpcEnityRelease(this, null, guid);
		if (Singleton<GDataManager>.Instance.playerData != null && null != MapManager.Instance)
		{
			UpdateStandStyle(enter: false);
			if (!npcData.IsOnCaptivity())
			{
				Point point = GetPoint();
				Point? obj = MapManager.Instance.Player?.GetRealPoint();
				if (!(point == obj))
				{
					goto IL_008c;
				}
			}
			EventSystem.Fire(EventName.OnUpDataTouch);
		}
		goto IL_008c;
		IL_008c:
		moveEndCallbackTask?.Invoke();
		moveEndCallbackTask = null;
	}

	public void OnDie()
	{
		PlayAnimation("daditu/siwang_b2");
		SetDialog(isShow: false);
		Point point = m_toPoint;
		if (m_currentPoint == MapManager.Instance.Player.currentPoint || point.X < 0 || point.Y < 0)
		{
			point = m_currentPoint;
		}
		SetPoint(point);
		if (npcData.IsPartner())
		{
			Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npcData.id, inTeam: false, npcData, null, isJqInTeam: false, donotChangeLove: true);
		}
	}

	public Shader GetOutLineShader()
	{
		return outlineShader;
	}

	public Shader GetSpineShader()
	{
		return spineShader;
	}

	public void completeEvent(TrackEntry trackEntry)
	{
	}

	public void SetDialog(string content)
	{
		if (m_uiCanvas == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(content))
		{
			SetDialog(isShow: false);
			return;
		}
		SetDialog(isShow: true);
		SkeletonGraphic component = m_uiCanvas.transform.Find("Dialog").GetComponent<SkeletonGraphic>();
		if (!(component != null) || component.AnimationState.SetAnimation(0, content, loop: true) == null)
		{
			SetDialog(isShow: false);
		}
	}

	public void SetDialog(bool isShow)
	{
		if (m_uiCanvas != null)
		{
			m_uiCanvas.transform.Find("Dialog").gameObject.SetActive(isShow);
		}
	}

	public bool IsHuman()
	{
		NpcEntityRoleType roleType = (NpcEntityRoleType)m_myData.roleType;
		if (roleType != NpcEntityRoleType.NpcEntityRoleType_XiaoHai && roleType != NpcEntityRoleType.NpcEntityRoleType_Female)
		{
			return roleType == NpcEntityRoleType.NpcEntityRoleType_Male;
		}
		return true;
	}

	public void SetData(MakeNpcData data)
	{
		m_myData = data;
		int result = 0;
		if (data.roleType == 0)
		{
			AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(data.MyData.avatarName);
			data.roleType = ((avatarSavaData.m_sex != 1) ? 1 : 0);
		}
		npcType = (NpcEntityRoleType)data.roleType;
		switch (npcType)
		{
		case NpcEntityRoleType.NpcEntityRoleType_XiaoHai:
			spineAnim = m_spineXiaoHai;
			avatar = null;
			scaleTran = m_npcXiaoHa.transform;
			break;
		case NpcEntityRoleType.NpcEntityRoleType_Female:
			spineAnim = m_spineNpcFemale;
			avatar = m_npcAvatarFemale;
			scaleTran = m_npcFemale.transform;
			break;
		case NpcEntityRoleType.NpcEntityRoleType_Male:
			spineAnim = m_spineMale;
			avatar = m_npcAvatar;
			scaleTran = m_npcAvatar.transform;
			break;
		default:
			spineAnim = m_spineMonster;
			avatar = null;
			scaleTran = m_monster.transform;
			break;
		}
		if ((bool)spineAnim)
		{
			animUpdateHandler = spineAnim.GetComponent<SkeletonAnimationFixedTimestep>() ?? spineAnim.gameObject.AddComponent<SkeletonAnimationFixedTimestep>();
			animUpdateHandler.frameDeltaTime = GamePlaySingleton<WorldEvolutionControl>.Instance.npcSpineDeltaTime;
			animUpdateHandler.maxFrameSkip = 8;
			animUpdateHandler.enabled = true;
		}
		m_tagImage.gameObject.SetActive(value: true);
		UpdateTagIcon();
		foreach (KeyValuePair<int, long> item in Singleton<GDataManager>.Instance.playerData.SkillerNetwork)
		{
			m_tagSkillImage.gameObject.SetActive(item.Value == m_myData.MyData.id);
		}
		if (data.roleType >= 10000)
		{
			GameObject monsterObjByName = MonoSingleton<ResManager>.Instance.GetMonsterObjByName(data.roleType.ToString());
			if (monsterObjByName != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(monsterObjByName);
				gameObject.transform.SetParent(m_monster.transform, worldPositionStays: false);
				m_spineMonster = gameObject.GetComponent<SkeletonAnimation>();
				if (m_spineMonster != null)
				{
					m_spineMonster.AnimationState.Complete += completeEvent;
					m_monster.SetActive(value: true);
					FunTool.SetSkin(m_spineMonster.skeleton, m_spineMonster.skeleton.Data, GamePlaySingleton<BrothelManager>.Instance.dancingGirSkinName.ToStringList('_'));
				}
			}
		}
		else if (data.roleType >= 3)
		{
			GameObject monsterObjByName2 = MonoSingleton<ResManager>.Instance.GetMonsterObjByName(data.roleType.ToString());
			if (monsterObjByName2 != null)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(monsterObjByName2);
				gameObject2.transform.SetParent(m_monster.transform, worldPositionStays: false);
				gameObject2.transform.localPosition = new Vector3(0.04f, -0.18f, 0f);
				switch (data.roleType)
				{
				case 5:
					gameObject2.transform.localScale = new Vector3(0.05f, 0.05f, 1f);
					break;
				case 10:
				case 15:
					gameObject2.transform.localScale = new Vector3(0.14f, 0.14f, 1f);
					break;
				default:
					gameObject2.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
					break;
				}
				m_spineMonster = gameObject2.GetComponent<SkeletonAnimation>();
				if (m_spineMonster != null)
				{
					m_spineMonster.AnimationState.Complete += completeEvent;
					m_transShadow.localPosition = new Vector3(0.02f, -0.1f, 0f);
					m_transShadow.localScale = new Vector3(0.2f, 0.2f, 1f);
					m_monster.SetActive(value: true);
				}
			}
		}
		else
		{
			if (m_myData.MyData.avatarName == null)
			{
				return;
			}
			switch (data.roleType)
			{
			case 2:
				m_npcXiaoHa.SetActive(value: true);
				m_setRoleAvatar.SetData(m_myData.MyData.avatarName, RoleAvatarShowStrle.HeadFrame_5, -1, isMin: true);
				m_spineXiaoHai.AnimationState.Complete += completeEvent;
				m_transShadow.localPosition = new Vector3(0.015f, -0.1f, 0f);
				m_transShadow.localScale = new Vector3(0.1f, 0.1f, 0.1f);
				break;
			case 1:
			{
				m_npcFemale.SetActive(value: true);
				m_npcAvatarFemale.SetAvatar(m_myData.MyData.avatarName);
				m_setRoleAvatar.SetData(m_myData.MyData.avatarName, RoleAvatarShowStrle.HeadFrame_5, -1, isMin: true);
				AvatarSavaJsonData avatarSavaData3 = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(m_myData.MyData.avatarName);
				for (int j = 0; j < avatarSavaData3.m_avatarData.Count; j++)
				{
					CommonAvatarData commonAvatarData2 = new CommonAvatarData();
					commonAvatarData2.m_bodyIndex = avatarSavaData3.m_avatarData[j].m_style;
					int bodyIndex2 = commonAvatarData2.m_bodyIndex;
					commonAvatarData2.m_sex = avatarSavaData3.m_sex;
					int.TryParse(avatarSavaData3.m_avatarData[j].m_imageName, out result);
					if (bodyIndex2 == 9)
					{
						commonAvatarData2.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(avatarSavaData3.m_avatarData[j].m_style, result);
						m_npcAvatarFemale.SetCloths("yifu/" + commonAvatarData2.m_imageName);
						break;
					}
				}
				m_spineNpcFemale.AnimationState.Complete += completeEvent;
				break;
			}
			default:
			{
				m_npcAvatar.gameObject.SetActive(value: true);
				m_npcAvatar.SetAvatar(m_myData.MyData.avatarName);
				m_setRoleAvatar.SetData(m_myData.MyData.avatarName, RoleAvatarShowStrle.HeadFrame_5, -1, isMin: true);
				AvatarSavaJsonData avatarSavaData2 = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(m_myData.MyData.avatarName);
				for (int i = 0; i < avatarSavaData2.m_avatarData.Count; i++)
				{
					CommonAvatarData commonAvatarData = new CommonAvatarData();
					commonAvatarData.m_bodyIndex = avatarSavaData2.m_avatarData[i].m_style;
					int bodyIndex = commonAvatarData.m_bodyIndex;
					commonAvatarData.m_sex = avatarSavaData2.m_sex;
					int.TryParse(avatarSavaData2.m_avatarData[i].m_imageName, out result);
					if (bodyIndex == 9)
					{
						commonAvatarData.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(avatarSavaData2.m_avatarData[i].m_style, result);
						m_npcAvatar.SetCloths("yifu/" + commonAvatarData.m_imageName);
						break;
					}
				}
				m_spineMale.AnimationState.Complete += completeEvent;
				break;
			}
			}
		}
		InitData();
	}

	public void UpdateTagIcon()
	{
		string tagIcon = npcData.tagIcon;
		if (npcData.IsJuQing())
		{
			Singleton<GDataManager>.Instance.dicStoryNpc.TryGetValue(npcData.touchId, out var value);
			if (value != null && value.KeepSipneAnim == 1)
			{
				KeepSipneAnimRenderer = true;
			}
			if (value != null && !string.IsNullOrEmpty(value.tagIcon))
			{
				tagIcon = value.tagIcon;
			}
		}
		SetTagIcon(tagIcon);
	}

	public void SetTagIcon(string tagIcon)
	{
		if (!string.IsNullOrEmpty(tagIcon))
		{
			Singleton<GDataManager>.Instance.LoadIcon(m_tagImage, tagIcon);
			m_tagImage.enabled = true;
		}
		else
		{
			m_tagImage.enabled = false;
		}
	}

	public void SetToucId(int id)
	{
		touchId = id;
	}

	private void InitData()
	{
		renderers = new Renderer[skeletonAnimation.Length];
		for (int i = 0; i < skeletonAnimation.Length; i++)
		{
			renderers[i] = skeletonAnimation[i].GetComponent<Renderer>();
		}
		layerDefalut = renderers[0].sortingOrder;
		defaultScaleShadow = m_transShadow.localScale;
		switch (m_myData.roleType)
		{
		case 2:
			m_skeletonXiaoHai = m_spineXiaoHai.skeleton;
			m_skeletonDataXiaoHai = m_skeletonXiaoHai.Data;
			m_name.transform.localPosition = new Vector3(100f, 1600f, 0f);
			break;
		case 3:
			m_name.transform.localPosition = new Vector3(100f, 1200f, 0f);
			break;
		}
		SetSkinIndex("yifu/lanbaiyifu");
		SetWeaponType(m_myData.WeaponType);
		if (!string.IsNullOrEmpty(m_myData.chengHao))
		{
			SetChengHao(m_myData.chengHao);
		}
		InitMotion();
		SetDialog(m_myData.MyData.dialogName);
		base.transform.localScale = new Vector3(m_myData.scale, m_myData.scale, m_myData.scale);
		if (m_myData.npcId_createType.Contains("yw_"))
		{
			Dictionary<int, RefreshData> refreshData = Singleton<GDataManager>.Instance.m_refreshData;
			int roleType = m_myData.roleType;
			if ((uint)(roleType - 3) <= 1u)
			{
				m_jingying.transform.localPosition = new Vector3(-2500f, 2020f, 0f);
				m_boss.transform.localPosition = new Vector3(-2500f, 2020f, 0f);
			}
			else
			{
				m_jingying.transform.localPosition = new Vector3(-2500f, 4547f, 0f);
				m_boss.transform.localPosition = new Vector3(-2500f, 4547f, 0f);
			}
			if (refreshData.ContainsKey(m_myData.touchId))
			{
				if (refreshData[m_myData.touchId].lv == 1)
				{
					m_boss.SetActive(value: true);
				}
				else if (refreshData[m_myData.touchId].lv == 2)
				{
					m_jingying.SetActive(value: true);
				}
			}
		}
		ClickHandler handler = base.gameObject.AddComponent<ClickHandler>();
		TouchData touchData = Singleton<GDataManager>.Instance.GetTouchDataById(m_myData.touchId) ?? GetTouchData();
		touchData.npcGuId = guid;
		handler.touchData = touchData;
		handler.Name = touchData.name;
		ButtonExtension buttonExtension = ButtonExtension.Get(m_setRoleAvatar.transform.Find("Image"));
		GameObject obj_foucs = m_setRoleAvatar.transform.Find("foucs").gameObject;
		buttonExtension.RemoveAllEnter().AddEnter(delegate
		{
			handler.OnUIEnter();
			obj_foucs.SetActive(value: true);
		});
		buttonExtension.RemoveAllExit().AddExit(delegate
		{
			handler.OnUIExit();
			obj_foucs.SetActive(value: false);
		});
		buttonExtension.RemoveAllClick().AddClick(delegate
		{
			GameManager.Instance.FireClickHander(base.gameObject);
		});
		if (!m_uiCanvas)
		{
			return;
		}
		m_uiCanvas.worldCamera = Camera.main;
		int num = 3999;
		if (base.transform.parent.childCount > 1)
		{
			NpcEntity component = base.transform.parent.GetChild(base.transform.parent.childCount - 2).GetComponent<NpcEntity>();
			if ((bool)component)
			{
				num = component.m_uiCanvas.sortingOrder;
			}
		}
		m_uiCanvas.sortingOrder = num + 1;
	}

	public TouchData GetTouchData()
	{
		return new TouchData
		{
			id = m_myData.touchId,
			name = m_myData.MyData.name,
			avatarData = m_myData.MyData.avatarName,
			npcGuId = m_myData.MyData.guid,
			imageTile = m_myData.imageShow
		};
	}

	public void UpdateNameShow()
	{
		SetName(m_myData.MyData.name);
		if (!StringTool.IsContainsShiTi(m_myData.MyData.name))
		{
			return;
		}
		switch (m_myData.roleType)
		{
		case 2:
			PlayAnimation(m_spineXiaoHai, dicAnimationDieNpcXiaoHai_z);
			m_spineXiaoHai.transform.localPosition = new Vector3(-0.05f, -0.09f, 0f);
			return;
		case 1:
			PlayAnimation(m_spineNpcFemale, dicAnimationDieNpcFemale_b);
			m_npcAvatarFemale.SwDataShow();
			m_spineNpcFemale.transform.localPosition = new Vector3(0.2f, -0.09f, 0f);
			return;
		case 0:
			PlayAnimation(m_spineMale, dicAnimationDieNpcMale_b);
			m_npcAvatar.SwDataShow();
			m_spineMale.transform.localPosition = new Vector3(0.2f, -0.09f, 0f);
			return;
		}
		if (!(m_spineMonster == null))
		{
			PlayAnimation(m_spineMonster, dicAnimationDieMonster_b);
			m_spineMonster.transform.localPosition = new Vector3(0.2f, -0.09f, 0f);
		}
	}

	private void OnNpcReName(NPCData npcData)
	{
		if (npcData == m_myData.MyData)
		{
			SetName(m_myData.MyData.name);
		}
	}

	public void CheckOnIdle()
	{
		if (!CheckSeat())
		{
			if (!string.IsNullOrEmpty(npcData.animationName))
			{
				PlayAnimation(npcData.animationName, loop: true);
			}
			else if (!isMoving)
			{
				PlayIdle();
			}
		}
	}

	public int GetMySpineLayer()
	{
		return m_myData.roleType switch
		{
			2 => m_spineXiaoHai.GetComponent<Renderer>().sortingOrder, 
			1 => m_spineNpcFemale.GetComponent<Renderer>().sortingOrder, 
			0 => m_spineMale.GetComponent<Renderer>().sortingOrder, 
			_ => m_spineMonster.GetComponent<Renderer>().sortingOrder, 
		};
	}

	public void SetWeaponType(WeaponType _weaponType)
	{
		weaponType = _weaponType;
	}

	public MakeNpcData GetData()
	{
		return m_myData;
	}

	private string GetRunAnimName()
	{
		string text = null;
		return m_myData.roleType switch
		{
			2 => IsMoveType_Run() ? dicAnimationRunXiaoHai : "walk_z", 
			1 => IsMoveType_Run() ? dicAnimationRunNpcFemale : "daditu/zoulu_z", 
			0 => IsMoveType_Run() ? "daditu/paobu_z" : "daditu/zoulu_z", 
			_ => dicAnimationRunMonster, 
		};
	}

	private string GetRunAnimNameBack()
	{
		string text = null;
		return m_myData.roleType switch
		{
			2 => IsMoveType_Run() ? dicAnimationRunBackXiaoHai : "walk_b", 
			1 => IsMoveType_Run() ? dicAnimationRunBackNpcFemale : "daditu/zoulu_b", 
			0 => IsMoveType_Run() ? "daditu/paobu_b" : "daditu/zoulu_b", 
			_ => dicAnimationRunBackMonster, 
		};
	}

	private string GetIdleAnimName()
	{
		string value = null;
		switch (m_myData.roleType)
		{
		case 2:
			value = dicAnimationIdleXiaoHai;
			break;
		case 1:
			value = dicAnimationIdleNpcFemale;
			break;
		case 0:
			dicAnimationIdle.TryGetValue(weaponType, out value);
			if (value == null)
			{
				value = dicAnimationIdle[WeaponType.拳];
			}
			break;
		default:
			value = dicAnimationIdleMonster;
			break;
		}
		return value;
	}

	public void SetNpcPtDaiji(bool b)
	{
		usderPtDaiji = b;
		CheckOnIdle();
	}

	private string GetRandomIdleAnim(bool isBack = false)
	{
		if (usderPtDaiji || (npcData.IsSuiJi() && npcData.IsPartner()) || IsMotionPaused)
		{
			if (!isBack)
			{
				return GetIdleAnimName();
			}
			return GetIdleAnimNameBack();
		}
		if (GetData().MyData.touchId != 0)
		{
			foreach (KeyValuePair<int, NpcSingleIdleAnimData> item in Singleton<GDataManager>.Instance.dicNpcSingleIdleAnim)
			{
				if (item.Key == GetData().MyData.touchId)
				{
					if (!isBack)
					{
						return item.Value.animF;
					}
					return item.Value.animB;
				}
			}
		}
		Dictionary<int, NpcIdleAnimData> dicNpcIdleAnim = Singleton<GDataManager>.Instance.dicNpcIdleAnim;
		NpcIdleAnimData value = dicNpcIdleAnim.ElementAt(UnityEngine.Random.Range(0, dicNpcIdleAnim.Count)).Value;
		if (!isBack)
		{
			if ((string.IsNullOrEmpty(value.limit) || !value.limit.Contains(GetData().MyData.touchId.ToString())) && (m_myData.roleType == 1 || m_myData.roleType == 0))
			{
				return value.animF;
			}
			return GetIdleAnimName();
		}
		if ((string.IsNullOrEmpty(value.limit) || value.limit.Contains(GetData().MyData.touchId.ToString())) && (m_myData.roleType == 1 || m_myData.roleType == 0))
		{
			return value.animB;
		}
		return GetIdleAnimNameBack();
	}

	private string GetIdleAnimNameBack()
	{
		string value = null;
		switch (m_myData.roleType)
		{
		case 2:
			value = dicAnimationIdleBackXiaoHai;
			break;
		case 1:
			value = dicAnimationIdleBackNpcFemale;
			break;
		case 0:
			dicAnimationIdleBack.TryGetValue(weaponType, out value);
			if (value == null)
			{
				value = dicAnimationIdleBack[WeaponType.拳];
			}
			break;
		default:
			value = dicAnimationIdleBackMonster;
			break;
		}
		return value;
	}

	public void SetSkinIndex(string name)
	{
		int roleType = m_myData.roleType;
		if (roleType == 1 || roleType != 2)
		{
			return;
		}
		AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(m_myData.MyData.avatarName);
		string skinName = "";
		string skinName2 = "";
		for (int i = 0; i < avatarSavaData.m_avatarData.Count; i++)
		{
			if (avatarSavaData.m_avatarData[i].m_style == 1)
			{
				skinName2 = "faxing/1020" + avatarSavaData.m_avatarData[i].m_imageName;
			}
			else if (avatarSavaData.m_avatarData[i].m_style == 9)
			{
				skinName = "yifu/1100" + avatarSavaData.m_avatarData[i].m_imageName;
			}
		}
		Skin skin = new Skin(skinName2);
		if (m_skeletonDataXiaoHai.FindSkin(skinName2) != null)
		{
			skin.AddSkin(m_skeletonDataXiaoHai.FindSkin(skinName2));
		}
		else
		{
			skin.AddSkin(m_skeletonDataXiaoHai.FindSkin("faxing/102017"));
		}
		if (m_skeletonDataXiaoHai.FindSkin(skinName) != null)
		{
			skin.AddSkin(m_skeletonDataXiaoHai.FindSkin(skinName));
		}
		else
		{
			skin.AddSkin(m_skeletonDataXiaoHai.FindSkin("yifu/110017"));
		}
		m_skeletonXiaoHai.SetSkin(skin);
	}

	public void SetLayer(int layer)
	{
		for (int i = 0; i < renderers.Length; i++)
		{
			renderers[i].sortingOrder = layer;
		}
		if (m_spineMonster != null)
		{
			m_spineMonster.GetComponent<Renderer>().sortingOrder = layer;
		}
		if (targetCaptorsData != null)
		{
			m_imgAgainst.GetComponent<Renderer>().sortingOrder = 8;
		}
	}

	public void SetActive(bool active)
	{
		if (isActiveState == active)
		{
			return;
		}
		isActiveState = active;
		if (!(base.gameObject == null))
		{
			base.gameObject.SetActive(active);
			if (active)
			{
				UpdateTouState();
			}
		}
	}

	public bool IsActive()
	{
		return isActiveState ?? true;
	}

	public void SetRendererEnable(bool isShow)
	{
		bool flag = isShow && isShow != isRendererEnable;
		if (isRendererEnable == isShow)
		{
			return;
		}
		isRendererEnable = isShow;
		if (!KeepSipneAnimRenderer)
		{
			if (allAnimUpdateHandler == null)
			{
				allAnimUpdateHandler = base.gameObject.GetComponentsInChildren<SkeletonAnimationFixedTimestep>(includeInactive: true);
			}
			SkeletonAnimationFixedTimestep[] array = allAnimUpdateHandler;
			foreach (SkeletonAnimationFixedTimestep skeletonAnimationFixedTimestep in array)
			{
				if (skeletonAnimationFixedTimestep != null)
				{
					skeletonAnimationFixedTimestep.enabled = isShow;
					if (!isShow && skeletonAnimationFixedTimestep.skeletonAnimation != null)
					{
						skeletonAnimationFixedTimestep.skeletonAnimation.enabled = false;
					}
				}
			}
			if (allSpineBoneFollower == null)
			{
				allSpineBoneFollower = base.gameObject.GetComponentsInChildren<BoneFollower>(includeInactive: true);
			}
			BoneFollower[] array2 = allSpineBoneFollower;
			foreach (BoneFollower boneFollower in array2)
			{
				if (boneFollower != null)
				{
					boneFollower.enabled = isShow;
				}
			}
		}
		if (renderers != null)
		{
			Renderer[] array3 = renderers;
			foreach (Renderer renderer in array3)
			{
				if (renderer != null)
				{
					renderer.enabled = isShow;
				}
			}
		}
		if ((bool)m_uiCanvas)
		{
			m_uiCanvas.enabled = isShow;
		}
		avatar?.SetRendererEnable(isShow);
		m_transShadow.gameObject.SetActive(isShow);
		m_name.gameObject.SetActive(isShow);
		if (flag)
		{
			UpdateStandStyle(enter: true);
		}
	}

	public bool IsRendererEnable()
	{
		return isRendererEnable != false;
	}

	public void SetName(string name)
	{
		string entityExtraNameDesc = npcData.GetEntityExtraNameDesc();
		string text = (string.IsNullOrEmpty(entityExtraNameDesc) ? name : (entityExtraNameDesc + "\n" + name));
		m_name.text = text;
		UnityEngine.Color color = (npcData.IsAlive() ? UnityEngine.Color.white : UnityEngine.Color.gray);
		m_name.color = color;
	}

	public void SetNameActivate(bool show)
	{
		if (!(m_name == null))
		{
			m_nameShow = show;
			m_name.gameObject.SetActive(show);
			if (!string.IsNullOrEmpty(m_myData.MyData.dialogName))
			{
				SetDialog(show);
			}
		}
	}

	public void SetChengHao(string name)
	{
		m_chengHao.text = name;
		m_chengHao.gameObject.SetActive(value: true);
	}

	public void SetDirction(MyDirection direction)
	{
		myDirction = direction;
	}

	public void PlayIdle()
	{
		if (this == null || !GetData().MyData.IsAlive())
		{
			return;
		}
		IsSit = false;
		IsPlayIdle = true;
		m_transShadow.gameObject.SetActive(value: true);
		string text = null;
		Vector3 localScale = base.transform.localScale;
		switch (myDirction)
		{
		case MyDirection.Up:
			text = GetRandomIdleAnim(isBack: true);
			break;
		case MyDirection.Left:
			text = GetRandomIdleAnim(isBack: true);
			break;
		case MyDirection.Right:
			text = GetRandomIdleAnim();
			break;
		case MyDirection.Down:
			text = GetRandomIdleAnim();
			break;
		}
		float jqNpcDefaulAnimFlipX = Singleton<NpcDataManager>.Instance.GetJqNpcDefaulAnimFlipX(npcData.touchId);
		if (jqNpcDefaulAnimFlipX != 0f)
		{
			localScale.x *= jqNpcDefaulAnimFlipX;
			scaleTran.localScale = localScale;
		}
		switch (m_myData.roleType)
		{
		case 2:
			PlayAnimation(m_spineXiaoHai, text, loop: true);
			return;
		case 1:
			PlayAnimation(m_spineNpcFemale, text, loop: true);
			return;
		case 0:
			PlayAnimation(m_spineMale, text, loop: true);
			return;
		}
		if (!(m_spineMonster == null))
		{
			if (m_spineMonster.state.GetAnimation(text) != null)
			{
				PlayAnimation(m_spineMonster, text, loop: true);
			}
			else
			{
				PlayAnimation(m_spineMonster, "zhandoudaiji", loop: true);
			}
		}
	}

	public void PlayAnimation(string anim, bool loop = false)
	{
		if (anim == null || !(anim != string.Empty))
		{
			return;
		}
		switch (m_myData.roleType)
		{
		case 2:
			PlayAnimation(m_spineXiaoHai, anim, loop);
			return;
		case 1:
			PlayAnimation(m_spineNpcFemale, anim, loop);
			return;
		case 0:
			PlayAnimation(m_spineMale, anim, loop);
			return;
		}
		if (!(m_spineMonster == null))
		{
			PlayAnimation(m_spineMonster, anim, loop);
		}
	}

	public void PlayAnimation(SkeletonAnimation skeletonAnimation, string anim, bool loop = false, Action onComplete = null, float timeScale = 1f)
	{
		if (!string.IsNullOrEmpty(anim) && !(anim == m_upAnimationName))
		{
			if (preOnComplete != null)
			{
				skeletonAnimation.AnimationState.Complete -= preOnComplete;
				preOnComplete = null;
			}
			preOnComplete = delegate
			{
				skeletonAnimation.AnimationState.Complete -= preOnComplete;
				preOnComplete = null;
				onComplete?.Invoke();
			};
			skeletonAnimation.AnimationState.Complete += preOnComplete;
			skeletonAnimation.timeScale = timeScale;
			skeletonAnimation.loop = loop;
			skeletonAnimation.AnimationName = anim;
			UpdateMode updateMode = UpdateMode.Nothing;
			if (KeepSipneAnimFullUpdate)
			{
				updateMode = spineAnim.UpdateMode;
				spineAnim.UpdateMode = UpdateMode.FullUpdate;
			}
			if (KeepSipneAnimFullUpdate || m_upAnimationName == "daditu/30002" || m_upAnimationName.Contains("zuo_", StringComparison.Ordinal))
			{
				skeletonAnimation.Update(skeletonAnimation.AnimationState.GetCurrent(0).MixDuration * 1f);
			}
			skeletonAnimation.Update(0f);
			if (KeepSipneAnimFullUpdate)
			{
				spineAnim.UpdateMode = updateMode;
			}
			m_upAnimationName = anim;
		}
	}

	public void StartGoOnPatrol(CaptorsData captorsData)
	{
		if (goOnPatrolPoint == null)
		{
			goOnPatrolPoint = new List<Point>();
		}
		goOnPatrolPoint.Clear();
		goOnPatrolPoint = GamePlaySingleton<CaptorsManager>.Instance.GetGoOnPatrolData(captorsData.goOnPatrolID).gotoLinePoint.Values.ToList();
		targetCaptorsData = captorsData;
		targetIndex = 0;
		CheckGoOnPatrolPath(goOnPatrolPoint[0]);
	}

	public void ContinueGoOnPatrolPath()
	{
		if (goOnPatrolPoint != null)
		{
			CheckGoOnPatrolPath(goOnPatrolPoint[targetIndex]);
		}
	}

	private void CheckGoOnPatrolPath(Point point)
	{
		isAgainsting = true;
		MoveTo(MapManager.Instance.GetCurrMapId(), point);
	}

	private void EndGoOnPatrol()
	{
		isAgainsting = false;
		isFollowUping = true;
		StopMove();
	}

	private bool CheckPlayerContainsAgainstScope()
	{
		if (targetCaptorsData == null)
		{
			return false;
		}
		if (MapManager.Instance != null && MapManager.Instance.Player.IsOnInDoor())
		{
			return false;
		}
		if (GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask)
		{
			return false;
		}
		if (GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty)
		{
			return false;
		}
		return FindPlayerScope(targetCaptorsData.againstPoint);
	}

	private bool CheckPlayerContainsFollowUpScope()
	{
		if (targetCaptorsData == null)
		{
			return false;
		}
		if (MapManager.Instance != null && MapManager.Instance.Player.IsOnInDoor())
		{
			return false;
		}
		return FindPlayerScope(targetCaptorsData.followUpPoint);
	}

	private bool FindPlayerScope(int point)
	{
		Point point2 = new Point(Singleton<GDataManager>.Instance.playerData.posX, Singleton<GDataManager>.Instance.playerData.posY);
		if (Math.Abs(point2.X - m_currentPoint.X) <= point || Math.Abs(m_currentPoint.X - point2.X) <= point)
		{
			if (Math.Abs(point2.Y - m_currentPoint.Y) > point)
			{
				return Math.Abs(m_currentPoint.Y - point2.Y) <= point;
			}
			return true;
		}
		return false;
	}

	private void CalculateScope(int point)
	{
		for (int i = 0; i <= point; i++)
		{
			for (int j = 0; j <= point; j++)
			{
				Point item = new Point(m_currentPoint.X + i, m_currentPoint.Y + j);
				againstPoint.Add(item);
				Point item2 = new Point(m_currentPoint.X + i, m_currentPoint.Y - j);
				againstPoint.Add(item2);
				Point item3 = new Point(m_currentPoint.X - i, m_currentPoint.Y + j);
				againstPoint.Add(item3);
				Point item4 = new Point(m_currentPoint.X - i, m_currentPoint.Y - j);
				againstPoint.Add(item4);
			}
		}
	}

	private void StartUseLightWork(Action callBack = null)
	{
		Point playerPoint = new Point(Singleton<GDataManager>.Instance.playerData.posX, Singleton<GDataManager>.Instance.playerData.posY);
		PlayFlyStart(playerPoint, callBack);
	}

	public void PlayFlyStart(Point playerPoint, Action callBack = null)
	{
		KeepSipneAnimFullUpdate = spineAnim != null;
		isMoving = false;
		UpdateStandStyle(enter: false);
		int num = 0;
		m_transShadow.localScale = defaultScaleShadow * 0.5f;
		flyEndCallBack = callBack;
		num = ((m_currentPoint.X != playerPoint.X) ? Math.Abs(playerPoint.X - m_currentPoint.X) : Math.Abs(playerPoint.Y - m_currentPoint.Y));
		m_toPoint = playerPoint;
		runFrame = 0;
		if (num >= 4)
		{
			flySpeed = 18;
		}
		else
		{
			if (m_myData.roleType == 1)
			{
				m_spineNpcFemale.timeScale = 1f;
			}
			else
			{
				m_spineMale.timeScale = 1f;
			}
			flySpeed = 14;
		}
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(playerPoint);
		if (tileView != null)
		{
			myDirction = m_currentPoint.GetDirction2(playerPoint, myDirction);
			Vector3 postion = tileView.Postion;
			m_speedPos = (postion - base.transform.position) / flySpeed;
			Vector3 localScale = m_npcAvatar.transform.localScale;
			SetFlyAnimation(myDirction, localScale);
		}
	}

	private void PlayFlyEnd()
	{
		KeepSipneAnimFullUpdate = false;
		m_transShadow.localScale = defaultScaleShadow;
		isFlying = false;
		if (m_myData.roleType == 1)
		{
			m_spineNpcFemale.timeScale = 1f;
		}
		else
		{
			m_spineMale.timeScale = 1f;
		}
		string text = null;
		Vector3 localScale = m_npcAvatar.transform.localScale;
		switch (myDirction)
		{
		case MyDirection.Up:
			if (m_myData.roleType == 1)
			{
				text = dicAnimationFlyBack[3];
				PlayAnimation(m_spineNpcFemale, text, loop: false, delegate
				{
					PlayIdle();
				});
				m_npcAvatarFemale.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			else
			{
				text = dicAnimationFlyBack[3];
				PlayAnimation(m_spineMale, text, loop: false, delegate
				{
					PlayIdle();
				});
				m_npcAvatar.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			break;
		case MyDirection.Left:
			if (m_myData.roleType == 1)
			{
				text = dicAnimationFlyBack[3];
				PlayAnimation(m_spineNpcFemale, text, loop: false, delegate
				{
					PlayIdle();
				});
				m_npcAvatarFemale.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			else
			{
				text = dicAnimationFlyBack[3];
				PlayAnimation(m_spineMale, text, loop: false, delegate
				{
					PlayIdle();
				});
				m_npcAvatar.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			break;
		case MyDirection.Right:
			if (m_myData.roleType == 1)
			{
				text = dicAnimationFly[3];
				PlayAnimation(m_spineNpcFemale, text, loop: false, delegate
				{
					PlayIdle();
				});
				m_npcAvatarFemale.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			else
			{
				text = dicAnimationFly[3];
				PlayAnimation(m_spineMale, text, loop: false, delegate
				{
					PlayIdle();
				});
				m_npcAvatar.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			break;
		case MyDirection.Down:
			if (m_myData.roleType == 1)
			{
				text = dicAnimationFly[3];
				PlayAnimation(m_spineNpcFemale, text, loop: false, delegate
				{
					PlayIdle();
				});
				m_npcAvatarFemale.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			else
			{
				text = dicAnimationFly[3];
				PlayAnimation(m_spineMale, text, loop: false, delegate
				{
					PlayIdle();
				});
				m_npcAvatar.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			break;
		}
	}

	private void SetFlyAnimation(MyDirection myDirection, Vector3 localScale)
	{
		string anim;
		switch (myDirection)
		{
		case MyDirection.Up:
			if (m_myData.roleType == 1)
			{
				anim = dicAnimationFlyBack[1];
				PlayAnimation(m_spineNpcFemale, anim, loop: false, delegate
				{
					isFlying = true;
					anim = dicAnimationFlyBack[2];
					PlayAnimation(m_spineNpcFemale, anim, loop: true);
				});
				m_npcAvatarFemale.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			else
			{
				anim = dicAnimationFlyBack[1];
				PlayAnimation(m_spineMale, anim, loop: false, delegate
				{
					isFlying = true;
					anim = dicAnimationFlyBack[2];
					PlayAnimation(m_spineMale, anim, loop: true);
				});
				m_npcAvatar.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			break;
		case MyDirection.Left:
			if (m_myData.roleType == 1)
			{
				anim = dicAnimationFlyBack[1];
				PlayAnimation(m_spineNpcFemale, anim, loop: false, delegate
				{
					isFlying = true;
					anim = dicAnimationFlyBack[2];
					PlayAnimation(m_spineNpcFemale, anim, loop: true);
				});
				m_npcAvatarFemale.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			else
			{
				anim = dicAnimationFlyBack[1];
				PlayAnimation(m_spineMale, anim, loop: false, delegate
				{
					isFlying = true;
					anim = dicAnimationFlyBack[2];
					PlayAnimation(m_spineMale, anim, loop: true);
				});
				m_npcAvatar.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			break;
		case MyDirection.Right:
			if (m_myData.roleType == 1)
			{
				anim = dicAnimationFly[1];
				PlayAnimation(m_spineNpcFemale, anim, loop: false, delegate
				{
					isFlying = true;
					anim = dicAnimationFly[2];
					PlayAnimation(m_spineNpcFemale, anim, loop: true);
				});
				m_npcAvatarFemale.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			else
			{
				anim = dicAnimationFly[1];
				PlayAnimation(m_spineMale, anim, loop: false, delegate
				{
					isFlying = true;
					anim = dicAnimationFly[2];
					PlayAnimation(m_spineMale, anim, loop: true);
				});
				m_npcAvatar.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			break;
		case MyDirection.Down:
			if (m_myData.roleType == 1)
			{
				anim = dicAnimationFly[1];
				PlayAnimation(m_spineNpcFemale, anim, loop: false, delegate
				{
					isFlying = true;
					anim = dicAnimationFly[2];
					PlayAnimation(m_spineNpcFemale, anim, loop: true);
				});
				m_npcAvatarFemale.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			else
			{
				anim = dicAnimationFly[1];
				PlayAnimation(m_spineMale, anim, loop: false, delegate
				{
					isFlying = true;
					anim = dicAnimationFly[2];
					PlayAnimation(m_spineMale, anim, loop: true);
				});
				m_npcAvatar.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
			}
			break;
		}
	}

	private int GetDialogID()
	{
		int arrestNum = Singleton<GDataManager>.Instance.playerData.ArrestNum;
		List<ArrestData> list = Singleton<GDataManager>.Instance.dicArrestConfig.Values.ToList();
		if (list.Count == 0)
		{
			return 300;
		}
		int maxLevel = list.Count;
		ArrestData arrestData = list.Find((ArrestData data) => data.ArrestLevel == maxLevel);
		if (arrestNum >= arrestData.ArrestNum.ToIntList()[0])
		{
			return arrestData.DialogID;
		}
		for (int num = 0; num < list.Count; num++)
		{
			List<int> list2 = list[num].ArrestNum.ToIntList();
			if (arrestNum >= list2[0] && arrestNum <= list2[1])
			{
				return list[num].DialogID;
			}
		}
		return 300;
	}

	private void FixedUpdate()
	{
		if (!npcData.isEvolutMotion && (GamePlaySingleton<WorldEvolutionManager>.Instance.IsRunWorldTime() || !npcData.CanPauseMotion()))
		{
			npcData.Evolut();
		}
		if (isFlying && (GamePlaySingleton<WorldEvolutionManager>.Instance.IsRunWorldTime() || !npcData.CanPauseMotion()))
		{
			runFrame++;
			base.transform.position += m_speedPos;
			if (runFrame >= flySpeed)
			{
				runFrame = 0;
				PlayFlyEnd();
				OnReachTile(m_toPoint);
				flyEndCallBack?.Invoke();
			}
		}
		if (targetCaptorsData == null || !GamePlaySingleton<WorldEvolutionManager>.Instance.IsRunWorldTime() || !targetCaptorsData.isCatch)
		{
			return;
		}
		if (isAgainsting)
		{
			if (GetDialogID() == 300)
			{
				return;
			}
			if (CheckPlayerContainsAgainstScope())
			{
				EndGoOnPatrol();
			}
		}
		if (isFollowUping)
		{
			followUpFram++;
			if (followUpFram == 3)
			{
				followUpFram = 0;
				if (GetDialogID() == 300)
				{
					isFollowUping = false;
					ContinueGoOnPatrolPath();
					return;
				}
				if (CheckPlayerContainsFollowUpScope())
				{
					isFollowUping = false;
					StartUseLightWork(FlyEndCallBack);
				}
				else
				{
					isFollowUping = false;
					ContinueGoOnPatrolPath();
				}
			}
		}
		if (!isTalking)
		{
			return;
		}
		if (GetDialogID() == 300)
		{
			isTalking = false;
			ContinueGoOnPatrolPath();
			return;
		}
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (!uI.GetIsTalkIng())
		{
			isTalking = false;
			if (targetCaptorsData.type == 1 && !targetCaptorsData.npcData.IsCapture())
			{
				uI.m_npcTalk.SetUiData(m_myData.MyData, this, isYeWaiBoss: false, captors: true);
				uI.m_npcTalk.ShowNpcDialog(GetDialogID());
			}
			else
			{
				GamePlaySingleton<CaptorsManager>.Instance.ArrestEndEvent?.Invoke(targetCaptorsData);
			}
		}
	}

	private async void FlyEndCallBack()
	{
		await UniTask.Delay(TimeSpan.FromSeconds(0.10000000149011612));
		isTalking = true;
	}

	public void SetRoleLayer()
	{
		if (!(MapManager.Instance != null) || !(MapManager.Instance.curretMapView != null))
		{
			return;
		}
		Point currentPoint = m_currentPoint;
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(currentPoint);
		if (tileView != null)
		{
			int num = ((tileView.tile.PLayer > 0) ? tileView.tile.PLayer : layerDefalut);
			int num2 = 0;
			num2 = m_myStandStyle switch
			{
				NpcStandStyle.Stand_Down => 2, 
				NpcStandStyle.Stand_Left => 0, 
				NpcStandStyle.Stand_Right => 0, 
				_ => 0, 
			};
			if (num + num2 != m_upPlane)
			{
				SetHairLayer(num + num2 + 2);
				SetLayer(num + num2);
				m_upPlane = num + num2;
			}
		}
	}

	private void SetHairLayer(int layer)
	{
		switch (m_myData.roleType)
		{
		case 1:
			m_npcFemale.GetComponent<NpcAvatarControl>().SetRoleLayer(layer);
			break;
		case 0:
			m_npcAvatar.GetComponent<NpcAvatarControl>().SetRoleLayer(layer);
			break;
		}
	}

	private bool CheckSeat()
	{
		if (npcData.seatId != 0)
		{
			MapManager.Instance.RemoveSeatOccupy(npcData.seatId);
			npcData.seatId = 0;
		}
		if (!npcData.IsAlive())
		{
			return false;
		}
		int mapId = MapManager.Instance.GetCurrMapId();
		Dictionary<int, SitData> dicSit = Singleton<GDataManager>.Instance.dicSit;
		if (dicSit == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, SitData> sit in dicSit)
		{
			if (mapId == sit.Value.mapId && m_currentPoint == FunTool.GetPoint(sit.Value.point) && MapManager.Instance.CheckSeatOccupy(sit.Value.seatId))
			{
				SitOffsetData sitOffsetData = Singleton<GDataManager>.Instance.dicSitOffset.FirstOrDefault((KeyValuePair<int, SitOffsetData> d) => d.Value.mapId == mapId && d.Value.dir == sit.Value.dir).Value;
				if (sitOffsetData == null)
				{
					sitOffsetData = Singleton<GDataManager>.Instance.dicSitOffset[1];
				}
				npcData.seatId = sit.Value.seatId;
				PlaySit((MyDirection)sit.Value.dir, sitOffsetData.anim);
				TileView tileView = MapManager.Instance.curretMapView.GetTileView(FunTool.GetPoint(sit.Value.point));
				SitOffset(sitOffsetData, tileView.Postion);
				return true;
			}
		}
		return false;
	}

	private void SitOffset(SitOffsetData data, Vector3 target)
	{
		if (!(this == null))
		{
			if (data == null)
			{
				data = Singleton<GDataManager>.Instance.dicSitOffset[1];
			}
			m_name.GetComponent<RectTransform>().anchoredPosition = new Vector2(data.nameX, data.nameY);
			m_uiCanvas.transform.Find("Dialog").GetComponent<RectTransform>().anchoredPosition = new Vector2(data.dialogX, data.dialogY);
			m_npcAvatar.transform.Find("BattleMale/OutLine/outline").localPosition = new Vector2(data.apertureX, data.apertureY);
			m_npcAvatarFemale.transform.Find("BattleFemale/OutLine/outline").localPosition = new Vector2(data.apertureX, data.apertureY);
			m_transShadow.gameObject.SetActive(data.id == 1);
			Vector3 vector = new Vector3(data.offsetX, data.offsetY, 0f);
			base.transform.position = target + vector;
		}
	}

	public void PlaySit(MyDirection dir, string anim)
	{
		if (!isMoving)
		{
			IsSit = true;
			SetActive(active: true);
			switch (dir)
			{
			case MyDirection.Up:
				m_npcAvatar.transform.localScale = new Vector3(1f, 1f, 1f);
				m_npcAvatarFemale.transform.localScale = new Vector3(1f, 1f, 1f);
				break;
			case MyDirection.Left:
				m_npcAvatar.transform.localScale = new Vector3(-1f, 1f, 1f);
				m_npcAvatarFemale.transform.localScale = new Vector3(-1f, 1f, 1f);
				break;
			case MyDirection.Right:
				m_npcAvatar.transform.localScale = new Vector3(1f, 1f, 1f);
				m_npcAvatarFemale.transform.localScale = new Vector3(1f, 1f, 1f);
				break;
			case MyDirection.Down:
				m_npcAvatar.transform.localScale = new Vector3(-1f, 1f, 1f);
				m_npcAvatarFemale.transform.localScale = new Vector3(-1f, 1f, 1f);
				break;
			}
			switch (m_myData.roleType)
			{
			case 2:
				PlayAnimation(m_spineXiaoHai, anim, loop: true);
				break;
			case 1:
				PlayAnimation(m_spineNpcFemale, anim, loop: true);
				break;
			case 0:
				PlayAnimation(m_spineMale, anim, loop: true);
				break;
			default:
				PlayAnimation(m_spineMale, anim, loop: true);
				break;
			}
		}
	}

	public void PlayWalk(MyDirection dirction)
	{
		IsPlayIdle = false;
		SetActive(active: true);
		string text = null;
		myDirction = dirction;
		Vector3 localScale = base.transform.localScale;
		switch (dirction)
		{
		case MyDirection.Up:
			text = GetRunAnimNameBack();
			switch (m_myData.roleType)
			{
			case 2:
				PlayAnimation(m_spineXiaoHai, text, loop: true);
				m_npcXiaoHa.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z) * 0.18f;
				break;
			case 1:
				PlayAnimation(m_spineNpcFemale, text, loop: true);
				m_npcFemale.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
				break;
			case 0:
				PlayAnimation(m_spineMale, text, loop: true);
				m_npcAvatar.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
				break;
			default:
				if (!(m_spineMonster == null))
				{
					PlayAnimation(m_spineMonster, text, loop: true);
					m_monster.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
				}
				break;
			}
			break;
		case MyDirection.Left:
			text = GetRunAnimNameBack();
			switch (m_myData.roleType)
			{
			case 2:
				PlayAnimation(m_spineXiaoHai, text, loop: true);
				m_npcXiaoHa.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z) * 0.18f;
				break;
			case 1:
				PlayAnimation(m_spineNpcFemale, text, loop: true);
				m_npcFemale.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
				break;
			case 0:
				PlayAnimation(m_spineMale, text, loop: true);
				m_npcAvatar.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
				break;
			default:
				if (!(m_spineMonster == null))
				{
					PlayAnimation(m_spineMonster, text, loop: true);
					m_monster.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
				}
				break;
			}
			break;
		case MyDirection.Right:
			text = GetRunAnimName();
			switch (m_myData.roleType)
			{
			case 2:
				PlayAnimation(m_spineXiaoHai, text, loop: true);
				m_npcXiaoHa.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z) * 0.18f;
				break;
			case 1:
				PlayAnimation(m_spineNpcFemale, text, loop: true);
				m_npcFemale.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
				break;
			case 0:
				PlayAnimation(m_spineMale, text, loop: true);
				m_npcAvatar.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
				break;
			default:
				if (!(m_spineMonster == null))
				{
					PlayAnimation(m_spineMonster, text, loop: true);
					m_monster.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z);
				}
				break;
			}
			break;
		case MyDirection.Down:
			text = GetRunAnimName();
			switch (m_myData.roleType)
			{
			case 2:
				PlayAnimation(m_spineXiaoHai, text, loop: true);
				m_npcXiaoHa.transform.localScale = new Vector3(MathF.Abs(localScale.x), localScale.y, localScale.z) * 0.18f;
				break;
			case 1:
				PlayAnimation(m_spineNpcFemale, text, loop: true);
				m_npcFemale.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
				break;
			case 0:
				PlayAnimation(m_spineMale, text, loop: true);
				m_npcAvatar.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
				break;
			default:
				if (!(m_spineMonster == null))
				{
					PlayAnimation(m_spineMonster, text, loop: true);
					m_monster.transform.localScale = new Vector3(0f - MathF.Abs(localScale.x), localScale.y, localScale.z);
				}
				break;
			}
			break;
		}
	}

	public void SetCommonSeriesAnmation(bool show)
	{
		if (isCommonSeriesAnmationState == show || m_commonSeriesAnmationTou == null || m_commonSeriesAnmation == null)
		{
			return;
		}
		isCommonSeriesAnmationState = show;
		if (show)
		{
			if (m_setRoleAvatar.gameObject.activeSelf)
			{
				if (!m_commonSeriesAnmationTou.activeSelf)
				{
					m_commonSeriesAnmationTou.SetActive(value: true);
					m_commonSeriesAnmation.SetActive(value: false);
				}
			}
			else if (!m_commonSeriesAnmation.activeSelf)
			{
				m_commonSeriesAnmation.SetActive(value: true);
				m_commonSeriesAnmationTou.SetActive(value: false);
			}
		}
		else
		{
			m_commonSeriesAnmationTou.SetActive(value: false);
			m_commonSeriesAnmation.SetActive(value: false);
		}
	}

	public void SetMyShow(bool show)
	{
		if (b_isMyShowState != show || isActiveState != show)
		{
			b_isMyShowState = show;
			if (targetCaptorsData == null)
			{
				SetActive(show);
			}
		}
	}

	public bool GetMyShow()
	{
		return b_isMyShowState != false;
	}

	public void SetAgainstActive(bool isShow)
	{
		m_imgAgainst.gameObject.SetActive(isShow);
		m_imgAgainst.GetComponent<Renderer>().sortingOrder = 8;
	}

	public void ChangeAgainst(int point)
	{
		int num = point * 2 + 1;
		float x = (float)Math.Round((float)num / 10f, 1);
		float y = (float)Math.Round((float)num / 10f, 1);
		m_imgAgainst.localScale = new Vector3(x, y, 0f);
	}

	public void SetTouState(bool isShow)
	{
		if (isShow == touState)
		{
			return;
		}
		touState = isShow;
		if (m_setRoleAvatar == null)
		{
			Debug.LogError("为什么没有生成npc实体！！！！！");
			return;
		}
		if (m_myData.npcId_createType.Contains("yw_"))
		{
			Dictionary<int, RefreshData> refreshData = Singleton<GDataManager>.Instance.m_refreshData;
			if (refreshData.ContainsKey(m_myData.touchId))
			{
				if (refreshData[m_myData.touchId].lv == 1)
				{
					m_boss.SetActive(!isShow && m_nameShow);
				}
				else if (refreshData[m_myData.touchId].lv == 2)
				{
					m_jingying.SetActive(!isShow && m_nameShow);
				}
			}
		}
		switch (m_myData.roleType)
		{
		case 2:
			m_setRoleAvatar.gameObject.SetActive(isShow && m_nameShow);
			m_spineXiaoHai.gameObject.SetActive(!isShow);
			m_name.gameObject.SetActive(m_nameShow);
			break;
		case 1:
			m_setRoleAvatar.gameObject.SetActive(isShow && m_nameShow);
			m_npcFemale.gameObject.SetActive(!isShow);
			m_name.gameObject.SetActive(m_nameShow);
			break;
		case 0:
			m_setRoleAvatar.gameObject.SetActive(isShow && m_nameShow);
			m_npcAvatar.gameObject.SetActive(!isShow);
			m_name.gameObject.SetActive(m_nameShow);
			break;
		default:
			m_name.gameObject.SetActive(m_nameShow);
			break;
		}
		boxCollider.enabled = !isShow;
	}

	public void UpdateTouState()
	{
		TileView tileView = MapManager.Instance.GetTileView(GetPoint());
		if (tileView == null)
		{
			SetTouState(isShow: false);
		}
		else if (tileView.GetTileType() == TileType.WalkableHide)
		{
			SetTouState(isShow: true);
		}
		else
		{
			SetTouState(isShow: false);
		}
	}

	public Point GetRealPoint()
	{
		return MapManager.Instance?.curretMapView?.WorldToMap(base.transform.position) ?? m_currentPoint;
	}

	public Point GetPoint()
	{
		if (!isMoving)
		{
			return m_currentPoint;
		}
		return m_toPoint;
	}

	public void SetPoint(Point point, bool updateTouch = true)
	{
		npcData.point = point;
		Point currentPoint = m_currentPoint;
		m_currentPoint = point;
		UpdateStandStyle(enter: true);
		SetRoleLayer();
		UpdateTouState();
		UpdateRendererStateByDisToPlayer();
		UpdateNameShow();
		UpdateTranPos();
		if (updateTouch)
		{
			Point realPoint = MapManager.Instance.Player.GetRealPoint();
			if (npcData.IsOnCaptivity() || point == realPoint || currentPoint == realPoint)
			{
				EventSystem.Fire(EventName.OnUpDataTouch);
			}
		}
	}

	public void SetPoinByPos(Vector3 target)
	{
		Point intPos = MapManager.Instance.curretMapView.GetIntPos(target);
		SetPoint(intPos);
	}

	public void SetMoveEndCallback(Action callback)
	{
		moveEndCallback = callback;
	}

	public void StopMove(bool callBack = false)
	{
		if (!callBack)
		{
			SetMoveEndCallback(null);
		}
		npcData.StopAction(callBack);
	}

	public void PauseMove(bool pause)
	{
		npcData.SetPauseMotion(pause);
		if (pause)
		{
			if (!IsPlayIdle && isMoving)
			{
				PlayIdle();
			}
		}
		else if (isMoving)
		{
			PlayWalk(myDirction);
		}
	}

	public void MovePath(Point[] points, NpcMoveType moveType = NpcMoveType.Walk, Action stopAction = null)
	{
		if (points != null && points.Length != 0)
		{
			npcData.SetPath(npcData.birthplace, points, moveType);
			SetMoveEndCallback(stopAction);
		}
	}

	public void MoveTo(int mapId, Point point, NpcMoveType moveType = NpcMoveType.Walk, Action stopAction = null, Action stopActionTask = null)
	{
		npcData.SetDestination(mapId, point, moveType);
		SetMoveEndCallback(stopAction);
		moveEndCallbackTask = stopActionTask;
	}

	public bool IsMoving()
	{
		return isMoving;
	}

	public bool IsFlying()
	{
		return isFlying;
	}

	public void StopFly()
	{
		isFlying = false;
	}

	public bool IsMoveType_Run()
	{
		return npcData.GetMoveType() == NpcMoveType.Run;
	}

	private void InitMotion()
	{
		SetDirction(m_myData.myDirection);
		InitStandStyle();
		SetPoint(m_myData.point, updateTouch: false);
		SetNpcPtDaiji(b: false);
		CheckOnIdle();
		m_lastPos = base.transform.position;
		CheckErrorPoint();
	}

	private void CheckErrorPoint()
	{
		if (npcData.IsSuiJi() && npcData.CanMotion() && !fixedStandStyle && MapManager.Instance.IsMapObstaclePoint(npcData.birthplace, npcData.point))
		{
			Point nearestWalkablePoint = MapManager.Instance.GetNearestWalkablePoint(npcData.birthplace, npcData.point);
			npcData.SetPoint(nearestWalkablePoint, npcData.birthplace, warpEntity: true);
		}
	}

	public void EvolutMotion(Point target, float t)
	{
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(target);
		if (!(tileView == null))
		{
			isMoving = true;
			m_toPoint = target;
			m_targetPos = tileView.Postion;
			base.transform.position = Vector3.Lerp(m_lastPos, m_targetPos, t);
			MyDirection dirction = m_currentPoint.GetDirction2(m_toPoint, myDirction);
			PlayWalk(dirction);
			if (Mathf.Approximately(t, 1f))
			{
				m_lastPos = m_targetPos;
				OnReachTile(target);
			}
			if (npcType == NpcEntityRoleType.NpcEntityRoleType_Male)
			{
				m_npcAvatar.CloseHouStartHair();
			}
			else if (npcType == NpcEntityRoleType.NpcEntityRoleType_Female)
			{
				m_npcAvatarFemale.CloseHouStartHair();
			}
		}
	}

	public void OnStartMove()
	{
		m_currentPoint = npcData.point;
		m_lastPos = base.transform.position;
		if (tweener_moveOffset != null)
		{
			tweener_moveOffset.Kill();
		}
		StandStyleInited = true;
		UpdateStandStyle(enter: false);
		SetDialog(isShow: false);
		SetCommonSeriesAnmation(show: false);
		if (npcData.seatId != 0)
		{
			SitOffset(Singleton<GDataManager>.Instance.dicSitOffset[1], m_lastPos);
		}
	}

	public void OnEndMove()
	{
		isMoving = false;
		myDirction = MyDirection.Down;
		CheckOnIdle();
		UpdateStandStyle(enter: true);
		moveEndCallback?.Invoke();
		moveEndCallback = null;
		moveEndCallbackTask = null;
		DoExtraOnMoveEnd();
	}

	private void DoExtraOnMoveEnd()
	{
		if (targetCaptorsData != null)
		{
			if (!isFollowUping)
			{
				targetIndex = ((targetIndex + 1 < goOnPatrolPoint.Count) ? (targetIndex + 1) : 0);
				ContinueGoOnPatrolPath();
			}
		}
		else if (GamePlaySingleton<GuideManager>.Instance != null)
		{
			GamePlaySingleton<GuideManager>.Instance.OnReachTile();
		}
	}

	private void OnReachTile(Point point)
	{
		SetPoint(point);
		if (m_myData.jqNpc && Singleton<GDataManager>.Instance.playerData != null)
		{
			List<int> arg = new List<int>(4)
			{
				m_myData.touchId,
				MapManager.Instance?.GetCurrMapId() ?? 0,
				m_currentPoint.X,
				m_currentPoint.Y
			};
			EventSystem.Fire(EventName.UpdateTouchPos, arg, arg2: false);
		}
	}

	private void UpdateTranPos()
	{
		if (IsSit || isMoving || isFlying || MapManager.Instance.curretMapView == null)
		{
			return;
		}
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(m_currentPoint);
		if (tileView == null)
		{
			base.transform.position = new Vector3(30f, 30f, 0f);
			return;
		}
		Vector3 postion = tileView.Postion;
		Vector3 vector = Vector3.zero;
		MyDirection dirction = MyDirection.Up;
		switch (m_myStandStyle)
		{
		case NpcStandStyle.Stand_Left:
			vector = new Vector3(-0.25f, 0f, 0f);
			dirction = MyDirection.Down;
			break;
		case NpcStandStyle.Stand_Down:
			vector = new Vector3(0f, -0.15f, 0f);
			dirction = MyDirection.Down;
			break;
		case NpcStandStyle.Stand_Right:
		case NpcStandStyle.Stand_ShenL:
			vector = new Vector3(0.25f, 0f, 0f);
			dirction = MyDirection.Right;
			break;
		}
		if (!npcData.IsAlive() || !StandStyleInited || vector == Vector3.zero || m_myStandStyle == NpcStandStyle.Stand_ShenL)
		{
			base.transform.position = postion + vector;
			return;
		}
		base.transform.position = postion;
		npcData.SetMoveType(NpcMoveType.Walk);
		PlayWalk(dirction);
		if (tweener_moveOffset != null)
		{
			tweener_moveOffset.Kill();
		}
		tweener_moveOffset = base.transform.DOMove(postion + vector, UnityEngine.Random.Range(0.5f, 0.8f)).SetEase(Ease.OutSine);
		tweener_moveOffset.OnComplete(delegate
		{
			CheckOnIdle();
		});
	}

	private void InitStandStyle()
	{
		if (npcData.IsJuQing())
		{
			NpcStandStyle jqNpcDefaulStandStyle = Singleton<NpcDataManager>.Instance.GetJqNpcDefaulStandStyle(npcData.touchId);
			if (jqNpcDefaulStandStyle != NpcStandStyle.Stand_None)
			{
				fixedStandStyle = true;
				SetNpcStandStyle(jqNpcDefaulStandStyle);
			}
		}
	}

	public void SetNpcStandStyle(NpcStandStyle standStyle)
	{
		if (standStyle != m_myStandStyle)
		{
			m_myStandStyle = standStyle;
			SetMyShow(m_myStandStyle != NpcStandStyle.Stand_ShenL);
			SetRoleLayer();
			UpdateTranPos();
		}
	}

	public NpcStandStyle GetNpcStandStyle()
	{
		return m_myStandStyle;
	}

	public void UpdateStandStyle(bool enter)
	{
		if (fixedStandStyle || !isOnView)
		{
			return;
		}
		Dictionary<string, NpcEntity> npcEntityList = Singleton<NpcManager>.Instance.GetNpcEntityList();
		if (enter)
		{
			if (IsMoving())
			{
				return;
			}
			tileNpcEntitys = npcEntityList.Values.Where((NpcEntity d) => d.isOnView && !d.fixedStandStyle && d.GetPoint() == GetPoint() && !d.IsMoving()).ToList();
		}
		else
		{
			if (m_myStandStyle == NpcStandStyle.Stand_Middle)
			{
				return;
			}
			if (base.gameObject != null && base.enabled)
			{
				m_myStandStyle = NpcStandStyle.Stand_Middle;
				SetMyShow(show: true);
				SetCommonSeriesAnmation(show: false);
			}
			tileNpcEntitys = npcEntityList.Values.Where((NpcEntity d) => d.guid != guid && d.isOnView && !d.fixedStandStyle && d.GetPoint() == GetPoint() && !d.IsMoving()).ToList();
		}
		if (tileNpcEntitys.Count == 0)
		{
			return;
		}
		tileNpcEntitys.Sort(delegate(NpcEntity a, NpcEntity b)
		{
			if (a == b)
			{
				return 0;
			}
			if (a.npcData.touchId == b.npcData.touchId)
			{
				if (a.npcData.alive == b.npcData.alive)
				{
					return a.npcData.guid.CompareTo(b.npcData.guid);
				}
				if (a.npcData.alive >= b.npcData.alive)
				{
					return -1;
				}
				return 1;
			}
			return (a.npcData.touchId < b.npcData.touchId) ? 1 : (-1);
		});
		UpdateTileNpcsStandStyle();
	}

	public void UpdateTileNpcsStandStyle()
	{
		MidNpcEntity.Clear();
		npcStandDic.Clear();
		npcStandDic[NpcStandStyle.Stand_Left] = null;
		npcStandDic[NpcStandStyle.Stand_Down] = null;
		npcStandDic[NpcStandStyle.Stand_Right] = null;
		foreach (NpcEntity tileNpcEntity in tileNpcEntitys)
		{
			NpcStandStyle npcStandStyle = tileNpcEntity.GetNpcStandStyle();
			switch (npcStandStyle)
			{
			case NpcStandStyle.Stand_Middle:
				MidNpcEntity.Add(tileNpcEntity);
				break;
			case NpcStandStyle.Stand_ShenL:
				MidNpcEntity.Add(tileNpcEntity);
				break;
			default:
				if (npcStandDic[npcStandStyle] == null)
				{
					npcStandDic[npcStandStyle] = tileNpcEntity;
				}
				else
				{
					MidNpcEntity.Add(tileNpcEntity);
				}
				break;
			}
			tileNpcEntity.SetCommonSeriesAnmation(show: false);
		}
		for (int i = 0; i < MidNpcEntity.Count; i++)
		{
			NpcEntity npcEntity = MidNpcEntity[i];
			bool flag = false;
			foreach (KeyValuePair<NpcStandStyle, NpcEntity> item in npcStandDic)
			{
				NpcStandStyle key = item.Key;
				if (item.Value == null)
				{
					npcStandDic[key] = npcEntity;
					npcEntity.SetNpcStandStyle(key);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				npcEntity.SetNpcStandStyle(NpcStandStyle.Stand_ShenL);
				npcStandDic[NpcStandStyle.Stand_Right].SetCommonSeriesAnmation(show: true);
			}
		}
	}
}
