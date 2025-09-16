using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using ECA;
using GProject.Data;
using IEvent;
using Spine.Unity;
using UnityEngine;

public class FlyItemLogic : MonoBehaviour
{
	public enum CallType
	{
		Vanish = 1,
		Hit,
		FallDown
	}

	public enum DieType
	{
		Vanish = 1,
		Hit,
		FallDown,
		HitAndFallDown
	}

	public enum HitForwardType
	{
		Hit_Hero = 1,
		Hit_FlyItem,
		Born_Hero,
		Born_FlyItem
	}

	private const string BulletObjectName = "bullet";

	private const string GroundObjectName = "G";

	private const string TrailObjectName = "Trail";

	private const string GedangClipName = "shouji_gedang";

	private const string NullClipName = "0";

	private const string EnemyTag = "Enemy";

	private const string PlayerTag = "Player";

	private const float DelayCheckGround = 0.034f;

	private const float FrameTime = 0.03333334f;

	public FlyItemModel data;

	[SerializeField]
	private Vector2 velocity;

	[SerializeField]
	private Vector2 acceleration;

	private bool isUpdate = true;

	private bool couldMove;

	private bool isDeath;

	private int curColliderCheckCount;

	private bool couldCheckGround;

	private float initLifeTime;

	private Transform anim;

	private Transform ground;

	public float HitBackSpeed;

	public float HitBackTime;

	public Vector2 HitSpeedFinal;

	public Vector2 delayFrameFinal;

	public HeroStatus heroStateFinal;

	public int Gravity = 20;

	public float FalldownTimeSpeed = 1f;

	public bool CouldFlash;

	public Vector4 FlashColor;

	public float FlashTime;

	public float FlashSpeed;

	public string texiaoName = string.Empty;

	public Vector2 texiaoNameOffset = Vector2.zero;

	public float texiaoNameScale;

	public int texiaoNameRotation;

	public BattleEffectType texiaoType = BattleEffectType.受击;

	public string texiao2Name = string.Empty;

	public Vector2 texiao2NameOffset = Vector2.zero;

	public float texiao2NameScale;

	public int texiao2NameRotation;

	public BattleEffectType texiao2Type = BattleEffectType.受击;

	public bool CouldAmb;

	public float AmbDuration;

	public float AmbSpeed;

	public float InitAmb;

	public bool CouldPlayerShake;

	public float PlayerShakeTime;

	public bool CouldShake;

	public float ShakeDuration = 2f;

	public float ShakeFadeoutTime = 7f;

	public float ShakePower = 1f;

	public float ShakeFre = 0.01f;

	public ShakeType shakeType;

	public bool HitDizz;

	public float FaceTowardOffest;

	private List<ESkeletonAnimation> hitColliders;

	private Vector2 ColliderOffset;

	private Vector2 ColliderSize;

	public bool SEEnabled = true;

	[HideInInspector]
	public ESkeletonAnimation Hero { get; set; }

	[HideInInspector]
	public List<ESkeletonAnimation> EnemyList { get; set; }

	[HideInInspector]
	public FlyItemLogic SourceFlyItem { get; set; }

	[HideInInspector]
	public FlyItemModel SourceFlyItemData { get; set; }

	[HideInInspector]
	public bool IsFlip { get; set; }

	[HideInInspector]
	public float GroundY { get; set; }

	public bool BornForward { get; set; } = true;

	public string CurAtttackSkill { get; set; } = string.Empty;

	public bool CouldCollision { get; set; } = true;

	public int Order { get; private set; }

	private void Start()
	{
		this.Let(delegate(FlyItemLogic init)
		{
			init.Init();
			init.InitPhysic();
			init.InitHitForward();
		});
	}

	private void Update()
	{
		if (isUpdate)
		{
			Move();
			UpdateLife();
			UpdateOrder();
			UpdateSE();
		}
	}

	public void Init()
	{
		InitializeBulletAndGroundTransforms();
		InitTrailRenderer();
		ScheduleGroundCheckAndTrailRenderer();
		SetInitialParameters();
	}

	private void InitializeBulletAndGroundTransforms()
	{
		anim = FindAndAssignTransform("bullet");
		ground = FindAndAssignTransform("G");
	}

	private Transform FindAndAssignTransform(string objectName)
	{
		return base.transform.Find(objectName)?.transform;
	}

	private void ScheduleGroundCheckAndTrailRenderer()
	{
		BattleARPG.Instance.DelayDoSomething(0.034f, delegate
		{
			couldCheckGround = true;
		});
		BattleARPG.Instance.DelayDoSomething(0.034f, EnableTrailRenderer);
	}

	private void InitTrailRenderer()
	{
		anim?.Find("Trail")?.GetComponent<TrailRenderer>()?.gameObject.SetActive(value: false);
	}

	private void EnableTrailRenderer()
	{
		if (!(anim == null))
		{
			anim.Find("Trail")?.GetComponent<TrailRenderer>()?.gameObject.Let(delegate(GameObject go)
			{
				go.SetActive(value: true);
			});
		}
	}

	private void SetInitialParameters()
	{
		velocity = new Vector2(IsFlip ? (0f - data.InitSpeed_X) : data.InitSpeed_X, data.InitSpeed_Y);
		acceleration = new Vector2(IsFlip ? (0f - data.InitAccSpeed_X) : data.InitAccSpeed_X, data.InitAccSpeed_Y);
		base.transform.position += new Vector3(IsFlip ? (0f - data.InitOffsetX) : data.InitOffsetX, data.InitOffestY, 0f);
		anim.Map((Transform a) => a.localScale = data.InitScale * Vector3.one);
		if (data.InitMoveCurveType != 0)
		{
			IsFlip.IfTrue(delegate
			{
				anim.localScale = new Vector3(0f - anim.localScale.x, anim.localScale.y, anim.localScale.z);
			}, delegate
			{
			});
		}
		initLifeTime = data.LifeTime;
		if (Hero != null && Hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1060102"))
		{
			data.LifeTime += 0.2f;
		}
		couldMove = true;
		CouldCollision = false;
		curColliderCheckCount = 0;
	}

	public void Hurt(int hp)
	{
		if (!isDeath)
		{
			data.Hp -= hp;
			if (data.Hp <= 0)
			{
				Die();
			}
		}
	}

	private void UpdateLife()
	{
		if (data.LifeTime <= 0f)
		{
			Vanish();
			data.LifeTime = 0f;
		}
		else
		{
			data.LifeTime -= Time.deltaTime;
		}
	}

	private void Die()
	{
		if (!isDeath)
		{
			PlayerDeadSound();
			PlayDeadEffect(IsFlip);
			isDeath = true;
			data.Hp = 0;
			Vanish();
		}
	}

	private void Vanish()
	{
		if (!isDeath)
		{
			Call(CallType.Vanish);
		}
		if (data.DeadCondition == 1 && data.VanishEffect != 0)
		{
			CreateDeadEffect(data.VanishEffect, data.VanishEffectScale, flip: true, data.VanishEffectOffsetX, data.VanishEffectOffsetY);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void Move()
	{
		if (data.CouldMove == 0)
		{
			return;
		}
		GetComponent<FlyItemAnimType>().If((FlyItemAnimType animTypeComponent) => animTypeComponent != null, delegate(FlyItemAnimType animTypeComponent)
		{
			FlyItemAnimEnum type = animTypeComponent.Type;
			if ((uint)type <= 2u)
			{
				UpdateVelocity();
				UpdatePosition();
				UpdateRotation();
			}
			CheckGroundCollision();
		});
	}

	private void UpdateVelocity()
	{
		float y = ((data.InitTime_Y == 0f) ? acceleration.y : ((data.LifeTime < initLifeTime - data.InitTime_Y) ? acceleration.y : 0f));
		velocity += new Vector2(acceleration.x, y) * Time.deltaTime;
	}

	private void UpdatePosition()
	{
		base.transform.position += new Vector3(velocity.x, velocity.y, 0f) * Time.deltaTime;
	}

	private void UpdateRotation()
	{
		(data.InitMoveCurveType == 0).IfTrue(delegate
		{
			anim?.Set(delegate(Transform a)
			{
				a.rotation = Quaternion.Euler(new Vector3(0f, 0f, Mathf.Atan2(velocity.y, velocity.x) * 57.29578f));
			});
		}, delegate
		{
		});
	}

	private void CheckGroundCollision()
	{
		if (IsGround() && couldCheckGround)
		{
			Call(CallType.FallDown);
			if (data.DeadCondition != 1 && data.DeadCondition != 2)
			{
				UpdateOrder();
				FlyItemController.Singleton.CreateDeadEffect(data.HitGroundEffect, base.transform, data.HitGroundEffectScale, IsFlip, Order, data.HitGroundEffectOffsetX, data.HitGroundEffectOffsetY);
				Die();
			}
		}
	}

	private void PlayerDeadSound()
	{
		if (data.SoundDead != 0)
		{
			SoundManager.Instance.PlaySound(data.SoundDead.ToString(), data.SoundDeadVolume);
		}
	}

	private void PlayDeadEffect(bool flip)
	{
		switch ((DieType)data.DeadCondition)
		{
		case DieType.Hit:
			CreateDeadEffect(data.HitEnemyEffect, data.HitEnemyEffectScale, flip, data.HitEnemyEffectOffsetX, data.HitEnemyEffectOffsetY);
			break;
		case DieType.Vanish:
		case DieType.FallDown:
		case DieType.HitAndFallDown:
			break;
		}
	}

	private void CreateDeadEffect(int effectPrefab, float scale, bool flip, float offsetX, float offsetY)
	{
		UpdateOrder();
		FlyItemController.Singleton.CreateDeadEffect(effectPrefab, base.transform, scale, flip, Order, offsetX, offsetY);
	}

	private bool IsGround()
	{
		return base.transform.position.y <= ground?.GetComponent<FlyItemGroundLogic>().Y;
	}

	private void UpdateOrder()
	{
		SetOrder(GetComponent<FlyItemAnimType>().Type);
	}

	private void UpdateSE()
	{
		SE();
	}

	public void Call(CallType type)
	{
		Call((int)type);
	}

	public void Call(int type)
	{
		if (type == data.CallCondition)
		{
			FlyItemController.Singleton.Call(data.CallID, this);
		}
	}

	public void SetBuff(ESkeletonAnimation enemy, bool IsEnemy)
	{
		IsEnemy.IfTrue(delegate
		{
			FlyItemController.Singleton.SetBuff(data.BuffID, this, enemy);
		}, delegate
		{
			FlyItemController.Singleton.SetBuff(data.MyBuffID, this, enemy);
		});
	}

	private int CalcDamage(string formula)
	{
		data.Damage = 0;
		return data.Damage;
	}

	private void CalcDamage(string formula, string formula2, ESkeletonAnimation enemy)
	{
		(int, int) flyingPropHitValue = BattleARPG.Instance.GetFlyingPropHitValue(formula, formula2, Hero, enemy);
		data.Damage = flyingPropHitValue.Item1;
		data.DamageWai = flyingPropHitValue.Item2;
		FlyItemProp flyItemProp = GamePlaySingleton<FlyItemPropManager>.Instance.GetFlyItemProp(Hero, data.ID);
		data.Damage += flyItemProp.ExWaiGongDamage;
		data.DamageWai += flyItemProp.ExNeiGongDamage;
	}

	public void OnDestroy()
	{
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
		Gizmos.DrawCube(base.transform.position + new Vector3(ColliderOffset.x, ColliderOffset.y, 0f), ColliderSize);
		if (hitColliders == null)
		{
			return;
		}
		foreach (ESkeletonAnimation hitCollider in hitColliders)
		{
			if (hitCollider != null)
			{
				Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
				Gizmos.DrawWireCube(base.transform.position, ColliderSize * 1.2f);
			}
		}
	}

	public void InitHitForward()
	{
		if (data.UseHeroFoward == 3)
		{
			BornForward = Hero.skeleton.ScaleX > 0f;
		}
		else if (data.UseHeroFoward == 4)
		{
			if (Mathf.Abs(data.InitSpeed_X) - Mathf.Abs(data.InitAccSpeed_X) > 0f)
			{
				BornForward = data.InitSpeed_X > 0f;
			}
			else
			{
				BornForward = data.InitAccSpeed_X > 0f;
			}
		}
	}

	public void ChoosePara(ESkeletonAnimation hero, ESkeletonAnimation enemy, float dealtTime)
	{
		if (enemy.CurrentState.StateName.Contains("倒地") || enemy.CurrentState.StateName.Contains("弹地") || enemy.CurrentState.StateName.Contains("起身") || enemy.IsPlayerSide == hero.IsPlayerSide || enemy.IsDead())
		{
			return;
		}
		enemy.AttachMoveSpeed(new Vector2(0f, 0f));
		HitBackSpeed = data.HitEnemyTargetBeHitBackSpeed_G;
		HitBackTime = data.HitEnemyTargetBeHitBackTime_G;
		if (enemy == null)
		{
			return;
		}
		CalcDamage(data.Formula, data.Formula2, enemy);
		int num = 0;
		float num2 = 0.5f;
		if (enemy.isFuKongNew(enemy))
		{
			HitSpeedFinal.x = data.HitEnemyTargetSpeedX_A;
			HitSpeedFinal.y = data.HitEnemyTargetSpeedY_A;
			delayFrameFinal.x = data.HitEnemyDelayFrameSource_A;
			delayFrameFinal.y = data.HitEnemyDelayFrameTarget_A;
			heroStateFinal = (HeroStatus)data.HitEnemyTargetState_A;
			Gravity = data.HitEnemyTargetGravity_A;
			CouldFlash = data.HitEnemyCouldFlash_A == 1;
			FlashColor.x = data.HitEnemyFlashColorR_A;
			FlashColor.y = data.HitEnemyFlashColorG_A;
			FlashColor.z = data.HitEnemyFlashColorB_A;
			FlashColor.w = data.HitEnemyFlashColorA_A;
			FlashTime = data.HitEnemyFlashSpeed_A;
			FalldownTimeSpeed = data.HitEnemyLieTime_A;
			texiaoName = data.HitEnemyTargetBeHitEffectName_A;
			texiaoNameOffset.x = data.HitEnemyTargetBeHitEffectOffestX_A;
			texiaoNameOffset.y = data.HitEnemyTargetBeHitEffectOffestY_A;
			texiaoNameScale = data.HitEnemyTargetBeHitEffectScale_A;
			texiaoNameRotation = data.HitEnemyTargetBeHitRotate_A;
			texiao2Name = data.HitEnemyTargetBeHit2EffectName_A;
			texiao2NameOffset.x = data.HitEnemyTargetBeHitEffect2OffestX_A;
			texiao2NameOffset.y = data.HitEnemyTargetBeHitEffect2OffestY_A;
			texiao2NameScale = data.HitEnemyTargetBeHitEffect2Scale_A;
			texiao2NameRotation = data.HitEnemyTargetBeHit2Rotate_A;
			CouldAmb = data.HitEnemyTargetCouldBlur_A == 1;
			AmbDuration = data.HitEnemyTargetBlurTime_A;
			AmbSpeed = data.HitEnemyTargetBlurSpeed_A;
			InitAmb = data.HitEnemyTargetBlurInitPower_A;
			FlashSpeed = data.HitEnemyFlashSpeed_A;
			CouldPlayerShake = data.HitEnemyTargetCouldShake_A == 1;
			PlayerShakeTime = data.HitEnemyTargetShakeTime_A;
			CouldShake = data.HitEnemyTargetCouldCameraShake_A == 1;
			ShakeDuration = data.HitEnemyTargetCameraShakeTime_A;
			ShakeFadeoutTime = data.HitEnemyFlashFadeOutTime_A;
			ShakePower = data.HitEnemyTargetCameraShakePower_A;
			ShakeFre = data.HitEnemyTargetCameraShakeFre_A;
			shakeType = (ShakeType)data.HitEnemyTargetCameraShakeTypeID_A;
			HitDizz = data.HitEnemyTargetBeHitCouldDizz_A == 1;
			FaceTowardOffest = data.HitEnemyTargetCalcTowardOffset_A;
			num = data.SoundHit;
			num2 = data.SoundHitVolume;
		}
		else if (enemy.IsGedang() && data.CouldBlocked == 1 && !BattleController.Singleton.CalcRate(hero.BreakBlockExtraRate))
		{
			HitSpeedFinal.x = data.HitEnemyTargetSpeedX_B;
			HitSpeedFinal.y = data.HitEnemyTargetSpeedY_B;
			delayFrameFinal.x = data.HitEnemyDelayFrameSource_B;
			delayFrameFinal.y = data.HitEnemyDelayFrameTarget_B;
			heroStateFinal = (HeroStatus)data.HitEnemyTargetState_B;
			Gravity = data.HitEnemyTargetGravity_B;
			CouldFlash = data.HitEnemyCouldFlash_B == 1;
			FlashColor.x = data.HitEnemyFlashColorR_B;
			FlashColor.y = data.HitEnemyFlashColorG_B;
			FlashColor.z = data.HitEnemyFlashColorB_B;
			FlashColor.w = data.HitEnemyFlashColorA_B;
			FlashTime = data.HitEnemyFlashSpeed_B;
			FalldownTimeSpeed = data.HitEnemyLieTime_B;
			texiaoName = data.HitEnemyTargetBeHitEffectName_B;
			texiaoNameOffset.x = data.HitEnemyTargetBeHitEffectOffestX_B;
			texiaoNameOffset.y = data.HitEnemyTargetBeHitEffectOffestY_B;
			texiaoNameScale = data.HitEnemyTargetBeHitEffectScale_B;
			texiaoNameRotation = data.HitEnemyTargetBeHitRotate_B;
			texiao2Name = data.HitEnemyTargetBeHit2EffectName_B;
			texiao2NameOffset.x = data.HitEnemyTargetBeHitEffect2OffestX_B;
			texiao2NameOffset.y = data.HitEnemyTargetBeHitEffect2OffestY_B;
			texiao2NameScale = data.HitEnemyTargetBeHitEffect2Scale_B;
			texiao2NameRotation = data.HitEnemyTargetBeHit2Rotate_B;
			CouldAmb = data.HitEnemyTargetCouldBlur_B == 1;
			AmbDuration = data.HitEnemyTargetBlurTime_B;
			AmbSpeed = data.HitEnemyTargetBlurSpeed_B;
			InitAmb = data.HitEnemyTargetBlurInitPower_B;
			FlashSpeed = data.HitEnemyFlashSpeed_B;
			CouldPlayerShake = data.HitEnemyTargetCouldShake_B == 1;
			PlayerShakeTime = data.HitEnemyTargetShakeTime_B;
			CouldShake = data.HitEnemyTargetCouldCameraShake_B == 1;
			ShakeDuration = data.HitEnemyTargetCameraShakeTime_B;
			ShakeFadeoutTime = data.HitEnemyFlashFadeOutTime_B;
			ShakePower = data.HitEnemyTargetCameraShakePower_B;
			ShakeFre = data.HitEnemyTargetCameraShakeFre_B;
			shakeType = (ShakeType)data.HitEnemyTargetCameraShakeTypeID_B;
			HitDizz = data.HitEnemyTargetBeHitCouldDizz_B == 1;
			FaceTowardOffest = data.HitEnemyTargetCalcTowardOffset_B;
			num = data.SoundBlock;
			num2 = data.SoundBlockVolume;
		}
		else
		{
			HitSpeedFinal.x = data.HitEnemyTargetSpeedX_G;
			HitSpeedFinal.y = data.HitEnemyTargetSpeedY_G;
			delayFrameFinal.x = data.HitEnemyDelayFrameSource_G;
			delayFrameFinal.y = data.HitEnemyDelayFrameTarget_G;
			heroStateFinal = (HeroStatus)data.HitEnemyTargetState_G;
			Gravity = data.HitEnemyTargetGravity_G;
			CouldFlash = data.HitEnemyCouldFlash_G == 1;
			FlashColor.x = data.HitEnemyFlashColorR_G;
			FlashColor.y = data.HitEnemyFlashColorG_G;
			FlashColor.z = data.HitEnemyFlashColorB_G;
			FlashColor.w = data.HitEnemyFlashColorA_G;
			FlashTime = data.HitEnemyFlashSpeed_G;
			FalldownTimeSpeed = data.HitEnemyLieTime_G;
			texiaoName = data.HitEnemyTargetBeHitEffectName_G;
			texiaoNameOffset.x = data.HitEnemyTargetBeHitEffectOffestX_G;
			texiaoNameOffset.y = data.HitEnemyTargetBeHitEffectOffestY_G;
			texiaoNameScale = data.HitEnemyTargetBeHitEffectScale_G;
			texiaoNameRotation = data.HitEnemyTargetBeHitRotate_G;
			texiao2Name = data.HitEnemyTargetBeHit2EffectName_G;
			texiao2NameOffset.x = data.HitEnemyTargetBeHitEffect2OffestX_G;
			texiao2NameOffset.y = data.HitEnemyTargetBeHitEffect2OffestY_G;
			texiao2NameScale = data.HitEnemyTargetBeHitEffect2Scale_G;
			texiao2NameRotation = data.HitEnemyTargetBeHit2Rotate_G;
			CouldAmb = data.HitEnemyTargetCouldBlur_G == 1;
			AmbDuration = data.HitEnemyTargetBlurTime_G;
			AmbSpeed = data.HitEnemyTargetBlurSpeed_G;
			InitAmb = data.HitEnemyTargetBlurInitPower_G;
			FlashSpeed = data.HitEnemyFlashSpeed_G;
			CouldPlayerShake = data.HitEnemyTargetCouldShake_G == 1;
			PlayerShakeTime = data.HitEnemyTargetShakeTime_G;
			CouldShake = data.HitEnemyTargetCouldCameraShake_G == 1;
			ShakeDuration = data.HitEnemyTargetCameraShakeTime_G;
			ShakeFadeoutTime = data.HitEnemyFlashFadeOutTime_G;
			ShakePower = data.HitEnemyTargetCameraShakePower_G;
			ShakeFre = data.HitEnemyTargetCameraShakeFre_G;
			shakeType = (ShakeType)data.HitEnemyTargetCameraShakeTypeID_G;
			HitDizz = data.HitEnemyTargetBeHitCouldDizz_G == 1;
			FaceTowardOffest = data.HitEnemyTargetCalcTowardOffset_G;
			num = data.SoundHit;
			num2 = data.SoundHitVolume;
		}
		if (enemy.CouldDefendAllFlyItem)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		BattleARPG.Instance.Hit_Type = data.HitEnemyTargetBeHitAnimationID_G;
		enemy.FalldownTime = FalldownTimeSpeed;
		enemy.Sign_Dizz = HitDizz;
		enemy.HitBackSpeed = HitBackSpeed;
		enemy.HitBackTime = HitBackTime;
		enemy.HitBackDir = enemy.isOnRightSide(hero);
		enemy.FaceTowardOffset = FaceTowardOffest;
		if (!enemy.IsDaodi() && !enemy.IsTandi() && enemy.CouldBeHit)
		{
			enemy.m_G = Gravity;
			OnAttack(hero, enemy, delayFrameFinal, HitSpeedFinal, heroStateFinal);
			SoundManager.Instance.PlaySound(num.ToString(), num2);
			Hurt(data.HitHurtHp);
			if (PlayerPrefs.GetInt("BattleCameraEffect") == 1)
			{
				Flash();
				Blur(enemy);
				Shake();
			}
			PlayerHitShake(enemy);
			Call(CallType.Hit);
			CalcDamage(data.Formula, data.Formula2, enemy);
			if (data.SpecialState != 0)
			{
				enemy.SetHeroStatus((HeroStatus)data.SpecialState);
			}
		}
	}

	private void OnAttack(ESkeletonAnimation hero, ESkeletonAnimation monster, Vector2 delayFrame, Vector2 speed, HeroStatus insertHeroStatus)
	{
		EventSystem.Fire(EventName.OnBeforeHurt, new OnBeforeHurtEventArgs(hero, monster));
		hero.monsterLatest = monster;
		monster.monsterLatest = hero;
		if (monster.IsBati())
		{
			speed = Vector2.zero;
		}
		float num = 0f;
		if (data.ID == 18 && !monster.IsPlayer)
		{
			monster.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalJingu);
			return;
		}
		if (monster.IsBati())
		{
			speed = Vector2.zero;
		}
		Vector2 hitSpeedFinal;
		if (monster.IsPlayer)
		{
			if (monster.IsWudi())
			{
				BattleARPG.Instance.ShowTextWuDi(monster);
				return;
			}
			Vector2 vector = speed;
			_ = monster.IsInGround;
			if (((insertHeroStatus == HeroStatus.浮空后退 || insertHeroStatus == HeroStatus.普通后退) && (monster.isOnRightSide_F(base.transform) ? (vector.x > 0f) : (vector.x < 0f))) || ((insertHeroStatus == HeroStatus.浮空吸引 || insertHeroStatus == HeroStatus.普通吸引) && (monster.isOnRightSide_F(base.transform) ? (vector.x < 0f) : (vector.x > 0f))))
			{
				vector.x = 0f - vector.x;
			}
			if (monster.GuanbieValue > 0)
			{
				monster.GuanbieValue--;
				BattleARPG.Instance.ShowTextShanbi(monster);
				EventSystem.Fire(EventName.OnMissAttack, new OnMissAttackEventArgs(hero, monster));
				return;
			}
			if (GamePlaySingleton<BuffManager>.Instance.HasBuff(monster, 30112010))
			{
				BattleARPG.Instance.ShowTextShanbi(monster);
				return;
			}
			if (monster.CurrentState.StateName.Contains("格挡"))
			{
				if (data.CouldBlocked == 0 || BattleController.Singleton.CalcRate(hero.BreakBlockExtraRate))
				{
					monster.SetHeroStatus(HeroStatus.空闲);
					PlayEffect(hero, monster);
				}
				else if (hero.skeleton.ScaleX * monster.skeleton.ScaleX < 0f)
				{
					PlayBlockEffect(hero, monster);
					if (PlayerPrefs.GetInt("BattleCameraEffect") == 1)
					{
						Shake();
						Flash();
						Blur(monster);
					}
					PlayerHitShake(monster);
					monster.IsOnTanFan = false;
					monster.SetHeroStatus(HeroStatus.格挡中);
					monster.SetHeroStatus(HeroStatus.格挡);
					monster.SetBullet(9);
					hitSpeedFinal = HitSpeedFinal;
					DeBugHelper.T("命中000格挡:" + hitSpeedFinal.ToString());
					monster.AttachNormalSpeed(new Vector2((monster.skeleton.ScaleX > 0f) ? (-2) : 2, HitSpeedFinal.y));
					monster.LoseTiliOnHurtOnGedang();
					SoundManager.Instance.PlaySound("13034");
					monster.ChangeStateNoCtr(monster.gedangHurtAnimation, isLoop: false, monster.FrameTime);
					if (data.AttackType != 1)
					{
						UnityEngine.Object.Destroy(base.gameObject);
					}
					EventSystem.Fire(EventName.OnBlockAttack, new OnBlockAttackEventArgs(hero, monster, isRebound: false));
					return;
				}
			}
			else
			{
				if (!monster.CurrentState.StateName.Contains("受创") && !monster.CurrentState.StateName.Contains("击飞") && FlyItemTools.Singleton.CalcSuccess(monster.battleDataBehaviour.battleData.格挡欲望) && hero.skeleton.ScaleX * monster.skeleton.ScaleX < 0f)
				{
					if (data.CouldBlocked == 1 && !BattleController.Singleton.CalcRate(hero.BreakBlockExtraRate))
					{
						monster.ChangeStateNoCtr(monster.gedangHurtAnimation, isLoop: false, monster.FrameTime);
					}
					monster.SetHeroStatus(HeroStatus.格挡中);
					monster.SetHeroStatus(HeroStatus.格挡);
					monster.SetBullet(9);
				}
				if ((data.CouldBlocked == 1 && !BattleController.Singleton.CalcRate(hero.BreakBlockExtraRate) && monster.IsBattleAIStatus(BattleAIStatus.格挡)) || monster.IsOnTanFan || (monster.m_CurrentState != null && monster.m_CurrentState.StateName.Contains("格挡") && !monster.m_CurrentState.StateName.Contains("受创") && !monster.m_CurrentState.StateName.Contains("击飞") && !monster.m_CurrentState.StateName.Contains("空中") && hero.skeleton.ScaleX * monster.skeleton.ScaleX < 0f))
				{
					PlayBlockEffect(hero, monster);
					if (PlayerPrefs.GetInt("BattleCameraEffect") == 1)
					{
						Shake();
						Flash();
						Blur(monster);
					}
					PlayerHitShake(monster);
					monster.IsOnTanFan = false;
					monster.SetHeroStatus(HeroStatus.格挡中);
					monster.SetHeroStatus(HeroStatus.格挡);
					monster.SetBullet(9);
					hitSpeedFinal = HitSpeedFinal;
					DeBugHelper.T("命中111格挡:" + hitSpeedFinal.ToString());
					monster.AttachNormalSpeed(new Vector2((monster.skeleton.ScaleX > 0f) ? (-2) : 2, HitSpeedFinal.y));
					monster.LoseTiliOnHurtOnGedang();
					SoundManager.Instance.PlaySound("13034");
					monster.ChangeStateNoCtr(monster.gedangHurtAnimation, isLoop: false, monster.FrameTime);
					if (data.AttackType != 1)
					{
						UnityEngine.Object.Destroy(base.gameObject);
					}
					return;
				}
				if (monster.JJZValue <= 0 && monster.HudunValue <= 0)
				{
					PlayEffect(hero, monster);
				}
			}
			BattleSkillData battleSkillData = null;
			if (MyDataHelper.Instance != null)
			{
				BattleARPG.Instance.currentStateName = CurAtttackSkill;
				battleSkillData = Singleton<GDataManager>.Instance.GetBattleSkillDataByStateName(BattleARPG.Instance.currentStateName);
			}
			int attackValue = data.Damage;
			int damageWai = data.DamageWai;
			int value = 0;
			float value2 = 0f;
			bool isBaoJi = false;
			bool flag = false;
			int num2 = monster.battleDataBehaviour.battleData.外功防御;
			int num3 = monster.battleDataBehaviour.battleData.内功防御;
			float num4 = monster.battleDataBehaviour.battleData.免伤;
			float 破甲 = hero.battleDataBehaviour.battleData.破甲;
			if (hero.IsBati() && monster.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2010406"))
			{
				num4 += 0.2f;
			}
			if (hero.battleDataBehaviour.battleData.NgPassivitySkill.Contains("3010508"))
			{
				num4 += 0.1f;
			}
			List<DefenseRateBuff> buffs = monster.GetBuffs<DefenseRateBuff>();
			if (buffs != null)
			{
				value2 = 0f;
				for (int i = 0; i < buffs.Count; i++)
				{
					value2 += buffs[i].rate;
				}
				num2 = (int)((float)num2 * (1f + value2));
				num3 = (int)((float)num3 * (1f + value2));
			}
			List<DefenseBuff> buffs2 = monster.GetBuffs<DefenseBuff>();
			if (buffs2 != null)
			{
				value = 0;
				for (int j = 0; j < buffs2.Count; j++)
				{
					value += buffs2[j].value;
				}
				num2 += value;
				num3 += value;
			}
			if (hero.GetConfigEffectAll<float>(BattleConfigEffect.至盲, out value2))
			{
				ZhiMangBuff zhiMangBuff = BattleBuffFactory.CreateBattleBuff<ZhiMangBuff>();
				zhiMangBuff.aliveTime = value2;
				hero.AddBuff(zhiMangBuff);
			}
			if (hero.GetConfigEffectAll<int>(BattleConfigEffect.伤害设置, out value))
			{
				attackValue = value;
			}
			else
			{
				List<AttackRateBuff> buffs3 = hero.GetBuffs<AttackRateBuff>();
				if (buffs3 != null)
				{
					value2 = 0f;
					for (int k = 0; k < buffs3.Count; k++)
					{
						value2 += buffs3[k].rate;
					}
					attackValue = (int)((float)attackValue * (1f + value2));
				}
				List<AttackBuff> buffs4 = hero.GetBuffs<AttackBuff>();
				if (buffs4 != null)
				{
					value = 0;
					for (int l = 0; l < buffs4.Count; l++)
					{
						value += buffs4[l].value;
					}
					attackValue += value;
				}
				if (hero.battleDataBehaviour.battleData.QgPassivitySkill.Contains("3010508") && BattleController.Singleton.EnemyList.Count - BattleController.Singleton.PartnerList.Count > 0)
				{
					attackValue += (int)((float)attackValue * 0.01f);
					attackValue += (int)((float)damageWai * 0.01f);
				}
				int num5 = (int)((float)((long)(attackValue * attackValue) / (long)(attackValue + num2)) * (1f - 破甲));
				int num6 = 0;
				if (damageWai + num3 > 0)
				{
					num6 = (int)((long)damageWai * (long)damageWai) / (damageWai + num3);
				}
				attackValue = (int)((float)(num5 + num6) * (1f - num4));
				num = attackValue;
				if (hero.GetConfigEffectAll<float>(BattleConfigEffect.伤害提升, out value2))
				{
					attackValue = (int)((float)attackValue * (1f + value2));
				}
				num4 = hero.GetValueBaoJi();
				if (battleSkillData != null)
				{
					List<BaoJiSkillAttackNumBuff> buffs5 = hero.GetBuffs<BaoJiSkillAttackNumBuff>();
					if (buffs5 != null)
					{
						foreach (BaoJiSkillAttackNumBuff item in buffs5)
						{
							if (battleSkillData.name.Equals(item.skillId))
							{
								num4 += item.rate * 0.01f;
							}
						}
					}
				}
				isBaoJi = false;
				if (num4 > 0f)
				{
					破甲 = monster.GetValueMianBao();
					num4 -= 破甲;
					if (num4 > 0f)
					{
						破甲 = UnityEngine.Random.Range(0f, 1f);
						if (破甲 <= num4)
						{
							isBaoJi = true;
							float num7 = (hero.battleDataBehaviour.battleData.暴伤 - monster.battleDataBehaviour.battleData.减暴) * 0.01f;
							num7 = ((num7 <= 1f) ? 1f : num7);
							attackValue = (int)((float)attackValue * num7);
						}
					}
				}
				if (monster.HasDebuff())
				{
					List<DebuffHurtBuff> buffs6 = hero.GetBuffs<DebuffHurtBuff>();
					if (buffs6 != null)
					{
						foreach (DebuffHurtBuff item2 in buffs6)
						{
							attackValue += item2.hurt;
						}
					}
				}
			}
			bool flag2 = false;
			if (battleSkillData != null)
			{
				List<AddKillActionOnHPLessBuff> buffs7 = hero.GetBuffs<AddKillActionOnHPLessBuff>();
				if (buffs7 != null)
				{
					foreach (AddKillActionOnHPLessBuff item3 in buffs7)
					{
						if (item3.nextSkillId != null && item3.nextSkillId.Equals(battleSkillData.name))
						{
							flag2 = true;
							break;
						}
					}
				}
			}
			if (flag2)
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
			if (monster.JJZValue > 0)
			{
				SkillEffectController.Singleton.CreateEffect(180, monster);
				monster.JJZValue--;
				return;
			}
			if (monster.HudunValue > 0)
			{
				monster.HudunValue -= value;
				SkillEffectController.Singleton.CreateEffect(177, monster);
				if (monster.HudunValue <= 0)
				{
					GamePlaySingleton<BuffManager>.Instance.RemoveBuff(monster, 20107010);
				}
				return;
			}
			flag = monster.battleDataBehaviour.OnHurt(attackValue, isBaoJi);
			if (hero.battleDataBehaviour.battleData.吸血 > 0)
			{
				value = (int)(0.01f * (float)hero.battleDataBehaviour.battleData.吸血 * (float)attackValue);
				DeBugHelper.T("飞行道具吸血：" + value);
				if (value > 0)
				{
					hero.battleDataBehaviour.OnAddHP(value);
					hero.battleDataBehaviour.ShowTextAddHP(value);
				}
			}
			if (monster.battleDataBehaviour.battleData.反伤 > 0 && !hero.IsWudi())
			{
				value = (int)(0.01f * (float)monster.battleDataBehaviour.battleData.反伤 * (float)attackValue);
				if (value > 0)
				{
					hero.battleDataBehaviour.OnHurt(value, isBaoJi: false);
				}
			}
			BattleARPG.Instance.UpdateUI(monster);
			if (flag)
			{
				if (monster.MianSiCount > 0)
				{
					monster.MianSiCount--;
					monster.ChangeStateNoCtr("SheShenJi", isLoop: false, monster.FrameTime, monster.FrameTime);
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
						});
					});
				}
			}
			else
			{
				List<KeepSafeBuff> buffs8 = monster.GetBuffs<KeepSafeBuff>();
				if (buffs8 != null)
				{
					for (int num8 = 0; num8 < buffs8.Count; num8++)
					{
						buffs8[num8].OnHurt(attackValue);
					}
				}
			}
			if (battleSkillData != null)
			{
				monster.OnChangeMP(battleSkillData.BeaddPoint);
				if (hero.currentAttackStateName == null || !hero.currentAttackStateName.Equals(hero.getAddPointStateName))
				{
					hero.getAddPointStateName = hero.currentAttackStateName;
					value = battleSkillData.addPoint;
					if (hero.GetConfigEffectAll<float>(BattleConfigEffect.真气获得提升, out value2))
					{
						value = (int)((float)value * (1f + value2));
					}
					hero.OnChangeMP(value);
				}
			}
			if (hero.IsDead())
			{
				BattleARPG.Instance.OnDead(hero, monster);
			}
			_ = monster.IsPlayer;
			if (!monster.IsBati())
			{
				monster.CurCombo_Behit++;
			}
			if (!monster.CouldBeChangeAnimation)
			{
				return;
			}
			monster.m_DelayFrame = 0;
			monster.m_DelayFrame += Mathf.RoundToInt(delayFrame.y / 30f);
			monster.SetHeroStatus(insertHeroStatus);
			RoleLogic roleLogic = monster?.GetComponent<RoleLogic>();
			roleLogic.SetFlyItem(this);
			float num9 = vector.x;
			if (insertHeroStatus != HeroStatus.浮空后退)
			{
				switch (data.UseHeroFoward)
				{
				case 1:
					num9 = ((velocity.x > 0f) ? vector.x : (0f - vector.x));
					if (hero.transform.position.x < monster.transform.position.x && num9 < 0f)
					{
						num9 = 0f - num9;
					}
					if (hero.transform.position.x > monster.transform.position.x && num9 > 0f)
					{
						num9 = 0f - num9;
					}
					break;
				case 2:
					num9 = ((velocity.x > 0f) ? num9 : (0f - num9));
					break;
				case 3:
					if (BornForward)
					{
						if (num9 < 0f)
						{
							num9 = 0f - num9;
						}
					}
					else if (num9 > 0f)
					{
						num9 = 0f - num9;
					}
					break;
				case 4:
					if (BornForward)
					{
						if (num9 < 0f)
						{
							num9 = 0f - num9;
						}
					}
					else if (num9 > 0f)
					{
						num9 = 0f - num9;
					}
					break;
				}
			}
			roleLogic.SetMovementParameters(num9, vector.y, 0.03333334f, Gravity);
			if (monster.IsNoInGround())
			{
				monster.ChangeStateNoCtr(hero.isTowardPlayer(monster) ? monster.newfukongHurtAnimation : monster.newfukongHurtAnimation, isLoop: false, monster.FrameTime);
			}
			else
			{
				TurnToHit1(monster, hero);
				bool flag3 = false;
				if (insertHeroStatus == HeroStatus.上击倒)
				{
					monster.ChangeStateNoCtr(monster.isTowardPlayer(hero) ? monster.hurtAnimationDown : monster.hurtAnimationDownBack, isLoop: false, monster.FrameTime);
					monster.AttachNormalSpeed(new Vector2(0f, vector.y));
				}
				if (insertHeroStatus == HeroStatus.下击倒)
				{
					monster.ChangeStateNoCtr(monster.isTowardPlayer(hero) ? monster.hurtAnimationDown2 : monster.hurtAnimationDownBack2, isLoop: false, monster.FrameTime);
					monster.AttachNormalSpeed(new Vector2(0f, vector.y));
				}
				if (monster.IsHeroStatus(HeroStatus.浮空) || monster.IsHeroStatus(HeroStatus.浮空继续))
				{
					monster.AttachNormalSpeed(new Vector2(num9, vector.y));
				}
				else if (monster.IsNoInGround() && !flag3)
				{
					monster.AttachNormalSpeed(new Vector2(num9, vector.y));
				}
				else
				{
					bool isJifei = vector.x != 0f && (insertHeroStatus == HeroStatus.浮空 || insertHeroStatus == HeroStatus.浮空继续 || insertHeroStatus == HeroStatus.浮空后退);
					monster.AttachNormalSpeed(new Vector2(num9, vector.y), isJifei);
				}
			}
			monster.SetBullet((int)delayFrame.y);
			_ = monster.IsPlayer;
			monster?.IfTrue((ESkeletonAnimation _) => _.IsPlayer, delegate
			{
				OnHurtedEventArgs arg2 = new OnHurtedEventArgs(hero, monster, attackValue, isBaoJi, isBreakBlock: false);
				EventSystem.Fire(EventName.OnHurted, arg2);
			}, delegate(ESkeletonAnimation _)
			{
				_.IfTrue((ESkeletonAnimation eSkeletonAnimation) => !monster.UseNewAI, delegate
				{
					OnHurtedEventArgs arg2 = new OnHurtedEventArgs(hero, monster, attackValue, isBaoJi, isBreakBlock: false);
					EventSystem.Fire(EventName.OnHurted, arg2);
				}, delegate
				{
					EventAIController.Singleton.SendEvent(2, monster);
				});
			});
			return;
		}
		if (monster.CurrentState != null && monster.CurrentState.StateName.Contains("MorRecovery_Res"))
		{
			DeBugHelper.T("力竭回复无敌！");
			return;
		}
		if (monster.CurrentState != null && monster.CurrentState.StateName.Contains("MorRecovery_Hurt"))
		{
			DeBugHelper.T("力竭回复无敌！");
			return;
		}
		int num10 = data.Damage;
		num = num10;
		int num11 = data.DamageWai;
		if (monster.IsWudi())
		{
			BattleARPG.Instance.ShowTextWuDi(monster);
			return;
		}
		Vector2 vector2 = speed;
		_ = monster.IsInGround;
		if (((insertHeroStatus == HeroStatus.浮空后退 || insertHeroStatus == HeroStatus.普通后退) && (monster.isOnRightSide_F(base.transform) ? (vector2.x > 0f) : (vector2.x < 0f))) || ((insertHeroStatus == HeroStatus.浮空吸引 || insertHeroStatus == HeroStatus.普通吸引) && (monster.isOnRightSide_F(base.transform) ? (vector2.x < 0f) : (vector2.x > 0f))))
		{
			vector2.x = 0f - vector2.x;
		}
		bool flag4 = false;
		bool flag5 = true;
		if (!monster.IsPlayer && monster.gameObject.transform.parent.transform.TryGetComponent<EnemyLogic>(out var component) && (component.DefendRate > UnityEngine.Random.Range(0f, 1f) || component.CurMor > 0f) && (data.CouldBlocked == 1 || (component.CurMor > 0f && FlyItemTools.Singleton.CalcSuccess(component.MorRate))) && (!BattleController.Singleton.CalcRate(hero.BreakBlockExtraRate) || (component.CurMor > 0f && FlyItemTools.Singleton.CalcSuccess(component.MorRate))) && component.FSM.CurState.ID != 53 && component.FSM.CurState.ID != 77 && ((int)monster.battleDataBehaviour.energy > 10 || (component.CurMor > 0f && FlyItemTools.Singleton.CalcSuccess(component.MorRate))) && !monster.CurrentState.StateName.Contains("弹反") && !monster.CurrentState.StateName.Contains("MorRecovery_Idle"))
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
			if (component.MaxMor != 0f && component.CurMor > 0f)
			{
				component.CurMor -= num;
				if (component.CurMor < 0f)
				{
					component.CurMor = 0f;
				}
				DeBugHelper.T("扣除了：" + num + "点士气值_当前士气值为：" + component.CurMor);
				flag5 = false;
				monster.skeleton.ScaleX = (monster.isOnRightSide(hero) ? Mathf.Abs(monster.skeleton.ScaleX) : (0f - Mathf.Abs(monster.skeleton.ScaleX)));
				if (component.State != EnemyState.NormalMorDefend1)
				{
					component.FSM.ChangeState(EnemyState.NormalMorDefend1);
				}
				else
				{
					component.FSM.ChangeState(EnemyState.NormalMorDefend2);
				}
			}
			else
			{
				component.FSM.ChangeState(EnemyState.NormalDefend);
			}
			monster.battleDataBehaviour.energy.Value -= 8;
			monster.AttachNormalSpeed(new Vector2((monster.skeleton.ScaleX > 0f) ? (-2) : 2, 0f));
			flag4 = true;
			if (flag5)
			{
				PlayBlockEffect(hero, monster);
			}
		}
		bool flag6 = monster.CurrentState.StateName.Contains("格挡") || (monster.IsOnTanFan && monster.skeleton.ScaleX * hero.skeleton.ScaleX < 0f && !monster.CurrentState.StateName.Contains("受创") && !monster.CurrentState.StateName.Contains("击飞") && !monster.CurrentState.StateName.Contains("空中"));
		if (!monster.IsNoInGround())
		{
			if (data.CouldBlocked == 1 && !BattleController.Singleton.CalcRate(hero.BreakBlockExtraRate))
			{
				if (flag6)
				{
					DeBugHelper.T("飞命中格挡111");
					PlayBlockEffect(hero, monster);
					if (PlayerPrefs.GetInt("BattleCameraEffect") == 1)
					{
						Shake();
						Flash();
						Blur(monster);
					}
					PlayerHitShake(monster);
					SoundManager.Instance.PlaySound("13034");
					monster.ChangeStateNoCtr(monster.gedangHurtNewAnimation, isLoop: false, monster.FrameTime);
					monster.AttachNormalSpeed(new Vector2((monster.skeleton.ScaleX > 0f) ? (-2) : 2, 0f));
					if (!monster.IsPlayer && monster.gameObject.transform.parent.transform.TryGetComponent<EnemyLogic>(out component))
					{
						component.DefendDurationTime = 0f;
					}
					if (data.AttackType != 1)
					{
						UnityEngine.Object.Destroy(base.gameObject);
					}
					return;
				}
				if (monster.JJZValue <= 0 && monster.HudunValue <= 0 && !flag4)
				{
					PlayEffect(hero, monster);
				}
			}
			else if (!flag4)
			{
				PlayEffect(hero, monster);
			}
		}
		BattleSkillData battleSkillData2 = null;
		if (MyDataHelper.Instance != null)
		{
			BattleARPG.Instance.currentStateName = CurAtttackSkill;
			battleSkillData2 = Singleton<GDataManager>.Instance.GetBattleSkillDataByStateName(BattleARPG.Instance.currentStateName);
		}
		int value3 = 0;
		float value4 = 0f;
		bool flag7 = false;
		bool flag8 = false;
		int num12 = monster.battleDataBehaviour.battleData.外功防御;
		int num13 = monster.battleDataBehaviour.battleData.内功防御;
		float 免伤 = monster.battleDataBehaviour.battleData.免伤;
		float 破甲2 = hero.battleDataBehaviour.battleData.破甲;
		List<DefenseRateBuff> buffs9 = monster.GetBuffs<DefenseRateBuff>();
		if (buffs9 != null)
		{
			value4 = 0f;
			for (int num14 = 0; num14 < buffs9.Count; num14++)
			{
				value4 += buffs9[num14].rate;
			}
			num12 = (int)((float)num12 * (1f + value4));
			num13 = (int)((float)num13 * (1f + value4));
		}
		List<DefenseBuff> buffs10 = monster.GetBuffs<DefenseBuff>();
		if (buffs10 != null)
		{
			value3 = 0;
			for (int num15 = 0; num15 < buffs10.Count; num15++)
			{
				value3 += buffs10[num15].value;
			}
			num12 += value3;
			num13 += value3;
		}
		if (hero.GetConfigEffectAll<float>(BattleConfigEffect.至盲, out value4))
		{
			ZhiMangBuff zhiMangBuff2 = BattleBuffFactory.CreateBattleBuff<ZhiMangBuff>();
			zhiMangBuff2.aliveTime = value4;
			hero.AddBuff(zhiMangBuff2);
		}
		if (hero.GetConfigEffectAll<int>(BattleConfigEffect.伤害设置, out value3))
		{
			num10 = value3;
		}
		else
		{
			List<AttackRateBuff> buffs11 = hero.GetBuffs<AttackRateBuff>();
			if (buffs11 != null)
			{
				value4 = 0f;
				for (int num16 = 0; num16 < buffs11.Count; num16++)
				{
					value4 += buffs11[num16].rate;
				}
				num10 = (int)((float)num10 * (1f + value4));
			}
			List<AttackBuff> buffs12 = hero.GetBuffs<AttackBuff>();
			if (buffs12 != null)
			{
				value3 = 0;
				for (int num17 = 0; num17 < buffs12.Count; num17++)
				{
					value3 += buffs12[num17].value;
				}
				num10 += value3;
			}
			if (num11 == 0)
			{
				num11 = 100;
			}
			if (num10 == 0)
			{
				num10 = 100;
			}
			if (num12 == 0)
			{
				num12 = 20;
			}
			if (num13 == 0)
			{
				num13 = 20;
			}
			int num18 = (int)((float)((long)num10 * (long)num10 / (num10 + num12)) * (1f - 破甲2));
			int num19 = 0;
			if (num11 + num13 > 0)
			{
				num19 = (int)((long)num11 * (long)num11 / (num11 + num13));
			}
			num10 = (int)((float)(num18 + num19) * (1f - 免伤));
			if (hero.GetConfigEffectAll<float>(BattleConfigEffect.伤害提升, out value4))
			{
				num10 = (int)((float)num10 * (1f + value4));
			}
			免伤 = hero.GetValueBaoJi();
			if (battleSkillData2 != null)
			{
				List<BaoJiSkillAttackNumBuff> buffs13 = hero.GetBuffs<BaoJiSkillAttackNumBuff>();
				if (buffs13 != null)
				{
					foreach (BaoJiSkillAttackNumBuff item4 in buffs13)
					{
						if (battleSkillData2.name.Equals(item4.skillId))
						{
							免伤 += item4.rate * 0.01f;
						}
					}
				}
			}
			flag7 = false;
			if (免伤 > 0f)
			{
				破甲2 = monster.GetValueMianBao();
				免伤 -= 破甲2;
				if (免伤 > 0f)
				{
					破甲2 = UnityEngine.Random.Range(0f, 1f);
					if (破甲2 <= 免伤)
					{
						flag7 = true;
						float num20 = (hero.battleDataBehaviour.battleData.暴伤 - monster.battleDataBehaviour.battleData.减暴) * 0.01f;
						num20 = ((num20 <= 1f) ? 1f : num20);
						num10 = (int)((float)num10 * num20);
					}
				}
			}
			if (monster.HasDebuff())
			{
				List<DebuffHurtBuff> buffs14 = hero.GetBuffs<DebuffHurtBuff>();
				if (buffs14 != null)
				{
					foreach (DebuffHurtBuff item5 in buffs14)
					{
						num10 += item5.hurt;
					}
				}
			}
		}
		if (hero.CurrentState.StateName.Contains("A"))
		{
			num10 += hero.AttackExtraDamage;
		}
		else if (hero.CurrentState.StateName.Contains("B"))
		{
			num10 += hero.BAttackExtraDamage;
		}
		float num21 = (float)BattleARPG.Instance._hero.comboCount * 0.01f;
		int a = Mathf.RoundToInt((float)num10 * num21);
		a = Mathf.Max(a, BattleARPG.Instance._hero.comboCount);
		num10 += a;
		bool flag9 = false;
		if (battleSkillData2 != null)
		{
			List<AddKillActionOnHPLessBuff> buffs15 = hero.GetBuffs<AddKillActionOnHPLessBuff>();
			if (buffs15 != null)
			{
				foreach (AddKillActionOnHPLessBuff item6 in buffs15)
				{
					if (item6.nextSkillId != null && item6.nextSkillId.Equals(battleSkillData2.name))
					{
						flag9 = true;
						break;
					}
				}
			}
		}
		if (flag9)
		{
			num10 = monster.battleDataBehaviour.HP;
		}
		else if (monster.IsPlayer)
		{
			if (Singleton<GDataManager>.Instance.playerData.gameLv <= -1)
			{
				num10 = (int)((float)num10 * 0.25f);
			}
			else if (Singleton<GDataManager>.Instance.playerData.gameLv == 0)
			{
				num10 = (int)((float)num10 * 0.7f);
			}
		}
		if (monster.JJZValue > 0)
		{
			SkillEffectController.Singleton.CreateEffect(177, hero);
			monster.JJZValue--;
			return;
		}
		if (monster.HudunValue > 0)
		{
			monster.HudunValue -= value3;
			return;
		}
		if (!flag4)
		{
			flag8 = monster.battleDataBehaviour.OnHurt(num10, flag7);
		}
		if (hero.battleDataBehaviour.battleData.吸血 > 0 || hero.battleDataBehaviour.battleData.普攻额外吸血 > 0)
		{
			value3 = (int)(0.01f * (float)hero.battleDataBehaviour.battleData.吸血 * (float)num10);
			if (value3 > 0)
			{
				hero.battleDataBehaviour.OnAddHP(value3);
				hero.battleDataBehaviour.ShowTextAddHP(value3);
				EventSystem.Fire(EventName.OnSuckBlood, hero, monster, value3);
			}
		}
		if (monster.battleDataBehaviour.battleData.反伤 > 0 && !hero.IsWudi())
		{
			value3 = (int)(0.01f * (float)monster.battleDataBehaviour.battleData.反伤 * (float)num10);
			if (value3 > 0)
			{
				hero.battleDataBehaviour.OnHurt(value3, isBaoJi: false);
			}
		}
		BattleARPG.Instance.UpdateUI(monster);
		if (flag8)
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
					});
				});
			}
		}
		else
		{
			List<KeepSafeBuff> buffs16 = monster.GetBuffs<KeepSafeBuff>();
			if (buffs16 != null)
			{
				for (int num22 = 0; num22 < buffs16.Count; num22++)
				{
					buffs16[num22].OnHurt(num10);
				}
			}
		}
		if (battleSkillData2 != null)
		{
			monster.OnChangeMP(battleSkillData2.BeaddPoint);
			if (hero.currentAttackStateName == null || !hero.currentAttackStateName.Equals(hero.getAddPointStateName))
			{
				hero.getAddPointStateName = hero.currentAttackStateName;
				value3 = battleSkillData2.addPoint;
				if (hero.GetConfigEffectAll<float>(BattleConfigEffect.真气获得提升, out value4))
				{
					value3 = (int)((float)value3 * (1f + value4));
				}
				hero.OnChangeMP(value3);
			}
		}
		if (hero.IsDead())
		{
			BattleARPG.Instance.OnDead(hero, monster);
		}
		_ = monster.IsPlayer;
		if (!monster.IsBati())
		{
			monster.CurCombo_Behit++;
		}
		if (!monster.CouldBeChangeAnimation)
		{
			return;
		}
		monster.m_DelayFrame = 0;
		monster.m_DelayFrame += Mathf.RoundToInt(delayFrame.y / 30f);
		monster.SetHeroStatus(insertHeroStatus);
		RoleLogic roleLogic2 = monster?.GetComponent<RoleLogic>();
		roleLogic2.SetFlyItem(this);
		float num23 = vector2.x;
		hitSpeedFinal = vector2;
		DeBugHelper.T("飞击中位移：" + hitSpeedFinal.ToString());
		if (insertHeroStatus != HeroStatus.浮空后退)
		{
			switch (data.UseHeroFoward)
			{
			case 1:
				num23 = ((velocity.x > 0f) ? vector2.x : (0f - vector2.x));
				if (hero.transform.position.x < monster.transform.position.x && num23 < 0f)
				{
					num23 = 0f - num23;
				}
				if (hero.transform.position.x > monster.transform.position.x && num23 > 0f)
				{
					num23 = 0f - num23;
				}
				break;
			case 2:
				num23 = ((velocity.x > 0f) ? num23 : (0f - num23));
				break;
			case 3:
				if (BornForward)
				{
					if (num23 < 0f)
					{
						num23 = 0f - num23;
					}
				}
				else if (num23 > 0f)
				{
					num23 = 0f - num23;
				}
				break;
			case 4:
				if (BornForward)
				{
					if (num23 < 0f)
					{
						num23 = 0f - num23;
					}
				}
				else if (num23 > 0f)
				{
					num23 = 0f - num23;
				}
				break;
			}
		}
		roleLogic2.SetMovementParameters(num23, vector2.y, 0.03333334f, Gravity);
		if (monster.IsNoInGround())
		{
			monster.ChangeStateNoCtr(hero.isTowardPlayer(monster) ? monster.newfukongHurtAnimation : monster.newfukongHurtAnimation, isLoop: false, monster.FrameTime);
			PlayEffect(hero, monster);
		}
		else
		{
			if (!flag4)
			{
				TurnToHit1(monster, hero);
			}
			bool flag10 = false;
			if (insertHeroStatus == HeroStatus.上击倒)
			{
				monster.ChangeStateNoCtr(monster.isTowardPlayer(hero) ? monster.hurtAnimationDown : monster.hurtAnimationDownBack, isLoop: false, monster.FrameTime);
				monster.AttachNormalSpeed(new Vector2(0f, vector2.y));
			}
			if (insertHeroStatus == HeroStatus.下击倒)
			{
				monster.ChangeStateNoCtr(monster.isTowardPlayer(hero) ? monster.hurtAnimationDown2 : monster.hurtAnimationDownBack2, isLoop: false, monster.FrameTime);
				monster.AttachNormalSpeed(new Vector2(0f, vector2.y));
			}
			if (monster.IsHeroStatus(HeroStatus.浮空) || monster.IsHeroStatus(HeroStatus.浮空继续))
			{
				monster.AttachNormalSpeed(new Vector2(num23, vector2.y));
			}
			else if (monster.IsNoInGround() && !flag10)
			{
				monster.AttachNormalSpeed(new Vector2(num23, vector2.y));
			}
			else
			{
				bool isJifei2 = vector2.x != 0f && (insertHeroStatus == HeroStatus.浮空 || insertHeroStatus == HeroStatus.浮空继续 || insertHeroStatus == HeroStatus.浮空后退);
				monster.AttachNormalSpeed(new Vector2(num23, vector2.y), isJifei2);
			}
		}
		monster.SetBullet((int)delayFrame.y);
		_ = monster.IsPlayer;
		OnHurtedEventArgs arg = new OnHurtedEventArgs(hero, monster, num10, flag7, isBreakBlock: false);
		EventSystem.Fire(EventName.OnHurted, arg);
	}

	public void TurnToHit1(ESkeletonAnimation monster, ESkeletonAnimation hero)
	{
		if (!monster.CouldBeChangeAnimation)
		{
			return;
		}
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
					EventAIController.Singleton.SendEvent(2, monster);
				});
			});
		}
		if (hero.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1060109"))
		{
			GamePlaySingleton<BuffManager>.Instance.AddBuff(hero, 10601087);
		}
		if (GamePlaySingleton<BuffManager>.Instance.GetBuffLayer(hero, 10601087) >= 10)
		{
			if (!monster.IsPlayer)
			{
				if (monster.transform.parent.GetComponent<EnemyLogic>().FSM.CouldChange)
				{
					monster.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalXuanyun);
				}
			}
			else if (!monster.CurrentState.StateName.Contains("xuanyun"))
			{
				monster.ChangeStateNoCtr(monster.xuanyunAnimation, isLoop: false, monster.FrameTime);
			}
			GamePlaySingleton<BuffManager>.Instance.RemoveBuff(hero, 10601087, -1);
		}
		else
		{
			if (monster.IsBati())
			{
				return;
			}
			int hit_Type = BattleARPG.Instance.Hit_Type;
			if ((uint)(hit_Type - 1) > 5u)
			{
				throw new ArgumentOutOfRangeException("Hit_Type", $"未被支持的Hit_Type: {BattleARPG.Instance.Hit_Type}");
			}
			string hitAnimation = ((Func<int, string>)((int hitType) => hitType switch
			{
				1 => monster.isTowardPlayer(hero) ? monster.hurtAnimation : monster.hurtAnimationBack, 
				2 => monster.isTowardPlayer(hero) ? monster.hurtAnimation2 : monster.hurtAnimation2Back, 
				3 => monster.isTowardPlayer(hero) ? monster.hurtAnimation3 : monster.hurtAnimation3Back, 
				4 => monster.isTowardPlayer(hero) ? monster.hurtAnimation4 : monster.hurtAnimation4Back, 
				5 => monster.isTowardPlayer(hero) ? monster.fukongHurtAnimation : monster.fukongHurtAnimationBack, 
				6 => monster.isTowardPlayer(hero) ? monster.gedangHurtAnimation : monster.gedangHurtAnimation, 
				_ => throw new InvalidOperationException("未知的受击类型"), 
			}))(BattleARPG.Instance.Hit_Type);
			(monster.skeleton.ScaleX * hero.skeleton.ScaleX > 0f && monster.Hit_Type == 6).Map((bool predicate) => predicate).IfTrue(delegate
			{
				if (!monster.IsPlayer)
				{
					if (monster.transform.parent.GetComponent<EnemyLogic>().FSM.CouldChange)
					{
						monster.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalHurt);
						monster.ChangeStateNoCtr(monster.hurtAnimation2Back, isLoop: false, monster.FrameTime);
					}
				}
				else if (!monster.CurrentState.StateName.Contains("xuanyun"))
				{
					monster.ChangeStateNoCtr(hitAnimation, isLoop: false, monster.FrameTime);
				}
			}, delegate
			{
				if (!monster.IsPlayer)
				{
					if (monster.transform.parent.GetComponent<EnemyLogic>().FSM.CouldChange)
					{
						monster.transform.parent.GetComponent<EnemyLogic>().FSM.ChangeState(EnemyState.NormalHurt);
						monster.ChangeStateNoCtr(hitAnimation, isLoop: false, monster.FrameTime);
					}
				}
				else if (!monster.CurrentState.StateName.Contains("xuanyun"))
				{
					monster.ChangeStateNoCtr(hitAnimation, isLoop: false, monster.FrameTime);
				}
			});
		}
	}

	private void Shake()
	{
		if (CouldShake && BattleARPG.Instance != null && BattleARPG.Instance.shakeHitCamera != null)
		{
			BattleARPG.Instance.shakeHitCamera.StartShake(ShakeDuration, ShakeFadeoutTime, 1f, ShakePower, ShakeFre, (int)shakeType);
		}
	}

	private void PlayerHitShake(ESkeletonAnimation Target)
	{
		Target.TryGetComponent<ShakePlayer>(out var component);
		component?.Let(delegate(ShakePlayer shake)
		{
			shake.StartShake(CouldPlayerShake, PlayerShakeTime);
		});
	}

	private void Flash()
	{
		BattleARPG.Instance?.flashCamera.If((FlashCamera _) => CouldFlash, delegate
		{
			BattleARPG.Instance.flashCamera.Play(FlashTime, FlashSpeed, FlashColor.x / 255f, FlashColor.y / 255f, FlashColor.z / 255f, FlashColor.w / 255f);
		});
	}

	private void Blur(ESkeletonAnimation enemy)
	{
		enemy.AttachMoveSpeed(Vector2.zero);
		BattleARPG.Instance?.postBlurCamera.If((PostBlurCamera _) => CouldAmb, delegate
		{
			BattleARPG.Instance.postBlurCamera.Play(AmbDuration, AmbSpeed, InitAmb);
		});
	}

	private void PlayBlockEffect(ESkeletonAnimation hero, ESkeletonAnimation enemy)
	{
		if (enemy.CouldShowBeHitEffect)
		{
			BattleEffectManager.Instance.PlayAnimationTexiao("shouji_gedang", loop: false, 0f, null, BattleEffectPrefabName.BattleEffectNew).Let(delegate(Transform transEffect)
			{
				transEffect.GetComponent<Renderer>().sortingOrder = enemy.GetComponent<Renderer>().sortingOrder + 8;
				transEffect.parent = enemy._transform;
				transEffect.rotation = Quaternion.Euler(new Vector3(0f, 0f, (hero.skeleton.ScaleX > 0f) ? texiaoNameRotation : (-texiaoNameRotation)));
				transEffect.localPosition = new Vector3(0f, 2f, 0f);
				transEffect.localScale = Vector3.one;
				transEffect.parent = enemy._transform.parent.parent;
				transEffect.GetComponent<SkillEffectLogic>().Source = enemy;
				transEffect.GetComponent<SkillEffectLogic>().SourceSkillName = enemy.m_CurrentState.StateName;
			});
		}
	}

	private void PlayEffect(ESkeletonAnimation hero, ESkeletonAnimation enemy)
	{
		if (enemy.CouldShowBeHitEffect)
		{
			PlayEffectB(texiaoName, texiaoNameRotation, texiaoNameOffset, texiaoNameScale);
			PlayEffectB(texiao2Name, texiao2NameRotation, texiao2NameOffset, texiao2NameScale);
		}
		void PlayEffectB(string texiaoName, float texiaoNameRotation, Vector3 texiaoNameOffset, float texiaoNameScale)
		{
			if (!string.IsNullOrEmpty(texiaoName) && !(texiaoName == "0"))
			{
				BattleEffectManager.Instance.PlayAnimationTexiao(texiaoName, loop: false, 0f, null, BattleEffectPrefabName.BattleEffectNew).Let(delegate(Transform transEffect)
				{
					transEffect.GetComponent<Renderer>().sortingOrder = enemy.GetComponent<Renderer>().sortingOrder + 8;
					transEffect.parent = enemy._transform;
					transEffect.rotation = Quaternion.Euler(new Vector3(0f, 0f, (hero.skeleton.ScaleX > 0f) ? texiaoNameRotation : (0f - texiaoNameRotation)));
					transEffect.localPosition = new Vector3((hero.skeleton.ScaleX > 0f) ? texiaoNameOffset.x : (0f - texiaoNameOffset.x), texiaoNameOffset.y);
					transEffect.localScale = new Vector3(hero.skeleton.ScaleX * texiaoNameScale, texiaoNameScale, texiaoNameScale);
					transEffect.parent = enemy._transform.parent.parent;
					transEffect.GetComponent<SkillEffectLogic>().Source = enemy;
					transEffect.GetComponent<SkillEffectLogic>().SourceSkillName = enemy.m_CurrentState.StateName;
				});
			}
		}
	}

	public int SetOrder(bool up, ESkeletonAnimation target, FlyItemAnimEnum type)
	{
		return SetOrderCommon(up ? (target.orderIndex - 8) : (target.orderIndex + 8), type);
	}

	public void SetOrder(FlyItemAnimEnum type, int extra = 0)
	{
		SetOrderCommon(-(int)(anim.transform.position.y * 1000f) + extra, type);
	}

	private int SetOrderCommon(int order, FlyItemAnimEnum type)
	{
		switch (type)
		{
		case FlyItemAnimEnum.Texture:
			UpdateSortingOrder<SpriteRenderer>(anim.GetComponent<SpriteRenderer>(), order);
			break;
		case FlyItemAnimEnum.Spine:
			UpdateSortingOrder<MeshRenderer>(anim.GetComponent<SkeletonAnimation>()?.GetComponent<MeshRenderer>(), order);
			break;
		}
		ParticleSystem[] componentsInChildren = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			UpdateSortingOrder<ParticleSystemRenderer>(componentsInChildren[i].GetComponent<ParticleSystemRenderer>(), order);
		}
		anim.transform.Find("Trail")?.GetComponent<TrailRenderer>()?.Let(delegate(TrailRenderer tr)
		{
			tr.sortingOrder = order;
		});
		Order = order;
		return order;
		static void UpdateSortingOrder<T>(T component, int orderValue) where T : Component
		{
			if (!(component is SpriteRenderer spriteRenderer))
			{
				if (!(component is MeshRenderer meshRenderer))
				{
					if (component is ParticleSystemRenderer particleSystemRenderer)
					{
						particleSystemRenderer.sortingOrder = orderValue;
					}
				}
				else
				{
					meshRenderer.sortingOrder = orderValue;
				}
			}
			else
			{
				spriteRenderer.sortingOrder = orderValue;
			}
		}
	}

	private void InitPhysic()
	{
		ColliderOffset = new Vector2(IsFlip ? (0f - data.Collider_Offset_X) : data.Collider_Offset_X, data.Collider_Offset_Y);
		ColliderSize = new Vector2(data.Collider_Size_X, data.Collider_Size_Y);
		GetComponent<BoxCollider2D>().Let(delegate(BoxCollider2D collider)
		{
			collider.offset = ColliderOffset;
			collider.size = ColliderSize;
		});
		CheckCol();
	}

	public void CheckCol()
	{
	}

	public void OnTriggerEnter2D(Collider2D collision)
	{
		Hero.IsPlayer.Let(delegate
		{
			CheckCol();
			if (IsValidCollision(collision))
			{
				collision.GetComponent<ESkeletonAnimation>().IfNotNull(delegate(ESkeletonAnimation enemy)
				{
					enemy.FlyItemEnter = true;
				}).Map(delegate(ESkeletonAnimation enemy)
				{
					float Y_FlyItem = GroundY;
					float Y_Target = enemy._transGround.position.y;
					if (ShouldToggleCollider())
					{
						StartCoroutine(CtrlColliderToggle(0f, enemy));
					}
					return enemy;
				});
			}
		});
		bool ShouldToggleCollider()
		{
			float num = Mathf.Abs(P_0.Y_FlyItem - P_0.Y_Target);
			if (data.NonUseZ != 0f)
			{
				return Mathf.Abs(base.transform.position.x - P_0.enemy.transform.position.x) < data.NonUseZ;
			}
			return num < ((P_0.Y_FlyItem > P_0.Y_Target) ? data.ZUp : data.ZDown);
		}
	}

	public void OnTriggerExit2D(Collider2D collision)
	{
		if (IsValidCollision(collision) && data.NonUseZ == 0f)
		{
			collision.GetComponent<ESkeletonAnimation>().IfNotNull(delegate(ESkeletonAnimation enemy)
			{
				enemy.FlyItemEnter = false;
				StopCoroutine(CtrlColliderToggle(0f, enemy));
			});
		}
	}

	private bool IsValidCollision(Collider2D collision)
	{
		if (!collision.CompareTag("Enemy") || !Hero.IsPlayerSide)
		{
			if (collision.CompareTag("Player"))
			{
				return !Hero.IsPlayerSide;
			}
			return false;
		}
		return true;
	}

	private IEnumerator CtrlColliderToggle(float delay, ESkeletonAnimation enemy)
	{
		while (curColliderCheckCount <= data.ColliderMaxCheckCount)
		{
			enemy.If((ESkeletonAnimation eSkeletonAnimation) => eSkeletonAnimation.FlyItemEnter, delegate(ESkeletonAnimation eSkeletonAnimation)
			{
				curColliderCheckCount++;
				if (eSkeletonAnimation.SetHitMap(this))
				{
					ChoosePara(Hero, eSkeletonAnimation, 0.03333334f);
				}
			});
			yield return new WaitForSeconds(data.Collider_Enable_Interval);
		}
	}

	public void SE()
	{
		int sE = data.SE;
		if (sE != 0 && sE == 1)
		{
			ApplyTrapLogic();
		}
	}

	private void ApplyTrapLogic()
	{
		if (Hero.IsPlayer && curColliderCheckCount <= data.ColliderMaxCheckCount)
		{
			CheckBoxCollider.m_CurSceneSkeleton.FirstOrDefault((ESkeletonAnimation item) => !item.IsPlayer && Mathf.Abs(item._transGround.position.x - base.transform.position.x) < 0.5f && Mathf.Abs(item._transGround.position.y - base.transform.position.y) < 0.5f)?.Let(delegate(ESkeletonAnimation target)
			{
				ApplyTrapEffect(target);
			});
		}
	}

	private void ApplyTrapEffect(ESkeletonAnimation target)
	{
		if (!target.IsHeroStatus(HeroStatus.霸体))
		{
			base.transform.position = target.transform.position;
			PlayDeadEffect(IsFlip);
			CouldCollision = false;
			curColliderCheckCount++;
			ChoosePara(Hero, target, 0.03333334f);
		}
	}
}
