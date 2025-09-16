using System;
using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using GProject.Data;
using UnityEngine;

public class EnemyLogic : MonoBehaviour, IEventAIListener
{
	public FiniteStateMachine FSM = new FiniteStateMachine();

	public EnemyState State;

	public EnemyState LastState;

	public EnemyType Type;

	private bool IsUse;

	public bool CouldCommand = true;

	public ESkeletonAnimation Hero;

	public bool IsDie;

	public bool Shuangle;

	public int QG;

	public int NG;

	public bool NeedResetAIData;

	public UI_AICtrl UI;

	private int BangzhanID = 1002;

	private float wudiDurationTimer;

	private EnemyBaseState BaseState;

	private EnemyNormalIdleState NormalIdleState;

	private EnemyNormalChaseState NormalChaseState;

	private EnemyNormalWandState NormalWandState;

	private EnemyNormalWandBackState NormalWandBackState;

	private EnemyNormalHurtState NormalHurtState;

	private EnemyNormalAttackChaseState NormalAttackChaseState;

	private EnemyNormalAttackState NormalAttackState;

	private EnemyNormalDefendState NormalDefendState;

	private EnemyNormalDieState NormalDieState;

	private EnemyNormalFightBackState NormalFightBackState;

	private EnemyNormalBeFightBackState NormalBeFightBackState;

	private EnemyNormalEvaState NormalEvaState;

	private EnemyNormalEvaForwardState NormalEvaForwardState;

	private EnemyNormalBoundState NormalBoundState;

	private EnemyNormalLiangqiangState NormalLiangqiangState;

	private EnemyNormalXuanyunState NormalXuanyunState;

	private EnemyNormalBoomState NormalBoomState;

	private EnemyNormalGetUpFightBackState NormalGetUpFightBackState;

	private EnemyNormalGetUpFightBack2State NormalGetUpFightBack2State;

	private EnemyNormalNGQGState NormalNGQGState;

	private EnemyNormalJinguState NormalJinguState;

	private EnemyNormalMorDefend1State NormalMorDefend1State;

	private EnemyNormalMorDefend2State NormalMorDefend2State;

	private EnemyNormalMorHurtState NormalMorHurtState;

	private EnemyNormalMorIdleState NormalMorIdleState;

	private EnemyNormalMorResetState NormalMorResetState;

	private EnemyHQAttackState HQAttackState;

	private EnemyHQChaseState HQChaseState;

	private EnemyHQDefendState HQDefendState;

	private EnemyHQDieAirState HQDieAirState;

	private EnemyHQDieState HQDieState;

	private EnemyHQEvaState HQEvaState;

	private EnemyHQFlee1State HQFlee1State;

	private EnemyHQFlee2State HQFlee2State;

	private EnemyHQFlee3State HQFlee3State;

	private EnemyHQIdleState HQIdleState;

	private EnemyHQReloadRepeat2State HQReloadRepeat2State;

	private EnemyHQReloadRepeatState HQReloadRepeatState;

	private bool hasPrintedLowHealth100;

	private bool hasPrintedLowHealth90;

	private bool hasPrintedLowHealth80;

	private bool hasPrintedLowHealth70;

	private bool hasPrintedLowHealth60;

	private bool hasPrintedLowHealth50;

	private bool hasPrintedLowHealth40;

	private bool hasPrintedLowHealth30;

	private bool hasPrintedLowHealth20;

	private bool hasPrintedLowHealth10;

	private bool hasPrintedLowHealth0;

	public List<(Vector2, Vector2)> edgeList;

	public int EdgeNearMeIndex;

	public int AIID = 1;

	public int ExtraPropertyID;

	public string AttackBati = "";

	public int UseNGQGID;

	public float SkillCD = 10f;

	public bool CouldSkill = true;

	public float SkillCDCnt;

	public Queue<string> attackQueue;

	public Queue<int> frameQueue;

	public Queue<int> typeQueue;

	public float AtkAnimationTimeCnt;

	public bool Play { get; set; } = true;

	public int UseAttackType { get; set; } = 1;

	public bool HasSecondAttack { get; set; }

	public float MaxAlertRadius { get; set; } = 5f;

	public float MinAlertRadius { get; set; } = 2f;

	public float AtkTime { get; set; } = 10f;

	public float InitChaseSpeed { get; set; } = 2f;

	public float ChaseSpeed
	{
		get
		{
			return InitChaseSpeed * 1f;
		}
		private set
		{
		}
	}

	public float InitWandSpeed { get; set; } = 2f;

	public float WandSpeed
	{
		get
		{
			return InitWandSpeed * 1f;
		}
		private set
		{
		}
	}

	public float InitAttackChaseSpeed { get; set; } = 2f;

	public float AttackChaseSpeed
	{
		get
		{
			return InitAttackChaseSpeed * 1f;
		}
		private set
		{
		}
	}

	public float AttackDistance { get; set; } = 2f;

	public float AtkTimeCnt { get; set; }

	public float DefendRate { get; set; } = 0.5f;

	public float DefendMaxRate { get; set; } = 0.5f;

	public float DefendDurationTime { get; set; } = 0.7f;

	public float DefendDurationMaxTime { get; set; } = 0.7f;

	public float DefendDeclineRate { get; set; } = 0.2f;

	public float TanfanRate { get; set; } = 0.5f;

	public float EvaRate { get; set; } = 0.05f;

	public Dictionary<string, float> SkillCDDic { get; set; } = new Dictionary<string, float>();

	public int Hit_Type { get; set; } = 1;

	public bool CouldTurnHurt { get; set; } = true;

	public int CurSpeakID { get; set; }

	public float TimeEvaCDCnt { get; set; }

	public float BoomRate { get; set; }

	public int MinBoomComboCount { get; set; }

	public bool OpenRamdomNGQG { get; set; } = true;

	public float Buff_MoveSpeedRatio { get; set; } = 1f;

	public float CurMor { get; set; }

	public float MaxMor { get; set; }

	public float MorRate { get; set; }

	public float MorRecoverySpeed { get; set; }

	public int MorRecoveryDelay { get; set; } = 99999;

	public float DelayMorCnt { get; set; }

	public float ResetMorCnt { get; set; }

	public float ResetMorMaxCnt { get; set; } = 2f;

	public bool CouldResetMor { get; set; }

	public bool MorResetTrig { get; set; } = true;

	private void Start()
	{
		Init();
	}

	private void Update()
	{
		if (IsUse)
		{
			FSM.ExecuteState();
			State = (EnemyState)FSM.CurState.ID;
			LastState = (EnemyState)FSM.LastState.ID;
			CheckWudi();
			CheckSpeak();
			CheckCD();
			CheckDie();
			DrawLine();
			DrawBound();
			UpdateCD();
			DelayMor();
			UpdateMor();
			CheckMorReset();
			DeclineCD();
		}
	}

	public void CheckWudi()
	{
		if (!(Hero != null) || !(Hero.battleDataBehaviour != null) || Hero.battleDataBehaviour.battleData == null || (int)Hero.battleDataBehaviour.hp <= 0 || MaxMor == 0f)
		{
			return;
		}
		if (Hero.IsWudi())
		{
			DeBugHelper.T("开始无敌检测容错：");
			wudiDurationTimer += Time.deltaTime;
			if (wudiDurationTimer >= 5f)
			{
				Debug.LogError("出现力竭异常：" + State);
				FSM.CouldChange = true;
				FSM.ChangeState(EnemyState.NormalIdle);
				Hero.DelHeroStatus(HeroStatus.无敌状态);
				wudiDurationTimer = 0f;
			}
		}
		else
		{
			wudiDurationTimer = 0f;
		}
	}

	public void UpdateMor()
	{
		if (MaxMor != 0f)
		{
			float fillAmount = CurMor / MaxMor;
			UI.ShiqiSlider.fillAmount = fillAmount;
		}
	}

	public void DelayMor()
	{
		if (DelayMorCnt < (float)MorRecoveryDelay)
		{
			DelayMorCnt += Time.deltaTime;
		}
		else if (CurMor < MaxMor && MorRecoverySpeed > 0f)
		{
			CurMor += MorRecoverySpeed;
		}
	}

	public void CheckCD()
	{
		if (SkillCDCnt < SkillCD && !CouldSkill)
		{
			SkillCDCnt += Time.deltaTime;
			return;
		}
		SkillCDCnt = 0f;
		CouldSkill = true;
	}

	public void GetData()
	{
		try
		{
			AIID = Singleton<GDataManager>.Instance.GetMonsterDataById(Hero.battleDataBehaviour.battleData.monsterId).AiId;
			DeBugHelper.T("怪物表中ID：" + Hero.battleDataBehaviour.battleData.monsterId);
			DeBugHelper.T("使用的AIID为怪物表中ID：" + AIID);
			if (AIID != 0)
			{
				DeBugHelper.T("攻击序列ID：" + Data_AI.Singleton.GetAttackSequenceID(AIID));
			}
			ExtraPropertyID = Singleton<GDataManager>.Instance.GetMonsterDataById(Hero.battleDataBehaviour.battleData.monsterId).ExtraProperty;
			AttackBati = Singleton<GDataManager>.Instance.GetMonsterDataById(Hero.battleDataBehaviour.battleData.monsterId).Isendure;
			CurSpeakID = Singleton<GDataManager>.Instance.GetMonsterDataById(Hero.battleDataBehaviour.battleData.monsterId).Speak;
			QG = BattleController.Singleton.GetAI_NGQGID(Hero.battleDataBehaviour.battleData.cw_f);
			NG = BattleController.Singleton.GetAI_NGQGID(Hero.battleDataBehaviour.battleData.cw_r);
			DeBugHelper.T("内功：" + NG);
			DeBugHelper.T("轻功：" + QG);
		}
		catch (Exception)
		{
			if (Type == EnemyType.Enemy)
			{
				QG = BattleController.Singleton.GetAI_NGQGID(Hero.battleDataBehaviour.battleData.cw_f);
				NG = BattleController.Singleton.GetAI_NGQGID(Hero.battleDataBehaviour.battleData.cw_r);
				if (Hero.battleDataBehaviour.battleData.武学Id == 0)
				{
					if (Hero.battleDataBehaviour.battleData.武器类型Id != 0)
					{
						_ = Hero.battleDataBehaviour.battleData.武器类型Id;
					}
				}
				else
				{
					BattleWuxueToSkillData battleWuxueToSkillData = Singleton<GDataManager>.Instance.GetBattleWuxueToSkillData(Hero.battleDataBehaviour.battleData.武学Id);
					if (StringTool.IsNoNullOrEmptyOrZero(Hero.battleDataBehaviour.battleData.cw_1) && StringTool.IsNoNullOrEmptyOrZero(Hero.battleDataBehaviour.battleData.cw_2) && StringTool.IsNoNullOrEmptyOrZero(Hero.battleDataBehaviour.battleData.cw_3) && StringTool.IsNoNullOrEmptyOrZero(Hero.battleDataBehaviour.battleData.cw_4) && StringTool.IsNoNullOrEmptyOrZero(Hero.battleDataBehaviour.battleData.cw_5))
					{
						if (battleWuxueToSkillData != null)
						{
							string[] array = new string[3]
							{
								Hero.battleDataBehaviour.battleData.cw_1,
								Hero.battleDataBehaviour.battleData.cw_2,
								Hero.battleDataBehaviour.battleData.cw_3
							}.Where((string cw) => !string.IsNullOrEmpty(cw)).ToArray();
							string text = array[UnityEngine.Random.Range(0, array.Length)];
							if (Singleton<GDataManager>.Instance.GetBattleSkillDataByName(text).weapon != Hero.battleDataBehaviour.battleData.武器类型Id)
							{
								AIID = SelectAIIDByWeapon(Hero.battleDataBehaviour.battleData.武器类型Id);
								if (AIID == 0)
								{
									AIID = 1;
								}
								DeBugHelper.T("该敌人使用的招式和当前武器不符" + text + " ,使用的AI为：" + AIID);
							}
							else
							{
								AIID = battleWuxueToSkillData.AI;
							}
						}
						if (AIID == 0)
						{
							AIID = 1;
						}
						DeBugHelper.T("该敌人武学ID齐全!使用的AI为：" + AIID);
					}
					else
					{
						string[] array2 = new string[5]
						{
							Hero.battleDataBehaviour.battleData.cw_1,
							Hero.battleDataBehaviour.battleData.cw_2,
							Hero.battleDataBehaviour.battleData.cw_3,
							Hero.battleDataBehaviour.battleData.cw_4,
							Hero.battleDataBehaviour.battleData.cw_5
						}.Where((string cw) => !string.IsNullOrEmpty(cw)).ToArray();
						string text2 = ((array2.Length == 0) ? string.Empty : array2[UnityEngine.Random.Range(0, array2.Length)]);
						BattleSkillData battleSkillDataByName = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(text2);
						if (battleSkillDataByName != null)
						{
							DeBugHelper.T("招式武器类型ID：" + battleSkillDataByName.weapon);
							DeBugHelper.T("自身武器类型ID：" + Hero.battleDataBehaviour.battleData.武器类型Id);
							if (battleSkillDataByName.weapon != Hero.battleDataBehaviour.battleData.武器类型Id)
							{
								AIID = SelectAIIDByWeapon(Hero.battleDataBehaviour.battleData.武器类型Id);
								if (AIID == 0)
								{
									AIID = 1;
								}
								DeBugHelper.T("该敌人的使用的招式和当前武器不符" + text2 + " ,使用的AI为：" + AIID);
							}
							else
							{
								AIID = battleSkillDataByName.AttackID;
								if (AIID == 0)
								{
									AIID = 1;
								}
								NeedResetAIData = true;
								DeBugHelper.T("该敌人的武学ID不全! 选择的招式：" + text2 + " ,使用的AI为：" + AIID);
							}
						}
					}
				}
			}
			else if (Type == EnemyType.Partner)
			{
				QG = BattleController.Singleton.GetAI_NGQGID(Hero.battleDataBehaviour.battleData.cw_f);
				NG = BattleController.Singleton.GetAI_NGQGID(Hero.battleDataBehaviour.battleData.cw_r);
				if (Hero.battleDataBehaviour.battleData.武学Id == 0)
				{
					if (Hero.battleDataBehaviour.battleData.武器类型Id != 0)
					{
						_ = Hero.battleDataBehaviour.battleData.武器类型Id;
					}
				}
				else
				{
					BattleWuxueToSkillData battleWuxueToSkillData2 = Singleton<GDataManager>.Instance.GetBattleWuxueToSkillData(Hero.battleDataBehaviour.battleData.武学Id);
					if (StringTool.IsNoNullOrEmptyOrZero(Hero.battleDataBehaviour.battleData.cw_1) && StringTool.IsNoNullOrEmptyOrZero(Hero.battleDataBehaviour.battleData.cw_2) && StringTool.IsNoNullOrEmptyOrZero(Hero.battleDataBehaviour.battleData.cw_3) && StringTool.IsNoNullOrEmptyOrZero(Hero.battleDataBehaviour.battleData.cw_4) && StringTool.IsNoNullOrEmptyOrZero(Hero.battleDataBehaviour.battleData.cw_5))
					{
						if (battleWuxueToSkillData2 != null)
						{
							string[] array3 = new string[3]
							{
								Hero.battleDataBehaviour.battleData.cw_1,
								Hero.battleDataBehaviour.battleData.cw_2,
								Hero.battleDataBehaviour.battleData.cw_3
							}.Where((string cw) => !string.IsNullOrEmpty(cw)).ToArray();
							string text3 = ((array3.Length == 0) ? string.Empty : array3[UnityEngine.Random.Range(0, array3.Length)]);
							if (Singleton<GDataManager>.Instance.GetBattleSkillDataByName(text3).weapon != Hero.battleDataBehaviour.battleData.武器类型Id)
							{
								AIID = SelectAIIDByWeapon(Hero.battleDataBehaviour.battleData.武器类型Id);
								if (AIID == 0)
								{
									AIID = 1;
								}
								DeBugHelper.T("该同伴使用的招式和当前武器不符" + text3 + " ,使用的AI为：" + AIID);
							}
							else
							{
								AIID = battleWuxueToSkillData2.AI;
							}
						}
						if (AIID == 0)
						{
							AIID = 1;
						}
						DeBugHelper.T("该同伴武学ID齐全!使用的AI为：" + AIID);
					}
					else
					{
						string[] array4 = new string[5]
						{
							Hero.battleDataBehaviour.battleData.cw_1,
							Hero.battleDataBehaviour.battleData.cw_2,
							Hero.battleDataBehaviour.battleData.cw_3,
							Hero.battleDataBehaviour.battleData.cw_4,
							Hero.battleDataBehaviour.battleData.cw_5
						}.Where((string cw) => !string.IsNullOrEmpty(cw)).ToArray();
						string text4 = ((array4.Length == 0) ? string.Empty : array4[UnityEngine.Random.Range(0, array4.Length)]);
						BattleSkillData battleSkillDataByName2 = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(text4);
						if (battleSkillDataByName2 != null)
						{
							DeBugHelper.T("招式武器类型ID：" + battleSkillDataByName2.weapon);
							DeBugHelper.T("自身武器类型ID：" + Hero.battleDataBehaviour.battleData.武器类型Id);
							if (battleSkillDataByName2.weapon != Hero.battleDataBehaviour.battleData.武器类型Id)
							{
								AIID = SelectAIIDByWeapon(Hero.battleDataBehaviour.battleData.武器类型Id);
								if (AIID == 0)
								{
									AIID = 1;
								}
								DeBugHelper.T("该同伴使用的招式和当前武器不符" + text4 + " ,使用的AI为：" + AIID);
							}
							else
							{
								AIID = battleSkillDataByName2.AttackID;
								if (AIID == 0)
								{
									AIID = 1;
								}
								NeedResetAIData = true;
								DeBugHelper.T("该同伴武学ID不全! 选择的招式：" + text4 + " ,使用的AI为：" + AIID);
							}
						}
					}
				}
			}
		}
		if (AIID == 0)
		{
			AIID = 1;
		}
		AIID.Let(delegate(int id)
		{
			MaxAlertRadius = Data_AI.Singleton.GetMaxAlertRadius(id);
			MinAlertRadius = Data_AI.Singleton.GetMinAlertRadius(id);
			AtkTime = Data_AI.Singleton.GetAtkTime(id);
			InitChaseSpeed = Data_AI.Singleton.GetChaseSpeed(id) / 250f;
			InitWandSpeed = Data_AI.Singleton.GetWandSpeed(id) / 250f;
			InitAttackChaseSpeed = Data_AI.Singleton.GetAttackChaseSpeed(id) / 250f;
			AttackDistance = Data_AI.Singleton.GetAttackDistance(id);
			DefendMaxRate = Data_AI.Singleton.GetDefendRate(id);
			DefendRate = DefendMaxRate;
			DefendDeclineRate = Data_AI.Singleton.GetDefendDeclineRate(id);
			DefendDurationMaxTime = Data_AI.Singleton.GetDefendDurationTime(id);
			DefendDurationTime = 0f;
			TanfanRate = Data_AI.Singleton.GetFightBackRate(id);
			EvaRate = Data_AI.Singleton.GetEvaRate(id);
			BoomRate = Data_AI.Singleton.GetBoomRate(id);
			HasSecondAttack = Data_AI.Singleton.GetAttackSequence2ID(id) != "0";
			MinBoomComboCount = Data_AI.Singleton.GetMinBoomComboCount(id);
		});
		if (ExtraPropertyID == 0)
		{
			return;
		}
		ExtraPropertyID.Let(delegate(int id)
		{
			ResetMorMaxCnt = Data_BattleProperty.Singleton.GetResetMorMaxCnt(id);
			MorRate = Data_BattleProperty.Singleton.GetMorRate(id);
			MaxMor = Data_BattleProperty.Singleton.GetMorMax(id) * (float)Hero.battleDataBehaviour.hpMax;
			CurMor = MaxMor;
			MorRecoverySpeed = Data_BattleProperty.Singleton.GetMorRecoverySpeed(id);
			MorRecoveryDelay = Data_BattleProperty.Singleton.GetMorRecoveryDelay(id);
			if (MaxMor != 0f)
			{
				DefendRate = 0f;
				DeBugHelper.T("当前拼刀概率：" + MorRate);
				TanfanRate = Data_BattleProperty.Singleton.GetFightBackRate(id);
				DeBugHelper.T("当前弹反概率：" + TanfanRate);
				EvaRate = Data_BattleProperty.Singleton.GetEvaRate(id);
				DeBugHelper.T("当前闪避概率：" + EvaRate);
			}
			try
			{
				UI = Hero.gameObject.GetComponentInChildren<UI_AICtrl>();
				UI.ShiqiArea.gameObject.SetActive(value: true);
				UI.TiliArea.gameObject.SetActive(value: false);
				UI.TiliArea2.gameObject.SetActive(value: false);
				UI.ShiqiArea.gameObject.transform.position = UI.TiliArea.transform.position;
			}
			catch (Exception)
			{
				Debug.LogError("ui显示异常！");
			}
		});
	}

	public void Init()
	{
		BattleARPG.Instance.DelayDoSomething(0.5f, delegate
		{
			Hero = GetComponentInChildren<ESkeletonAnimation>();
			if (Hero.battleDataBehaviour.battleData.武器类型Id > -1)
			{
				Hero.UseNewAI = true;
			}
			IsUse = Hero.UseNewAI;
			Hero.IsPlayer.MapFalse(delegate
			{
				(IsUse || Hero.battleDataBehaviour.battleData.武器类型Id > -1).MapTrue(delegate
				{
					Launch();
				});
			});
			if (!Hero.IsPlayer && Hero.IsPlayerSide)
			{
				Type = EnemyType.Partner;
				BattleController.Singleton.AddAnPartner(Hero);
				if (BattleController.Singleton.PartnerList.Count == 1)
				{
					if (BattleARPG.Instance.Dungeon.DungeonRuntimeData.battleScene.id != BangzhanID)
					{
						base.transform.position = new Vector3(BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().xMin + 3f, BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().yMax - 2f, 0f);
					}
				}
				else if (BattleController.Singleton.PartnerList.Count == 2)
				{
					if (BattleARPG.Instance.Dungeon.DungeonRuntimeData.battleScene.id != BangzhanID)
					{
						base.transform.position = new Vector3(BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().xMin + 3f, BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().yMin + 2f, 0f);
					}
				}
				else if (BattleController.Singleton.PartnerList.Count == 3)
				{
					if (BattleARPG.Instance.Dungeon.DungeonRuntimeData.battleScene.id != BangzhanID)
					{
						base.transform.position = new Vector3(BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().xMax - 3f, BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().yMin + 2f, 0f);
					}
				}
				else if (BattleController.Singleton.PartnerList.Count == 4)
				{
					if (BattleARPG.Instance.Dungeon.DungeonRuntimeData.battleScene.id != BangzhanID)
					{
						base.transform.position = new Vector3(BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().xMax - 3f, BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect().yMax - 2f, 0f);
					}
				}
				else
				{
					Rect curRoomOpenAreaRect = BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect();
					if (BattleARPG.Instance.Dungeon.DungeonRuntimeData.battleScene.id != BangzhanID)
					{
						base.transform.position = new Vector3(curRoomOpenAreaRect.xMin + (curRoomOpenAreaRect.xMax - curRoomOpenAreaRect.xMin) / 2f, curRoomOpenAreaRect.yMin + (curRoomOpenAreaRect.yMax - curRoomOpenAreaRect.yMin) / 2f, 0f);
					}
				}
			}
			if (!Hero.IsPlayer && !Hero.IsPlayerSide)
			{
				Type = EnemyType.Enemy;
				BattleController.Singleton.AddAnEnemy(Hero);
			}
			GetData();
			InitBound();
			SetUI();
		});
	}

	public void SetUI()
	{
	}

	public void ClearCD()
	{
		SkillCDDic.Clear();
		DeBugHelper.T("清除CD！");
	}

	public void DeclineCD()
	{
		foreach (string item in SkillCDDic.Keys.ToList())
		{
			if (SkillCDDic.ContainsKey(item))
			{
				SkillCDDic[item] -= Time.deltaTime;
				if (SkillCDDic[item] <= 0f)
				{
					SkillCDDic.Remove(item);
				}
			}
		}
	}

	public int SelectAIIDByWeapon(int WeaponID)
	{
		int result = 1;
		switch (WeaponID)
		{
		case 1:
			result = 6;
			break;
		case 2:
			result = 1;
			break;
		case 3:
			result = 9;
			break;
		case 4:
			result = 10;
			break;
		case 5:
			result = 13;
			break;
		case 6:
			result = 14;
			break;
		case 7:
			result = 0;
			break;
		case 8:
			result = 0;
			break;
		case 9:
			result = 15;
			break;
		case 10:
			result = 16;
			break;
		case 11:
			result = 17;
			break;
		case 12:
			result = 19;
			break;
		case 13:
			result = 38;
			break;
		case 14:
			result = 18;
			break;
		case 15:
			result = 20;
			break;
		}
		return result;
	}

	public void OnDestroy()
	{
		RemoveListener();
	}

	public void ResetData()
	{
		DefendRate = DefendMaxRate;
		AtkTimeCnt = 0f;
	}

	private void Launch()
	{
		InitState();
	}

	private void InitState()
	{
		BaseState = new EnemyBaseState(base.transform, FSM);
		NormalIdleState = new EnemyNormalIdleState(base.transform, FSM);
		NormalChaseState = new EnemyNormalChaseState(base.transform, FSM);
		NormalWandState = new EnemyNormalWandState(base.transform, FSM);
		NormalWandBackState = new EnemyNormalWandBackState(base.transform, FSM);
		NormalHurtState = new EnemyNormalHurtState(base.transform, FSM);
		NormalAttackChaseState = new EnemyNormalAttackChaseState(base.transform, FSM);
		NormalAttackState = new EnemyNormalAttackState(base.transform, FSM);
		NormalDefendState = new EnemyNormalDefendState(base.transform, FSM);
		NormalDieState = new EnemyNormalDieState(base.transform, FSM);
		NormalFightBackState = new EnemyNormalFightBackState(base.transform, FSM);
		NormalBeFightBackState = new EnemyNormalBeFightBackState(base.transform, FSM);
		NormalEvaState = new EnemyNormalEvaState(base.transform, FSM);
		NormalEvaForwardState = new EnemyNormalEvaForwardState(base.transform, FSM);
		NormalBoundState = new EnemyNormalBoundState(base.transform, FSM);
		NormalLiangqiangState = new EnemyNormalLiangqiangState(base.transform, FSM);
		NormalXuanyunState = new EnemyNormalXuanyunState(base.transform, FSM);
		NormalBoomState = new EnemyNormalBoomState(base.transform, FSM);
		NormalGetUpFightBackState = new EnemyNormalGetUpFightBackState(base.transform, FSM);
		NormalGetUpFightBack2State = new EnemyNormalGetUpFightBack2State(base.transform, FSM);
		NormalNGQGState = new EnemyNormalNGQGState(base.transform, FSM);
		NormalJinguState = new EnemyNormalJinguState(base.transform, FSM);
		NormalMorDefend1State = new EnemyNormalMorDefend1State(base.transform, FSM);
		NormalMorDefend2State = new EnemyNormalMorDefend2State(base.transform, FSM);
		NormalMorHurtState = new EnemyNormalMorHurtState(base.transform, FSM);
		NormalMorIdleState = new EnemyNormalMorIdleState(base.transform, FSM);
		NormalMorResetState = new EnemyNormalMorResetState(base.transform, FSM);
		HQAttackState = new EnemyHQAttackState(base.transform, FSM);
		HQChaseState = new EnemyHQChaseState(base.transform, FSM);
		HQDefendState = new EnemyHQDefendState(base.transform, FSM);
		HQDieAirState = new EnemyHQDieAirState(base.transform, FSM);
		HQDieState = new EnemyHQDieState(base.transform, FSM);
		HQEvaState = new EnemyHQEvaState(base.transform, FSM);
		HQFlee1State = new EnemyHQFlee1State(base.transform, FSM);
		HQFlee2State = new EnemyHQFlee2State(base.transform, FSM);
		HQFlee3State = new EnemyHQFlee3State(base.transform, FSM);
		HQIdleState = new EnemyHQIdleState(base.transform, FSM);
		HQReloadRepeat2State = new EnemyHQReloadRepeat2State(base.transform, FSM);
		HQReloadRepeatState = new EnemyHQReloadRepeatState(base.transform, FSM);
		AddFSMState();
		AddListener();
		FSM.SetInitState(0);
	}

	private void AddFSMState()
	{
		FSM.AddState(BaseState);
		FSM.AddState(NormalIdleState);
		FSM.AddState(NormalChaseState);
		FSM.AddState(NormalWandState);
		FSM.AddState(NormalWandBackState);
		FSM.AddState(NormalHurtState);
		FSM.AddState(NormalAttackChaseState);
		FSM.AddState(NormalAttackState);
		FSM.AddState(NormalDefendState);
		FSM.AddState(NormalDieState);
		FSM.AddState(NormalFightBackState);
		FSM.AddState(NormalBeFightBackState);
		FSM.AddState(NormalEvaState);
		FSM.AddState(NormalEvaForwardState);
		FSM.AddState(NormalBoundState);
		FSM.AddState(NormalLiangqiangState);
		FSM.AddState(NormalXuanyunState);
		FSM.AddState(NormalBoomState);
		FSM.AddState(NormalGetUpFightBackState);
		FSM.AddState(NormalGetUpFightBack2State);
		FSM.AddState(NormalNGQGState);
		FSM.AddState(NormalJinguState);
		FSM.AddState(NormalMorDefend1State);
		FSM.AddState(NormalMorDefend2State);
		FSM.AddState(NormalMorHurtState);
		FSM.AddState(NormalMorIdleState);
		FSM.AddState(NormalMorResetState);
		FSM.AddState(HQAttackState);
		FSM.AddState(HQChaseState);
		FSM.AddState(HQDefendState);
		FSM.AddState(HQDieAirState);
		FSM.AddState(HQDieState);
		FSM.AddState(HQEvaState);
		FSM.AddState(HQFlee1State);
		FSM.AddState(HQFlee2State);
		FSM.AddState(HQFlee3State);
		FSM.AddState(HQIdleState);
		FSM.AddState(HQReloadRepeat2State);
		FSM.AddState(HQReloadRepeatState);
	}

	private void AddListener()
	{
	}

	private void RemoveListener()
	{
	}

	public void ChangeState(int ID)
	{
		FSM.ChangeState(ID);
	}

	public void OnEventAITrigger(EventAI e)
	{
		throw new NotImplementedException();
	}

	public void Flip(bool forward, Vector3 target)
	{
		if (!(Hero == null))
		{
			if ((!forward) ? (Hero.gameObject.transform.parent.transform.position.x < target.x) : (Hero.gameObject.transform.parent.transform.position.x > target.x))
			{
				Hero.skeleton.ScaleX = ((Hero.skeleton.ScaleX < 0f) ? (0f - Hero.skeleton.ScaleX) : Hero.skeleton.ScaleX);
			}
			else
			{
				Hero.skeleton.ScaleX = ((Hero.skeleton.ScaleX > 0f) ? (0f - Hero.skeleton.ScaleX) : Hero.skeleton.ScaleX);
			}
		}
	}

	public void Flip(bool forward)
	{
		if (!(Hero.CurAttackTarget == null))
		{
			if ((!forward) ? (Hero.gameObject.transform.parent.transform.position.x < Hero.CurAttackTarget.transform.parent.transform.position.x) : (Hero.gameObject.transform.parent.transform.position.x > Hero.CurAttackTarget.transform.parent.transform.position.x))
			{
				Hero.skeleton.ScaleX = ((Hero.skeleton.ScaleX < 0f) ? (0f - Hero.skeleton.ScaleX) : Hero.skeleton.ScaleX);
			}
			else
			{
				Hero.skeleton.ScaleX = ((Hero.skeleton.ScaleX > 0f) ? (0f - Hero.skeleton.ScaleX) : Hero.skeleton.ScaleX);
			}
		}
	}

	public int SelectAIIDByWeaponID(int weaponID)
	{
		int result = 0;
		switch (weaponID)
		{
		case 1:
			result = 121;
			break;
		case 2:
			result = 120;
			break;
		case 3:
			result = 123;
			break;
		case 4:
			result = 122;
			break;
		case 5:
			result = 126;
			break;
		case 6:
			result = 127;
			break;
		case 7:
			result = 0;
			break;
		case 8:
			result = 0;
			break;
		case 9:
			result = 125;
			break;
		case 10:
			result = 124;
			break;
		case 11:
			result = 130;
			break;
		case 12:
			result = 128;
			break;
		case 13:
			result = 0;
			break;
		case 14:
			result = 131;
			break;
		case 15:
			result = 129;
			break;
		}
		return result;
	}

	public int SelectAIIDBySkillID(int SkillID)
	{
		int result = 0;
		BattleWuxueToSkillData battleWuxueToSkillData = Singleton<GDataManager>.Instance.GetBattleWuxueToSkillData(SkillID);
		if (battleWuxueToSkillData != null)
		{
			result = battleWuxueToSkillData.AI;
		}
		return result;
	}

	public void CheckSpeak()
	{
		if (CurSpeakID != 0)
		{
			float num = (float)Hero.battleDataBehaviour.HP / (float)Hero.battleDataBehaviour.hpMax;
			if (num <= 0f && !hasPrintedLowHealth0 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower0(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower0(CurSpeakID), base.transform);
				hasPrintedLowHealth0 = true;
				SetHigherHealthFlags(0);
			}
			else if (num <= 0.1f && !hasPrintedLowHealth10 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower10(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower10(CurSpeakID), base.transform);
				hasPrintedLowHealth10 = true;
				SetHigherHealthFlags(10);
			}
			else if (num <= 0.2f && !hasPrintedLowHealth20 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower20(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower20(CurSpeakID), base.transform);
				hasPrintedLowHealth20 = true;
				SetHigherHealthFlags(20);
			}
			else if (num <= 0.3f && !hasPrintedLowHealth30 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower30(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower30(CurSpeakID), base.transform);
				hasPrintedLowHealth30 = true;
				SetHigherHealthFlags(30);
			}
			else if (num <= 0.4f && !hasPrintedLowHealth40 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower40(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower40(CurSpeakID), base.transform);
				hasPrintedLowHealth40 = true;
				SetHigherHealthFlags(40);
			}
			else if (num <= 0.5f && !hasPrintedLowHealth50 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower50(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower50(CurSpeakID), base.transform);
				hasPrintedLowHealth50 = true;
				SetHigherHealthFlags(50);
			}
			else if (num <= 0.6f && !hasPrintedLowHealth60 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower60(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower60(CurSpeakID), base.transform);
				hasPrintedLowHealth60 = true;
				SetHigherHealthFlags(60);
			}
			else if (num <= 0.7f && !hasPrintedLowHealth70 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower70(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower70(CurSpeakID), base.transform);
				hasPrintedLowHealth70 = true;
				SetHigherHealthFlags(70);
			}
			else if (num <= 0.8f && !hasPrintedLowHealth80 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower80(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower80(CurSpeakID), base.transform);
				hasPrintedLowHealth80 = true;
				SetHigherHealthFlags(80);
			}
			else if (num <= 0.9f && !hasPrintedLowHealth90 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower90(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower90(CurSpeakID), base.transform);
				hasPrintedLowHealth90 = true;
				SetHigherHealthFlags(90);
			}
			else if (num <= 1f && !hasPrintedLowHealth100 && !string.IsNullOrEmpty(Data_Speak.Singleton.GetHpLower100(CurSpeakID)))
			{
				BattleEffectManager.Instance.ShowTalk(Data_Speak.Singleton.GetHpLower100(CurSpeakID), base.transform);
				hasPrintedLowHealth100 = true;
				SetHigherHealthFlags(100);
			}
		}
	}

	private void SetHigherHealthFlags(int percentage)
	{
		if (percentage <= 100)
		{
			hasPrintedLowHealth100 = true;
		}
		if (percentage <= 90)
		{
			hasPrintedLowHealth90 = true;
		}
		if (percentage <= 80)
		{
			hasPrintedLowHealth80 = true;
		}
		if (percentage <= 70)
		{
			hasPrintedLowHealth70 = true;
		}
		if (percentage <= 60)
		{
			hasPrintedLowHealth60 = true;
		}
		if (percentage <= 50)
		{
			hasPrintedLowHealth50 = true;
		}
		if (percentage <= 40)
		{
			hasPrintedLowHealth40 = true;
		}
		if (percentage <= 30)
		{
			hasPrintedLowHealth30 = true;
		}
		if (percentage <= 20)
		{
			hasPrintedLowHealth20 = true;
		}
		if (percentage <= 10)
		{
			hasPrintedLowHealth10 = true;
		}
		if (percentage <= 0)
		{
			hasPrintedLowHealth0 = true;
		}
	}

	public void UpdateCD()
	{
		if (!(TimeEvaCDCnt <= 0f))
		{
			TimeEvaCDCnt -= Time.deltaTime;
		}
	}

	public void DrawLine()
	{
		if (Hero.CurAttackTarget != null)
		{
			if (Hero.CurAttackTarget.IsPlayer)
			{
				Color red = Color.red;
				Debug.DrawLine(Hero.CurAttackTarget.transform.position, base.transform.position, red);
				BattleTools.Singleton.DrawCircle(Hero.CurAttackTarget.transform.position, 0.2f, 100, red);
			}
			else if (!Hero.CurAttackTarget.IsPlayer && Hero.CurAttackTarget.IsPlayerSide)
			{
				Color red = Color.cyan;
				Debug.DrawLine(Hero.CurAttackTarget.transform.position, base.transform.position, red);
				BattleTools.Singleton.DrawCircle(Hero.CurAttackTarget.transform.position, 0.2f, 100, red);
			}
			else
			{
				Color red = Color.green;
				Debug.DrawLine(Hero.CurAttackTarget.transform.position, base.transform.position, red);
				BattleTools.Singleton.DrawCircle(Hero.CurAttackTarget.transform.position, 0.2f, 100, red);
			}
		}
	}

	public void CheckDie()
	{
		if (Hero.battleDataBehaviour.HP <= 0)
		{
			Hero.battleDataBehaviour.HP = -99999;
			if (!Hero.CurrentState.StateName.Contains("击飞") && !Hero.CurrentState.StateName.Contains("浮空"))
			{
				FSM.ChangeState(EnemyState.NormalDie);
			}
		}
		else
		{
			ReleaseNG_NotOnHurtOrAttack(IsNG: true);
			ReleaseNG_NotOnHurtOrAttack(IsNG: false);
		}
	}

	public void InitBound()
	{
		edgeList = BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaEdgeList();
		DeBugHelper.T("地图边界:" + IsRectangleWithTolerance(edgeList));
	}

	public void DrawBound()
	{
		if (edgeList == null || edgeList.Count == 0)
		{
			return;
		}
		float num = float.MaxValue;
		for (int i = 0; i < edgeList.Count; i++)
		{
			Vector2 item = edgeList[i].Item1;
			Vector2 item2 = edgeList[i].Item2;
			float num2 = DistancePointToLineSegment(base.transform.position, item, item2);
			if (num2 < num)
			{
				num = num2;
				EdgeNearMeIndex = i;
			}
		}
		for (int j = 0; j < edgeList.Count; j++)
		{
			Vector2 item3 = edgeList[j].Item1;
			Vector2 item4 = edgeList[j].Item2;
			Color color = ((j == EdgeNearMeIndex) ? Color.green : Color.yellow);
			Debug.DrawLine(new Vector3(item3.x, item3.y, 0f), new Vector3(item4.x, item4.y, 0f), color);
		}
	}

	private float DistancePointToLineSegment(Vector2 point, Vector2 start, Vector2 end)
	{
		float sqrMagnitude = (end - start).sqrMagnitude;
		if (sqrMagnitude == 0f)
		{
			return (point - start).magnitude;
		}
		float num = Mathf.Max(0f, Mathf.Min(1f, Vector2.Dot(point - start, end - start) / sqrMagnitude));
		Vector2 vector = start + num * (end - start);
		return (point - vector).magnitude;
	}

	public bool IsRectangleWithTolerance(List<(Vector2, Vector2)> bound, float angleTolerance = 5f, float lengthTolerance = 0.01f)
	{
		if (bound.Count != 4)
		{
			return false;
		}
		Vector2 vector = bound[0].Item2 - bound[0].Item1;
		Vector2 vector2 = bound[1].Item2 - bound[1].Item1;
		Vector2 vector3 = bound[2].Item2 - bound[2].Item1;
		Vector2 vector4 = bound[3].Item2 - bound[3].Item1;
		if (!IsPerpendicular(vector, vector2, angleTolerance) || !IsPerpendicular(vector2, vector3, angleTolerance) || !IsPerpendicular(vector3, vector4, angleTolerance) || !IsPerpendicular(vector4, vector, angleTolerance))
		{
			return false;
		}
		if (!IsParallel(vector, vector3, angleTolerance) || !(Math.Abs(VectorLength(vector) - VectorLength(vector3)) < lengthTolerance) || !IsParallel(vector2, vector4, angleTolerance) || !(Math.Abs(VectorLength(vector2) - VectorLength(vector4)) < lengthTolerance))
		{
			return false;
		}
		return true;
	}

	private float VectorLength(Vector2 v)
	{
		return (float)Math.Sqrt(v.x * v.x + v.y * v.y);
	}

	private bool IsPerpendicular(Vector2 v1, Vector2 v2, float angleTolerance)
	{
		float num = Vector2.Dot(v1, v2);
		float num2 = VectorLength(v1) * VectorLength(v2);
		if (num2 == 0f)
		{
			return false;
		}
		return Math.Abs((float)(Math.Acos(num / num2) * (180.0 / Math.PI)) - 90f) <= angleTolerance;
	}

	private bool IsParallel(Vector2 v1, Vector2 v2, float angleTolerance)
	{
		float num = Vector2.Dot(v1, v2);
		float num2 = VectorLength(v1) * VectorLength(v2);
		if (num2 == 0f)
		{
			return false;
		}
		float num3 = (float)(Math.Acos(num / num2) * (180.0 / Math.PI));
		if (!(Math.Abs(num3) <= angleTolerance))
		{
			return Math.Abs(num3 - 180f) <= angleTolerance;
		}
		return true;
	}

	public void ReleaseNG_NotOnHurtOrAttack(bool IsNG)
	{
		int num = (IsNG ? NG : QG);
		if (num != 0 && Data_AI_NGQG.Singleton.GetReleaseStateNeed(num) == 3 && FSM.CurState.ID != 77 && FSM.CurState.ID != 53 && FSM.CurState.ID != 79 && FSM.CurState.ID != 60 && FSM.CurState.ID != 56 && FSM.CurState.ID != 50 && !Hero.CurrentState.StateName.Contains("受创") && !Hero.CurrentState.StateName.Contains("击飞") && !Hero.CurrentState.StateName.Contains("Skill") && !Hero.CurrentState.StateName.Contains("A") && !Hero.CurrentState.StateName.Contains("neigong") && !Hero.CurrentState.StateName.Contains("qinggong") && !Hero.CurrentState.StateName.Contains("B") && !CheckCD(Hero, Data_AI_NGQG.Singleton.GetCardID(num)) && (Data_AI_NGQG.Singleton.GetReleaseHpNeed(num) == 0f || !((float)(int)Hero.battleDataBehaviour.hp / (float)Hero.battleDataBehaviour.hpMax > Data_AI_NGQG.Singleton.GetReleaseHpNeed(num))))
		{
			UseNGQGID = num;
			FSM.ChangeState(EnemyState.NormalNGQG);
		}
	}

	public void ReleaseNG_OnAttackChase(bool IsNG)
	{
		int num = (IsNG ? NG : QG);
		if (num != 0 && Data_AI_NGQG.Singleton.GetReleaseStateNeed(num) == 1 && FSM.CurState.ID != 77 && FSM.CurState.ID != 53 && FSM.CurState.ID != 79 && !Hero.CurrentState.StateName.Contains("受创") && !Hero.CurrentState.StateName.Contains("击飞") && !Hero.CurrentState.StateName.Contains("Skill") && !Hero.CurrentState.StateName.Contains("A") && !Hero.CurrentState.StateName.Contains("neigong") && !Hero.CurrentState.StateName.Contains("qinggong") && !Hero.CurrentState.StateName.Contains("B") && !CheckCD(Hero, Data_AI_NGQG.Singleton.GetCardID(num)) && (Data_AI_NGQG.Singleton.GetReleaseHpNeed(num) == 0f || !((float)(int)Hero.battleDataBehaviour.hp / (float)Hero.battleDataBehaviour.hpMax > Data_AI_NGQG.Singleton.GetReleaseHpNeed(num))))
		{
			UseNGQGID = num;
			FSM.ChangeState(EnemyState.NormalNGQG);
		}
	}

	public void ReleaseNG_OnAttack(bool IsNG)
	{
		int num = (IsNG ? NG : QG);
		if (num != 0 && Data_AI_NGQG.Singleton.GetReleaseStateNeed(num) == 2 && FSM.CurState.ID != 53 && FSM.CurState.ID != 79 && !Hero.CurrentState.StateName.Contains("受创") && !Hero.CurrentState.StateName.Contains("击飞") && !Hero.CurrentState.StateName.Contains("Skill") && !Hero.CurrentState.StateName.Contains("A") && !Hero.CurrentState.StateName.Contains("neigong") && !Hero.CurrentState.StateName.Contains("qinggong") && !Hero.CurrentState.StateName.Contains("B") && !CheckCD(Hero, Data_AI_NGQG.Singleton.GetCardID(num)) && (Data_AI_NGQG.Singleton.GetReleaseHpNeed(num) == 0f || !((float)(int)Hero.battleDataBehaviour.hp / (float)Hero.battleDataBehaviour.hpMax > Data_AI_NGQG.Singleton.GetReleaseHpNeed(num))))
		{
			UseNGQGID = num;
			FSM.ChangeState(EnemyState.NormalNGQG);
		}
	}

	public bool CheckCD(ESkeletonAnimation hero, int ActionID)
	{
		return hero.IsKeyOnCD(ActionID.ToString());
	}

	public void CheckMorReset()
	{
		if (!CouldResetMor)
		{
			return;
		}
		if (ResetMorCnt > ResetMorMaxCnt)
		{
			if (Hero.IsHeroStatus(HeroStatus.浮空继续))
			{
				Hero.SetHeroStatus(HeroStatus.无敌状态);
				return;
			}
			Hero.DelHeroStatus(HeroStatus.无敌状态);
			FSM.ChangeState(EnemyState.NormalMorReset);
		}
		else
		{
			ResetMorCnt += Time.deltaTime;
		}
	}
}
