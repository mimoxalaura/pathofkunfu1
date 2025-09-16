using System.Collections.Generic;
using ActionFrame.Runtime;
using ECA;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Pool;

public class FlyItemController : MonoBehaviour
{
	public static FlyItemController Singleton;

	public List<GameObject> FlyItemPrefabList;

	public List<GameObject> FlyItemDeadPrefabList;

	public FlyItemModel CreateModel(int ID)
	{
		FlyItemModel flyItemModel = new FlyItemModel();
		flyItemModel.ID = ID;
		flyItemModel.Name = Data_FlyItem.Singleton.GetName(ID);
		flyItemModel.PrefabName = Data_FlyItem.Singleton.GetPrefabName(ID);
		flyItemModel.AttackType = Data_FlyItem.Singleton.GetAttackType(ID);
		flyItemModel.CouldBlocked = Data_FlyItem.Singleton.GetCouldBlocked(ID);
		flyItemModel.Each = Data_FlyItem.Singleton.GetEachBeHitCounts(ID);
		flyItemModel.SoundHit = Data_FlyItem.Singleton.GetSoundHit(ID);
		flyItemModel.SoundBlock = Data_FlyItem.Singleton.GetSoundBlock(ID);
		flyItemModel.SoundDead = Data_FlyItem.Singleton.GetSoundDead(ID);
		flyItemModel.SoundHitVolume = Data_FlyItem.Singleton.GetSoundHitVolume(ID);
		flyItemModel.SoundBlockVolume = Data_FlyItem.Singleton.GetSoundBlockVolume(ID);
		flyItemModel.SoundDeadVolume = Data_FlyItem.Singleton.GetSoundDeadVolume(ID);
		flyItemModel.SE = Data_FlyItem.Singleton.GetSE(ID);
		flyItemModel.NonUseZ = Data_FlyItem.Singleton.GetZNonUseDistance(ID);
		flyItemModel.ZUp = Data_FlyItem.Singleton.GetZup(ID);
		flyItemModel.ZDown = Data_FlyItem.Singleton.GetZDown(ID);
		flyItemModel.Source = Data_FlyItem.Singleton.GetSource(ID);
		flyItemModel.ShadowScale = Data_FlyItem.Singleton.GetShadowScale(ID);
		flyItemModel.InitOffsetX = Data_FlyItem.Singleton.GetInitOffsetX(ID);
		flyItemModel.InitOffestY = Data_FlyItem.Singleton.GetInitOffsetY(ID);
		flyItemModel.InitTime_Y = Data_FlyItem.Singleton.GetInitTime_Y(ID);
		flyItemModel.InitOffestZ = Data_FlyItem.Singleton.GetInitOffsetZ(ID);
		flyItemModel.InitRotate = Data_FlyItem.Singleton.GetInitRotate(ID);
		flyItemModel.InitScale = Data_FlyItem.Singleton.GetInitScale(ID);
		flyItemModel.InitDirX = Data_FlyItem.Singleton.GetInitDirX(ID);
		flyItemModel.InitDirY = Data_FlyItem.Singleton.GetInitDirY(ID);
		flyItemModel.CouldMove = Data_FlyItem.Singleton.GetCouldMove(ID);
		flyItemModel.InitAccSpeed_X = Data_FlyItem.Singleton.GetInitAccSpeed_X(ID);
		flyItemModel.InitAccSpeed_Y = Data_FlyItem.Singleton.GetInitAccSpeed_Y(ID);
		flyItemModel.InitAccSpeed_Z = Data_FlyItem.Singleton.GetInitAccSpeed_Z(ID);
		flyItemModel.InitSpeed_X = Data_FlyItem.Singleton.GetInitSpeed_X(ID);
		flyItemModel.InitSpeed_Y = Data_FlyItem.Singleton.GetInitSpeed_Y(ID);
		flyItemModel.InitSpeed_Z = Data_FlyItem.Singleton.GetInitSpeed_Z(ID);
		flyItemModel.InitMoveCurveType = Data_FlyItem.Singleton.GetInitMoveCurveType(ID);
		flyItemModel.LifeTime = Data_FlyItem.Singleton.GetLifeTime(ID);
		flyItemModel.Collider_Offset_X = Data_FlyItem.Singleton.GetCollider_Offset_X(ID);
		flyItemModel.Collider_Offset_Y = Data_FlyItem.Singleton.GetCollider_Offset_Y(ID);
		flyItemModel.Collider_Size_X = Data_FlyItem.Singleton.GetCollider_Size_X(ID);
		flyItemModel.Collider_Size_Y = Data_FlyItem.Singleton.GetCollider_Size_Y(ID);
		flyItemModel.Collider_Size_Z = Data_FlyItem.Singleton.GetCollider_Size_Z(ID);
		flyItemModel.ColliderJumpAttack = Data_FlyItem.Singleton.GetColliderJumpAttack(ID);
		flyItemModel.ShadowOffsetX = Data_FlyItem.Singleton.GetShadowOffsetX(ID);
		flyItemModel.ShadowOffsetY = Data_FlyItem.Singleton.GetShadowOffsetY(ID);
		flyItemModel.ColliderMaxCheckCount = Data_FlyItem.Singleton.GetColliderMaxCheckCount(ID);
		flyItemModel.Collider_Enable_Interval = Data_FlyItem.Singleton.GetCollider_Enable_Intervial(ID);
		flyItemModel.Collider_Enable_FrameStart = Data_FlyItem.Singleton.GetCollider_Enable_FrameStart(ID);
		flyItemModel.CouldBeHitSource = Data_FlyItem.Singleton.GetCouldBeHitSource(ID);
		flyItemModel.HitID = Data_FlyItem.Singleton.GetHitID(ID);
		flyItemModel.Hp = Data_FlyItem.Singleton.GetHp(ID);
		flyItemModel.HitHurtHp = Data_FlyItem.Singleton.GetHitHurtHp(ID);
		flyItemModel.Attack = Data_FlyItem.Singleton.GetAttack(ID);
		flyItemModel.DeadCondition = Data_FlyItem.Singleton.GetDeadCondition(ID);
		flyItemModel.HitEnemyEffect = Data_FlyItem.Singleton.GetHitEnemyEffect(ID);
		flyItemModel.HitEnemyEffectScale = Data_FlyItem.Singleton.GetHitEnemyEffectScale(ID);
		flyItemModel.HitEnemyEffectOffsetX = Data_FlyItem.Singleton.GetHitEnemyEffectOffsetX(ID);
		flyItemModel.HitEnemyEffectOffsetY = Data_FlyItem.Singleton.GetHitEnemyEffectOffsetY(ID);
		flyItemModel.HitGroundEffect = Data_FlyItem.Singleton.GetHitGroundEffect(ID);
		flyItemModel.HitGroundEffectScale = Data_FlyItem.Singleton.GetHitGroundEffectScale(ID);
		flyItemModel.HitGroundEffectOffsetX = Data_FlyItem.Singleton.GetHitGroundEffectOffsetX(ID);
		flyItemModel.HitGroundEffectOffsetY = Data_FlyItem.Singleton.GetHitGroundEffectOffsetY(ID);
		flyItemModel.VanishEffect = Data_FlyItem.Singleton.GetVanishEffect(ID);
		flyItemModel.VanishEffectScale = Data_FlyItem.Singleton.GetVanishEffectScale(ID);
		flyItemModel.VanishEffectOffsetX = Data_FlyItem.Singleton.GetVanishEffectOffsetX(ID);
		flyItemModel.VanishEffectOffsetY = Data_FlyItem.Singleton.GetVanishEffectOffsetY(ID);
		flyItemModel.CallCondition = Data_FlyItem.Singleton.GetCallCondition(ID);
		flyItemModel.CallID = Data_FlyItem.Singleton.GetCallID(ID);
		flyItemModel.Formula = Singleton<GDataManager>.Instance.GetBattleFlyItemDamageData(ID).Formula;
		flyItemModel.Formula2 = Singleton<GDataManager>.Instance.GetBattleFlyItemDamageData(ID).Formula2;
		flyItemModel.UseHeroFoward = Data_FlyItemHit.Singleton.GetUseHeroFoward(flyItemModel.HitID);
		flyItemModel.SpecialState = Data_FlyItemHit.Singleton.GetHitSpecialState(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetSpeedX_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetSpeedX_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetSpeedY_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetSpeedY_G(flyItemModel.HitID);
		flyItemModel.HitEnemyDelayFrameSource_G = Data_FlyItemHit.Singleton.GetHitEnemyDelayFrameSource_G(flyItemModel.HitID);
		flyItemModel.HitEnemyDelayFrameTarget_G = Data_FlyItemHit.Singleton.GetHitEnemyDelayFrameTarget_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetState_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetState_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitAnimationID_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitAnimationID_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetGravity_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetGravity_G(flyItemModel.HitID);
		flyItemModel.HitEnemyCouldFlash_G = Data_FlyItemHit.Singleton.GetHitEnemyCouldFlash_G(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashFadeOutTime_G = Data_FlyItemHit.Singleton.GetHitEnemyFlashFadeOutTime_G(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorR_G = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorR_G(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorG_G = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorG_G(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorB_G = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorB_G(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorA_G = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorA_G(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashSpeed_G = Data_FlyItemHit.Singleton.GetHitEnemyFlashSpeed_G(flyItemModel.HitID);
		flyItemModel.HitEnemyLieTime_G = Data_FlyItemHit.Singleton.GetHitEnemyLieTime_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCouldShake_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetCouldShake_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetShakeTime_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetShakeTime_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectName_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectName_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectOffestX_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectOffestX_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectOffestY_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectOffestY_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectScale_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectScale_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitRotate_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitRotate_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHit2EffectName_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHit2EffectName_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffect2OffestX_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffect2OffestX_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffect2OffestY_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffect2OffestY_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffect2Scale_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffect2Scale_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHit2Rotate_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHit2Rotate_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCouldBlur_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetCouldBlur_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBlurSpeed_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBlurSpeed_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBlurTime_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBlurTime_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBlurInitPower_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBlurInitPower_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCouldCameraShake_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetCouldCameraShake_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakeTime_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakeTime_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraFadeOutShakeTime_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraFadeOutShakeTime_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakePower_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakePower_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakeFre_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakeFre_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakeTypeID_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakeTypeID_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitCouldDizz_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitCouldDizz_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitBackSpeed_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitBackSpeed_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitBackTime_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitBackTime_G(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCalcTowardOffset_G = Data_FlyItemHit.Singleton.GetHitEnemyTargetCalcTowardOffset_G(flyItemModel.HitID);
		flyItemModel.HitEnemySelfEffect_A = Data_FlyItemHit.Singleton.GetHitEnemySelfEffect_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetSpeedX_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetSpeedX_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetSpeedY_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetSpeedY_A(flyItemModel.HitID);
		flyItemModel.HitEnemyDelayFrameSource_A = Data_FlyItemHit.Singleton.GetHitEnemyDelayFrameSource_A(flyItemModel.HitID);
		flyItemModel.HitEnemyDelayFrameTarget_A = Data_FlyItemHit.Singleton.GetHitEnemyDelayFrameTarget_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetState_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetState_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitAnimationID_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitAnimationID_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetGravity_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetGravity_A(flyItemModel.HitID);
		flyItemModel.HitEnemyCouldFlash_A = Data_FlyItemHit.Singleton.GetHitEnemyCouldFlash_A(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashFadeOutTime_A = Data_FlyItemHit.Singleton.GetHitEnemyFlashFadeOutTime_A(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorR_A = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorR_A(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorG_A = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorG_A(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorB_A = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorB_A(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorA_A = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorA_A(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashSpeed_A = Data_FlyItemHit.Singleton.GetHitEnemyFlashSpeed_A(flyItemModel.HitID);
		flyItemModel.HitEnemyLieTime_A = Data_FlyItemHit.Singleton.GetHitEnemyLieTime_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCouldShake_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetCouldShake_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetShakeTime_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetShakeTime_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectName_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectName_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectOffestX_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectOffestX_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectOffestY_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectOffestY_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectScale_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectScale_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitRotate_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitRotate_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHit2EffectName_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHit2EffectName_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffect2OffestX_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffect2OffestX_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffect2OffestY_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffect2OffestY_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffect2Scale_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffect2Scale_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHit2Rotate_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHit2Rotate_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCouldBlur_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetCouldBlur_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBlurSpeed_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBlurSpeed_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBlurTime_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBlurTime_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBlurInitPower_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBlurInitPower_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCouldCameraShake_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetCouldCameraShake_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakeTime_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakeTime_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraFadeOutShakeTime_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraFadeOutShakeTime_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakePower_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakePower_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakeFre_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakeFre_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakeTypeID_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakeTypeID_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitCouldDizz_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitCouldDizz_A(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCalcTowardOffset_A = Data_FlyItemHit.Singleton.GetHitEnemyTargetCalcTowardOffset_A(flyItemModel.HitID);
		flyItemModel.HitEnemySelfEffect_B = Data_FlyItemHit.Singleton.GetHitEnemySelfEffect_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetSpeedX_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetSpeedX_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetSpeedY_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetSpeedY_B(flyItemModel.HitID);
		flyItemModel.HitEnemyDelayFrameSource_B = Data_FlyItemHit.Singleton.GetHitEnemyDelayFrameSource_B(flyItemModel.HitID);
		flyItemModel.HitEnemyDelayFrameTarget_B = Data_FlyItemHit.Singleton.GetHitEnemyDelayFrameTarget_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetState_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetState_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitAnimationID_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitAnimationID_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetGravity_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetGravity_B(flyItemModel.HitID);
		flyItemModel.HitEnemyCouldFlash_B = Data_FlyItemHit.Singleton.GetHitEnemyCouldFlash_B(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashFadeOutTime_B = Data_FlyItemHit.Singleton.GetHitEnemyFlashFadeOutTime_B(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorR_B = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorR_B(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorG_B = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorG_B(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorB_B = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorB_B(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashColorA_B = Data_FlyItemHit.Singleton.GetHitEnemyFlashColorA_B(flyItemModel.HitID);
		flyItemModel.HitEnemyFlashSpeed_B = Data_FlyItemHit.Singleton.GetHitEnemyFlashSpeed_B(flyItemModel.HitID);
		flyItemModel.HitEnemyLieTime_B = Data_FlyItemHit.Singleton.GetHitEnemyLieTime_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCouldShake_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetCouldShake_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetShakeTime_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetShakeTime_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectName_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectName_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectOffestX_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectOffestX_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectOffestY_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectOffestY_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffectScale_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffectScale_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitRotate_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitRotate_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHit2EffectName_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHit2EffectName_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffect2OffestX_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffect2OffestX_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffect2OffestY_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffect2OffestY_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitEffect2Scale_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitEffect2Scale_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHit2Rotate_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHit2Rotate_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCouldBlur_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetCouldBlur_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBlurSpeed_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBlurSpeed_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBlurTime_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBlurTime_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBlurInitPower_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBlurInitPower_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCouldCameraShake_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetCouldCameraShake_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakeTime_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakeTime_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraFadeOutShakeTime_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraFadeOutShakeTime_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakePower_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakePower_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakeFre_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakeFre_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCameraShakeTypeID_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetCameraShakeTypeID_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetBeHitCouldDizz_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetBeHitCouldDizz_B(flyItemModel.HitID);
		flyItemModel.HitEnemyTargetCalcTowardOffset_B = Data_FlyItemHit.Singleton.GetHitEnemyTargetCalcTowardOffset_B(flyItemModel.HitID);
		return flyItemModel;
	}

	public void CreateObj(int FlyItemID, ESkeletonAnimation Source)
	{
		FlyItemModel data = CreateModel(FlyItemID);
		GameObject obj = Object.Instantiate(FlyItemPrefabList[int.Parse(data.PrefabName)]);
		obj.transform.Set(delegate(Transform f)
		{
			f.position = Source.transform.position;
			f.parent = Source.transform.parent.parent.parent;
		});
		obj.GetComponent<FlyItemLogic>().Set(delegate(FlyItemLogic logic)
		{
			logic.data = data;
			logic.Hero = Source;
			logic.IsFlip = Source.skeleton.ScaleX < 0f;
			logic.GroundY = Source._transGround.position.y;
			logic.CurAtttackSkill = Source.currentAttackStateName;
		});
	}

	public void CreateBuff(int BuffID, FlyItemLogic Source, ESkeletonAnimation enemy)
	{
		if (BuffID == 0)
		{
			return;
		}
		GamePlaySingleton<BuffManager>.Instance.IfNotNull(delegate(BuffManager _)
		{
			enemy.IfNotNull(delegate(ESkeletonAnimation h)
			{
				_.AddBuff(h, BuffID);
			});
		});
		int num = BuffID;
		List<SkillStoreValueBuff> list = CollectionPool<List<SkillStoreValueBuff>, SkillStoreValueBuff>.Get();
		GamePlaySingleton<BuffManager>.Instance.GetSkillStoreValueBuffList(enemy, BuffID.ToString(), SkillStoreValueBuff.Type.AddBuff, list);
		foreach (SkillStoreValueBuff item in list)
		{
			if (item.exParams != null && item.exParams.ToInt() != num)
			{
				continue;
			}
			BuffID = (int)item.SkillValue;
			GamePlaySingleton<BuffManager>.Instance.IfNotNull(delegate(BuffManager _)
			{
				enemy.IfNotNull(delegate(ESkeletonAnimation h)
				{
					_.AddBuff(h, BuffID);
				});
			});
		}
		CollectionPool<List<SkillStoreValueBuff>, SkillStoreValueBuff>.Release(list);
	}

	public string GetBuffID(int SourceID)
	{
		return "";
	}

	public void CreateCallObj(int FlyItemID, FlyItemLogic Source)
	{
		FlyItemModel data = CreateModel(FlyItemID);
		GameObject obj = Object.Instantiate(FlyItemPrefabList[int.Parse(data.PrefabName)]);
		obj.transform.Set(delegate(Transform f)
		{
			f.position = Source.transform.position;
			f.parent = Source.Hero.transform.parent.parent;
		});
		obj.GetComponent<FlyItemLogic>().Set(delegate(FlyItemLogic logic)
		{
			logic.data = data;
			logic.Hero = Source.Hero;
			logic.SourceFlyItem = Source;
			logic.SourceFlyItemData = Source.data;
			logic.IsFlip = Source.IsFlip;
			logic.GroundY = Source.GroundY;
		});
	}

	public void Call(string CallID, FlyItemLogic Source)
	{
		FlyItemTools.Singleton.AnalyseCallID(CallID).Let(delegate(List<int> FlyItemIDList)
		{
			FlyItemIDList.ForEach(delegate(int id)
			{
				CreateCallObj(id, Source);
			});
		});
	}

	public void SetBuff(string CallID, FlyItemLogic Source, ESkeletonAnimation enemy)
	{
		FlyItemTools.Singleton.AnalyseCallID(CallID).Let(delegate(List<int> FlyItemIDList)
		{
			FlyItemIDList.ForEach(delegate(int id)
			{
				CreateBuff(id, Source, enemy);
			});
		});
	}

	public void CreateDeadEffect(int CallID, Transform pos, float Scale, bool isFlip, int order, float offsetX = 0f, float offsetY = 0f)
	{
		if (CallID != 0)
		{
			GameObject obj = Object.Instantiate(FlyItemDeadPrefabList[CallID]);
			obj.transform.Set(delegate(Transform t)
			{
				t.position = pos.position + new Vector3(isFlip ? (0f - offsetX) : offsetX, offsetY);
				t.localScale = new Vector3(isFlip ? (0f - Scale) : Scale, Scale, Scale);
			});
			obj.GetComponent<SkeletonAnimation>().GetComponent<Renderer>().sortingOrder = order;
		}
	}

	private void Awake()
	{
		if (Singleton == null)
		{
			Singleton = this;
		}
		else if (Singleton != this)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
	}
}
