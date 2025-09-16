using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Gamepad;
using Gamepad.GamepadEventSystem;
using GMap;
using GProject;
using IEvent;
using Rewired;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class Role : ViewMonoBehaviour
{
	[HideInInspector]
	public GameObject _gameObj;

	[HideInInspector]
	public Transform _transform;

	[SerializeField]
	private GameObject _objLight2D;

	[SerializeField]
	private SkeletonAnimation[] skeletonAnimation;

	private Renderer[] renderers;

	[HideInInspector]
	public int layerDefalut;

	public int layerFly = 29999;

	public Transform _transShadow;

	private Dictionary<WeaponType, string> dicAnimationRun = new Dictionary<WeaponType, string>(10) { 
	{
		WeaponType.拳,
		"daditu/paobu_z"
	} };

	private Dictionary<WeaponType, string> dicAnimationWlak = new Dictionary<WeaponType, string>(10) { 
	{
		WeaponType.拳,
		"daditu/zou_z"
	} };

	private Dictionary<WeaponType, string> dicAnimationWlakBack = new Dictionary<WeaponType, string>(10) { 
	{
		WeaponType.拳,
		"daditu/zou_b"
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

	private string dicAnimationRunNpcFemale = "daditu/paobu_z";

	private string dicAnimationIdleNpcFemale = "daditu/npc_daiji_z";

	private string dicAnimationRunBackNpcFemale = "daditu/paobu_b";

	private string dicAnimationrunSideNpcFemale = "daditu/paobu_c";

	private string dicAnimationIdleBackNpcFemale = "daditu/npc_daiji_b";

	private string walkAnim = "daditu/zoulu_z";

	private string walkBackAnim = "daditu/zoulu_b";

	private string walkSideAnim = "daditu/paobu_c";

	[SerializeField]
	[BindField("NpcAvatarControl/BattleMale")]
	private SkeletonAnimation m_spineMale;

	[SerializeField]
	[BindField("NpcAvatarControl")]
	private NpcAvatarControl m_npcAvatar;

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
	[BindField("Canvas/CommonRoleAvatar")]
	private SetRoleAvatar m_setRoleAvatar;

	[SerializeField]
	[BindField("Canvas/safeTag")]
	private GameObject go_safeTag;

	private WeaponType weaponType = WeaponType.拳;

	private Skeleton m_skeleton;

	private SkeletonData m_skeletonData;

	private Skeleton m_skeletonNpcFemale;

	private SkeletonData m_skeletonDataNpcFemale;

	private string m_upAnimationName = "";

	private bool m_nameShow = true;

	private int m_upPlane;

	private NpcEntityRoleType m_NmynpcEntityRoleType;

	private SkinType skinType = SkinType.Null;

	public bool? isActiveState;

	private Vector3 defaultScaleShadow;

	private int flyDistance;

	private int flyFrameTotal;

	private Action flyCallBack;

	private bool isFlyPrepare;

	public bool PlayingWalkAnim;

	public float lastWalkAnimFlipX = 1f;

	public Spine.AnimationState.TrackEntryDelegate preOnComplete;

	private bool IsFlying;

	public bool? isRendererEnable;

	private bool? b_showTouState;

	public Point currentPoint = new Point(-1, -1);

	public Point toPoint = new Point(-1, -1);

	public MyDirection myDirction = MyDirection.Down;

	private Vector3 targetPos;

	private Vector3 speedPos;

	private List<Point> listPoint;

	public bool IsRunning;

	public RoleMoveHandleMode CurrMoveHandleMode;

	public bool IsRunToClickPos;

	private int runFrameTotal = 17;

	private int runFrame;

	private int holdSameDirFrames_switchDirNeed = 2;

	private int holdSameDirFrames;

	public float moveDeltavalue;

	public bool KeyMoveRotate45;

	public bool KeyMoveKeepLogicSpeed = true;

	public bool KeyMoveForce4Dirction;

	private Quaternion rotate45;

	public NpcMoveType moveTypeOnKeyMove;

	public NpcMoveType moveTypeOnKeyMove_default;

	public Vector2 inputDir = Vector2.zero;

	public Vector2 inputDir_last = Vector2.zero;

	public Vector3 moveDelta = Vector3.zero;

	private Vector3 m_destPos;

	private Vector3 m_currPos;

	public float KeyMoveSpeedUpItervalTime = 0.1f;

	private float KeyMoveEdgeErr;

	public float KeyMoveSeatCheckDis = 0.2f;

	private float lastKeyMoveStopTime;

	private int maxHeightOffset = 2;

	private float tileSideLen = 0.559f;

	private float tileSideLenInv = 1.7889f;

	private float tileWidthHalf = 0.5f;

	public float tileHeightHalf = 0.25f;

	private bool moveOnBlock;

	private Vector3 lastMoveDelta;

	private SkeletonAnimation spineAnim
	{
		get
		{
			if (m_NmynpcEntityRoleType != NpcEntityRoleType.NpcEntityRoleType_Female)
			{
				return m_spineMale;
			}
			return m_spineNpcFemale;
		}
	}

	private NpcAvatarControl avatar
	{
		get
		{
			if (m_NmynpcEntityRoleType != NpcEntityRoleType.NpcEntityRoleType_Female)
			{
				return m_npcAvatar;
			}
			return m_npcAvatarFemale;
		}
	}

	[HideInInspector]
	public TileView tileView => GetTileView();

	private PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	private MapView mapView => MapManager.Instance.curretMapView;

	public void SetWeaponType(WeaponType _weaponType)
	{
		weaponType = _weaponType;
	}

	public void OnChangeWeaponType(WeaponType _weaponType)
	{
		SetWeaponType(_weaponType);
		StopMove();
	}

	public void OnCloseUI(string uiName)
	{
		UpdateTouState(mustUpdate: true);
	}

	private string GetRunAnimName()
	{
		string value = null;
		if (m_NmynpcEntityRoleType == NpcEntityRoleType.NpcEntityRoleType_Female)
		{
			value = (IsWalkType_Run() ? dicAnimationRunNpcFemale : walkAnim);
		}
		else if (!IsWalkType_Run())
		{
			value = walkAnim;
		}
		else
		{
			dicAnimationRun.TryGetValue(weaponType, out value);
			if (value == null)
			{
				value = dicAnimationRun[WeaponType.拳];
			}
		}
		return value;
	}

	private string GetRunAnimNameBack()
	{
		string value = null;
		if (m_NmynpcEntityRoleType == NpcEntityRoleType.NpcEntityRoleType_Female)
		{
			value = (IsWalkType_Run() ? dicAnimationRunBackNpcFemale : walkBackAnim);
		}
		else if (!IsWalkType_Run())
		{
			value = walkBackAnim;
		}
		else
		{
			dicAnimationRunBack.TryGetValue(weaponType, out value);
			if (value == null)
			{
				value = dicAnimationRunBack[WeaponType.拳];
			}
		}
		return value;
	}

	private string GetRunAnimNameSide()
	{
		if (!IsWalkType_Run())
		{
			return walkSideAnim;
		}
		return dicAnimationrunSideNpcFemale;
	}

	private string GetIdleAnimName()
	{
		string value = null;
		if (m_NmynpcEntityRoleType == NpcEntityRoleType.NpcEntityRoleType_Female)
		{
			value = dicAnimationIdleNpcFemale;
		}
		else
		{
			dicAnimationIdle.TryGetValue(weaponType, out value);
			if (value == null)
			{
				value = dicAnimationIdle[WeaponType.拳];
			}
		}
		return value;
	}

	private string GetIdleAnimNameBack()
	{
		string value = null;
		if (m_NmynpcEntityRoleType == NpcEntityRoleType.NpcEntityRoleType_Female)
		{
			value = dicAnimationIdleBackNpcFemale;
		}
		else
		{
			dicAnimationIdleBack.TryGetValue(weaponType, out value);
			if (value == null)
			{
				value = dicAnimationIdleBack[WeaponType.拳];
			}
		}
		return value;
	}

	private void Awake()
	{
		_transform = base.transform;
		_gameObj = base.gameObject;
		renderers = new Renderer[skeletonAnimation.Length];
		for (int i = 0; i < skeletonAnimation.Length; i++)
		{
			renderers[i] = skeletonAnimation[i].GetComponent<Renderer>();
		}
		layerDefalut = renderers[0].sortingOrder;
		defaultScaleShadow = _transShadow.localScale;
		EventSystem.Bind<WeaponType>(EventName.OnChangeWeaponType, OnChangeWeaponType);
		EventSystem.Bind<SkinType>(EventName.OnChangeSkin, OnChangeSkin);
		EventSystem.Bind<string>(EventName.OnCloseUI, OnCloseUI);
		HideObjs();
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData != null)
		{
			AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(playerData.avatarData);
			m_NmynpcEntityRoleType = ((avatarSavaData.m_sex != 1) ? NpcEntityRoleType.NpcEntityRoleType_Female : NpcEntityRoleType.NpcEntityRoleType_Male);
			SetData(playerData.avatarData);
		}
	}

	private void Start()
	{
		rotate45 = Quaternion.AngleAxis(-45f, Vector3.forward);
		spineAnim.AnimationState.Complete += completeEvent;
		InitData();
		InitMotion();
	}

	private void InitData()
	{
		if (m_NmynpcEntityRoleType == NpcEntityRoleType.NpcEntityRoleType_Female)
		{
			m_skeletonNpcFemale = m_spineNpcFemale.skeleton;
			m_skeletonDataNpcFemale = m_skeletonNpcFemale.Data;
		}
		else
		{
			m_skeleton = m_spineMale.skeleton;
			m_skeletonData = m_skeleton.Data;
		}
		SetWeaponType(WeaponType.拳);
		m_setRoleAvatar.transform.Find("Image").GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
		GameObject obj = m_setRoleAvatar.transform.Find("foucs").gameObject;
		obj.GetComponent<UnityEngine.UI.Image>().color = new UnityEngine.Color(1f, 1f, 0.75f, 1f);
		obj.SetActive(value: true);
	}

	public void SetData(string avatarName)
	{
		int result = 0;
		if (m_NmynpcEntityRoleType == NpcEntityRoleType.NpcEntityRoleType_Female)
		{
			m_npcFemale.SetActive(value: true);
			m_npcAvatarFemale.SetAvatar(avatarName);
			m_setRoleAvatar.SetData(avatarName, RoleAvatarShowStrle.HeadFrame_5);
			AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(avatarName);
			for (int i = 0; i < avatarSavaData.m_avatarData.Count; i++)
			{
				CommonAvatarData commonAvatarData = new CommonAvatarData();
				commonAvatarData.m_bodyIndex = avatarSavaData.m_avatarData[i].m_style;
				int bodyIndex = commonAvatarData.m_bodyIndex;
				commonAvatarData.m_sex = avatarSavaData.m_sex;
				int.TryParse(avatarSavaData.m_avatarData[i].m_imageName, out result);
				if (bodyIndex == 9)
				{
					commonAvatarData.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(avatarSavaData.m_avatarData[i].m_style, result);
					m_npcAvatarFemale.SetCloths("yifu/" + commonAvatarData.m_imageName);
					break;
				}
			}
			m_spineNpcFemale.AnimationState.Complete += completeEvent;
			return;
		}
		m_npcAvatar.gameObject.SetActive(value: true);
		m_npcAvatar.SetAvatar(avatarName);
		m_setRoleAvatar.SetData(avatarName, RoleAvatarShowStrle.HeadFrame_5);
		AvatarSavaJsonData avatarSavaData2 = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(avatarName);
		for (int j = 0; j < avatarSavaData2.m_avatarData.Count; j++)
		{
			CommonAvatarData commonAvatarData2 = new CommonAvatarData();
			commonAvatarData2.m_bodyIndex = avatarSavaData2.m_avatarData[j].m_style;
			int bodyIndex2 = commonAvatarData2.m_bodyIndex;
			commonAvatarData2.m_sex = avatarSavaData2.m_sex;
			int.TryParse(avatarSavaData2.m_avatarData[j].m_imageName, out result);
			commonAvatarData2.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(avatarSavaData2.m_avatarData[j].m_style, result);
			if (bodyIndex2 == 9)
			{
				m_npcAvatar.SetCloths("yifu/" + commonAvatarData2.m_imageName);
				break;
			}
		}
	}

	public void UpdateOutfit(string avatarName)
	{
		SetData(avatarName);
		if (m_NmynpcEntityRoleType == NpcEntityRoleType.NpcEntityRoleType_Female)
		{
			m_npcAvatarFemale.UpdateOutfit();
		}
		else
		{
			m_npcAvatar.UpdateOutfit();
		}
	}

	public void completeEvent(TrackEntry trackEntry)
	{
	}

	public void SetLayer(int layer)
	{
		for (int i = 0; i < renderers.Length; i++)
		{
			renderers[i].sortingOrder = layer;
		}
	}

	private void OnDestroy()
	{
		_transform = null;
		EventSystem.UnBind<SkinType>(EventName.OnChangeSkin, OnChangeSkin);
		EventSystem.UnBind<WeaponType>(EventName.OnChangeWeaponType, OnChangeWeaponType);
		EventSystem.UnBind<string>(EventName.OnCloseUI, OnCloseUI);
	}

	public void ChangeSkin(SkinType arg1)
	{
		if (skinType != arg1)
		{
			OnChangeSkin(arg1);
		}
	}

	public void OnChangeSkin(SkinType arg1)
	{
	}

	private void HideObjs()
	{
		_transShadow.gameObject.SetActive(value: false);
		SetLight2DFalse();
	}

	public void SetLight2DTrue()
	{
		_objLight2D.SetActive(value: true);
	}

	public void SetLight2DFalse()
	{
		_objLight2D.SetActive(value: false);
	}

	public void SetActive(bool active)
	{
		if (isActiveState != active)
		{
			isActiveState = active;
			_gameObj.SetActive(active);
		}
	}

	public void SetColor()
	{
		TileView tileView = this.tileView;
		if (!(tileView == null))
		{
			tileView.GetTileType();
			_ = 4;
		}
	}

	private bool CheckSeat()
	{
		if (playerData.seatId != 0)
		{
			MapManager.Instance.RemoveSeatOccupy(playerData.seatId);
			playerData.seatId = 0;
		}
		int mapId = MapManager.Instance.GetCurrMapId();
		Dictionary<int, SitData> dicSit = Singleton<GDataManager>.Instance.dicSit;
		if (dicSit == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, SitData> sit in dicSit)
		{
			if (mapId == sit.Value.mapId && currentPoint == FunTool.GetPoint(sit.Value.point) && (MapManager.Instance.CheckSeatOccupy(sit.Value.seatId) || !Singleton<NpcManager>.Instance.IfNpcIsPoint(currentPoint)))
			{
				TileView tileView = MapManager.Instance.curretMapView.GetTileView(currentPoint);
				if ((base.transform.position - tileView.Postion).magnitude > KeyMoveSeatCheckDis)
				{
					return false;
				}
				base.transform.position = tileView.Postion;
				playerData.seatId = sit.Value.seatId;
				SitOffsetData sitOffsetData = Singleton<GDataManager>.Instance.dicSitOffset.FirstOrDefault((KeyValuePair<int, SitOffsetData> d) => d.Value.mapId == mapId && d.Value.dir == sit.Value.dir).Value;
				if (sitOffsetData == null)
				{
					sitOffsetData = Singleton<GDataManager>.Instance.dicSitOffset[1];
				}
				PlaySit((MyDirection)sit.Value.dir, sitOffsetData.anim);
				SitOffset(sitOffsetData, tileView.Postion);
				return true;
			}
		}
		return false;
	}

	private void SitOffset(SitOffsetData data, Vector3 target)
	{
		Vector3 vector = new Vector3(data.offsetX, data.offsetY, 0f);
		base.transform.position = target + vector;
	}

	private void FixedUpdate()
	{
		if (IsFlying)
		{
			runFrame++;
			_transform.position += speedPos;
			if (runFrame >= flyFrameTotal)
			{
				PlayFlyEnd();
				runFrame = 0;
			}
			else
			{
				SetFlyLayer();
			}
		}
		else
		{
			EvolutMotion();
		}
	}

	public void SetRoleLayer()
	{
		TileView tileView = this.tileView;
		if ((bool)tileView)
		{
			int num = ((tileView.tile.PLayer > 0) ? tileView.tile.PLayer : layerDefalut);
			if (num != m_upPlane)
			{
				SetHairLayer(num + 2);
				SetLayer(num);
				m_upPlane = num;
			}
		}
	}

	public void SetFlyLayer()
	{
		SetHairLayer(90002);
		SetLayer(90000);
	}

	public void SetOldRoleLayer()
	{
		Point pos = MapManager.Instance.curretMapView.WorldToMap(_transform.position - MapManager.Instance.curretMapView._transform.position);
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(pos);
		if (tileView != null)
		{
			int num = ((tileView.tile.PLayer > 0) ? tileView.tile.PLayer : layerDefalut);
			SetHairLayer(num + 2);
			SetLayer(num);
		}
	}

	private void SetHairLayer(int layer)
	{
		avatar.SetRoleLayer(layer);
	}

	public void SetLayerTileView(TileView tileView)
	{
		if (tileView != null)
		{
			SetLayer((tileView.tile.PLayer > 0) ? tileView.tile.PLayer : layerDefalut);
		}
	}

	public void PlayFly(TileView tileView, Action _flyCallBack)
	{
		isFlyPrepare = false;
		_transShadow.localScale = defaultScaleShadow * 0.5f;
		SetFlyLayer();
		flyCallBack = _flyCallBack;
		if (currentPoint.X == tileView.Point.X)
		{
			flyDistance = Math.Abs(tileView.Point.Y - currentPoint.Y);
		}
		else
		{
			flyDistance = Math.Abs(tileView.Point.X - currentPoint.X);
		}
		toPoint = tileView.Point;
		runFrame = 0;
		if (flyDistance >= 4)
		{
			flyFrameTotal = 18;
		}
		else
		{
			spineAnim.timeScale = 1f;
			flyFrameTotal = 14;
		}
		myDirction = currentPoint.GetDirction2(tileView.Point, myDirction);
		targetPos = tileView.Postion;
		speedPos = (targetPos - _transform.position) / flyFrameTotal;
		Dictionary<int, string> anims = null;
		float num = 1f;
		Vector3 localScale = m_npcAvatar.transform.localScale;
		switch (myDirction)
		{
		case MyDirection.Up:
			anims = dicAnimationFlyBack;
			break;
		case MyDirection.Left:
			anims = dicAnimationFlyBack;
			num = -1f;
			break;
		case MyDirection.Right:
			anims = dicAnimationFly;
			break;
		case MyDirection.Down:
			anims = dicAnimationFly;
			num = -1f;
			break;
		default:
			anims = dicAnimationFly;
			break;
		}
		if (anims != null && anims.Count >= 2)
		{
			PlayAnimation(spineAnim, anims[1], loop: false, delegate
			{
				IsFlying = true;
				PlayAnimation(spineAnim, anims[2], loop: true);
			});
		}
		else
		{
			IsFlying = true;
		}
		localScale.x = num * MathF.Abs(localScale.x);
		avatar.transform.localScale = localScale;
	}

	private void PlayFlyEnd()
	{
		_transShadow.localScale = defaultScaleShadow;
		IsFlying = false;
		spineAnim.timeScale = 1f;
		string text = null;
		float num = 1f;
		Vector3 localScale = m_npcAvatar.transform.localScale;
		switch (myDirction)
		{
		case MyDirection.Up:
			text = dicAnimationFlyBack[3];
			break;
		case MyDirection.Left:
			text = dicAnimationFlyBack[3];
			num = -1f;
			break;
		case MyDirection.Right:
			text = dicAnimationFly[3];
			break;
		case MyDirection.Down:
			text = dicAnimationFly[3];
			num = -1f;
			break;
		default:
			text = dicAnimationFly[3];
			break;
		}
		PlayAnimation(spineAnim, text, loop: false, flyCallBack);
		localScale.x = num * MathF.Abs(localScale.x);
		avatar.transform.localScale = localScale;
		OnReachTile(fixPosToCenter: false);
	}

	public void PlayFlyIPrepare()
	{
		PlayingWalkAnim = false;
		CurrMoveHandleMode = RoleMoveHandleMode.None;
		_transShadow.gameObject.SetActive(value: true);
		string text = null;
		isFlyPrepare = true;
		switch (myDirction)
		{
		case MyDirection.Up:
		case MyDirection.Left:
			text = "daditu/qinggong_yubei_b";
			break;
		case MyDirection.Right:
		case MyDirection.Down:
			text = "daditu/qinggong_yubei_z";
			break;
		default:
			text = "daditu/qinggong_yubei_z";
			break;
		}
		PlayAnimation(spineAnim, text, loop: false, delegate
		{
			isFlyPrepare = false;
			PlayFlyIdle();
		});
	}

	public void PlayFlyIdle()
	{
		PlayingWalkAnim = false;
		if (!isFlyPrepare)
		{
			_transShadow.gameObject.SetActive(value: true);
			string text = null;
			switch (myDirction)
			{
			case MyDirection.Up:
			case MyDirection.Left:
				text = "daditu/qinggong_daiji_b";
				break;
			case MyDirection.Right:
			case MyDirection.Down:
				text = "daditu/qinggong_daiji_z";
				break;
			default:
				text = "daditu/qinggong_daiji_z";
				break;
			}
			PlayAnimation(spineAnim, text, loop: true);
		}
	}

	public void PlayIdle()
	{
		speedPos = Vector3.zero;
		PlayingWalkAnim = false;
		isFlyPrepare = false;
		_transShadow.gameObject.SetActive(value: true);
		string anim = null;
		switch (myDirction)
		{
		case MyDirection.Up:
			anim = GetIdleAnimNameBack();
			break;
		case MyDirection.Left:
			anim = GetIdleAnimNameBack();
			break;
		case MyDirection.Right:
			anim = GetIdleAnimName();
			break;
		case MyDirection.Down:
			anim = GetIdleAnimName();
			break;
		case MyDirection.UP_Left:
			anim = GetIdleAnimNameBack();
			break;
		case MyDirection.UP_Right:
			anim = GetIdleAnimNameBack();
			break;
		case MyDirection.Left_Down:
			anim = GetIdleAnimName();
			break;
		case MyDirection.Right_Down:
			anim = GetIdleAnimName();
			break;
		}
		PlayAnimation(spineAnim, anim, loop: true);
	}

	public void PlaySit(MyDirection dir, string anim)
	{
		PlayingWalkAnim = false;
		_transShadow.gameObject.SetActive(value: true);
		Vector3 localScale = base.transform.localScale;
		float num = 1f;
		switch (dir)
		{
		case MyDirection.Left:
			num = -1f;
			break;
		case MyDirection.Down:
			num = -1f;
			break;
		}
		PlayAnimation(spineAnim, anim, loop: true);
		localScale.x = num * MathF.Abs(localScale.x);
		avatar.transform.localScale = localScale;
	}

	public void PlayWalk(MyDirection dirction)
	{
		PlayingWalkAnim = true;
		string anim = null;
		_ = myDirction;
		myDirction = dirction;
		Vector3 localScale = base.transform.localScale;
		float num = 1f;
		switch (dirction)
		{
		case MyDirection.Up:
			anim = GetRunAnimNameBack();
			break;
		case MyDirection.Left:
			anim = GetRunAnimNameBack();
			num = -1f;
			break;
		case MyDirection.Right:
			anim = GetRunAnimName();
			break;
		case MyDirection.Down:
			anim = GetRunAnimName();
			num = -1f;
			break;
		case MyDirection.UP_Left:
			anim = GetRunAnimNameBack();
			num = lastWalkAnimFlipX;
			break;
		case MyDirection.UP_Right:
			anim = GetRunAnimNameSide();
			break;
		case MyDirection.Left_Down:
			anim = GetRunAnimNameSide();
			num = -1f;
			break;
		case MyDirection.Right_Down:
			anim = GetRunAnimName();
			num = lastWalkAnimFlipX;
			break;
		}
		lastWalkAnimFlipX = num;
		PlayAnimation(spineAnim, anim, loop: true, null, GetCurrWalkFrameScale());
		localScale.x = num * MathF.Abs(localScale.x);
		avatar.transform.localScale = localScale;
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
			if (anim.Contains("yubei_", StringComparison.Ordinal) || m_upAnimationName.Contains("zuo_", StringComparison.Ordinal))
			{
				skeletonAnimation.Update(skeletonAnimation.AnimationState.GetCurrent(0).MixDuration * 1f);
			}
			skeletonAnimation.Update(0f);
			m_upAnimationName = anim;
		}
	}

	public string GetCurrectRoleAnimationName()
	{
		return spineAnim.AnimationState.GetCurrent(0).Animation.Name;
	}

	public void SetRendererEnable(bool isShow)
	{
		if (isRendererEnable == isShow)
		{
			return;
		}
		isRendererEnable = isShow;
		spineAnim.enabled = isShow;
		if (renderers != null)
		{
			Renderer[] array = renderers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = isShow;
			}
		}
		m_npcAvatar?.SetRendererEnable(isShow);
		m_npcAvatarFemale?.SetRendererEnable(isShow);
	}

	public void SetNameActivate(bool show)
	{
		if (m_nameShow != show)
		{
			m_nameShow = show;
			if (m_NmynpcEntityRoleType == NpcEntityRoleType.NpcEntityRoleType_Female)
			{
				m_setRoleAvatar.gameObject.SetActive(b_showTouState == true && m_nameShow);
			}
			else
			{
				m_setRoleAvatar.gameObject.SetActive(b_showTouState == true && m_nameShow);
			}
		}
	}

	public void SetTouState(bool isShow)
	{
		if (b_showTouState != isShow)
		{
			b_showTouState = isShow;
			SetRoleTouState(isShow);
		}
	}

	public void SetRoleTouState(bool isShow)
	{
		if (m_NmynpcEntityRoleType == NpcEntityRoleType.NpcEntityRoleType_Female)
		{
			m_setRoleAvatar.gameObject.SetActive(isShow && m_nameShow);
			m_npcAvatarFemale.gameObject.SetActive(!isShow);
		}
		else
		{
			m_setRoleAvatar.gameObject.SetActive(isShow && m_nameShow);
			m_npcAvatar.gameObject.SetActive(!isShow);
		}
	}

	public bool GetTouState()
	{
		if (b_showTouState == true)
		{
			return m_nameShow;
		}
		return false;
	}

	public void UpdateTouState(bool mustUpdate = false)
	{
		TileView tileView = MapManager.Instance.GetTileView(currentPoint);
		if (tileView == null)
		{
			SetTouState(isShow: false);
		}
		else if (tileView.GetTileType() == TileType.WalkableHide)
		{
			if (mustUpdate)
			{
				b_showTouState = mustUpdate;
				SetRoleTouState(mustUpdate);
			}
			else
			{
				SetTouState(isShow: true);
			}
		}
		else
		{
			SetTouState(isShow: false);
		}
	}

	public bool IsOnInDoor()
	{
		TileView tileView = MapManager.Instance.GetTileView(currentPoint);
		if (tileView == null)
		{
			return false;
		}
		return tileView.GetTileType() == TileType.WalkableHide;
	}

	public void UpdateSafeTag()
	{
		go_safeTag.SetActive(Singleton<GDataManager>.Instance.playerData.IsOnMyHouse());
	}

	public void CheckClickMove(Point target)
	{
		if ((bool)mapView)
		{
			Point pointWalkable = mapView.GetPointWalkable(currentPoint, target);
			if (MoveToPoint(pointWalkable, NpcMoveType.Run))
			{
				CurrMoveHandleMode = RoleMoveHandleMode.ClickMove;
			}
		}
	}

	public void CheckKeyMove(int moveInput_x, int moveInput_y)
	{
		if (!CanRun() || MapManager.Instance.PauseRun || MapManager.Instance.IsShowFlyChoose || GameManager.Instance.IsOnTalk || !GamePlaySingleton<WorldEvolutionManager>.Instance.IsRunWorldTime())
		{
			StopKeyMove();
			return;
		}
		float num = 0f;
		float num2 = 0f;
		if (MonoSingleton<GameInputManager>.Instance.Controller.type == ControllerType.Joystick)
		{
			num = MonoSingleton<GameInputManager>.Instance.Player.GetAxis(GameEventManager.Instance.GamePlayEvents[0]);
			num2 = MonoSingleton<GameInputManager>.Instance.Player.GetAxis(GameEventManager.Instance.GamePlayEvents[1]);
		}
		else
		{
			num = moveInput_x;
			num2 = moveInput_y;
		}
		if (num == 0f && num2 == 0f)
		{
			holdSameDirFrames = 0;
			StopKeyMove();
		}
		else
		{
			if (KeyMoveForce4Dirction && num != 0f && num2 != 0f)
			{
				return;
			}
			if (CurrMoveHandleMode == RoleMoveHandleMode.ClickMove)
			{
				StopRun();
				return;
			}
			inputDir.x = num;
			inputDir.y = num2;
			if (inputDir_last == inputDir)
			{
				holdSameDirFrames++;
			}
			else
			{
				holdSameDirFrames = 0;
			}
			inputDir_last = inputDir;
			if (holdSameDirFrames < holdSameDirFrames_switchDirNeed)
			{
				return;
			}
			if (KeyMoveRotate45)
			{
				inputDir = rotate45 * inputDir;
				if (Math.Abs(inputDir.x) < 0.0001f)
				{
					inputDir.x = 0f;
				}
				if (Math.Abs(inputDir.y) < 0.0001f)
				{
					inputDir.y = 0f;
				}
			}
			moveDelta.x = inputDir.x * tileWidthHalf;
			moveDelta.y = inputDir.y * tileHeightHalf;
			float num3 = tileSideLen / (float)GetPlayerWalkFrame(moveTypeOnKeyMove);
			if (!KeyMoveKeepLogicSpeed && inputDir.x == 0f)
			{
				num3 *= 1.4f * tileHeightHalf / tileWidthHalf;
			}
			moveDelta = moveDelta.normalized * num3;
			moveDeltavalue = moveDelta.magnitude;
			if (CurrMoveHandleMode == RoleMoveHandleMode.None)
			{
				OnStartKeyMove();
			}
			CurrMoveHandleMode = RoleMoveHandleMode.KeyMove;
		}
	}

	private void EvoluKeyMove()
	{
		MyDirection vectorDirction = GetVectorDirction(moveDelta, myDirction);
		if (vectorDirction != myDirction || !PlayingWalkAnim)
		{
			PlayWalk(vectorDirction);
		}
		Point src = mapView.WorldToMap(m_currPos);
		Point dest = mapView.WorldToMap(m_currPos + moveDelta);
		moveOnBlock = !CheckPointsPassable8(src, dest);
		if (moveOnBlock)
		{
			CheckPointTranfer();
			return;
		}
		m_destPos = m_currPos + moveDelta;
		_transform.position = m_destPos;
		m_currPos = m_destPos;
		Point point = mapView.WorldToMap(m_destPos);
		if (point != currentPoint)
		{
			toPoint = point;
			OnKeyMoveReachTile();
		}
	}

	public MyDirection GetVectorDirction(Vector3 dir, MyDirection defaultDir = MyDirection.Down)
	{
		float x = dir.x;
		float y = dir.y;
		if (x == 0f && y == 0f)
		{
			return defaultDir;
		}
		if (x == 0f)
		{
			if (!(y > 0f))
			{
				return MyDirection.Right_Down;
			}
			return MyDirection.UP_Left;
		}
		if (y == 0f)
		{
			if (!(x > 0f))
			{
				return MyDirection.Left_Down;
			}
			return MyDirection.UP_Right;
		}
		if (x > 0f)
		{
			if (!(y > 0f))
			{
				return MyDirection.Right;
			}
			return MyDirection.Up;
		}
		if (x < 0f)
		{
			if (!(y > 0f))
			{
				return MyDirection.Down;
			}
			return MyDirection.Left;
		}
		return defaultDir;
	}

	private void OnStartKeyMove()
	{
		GameManager.Instance.canOutTalk = false;
		IsRunning = true;
		if (Time.realtimeSinceStartup - lastKeyMoveStopTime < KeyMoveSpeedUpItervalTime && lastMoveDelta == moveDelta)
		{
			moveTypeOnKeyMove = ((moveTypeOnKeyMove_default == NpcMoveType.Walk) ? NpcMoveType.Run : NpcMoveType.Walk);
		}
		SetPlayerWalkFrame(moveTypeOnKeyMove);
		m_currPos = (m_destPos = _transform.position);
		if (DebugConfig.b_playerMoveLog)
		{
			LogTool.lsm_log((object)"~~StartRun");
		}
	}

	private void StopKeyMove()
	{
		if (CurrMoveHandleMode == RoleMoveHandleMode.KeyMove)
		{
			CurrMoveHandleMode = RoleMoveHandleMode.None;
			moveTypeOnKeyMove = moveTypeOnKeyMove_default;
			lastKeyMoveStopTime = Time.realtimeSinceStartup;
			lastMoveDelta = moveDelta;
			if (PlayingWalkAnim)
			{
				OnMoveEnd();
			}
		}
	}

	private void OnKeyMoveReachTile()
	{
		OnReachTile(fixPosToCenter: false);
	}

	private bool CheckPointsPassable8(Point src, Point dest)
	{
		if (src == dest)
		{
			return true;
		}
		bool flag = false;
		if (!mapView)
		{
			return flag;
		}
		TileView tileView = mapView.GetTileView(src);
		TileView tileView2 = mapView.GetTileView(dest);
		if (null == tileView || null == tileView2)
		{
			return flag;
		}
		if (!tileView.IsNeighbor(tileView2))
		{
			return flag;
		}
		if (tileView.IsNeighbor_Perfect(tileView2))
		{
			flag = CheckPointsPassable4(src, dest);
		}
		else
		{
			Point point = new Point(src.X, dest.Y);
			Point point2 = new Point(dest.X, src.Y);
			bool flag2 = tileView.GetTileType() == TileType.WalkableHide;
			bool flag3 = tileView2.GetTileType() == TileType.WalkableHide;
			if (flag2 || flag3)
			{
				if (flag2)
				{
					flag = CheckPointsPassable4(src, point) && CheckPointsPassable4(src, point2) && (CheckPointsPassable4(point, dest) || CheckPointsPassable4(point2, dest));
				}
				if (flag3)
				{
					flag = flag && CheckPointsPassable4(dest, point) && CheckPointsPassable4(dest, point2) && (CheckPointsPassable4(point, src) || CheckPointsPassable4(point2, src));
				}
			}
			else
			{
				flag = CheckPointsPassable4(src, point) && CheckPointsPassable4(point, dest);
				if (!flag)
				{
					flag = CheckPointsPassable4(src, point2) && CheckPointsPassable4(point2, dest);
				}
			}
		}
		if (!flag)
		{
			MapManager.Instance.SelectTile(tileView2.Postion, tileView2.GetTileType());
		}
		return flag;
	}

	private bool CheckPointsPassable4(Point src, Point dest)
	{
		if (src == dest)
		{
			return true;
		}
		if (!mapView)
		{
			return false;
		}
		TileView tileView = mapView.GetTileView(src);
		TileView tileView2 = mapView.GetTileView(dest);
		if (null == tileView || null == tileView2)
		{
			return false;
		}
		if (MapManager.Instance.CheckLimitMapPos(dest, !moveOnBlock))
		{
			return false;
		}
		TileData tile = tileView.tile;
		TileData tile2 = tileView2.tile;
		if (!tileView2.CanWalk())
		{
			return false;
		}
		bool flag = false;
		if (tile.Function != null)
		{
			flag = flag || tile.Function.FuncType == 3;
		}
		if (tile2.Function != null)
		{
			flag = flag || tile2.Function.FuncType == 3;
		}
		int num = Mathf.Abs(tile.Height - tile2.Height);
		if (num > 1 || (!flag && num == 1))
		{
			return false;
		}
		MyDirection dirction = src.GetDirction2(dest, myDirction);
		MyDirection dirction2 = dest.GetDirction2(src, myDirction);
		int closeDirection = tile.CloseDirection;
		MyDirection closeDirection2 = (MyDirection)tile2.CloseDirection;
		if (((uint)closeDirection & (uint)dirction) != (uint)dirction && (closeDirection2 & dirction2) != dirction2)
		{
			return true;
		}
		return false;
	}

	public void InitMotion()
	{
		GamePlaySingleton<WorldEvolutionManager>.Instance.PlayerWalkFrame_Walk = 50;
		GamePlaySingleton<WorldEvolutionManager>.Instance.PlayerWalkFrame_Run = 20;
		GamePlaySingleton<WorldEvolutionManager>.Instance.WalkAnimStandardFrame_Walk = 50;
		GamePlaySingleton<WorldEvolutionManager>.Instance.WalkAnimStandardFrame_Run = 20;
		moveTypeOnKeyMove = (moveTypeOnKeyMove_default = NpcMoveType.Run);
		KeyMoveSpeedUpItervalTime = 0f;
		KeyMoveRotate45 = false;
		KeyMoveForce4Dirction = false;
		KeyMoveKeepLogicSpeed = false;
		KeyMoveSeatCheckDis = 0.2f;
		KeyMoveEdgeErr = 0f;
		PlayWalk(myDirction);
		PlayIdle();
	}

	private void EvolutMotion()
	{
		if (CurrMoveHandleMode == RoleMoveHandleMode.KeyMove)
		{
			EvoluKeyMove();
		}
		else if (IsRunning && speedPos != Vector3.zero && CanRun())
		{
			runFrame++;
			_transform.position += speedPos;
			if (runFrame >= runFrameTotal)
			{
				runFrame = 0;
				OnReachTile(fixPosToCenter: true);
			}
		}
	}

	public Point GetRealPoint()
	{
		return mapView?.WorldToMap(_transform.position) ?? currentPoint;
	}

	public Point GetPoint()
	{
		if (!IsRunning)
		{
			return currentPoint;
		}
		return toPoint;
	}

	public TileView GetTileView()
	{
		if (null == mapView)
		{
			return null;
		}
		Point pos = mapView.WorldToMap(_transform.position);
		return mapView.GetTileView(pos);
	}

	public void SetPoint(Point point, bool fire = true, bool fixPosToCenter = true)
	{
		bool flag = !currentPoint.Equals(point);
		currentPoint = point;
		if (fixPosToCenter)
		{
			TileView tileView = mapView?.GetTileView(point);
			if (tileView != null)
			{
				_transform.position = tileView.Postion;
			}
		}
		SetRoleLayer();
		SetColor();
		if (fire && flag)
		{
			if (DebugConfig.b_playerMoveLog)
			{
				LogTool.lsm_log((object)$"OnPlayerSetPos{point}");
			}
			EventSystem.Fire(EventName.OnPlayerSetPos, point);
		}
		UpdateTouState();
	}

	public bool MoveToPoint(Point point, NpcMoveType zouPaoStyle = NpcMoveType.Walk)
	{
		if (!CanRun())
		{
			return false;
		}
		if (!mapView)
		{
			return false;
		}
		if (mapView.dicTilesWalkable.Count < 1)
		{
			GamePlaySingleton<GuideManager>.Instance?.OnReachTile();
			return false;
		}
		Point[] array = MapPathFinder.Instance.FindPathAStar(GetPoint(), point, in mapView.Obstacles);
		if (array.Length > 1)
		{
			return SetPath(array, zouPaoStyle);
		}
		GamePlaySingleton<GuideManager>.Instance?.OnReachTile();
		return array.Length != 0;
	}

	public void StopMove()
	{
		if (CurrMoveHandleMode == RoleMoveHandleMode.KeyMove)
		{
			StopKeyMove();
		}
		else
		{
			StopRun();
		}
	}

	public void StopRun()
	{
		bool isRunning = IsRunning;
		IsRunning = false;
		if (listPoint != null)
		{
			listPoint.Clear();
		}
		if (currentPoint != toPoint)
		{
			if (mapView.WorldToMap(_transform.position) == toPoint)
			{
				OnReachTile(fixPosToCenter: false);
			}
			else
			{
				toPoint = currentPoint;
			}
		}
		if (CurrMoveHandleMode != RoleMoveHandleMode.KeyMove)
		{
			CurrMoveHandleMode = RoleMoveHandleMode.None;
			SetColor();
			if (MapEditorUI.Instance != null)
			{
				PlayIdle();
			}
			else if (!CheckSeat())
			{
				PlayIdle();
			}
			if (MapManager.Instance.IsFlying)
			{
				MapManager.Instance.IsFlying = false;
				MapManager.Instance.HideFlyTileViews();
			}
			if (isRunning)
			{
				EventSystem.Fire(EventName.StopRun);
			}
			if (DebugConfig.b_playerMoveLog)
			{
				LogTool.lsm_log((object)"~~StopRun");
			}
		}
	}

	public bool SetPath(Point[] points, NpcMoveType zouPaoStyle = NpcMoveType.Run)
	{
		if (points == null || points.Length == 0)
		{
			return false;
		}
		bool flag = !IsRunning;
		if (listPoint != null)
		{
			if (listPoint.Count > 0)
			{
				if (listPoint[listPoint.Count - 1].Equals(points[^1]))
				{
					return true;
				}
				listPoint.Clear();
			}
			if (!currentPoint.Equals(points[0]))
			{
				listPoint.Add(points[0]);
			}
			for (int i = 1; i < points.Length; i++)
			{
				listPoint.Add(points[i]);
			}
		}
		else
		{
			listPoint = new List<Point>(points);
			listPoint.RemoveAt(0);
		}
		SetPlayerWalkFrame(zouPaoStyle);
		if (flag)
		{
			return MoveToNextTile();
		}
		return true;
	}

	public bool MoveToNextTile()
	{
		if (listPoint == null || listPoint.Count == 0)
		{
			OnMoveEnd();
			return false;
		}
		Point point = listPoint[0];
		listPoint.RemoveAt(0);
		while (currentPoint.Equals(point))
		{
			if (listPoint.Count == 0)
			{
				OnMoveEnd();
				return false;
			}
			point = listPoint[0];
			listPoint.RemoveAt(0);
		}
		TileView tileView = mapView.GetTileView(point);
		if (tileView != null)
		{
			targetPos = tileView.Postion;
			Vector3 position = _transform.position;
			position.z = targetPos.z;
			Vector3 dir = targetPos - position;
			MyDirection vectorDirction = GetVectorDirction(dir, myDirction);
			if (MapManager.Instance.CheckLimitMapPos(point))
			{
				MapManager.Instance.SelectTile(tileView.Postion, TileType.Block);
				PlayWalk(vectorDirction);
				OnMoveEnd();
				return false;
			}
			float magnitude = dir.magnitude;
			runFrame = (int)((1f - magnitude * tileSideLenInv) * (float)runFrameTotal);
			speedPos = dir.normalized * tileSideLen / runFrameTotal;
			PlayWalk(vectorDirction);
			toPoint = point;
			bool num = !IsRunning;
			IsRunning = true;
			if (num)
			{
				EventSystem.Fire(EventName.StartRun);
				if (DebugConfig.b_playerMoveLog)
				{
					LogTool.lsm_log((object)"~~StartRun");
				}
			}
			return true;
		}
		StopRun();
		return false;
	}

	public void OnReachTile(bool fixPosToCenter)
	{
		SetPoint(toPoint, fire: true, fixPosToCenter);
		if (!CheckPointTranfer() && IsRunning && CurrMoveHandleMode != RoleMoveHandleMode.KeyMove)
		{
			MoveToNextTile();
		}
	}

	private bool CheckPointTranfer()
	{
		TileView tileView = this.tileView;
		if ((bool)tileView && tileView.tile.Function != null && tileView.tile.Function.FuncType == 1)
		{
			StopMove();
			MapPos mapPos = tileView.tile.Function.MapPos;
			if (GameManager.Instance != null)
			{
				if (MapManager.NeedShowLoadingToMap(mapPos.MapId))
				{
					UIMap.OpenView(mapPos.MapId);
				}
				else
				{
					GameManager.Instance.GoToMapPos(mapPos.MapId, mapPos.PosX, mapPos.PosY, null, showLoadingView: true);
				}
			}
			else if (MapEditorUI.Instance != null)
			{
				MapEditorUI.Instance.SendToMapPos(mapPos.MapId, mapPos.PosX, mapPos.PosY);
			}
			else
			{
				MapManager.Instance.SendToMapPos(mapPos.MapId, mapPos.PosX, mapPos.PosY, null);
			}
			return true;
		}
		return false;
	}

	public void OnMoveEnd()
	{
		StopRun();
		GamePlaySingleton<GuideManager>.Instance?.OnReachTile();
	}

	public bool CanRun()
	{
		if (MapEditorUI.Instance != null)
		{
			return true;
		}
		if (!MapManager.CanPlayerRun)
		{
			return false;
		}
		if (isRendererEnable == false || isActiveState == false)
		{
			return false;
		}
		if (UIManager.Instance.HaveOpenOtherUI())
		{
			return false;
		}
		return true;
	}

	public bool IsWalkType_Run()
	{
		return runFrameTotal == GetPlayerWalkFrame(NpcMoveType.Run);
	}

	public NpcMoveType GetMoveType()
	{
		if (runFrameTotal != GetPlayerWalkFrame(NpcMoveType.Run))
		{
			return NpcMoveType.Walk;
		}
		return NpcMoveType.Run;
	}

	public void SetPlayerWalkFrame(NpcMoveType wType)
	{
		int num = runFrameTotal;
		runFrameTotal = GetPlayerWalkFrame(wType);
		if (num != runFrameTotal)
		{
			runFrame = 0;
		}
	}

	public int GetPlayerWalkFrame(NpcMoveType wType)
	{
		if (wType != NpcMoveType.Walk)
		{
			return GamePlaySingleton<WorldEvolutionManager>.Instance.PlayerWalkFrame_Run;
		}
		return GamePlaySingleton<WorldEvolutionManager>.Instance.PlayerWalkFrame_Walk;
	}

	public float GetCurrWalkFrameScale()
	{
		if (runFrameTotal == 0)
		{
			return 1f;
		}
		return (float)(IsWalkType_Run() ? GamePlaySingleton<WorldEvolutionManager>.Instance.WalkAnimStandardFrame_Run : GamePlaySingleton<WorldEvolutionManager>.Instance.WalkAnimStandardFrame_Walk) / (float)runFrameTotal;
	}
}
