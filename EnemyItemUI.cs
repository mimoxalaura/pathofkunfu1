using ActionFrame.Runtime;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class EnemyItemUI : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("ImageHP/ImageHPBar")]
	private Image imageHP;

	[SerializeField]
	[BindField("ImageHP/ImageHPBar2")]
	private Image imageHP2;

	[SerializeField]
	[BindField("ImageEnegry/ImageEnegry")]
	private Image imageTili;

	[SerializeField]
	[BindField("ImageEnegry/ImageEnegry2")]
	private Image imageTili2;

	[SerializeField]
	[BindField("Header/Image/CommonRoleAvatar")]
	private SetRoleAvatar heand;

	private float doTargetImgFloat = -1f;

	private float doTargetImgFloatTili = -1f;

	private float tempImgFloat;

	private Tweener tempTweener;

	private Tweener tempTweenerTili;

	public ESkeletonAnimation hero { get; set; }

	public void SetAvatar(string avatarName)
	{
		heand.SetData(avatarName, RoleAvatarShowStrle.HeadFrame_1);
	}

	public void SetHp(float targetImgFloat)
	{
		DoTweener(imageHP, imageHP2, targetImgFloat);
	}

	public void SetTili(float targetImgFloat)
	{
		DoTweenerTili(imageTili, imageTili2, targetImgFloat);
	}

	public void DoTweener(Image img1, Image img2, float targetImgFloat)
	{
		if (doTargetImgFloat == targetImgFloat)
		{
			return;
		}
		tempImgFloat = img1.fillAmount;
		doTargetImgFloat = -1f;
		if (tempImgFloat == targetImgFloat || doTargetImgFloat == targetImgFloat)
		{
			return;
		}
		doTargetImgFloat = targetImgFloat;
		DestroyTweener();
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
	}

	public void DoTweenerTili(Image img1, Image img2, float targetImgFloat)
	{
		if (doTargetImgFloatTili == targetImgFloat)
		{
			return;
		}
		tempImgFloat = img1.fillAmount;
		doTargetImgFloatTili = -1f;
		if (tempImgFloat == targetImgFloat || doTargetImgFloatTili == targetImgFloat)
		{
			return;
		}
		doTargetImgFloatTili = targetImgFloat;
		DestroyTweenerTili();
		if (tempImgFloat > targetImgFloat)
		{
			img1.fillAmount = targetImgFloat;
			tempTweenerTili = DOTween.To(() => img2.fillAmount, delegate(float value)
			{
				img2.fillAmount = value;
			}, targetImgFloat, 0.5f);
		}
		else
		{
			img2.fillAmount = targetImgFloat;
			tempTweenerTili = DOTween.To(() => img1.fillAmount, delegate(float value)
			{
				img1.fillAmount = value;
			}, targetImgFloat, 0.5f);
		}
	}

	private void DestroyTweener()
	{
		if (tempTweener != null)
		{
			tempTweener.Kill();
			tempTweener = null;
		}
	}

	private void DestroyTweenerTili()
	{
		if (tempTweenerTili != null)
		{
			tempTweenerTili.Kill();
			tempTweenerTili = null;
		}
	}

	public void ClosePartnerUI()
	{
		imageHP.fillAmount = 0f;
		imageHP2.fillAmount = 0f;
		Singleton<NpcManager>.Instance.AllImageHui(base.transform, incluedeInactive: true);
	}

	public void SetSelectPartnerIndex()
	{
	}

	public void ClearSelectPartnerIndex()
	{
	}
}
