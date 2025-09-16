using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using BehaviorDesigner.Runtime;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Dave.Input;
using DG.Tweening;
using ECA;
using Gamepad;
using Gamepad.GamepadEventSystem;
using GProject;
using GProject.Data;
using IEvent;
using Rewired;
using Sirenix.OdinInspector;
using UI.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Pool;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class BattleARPG : SerializedMonoBehaviour
{
	private enum EHardLevel
	{
		Easy = -1,
		Normal,
		Hard,
		Hardest
	}

	public static BattleARPG Instance = null;

	public int Hit_Type = 1;

	[SerializeField]
	private Camera cameraBattle;

	public CinemachineVirtualCamera VMCamera;

	[SerializeField]
	public Transform transCameraBattle;

	[SerializeField]
	private GameObject objBattleResult;

	public bool isDebugBattleInfo;

	[SerializeField]
	private GameObject objCanvasBattleNew;

	[SerializeField]
	private Transform transBattle;

	[SerializeField]
	private Transform transBg1;

	[SerializeField]
	private Transform transBg2;

	[SerializeField]
	public Transform transBg3;

	[SerializeField]
	public Transform transBg4;

	[SerializeField]
	public Transform transBg5;

	public bool isTest;

	[SerializeField]
	private Transform transPlayer;

	[SerializeField]
	private Transform transPlayer2;

	[SerializeField]
	private Transform transPlayerWoman;

	[SerializeField]
	private Transform transPlayerWoman2;

	[SerializeField]
	private GameObject objEnemy;

	[SerializeField]
	private GameObject objEnemyWoman;

	[SerializeField]
	private GameObject objEnemy2;

	[SerializeField]
	private GameObject objEnemyWoman2;

	[SerializeField]
	private Transform transHero;

	[SerializeField]
	private Transform transContentEnemyUI;

	[SerializeField]
	private Transform transBattlePartnerEnemyUI;

	[SerializeField]
	private Transform transEnemyBossUI;

	[SerializeField]
	private Transform transEnemyUI;

	[SerializeField]
	private Transform transContentBuff;

	[SerializeField]
	private Transform transContentBtn;

	[SerializeField]
	private Transform transContentBtn2;

	[SerializeField]
	private Transform transContentItem;

	[SerializeField]
	private SetRoleAvatar[] setRoleAvatars;

	[SerializeField]
	private Image[] imageHeaders;

	[SerializeField]
	private Transform transHeroSkillPointUI;

	[SerializeField]
	private Transform transHeroSkillPointUI2;

	[SerializeField]
	private GameObject objSkillPoint2;

	[SerializeField]
	private float speed = 1f;

	[SerializeField]
	private float moveSpeed = 1f;

	[SerializeField]
	private float bgMoveSpeed2 = 0.25f;

	[SerializeField]
	public float bgMoveSpeed3 = 0.1f;

	[SerializeField]
	private Transform transTouchObj;

	[HideInInspector]
	public Action<bool> callbackOnBattleEnd;

	private float w = 2048f;

	private float h = 1152f;

	private float maxHeight = 2048f;

	private float rate = 1f;

	[SerializeField]
	private float scrollSpeedBg2 = 1f;

	[SerializeField]
	private float scrollSpeedBg3 = 2f;

	private BattleInputControls inputControls;

	private readonly float m_LogicFrameTime = 1f / 30f;

	private float m_CurLogicTime;

	[HideInInspector]
	public ESkeletonAnimation _hero;

	[SerializeField]
	public List<ESkeletonAnimation> _monsters;

	[SerializeField]
	private BehaviorManager behaviorManager;

	[SerializeField]
	public List<BehaviorTree> listBehaviorTrees;

	[SerializeField]
	private Transform transCanvasHUD;

	[SerializeField]
	private Transform[] transTextNum;

	[SerializeField]
	private GameObject objEventSystem;

	[SerializeField]
	private Image[] barEnemyBig;

	[SerializeField]
	private Image[] barEnemy;

	[SerializeField]
	private Image[] barHero;

	[SerializeField]
	[Tooltip("是否设置限定宽高")]
	public bool limitRect;

	[SerializeField]
	private Transform transMinX;

	[SerializeField]
	private Transform transMaxX;

	[SerializeField]
	[Tooltip("最小x坐标")]
	public float minX;

	[SerializeField]
	[Tooltip("最大x坐标")]
	public float maxX;

	[SerializeField]
	[Tooltip("最小Y坐标")]
	public float minY;

	[SerializeField]
	[Tooltip("最大Y坐标")]
	public float maxY;

	[HideInInspector]
	public float minTargetX;

	[HideInInspector]
	public float minTargetY;

	[HideInInspector]
	public float maxTargetX;

	[HideInInspector]
	public float maxTargetY;

	[SerializeField]
	public Transform transMinTarget;

	[SerializeField]
	public Transform transMaxTarget;

	[SerializeField]
	private Transform transHearthBar;

	private bool hasEndBattle;

	private Dictionary<int, int> dicItemUseCount;

	private HashSet<int> HashSetLayer = new HashSet<int>();

	[HideInInspector]
	public ShakeCamera shakeCamera;

	public FlashCamera flashCamera;

	public PostBlurCamera postBlurCamera;

	public ShakeHitCamera shakeHitCamera;

	[HideInInspector]
	public float timeStartGame;

	[NonSerialized]
	public Transform _transform;

	[SerializeField]
	private GameObject objHelp;

	private BattlePartner battlePartner;

	[NonSerialized]
	public List<string> dieNameList = new List<string>();

	private SystemMenuViewData _viewData;

	public Light2D light;

	private float TotalY;

	private float halfOrthographicSizeWidth = 10f;

	[HideInInspector]
	public BattleConfigData battleConfigData;

	[HideInInspector]
	public string battleName;

	private MoveType moveType;

	[HideInInspector]
	private Dictionary<ESkeletonAnimation, ESkeletonAnimation> dicTrakEnemy;

	private bool hasMeetPlayer;

	private bool canMove;

	private int seed;

	private string 格挡中 = AnimationStatusCN.格挡中.ToString();

	private int tmpMonsterteam;

	private int attackValue;

	public string currentStateName;

	private float tempRate;

	private float tempRate2;

	private float tempFloat;

	private int 守方防御力;

	private int fyWay;

	private int fyNei;

	private string tempStr;

	private int tempInt;

	private int tempInt2;

	private bool tempBool;

	private bool isBaoJi;

	private bool isBaTi;

	private bool isFuKongPoGeDang;

	private bool isFukongNormal;

	[SerializeField]
	private GameObject objItemEnemy;

	[SerializeField]
	private GameObject objItemEnemyBig;

	private ESkeletonAnimation monsterBoss;

	private ESkeletonAnimation monsterSmall;

	private bool isFirstLoadPlayer = true;

	private int skillPointMax = -1;

	private Dictionary<int, Tweener> dicTweener = new Dictionary<int, Tweener>(7);

	private Dictionary<int, float> dicTweenerTargetAmount = new Dictionary<int, float>(7);

	private float tempImgFloat;

	private float targetImgFloat;

	private float doTargetImgFloat;

	private int tempImgInt;

	private Tweener tempTweener;

	private List<string> listCDCommom;

	private static ESkillTipType[] arrayESkillTipType = new ESkillTipType[7]
	{
		ESkillTipType.主动,
		ESkillTipType.主动,
		ESkillTipType.主动,
		ESkillTipType.通式,
		ESkillTipType.通式,
		ESkillTipType.主动,
		ESkillTipType.主动
	};

	private static ESkillTipType[] arrayESkillTipType2 = new ESkillTipType[6]
	{
		ESkillTipType.轻击,
		ESkillTipType.重击,
		ESkillTipType.闪避,
		ESkillTipType.格挡,
		ESkillTipType.纵跃,
		ESkillTipType.格挡
	};

	[SerializeField]
	private float followRangeX = 2f;

	[SerializeField]
	private float cameraMoveRange = 7f;

	private float moveValue;

	private float halfCameraViewX;

	private float halfCameraViewY;

	private float cameraX;

	private float cameraY;

	private Transform transUpdateCameraPos;

	private Dictionary<KeyCode, string> dicKeyCodeState;

	private KeyCode keyCode;

	private int count1;

	private int count2;

	private int count3;

	private List<string> listCW;

	private BtnKeyType btnKeyType;

	private BattleSkillData battleSkillData;

	private BattleStateData battleStateData;

	private float x;

	private float y;

	private Vector2 VectorMove = new Vector2(0f, 0f);

	private List<string> listNameNumText;

	[SerializeField]
	private Transform transAddHp;

	private Dictionary<MyDataHelper.BattleTextColorType, string> dicKeyColorType = new Dictionary<MyDataHelper.BattleTextColorType, string>();

	private RectTransform rectTransformCanvasHUD;

	private List<ESkeletonAnimation> listEnemy = new List<ESkeletonAnimation>();

	private List<ESkeletonAnimation> listEnemyPre = new List<ESkeletonAnimation>();

	private Vector3 localScale;

	private Vector3 posRole;

	private static int countCanAttackCharater = 5;

	private List<ESkeletonAnimation> listEnemyAttackState = new List<ESkeletonAnimation>(countCanAttackCharater + 1);

	private List<ESkeletonAnimation> listPlayerSideAttackState = new List<ESkeletonAnimation>(countCanAttackCharater + 1);

	private bool gameCanStartUpdate;

	private bool HitAirCheck;

	public float slowdownFactor = 0.5f;

	public float slowdownDuration = 0.8f;

	public float restoreTime = 0.3f;

	private bool isSlowMotion;

	private float originalTimeScale = 1f;

	private const int NGQG_TARGET = 3000000;

	public bool IsEndBattleWhenPlayerDead { get; private set; } = true;

	public BattleJiaoBenData BattleJiaoBenData { get; set; }

	public BattleDungeon Dungeon { get; private set; }

	public bool IsPause { get; set; }

	public bool UseNewAI { get; set; }

	public void SetCallBack(Action<bool> _callback)
	{
		callbackOnBattleEnd = _callback;
	}

	private void OnEnable()
	{
		Physics.autoSyncTransforms = false;
	}

	private void OnDisable()
	{
		Physics.autoSyncTransforms = true;
	}

	private void Awake()
	{
		Instance = this;
		_transform = base.transform;
		if (cameraBattle == null)
		{
			cameraBattle = Camera.main;
		}
		Application.runInBackground = true;
		MonoSingleton<FPSManager>.Instance.SetTargetFrame();
		transCameraBattle = cameraBattle.transform;
		Physics.autoSimulation = false;
		Physics2D.simulationMode = SimulationMode2D.Script;
		inputControls = new BattleInputControls();
		inputControls.Enable();
		OnAddListener();
		Init();
		shakeCamera = cameraBattle.GetComponent<ShakeCamera>();
		flashCamera = cameraBattle.GetComponent<FlashCamera>();
		postBlurCamera = cameraBattle.GetComponent<PostBlurCamera>();
		shakeHitCamera = cameraBattle.GetComponent<ShakeHitCamera>();
	}

	public ESkeletonAnimation InitHero()
	{
		_hero = transPlayer.GetComponentInChildren<ESkeletonAnimation>();
		_hero.IsPlayerSide = true;
		_hero.IsPlayer = true;
		transHero = _hero.transform;
		return _hero;
	}

	private void Init()
	{
		Cursor.visible = true;
		timeStartGame = Time.time;
		hasEndBattle = false;
		IsEndBattleWhenPlayerDead = true;
		transPlayer.gameObject.SetActive(value: false);
		transPlayerWoman.gameObject.SetActive(value: false);
		objEnemy.SetActive(value: false);
		objEnemyWoman.SetActive(value: false);
		if (!(GameManager.Instance != null) || GameManager.Instance.listBattleData == null || GameManager.Instance.listBattleData.Count <= 1)
		{
			return;
		}
		for (int i = 0; i < _monsters.Count; i++)
		{
			if (!(_monsters[i] == null))
			{
				_monsters[i].transform.parent.gameObject.SetActive(value: false);
			}
		}
	}

	private void OnDestroy()
	{
		Instance = null;
		hasEndBattle = false;
		_viewData = null;
		dieNameList = null;
		if (dicTweenerTargetAmount != null)
		{
			dicTweenerTargetAmount.Clear();
		}
		if (dicTweener != null)
		{
			dicTweener.Clear();
		}
		OnRemoveListener();
		RemoveGamepadEventListener();
		GC();
		MonoSingleton<FPSManager>.Instance.SetTargetFrame();
	}

	private void GC()
	{
		if (ObjectPool.Instance != null)
		{
			if (listNameNumText != null)
			{
				ObjectPool.Instance.RemoveObjs(listNameNumText);
			}
			if (dicKeyColorType != null && dicKeyColorType.Count > 0)
			{
				ObjectPool.Instance.RemoveObjs(new List<string>(dicKeyColorType.Values));
			}
		}
		Dungeon.OnDestroy();
		if (listNameNumText != null)
		{
			listNameNumText.Clear();
			listNameNumText = null;
		}
		if (dicKeyColorType != null)
		{
			dicKeyColorType.Clear();
			dicKeyColorType = null;
		}
		if (GameManager.Instance != null)
		{
			GameManager.Instance.DelayDoSomething(0.1f, delegate
			{
				BattleBuffFactory.ClearBattleBuff();
				Resources.UnloadUnusedAssets();
				GameManager.Instance.DelayDoSomething(0.3f, delegate
				{
					System.GC.Collect();
				});
			});
		}
		if ((bool)battlePartner)
		{
			battlePartner.ClearPartnerData();
		}
	}

	private void InitTargetPos()
	{
		Vector3 position = transMinTarget.position;
		minTargetX = position.x;
		minTargetY = position.y;
		position = transMaxTarget.position;
		maxTargetX = position.x;
		maxTargetY = position.y;
		TotalY = maxTargetY - minTargetY;
		localScale = transPlayer.localScale;
	}

	private void SetScale()
	{
		rate = w / h;
		_ = (float)Screen.width / (float)Screen.height;
		float num = w / 100f;
		cameraBattle.orthographicSize = num * (float)Screen.height / (float)(Screen.width * 2);
		float num2 = maxHeight / 200f - cameraBattle.orthographicSize;
		transBattle.position = new Vector3(transBattle.position.x, num2);
	}

	private async void Start()
	{
		LogTool.TLog("Battle Start");
		isDebugBattleInfo = false;
		if (!battlePartner)
		{
			battlePartner = base.gameObject.AddComponent<BattlePartner>();
		}
		InputEventCache.EventType = InputEventType.None;
		isFirstLoadPlayer = true;
		gameCanStartUpdate = false;
		objItemEnemy.SetActive(value: false);
		objItemEnemyBig.SetActive(value: false);
		battleConfigData = Singleton<GDataManager>.Instance.GetBattleConfigDataByName();
		if (objEventSystem != null)
		{
			objEventSystem.SetActive(GameManager.Instance == null);
		}
		_monsters.Clear();
		InitTargetPos();
		InitKeyCode();
		LogTool.TLog("Battle Start: InitKeyCode Finish");
		Dungeon = new BattleDungeon();
		await Dungeon.InitBattleDungeon(_monsters);
		LogTool.TLog("Battle Start: InitBattleDungeon Finish");
		InitPartner();
		LogTool.TLog("Battle Start: InitPartner Finish");
		AddGamepadEventListener();
	}

	public void InitPartner()
	{
		battlePartner.InitPartner(_monsters, transBattlePartnerEnemyUI);
	}

	public void InitBuffManager()
	{
		Transform transform = objCanvasBattleNew.transform.Find("ShowBuff");
		if (transform == null)
		{
			Debug.LogError("CanvasBattleNew下没有ShowBuff子物体");
			return;
		}
		ShowBuff component = transform.GetComponent<ShowBuff>();
		GamePlaySingleton<BuffManager>.Instance.OnBattleInit(_hero, component);
	}

	public async UniTask DelayStart()
	{
		gameCanStartUpdate = true;
		if (BattleJiaoBenData != null)
		{
			await UniTask.Delay(300);
			ExcuteJiaoben();
			await UniTask.Delay(100);
			IEvent.EventSystem.Fire(EventName.OnCloseLoading);
		}
		else
		{
			PauseAvatar();
			await UniTask.Delay(100, ignoreTimeScale: true);
			IEvent.EventSystem.Fire(EventName.OnCloseLoading);
			await UniTask.Delay(300);
			ResumeAvatar();
		}
	}

	public (Transform, Transform, Transform, Transform) GetPlayerTemplates()
	{
		return (transPlayer, transPlayerWoman, transPlayer2, transPlayerWoman2);
	}

	public (GameObject, GameObject, GameObject, GameObject) GetEnemyTemplates()
	{
		return (objEnemy, objEnemyWoman, objEnemy2, objEnemyWoman2);
	}

	public void SetTransPlayer(Transform trans)
	{
		transPlayer = trans;
	}

	public Transform GetTransPlayer()
	{
		return transPlayer;
	}

	public Transform GetTransHearthBar()
	{
		return transHearthBar;
	}

	public Transform GetEnemyParent()
	{
		return transPlayer.parent;
	}

	public Transform GetTransTouchObj()
	{
		return transTouchObj;
	}

	public SetRoleAvatar GetRoleAvatar(int index)
	{
		return setRoleAvatars[index];
	}

	public MoveType GetMoveType()
	{
		if (moveType != MoveType.Max)
		{
			moveType++;
		}
		else
		{
			moveType = MoveType.Line;
		}
		return moveType;
	}

	public void ChangePlayer()
	{
		foreach (ESkeletonAnimation monster in _monsters)
		{
			if (!monster.IsPlayer && monster.IsPlayerSide && !monster.IsDead())
			{
				transPlayer = monster._transParent;
			}
		}
	}

	public void ExcuteJiaoben()
	{
	}

	private Transform FindACharacterNoDeadById(int mId)
	{
		foreach (ESkeletonAnimation monster in _monsters)
		{
			if (!monster.IsDead() && !(monster.battleDataBehaviour == null) && monster.battleDataBehaviour.battleData != null && monster.battleDataBehaviour.battleData.Id == mId)
			{
				return monster._transParent;
			}
		}
		return null;
	}

	private void AddTrakEnemy(ESkeletonAnimation hero, ESkeletonAnimation enemy)
	{
		if (dicTrakEnemy == null)
		{
			dicTrakEnemy = new Dictionary<ESkeletonAnimation, ESkeletonAnimation>();
		}
		dicTrakEnemy[hero] = enemy;
	}

	public ESkeletonAnimation GetTrakEnemy(ESkeletonAnimation hero)
	{
		ESkeletonAnimation value = null;
		if (dicTrakEnemy != null)
		{
			dicTrakEnemy.TryGetValue(hero, out value);
		}
		return value;
	}

	public void RemoveTrakEnemy(ESkeletonAnimation hero)
	{
		if (dicTrakEnemy != null && dicTrakEnemy.ContainsKey(hero))
		{
			dicTrakEnemy.Remove(hero);
		}
	}

	public bool IsMeetPlayerHuYou()
	{
		if (hasMeetPlayer)
		{
			return false;
		}
		if (_hero.IsDead() && _hero.HasBuff<HuYouBuff>())
		{
			foreach (ESkeletonAnimation monster in _monsters)
			{
				if (!monster.IsDead() && monster.IsPlayerSide && !monster.IsPlayer)
				{
					return false;
				}
			}
			hasMeetPlayer = true;
			return true;
		}
		return false;
	}

	private bool IsMeetCondition()
	{
		if (BattleJiaoBenData == null)
		{
			return true;
		}
		if (!string.IsNullOrWhiteSpace(BattleJiaoBenData.excuteCondition))
		{
			string[] conditonArray = BattleJiaoBenData.GetConditonArray();
			ConditionBattleJiaoBen result = ConditionBattleJiaoBen.None;
			string[] array = null;
			string[] array2 = conditonArray;
			for (int i = 0; i < array2.Length; i++)
			{
				array = array2[i].ToStringArray(':');
				if (array.Length <= 1 || !Enum.TryParse<ConditionBattleJiaoBen>(array[0], out result))
				{
					continue;
				}
				switch (result)
				{
				case ConditionBattleJiaoBen.血量百分比小于等于:
				{
					array = array[1].ToStringArray();
					if (array.Length <= 1)
					{
						break;
					}
					int num4 = array[0].ToInt();
					float num5 = array[1].ToFloat();
					foreach (ESkeletonAnimation monster in _monsters)
					{
						if (!(monster.battleDataBehaviour == null) && monster.battleDataBehaviour.battleData != null && monster.battleDataBehaviour.battleData.Id == num4 && (float)monster.battleDataBehaviour.HP * 1f / (float)monster.battleDataBehaviour.hpMax > num5)
						{
							return false;
						}
					}
					break;
				}
				case ConditionBattleJiaoBen.死亡:
				{
					List<int> list = array[1].ToIntList();
					if (list.Count > 0)
					{
						List<ESkeletonAnimation> list2 = new List<ESkeletonAnimation>(_monsters);
						int num = 0;
						for (int num2 = list.Count - 1; num2 >= 0; num2--)
						{
							num = list[num2];
							for (int num3 = list2.Count - 1; num3 >= 0; num3--)
							{
								if (list2[num3].IsDead() && num == list2[num3].battleDataBehaviour.battleData.Id)
								{
									list2.RemoveAt(num3);
									list.RemoveAt(num2);
									break;
								}
							}
						}
					}
					if (list.Count > 0)
					{
						return false;
					}
					break;
				}
				}
			}
		}
		return true;
	}

	private void ExcuteNextJiaoBen()
	{
		if (BattleJiaoBenData != null)
		{
			BattleJiaoBenData battleJiaoBenData = Singleton<GDataManager>.Instance.GetBattleJiaoBenData(BattleJiaoBenData.Id + 1);
			if (battleJiaoBenData == null || battleJiaoBenData.脚本id != BattleJiaoBenData.脚本id)
			{
				BattleJiaoBenData = null;
				ResumeAvatar();
			}
			else
			{
				BattleJiaoBenData = battleJiaoBenData;
				ExcuteJiaoben();
			}
		}
	}

	private Transform BornMonster(int mId)
	{
		List<BattleData> listBattleData = GameManager.Instance.listBattleData;
		if (listBattleData == null || listBattleData.Count == 0)
		{
			return null;
		}
		Transform parent = transPlayer.parent;
		Transform transform = null;
		ESkeletonAnimation eSkeletonAnimation = null;
		BattleAvatarControl battleAvatarControl = null;
		for (int i = 1; i < listBattleData.Count; i++)
		{
			if (listBattleData[i].Id != mId)
			{
				continue;
			}
			GameObject obj = UnityEngine.Object.Instantiate((listBattleData[i].sex == 1) ? objEnemy : objEnemyWoman);
			transform = obj.transform;
			eSkeletonAnimation = obj.GetComponentInChildren<ESkeletonAnimation>();
			eSkeletonAnimation.battleDataBehaviour = eSkeletonAnimation.GetComponent<BattleDataBehaviour>();
			eSkeletonAnimation.battleDataBehaviour.battleData = listBattleData[i];
			eSkeletonAnimation.battleDataBehaviour.SetInfo();
			eSkeletonAnimation.defaultStateName = listBattleData[i].DefatultState;
			eSkeletonAnimation.IsPlayerSide = !listBattleData[i].IsEnemy;
			if (listBattleData[i].nameShow != null && transHearthBar != null)
			{
				eSkeletonAnimation.AddTransformHP(UnityEngine.Object.Instantiate(transHearthBar));
				eSkeletonAnimation.SetName(listBattleData[i].nameShow);
			}
			battleAvatarControl = eSkeletonAnimation.transform.parent.GetComponent<BattleAvatarControl>();
			if (battleAvatarControl != null)
			{
				battleAvatarControl.SetAvatarData(listBattleData[i].avatar);
				if (listBattleData[i].SkinName != null)
				{
					battleAvatarControl.SetSkinName(listBattleData[i].SkinName);
				}
				if (!string.IsNullOrWhiteSpace(listBattleData[i].WeaponName))
				{
					battleAvatarControl.SetWeaponName(listBattleData[i].WeaponName);
				}
			}
			transform.localPosition = listBattleData[i].LocalPos;
			transform.SetParent(parent, worldPositionStays: false);
			obj.SetActive(value: true);
			if (i == 1)
			{
				UpdateUI(eSkeletonAnimation);
			}
			_ = eSkeletonAnimation.IsPlayerSide;
			_monsters.Add(eSkeletonAnimation);
			eSkeletonAnimation.indexId = _monsters.Count;
			listBattleData.RemoveAt(i);
			break;
		}
		if (transform == null)
		{
			Debug.LogError($"不存在这个怪物id:{mId}");
		}
		return transform;
	}

	public float GetCameraMaxX()
	{
		return transCameraBattle.position.x + halfOrthographicSizeWidth;
	}

	public float GetCameraMinX()
	{
		return transCameraBattle.position.x - halfOrthographicSizeWidth;
	}

	public void SetPause(bool _IsPause)
	{
		if (IsPause == _IsPause)
		{
			return;
		}
		IsPause = _IsPause;
		foreach (ESkeletonAnimation monster in _monsters)
		{
			if (!monster.IsDead())
			{
				monster.SetPause(IsPause);
			}
		}
	}

	private void Update()
	{
		if (!gameCanStartUpdate)
		{
			return;
		}
		if (GameManager.Instance != null)
		{
			UpdatePlayerInput();
		}
		else
		{
			UpdateInput();
		}
		Physics2D.Simulate(Time.deltaTime);
		m_CurLogicTime += Time.deltaTime;
		if (m_CurLogicTime >= m_LogicFrameTime)
		{
			m_CurLogicTime -= m_LogicFrameTime;
			seed = (int)(Time.realtimeSinceStartup * 1000f);
			GameManager.Instance.RandomSetSeed(seed);
			if (transPlayer != null && _hero != null)
			{
				if (_hero.IsDead())
				{
					InputEventCache.Clear();
					InputEventCache.EventType = InputEventType.Dead;
				}
				else
				{
					InputEventCache.EventType |= _hero.inputEventType;
					InputEventCache.skillStateName = _hero.skillStateName;
					if (_hero.m_DelayFrame > 0)
					{
						_hero.inputEventType = InputEventCache.EventType;
					}
					else
					{
						_hero.inputEventType = InputEventType.None;
					}
				}
				if (_hero.IsPause)
				{
					InputEventCache.EventType = InputEventType.None;
				}
				else if (InputEventCache.IsSkllInput() && _hero.IsStateOnCD(Singleton<GDataManager>.Instance.GetBattleSkillDataByStateName(InputEventCache.skillStateName).stateName3))
				{
					InputEventCache.RemoveSkillInput();
					UIManager.Instance.ShowTipOnlyOne2(Singleton<GDataManager>.Instance.GetBattleSkillDataByStateName(InputEventCache.skillStateName).SkillName + (WordManager.Singleton.Open ? " in CD" : "尚在调息中"));
				}
				_hero.UpdateLogic(m_LogicFrameTime);
			}
			InputEventCache.Clear();
			if (_monsters != null)
			{
				foreach (ESkeletonAnimation monster in _monsters)
				{
					if (monster.IsPlayer)
					{
						continue;
					}
					seed++;
					if (monster.behaviorTree != null)
					{
						if (!monster.IsDead())
						{
							if (!hasEndBattle)
							{
								GameManager.Instance.RandomSetSeed(seed);
								behaviorManager.Tick(monster.behaviorTree);
							}
							InputEventCache.EventType |= monster.inputEventType;
							InputEventCache.skillStateName = monster.skillStateName;
							if (monster.m_DelayFrame > 0)
							{
								monster.inputEventType = InputEventCache.EventType;
							}
							else
							{
								monster.inputEventType = InputEventType.None;
							}
						}
						else
						{
							InputEventCache.EventType = InputEventType.Dead;
						}
					}
					if (monster.IsPause)
					{
						InputEventCache.EventType = InputEventType.None;
					}
					else if (InputEventCache.IsSkllInput() && monster.IsStateOnCD(InputEventCache.skillStateName))
					{
						InputEventCache.RemoveSkillInput();
					}
					if (hasEndBattle)
					{
						InputEventCache.EventType |= InputEventType.Idle;
						monster.StopAI();
					}
					monster.UpdateLogic(m_LogicFrameTime);
					if (monster.IsIdleOrRun() && InputEventCache.EventType != InputEventType.None)
					{
						if (InputEventCache.IsHasInput(InputEventType.MoveAround))
						{
							if (!monster.IsYouZou())
							{
								Debug.LogError("切换状态 游走");
								monster.ChangeStateNoCtr(monster.youzouAnimation, isLoop: true);
							}
						}
						else if (InputEventCache.IsHasInput(InputEventType.MoveAround2))
						{
							if (!monster.IsYouZou())
							{
								Debug.LogError("切换状态 游走2");
								monster.ChangeStateNoCtr(monster.youzouAnimation2, isLoop: true);
							}
						}
						else if (InputEventCache.IsHasInput(InputEventType.Run) && !monster.IsRun())
						{
							Debug.LogError("切换状态 Run");
							monster.ChangeStateNoCtr(monster.runAnimation, isLoop: true);
						}
					}
					InputEventCache.Clear();
					UpdateUI(monster, checkBoss: false);
				}
			}
		}
		UpdateCameraPos();
		UpdateMonsterUI();
		CheckLiuguang();
	}

	private void UpdateMonsterUI()
	{
		if (_hero != null && !_hero.IsDead())
		{
			UpdateUI(_hero);
			isFirstLoadPlayer = false;
		}
		if (monsterBoss != null)
		{
			UpdateUI(monsterBoss);
		}
		if (monsterSmall != null)
		{
			UpdateUI(monsterSmall);
		}
	}

	private void OnAddListener()
	{
		EventManager.Instance.AddEventListener<Event_HitAnim>(HitAnimHandle);
		IEvent.EventSystem.Bind<ESkeletonAnimation>(EventName.EntryAttackState, EntryAttackState);
		IEvent.EventSystem.Bind<ESkeletonAnimation>(EventName.ExitAttackState, ExitAttackState);
	}

	public void Pause()
	{
		UnityEngine.Object.FindObjectOfType<ShakeCamera>().StopAllCoroutines();
		Time.timeScale = 0f;
	}

	public void Resume()
	{
		Time.timeScale = 1f;
	}

	private void OnRemoveListener()
	{
		EventManager.Instance.RemoveEventListener<Event_HitAnim>(HitAnimHandle);
		IEvent.EventSystem.UnBind<ESkeletonAnimation>(EventName.EntryAttackState, EntryAttackState);
		IEvent.EventSystem.UnBind<ESkeletonAnimation>(EventName.ExitAttackState, ExitAttackState);
	}

	public int GetAttack(string effect)
	{
		return 1;
	}

	public void OnDead(ESkeletonAnimation hurter, ESkeletonAnimation attacker)
	{
	}

	public (int, int) GetSkillAttack(BattleSkillData battleSkillData, ESkeletonAnimation hero)
	{
		int num = 0;
		int item = 0;
		if (MyDataHelper.Instance != null)
		{
			if (battleSkillData != null)
			{
				if (isDebugBattleInfo)
				{
					Debug.LogError(" 招式名：" + battleSkillData.SkillName + " 技能效果:" + battleSkillData.Effect);
				}
				switch (battleSkillData.GetEffectType())
				{
				case BattleSkillEffectType.伤害:
					num += (int)hero.battleDataBehaviour.battleData.GetValueFloat(battleSkillData.Effect.Copy());
					item = (int)hero.battleDataBehaviour.battleData.GetValueFloat(battleSkillData.Effect2.Copy());
					break;
				case BattleSkillEffectType.聚力重击:
				{
					List<string> listEffect2 = battleSkillData.GetListEffect();
					if (listEffect2 != null && listEffect2.Count > 1)
					{
						int timeJuLi = hero.GetTimeJuLi();
						int val = listEffect2[1].ToInt();
						timeJuLi = Math.Min(timeJuLi, val);
						string text = listEffect2[0].Copy();
						text = text.Replace("蓄力时间秒", timeJuLi.ToString());
						num += (int)hero.battleDataBehaviour.battleData.GetValueFloat(text);
						List<string> list = battleSkillData.Effect2.ToStringList();
						if (list.Count > 1)
						{
							string text2 = list[0].Copy();
							text2 = text2.Replace("蓄力时间秒", timeJuLi.ToString());
							item = (int)hero.battleDataBehaviour.battleData.GetValueFloat(text2);
						}
					}
					break;
				}
				case BattleSkillEffectType.追击动作伤害:
				{
					List<string> listEffect = battleSkillData.GetListEffect();
					if (listEffect != null && listEffect.Count > 0)
					{
						tempStr = listEffect[0].Copy();
						num += (int)hero.battleDataBehaviour.battleData.GetValueFloat(tempStr);
						item = (int)hero.battleDataBehaviour.battleData.GetValueFloat(battleSkillData.Effect2.Copy());
					}
					Debug.LogError("追击动作效果:" + battleSkillData.Effect);
					Debug.LogError($"计算出 追击动作伤害:{num} ");
					break;
				}
				case BattleSkillEffectType.飞行道具:
				{
					int value = 0;
					if (!hero.GetConfigEffectAll<int>(BattleConfigEffect.飞行道具替换, out value))
					{
						value = battleSkillData.Effect.ToInt();
					}
					else
					{
						Debug.LogError($"飞行道具替换 :{value}");
					}
					BattleFlyItemData battleFlyItemData = Singleton<GDataManager>.Instance.GetBattleFlyItemData(value);
					if (battleFlyItemData != null)
					{
						Debug.LogError("Hurt :" + battleFlyItemData.Hurt);
						num += (int)hero.battleDataBehaviour.battleData.GetValueFloat(battleFlyItemData.Hurt.Copy());
						item = (int)hero.battleDataBehaviour.battleData.GetValueFloat(battleSkillData.Effect2.Copy());
						Debug.LogError($"计算飞行道具伤害 攻击力:{num} ");
					}
					break;
				}
				}
			}
			else
			{
				Debug.LogError("攻击时找不到状态对应的技能，检查表:" + currentStateName);
			}
		}
		return (num, item);
	}

	private void RemoveAIStatus(ESkeletonAnimation monster)
	{
		if (monster.IsBattleAIStatus(BattleAIStatus.游走))
		{
			RemoveBattleAIStatus(monster);
		}
	}

	private void RemoveBattleAIStatus(ESkeletonAnimation monster)
	{
		IEvent.EventSystem.Fire(EventName.RemoveAIStatus, monster, (BattleAIStatus)28);
	}

	public void SetBattleAIStatus(ESkeletonAnimation monster, BattleAIStatus battleAIStatus)
	{
		if (!monster.IsPlayer)
		{
			IEvent.EventSystem.Fire(EventName.SetAIStatus, monster, battleAIStatus);
		}
	}

	public void SetBattleAIStatusNone(ESkeletonAnimation monster)
	{
		if (!monster.IsPlayer)
		{
			SetBattleAIStatus(monster, BattleAIStatus.None);
		}
	}

	public void UpdateUI(ESkeletonAnimation monster, bool checkBoss = true)
	{
		BattleDataBehaviour battleDataBehaviour = monster.battleDataBehaviour;
		if (battleDataBehaviour == null)
		{
			return;
		}
		if (monster.IsPlayer)
		{
			tempImgInt = 0;
			targetImgFloat = (float)battleDataBehaviour.HP * 1f / (float)battleDataBehaviour.hpMax;
			DoTweener(barHero[tempImgInt], barHero[tempImgInt + 3]);
			if (monster.imageHP != null)
			{
				monster.imageHP.fillAmount = barHero[0].fillAmount;
				monster.imageHP2.fillAmount = barHero[3].fillAmount;
			}
			tempImgInt = 1;
			targetImgFloat = (float)monster.MP * 1f / (float)battleDataBehaviour.mpMax;
			DoTweener(barHero[tempImgInt], barHero[tempImgInt + 3]);
			tempImgInt = 2;
			targetImgFloat = (float)battleDataBehaviour.Energy * 1f / (float)battleDataBehaviour.energyMax;
			DoTweener(barHero[tempImgInt], barHero[tempImgInt + 3]);
			if (monster.imageTili != null)
			{
				monster.imageTili.fillAmount = barHero[tempImgInt].fillAmount;
				monster.imageTili2.fillAmount = barHero[5].fillAmount;
			}
			if (skillPointMax == -1)
			{
				skillPointMax = 10;
				if (monster.battleDataBehaviour != null && monster.battleDataBehaviour.battleData != null)
				{
					skillPointMax = monster.battleDataBehaviour.battleData.真气上限;
				}
			}
			transHeroSkillPointUI.SimplePool((monster.battleDataBehaviour.battleData.真气上限 > 10) ? 10 : monster.battleDataBehaviour.battleData.真气上限, delegate(Transform item, int index)
			{
				item.GetChild(0).gameObject.SetActive(value: true);
				item.GetChild(1).gameObject.SetActive(monster.skillPoint > index);
			});
			objSkillPoint2.SetActive(monster.battleDataBehaviour.battleData.真气上限 > 10);
			if (monster.battleDataBehaviour.battleData.真气上限 > 10)
			{
				transHeroSkillPointUI2.SimplePool(monster.battleDataBehaviour.battleData.真气上限 - 10, delegate(Transform item, int index)
				{
					item.GetChild(0).gameObject.SetActive(value: true);
					item.GetChild(1).gameObject.SetActive(monster.skillPoint > 10 + index);
				});
			}
			List<BattleBuffBase> listBuff = monster.GetAllBuffs();
			if (listBuff != null)
			{
				tempInt = listBuff.Count;
			}
			else
			{
				tempInt = 0;
			}
			transContentBuff.SimplePool(tempInt, delegate(Transform item, int index)
			{
				if (listBuff[index].showName == null)
				{
					item.gameObject.SetActive(value: false);
				}
				else
				{
					item.Find("TextName").GetComponent<Text>().text = listBuff[index].showName;
				}
			});
			int countCW = 0;
			if (monster.battleDataBehaviour.battleData.listCW != null)
			{
				if (listCW == null)
				{
					listCW = monster.battleDataBehaviour.battleData.listCW;
				}
				countCW = listCW.Count;
			}
			if (listCDCommom == null)
			{
				listCDCommom = new List<string>(6);
			}
			else
			{
				listCDCommom.Clear();
			}
			for (int num = 1; num <= 6; num++)
			{
				switch (num)
				{
				case 1:
					listCDCommom.Add(monster.GetAniamtionName(AnimationStatusCN.A1));
					break;
				case 2:
					listCDCommom.Add(monster.GetAniamtionName(AnimationStatusCN.B6));
					break;
				case 3:
					listCDCommom.Add(monster.GetAniamtionName(AnimationStatusCN.闪避));
					break;
				case 4:
					listCDCommom.Add(monster.GetAniamtionName(AnimationStatusCN.格挡));
					break;
				case 5:
					listCDCommom.Add(monster.GetAniamtionName(AnimationStatusCN.跳));
					break;
				case 6:
					listCDCommom.Add(monster.GetAniamtionName(AnimationStatusCN.爆气));
					break;
				}
			}
			transContentBtn2.SimplePool(6, delegate(Transform item, int index)
			{
				string text = null;
				GameObject gameObject = item.Find("ImageIcon").gameObject;
				GameObject gameObject2 = item.Find("ImageCD").gameObject;
				gameObject2.SetActive(value: false);
				gameObject.SetActive(value: false);
				if (index == 3 && (battleDataBehaviour.battleData.WeaponType == 11 || battleDataBehaviour.battleData.WeaponType == 14 || battleDataBehaviour.battleData.WeaponType == 12 || battleDataBehaviour.battleData.WeaponType == 6))
				{
					Singleton<NpcManager>.Instance.AllImageHui(gameObject.transform);
				}
				else
				{
					Singleton<NpcManager>.Instance.AllImageNoHui(gameObject.transform);
				}
				if (index < listCDCommom.Count)
				{
					tempStr = listCDCommom[index];
					if (!string.IsNullOrEmpty(tempStr))
					{
						BattleSkillData battleSkillData = null;
						BattleStateData battleStateData = null;
						if (index < 6)
						{
							battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByStateName(tempStr);
							if (battleSkillData == null)
							{
								switch (index)
								{
								case 3:
									battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByName("9000001");
									break;
								case 4:
									battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByName("9000003");
									break;
								case 5:
									battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByName("9000004");
									break;
								}
								if (battleSkillData == null)
								{
									return;
								}
							}
							tempInt = monster.GetCDTime(battleSkillData.name);
							text = battleSkillData.Icon;
							if (index == 0)
							{
								BattleQingjiSkillData qingjiData = Singleton<PlayerDataManager>.Instance.GetQingjiData(battleSkillData.name);
								if (qingjiData != null)
								{
									text = qingjiData.icon;
								}
							}
						}
						if (tempInt > 0)
						{
							gameObject2.SetActive(value: true);
							item.Find("ImageCD/TextCD").GetComponent<Text>().text = tempInt.ToString();
						}
						else
						{
							tempBool = false;
							battleStateData = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData.stateName);
							SkillProp skillPropBySkill = GamePlaySingleton<SkillPropManager>.Instance.GetSkillPropBySkill(_hero, battleSkillData.name);
							if (battleStateData != null)
							{
								int num4 = battleStateData.costTili;
								if (skillPropBySkill != null)
								{
									num4 = skillPropBySkill.EnergyCost;
								}
								if (!_hero.CanUseTili(num4, showTip: false))
								{
									tempBool = true;
								}
							}
							if (!tempBool && !_hero.CanUseSkillPoint(battleSkillData.stateName, showTip: false))
							{
								tempBool = true;
							}
							if (tempBool)
							{
								gameObject2.SetActive(value: true);
								item.Find("ImageCD/TextCD").GetComponent<Text>().text = string.Empty;
							}
						}
						if (!string.IsNullOrEmpty(text))
						{
							gameObject.SetActive(value: true);
							if (isFirstLoadPlayer)
							{
								Image component = gameObject.GetComponent<Image>();
								Singleton<GDataManager>.Instance.LoadIcon(component, text);
								string zhaoshiId = battleSkillData.name;
								if (index == 0)
								{
									BattleQingjiSkillData qingjiData2 = Singleton<PlayerDataManager>.Instance.GetQingjiData(battleSkillData.name);
									if (qingjiData2 != null)
									{
										zhaoshiId = qingjiData2.Id.ToString();
									}
								}
								TipsShowContect tipZhaoshi = GetTipZhaoshi(arrayESkillTipType2[index], zhaoshiId);
								item.GetComponent<CommonTips>().SetUiData(tipZhaoshi);
							}
						}
						item.Find("TextBtn").GetComponent<Text>();
					}
				}
			});
			transContentBtn.SimplePool(7, delegate(Transform item, int index)
			{
				GameObject gameObject = item.Find("ImageIcon").gameObject;
				GameObject gameObject2 = item.Find("ImageCD").gameObject;
				gameObject2.SetActive(value: false);
				gameObject.SetActive(value: false);
				if (index < countCW)
				{
					tempStr = listCW[index];
					if (!string.IsNullOrEmpty(tempStr))
					{
						BattleSkillData battleSkillData = null;
						if (index < 5)
						{
							battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(tempStr);
							if (battleSkillData == null)
							{
								return;
							}
							tempInt = monster.GetCDTime(battleSkillData.name);
						}
						else
						{
							if (index == 5)
							{
								tempStr = _hero.battleDataBehaviour.battleData.GetSkillNeiGong();
							}
							else
							{
								tempStr = _hero.battleDataBehaviour.battleData.GetSkillQingGong();
							}
							battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(tempStr);
							if (battleSkillData == null)
							{
								return;
							}
							tempInt = monster.GetCDTime(battleSkillData.name);
						}
						if (tempInt > 0)
						{
							gameObject2.SetActive(value: true);
							item.Find("ImageCD/TextCD").GetComponent<Text>().text = tempInt.ToString();
						}
						else
						{
							tempBool = false;
							if (Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData.stateName) != null && !_hero.CanUseCost(battleSkillData.stateName, showTip: false))
							{
								tempBool = true;
							}
							if (tempBool)
							{
								gameObject2.SetActive(value: true);
								item.Find("ImageCD/TextCD").GetComponent<Text>().text = string.Empty;
							}
						}
						if (string.IsNullOrEmpty(battleSkillData.Icon))
						{
							battleSkillData.Icon = "tricks/10100501";
						}
						if (!string.IsNullOrEmpty(battleSkillData.Icon))
						{
							gameObject.SetActive(value: true);
							if (isFirstLoadPlayer)
							{
								Image component = gameObject.GetComponent<Image>();
								Singleton<GDataManager>.Instance.LoadIcon(component, battleSkillData.Icon);
								TipsShowContect tipZhaoshi = GetTipZhaoshi(arrayESkillTipType[index], battleSkillData.name);
								item.GetComponent<CommonTips>().SetUiData(tipZhaoshi);
							}
						}
						item.Find("TextBtn").GetComponent<Text>();
					}
				}
			});
			transContentItem.SimplePool(2, delegate(Transform item, int index)
			{
				index += 7;
				GameObject gameObject = item.Find("UIXingliangItem").gameObject;
				GameObject gameObject2 = item.Find("ImageCD").gameObject;
				gameObject2.SetActive(value: false);
				if (index < countCW)
				{
					tempStr = listCW[index];
					if (string.IsNullOrEmpty(tempStr))
					{
						gameObject.SetActive(value: false);
					}
					else
					{
						tempInt = tempStr.ToInt();
						if (Singleton<GDataManager>.Instance.playerData != null)
						{
							tempInt2 = Singleton<GDataManager>.Instance.playerData.GetCountCanUseItem(tempInt);
							if (tempInt2 < 1)
							{
								gameObject.SetActive(value: false);
								return;
							}
						}
						GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(tempInt);
						if (gItemDataById == null)
						{
							gameObject.SetActive(value: false);
						}
						else
						{
							tempInt = monster.GetCDTime(tempStr);
							if (tempInt > 0)
							{
								gameObject2.SetActive(value: true);
								item.Find("ImageCD/TextCD").GetComponent<Text>().text = tempInt.ToString();
							}
							if (!string.IsNullOrEmpty(gItemDataById.icon))
							{
								gameObject.SetActive(value: true);
								if (isFirstLoadPlayer)
								{
									MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.GetMyItemData(gItemDataById.id);
									UIXingLiangItem component = gameObject.GetComponent<UIXingLiangItem>();
									if (component != null && myItemData != null)
									{
										component.SetUiData(myItemData, (int)gItemDataById.GetItemType(), _isXingLiang: true);
									}
								}
							}
							else
							{
								gameObject.SetActive(value: false);
							}
							item.Find("TextBtn").GetComponent<Text>();
						}
					}
				}
			});
			return;
		}
		if (checkBoss && monster.battleDataBehaviour.battleData.IsBoss && !monster.IsPlayerSide)
		{
			objItemEnemyBig.SetActive(!monster.IsDead());
			if (monster.IsDead())
			{
				if (monster.imageHP != null)
				{
					monster.imageHP.fillAmount = 0f;
					monster.imageHP2.fillAmount = 0f;
				}
				monsterBoss = null;
				return;
			}
			if (monsterBoss != monster)
			{
				if (StringTool.IsNoNullOrEmptyOrZero(monster.battleDataBehaviour.battleData.avatar))
				{
					setRoleAvatars[1].SetData(monster.battleDataBehaviour.battleData.avatar, RoleAvatarShowStrle.HeadFrame_3);
					setRoleAvatars[1].transform.localScale = new Vector3(0.95f, 0.95f, 0.95f);
					setRoleAvatars[1].gameObject.SetActive(value: true);
					imageHeaders[0].gameObject.SetActive(value: false);
				}
				else
				{
					setRoleAvatars[1].gameObject.SetActive(value: false);
					imageHeaders[0].gameObject.SetActive(value: true);
					if (!string.IsNullOrEmpty(monster.battleDataBehaviour.battleData.战斗头像))
					{
						Singleton<GDataManager>.Instance.LoadHeader(imageHeaders[0], monster.battleDataBehaviour.battleData.战斗头像);
					}
				}
			}
			monsterBoss = monster;
			tempInt = monster.indexId;
			targetImgFloat = (float)battleDataBehaviour.HP * 1f / (float)battleDataBehaviour.hpMax;
			float num2 = targetImgFloat;
			monster.DoTweener(monster.imageHP, monster.imageHP2, targetImgFloat);
			barEnemyBig[0].fillAmount = monster.imageHP.fillAmount;
			barEnemyBig[2].fillAmount = monster.imageHP2.fillAmount;
			tempInt = 4;
			targetImgFloat = (float)battleDataBehaviour.Energy * 1f / (float)battleDataBehaviour.energyMax;
			DoTweener(barEnemyBig[1], barEnemyBig[3]);
			if (monster.imageTili != null)
			{
				monster.DoTweenerTili(monster.imageTili, monster.imageTili2, targetImgFloat);
			}
			List<BossAddBuff> bossBuffBlood = monster.GetBossBuffBlood<BossAddBuff>();
			if (bossBuffBlood == null)
			{
				return;
			}
			{
				foreach (BossAddBuff item in bossBuffBlood)
				{
					if (item.myBloodShowBuffer >= num2)
					{
						item.SetValue(monster);
					}
				}
				return;
			}
		}
		if (monster.IsDead())
		{
			if (monster.imageHP != null)
			{
				monster.imageHP.fillAmount = 0f;
				monster.imageHP2.fillAmount = 0f;
			}
			monsterSmall = null;
			return;
		}
		tempInt = monster.indexId;
		targetImgFloat = (float)battleDataBehaviour.HP * 1f / (float)battleDataBehaviour.hpMax;
		float num3 = targetImgFloat;
		if (monster.battleDataBehaviour.battleData.IsPartner && battlePartner != null)
		{
			battlePartner.SetPartnerHp(monster, targetImgFloat);
		}
		monster.DoTweener(monster.imageHP, monster.imageHP2, targetImgFloat);
		tempInt = 5;
		targetImgFloat = (float)battleDataBehaviour.Energy * 1f / (float)battleDataBehaviour.energyMax;
		if (monster.imageTili != null)
		{
			if (monster.battleDataBehaviour.battleData.IsPartner && battlePartner != null)
			{
				battlePartner.SetPartnerTilI(monster, targetImgFloat);
			}
			monster.DoTweenerTili(monster.imageTili, monster.imageTili2, targetImgFloat);
		}
		List<BossAddBuff> bossBuffBlood2 = monster.GetBossBuffBlood<BossAddBuff>();
		if (bossBuffBlood2 == null)
		{
			return;
		}
		foreach (BossAddBuff item2 in bossBuffBlood2)
		{
			if (item2.myBloodShowBuffer >= num3)
			{
				item2.SetValue(monster);
			}
		}
	}

	private TipsShowContect GetTipZhaoshi(ESkillTipType estType, string zhaoshiId)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.tipsSkillData = new TipsSkillData();
		tipsShowContect.tipsSkillData.zhaoshiId = zhaoshiId;
		tipsShowContect.tipsSkillData.estType = estType;
		return tipsShowContect;
	}

	public void DoTweener(Image img1, Image img2)
	{
		tempImgFloat = img1.fillAmount;
		doTargetImgFloat = -1f;
		dicTweenerTargetAmount.TryGetValue(tempImgInt, out doTargetImgFloat);
		if (tempImgFloat != targetImgFloat && doTargetImgFloat != targetImgFloat)
		{
			doTargetImgFloat = targetImgFloat;
			dicTweenerTargetAmount[tempImgInt] = doTargetImgFloat;
			if (dicTweener.TryGetValue(tempImgInt, out tempTweener))
			{
				if (tempTweener != null)
				{
					tempTweener.Complete();
					tempTweener.Kill();
					tempTweener = null;
				}
				dicTweener.Remove(tempImgInt);
			}
			if (tempImgFloat > targetImgFloat)
			{
				img1.fillAmount = targetImgFloat;
				tempTweener = DOTween.To(() => img2.fillAmount, delegate(float value)
				{
					img2.fillAmount = value;
				}, targetImgFloat, 0.5f);
			}
			else
			{
				img2.fillAmount = targetImgFloat;
				tempTweener = DOTween.To(() => img1.fillAmount, delegate(float value)
				{
					img1.fillAmount = value;
				}, targetImgFloat, 0.5f);
			}
			dicTweener[tempImgInt] = tempTweener;
		}
		tempTweener = null;
	}

	public static Vector3 ToVector3(Vector2 vector2)
	{
		return new Vector3(vector2.x, vector2.y, 0f);
	}

	public void InitCameraPos()
	{
		Vector2 vector = cameraBattle.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
		Vector2 vector2 = cameraBattle.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));
		halfCameraViewX = (vector2.x - vector.x) * 0.5f;
		halfCameraViewY = (vector2.y - vector.y) * 0.5f;
		float num = minX + halfCameraViewX;
		float num2 = minY + halfCameraViewY;
		float num3 = maxX - halfCameraViewX;
		float num4 = maxY - halfCameraViewY;
		if (transPlayer != null)
		{
			Vector3 position = transPlayer.position;
			float num5 = position.x;
			if (num5 < num)
			{
				num5 = num;
			}
			else if (num5 > num3)
			{
				num5 = num3;
			}
			float num6 = position.y;
			if (num6 < num2)
			{
				num6 = num2;
			}
			else if (num6 > num4)
			{
				num6 = num4;
			}
			transCameraBattle.position = new Vector3(num5, num6, transCameraBattle.position.z);
		}
	}

	private void UpdateCameraPos()
	{
		if (transPlayer == null && transUpdateCameraPos == null)
		{
			return;
		}
		Vector3 position = transPlayer.position;
		if (transUpdateCameraPos != null)
		{
			position = transUpdateCameraPos.position;
		}
		Vector3 position2 = transCameraBattle.position;
		if (position.x > 0f)
		{
			if (position.x + halfCameraViewX > maxX)
			{
				cameraX = position2.x;
				if (cameraX + halfCameraViewX < maxX)
				{
					cameraX = maxX - halfCameraViewX;
				}
			}
			else
			{
				cameraX = position.x;
			}
		}
		else if (position.x - halfCameraViewX < minX)
		{
			cameraX = position2.x;
			if (cameraX - halfCameraViewX > minX)
			{
				cameraX = minX + halfCameraViewX;
			}
		}
		else
		{
			cameraX = position.x;
		}
		if (position.y > 0f)
		{
			if (position.y + halfCameraViewY > maxY)
			{
				cameraY = position2.y;
				if (cameraY + halfCameraViewY < maxY)
				{
					cameraY = maxY - halfCameraViewY;
				}
			}
			else
			{
				cameraY = position.y;
			}
		}
		else if (position.y - halfCameraViewY < minY)
		{
			cameraY = position2.y;
			if (cameraY - halfCameraViewY > minY)
			{
				cameraY = minY + halfCameraViewY;
			}
		}
		else
		{
			cameraY = position.y;
		}
		transCameraBattle.position = new Vector3(cameraX, cameraY, position2.z);
		if (!(Mathf.Abs(position.x) >= cameraMoveRange))
		{
			if (transBg2 != null)
			{
				transBg2.position = new Vector3((0f - position.x) * bgMoveSpeed2, transBg2.position.y);
			}
			if (transBg3 != null)
			{
				transBg3.position = new Vector3((0f - position.x) * bgMoveSpeed3, transBg3.position.y);
			}
			if (transBg4 != null)
			{
				transBg4.position = new Vector3((0f - position.x) * bgMoveSpeed3, transBg4.position.y);
			}
			if (transBg5 != null)
			{
				transBg5.position = new Vector3((0f - position.x) * bgMoveSpeed3, transBg5.position.y);
			}
		}
	}

	private void InitKeyCodeState()
	{
		if (dicKeyCodeState == null)
		{
			dicKeyCodeState = new Dictionary<KeyCode, string>();
		}
		if (dicKeyCodeState.Count == 0 && _hero.DefaultState != null)
		{
			string text = _hero.DefaultState.StateName.ToStringArray('/')[0];
			string text2 = null;
			for (int i = 1; i < 10; i++)
			{
				text2 = $"{text}/Skill{i}";
				dicKeyCodeState[(KeyCode)(256 + i)] = text2;
				dicKeyCodeState[(KeyCode)(48 + i)] = text2;
				Debug.LogError("skillName:" + text2);
			}
			text2 = text + "/Skill10";
			dicKeyCodeState[KeyCode.R] = text2;
			text2 = text + "/Skill11";
			dicKeyCodeState[KeyCode.F] = text2;
			text2 = text + "/Skill12";
			dicKeyCodeState[KeyCode.T] = text2;
		}
	}

	private void UpdateKeyCodeInput()
	{
		InitKeyCodeState();
		foreach (KeyValuePair<KeyCode, string> item in dicKeyCodeState)
		{
			if (Input.GetKeyDown(item.Key))
			{
				InputEventCache.EventType |= InputEventType.Skill;
				_hero.skillStateName = item.Value;
				Debug.LogError("UpdateKeyCodeInput _hero.skillStateName:" + item.Value);
			}
		}
	}

	private void UpdateInput()
	{
		if (_hero != null && _hero.IsPause)
		{
			return;
		}
		BattleInputControls.PlayerActions player = inputControls.Player;
		if (player.R.triggered || player.R.phase == InputActionPhase.Started)
		{
			InputEventCache.EventType |= InputEventType.Skill;
			_hero.skillStateName = "anqi/Skill5";
		}
		if (player.F.triggered || player.F.phase == InputActionPhase.Started)
		{
			InputEventCache.EventType |= InputEventType.Skill;
			_hero.skillStateName = "anqi/Skill3";
		}
		if (player.Move.phase == InputActionPhase.Started)
		{
			InputEventCache.EventType |= InputEventType.Run;
			InputEventCache.InputAxis = player.Move.ReadValue<Vector2>();
		}
		else if (player.Move.phase == InputActionPhase.Canceled)
		{
			InputEventCache.EventType |= InputEventType.Idle;
		}
		if (player.Move.phase == InputActionPhase.Waiting)
		{
			InputEventCache.EventType |= InputEventType.Idle;
		}
		_ = player.Move.phase;
		_ = 3;
		if (UnityEngine.EventSystems.EventSystem.current == null || !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
		{
			if (player.Attack.triggered || player.Attack.phase == InputActionPhase.Started)
			{
				InputEventCache.EventType |= InputEventType.Attack;
			}
			if (player.Attack2.triggered || player.Attack2.phase == InputActionPhase.Started || player.Attack2.phase == InputActionPhase.Performed)
			{
				InputEventCache.EventType |= InputEventType.Attack2;
			}
		}
		if (player.Skill1.triggered || player.Skill1.phase == InputActionPhase.Started)
		{
			InputEventCache.EventType |= InputEventType.Skill1;
		}
		if (player.Skill2.triggered || player.Skill2.phase == InputActionPhase.Started)
		{
			InputEventCache.EventType |= InputEventType.Skill2;
		}
		if (player.Skill3.triggered || player.Skill3.phase == InputActionPhase.Started)
		{
			InputEventCache.EventType |= InputEventType.Skill3;
		}
		if (player.Skill4.triggered || player.Skill4.phase == InputActionPhase.Started)
		{
			InputEventCache.EventType |= InputEventType.Skill4;
		}
		if (player.Skill5.triggered || player.Skill5.phase == InputActionPhase.Started)
		{
			InputEventCache.EventType |= InputEventType.Skill5;
		}
		if (player.Jump.triggered || player.Jump.phase == InputActionPhase.Started)
		{
			InputEventCache.EventType |= InputEventType.Jump;
		}
		if (player.GeDang.triggered || player.GeDang.phase == InputActionPhase.Started || player.GeDang.phase == InputActionPhase.Performed)
		{
			InputEventCache.EventType |= InputEventType.Gedang;
		}
		if (player.ShanBi.triggered || player.ShanBi.phase == InputActionPhase.Started)
		{
			InputEventCache.EventType |= InputEventType.ShanBi;
		}
	}

	private void PlaySoundFaill()
	{
		SoundManager.Instance.PlaySound("12028");
	}

	public void InitKeyCode()
	{
		List<KeyCode> listKeyCode = BattleData.listKeyCode;
		List<KeyCode> listKeyCode2 = BattleData.listKeyCode2;
		List<KeyCode> listKeyCodeDirection = BattleData.listKeyCodeDirection;
		List<KeyCode> listKeyCodeDirection2 = BattleData.listKeyCodeDirection2;
		listKeyCode.Clear();
		listKeyCode2.Clear();
		listKeyCodeDirection.Clear();
		listKeyCodeDirection2.Clear();
		InfoSettingData infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
		if (infoSettingData != null)
		{
			(KeyCode, KeyCode) tuple = infoSettingData.GetKeyCode(infoSettingData.up);
			listKeyCodeDirection.Add(tuple.Item1);
			listKeyCodeDirection2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.down);
			listKeyCodeDirection.Add(tuple.Item1);
			listKeyCodeDirection2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.left);
			listKeyCodeDirection.Add(tuple.Item1);
			listKeyCodeDirection2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.right);
			listKeyCodeDirection.Add(tuple.Item1);
			listKeyCodeDirection2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.block);
			listKeyCodeDirection.Add(tuple.Item1);
			listKeyCodeDirection2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.leap);
			listKeyCodeDirection.Add(tuple.Item1);
			listKeyCodeDirection2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.breakOut);
			listKeyCodeDirection.Add(tuple.Item1);
			listKeyCodeDirection2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.skill1);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.skill2);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.skill3);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.skill4);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.skill5);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.magic);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.qingKung);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.icon1);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.icon2);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.putten);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.thump);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
			tuple = infoSettingData.GetKeyCode(infoSettingData.jump);
			listKeyCode.Add(tuple.Item1);
			listKeyCode2.Add(tuple.Item2);
		}
		for (int i = 0; i < transContentBtn.childCount; i++)
		{
			SetShowSkillLabel(i, transContentBtn, infoSettingData);
		}
		for (int j = 0; j < transContentBtn2.childCount; j++)
		{
			SetShowSkillLabel(j, transContentBtn2, infoSettingData);
		}
		for (int k = 0; k < transContentItem.childCount; k++)
		{
			SetShowSkillLabel(k, transContentItem, infoSettingData);
		}
	}

	private void SetShowSkillLabel(int index, Transform parent, InfoSettingData infoSettingData)
	{
		ControllerUILabel component = parent.GetChild(index).GetComponent<ControllerUILabel>();
		if (component != null)
		{
			if (MonoSingleton<GameInputManager>.Instance.Controller != null && MonoSingleton<GameInputManager>.Instance.Controller.type == ControllerType.Joystick)
			{
				component.SetGamepadLabelTxt();
			}
			else if (infoSettingData != null)
			{
				component.SetInputData(infoSettingData);
			}
		}
	}

	public Transform ShowNumText(int num, Vector3 pos, int index = 0, float aliveTime = 1f)
	{
		string tempName = null;
		if (listNameNumText == null)
		{
			listNameNumText = new List<string>(transTextNum.Length);
			Transform[] array = transTextNum;
			foreach (Transform transform in array)
			{
				tempName = transform.name;
				listNameNumText.Add(tempName);
				ObjectPool.Instance.PutObjToPool(transform, tempName);
			}
		}
		if (listNameNumText.Count <= index)
		{
			return null;
		}
		tempName = listNameNumText[index];
		Transform damageText = ObjectPool.Instance.GetObjByName(tempName);
		damageText.gameObject.SetActive(value: true);
		damageText.position = pos;
		damageText.SetParent(transCanvasHUD, worldPositionStays: false);
		Vector3 localPosition = WorldPointToUILocalPoint(pos);
		damageText.localPosition = localPosition;
		damageText.localScale = Vector3.one;
		damageText.localEulerAngles = Vector3.zero;
		damageText.GetComponent<Text>().text = ((num > 0) ? $"+ {num}" : $"- {Mathf.Abs(num)}");
		DOTweenAnimation[] arrayDOTweenAnimation = damageText.GetComponents<DOTweenAnimation>();
		DOTweenAnimation[] array2 = arrayDOTweenAnimation;
		foreach (DOTweenAnimation dOTweenAnimation in array2)
		{
			if (dOTweenAnimation.isValid)
			{
				dOTweenAnimation.CreateTween();
				dOTweenAnimation.tween.Play();
			}
		}
		this.DelayDoSomething(aliveTime, delegate
		{
			ObjectPool.Instance.PutObjToPool(damageText, tempName);
			DOTweenAnimation[] array3 = arrayDOTweenAnimation;
			foreach (DOTweenAnimation obj in array3)
			{
				obj.tween.Rewind();
				obj.tween.Kill();
			}
		});
		return damageText;
	}

	public void ShowPlayerAddHP(int num, float aliveTime = 1f)
	{
		transAddHp.gameObject.SetActive(value: false);
		transAddHp.GetComponent<Text>().text = ((num > 0) ? $"+{num}" : $"-{Mathf.Abs(num)}");
		transAddHp.gameObject.SetActive(value: true);
	}

	public void ShowTextShanbi(ESkeletonAnimation hero)
	{
		ShowTextTip("未命中", MyDataHelper.BattleTextColorType.蓝色, hero);
	}

	public void ShowTextWuDi(ESkeletonAnimation hero)
	{
		ShowTextTip(WordManager.Singleton.Open ? "onfaer " : "目标无敌", MyDataHelper.BattleTextColorType.蓝色, hero);
	}

	public void ShowTextBaoJi(ESkeletonAnimation hero)
	{
		ShowTextTip("暴击", MyDataHelper.BattleTextColorType.紫色, hero);
	}

	public void ShowTextTanFan(ESkeletonAnimation hero)
	{
		ShowTextTip("弹反", MyDataHelper.BattleTextColorType.紫色, hero);
	}

	public void ShowTextGedang(ESkeletonAnimation hero)
	{
		ShowTextTip("格挡", MyDataHelper.BattleTextColorType.黄色, hero);
	}

	public void ShowTextTip(string showText, MyDataHelper.BattleTextColorType colorType, ESkeletonAnimation hero)
	{
		if (showText != null && !(hero == null))
		{
			ShowTextTip(showText, colorType, hero._transform.position + Vector3.up);
		}
	}

	public void ShowTextTip(string showText, MyDataHelper.BattleTextColorType colorType, Vector3 pos)
	{
		if (showText == null || MyDataHelper.Instance == null)
		{
			return;
		}
		string tempName = null;
		if (!dicKeyColorType.TryGetValue(colorType, out tempName))
		{
			Transform transTextTip = MyDataHelper.Instance.GetTransTextTip(colorType);
			tempName = transTextTip.name;
			dicKeyColorType[colorType] = tempName;
			ObjectPool.Instance.PutObjToPool(transTextTip, tempName);
		}
		Transform damageText = ObjectPool.Instance.GetObjByName(tempName);
		if (!(damageText == null))
		{
			damageText.gameObject.SetActive(value: true);
			damageText.localEulerAngles = Vector3.zero;
			damageText.GetComponent<Text>().text = showText;
			damageText.localScale = Vector3.one * 0.18f;
			damageText.SetParent(transCanvasHUD, worldPositionStays: false);
			Vector3 localPosition = WorldPointToUILocalPoint(pos);
			damageText.localPosition = localPosition;
			DOTweenAnimation DOTweenAnimation = damageText.GetComponent<DOTweenAnimation>();
			if (DOTweenAnimation.isValid)
			{
				DOTweenAnimation.CreateTween();
				DOTweenAnimation.tween.Play();
			}
			this.DelayDoSomething(0.5f, delegate
			{
				ObjectPool.Instance.PutObjToPool(damageText, tempName);
				DOTweenAnimation.tween.Rewind();
				DOTweenAnimation.tween.Kill();
			});
		}
	}

	private Vector3 WorldPointToUILocalPoint(Vector3 point)
	{
		if (rectTransformCanvasHUD == null)
		{
			rectTransformCanvasHUD = transCanvasHUD.GetComponent<RectTransform>();
		}
		Vector3 vector = Camera.main.WorldToScreenPoint(point);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransformCanvasHUD, vector, cameraBattle, out var localPoint);
		return localPoint;
	}

	public void ResumeAvatar()
	{
		LogTool.TLog($"Battle ResumeAvatar: {IsPause}");
		SetPause(_IsPause: false);
		foreach (ESkeletonAnimation monster in _monsters)
		{
			if (!monster.IsDead())
			{
				monster.ResumeAI();
			}
		}
	}

	public void PauseAvatar()
	{
		LogTool.TLog($"Battle PauseAvatar: {IsPause}");
		if (!IsPause)
		{
			EnemeyStopRun();
			SetPause(_IsPause: true);
		}
	}

	public void EnemeyStopRun()
	{
		if (_monsters == null)
		{
			return;
		}
		foreach (ESkeletonAnimation monster in _monsters)
		{
			monster.PlayIdle();
			monster.StopAI();
		}
	}

	public void ShowBattleResult(bool isWin)
	{
		if (!hasEndBattle)
		{
			hasEndBattle = true;
			if (UIManager.Instance != null)
			{
				UIManager.Instance.ClearTips();
			}
			this.DelayDoSomething(2f, delegate
			{
				objCanvasBattleNew.SetActive(value: false);
				objBattleResult.SetActive(value: true);
				BattleResult.Instance.ShowResult(isWin);
			});
			BattleController.Singleton.PlayAllAI(open: false);
		}
	}

	public ESkeletonAnimation FindAEnemy(ESkeletonAnimation hero, float distanceX, float distanceY, bool onlyBerfore)
	{
		Transform transParent = hero._transParent;
		Vector3 pos = transParent.position;
		listEnemy.Clear();
		foreach (ESkeletonAnimation monster in _monsters)
		{
			if (hero.IsPlayerSide != monster.IsPlayerSide && !monster.IsDead() && monster._gameObject.activeInHierarchy)
			{
				Vector3 position = monster._transParent.position;
				if (!(Mathf.Abs(pos.y - position.y) > distanceY) && !(Mathf.Abs(pos.x - position.x) > distanceX))
				{
					listEnemy.Add(monster);
				}
			}
		}
		ESkeletonAnimation result = null;
		if (listEnemy.Count > 0)
		{
			listEnemyPre.Clear();
			bool flag = hero.skeleton.ScaleX > 0f;
			foreach (ESkeletonAnimation item in listEnemy)
			{
				Vector3 position = item._transParent.position;
				if (flag)
				{
					if (position.x >= pos.x)
					{
						listEnemyPre.Add(item);
					}
				}
				else if (position.x <= pos.x)
				{
					listEnemyPre.Add(item);
				}
			}
			if (listEnemyPre.Count > 0)
			{
				listEnemyPre.Sort(delegate(ESkeletonAnimation a, ESkeletonAnimation b)
				{
					Vector3 position2 = a._transParent.position;
					Vector3 position3 = b._transParent.position;
					return (int)(Mathf.Abs(position2.x - pos.x) * 10000f - Mathf.Abs(position3.x - pos.x) * 10000f);
				});
				result = listEnemyPre[0];
				listEnemyPre.Clear();
			}
			else if (!onlyBerfore)
			{
				listEnemy.Sort(delegate(ESkeletonAnimation a, ESkeletonAnimation b)
				{
					Vector3 position2 = a._transParent.position;
					Vector3 position3 = b._transParent.position;
					return (int)(Mathf.Abs(position2.x - pos.x) * 10000f - Mathf.Abs(position3.x - pos.x) * 10000f);
				});
				result = listEnemy[0];
			}
			listEnemy.Clear();
		}
		return result;
	}

	public bool IsLittleEnemyDied(ESkeletonAnimation hero)
	{
		foreach (ESkeletonAnimation monster in _monsters)
		{
			if (!monster.IsDead() && !(monster == hero) && !monster.IsPlayerSide && !monster.battleDataBehaviour.battleData.IsBoss)
			{
				return false;
			}
		}
		return true;
	}

	public ESkeletonAnimation FindAEnemy(ESkeletonAnimation hero, bool onlyBerfore = false)
	{
		if (hero == null)
		{
			return null;
		}
		if (BattleJiaoBenData == null)
		{
			if (hero.beiBiaojiESkeletonList != null && hero.beiBiaojiESkeletonList.Count > 0)
			{
				List<ESkeletonAnimation> beiBiaojiESkeletonList = hero.beiBiaojiESkeletonList.Where((ESkeletonAnimation m) => !m.IsDeadNew()).ToList();
				hero.beiBiaojiESkeletonList = beiBiaojiESkeletonList;
			}
			else
			{
				hero.beiBiaojiESkeletonList = new List<ESkeletonAnimation>();
			}
			if ((bool)hero.muBiaoESkeleton)
			{
				if (!hero.muBiaoESkeleton.IsDeadNew())
				{
					if (!hero.muBiaoESkeleton.beiBiaojiESkeletonList.Contains(hero))
					{
						hero.muBiaoESkeleton.beiBiaojiESkeletonList.Add(hero);
					}
					return hero.muBiaoESkeleton;
				}
				hero.muBiaoESkeleton = null;
			}
			if (!hero.muBiaoESkeleton)
			{
				if (hero.beiBiaojiESkeletonList != null && hero.beiBiaojiESkeletonList.Count > 0)
				{
					List<ESkeletonAnimation> list = battlePartner.CheckPartnerActive();
					if (hero.beiBiaojiESkeletonList[0].IsPlayer && hero.beiBiaojiESkeletonList[0].battleDataBehaviour.battleData.isYuanCheng() && list.Count > 0)
					{
						int index = UnityEngine.Random.Range(0, list.Count);
						hero.muBiaoESkeleton = list[index];
						if (!list[index].beiBiaojiESkeletonList.Contains(hero))
						{
							list[index].beiBiaojiESkeletonList.Add(hero);
						}
						return list[index];
					}
					hero.muBiaoESkeleton = hero.beiBiaojiESkeletonList[0];
					if (!hero.beiBiaojiESkeletonList[0].beiBiaojiESkeletonList.Contains(hero))
					{
						hero.beiBiaojiESkeletonList[0].beiBiaojiESkeletonList.Add(hero);
					}
					return hero.beiBiaojiESkeletonList[0];
				}
				int num = 0;
				if (hero.IsPlayer || hero.battleDataBehaviour.battleData.IsPartner || hero.IsPlayerSide)
				{
					List<ESkeletonAnimation> list2 = _monsters.Where((ESkeletonAnimation m) => m.battleDataBehaviour.battleData.IsEnemy).ToList();
					if (list2.Contains(_hero))
					{
						list2.Remove(_hero);
					}
					if (list2.Count == 0)
					{
						return null;
					}
					num = UnityEngine.Random.Range(0, list2.Count);
					hero.muBiaoESkeleton = list2[num];
					if (!list2[num].beiBiaojiESkeletonList.Contains(hero))
					{
						list2[num].beiBiaojiESkeletonList.Add(hero);
					}
					return list2[num];
				}
				List<ESkeletonAnimation> list3 = ((battlePartner != null) ? battlePartner.CheckPartnerActive() : new List<ESkeletonAnimation>());
				if (list3.Count == 0)
				{
					hero.muBiaoESkeleton = _hero;
					if (!_hero.beiBiaojiESkeletonList.Contains(hero))
					{
						_hero.beiBiaojiESkeletonList.Add(hero);
					}
					return _hero;
				}
				num = UnityEngine.Random.Range(0, list3.Count + 1);
				if (num < list3.Count)
				{
					hero.muBiaoESkeleton = list3[num];
					if (!list3[num].beiBiaojiESkeletonList.Contains(hero))
					{
						list3[num].beiBiaojiESkeletonList.Add(hero);
					}
					return list3[num];
				}
				if (_hero.battleDataBehaviour.battleData.isYuanCheng())
				{
					num = UnityEngine.Random.Range(0, list3.Count);
					hero.muBiaoESkeleton = list3[num];
					if (!list3[num].beiBiaojiESkeletonList.Contains(hero))
					{
						list3[num].beiBiaojiESkeletonList.Add(hero);
					}
					return list3[num];
				}
				hero.muBiaoESkeleton = _hero;
				if (!_hero.beiBiaojiESkeletonList.Contains(hero))
				{
					_hero.beiBiaojiESkeletonList.Add(hero);
				}
				return _hero;
			}
		}
		if (!hero && _hero.IsDeadNew())
		{
			Debug.LogError("BattleARPG.Instance._hero 主角死亡后面");
		}
		ESkeletonAnimation eSkeletonAnimation = null;
		Transform transParent = hero._transParent;
		Vector3 pos = transParent.position;
		listEnemy.Clear();
		foreach (ESkeletonAnimation monster in _monsters)
		{
			if (hero.IsPlayerSide != monster.IsPlayerSide && !monster.IsDeadNew() && !monster.IsPause && monster._gameObject.activeInHierarchy)
			{
				listEnemy.Add(monster);
			}
		}
		if (listEnemy.Count > 0)
		{
			listEnemyPre.Clear();
			bool flag = hero.skeleton.ScaleX > 0f;
			foreach (ESkeletonAnimation item in listEnemy)
			{
				Vector3 position = item._transParent.position;
				if (flag)
				{
					if (position.x >= pos.x)
					{
						listEnemyPre.Add(item);
					}
				}
				else if (position.x <= pos.x)
				{
					listEnemyPre.Add(item);
				}
			}
			if (listEnemyPre.Count > 0)
			{
				listEnemyPre.Sort(delegate(ESkeletonAnimation a, ESkeletonAnimation b)
				{
					Vector3 position2 = a._transParent.position;
					Vector3 position3 = b._transParent.position;
					return (int)(Mathf.Abs(position2.x - pos.x) * 10000f - Mathf.Abs(position3.x - pos.x) * 10000f);
				});
				eSkeletonAnimation = listEnemyPre[0];
				listEnemyPre.Clear();
			}
			else if (!onlyBerfore)
			{
				listEnemy.Sort(delegate(ESkeletonAnimation a, ESkeletonAnimation b)
				{
					Vector3 position2 = a._transParent.position;
					Vector3 position3 = b._transParent.position;
					return (int)(Mathf.Abs(position2.x - pos.x) * 10000f - Mathf.Abs(position3.x - pos.x) * 10000f);
				});
				eSkeletonAnimation = listEnemy[0];
			}
			listEnemy.Clear();
		}
		hero.muBiaoESkeleton = eSkeletonAnimation;
		if (!eSkeletonAnimation.beiBiaojiESkeletonList.Contains(hero))
		{
			eSkeletonAnimation.beiBiaojiESkeletonList.Add(hero);
		}
		DeBugHelper.LogError(hero.battleDataBehaviour.battleData.nameShow + "的攻击目标是" + hero.muBiaoESkeleton.battleDataBehaviour.battleData.nameShow);
		return eSkeletonAnimation;
	}

	private void UpdateRoleScale()
	{
		if (_monsters == null)
		{
			return;
		}
		foreach (ESkeletonAnimation monster in _monsters)
		{
			posRole = cameraBattle.WorldToViewportPoint(monster._transParent.position);
			tempFloat = posRole.y;
			if (tempFloat > 0.5f)
			{
				tempFloat = 0.5f;
			}
			tempFloat /= 0.5f;
			monster._transParent.localScale = localScale * (1f + Mathf.Lerp(0.2f, -0.2f, tempFloat));
		}
	}

	private void SetLayer()
	{
		if (_monsters == null)
		{
			return;
		}
		HashSetLayer.Clear();
		foreach (ESkeletonAnimation monster in _monsters)
		{
			if (monster._transParent.gameObject.activeSelf)
			{
				tempInt = monster.GetLayer();
				while (HashSetLayer.Contains(tempInt))
				{
					tempInt += 4;
				}
				HashSetLayer.Add(tempInt);
				monster.SetLayer(tempInt);
			}
		}
	}

	private void LateUpdate()
	{
		if (GameManager.Instance.isTestBattle || SteamHelper.IsDebugBranch)
		{
			TestBattle();
		}
		SetLayer();
		EscHelp();
	}

	public bool CanEntryAttackState(bool IsPlayerSide)
	{
		if (IsPlayerSide)
		{
			return true;
		}
		return (EHardLevel)Singleton<GDataManager>.Instance.playerData.gameLv switch
		{
			EHardLevel.Easy => listEnemyAttackState.Count < 2, 
			EHardLevel.Normal => listEnemyAttackState.Count < 3, 
			EHardLevel.Hard => listEnemyAttackState.Count < 4, 
			EHardLevel.Hardest => listEnemyAttackState.Count < 5, 
			_ => listEnemyAttackState.Count < countCanAttackCharater, 
		};
	}

	public void EntryAttackState(ESkeletonAnimation hero)
	{
		if (!(hero == null))
		{
			if (hero.IsPlayerSide)
			{
				listPlayerSideAttackState.Add(hero);
			}
			else
			{
				listEnemyAttackState.Add(hero);
			}
		}
	}

	public void ExitAttackState(ESkeletonAnimation hero)
	{
		if (!(hero == null))
		{
			if (hero.IsPlayerSide)
			{
				listPlayerSideAttackState.Remove(hero);
			}
			else
			{
				listEnemyAttackState.Remove(hero);
			}
		}
	}

	public void ShowHelp()
	{
		MonoSingleton<GameInputManager>.Instance.isShowBattleHelp = true;
		objHelp.SetActive(value: true);
		Pause();
	}

	public void HideHelp()
	{
		MonoSingleton<GameInputManager>.Instance.isShowBattleHelp = false;
		objHelp.SetActive(value: false);
		Resume();
	}

	public void ShowOrHideHelp()
	{
		if (objHelp != null)
		{
			if (objHelp.activeSelf)
			{
				HideHelp();
			}
			else
			{
				ShowHelp();
			}
		}
	}

	private void EscHelp()
	{
		List<string> battleEvents = GameEventManager.Instance.BattleEvents;
		Player player = MonoSingleton<GameInputManager>.Instance.Player;
		if (Input.GetKeyDown(KeyCode.Escape) || player.GetButtonDown(battleEvents[4]))
		{
			if (hasEndBattle)
			{
				return;
			}
			ShowOrHideUISystemMenu();
		}
		if (!player.GetButtonDown(battleEvents[23]) || hasEndBattle || GamePlaySingleton<BattleDungeonManager>.Instance.initParams.mode != BattleDungeonInitParams.Mode.PracticeRoom)
		{
			return;
		}
		UIPracticeRoom uIPracticeRoom = UnityEngine.Object.FindObjectOfType<UIPracticeRoom>();
		if (uIPracticeRoom != null)
		{
			if (uIPracticeRoom.gameObject.activeSelf && uIPracticeRoom.IsShow)
			{
				uIPracticeRoom.ShowSettingPanel(isShow: false);
			}
			if (uIPracticeRoom.gameObject.activeSelf && !uIPracticeRoom.IsShow)
			{
				uIPracticeRoom.ShowSettingPanel(isShow: true);
			}
		}
	}

	public void ShowUISystemMenu()
	{
		if (Time.timeScale != 0f)
		{
			Pause();
			if (_viewData == null)
			{
				_viewData = new SystemMenuViewData();
			}
			_viewData.IsBattle = true;
			_viewData.MenuType = ESystemMenuType.Battle;
			UIManager.Instance.ShowUI<UISystemMenu>(_viewData);
		}
	}

	private void ShowOrHideUISystemMenu()
	{
		if (objHelp.activeSelf)
		{
			HideHelp();
			return;
		}
		Transform uI = UIManager.Instance.GetUI("UIGameArchive");
		if (uI != null && uI.gameObject.activeSelf)
		{
			UIManager.Instance.CloseUI("UIGameArchive");
			Resume();
			return;
		}
		Transform uI2 = UIManager.Instance.GetUI("UITip");
		if (uI2 != null && uI2.gameObject.activeSelf)
		{
			uI2.gameObject.SetActive(value: false);
			UIManager.Instance.CloseUI("UISystemMenu");
			Resume();
			return;
		}
		UIPracticeRoom uIPracticeRoom = UnityEngine.Object.FindObjectOfType<UIPracticeRoom>();
		if (uIPracticeRoom != null && uIPracticeRoom.gameObject.activeSelf && uIPracticeRoom.IsShow)
		{
			uIPracticeRoom.ShowSettingPanel(isShow: false);
		}
		else if (UIManager.Instance.HaveOpenUI("UISystemMenu"))
		{
			UIManager.Instance.CloseUI("UISystemMenu");
			Resume();
		}
		else
		{
			ShowUISystemMenu();
		}
	}

	private void TestBattle()
	{
		if (Input.GetKey(KeyCode.LeftControl))
		{
			if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
			{
				ShowBattleResult(isWin: true);
			}
			else if (Input.GetKeyDown(KeyCode.F))
			{
				ShowBattleResult(isWin: false);
			}
			if (Input.GetKeyDown(KeyCode.M))
			{
				_hero.OnChangeSkillPoint(10);
			}
			if (Input.GetKeyDown(KeyCode.Q))
			{
				_hero.battleDataBehaviour.HP = 100000;
				_hero.OnChangeSkillPoint(10);
				_hero.OnChangeEnergy(1000);
			}
		}
	}

	private void ShakeCamera()
	{
		_ = shakeCamera == null;
	}

	private void ShakeCameraGeDang()
	{
		_ = shakeCamera == null;
	}

	public int GetComboCount()
	{
		int result = 0;
		switch (BattleController.Singleton.Level)
		{
		case -1:
			result = 10;
			break;
		case 0:
			result = 15;
			break;
		case 1:
			result = 25;
			break;
		case 2:
			result = 35;
			break;
		}
		return result;
	}

	public ESkeletonAnimation FindEnemy_MinHp()
	{
		if (_monsters == null)
		{
			Debug.LogWarning("Monsters collection is null.");
			return null;
		}
		ESkeletonAnimation eSkeletonAnimation = null;
		int num = int.MaxValue;
		try
		{
			foreach (ESkeletonAnimation monster in _monsters)
			{
				if (monster.battleDataBehaviour.HP > 0 && !monster.IsPlayer && monster.battleDataBehaviour != null && monster.battleDataBehaviour.HP < num)
				{
					num = monster.battleDataBehaviour.HP;
					eSkeletonAnimation = monster;
				}
			}
			if (eSkeletonAnimation != null)
			{
				Debug.LogWarning("血量最低的敌人：" + eSkeletonAnimation.transform.parent.position.ToString());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Error finding enemy with minimum HP: " + ex.Message);
			return null;
		}
		return eSkeletonAnimation;
	}

	public List<ESkeletonAnimation> FindPartners()
	{
		return Instance.Dungeon.DungeonRuntimeData.actors.Where((ESkeletonAnimation _) => _.battleDataBehaviour.battleData.IsPartner).ToList();
	}

	public List<ESkeletonAnimation> FindEnemy()
	{
		return Instance.Dungeon.DungeonRuntimeData.actors.Where((ESkeletonAnimation _) => !_.IsPlayerSide && !_.IsPlayer).ToList();
	}

	public ESkeletonAnimation FindAnRandomEnemy()
	{
		List<ESkeletonAnimation> list = FindEnemy();
		if (list == null || list.Count == 0)
		{
			return null;
		}
		int index = new System.Random().Next(list.Count);
		return list[index];
	}

	public void ZaoYiResult(int value)
	{
		AddWeaponZaoyi(value);
		AddPartnersWeaponZaoyi(value);
	}

	public bool CheckZaoyiFull(int ID, NPCData npc = null)
	{
		if (ID == 0)
		{
			return true;
		}
		float num = 1f;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (npc != null)
		{
			if (npc.m_aptitudeData.Count > ID - 1)
			{
				num = ((npc.m_aptitudeData[ID - 1] == 0f) ? 1f : npc.m_aptitudeData[ID - 1]);
			}
			return (int)(num * 10f * (float)Singleton<GDataManager>.Instance.GetWuqiTypeData(ID).formula) <= npc.wqzy[ID];
		}
		if (playerData.m_aptitudeData.Count > ID - 1)
		{
			num = ((playerData.m_aptitudeData[ID - 1] == 0f) ? 1f : playerData.m_aptitudeData[ID - 1]);
		}
		return (int)(num * 10f * (float)Singleton<GDataManager>.Instance.GetWuqiTypeData(ID).formula) <= playerData.wqzy[ID];
	}

	public void AddWeaponZaoyi(int Value)
	{
		try
		{
			int ID = Singleton<GDataManager>.Instance.playerData?.GetWeaponId() ?? 0;
			if (ID == 0)
			{
				return;
			}
			List<float> aptitudeData = Singleton<GDataManager>.Instance.playerData.m_aptitudeData;
			int MaxValue = ((aptitudeData != null && aptitudeData.Count >= ID) ? ((int)((Singleton<GDataManager>.Instance.playerData.m_aptitudeData[ID - 1] + 0.05f) * 10f) * Singleton<GDataManager>.Instance.GetWuqiTypeData(ID).formula) : 99999);
			Debug.Log("当前您所能接受的造诣最大值：" + MaxValue);
			Debug.Log("您增加了" + ID + "号武器的造诣：" + Value);
			Singleton<GDataManager>.Instance.playerData.wqzy.Let(delegate(Dictionary<int, int> wqzy)
			{
				wqzy.IfTrue((Dictionary<int, int> dic) => dic.ContainsKey(ID), delegate(Dictionary<int, int> dic)
				{
					dic[ID] += Value;
				}, delegate(Dictionary<int, int> dic)
				{
					dic.Add(ID, Value);
				});
			});
			Singleton<GDataManager>.Instance.playerData.wqzy[ID].IfTrue((int currentValue) => currentValue > MaxValue, delegate(int currentValue)
			{
				Debug.Log("您的资质愚钝，溢出的" + (currentValue - MaxValue) + "点造诣被茂源吃掉了!");
				Singleton<GDataManager>.Instance.playerData.wqzy[ID] = MaxValue;
			}, delegate
			{
			});
			if (Singleton<GDataManager>.Instance.playerData.m_myNxSkillList != null && Singleton<GDataManager>.Instance.playerData.m_myNxSkillList.Count > 0)
			{
				AddNGZaoyi(Value);
			}
			if (Singleton<GDataManager>.Instance.playerData.m_myQgSkillList != null && Singleton<GDataManager>.Instance.playerData.m_myQgSkillList.Count > 0)
			{
				AddQGZaoyi(Value);
			}
		}
		catch (Exception)
		{
			Debug.LogError("造诣异常！");
		}
		CheckPlayerZaoyiChengJiu();
	}

	public void AddNGZaoyi(int Value)
	{
		int ID = 7;
		List<float> aptitudeData = Singleton<GDataManager>.Instance.playerData.m_aptitudeData;
		int MaxValue = ((aptitudeData != null && aptitudeData.Count >= ID) ? ((int)(Singleton<GDataManager>.Instance.playerData.m_aptitudeData[ID - 1] * 10f) * Singleton<GDataManager>.Instance.GetWuqiTypeData(ID).formula) : 99999);
		Singleton<GDataManager>.Instance.playerData.wqzy.Let(delegate(Dictionary<int, int> wqzy)
		{
			wqzy.IfTrue((Dictionary<int, int> dic) => dic.ContainsKey(ID), delegate(Dictionary<int, int> dic)
			{
				dic[ID] += Value;
			}, delegate(Dictionary<int, int> dic)
			{
				dic.Add(ID, Value);
			});
		});
		Singleton<GDataManager>.Instance.playerData.wqzy[ID].IfTrue((int currentValue) => currentValue > MaxValue, delegate
		{
			Singleton<GDataManager>.Instance.playerData.wqzy[ID] = MaxValue;
		}, delegate
		{
		});
	}

	public void AddQGZaoyi(int Value)
	{
		int ID = 8;
		List<float> aptitudeData = Singleton<GDataManager>.Instance.playerData.m_aptitudeData;
		int MaxValue = ((aptitudeData != null && aptitudeData.Count >= ID) ? ((int)(Singleton<GDataManager>.Instance.playerData.m_aptitudeData[ID - 1] * 10f) * Singleton<GDataManager>.Instance.GetWuqiTypeData(ID).formula) : 99999);
		Singleton<GDataManager>.Instance.playerData.wqzy.Let(delegate(Dictionary<int, int> wqzy)
		{
			wqzy.IfTrue((Dictionary<int, int> dic) => dic.ContainsKey(ID), delegate(Dictionary<int, int> dic)
			{
				dic[ID] += Value;
			}, delegate(Dictionary<int, int> dic)
			{
				dic.Add(ID, Value);
			});
		});
		Singleton<GDataManager>.Instance.playerData.wqzy[ID].IfTrue((int currentValue) => currentValue > MaxValue, delegate
		{
			Singleton<GDataManager>.Instance.playerData.wqzy[ID] = MaxValue;
		}, delegate
		{
		});
	}

	private void CheckPlayerZaoyiChengJiu()
	{
		Dictionary<int, int> wqzy = Singleton<GDataManager>.Instance.playerData.wqzy;
		if (wqzy == null)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in wqzy)
		{
			if (item.Key != 7 && item.Key != 8 && item.Value >= 300)
			{
				num++;
			}
		}
		if (num >= 1)
		{
			IEvent.EventSystem.Fire(EventName.OnChengJiu, ChengJiuType.ChengJiu_25);
		}
		if (num >= 3)
		{
			IEvent.EventSystem.Fire(EventName.OnChengJiu, ChengJiuType.ChengJiu_26);
		}
		if (num >= 10)
		{
			IEvent.EventSystem.Fire(EventName.OnChengJiu, ChengJiuType.ChengJiu_27);
		}
	}

	public void AddNGZaoyiNpc(int Value)
	{
		Singleton<GDataManager>.Instance.playerData.m_TeamNpc.Where((NPCData a) => a.IsOnBattleTeam()).ToList().IfTrue((List<NPCData> team) => team != null && team.Count > 0, delegate(List<NPCData> team)
		{
			team.ForEach(delegate(NPCData item)
			{
				int ID = 7;
				List<float> aptitudeData = item.m_aptitudeData;
				int MaxValue = ((aptitudeData != null && aptitudeData.Count >= ID) ? ((int)(item.m_aptitudeData[ID - 1] * 10f) * Singleton<GDataManager>.Instance.GetWuqiTypeData(ID).formula) : 99999);
				Debug.Log("同伴" + item.name + "增加了" + ID + "号武器的造诣：" + Value);
				item.wqzy.Let(delegate(Dictionary<int, int> wqzy)
				{
					wqzy.IfTrue((Dictionary<int, int> dic) => dic.ContainsKey(ID), delegate(Dictionary<int, int> dic)
					{
						dic[ID] += Value;
					}, delegate(Dictionary<int, int> dic)
					{
						dic.Add(ID, Value);
					});
				});
				item.wqzy[ID].IfTrue((int currentValue) => currentValue > MaxValue, delegate(int currentValue)
				{
					Debug.Log("您的同伴[" + item.name + "]资质愚钝，溢出的" + (currentValue - MaxValue) + "点造诣被茂源吃掉了!");
					item.wqzy[ID] = MaxValue;
				}, delegate
				{
				});
			});
		}, delegate
		{
		});
	}

	public void AddQGZaoyiNpc(int Value)
	{
		Singleton<GDataManager>.Instance.playerData.m_TeamNpc.Where((NPCData a) => a.IsOnBattleTeam()).ToList().IfTrue((List<NPCData> team) => team != null && team.Count > 0, delegate(List<NPCData> team)
		{
			team.ForEach(delegate(NPCData item)
			{
				int ID = 8;
				List<float> aptitudeData = item.m_aptitudeData;
				int MaxValue = ((aptitudeData != null && aptitudeData.Count >= ID) ? ((int)(item.m_aptitudeData[ID - 1] * 10f) * Singleton<GDataManager>.Instance.GetWuqiTypeData(ID).formula) : 99999);
				Debug.Log("同伴" + item.name + "增加了" + ID + "号武器的造诣：" + Value);
				item.wqzy.Let(delegate(Dictionary<int, int> wqzy)
				{
					wqzy.IfTrue((Dictionary<int, int> dic) => dic.ContainsKey(ID), delegate(Dictionary<int, int> dic)
					{
						dic[ID] += Value;
					}, delegate(Dictionary<int, int> dic)
					{
						dic.Add(ID, Value);
					});
				});
				item.wqzy[ID].IfTrue((int currentValue) => currentValue > MaxValue, delegate(int currentValue)
				{
					Debug.Log("您的同伴[" + item.name + "]资质愚钝，溢出的" + (currentValue - MaxValue) + "点造诣被茂源吃掉了!");
					item.wqzy[ID] = MaxValue;
				}, delegate
				{
				});
			});
		}, delegate
		{
		});
	}

	public void AddPartnersWeaponZaoyi(int Value)
	{
		try
		{
			Singleton<GDataManager>.Instance.playerData.m_TeamNpc.Where((NPCData a) => a.IsOnBattleTeam()).ToList().IfTrue((List<NPCData> team) => team != null && team.Count > 0, delegate(List<NPCData> team)
			{
				team.ForEach(delegate(NPCData item)
				{
					int ID = (int)item.GetWeaponTypeSmall();
					if (ID != 0)
					{
						List<float> aptitudeData = item.m_aptitudeData;
						int MaxValue = ((aptitudeData != null && aptitudeData.Count >= ID) ? ((int)(item.m_aptitudeData[ID - 1] * 10f) * Singleton<GDataManager>.Instance.GetWuqiTypeData(ID).formula) : 99999);
						Debug.Log("同伴" + item.name + "增加了" + ID + "号武器的造诣：" + Value);
						item.wqzy.Let(delegate(Dictionary<int, int> wqzy)
						{
							wqzy.IfTrue((Dictionary<int, int> dic) => dic.ContainsKey(ID), delegate(Dictionary<int, int> dic)
							{
								dic[ID] += Value;
							}, delegate(Dictionary<int, int> dic)
							{
								dic.Add(ID, Value);
							});
						});
						item.wqzy[ID].IfTrue((int currentValue) => currentValue > MaxValue, delegate(int currentValue)
						{
							Debug.Log("您的同伴[" + item.name + "]资质愚钝，溢出的" + (currentValue - MaxValue) + "点造诣被茂源吃掉了!");
							item.wqzy[ID] = MaxValue;
						}, delegate
						{
						});
						if (item.m_myNxSkillList != null && item.m_myNxSkillList.Count > 0)
						{
							AddNGZaoyiNpc(Value);
						}
						if (item.m_myQgSkillList != null && item.m_myQgSkillList.Count > 0)
						{
							AddQGZaoyiNpc(Value);
						}
					}
				});
			}, delegate
			{
			});
		}
		catch (Exception)
		{
			Debug.LogError("造诣获取异常！");
		}
	}

	public void CheckLiuguang()
	{
		if (_hero == null || _hero.dicSkillCD == null)
		{
			return;
		}
		if (_hero.IsKeyOnCD("1020201_1") && _hero.IsHeroStatus(HeroStatus.浮空继续))
		{
			if ((bool)GameObject.Find("LIUGUANGBOUND"))
			{
				GameObject.Find("LIUGUANGBOUND").GetComponent<UI_SkillLiuguang>().LIUGUANG.gameObject.SetActive(value: true);
			}
		}
		else if ((bool)GameObject.Find("LIUGUANGBOUND"))
		{
			GameObject.Find("LIUGUANGBOUND").GetComponent<UI_SkillLiuguang>().LIUGUANG.gameObject.SetActive(value: false);
		}
	}

	private void AddGamepadEventListener()
	{
		GameEventManager.Instance.AddKeyCombinationEvent();
	}

	private void RemoveGamepadEventListener()
	{
		GameEventManager.Instance.RemoveKeyCombinationEvent();
	}

	private void HandleAttackAddedBuff(ESkeletonAnimation attacker, ESkeletonAnimation hurter, string skillId, int buffId)
	{
		if (string.IsNullOrEmpty(skillId) || buffId == 0)
		{
			return;
		}
		GamePlaySingleton<BuffManager>.Instance.IfNotNull(delegate(BuffManager _)
		{
			hurter.IfNotNull(delegate(ESkeletonAnimation m)
			{
				_.AddBuff(m, buffId, 1, attacker);
			});
		});
		int num = buffId;
		List<SkillStoreValueBuff> list = CollectionPool<List<SkillStoreValueBuff>, SkillStoreValueBuff>.Get();
		GamePlaySingleton<BuffManager>.Instance.GetSkillStoreValueBuffList(_hero, skillId, SkillStoreValueBuff.Type.AddBuff, list);
		foreach (SkillStoreValueBuff item in list)
		{
			if (item.exParams != null && item.exParams.ToInt() != num)
			{
				continue;
			}
			buffId = (int)item.SkillValue;
			GamePlaySingleton<BuffManager>.Instance.IfNotNull(delegate(BuffManager _)
			{
				hurter.IfNotNull(delegate(ESkeletonAnimation h)
				{
					_.AddBuff(h, buffId, 1, attacker);
				});
			});
		}
		CollectionPool<List<SkillStoreValueBuff>, SkillStoreValueBuff>.Release(list);
	}

	private bool OnAttack(ESkeletonAnimation hero, ESkeletonAnimation monster, bool SQXuanyun, bool CouldBeTanfan, bool CouldBreakBlock, ref HitAirModel airInfo, ref HitBlockModel blockInfo, ref HitNormalModel normalInfo, ref Vector2 initHitSpeed, ref bool isDead, ref bool differentDirection, ref bool isNoFlipX, ref bool canAttack, ref int delayFrameEnemy, ref HeroStatus insertHeroStatus, string stateName = null, bool isFlyItemAttack = false, int attackIndex = 1)
	{
		if (!monster.IsPlayer && monster.CurrentState.StateName.Contains("MorRecovery_Res"))
		{
			return false;
		}
		if (!monster.IsPlayer && monster.CurrentState.StateName.Contains("MorRecovery_Hurt"))
		{
			return false;
		}
		if (monster.battleDataBehaviour.battleData.Id > 1201276 && monster.battleDataBehaviour.battleData.Id < 1201287)
		{
			monster.battleDataBehaviour.hpMax = 10000000;
			monster.battleDataBehaviour.hp.Value = 10000000;
		}
		IEvent.EventSystem.Fire(EventName.OnBeforeHurt, new OnBeforeHurtEventArgs(hero, monster));
		hero.monsterLatest = monster;
		monster.monsterLatest = hero;
		BattleSkillData battleSkillData = null;
		string empty = string.Empty;
		if (MyDataHelper.Instance != null)
		{
			currentStateName = (string.IsNullOrEmpty(stateName) ? hero.currentAttackStateName : stateName);
			battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByStateName(currentStateName);
			if (battleSkillData != null)
			{
				empty = battleSkillData.name;
			}
		}
		(int, int) skillAttack = GetSkillAttack(battleSkillData, hero);
		attackValue = skillAttack.Item1;
		SkillProp skillPropBySkill = GamePlaySingleton<SkillPropManager>.Instance.GetSkillPropBySkill(hero, empty);
		if (hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1040110") && empty == "1040105")
		{
			CouldBreakBlock = true;
		}
		if (hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1030107") && empty == "1030105" && FlyItemTools.Singleton.CalcSuccess(30))
		{
			CouldBreakBlock = true;
		}
		if (hero.ZiqiValue > 0 && hero.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2011108"))
		{
			CouldBreakBlock = true;
		}
		if (hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1090110") && GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(monster, 10901060) + GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(monster, 10901090) > 10)
		{
			GamePlaySingleton<BuffManager>.Instance.RemoveBuff(monster, 10901060, -1);
			GamePlaySingleton<BuffManager>.Instance.RemoveBuff(monster, 10901090, -1);
			CouldBreakBlock = true;
		}
		if (hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1020208"))
		{
			switch (empty)
			{
			case "1020201_1":
			case "1020201_2":
			case "1020201_2_2":
			case "1020201_3":
				CouldBreakBlock = true;
				break;
			}
		}
		if (hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1090110") && GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(monster, 10901060) + GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(monster, 10901090) > 10)
		{
			GamePlaySingleton<BuffManager>.Instance.RemoveBuff(monster, 10901060, -1);
			GamePlaySingleton<BuffManager>.Instance.RemoveBuff(monster, 10901090, -1);
			CouldBreakBlock = true;
		}
		monster?.IfTrue((ESkeletonAnimation _) => _.IsPlayer, delegate
		{
		}, delegate(ESkeletonAnimation _)
		{
			_.IfTrue((ESkeletonAnimation eSkeletonAnimation) => !monster.UseNewAI, delegate
			{
			}, delegate
			{
				EventAIController.Singleton.SendEvent(1, monster);
			});
		});
		bool flag = false;
		if (!monster.IsPlayer && monster.gameObject.transform.parent.transform.TryGetComponent<EnemyLogic>(out var component))
		{
			flag = monster.gameObject.transform.parent.GetComponent<EnemyLogic>().EvaRate > UnityEngine.Random.Range(0f, 1f);
			if (monster.CurrentState.StateName.Contains("击飞") || monster.CurrentState.StateName.Contains("空中") || monster.CurrentState.StateName.Contains("xuanyun"))
			{
				flag = false;
			}
			if ((int)monster.battleDataBehaviour.energy <= 30)
			{
				flag = false;
			}
			if (monster.skillPoint <= 1)
			{
				flag = false;
			}
			if (monster.gameObject.transform.parent.GetComponent<EnemyLogic>().ResetMorCnt != 0f)
			{
				flag = false;
			}
			if (monster.CurrentState.StateName.Contains("MorRecovery_Idle"))
			{
				flag = false;
			}
			if (monster.CurrentState.StateName.Contains("beikongzhi"))
			{
				flag = false;
			}
			if (monster.CurrentState.StateName.Contains("弹反"))
			{
				flag = false;
			}
			if (flag)
			{
				if (monster.gameObject.transform.parent.GetComponent<EnemyLogic>().TimeEvaCDCnt <= 0f)
				{
					monster.gameObject.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalEva);
				}
				return false;
			}
		}
		if (flag)
		{
			return false;
		}
		bool flag2 = false;
		bool flag3 = true;
		if (!monster.IsPlayer && monster.gameObject.transform.parent.transform.TryGetComponent<EnemyLogic>(out component) && (component.DefendRate > UnityEngine.Random.Range(0f, 1f) || (component.CurMor > 0f && FlyItemTools.Singleton.CalcSuccess(component.MorRate))) && component.State != EnemyState.NormalMorIdle && (!CouldBreakBlock || (component.CurMor > 0f && FlyItemTools.Singleton.CalcSuccess(component.MorRate))) && !BattleController.Singleton.CalcRate(hero.BreakBlockExtraRate) && component.FSM.CurState.ID != 53 && component.FSM.CurState.ID != 77 && ((hero.skeleton.ScaleX > 0f && monster.skeleton.ScaleX < 0f && hero.transform.parent.position.x <= monster.transform.parent.position.x) || (hero.skeleton.ScaleX < 0f && monster.skeleton.ScaleX > 0f && hero.transform.parent.position.x >= monster.transform.parent.position.x) || (component.CurMor > 0f && FlyItemTools.Singleton.CalcSuccess(component.MorRate))) && !monster.CurrentState.StateName.Contains("xuanyun") && !monster.CurrentState.StateName.Contains("MorRecovery_Idle") && !monster.CurrentState.StateName.Contains("beikongzhi") && !monster.CurrentState.StateName.Contains("弹反") && (int)monster.battleDataBehaviour.energy > 10)
		{
			monster?.IfTrue((ESkeletonAnimation _) => _.IsPlayer, delegate
			{
			}, delegate(ESkeletonAnimation _)
			{
				_.IfTrue((ESkeletonAnimation eSkeletonAnimation) => !monster.UseNewAI, delegate
				{
				}, delegate
				{
					EventAIController.Singleton.SendEvent(4, monster);
				});
			});
			if (!monster.CurrentState.StateName.Contains("xuanyun") && !monster.CurrentState.StateName.Contains("弹反"))
			{
				if (component.MaxMor != 0f && component.CurMor > 0f)
				{
					int num = attackValue;
					component.CurMor -= num;
					flag3 = false;
					monster.skeleton.ScaleX = (monster.isOnRightSide(hero) ? Mathf.Abs(monster.skeleton.ScaleX) : (0f - Mathf.Abs(monster.skeleton.ScaleX)));
					DeBugHelper.T("扣除了：" + num + "点士气值_当前士气值为：" + component.CurMor);
					initHitSpeed.y = 0f;
					delayFrameEnemy = 2;
					if (component.CurMor < 0f)
					{
						component.FSM.ChangeState(EnemyState.NormalMorHurt);
						component.CurMor = 0f;
						attackValue = 0;
					}
					else if (monster.gameObject.transform.parent.GetComponent<EnemyLogic>().TanfanRate > UnityEngine.Random.Range(0f, 1f) && battleSkillData.SkillName.Contains("轻击"))
					{
						hero.TanFan();
						component.FSM.ChangeState(EnemyState.NormalFightBack);
					}
					else if (component.State != EnemyState.NormalMorDefend1)
					{
						component.FSM.ChangeState(EnemyState.NormalMorDefend1);
					}
					else
					{
						component.FSM.ChangeState(EnemyState.NormalMorDefend2);
					}
					monster.AttachNormalSpeed(new Vector2((monster.skeleton.ScaleX > 0f) ? (-17) : 17, 0f));
				}
				else
				{
					monster.AttachNormalSpeed(new Vector2((monster.skeleton.ScaleX > 0f) ? (-17) : 17, 0f));
					component.FSM.ChangeState(EnemyState.NormalDefend);
				}
			}
			monster.battleDataBehaviour.energy.Value -= 8;
			if (flag3)
			{
				blockInfo.PlayEffect(hero, monster);
			}
			flag2 = true;
		}
		Vector2 vector = initHitSpeed;
		_ = monster.IsInGround;
		if (((insertHeroStatus == HeroStatus.浮空后退 || insertHeroStatus == HeroStatus.普通后退) && (monster.isOnRightSide(hero) ? (vector.x > 0f) : (vector.x < 0f))) || ((insertHeroStatus == HeroStatus.浮空吸引 || insertHeroStatus == HeroStatus.普通吸引) && (monster.isOnRightSide(hero) ? (vector.x < 0f) : (vector.x > 0f))))
		{
			vector.x = 0f - vector.x;
		}
		if (monster.CurCombo_Behit >= GetComboCount() && monster.IsPlayer)
		{
			Debug.LogError("触发玩家攻击保护！");
			monster.CouldBeHit = false;
			monster.AttachNormalSpeed(hero.isOnRightSide(monster) ? new Vector2(7f, 25f) : new Vector2(-7f, 25f), isJifei: true);
			monster.SetBullet(6);
			hero.SetBullet(2);
			monster.m_G = 60f;
			monster.ChangeStateNoCtr(monster.isTowardPlayer(hero) ? monster.fukongHurtAnimation : monster.fukongHurtAnimationBack, isLoop: false, monster.FrameTime);
			return false;
		}
		if (monster.CurCombo_Behit >= 50 && !monster.IsPlayer && monster.gameObject.transform.parent.GetComponent<EnemyLogic>().ResetMorCnt == 0f && !monster.CurrentState.StateName.Contains("Mor"))
		{
			Debug.LogError("触发敌人攻击保护！");
			monster.CouldBeHit = false;
			monster.AttachNormalSpeed(hero.isOnRightSide(monster) ? new Vector2(7f, 25f) : new Vector2(-7f, 25f), isJifei: true);
			monster.SetBullet(6);
			hero.SetBullet(2);
			monster.m_G = 60f;
			monster.ChangeStateNoCtr(monster.isTowardPlayer(hero) ? monster.fukongHurtAnimation : monster.fukongHurtAnimationBack, isLoop: false, monster.FrameTime);
			return false;
		}
		if (monster.IsPause)
		{
			return false;
		}
		if (insertHeroStatus == HeroStatus.浮空破格挡弹反)
		{
			isFuKongPoGeDang = true;
			insertHeroStatus = HeroStatus.浮空;
		}
		else
		{
			isFuKongPoGeDang = false;
		}
		if (insertHeroStatus == HeroStatus.浮空继续)
		{
			isFukongNormal = true;
			insertHeroStatus = HeroStatus.浮空;
		}
		else
		{
			isFukongNormal = false;
		}
		if (hero.IsPlayerSide == monster.IsPlayerSide)
		{
			return false;
		}
		canAttack = hero.OnAttack(monster);
		if (!canAttack)
		{
			return false;
		}
		if (!isFuKongPoGeDang)
		{
			hero.FireOnAttackedEnemy(monster, isFlyItemAttack);
		}
		if (!isFlyItemAttack && monster.IsHeroStatus(HeroStatus.招架) && hero.skeleton.ScaleX * monster.skeleton.ScaleX < 0f)
		{
			insertHeroStatus = HeroStatus.None;
			SetBattleAIStatusNone(hero);
			hero.monsterLiangQiang = monster;
			if (hero.IsPlayer)
			{
				hero.ChangeStateNoCtr(hero.liangqiangAnimation, isLoop: false, hero.FrameTime);
			}
			else if (!hero.IsHeroStatus(HeroStatus.霸体))
			{
				hero.gameObject.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalLiangqiang);
			}
			monster.ChangeStateNoCtr(ESkeletonAnimation.AnimationFanTui, isLoop: false, monster.FrameTime);
			hero.SetBullet(10);
			monster.SetBullet(5);
			monster.DelHeroStatus(HeroStatus.招架);
			monster.AttachNormalSpeed(Vector2.zero);
			hero.AttachMoveSpeed(Vector2.zero);
			hero.AttachNormalSpeed(Vector2.zero);
			if (monster.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1010304"))
			{
				if (monster.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2010703"))
				{
					monster.ChargeDamage_Taiji += attackValue;
				}
				else
				{
					monster.ChargeDamage_Taiji += (int)((float)attackValue * 0.5f);
				}
			}
			List<SaveAttackValueBuff> buffs = monster.GetBuffs<SaveAttackValueBuff>();
			if (buffs != null && buffs.Count > 0)
			{
				string stateName2 = monster.GetCurrentStateName();
				BattleSkillData battleSkillDataByStateName = Singleton<GDataManager>.Instance.GetBattleSkillDataByStateName(stateName2);
				if (battleSkillDataByStateName != null)
				{
					foreach (SaveAttackValueBuff item2 in buffs)
					{
						if (item2.skillId.Equals(battleSkillDataByStateName.name))
						{
							item2.SaveAtttack(attackValue);
						}
					}
				}
			}
			return false;
		}
		if (monster.IsWudi())
		{
			ShowTextWuDi(monster);
			if (isFlyItemAttack)
			{
				return true;
			}
			return false;
		}
		monster.StopMoveAgent();
		isBaTi = monster.IsBati();
		if (battleSkillData != null && (tempStr = battleSkillData.GetTempBuffStr(TempBuff.减速敌方)) != null)
		{
			string[] array = tempStr.ToStringArray();
			if (array.Length > 1)
			{
				MoveSpeedBuff moveSpeedBuff = BattleBuffFactory.CreateBattleBuff<MoveSpeedBuff>();
				moveSpeedBuff.aliveTime = array[1].ToFloat();
				moveSpeedBuff.rate = array[0].ToFloat();
				monster.AddBuff(moveSpeedBuff);
			}
		}
		bool flag4 = monster.CurrentState.StateName.Contains("格挡") || (monster.IsOnTanFan && ((hero.skeleton.ScaleX > 0f && monster.skeleton.ScaleX < 0f && hero.transform.parent.position.x <= monster.transform.parent.position.x) || (hero.skeleton.ScaleX < 0f && monster.skeleton.ScaleX > 0f && hero.transform.parent.position.x >= monster.transform.parent.position.x)) && !monster.CurrentState.StateName.Contains("受创") && !monster.CurrentState.StateName.Contains("击飞") && !monster.CurrentState.StateName.Contains("空中") && !monster.CurrentState.StateName.Contains("Mor") && !monster.CurrentState.StateName.Contains("弹反"));
		if ((!flag4 && !isFuKongPoGeDang && !monster.IsNoInGround()) || GamePlaySingleton<BuffManager>.Instance.HasBuff(monster, 30112010))
		{
			tempInt = hero.battleDataBehaviour.battleData.命中;
			tempInt2 = monster.battleDataBehaviour.battleData.闪避;
			tempRate = (float)tempInt2 / ((float)(tempInt2 + tempInt) + 0.01f);
			tempRate2 = UnityEngine.Random.Range(0f, 1f);
			if (monster.GuanbieValue > 0)
			{
				monster.GuanbieValue--;
				tempRate2 = -99999f;
			}
			if (GamePlaySingleton<BuffManager>.Instance.HasBuff(monster, 30112010))
			{
				tempRate2 = -99999f;
			}
			if (tempInt <= 0)
			{
				tempRate2 = -99999f;
			}
			if (tempRate >= tempRate2)
			{
				ShowTextShanbi(monster);
				monster.IsGeDangTanFan();
				List<ShanBiAddRateKillActionBuff> buffs2 = hero.GetBuffs<ShanBiAddRateKillActionBuff>();
				if (buffs2 != null)
				{
					foreach (ShanBiAddRateKillActionBuff item3 in buffs2)
					{
						item3.AddRate(hero);
					}
				}
				IEvent.EventSystem.Fire(EventName.OnMissAttack, new OnMissAttackEventArgs(hero, monster));
				return false;
			}
		}
		monster.attackTypeOther = hero.attackType;
		monster.weaponTypeOther = hero.weaponType;
		monster.hurtTypeOther = hero.hurtType;
		monster.hurtTypeOther = hero.hurtType;
		monster.miaoTypeOther = hero.miaoType;
		differentDirection = monster.skeleton.ScaleX > 0f != isNoFlipX;
		if (!isFuKongPoGeDang & differentDirection)
		{
			bool flag5 = false;
			if (!flag5 && hero.bulletData != null && hero.bulletData.BulletData_f != null && insertHeroStatus == HeroStatus.浮空 && hero.bulletData.BulletData_f.Length != 0 && hero.bulletData.BulletData_f[0] > 0f && hero.timeJuli >= hero.bulletData.BulletData_f[0] && monster.m_CurrentState != null && monster.m_CurrentState.StateName.Contains(格挡中))
			{
				flag5 = true;
			}
			if (!flag5)
			{
				Action action = delegate
				{
					int num18 = 0;
					num18 = ((battleSkillData == null || battleSkillData.BeaddPoint <= 0) ? ((int)((float)Instance.battleConfigData.atkMP * 0.5f)) : ((int)((float)battleSkillData.BeaddPoint * 0.5f)));
					monster.OnChangeMP(num18);
					hero.OnChangeMP(num18);
				};
				if (monster.IsBattleAIStatus(BattleAIStatus.弹反))
				{
					monster.IsOnTanFan = true;
				}
				else if (!monster.IsPlayer)
				{
					monster.IsOnTanFan = false;
				}
				if (!monster.IsPlayer)
				{
					_ = monster.IsOnTanFan;
				}
				if (monster.IsBattleAIStatus(BattleAIStatus.格挡))
				{
					monster.IsOnTanFan = false;
				}
				if (!monster.IsPlayer && monster.gameObject.transform.parent.transform.TryGetComponent<EnemyLogic>(out component))
				{
					monster.IsOnTanFan = monster.gameObject.transform.parent.GetComponent<EnemyLogic>().TanfanRate > UnityEngine.Random.Range(0f, 1f) && hero.CurrentState.StateName.Contains("A");
					if (monster.CurrentState.StateName.Contains("击飞") || monster.CurrentState.StateName.Contains("空中"))
					{
						monster.IsOnTanFan = false;
					}
					if (!monster.IsPlayer && (monster.transform.parent.GetComponent<EnemyLogic>().FSM.CurState.ID == 53 || monster.transform.parent.GetComponent<EnemyLogic>().FSM.CurState.ID == 63))
					{
						monster.IsOnTanFan = false;
					}
					if (monster.gameObject.transform.parent.GetComponent<EnemyLogic>().ResetMorCnt != 0f)
					{
						monster.IsOnTanFan = false;
					}
					if (monster.CurrentState.StateName.Contains("弹反"))
					{
						monster.IsOnTanFan = false;
					}
					if (flag2)
					{
						monster.IsOnTanFan = false;
					}
				}
				if (!isFuKongPoGeDang && monster.IsOnTanFan && !isFlyItemAttack && !hero.IsSkillAttack() && CouldBeTanfan)
				{
					Vector2 vector2 = new Vector2(isNoFlipX ? 12f : (-12f), 0f);
					if (!hero.IsBati())
					{
						if (!hero.IsPlayer)
						{
							hero.gameObject.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalBeFightBack);
						}
						hero.TanFan();
						hero.AttachNormalSpeed(vector2);
						IEvent.EventSystem.Fire(EventName.OnBlockAttack, new OnBlockAttackEventArgs(hero, monster, isRebound: true));
					}
					if (monster.IsPlayer)
					{
						StartCoroutine(SlowMotionCoroutine());
						monster.AddBuffBati(2f);
					}
					else
					{
						monster.gameObject.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalFightBack);
					}
					monster.PlayEffectGeDangTanFan();
					vector2 = new Vector2(isNoFlipX ? (-4.5f) : 4.5f, 0f);
					monster.AttachMoveSpeed(Vector2.zero);
					monster.AttachNormalSpeed(vector2);
					action?.Invoke();
					monster.LoseTiliOnHurtOnGedang();
					monster.RemoveTanFanStatus();
					ShakeCamera();
					return false;
				}
				if (!isFuKongPoGeDang && !monster.IsNoInGround() && !monster.IsOnTanFan && !CouldBreakBlock && !BattleController.Singleton.CalcRate(hero.BreakBlockExtraRate) && flag4)
				{
					if (monster.TanfanValue > 0 && !flag2)
					{
						monster.TanfanValue--;
						Vector2 vector3 = new Vector2(isNoFlipX ? 12f : (-12f), 0f);
						if (!hero.IsBati())
						{
							if (!hero.IsPlayer)
							{
								hero.gameObject.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalBeFightBack);
							}
							hero.TanFan();
							hero.AttachNormalSpeed(vector3);
							IEvent.EventSystem.Fire(EventName.OnBlockAttack, new OnBlockAttackEventArgs(hero, monster, isRebound: true));
						}
						if (!monster.IsPlayer)
						{
							monster.gameObject.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalFightBack);
						}
						monster.PlayEffectGeDangTanFan();
						vector3 = new Vector2(isNoFlipX ? (-4.5f) : 4.5f, 0f);
						monster.AttachMoveSpeed(Vector2.zero);
						monster.AttachNormalSpeed(vector3);
						action?.Invoke();
						monster.LoseTiliOnHurtOnGedang();
						monster.RemoveTanFanStatus();
						ShakeCamera();
						if (monster.TanfanValue <= 0)
						{
							monster.TanfanValue = 0;
						}
						return false;
					}
					if (!flag2)
					{
						blockInfo.PlayEffect(hero, monster);
						if (blockInfo.BuffID != 0 && !string.IsNullOrEmpty(empty))
						{
							HandleAttackAddedBuff(hero, monster, empty, blockInfo.BuffID);
						}
						if (PlayerPrefs.GetInt("BattleCameraEffect") == 1)
						{
							blockInfo.Shake();
							blockInfo.Flash();
							blockInfo.Blur();
						}
						blockInfo.PlayerHitShake(monster);
						monster.IsOnTanFan = false;
						if (normalInfo.HitSpeedFinal.x >= 10f)
						{
							monster.AttachNormalSpeed(new Vector2((monster.skeleton.ScaleX > 0f) ? (0f - normalInfo.HitSpeedFinal.x) : normalInfo.HitSpeedFinal.x, 0f));
						}
						else
						{
							monster.AttachNormalSpeed(new Vector2((monster.skeleton.ScaleX > 0f) ? (-17) : 17, 0f));
						}
						action?.Invoke();
						monster.LoseTiliOnHurtOnGedang();
						SoundManager.Instance.PlaySound(blockInfo.Sound, blockInfo.SoundVolume);
						if (monster.IsPlayer)
						{
							monster.ChangeStateNoCtr(monster.gedangHurtAnimation, isLoop: false, monster.FrameTime);
						}
						else if (!monster.CurrentState.StateName.Contains("xuanyun"))
						{
							monster.ChangeStateNoCtr(monster.gedangHurtNewAnimation, isLoop: false, monster.FrameTime);
						}
						if (!monster.IsPlayer && monster.gameObject.transform.parent.transform.TryGetComponent<EnemyLogic>(out component))
						{
							component.DefendDurationTime = 0f;
						}
						IEvent.EventSystem.Fire(EventName.OnBlockAttack, new OnBlockAttackEventArgs(hero, monster, isRebound: false));
						return false;
					}
				}
			}
		}
		int item = skillAttack.Item2;
		List<SaveAttackValueBuff> buffs3 = hero.GetBuffs<SaveAttackValueBuff>();
		if (buffs3 != null && buffs3.Count > 0)
		{
			tempInt = 0;
			foreach (SaveAttackValueBuff item4 in buffs3)
			{
				tempInt2 = item4.GetAttackValue(battleSkillData.name);
				if (tempInt2 > 0)
				{
					hero.RemoveBuff(item4);
					tempInt += tempInt2;
				}
			}
			attackValue += tempInt;
		}
		fyWay = monster.battleDataBehaviour.battleData.外功防御;
		fyNei = monster.battleDataBehaviour.battleData.内功防御;
		tempRate = monster.battleDataBehaviour.battleData.免伤;
		tempRate2 = hero.battleDataBehaviour.battleData.破甲;
		List<DefenseRateBuff> buffs4 = monster.GetBuffs<DefenseRateBuff>();
		if (buffs4 != null)
		{
			tempFloat = 0f;
			for (int num2 = 0; num2 < buffs4.Count; num2++)
			{
				tempFloat += buffs4[num2].rate;
			}
			fyWay = (int)((float)fyWay * (1f + tempFloat));
			fyNei = (int)((float)fyNei * (1f + tempFloat));
		}
		List<DefenseBuff> buffs5 = monster.GetBuffs<DefenseBuff>();
		if (buffs5 != null)
		{
			tempInt = 0;
			for (int num3 = 0; num3 < buffs5.Count; num3++)
			{
				tempInt += buffs5[num3].value;
			}
			fyWay += tempInt;
			fyNei += tempInt;
		}
		if (hero.GetConfigEffectAll<float>(BattleConfigEffect.至盲, out tempFloat))
		{
			ZhiMangBuff zhiMangBuff = BattleBuffFactory.CreateBattleBuff<ZhiMangBuff>();
			zhiMangBuff.aliveTime = tempFloat;
			hero.AddBuff(zhiMangBuff);
		}
		if (hero.GetConfigEffectAll<int>(BattleConfigEffect.伤害设置, out tempInt))
		{
			attackValue = tempInt;
		}
		else
		{
			List<AttackRateBuff> buffs6 = hero.GetBuffs<AttackRateBuff>();
			if (buffs6 != null)
			{
				tempFloat = 0f;
				for (int num4 = 0; num4 < buffs6.Count; num4++)
				{
					tempFloat += buffs6[num4].rate;
				}
				attackValue = (int)((float)attackValue * (1f + tempFloat));
			}
			List<AttackBuff> buffs7 = hero.GetBuffs<AttackBuff>();
			if (buffs7 != null)
			{
				tempInt = 0;
				for (int num5 = 0; num5 < buffs7.Count; num5++)
				{
					tempInt += buffs7[num5].value;
				}
				attackValue += tempInt;
			}
			if (!hero.IsPlayer && hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1040109") && BattleController.Singleton.PartnerList.Count == 0)
			{
				attackValue += (int)((float)attackValue * 0.15f);
				fyWay += (int)((float)fyWay * 0.15f);
			}
			if (!hero.IsPlayer && hero.battleDataBehaviour.battleData.QgPassivitySkill.Contains("3010508") && BattleController.Singleton.EnemyList.Count - BattleController.Singleton.PartnerList.Count > 0)
			{
				attackValue += (int)((float)attackValue * 0.01f);
				attackValue += (int)((float)item * 0.01f);
			}
			if (hero.IsPlayer && GamePlaySingleton<BuffManager>.Instance.HasBuff(hero, 30116010))
			{
				ECA.BuffData data = GamePlaySingleton<BuffManager>.Instance.GetBuff(hero, 30116010).Data;
				float num6 = FlyItemTools.Singleton.FindFirstNumber(data.exParamListStr);
				fyNei += (int)((float)fyNei * num6 * (float)BattleController.Singleton.EnemyList.Count);
				fyWay += (int)((float)fyNei * num6 * (float)BattleController.Singleton.EnemyList.Count);
			}
			if (hero.IsPlayer && GamePlaySingleton<BuffManager>.Instance.HasBuff(hero, 30116040))
			{
				ECA.BuffData data2 = GamePlaySingleton<BuffManager>.Instance.GetBuff(hero, 30116040).Data;
				float num7 = FlyItemTools.Singleton.FindFirstNumber(data2.exParamListStr);
				fyNei += (int)((float)fyNei * num7 * (float)BattleController.Singleton.EnemyList.Count);
				fyWay += (int)((float)fyNei * num7 * (float)BattleController.Singleton.EnemyList.Count);
			}
			if (hero.IsPlayer && GamePlaySingleton<BuffManager>.Instance.HasBuff(hero, 30116070))
			{
				ECA.BuffData data3 = GamePlaySingleton<BuffManager>.Instance.GetBuff(hero, 30116070).Data;
				float num8 = FlyItemTools.Singleton.FindFirstNumber(data3.exParamListStr);
				fyNei += (int)((float)fyNei * num8 * (float)BattleController.Singleton.EnemyList.Count);
				fyWay += (int)((float)fyNei * num8 * (float)BattleController.Singleton.EnemyList.Count);
			}
			int num9 = (int)((float)((long)attackValue * (long)attackValue / (attackValue + fyWay)) * (1f - tempRate2));
			int num10 = 0;
			if (item + fyNei > 0)
			{
				num10 = (int)((long)item * (long)item) / (item + fyNei);
			}
			attackValue = (int)((float)(num9 + num10) * (1f - tempRate));
			if (hero.GetConfigEffectAll<float>(BattleConfigEffect.伤害提升, out tempFloat))
			{
				attackValue = (int)((float)attackValue * (1f + tempFloat));
			}
			tempRate = hero.GetValueBaoJi();
			if (battleSkillData != null)
			{
				List<BaoJiSkillAttackNumBuff> buffs8 = hero.GetBuffs<BaoJiSkillAttackNumBuff>();
				if (buffs8 != null)
				{
					foreach (BaoJiSkillAttackNumBuff item5 in buffs8)
					{
						if (battleSkillData.name.Equals(item5.skillId) && item5.ContainsAttackIndex(attackIndex))
						{
							tempRate += item5.rate * 0.01f;
						}
					}
				}
			}
			if (skillPropBySkill != null)
			{
				tempRate += skillPropBySkill.ExCriticalStrike;
			}
			isBaoJi = false;
			if (tempRate > 0f)
			{
				tempRate2 = monster.GetValueMianBao();
				tempRate -= tempRate2;
				if (tempRate > 0f)
				{
					tempRate2 = UnityEngine.Random.Range(0f, 1f);
					if (tempRate2 <= tempRate)
					{
						isBaoJi = true;
						if (hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1020404"))
						{
							GamePlaySingleton<BuffManager>.Instance.AddBuff(hero, 10204040);
						}
						float num11 = (hero.battleDataBehaviour.battleData.暴伤 - monster.battleDataBehaviour.battleData.减暴) * 0.01f;
						num11 = ((num11 <= 1f) ? 1f : num11);
						attackValue = (int)((float)attackValue * num11);
					}
				}
			}
			if (monster.HasDebuff())
			{
				List<DebuffHurtBuff> buffs9 = hero.GetBuffs<DebuffHurtBuff>();
				if (buffs9 != null)
				{
					foreach (DebuffHurtBuff item6 in buffs9)
					{
						attackValue += item6.hurt;
					}
				}
			}
		}
		bool flag6 = false;
		if (battleSkillData != null)
		{
			List<AddKillActionOnHPLessBuff> buffs10 = hero.GetBuffs<AddKillActionOnHPLessBuff>();
			if (buffs10 != null)
			{
				foreach (AddKillActionOnHPLessBuff item7 in buffs10)
				{
					if (item7.nextSkillId != null && item7.nextSkillId.Equals(battleSkillData.name))
					{
						flag6 = true;
						break;
					}
				}
			}
		}
		if (flag6)
		{
			attackValue = monster.battleDataBehaviour.HP;
		}
		else if (monster.IsPlayer)
		{
			if (Singleton<GDataManager>.Instance.playerData.gameLv <= -1)
			{
				attackValue = (int)((float)attackValue * 0.25f);
			}
			else if (Singleton<GDataManager>.Instance.playerData.gameLv == 0)
			{
				attackValue = (int)((float)attackValue * 0.7f);
			}
		}
		if (battleSkillData != null && battleSkillData.name != null)
		{
			attackValue = _hero.EnhanceSkillDamage(battleSkillData.name, attackValue);
		}
		if (skillPropBySkill != null)
		{
			attackValue += skillPropBySkill.ExDamage;
		}
		attackValue += (int)((float)attackValue * hero.battleDataBehaviour.battleData.最终伤害增加);
		attackValue -= (int)((float)attackValue * monster.battleDataBehaviour.battleData.最终伤害减免);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_myTfList.Contains(2006))
		{
			attackValue += (int)((float)attackValue * 0.03f);
		}
		if (playerData.m_myTfList.Contains(3006) && IsTaiheWuxue(hero.battleDataBehaviour.battleData.武学Id))
		{
			attackValue += (int)((float)attackValue * 0.2f);
		}
		if (hero.IsPlayerSide && hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1020402") && (float)(int)monster.battleDataBehaviour.hp / (float)monster.battleDataBehaviour.hpMax < 0.3f && (battleSkillData.name == "1020401" || battleSkillData.name == "1020402"))
		{
			float num12 = 0f;
			num12 += (float)hero.battleDataBehaviour.battleData.身法 * (Singleton<GDataManager>.Instance.GetJingJieXiValue("中天诸悬系数", hero.battleDataBehaviour.battleData.境界等级) / 100f);
			Debug.LogError("新增的概率：" + (float)hero.battleDataBehaviour.battleData.身法 * (Singleton<GDataManager>.Instance.GetJingJieXiValue("中天诸悬系数", hero.battleDataBehaviour.battleData.境界等级) / 100f));
			if (GamePlaySingleton<BuffManager>.Instance.HasBuff(hero, 10204040))
			{
				Debug.LogError("暗涌浪徊提升了" + (float)GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(hero, 10204040) * 0.03f + "点斩杀概率");
				num12 += (float)GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(hero, 10204040) * 0.03f;
			}
			if (GamePlaySingleton<BuffManager>.Instance.HasBuff(hero, 10204090))
			{
				Debug.LogError("浮浪沉涛提升了" + (float)GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(hero, 10204090) * 0.02f + "点斩杀概率");
				num12 += (float)GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(hero, 10204090) * 0.02f;
			}
			if (FlyItemTools.Singleton.CalcSuccess(num12))
			{
				attackValue = monster.battleDataBehaviour.hp;
			}
		}
		if (hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1020409") && battleSkillData.name == "1020405")
		{
			GamePlaySingleton<BuffManager>.Instance.AddBuff(hero, 10204090);
		}
		if (monster.IsBati() && monster.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2010406"))
		{
			attackValue -= (int)((float)attackValue * 0.2f);
		}
		if (monster.IsBati() && monster.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2010410"))
		{
			Debug.LogError("蚩尤！");
			attackValue -= (int)((float)attackValue * 0.1f);
		}
		try
		{
			if (hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1010313") && hero.battleDataBehaviour.battleData.listCW.Contains("201007") && battleSkillData.name == "1010301")
			{
				FlyItemTools.Singleton.CalcSuccess(0.33f).IfTrue((Action<bool>)delegate
				{
					GamePlaySingleton<BuffManager>.Instance.AddBuff(hero, 20107010);
					hero.HudunValue++;
					hero.HudunTime = 10f;
				});
			}
		}
		catch (Exception)
		{
			Debug.LogError("混元合异常");
		}
		if (hero.CurrentState.StateName.Contains("A"))
		{
			attackValue += hero.AttackExtraDamage;
		}
		else if (hero.CurrentState.StateName.Contains("B"))
		{
			attackValue += hero.BAttackExtraDamage;
		}
		float num13 = (float)Instance._hero.comboCount * 0.01f;
		int a = Mathf.RoundToInt((float)attackValue * num13);
		a = Mathf.Max(a, Instance._hero.comboCount);
		attackValue += a;
		if (monster.JJZValue > 0)
		{
			SkillEffectController.Singleton.CreateEffect(180, monster);
			monster.JJZValue--;
			return false;
		}
		if (monster.HudunValue > 0)
		{
			monster.HudunValue -= attackValue;
			SkillEffectController.Singleton.CreateEffect(177, monster);
			if (monster.HudunValue <= 0)
			{
				GamePlaySingleton<BuffManager>.Instance.RemoveBuff(monster, 20107010);
			}
			return false;
		}
		if (monster.IsPlayer)
		{
			isDead = monster.battleDataBehaviour.OnHurt(attackValue, isBaoJi);
		}
		else if (!flag2)
		{
			isDead = monster.battleDataBehaviour.OnHurt(attackValue, isBaoJi);
		}
		try
		{
			if (hero.battleDataBehaviour.battleData.吸血 > 0 || hero.battleDataBehaviour.battleData.普攻额外吸血 > 0)
			{
				tempInt = (int)(0.01f * (float)(hero.battleDataBehaviour.battleData.吸血 + (battleSkillData.stateName.Contains("A") ? hero.battleDataBehaviour.battleData.普攻额外吸血 : 0)) * (float)attackValue);
				if (tempInt > 0)
				{
					hero.battleDataBehaviour.OnAddHP(tempInt);
					hero.battleDataBehaviour.ShowTextAddHP(tempInt);
					IEvent.EventSystem.Fire(EventName.OnSuckBlood, hero, monster, tempInt);
				}
			}
		}
		catch (Exception)
		{
			Debug.LogError("吸血代码出现异常！已进行容错处理");
		}
		if (monster.battleDataBehaviour.battleData.反伤 > 0 && !hero.IsWudi())
		{
			tempInt = (int)(0.01f * (float)monster.battleDataBehaviour.battleData.反伤 * (float)attackValue);
			if (tempInt > 0)
			{
				hero.battleDataBehaviour.OnHurt(tempInt, isBaoJi: false);
			}
		}
		UpdateUI(monster);
		if (isDead)
		{
			if (monster.MianSiCount > 0)
			{
				monster.MianSiCount--;
				monster.ChangeStateNoCtr("SheShenJi", isLoop: false, monster.FrameTime, monster.FrameTime);
				monster.battleDataBehaviour.hp.Value = 1;
			}
			else if (monster.MianSiCount2 > 0)
			{
				monster.MianSiCount2--;
				GamePlaySingleton<BuffManager>.Instance.AddBuff(monster, 20115080);
				monster.battleDataBehaviour.hp.Value = 1;
			}
			else if (GamePlaySingleton<BuffManager>.Instance.HasBuff(monster, 20115080))
			{
				monster.battleDataBehaviour.hp.Value = 1;
			}
			else if (monster.MianSiCount3 > 0)
			{
				monster.MianSiCount3--;
				GamePlaySingleton<BuffManager>.Instance.AddBuff(monster, 20119010);
				monster.battleDataBehaviour.hp.Value = 1;
			}
			else if (GamePlaySingleton<BuffManager>.Instance.HasBuff(monster, 20119010))
			{
				monster.battleDataBehaviour.hp.Value = 1;
			}
			else
			{
				monster?.IfTrue((ESkeletonAnimation _) => _.IsPlayer, delegate
				{
				}, delegate(ESkeletonAnimation _)
				{
					_.IfTrue((ESkeletonAnimation eSkeletonAnimation) => !monster.UseNewAI, delegate
					{
					}, delegate
					{
						EventAIController.Singleton.SendEvent(3, monster);
						OnHurtedEventArgs arg4 = new OnHurtedEventArgs(hero, monster, attackValue, isBaoJi, isBreakBlock: false);
						IEvent.EventSystem.Fire(EventName.OnHurted, arg4);
					});
				});
			}
		}
		else
		{
			List<KeepSafeBuff> buffs11 = monster.GetBuffs<KeepSafeBuff>();
			if (buffs11 != null)
			{
				for (int num14 = 0; num14 < buffs11.Count; num14++)
				{
					buffs11[num14].OnHurt(attackValue);
				}
			}
			if (!isBaTi && !monster.PauseAnimation)
			{
				List<KeepSafePlayHurtAnimationCountBuff> buffs12 = monster.GetBuffs<KeepSafePlayHurtAnimationCountBuff>();
				if (buffs12 != null)
				{
					for (int num15 = 0; num15 < buffs12.Count; num15++)
					{
						buffs12[num15].OnHurt(attackValue);
					}
				}
				if (insertHeroStatus == HeroStatus.眩晕)
				{
					monster.ChangeStateNoCtr(monster.xuanyunAnimation, isLoop: false, monster.FrameTime, monster.FrameTime);
					if (!monster.IsPlayer)
					{
						monster.transform.parent.gameObject.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalXuanyun);
					}
				}
				else
				{
					monster.isQuanJiaoShouJiYinXiao = false;
					if (monster.IsNoInGround())
					{
						monster.ChangeStateNoCtr(hero.isTowardPlayer(monster) ? monster.newfukongHurtAnimation : monster.newfukongHurtAnimationBack, isLoop: false, monster.FrameTime);
					}
					else if (battleSkillData != null && battleSkillData.GetTempBuffStr(TempBuff.击倒) != null)
					{
						monster.PlayDaoDiAnimation(wudi: false);
					}
					else
					{
						tempInt = UnityEngine.Random.Range(0, 2);
						if (monster.miaoTypeOther == AttackMiaoType.三十秒 && monster.battleDataBehaviour.battleData.SkinNameAnimal == null)
						{
							if (SQXuanyun)
							{
								if (!monster.IsPlayer)
								{
									OnHurtedEventArgs arg = new OnHurtedEventArgs(hero, monster, attackValue, isBaoJi, isBreakBlock: false);
									IEvent.EventSystem.Fire(EventName.OnHurted, arg);
									monster.transform.parent.gameObject.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalXuanyun);
								}
							}
							else if (!flag2)
							{
								TurnToHit1(monster, hero);
							}
						}
						else if (SQXuanyun)
						{
							if (!monster.IsPlayer)
							{
								OnHurtedEventArgs arg2 = new OnHurtedEventArgs(hero, monster, attackValue, isBaoJi, isBreakBlock: false);
								IEvent.EventSystem.Fire(EventName.OnHurted, arg2);
								monster.transform.parent.gameObject.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalXuanyun);
							}
							else
							{
								monster.ChangeStateNoCtr(monster.xuanyunAnimation, isLoop: false, monster.FrameTime, monster.FrameTime);
							}
						}
						else if (!flag2)
						{
							TurnToHit1(monster, hero);
						}
					}
				}
			}
			else
			{
				OnHurtedEventArgs arg3 = new OnHurtedEventArgs(hero, monster, attackValue, isBaoJi, isBreakBlock: false);
				IEvent.EventSystem.Fire(EventName.OnHurted, arg3);
			}
		}
		if (monster.isFuKongNew(monster))
		{
			if (!flag2)
			{
				airInfo.PlayEffect(hero, monster);
			}
			SoundManager.Instance.PlaySound(airInfo.Sound, airInfo.SoundVolume);
			if (blockInfo.BuffID != 0)
			{
				GamePlaySingleton<BuffManager>.Instance.AddBuff(monster, airInfo.BuffID);
			}
			if (PlayerPrefs.GetInt("BattleCameraEffect") == 1)
			{
				airInfo.Shake();
				airInfo.Flash();
				airInfo.Blur();
			}
			airInfo.PlayerHitShake(monster);
			airInfo.SkillTurn(hero);
		}
		else if (!monster.IsGedang())
		{
			if (!flag2)
			{
				normalInfo.PlayEffect(hero, monster);
			}
			SoundManager.Instance.PlaySound(normalInfo.Sound, normalInfo.SoundVolume);
			if (normalInfo.BuffID != 0 && !string.IsNullOrEmpty(empty))
			{
				HandleAttackAddedBuff(hero, monster, empty, normalInfo.BuffID);
			}
			if (PlayerPrefs.GetInt("BattleCameraEffect") == 1)
			{
				normalInfo.Shake();
				normalInfo.Flash();
				normalInfo.Blur();
			}
			normalInfo.PlayerHitShake(monster);
			normalInfo.SkillTurn(hero);
		}
		if (!monster.CouldBeChangeAnimation)
		{
			return false;
		}
		bool flag7 = false;
		if (!isBaTi)
		{
			float num16 = ((vector.y < 0f) ? 0f : vector.y);
			float num17 = vector.x;
			if (insertHeroStatus == HeroStatus.上击倒)
			{
				if (!monster.IsPlayer)
				{
					monster.transform.parent.gameObject.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalHurt);
				}
				monster.ChangeStateNoCtr(monster.isTowardPlayer(hero) ? monster.hurtAnimationDown : monster.hurtAnimationDownBack, isLoop: false, monster.FrameTime);
				if (!flag2)
				{
					monster.AttachNormalSpeed(new Vector2(0f, num16));
				}
			}
			if (insertHeroStatus == HeroStatus.下击倒)
			{
				if (!monster.IsPlayer)
				{
					monster.transform.parent.gameObject.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalHurt);
				}
				monster.ChangeStateNoCtr(monster.isTowardPlayer(hero) ? monster.hurtAnimationDown2 : monster.hurtAnimationDownBack2, isLoop: false, monster.FrameTime);
				if (!flag2)
				{
					monster.AttachNormalSpeed(new Vector2(0f, num16));
				}
			}
			if (monster.IsHeroStatus(HeroStatus.浮空) || monster.IsHeroStatus(HeroStatus.浮空继续))
			{
				if (!monster.IsBati())
				{
					monster?.IfTrue((ESkeletonAnimation _) => _.IsPlayer, delegate
					{
						if (!monster.CurrentState.StateName.Contains("击飞受创"))
						{
							OnHurtedEventArgs arg4 = new OnHurtedEventArgs(hero, monster, attackValue, isBaoJi, isBreakBlock: false);
							IEvent.EventSystem.Fire(EventName.OnHurted, arg4);
						}
					}, delegate(ESkeletonAnimation _)
					{
						_.IfTrue((ESkeletonAnimation eSkeletonAnimation) => !monster.UseNewAI, delegate
						{
							if (!monster.CurrentState.StateName.Contains("击飞受创"))
							{
								OnHurtedEventArgs arg4 = new OnHurtedEventArgs(hero, monster, attackValue, isBaoJi, isBreakBlock: false);
								IEvent.EventSystem.Fire(EventName.OnHurted, arg4);
							}
						}, delegate
						{
							if (!monster.CurrentState.StateName.Contains("击飞受创"))
							{
								EventAIController.Singleton.SendEvent(2, monster);
								OnHurtedEventArgs arg4 = new OnHurtedEventArgs(hero, monster, attackValue, isBaoJi, isBreakBlock: false);
								IEvent.EventSystem.Fire(EventName.OnHurted, arg4);
							}
						});
					});
				}
				if (!flag2)
				{
					monster.AttachNormalSpeed(new Vector2(num17, num16));
				}
				else
				{
					monster.AttachNormalSpeed(new Vector2(num17, 0f));
				}
			}
			else if (monster.IsNoInGround() && !flag7)
			{
				if (!flag2)
				{
					monster.AttachNormalSpeed(new Vector2(num17, num16));
				}
				else
				{
					monster.AttachNormalSpeed(new Vector2(num17, 0f));
				}
			}
			else
			{
				bool isJifei = vector.x != 0f && (insertHeroStatus == HeroStatus.浮空 || insertHeroStatus == HeroStatus.浮空继续 || insertHeroStatus == HeroStatus.浮空后退);
				if (!flag2)
				{
					monster.AttachNormalSpeed(vector, isJifei);
				}
				else
				{
					monster.AttachNormalSpeed(new Vector2(vector.x, 0f), isJifei);
				}
			}
			if (Singleton<GDataManager>.Instance.BattleNowCollisionData == null)
			{
				Singleton<GDataManager>.Instance.BattleNowCollisionData = new List<ESkeletonAnimation>();
			}
			Singleton<GDataManager>.Instance.BattleNowCollisionData.Clear();
			Singleton<GDataManager>.Instance.BattleNowCollisionData.Add(hero);
			Singleton<GDataManager>.Instance.BattleNowCollisionData.Add(monster);
			monster.SetHeroStatus(insertHeroStatus);
			if (delayFrameEnemy > 0)
			{
				if (monster.IsPlayer)
				{
					delayFrameEnemy = (int)((float)delayFrameEnemy * 0.5f);
				}
				monster.SetBullet(delayFrameEnemy);
			}
		}
		if (battleSkillData != null)
		{
			monster.OnChangeMP(battleSkillData.BeaddPoint);
			if (hero.currentAttackStateName == null || !hero.currentAttackStateName.Equals(hero.getAddPointStateName))
			{
				hero.getAddPointStateName = hero.currentAttackStateName;
				tempInt = battleSkillData.addPoint;
				if (hero.GetConfigEffectAll<float>(BattleConfigEffect.真气获得提升, out tempFloat))
				{
					tempInt = (int)((float)tempInt * (1f + tempFloat));
				}
				hero.OnChangeMP(tempInt);
			}
		}
		_ = isBaoJi;
		monster.SetBeiDongSkillBuffer();
		if (hero.IsDead())
		{
			OnDead(hero, monster);
		}
		monster.finalInfo.FlyItemAttack = false;
		if (battleSkillData != null)
		{
			monster.finalInfo.ActionID = battleSkillData.stateName;
		}
		monster.finalInfo.Target = hero;
		if (!monster.IsBati())
		{
			monster.CurCombo_Behit++;
		}
		if (monster.finalInfoList != null)
		{
			monster.finalInfoList.Add(monster.finalInfo);
		}
		DeBugHelper.Log("上次受击：" + monster.finalInfo.ActionID + "\n受击队列数量:" + monster.finalInfoList.Count);
		if (GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(monster, 10901060) + GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(monster, 10901090) > 10 && hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1090110"))
		{
			GamePlaySingleton<BuffManager>.Instance.RemoveBuff(monster, 10901060, -1);
			GamePlaySingleton<BuffManager>.Instance.RemoveBuff(monster, 10901090, -1);
		}
		if (hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1060109"))
		{
			GamePlaySingleton<BuffManager>.Instance.AddBuff(hero, 10601087);
		}
		return true;
	}

	public (int, int) GetFlyingPropHitValue(string effectWai, string effectNei, ESkeletonAnimation hero, ESkeletonAnimation monster)
	{
		int item = 0;
		int item2 = 0;
		if (effectWai.Contains("蓄力时间秒"))
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrWhiteSpace(effectWai))
			{
				effectWai = effectWai.ReplaceChineseStr().ReplaceChineseStrKuoHao();
				list = effectWai.ToStringList();
			}
			if (list.Count > 1)
			{
				int timeJuLi = hero.GetTimeJuLi();
				int val = list[1].ToInt();
				timeJuLi = Math.Min(timeJuLi, val);
				string text = list[0].Copy();
				text = text.Replace("蓄力时间秒", timeJuLi.ToString());
				item = (int)hero.battleDataBehaviour.battleData.GetValueFloat(text);
				List<string> list2 = effectNei.ToStringList();
				if (list2.Count > 1)
				{
					string text2 = list2[0].Copy();
					text2 = text2.Replace("蓄力时间秒", timeJuLi.ToString());
					item2 = (int)hero.battleDataBehaviour.battleData.GetValueFloat(text2);
				}
			}
		}
		else
		{
			item = (int)hero.battleDataBehaviour.battleData.GetValueFloat(effectWai);
			item2 = (int)hero.battleDataBehaviour.battleData.GetValueFloat(effectNei);
		}
		return (item, item2);
	}

	public static void HandleMonsterAction(ESkeletonAnimation monster, bool useNewAI, ESkeletonAnimation hero, int attackValue)
	{
		if (!monster.UseNewAI)
		{
			OnHurtedEventArgs arg = new OnHurtedEventArgs(hero, monster, attackValue, isCriticalStrike: false, isBreakBlock: false);
			IEvent.EventSystem.Fire(EventName.OnHurted, arg);
		}
		else
		{
			EventAIController.Singleton.SendEvent(2, monster);
		}
	}

	private bool IsTaiheWuxue(int skillId)
	{
		if (!Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData.TryGetValue(skillId, out var value))
		{
			return false;
		}
		return !value.tipSect.Equals("太和", StringComparison.Ordinal);
	}

	private void HitAnimHandle(Event_HitAnim e)
	{
		if (!e.hero.CurrentState.FrameDic.ContainsKey(e.FrameIndex))
		{
			return;
		}
		List<ESkeletonAnimation> list = e.hero.RectColliderOverlap(e.FrameIndex);
		List<BattleTouchLifeObj> list2 = null;
		bool flag = false;
		if (e.hero.IsPlayer)
		{
			list2 = e.hero.RectColliderOverlapTouchLifeObj(e.FrameIndex);
			flag = list2 != null && list2.Count > 0;
		}
		if (list.Count == 0 && !flag)
		{
			return;
		}
		bool flag2 = false;
		bool isDead = false;
		bool differentDirection = false;
		bool isNoFlipX = e.hero.skeleton.ScaleX > 0f;
		bool canAttack = false;
		bool sQXuanyun = false;
		if (e.hero.ZiqiValue > 0)
		{
			sQXuanyun = true;
			this.DelayDoSomething(0.03f, delegate
			{
				e.hero.ZiqiValue--;
			});
		}
		foreach (ESkeletonAnimation item in list)
		{
			if (item.IsDead() || item.IsPlayerSide == e.hero.IsPlayerSide)
			{
				continue;
			}
			if (!item.CouldBeHit)
			{
				return;
			}
			new Vector2(e.hero.skeleton.ScaleX * e.HitSpeed.x, e.HitSpeed.y);
			if (item.isFuKongNew(item))
			{
				item.m_G = e.HitAir.G;
				item.Hit_Type = e.HitAir.Hit_Type;
				Vector2 initHitSpeed = new Vector2(e.hero.skeleton.ScaleX * e.HitAir.HitSpeedFinal.x, e.HitAir.HitSpeedFinal.y);
				SoundManager.Instance.PlaySound(e.Sound, e.SoundVolume);
				tempBool = OnAttack(e.hero, item, sQXuanyun, e.CouldBeTanfan, e.CouldBreakBlock, ref e.HitAir, ref e.HitBlockModel, ref e.HitNormal, ref initHitSpeed, ref isDead, ref differentDirection, ref isNoFlipX, ref canAttack, ref e.delayFrameEnemy, ref e.HitAir.heroStateFinal, null, isFlyItemAttack: false, e.attackIndex);
			}
			else if (item.IsGedang())
			{
				if (e.CouldBreakBlock)
				{
					item.m_G = e.HitNormal.G;
					item.Hit_Type = e.HitNormal.Hit_Type;
					Vector2 initHitSpeed2 = new Vector2(e.hero.skeleton.ScaleX * e.HitNormal.HitSpeedFinal.x, e.HitNormal.HitSpeedFinal.y);
					SoundManager.Instance.PlaySound(e.Sound, e.SoundVolume);
					tempBool = OnAttack(e.hero, item, sQXuanyun, e.CouldBeTanfan, e.CouldBreakBlock, ref e.HitAir, ref e.HitBlockModel, ref e.HitNormal, ref initHitSpeed2, ref isDead, ref differentDirection, ref isNoFlipX, ref canAttack, ref e.delayFrameEnemy, ref e.HitNormal.heroStateFinal, null, isFlyItemAttack: false, e.attackIndex);
				}
				else
				{
					item.m_G = e.HitBlockModel.G;
					item.Hit_Type = 6;
					Vector2 initHitSpeed3 = new Vector2(e.hero.skeleton.ScaleX * e.HitBlockModel.HitSpeedFinal.x, e.HitBlockModel.HitSpeedFinal.y);
					SoundManager.Instance.PlaySound(e.SoundBlock, e.SoundVolume);
					tempBool = OnAttack(e.hero, item, sQXuanyun, e.CouldBeTanfan, e.CouldBreakBlock, ref e.HitAir, ref e.HitBlockModel, ref e.HitNormal, ref initHitSpeed3, ref isDead, ref differentDirection, ref isNoFlipX, ref canAttack, ref e.delayFrameEnemy, ref e.HitBlockModel.heroStateFinal, null, isFlyItemAttack: false, e.attackIndex);
				}
			}
			else
			{
				item.m_G = e.HitNormal.G;
				item.Hit_Type = e.HitNormal.Hit_Type;
				Vector2 initHitSpeed4 = new Vector2(e.hero.skeleton.ScaleX * e.HitNormal.HitSpeedFinal.x, e.HitNormal.HitSpeedFinal.y);
				SoundManager.Instance.PlaySound(e.Sound, e.SoundVolume);
				tempBool = OnAttack(e.hero, item, sQXuanyun, e.CouldBeTanfan, e.CouldBreakBlock, ref e.HitAir, ref e.HitBlockModel, ref e.HitNormal, ref initHitSpeed4, ref isDead, ref differentDirection, ref isNoFlipX, ref canAttack, ref e.delayFrameEnemy, ref e.HitNormal.heroStateFinal, null, isFlyItemAttack: false, e.attackIndex);
			}
			if (!flag2)
			{
				flag2 = tempBool;
			}
		}
		if (e.attackAfterStop)
		{
			flag2 = false;
			this.DelayDoSomething(0.03f, delegate
			{
				e.hero.ChangeStateNoCtr(e.attackAfterStopStateName, isLoop: false, 0.03f, 1f);
			});
		}
		if (flag)
		{
			int atk = 100;
			if (MyDataHelper.Instance != null)
			{
				string currentAttackStateName = e.hero.currentAttackStateName;
				Singleton<GDataManager>.Instance.GetBattleSkillDataByStateName(currentAttackStateName);
			}
			foreach (BattleTouchLifeObj item2 in list2)
			{
				if (item2.HasHitBoxAndAlive())
				{
					flag2 = true;
					item2.OnPlayerAttack(atk);
				}
			}
		}
		if (flag2 && e.delayFrame > 0)
		{
			e.hero.SetBullet(e.delayFrame);
		}
	}

	public void TurnToHit1(ESkeletonAnimation monster, ESkeletonAnimation hero)
	{
		if (!monster.IsBati())
		{
			monster?.IfTrue((ESkeletonAnimation _) => _.IsPlayer, delegate
			{
			}, delegate(ESkeletonAnimation _)
			{
				_.IfTrue((ESkeletonAnimation eSkeletonAnimation) => !monster.UseNewAI, delegate
				{
				}, delegate
				{
				});
			});
		}
		OnHurtedEventArgs arg = new OnHurtedEventArgs(hero, monster, attackValue, isBaoJi, isBreakBlock: false);
		IEvent.EventSystem.Fire(EventName.OnHurted, arg);
		HitAirCheck = false;
		int hit_Type = monster.Hit_Type;
		if ((uint)(hit_Type - 1) <= 6u)
		{
			string hitAnimation = ((Func<int, string>)((int hitType) => hitType switch
			{
				1 => monster.isTowardPlayer(hero) ? monster.hurtAnimation : monster.hurtAnimationBack, 
				2 => monster.isTowardPlayer(hero) ? monster.hurtAnimation2 : monster.hurtAnimation2Back, 
				3 => monster.isTowardPlayer(hero) ? monster.hurtAnimation3 : monster.hurtAnimation3Back, 
				4 => monster.isTowardPlayer(hero) ? monster.hurtAnimation4 : monster.hurtAnimation4Back, 
				5 => monster.isTowardPlayer(hero) ? monster.fukongHurtAnimation : monster.fukongHurtAnimationBack, 
				6 => monster.isTowardPlayer(hero) ? monster.gedangHurtAnimation : monster.gedangHurtAnimation, 
				7 => monster.xuanyunAnimation, 
				_ => throw new InvalidOperationException("未知的受击类型"), 
			}))(monster.Hit_Type);
			(monster.skeleton.ScaleX * hero.skeleton.ScaleX > 0f && monster.Hit_Type == 6).Map((bool predicate) => predicate).IfTrue(delegate
			{
				if (!monster.IsPlayer)
				{
					if (monster.transform.parent.GetComponent<EnemyLogic>().FSM.CouldChange)
					{
						monster.ChangeStateNoCtr(monster.hurtAnimation2Back, isLoop: false, monster.FrameTime);
						monster.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalHurt);
					}
				}
				else if (!monster.CurrentState.StateName.Contains("xuanyun"))
				{
					monster.ChangeStateNoCtr(monster.hurtAnimation2Back, isLoop: false, monster.FrameTime);
				}
			}, delegate
			{
				if (!monster.IsPlayer)
				{
					if (monster.transform.parent.GetComponent<EnemyLogic>().FSM.CouldChange)
					{
						monster.ChangeStateNoCtr(hitAnimation, isLoop: false, monster.FrameTime);
						monster.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalHurt);
					}
				}
				else if (!monster.CurrentState.StateName.Contains("xuanyun"))
				{
					monster.ChangeStateNoCtr(hitAnimation, isLoop: false, monster.FrameTime);
				}
			});
			return;
		}
		throw new ArgumentOutOfRangeException("Hit_Type", $"未被支持的Hit_Type: {monster.Hit_Type}");
	}

	private IEnumerator SlowMotionCoroutine()
	{
		isSlowMotion = true;
		Time.timeScale = slowdownFactor;
		Time.fixedDeltaTime = Time.timeScale * 0.02f;
		yield return new WaitForSecondsRealtime(slowdownDuration);
		StartCoroutine(RestoreTimeCoroutine());
	}

	private IEnumerator RestoreTimeCoroutine()
	{
		float elapsed = 0f;
		while (elapsed < restoreTime)
		{
			elapsed += Time.unscaledDeltaTime;
			Time.timeScale = Mathf.Lerp(slowdownFactor, originalTimeScale, elapsed / restoreTime);
			Time.fixedDeltaTime = Time.timeScale * 0.02f;
			yield return null;
		}
		Time.timeScale = originalTimeScale;
		Time.fixedDeltaTime = 0.02f;
		isSlowMotion = false;
	}

	public void CheckInput()
	{
		if (BattleData.listKeyCodeDirection.Count >= 7)
		{
			x = 0f;
			y = 0f;
			if (Input.GetKey(BattleData.listKeyCodeDirection[0]) || Input.GetKey(BattleData.listKeyCodeDirection2[0]) || Input.GetKey(KeyCode.UpArrow))
			{
				y += 1f;
			}
			if (Input.GetKey(BattleData.listKeyCodeDirection[1]) || Input.GetKey(BattleData.listKeyCodeDirection2[1]) || Input.GetKey(KeyCode.DownArrow))
			{
				y -= 1f;
			}
			if (Input.GetKey(BattleData.listKeyCodeDirection[2]) || Input.GetKey(BattleData.listKeyCodeDirection2[2]) || Input.GetKey(KeyCode.LeftArrow))
			{
				x -= 1f;
			}
			if (Input.GetKey(BattleData.listKeyCodeDirection[3]) || Input.GetKey(BattleData.listKeyCodeDirection2[3]) || Input.GetKey(KeyCode.RightArrow))
			{
				x += 1f;
			}
			List<string> battleEvents = GameEventManager.Instance.BattleEvents;
			Player player = MonoSingleton<GameInputManager>.Instance.Player;
			float axis = player.GetAxis(battleEvents[21]);
			float axis2 = player.GetAxis(battleEvents[22]);
			x += axis;
			y += axis2;
			x = Mathf.Clamp(x, -1f, 1f);
			y = Mathf.Clamp(y, -1f, 1f);
			VectorMove.Set(x, y);
			InputEventCache.InputAxis = VectorMove;
			if (MathF.Abs(x) > float.Epsilon || MathF.Abs(y) > float.Epsilon)
			{
				InputEventCache.EventType |= InputEventType.Run;
			}
			else
			{
				InputEventCache.EventType |= InputEventType.Idle;
			}
			if (Input.GetKey(BattleData.listKeyCodeDirection[4]) || Input.GetKey(BattleData.listKeyCodeDirection2[4]) || player.GetButton(battleEvents[0]))
			{
				InputEventCache.EventType |= InputEventType.Gedang;
			}
			if (Input.GetKeyDown(BattleData.listKeyCodeDirection[5]) || Input.GetKeyDown(BattleData.listKeyCodeDirection2[5]) || (player.GetButtonDown(battleEvents[12]) && !GameEventManager.Instance.IsOpenKeyCombination))
			{
				InputEventCache.EventType |= InputEventType.Jump;
			}
			if (Input.GetKeyDown(BattleData.listKeyCodeDirection[6]) || Input.GetKeyDown(BattleData.listKeyCodeDirection2[6]) || player.GetButtonDown(battleEvents[14]))
			{
				InputEventCache.EventType |= InputEventType.BreakOut;
			}
		}
	}

	public void CheckQingGong()
	{
		if (!CheckRFLimit() || _hero.CurrentState.StateName.Contains("neigong"))
		{
			return;
		}
		string zsName = _hero.battleDataBehaviour.battleData.GetSkillQingGong();
		if (string.IsNullOrWhiteSpace(zsName))
		{
			return;
		}
		BattleSkillData battleSkillDataByName = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(zsName);
		if (battleSkillDataByName != null && StringTool.IsNoNullOrEmptyOrZero(battleSkillDataByName.ShowType) && battleSkillDataByName.ShowType.Contains("1"))
		{
			return;
		}
		string.IsNullOrWhiteSpace(zsName).IfFalse(delegate
		{
			BattleSkillData battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(zsName);
			ReleaseSkill(battleSkillData).IfTrue((Action<bool>)delegate
			{
				SpawnSkill(battleSkillData, NG: false);
			});
		});
	}

	public void CheckNeiGong()
	{
		if (!CheckRFLimit() || _hero.CurrentState.StateName.Contains("qinggong"))
		{
			return;
		}
		string zsName = _hero.battleDataBehaviour.battleData.GetSkillNeiGong();
		if (string.IsNullOrWhiteSpace(zsName))
		{
			return;
		}
		BattleSkillData battleSkillDataByName = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(zsName);
		if (battleSkillDataByName != null && StringTool.IsNoNullOrEmptyOrZero(battleSkillDataByName.ShowType) && battleSkillDataByName.ShowType.Contains("1"))
		{
			return;
		}
		string.IsNullOrWhiteSpace(zsName).IfFalse(delegate
		{
			BattleSkillData battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(zsName);
			ReleaseSkill(battleSkillData).IfTrue((Action<bool>)delegate
			{
				SpawnSkill(battleSkillData, NG: true);
			});
		});
	}

	public void SpawnSkill(BattleSkillData battleSkillData, bool NG)
	{
		Debug.Log("即将切换的动作：" + _hero.m_DefaultState.GetAnimationNamePrefix() + battleSkillData.stateName + "\n使用的主动技能表ID：" + battleSkillData.UseSkill);
		_hero.ChangeStateNoCtr(_hero.m_DefaultState.GetAnimationNamePrefix() + battleSkillData.stateName, isLoop: false, 0.03f);
		_hero.AttachNormalSpeed(Vector3.zero);
		NG.IfTrue(delegate
		{
			NGQGController.Singleton.CreateNG(int.Parse(battleSkillData.UseSkill), battleSkillData.Effect, _hero);
			_hero.NGName = battleSkillData.name;
		}, delegate
		{
			NGQGController.Singleton.CreateQG(int.Parse(battleSkillData.UseSkill), battleSkillData.name, _hero);
			_hero.QGName = battleSkillData.name;
		});
		IEvent.EventSystem.Fire(EventName.OnUseSkill, _hero, battleSkillData.name);
	}

	public void Complete()
	{
	}

	public bool ReleaseSkill(BattleSkillData battleSkillData)
	{
		bool skillReleased = false;
		battleSkillData.Let(delegate
		{
			_hero.IsKeyOnCD(battleSkillData.name).IfTrue(delegate
			{
				UIManager.Instance.ShowTipOnlyOne2("技能在CD中!释放失败!");
				skillReleased = false;
			}, delegate
			{
				string skillId = battleSkillData.name;
				SkillProp skillProp = GamePlaySingleton<SkillPropManager>.Instance.GetSkillPropBySkill(_hero, skillId);
				int cost;
				switch (battleSkillData.CostType)
				{
				case 1:
					cost = skillProp.SkillPointCost;
					(_hero.skillPoint < cost).IfTrue(delegate
					{
						UIManager.Instance.ShowTipOnlyOne2(WordManager.Singleton.Open ? "No Magic" : "真气不足!释放失败!");
						skillReleased = false;
					}, delegate
					{
						_hero.OnChangeSkillPoint(-cost);
						skillReleased = true;
					});
					break;
				case 2:
					cost = skillProp.EnergyCost;
					(_hero.battleDataBehaviour.Energy < cost).IfTrue(delegate
					{
						UIManager.Instance.ShowTipOnlyOne2(WordManager.Singleton.Open ? "No En" : "体力不足!释放失败!");
						skillReleased = false;
					}, delegate
					{
						_hero.OnChangeEnergy(-cost);
						skillReleased = true;
					});
					break;
				case 3:
					cost = (int)(0.01f * (float)skillProp.HpRateCost * (float)_hero.battleDataBehaviour.hpMax);
					(_hero.battleDataBehaviour.HP < cost).IfTrue(delegate
					{
						UIManager.Instance.ShowTipOnlyOne2(WordManager.Singleton.Open ? "No Hp" : "气血不足!释放失败!");
						skillReleased = false;
					}, delegate
					{
						_hero.battleDataBehaviour.HP -= cost;
						skillReleased = true;
					});
					break;
				}
				skillReleased.IfTrue((Action<bool>)delegate
				{
					UIManager.Instance.ShowTipOnlyOne2(WordManager.Singleton.Open ? "Use Skill" : "技能释放成功，进入CD");
					int cD = skillProp.CD;
					_hero.AddBtnKeyCD(battleSkillData.name, cD);
				});
			});
		});
		return skillReleased;
	}

	public bool CheckRFLimit()
	{
		if (Time.timeScale == 0f)
		{
			return false;
		}
		if (_hero.IsShouJi() || _hero.isFuKongNew(_hero) || _hero.isSkillNew(_hero) || _hero.CurrentState.StateName.Contains("B") || _hero.CurrentState.StateName.Contains("内功") || _hero.CurrentState.StateName.Contains("轻功") || _hero.CurrentState.StateName.Contains("闪避") || _hero.CurrentState.StateName.Contains("地") || _hero.CurrentState.StateName.Contains("死亡") || _hero.CurrentState.StateName.Contains("die") || _hero.CurrentState.StateName.Contains("She") || _hero.CurrentState.StateName.Contains("跳") || _hero.CurrentState.StateName.Contains("上升") || _hero.CurrentState.StateName.Contains("下降") || _hero.CurrentState.StateName.Contains("跳击") || _hero.CurrentState.StateName.Contains("Tong"))
		{
			return false;
		}
		return true;
	}

	public bool CheckInitInput()
	{
		if (_hero == null || _hero.battleDataBehaviour == null || _hero.battleDataBehaviour.battleData == null)
		{
			return true;
		}
		if (_hero.IsDead())
		{
			return true;
		}
		if (_hero.IsPause)
		{
			_hero.inputEventType = InputEventType.None;
			InputEventCache.EventType = InputEventType.Idle;
			return true;
		}
		return false;
	}

	public void UpdatePlayerInput()
	{
		if (CheckInitInput())
		{
			return;
		}
		CheckInput();
		if (_hero.battleDataBehaviour.battleData.listCW != null)
		{
			if (listCW == null)
			{
				listCW = _hero.battleDataBehaviour.battleData.listCW;
			}
			if (count2 == 0)
			{
				count1 = listCW.Count;
				count2 = BattleData.listKeyCode.Count;
				count3 = 9;
			}
			List<string> battleEvents = GameEventManager.Instance.BattleEvents;
			Player player = MonoSingleton<GameInputManager>.Instance.Player;
			for (int i = 0; i < count2; i++)
			{
				tempStr = null;
				if (i < count1)
				{
					tempStr = listCW[i];
				}
				if ((string.IsNullOrWhiteSpace(tempStr) && i < count3) || i >= count2)
				{
					continue;
				}
				btnKeyType = (BtnKeyType)i;
				bool flag = Input.GetKeyDown(BattleData.listKeyCode[i]) || Input.GetKeyDown(BattleData.listKeyCode2[i]);
				BattleGamepadEventType battleGamepadEventType = BattleData.gamepadEventTypeList[i];
				if (battleGamepadEventType == BattleGamepadEventType.Skill_1 || battleGamepadEventType == BattleGamepadEventType.Skill_2 || battleGamepadEventType == BattleGamepadEventType.Skill_3 || battleGamepadEventType == BattleGamepadEventType.Skill_5 || battleGamepadEventType == BattleGamepadEventType.JumpBack)
				{
					if (btnKeyType == BtnKeyType.Skill3 || btnKeyType == BtnKeyType.Skill5 || btnKeyType == BtnKeyType.Skill1 || btnKeyType == BtnKeyType.Skill2)
					{
						flag = flag || (player.GetButtonDown(battleEvents[(int)battleGamepadEventType]) && GameEventManager.Instance.IsOpenKeyCombination);
					}
					else if (btnKeyType == BtnKeyType.ShanBi)
					{
						flag = flag || (player.GetButtonDown(battleEvents[(int)battleGamepadEventType]) && !GameEventManager.Instance.IsOpenKeyCombination);
					}
				}
				else
				{
					flag = flag || player.GetButtonDown(battleEvents[(int)battleGamepadEventType]);
				}
				if (!flag)
				{
					if (btnKeyType == BtnKeyType.Attack2)
					{
						flag = Input.GetKey(BattleData.listKeyCode[i]) || Input.GetKey(BattleData.listKeyCode2[i]);
					}
					else if (btnKeyType <= BtnKeyType.Skill5)
					{
						battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(tempStr);
						if (battleSkillData == null)
						{
							continue;
						}
						battleStateData = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData.stateName);
						if (battleStateData == null)
						{
							continue;
						}
						bool flag2 = false;
						if (battleGamepadEventType == BattleGamepadEventType.Skill_1 || battleGamepadEventType == BattleGamepadEventType.Skill_2 || battleGamepadEventType == BattleGamepadEventType.Skill_3 || battleGamepadEventType == BattleGamepadEventType.Skill_5 || battleGamepadEventType == BattleGamepadEventType.JumpBack)
						{
							if (btnKeyType == BtnKeyType.Skill5 || btnKeyType == BtnKeyType.Skill1 || btnKeyType == BtnKeyType.Skill2 || btnKeyType == BtnKeyType.Skill3)
							{
								flag2 = player.GetButton(battleEvents[(int)battleGamepadEventType]) && GameEventManager.Instance.IsOpenKeyCombination;
							}
							else if (btnKeyType == BtnKeyType.ShanBi)
							{
								flag2 = player.GetButton(battleEvents[(int)battleGamepadEventType]) && !GameEventManager.Instance.IsOpenKeyCombination;
							}
						}
						else
						{
							flag2 = player.GetButton(battleEvents[(int)battleGamepadEventType]);
						}
						flag = battleStateData.needContinueSkill && (Input.GetKey(BattleData.listKeyCode[i]) || Input.GetKey(BattleData.listKeyCode2[i]) || flag2);
						if (flag)
						{
							InputEventCache.EventType |= InputEventType.Skill;
						}
					}
				}
				if (!flag)
				{
					continue;
				}
				switch (btnKeyType)
				{
				case BtnKeyType.Atttack:
					if (!hasEndBattle && !GameEventManager.Instance.IsOpenKeyCombination)
					{
						InputEventCache.EventType |= InputEventType.Attack;
					}
					break;
				case BtnKeyType.Attack2:
					if (!hasEndBattle && !GameEventManager.Instance.IsOpenKeyCombination)
					{
						InputEventCache.EventType |= InputEventType.Attack2;
					}
					break;
				case BtnKeyType.Skill1:
				case BtnKeyType.Skill2:
				case BtnKeyType.Skill3:
				case BtnKeyType.Skill4:
				case BtnKeyType.Skill5:
					battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(tempStr);
					if (battleSkillData == null)
					{
						break;
					}
					battleStateData = Singleton<GDataManager>.Instance.GetBattleStateDataByName(battleSkillData.stateName);
					if (battleStateData == null)
					{
						break;
					}
					if (!GameManager.Instance.isTestBattle && battleSkillData.weapon != _hero.battleDataBehaviour.battleData.武器类型Id)
					{
						_hero.skillStateName = null;
						InputEventCache.RemoveSkillInput();
						UIManager.Instance.ShowTipOnlyOne2("武学与武器不符！");
						PlaySoundFaill();
						break;
					}
					if (_hero.IsKeyOnCD(battleSkillData.name) && (!battleSkillData.name.Contains("_") || !_hero.IsNoInGround()) && ((!battleStateData.needContinueSkill && !battleStateData.canCancelSkill) || !battleSkillData.stateName.Equals(_hero.currentAttackStateName) || _hero.IsIdle()))
					{
						UIManager.Instance.ShowTipOnlyOne2(battleSkillData.SkillName + (WordManager.Singleton.Open ? " in CD" : "尚在调息中"));
						PlaySoundFaill();
						if (_hero.CouldCallSkillInCD(_hero))
						{
							break;
						}
					}
					_hero.skillStateName = battleSkillData.stateName;
					InputEventCache.EventType |= battleStateData.GetInputEventType();
					break;
				case BtnKeyType.R:
					CheckNeiGong();
					InputEventCache.EventType |= InputEventType.NG;
					break;
				case BtnKeyType.F:
					CheckQingGong();
					InputEventCache.EventType |= InputEventType.QG;
					break;
				case BtnKeyType.C:
				case BtnKeyType.V:
					tempStr = listCW[i];
					CaseItem(tempStr, dicItemUseCount);
					break;
				case BtnKeyType.ShanBi:
					CaseShanBi();
					break;
				}
			}
			listCW = null;
		}
		HandleAttack();
	}

	public void CaseShanBi()
	{
		if (!_hero.CurrentState.StateName.Contains("A") && !_hero.CurrentState.StateName.Contains("Run") && !_hero.CurrentState.StateName.Contains("Idle") && !_hero.CurrentState.StateName.Contains("受创") && !_hero.CurrentState.StateName.Contains("起身"))
		{
			return;
		}
		if (Singleton<GDataManager>.Instance.playerData.gameLv >= 2 && (_hero.IsShouJi() || _hero.IsBeTanFan()))
		{
			if (_hero.skillPoint < 1)
			{
				UIManager.Instance.ShowTipOnlyOne2("真气点不足,无法在当前状态下释放");
				return;
			}
			_hero.OnChangeSkillPoint(-1);
		}
		InputEventCache.EventType |= InputEventType.ShanBi;
	}

	public void CaseItem(string tempStr, Dictionary<int, int> dicItemUseCount)
	{
		if (string.IsNullOrEmpty(tempStr))
		{
			return;
		}
		int id = tempStr.ToInt();
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(id);
		if (gItemDataById == null)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		MyItemData myItemData = playerData.GetMyItemData(gItemDataById.id);
		if (myItemData == null)
		{
			PlaySoundFaill();
			UIManager.Instance.ShowTipOnlyOne2("不存在:" + gItemDataById.道具名);
			return;
		}
		int value = 0;
		if (dicItemUseCount != null && dicItemUseCount.TryGetValue(gItemDataById.id, out value) && value >= gItemDataById.快捷栏叠加)
		{
			PlaySoundFaill();
			UIManager.Instance.ShowTipOnlyOne2($"{gItemDataById.道具名}: 每场战斗中不能使用超过{gItemDataById.快捷栏叠加}次");
			return;
		}
		if (_hero.IsKeyOnCD(tempStr))
		{
			UIManager.Instance.ShowTipOnlyOne2("CD中");
			PlaySoundFaill();
			return;
		}
		if (dicItemUseCount == null)
		{
			dicItemUseCount = new Dictionary<int, int>(2);
		}
		dicItemUseCount[gItemDataById.id] = value + 1;
		playerData.RemoveItem(myItemData);
		SoundManager.Instance.PlaySound(gItemDataById.按钮音效);
		Dictionary<GItemUseInBattle, string> dicItemUseInBattle = gItemDataById.GetDicItemUseInBattle();
		if (dicItemUseInBattle != null)
		{
			foreach (KeyValuePair<GItemUseInBattle, string> item in dicItemUseInBattle)
			{
				switch (item.Key)
				{
				case GItemUseInBattle.添加buff:
				{
					List<string> list = item.Value.ToStringList();
					if (list[0] == "气血恢复")
					{
						int num = list[1].ToInt();
						int num2 = list[2].ToInt();
						_hero.battleDataBehaviour.battleData.气血恢复 += num;
						this.DelayDoSomething((float)num2 + 0.5f, delegate
						{
							_hero.battleDataBehaviour.battleData.气血恢复 -= num;
						});
					}
					else
					{
						_hero.AddBuff(item.Value);
					}
					break;
				}
				case GItemUseInBattle.真气:
					_hero.OnChangeSkillPoint(item.Value.ToInt());
					break;
				case GItemUseInBattle.气血:
					_hero.battleDataBehaviour.OnAddHP(item.Value.ToInt());
					break;
				case GItemUseInBattle.体力:
					_hero.OnChangeEnergy(item.Value.ToInt());
					break;
				}
			}
		}
		_hero.AddBtnKeyCD(tempStr, gItemDataById.使用CD);
		if (!string.IsNullOrEmpty(gItemDataById.tips))
		{
			UIManager.Instance.ShowTipOnlyOne2(gItemDataById.tips);
		}
	}

	public void HandleAttack()
	{
		if (!(UnityEngine.EventSystems.EventSystem.current == null) && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
		{
			return;
		}
		for (int i = 9; i <= 10; i++)
		{
			if (Input.GetKeyDown(BattleData.listKeyCode[i]) || Input.GetKeyDown(BattleData.listKeyCode2[i]))
			{
				btnKeyType = (BtnKeyType)i;
				switch (btnKeyType)
				{
				case BtnKeyType.Atttack:
					InputEventCache.EventType |= InputEventType.Attack;
					break;
				case BtnKeyType.Attack2:
					InputEventCache.EventType |= InputEventType.Attack2;
					break;
				}
			}
		}
	}
}
