using ActionFrame.Runtime;
using UnityEngine;

public class HuDunBuff : BattleBuffBase
{
	private bool isOnCreateBuff;

	public HuDunBuff()
	{
		ResetBuff();
		showName = "盾";
	}

	public void OnChangeHuDun(ESkeletonAnimation hero)
	{
		if (!isOnCreateBuff)
		{
			if (hero.transHuDun != null)
			{
				OnRemoveBuff(hero);
			}
			else
			{
				OnCreateBuff(hero);
			}
		}
	}

	public new void OnRemoveBuff(ESkeletonAnimation hero)
	{
		if (hero.transHuDun != null)
		{
			hero.transHuDun.gameObject.SetActive(value: false);
			BattleEffectManager.Instance.PushBackObjToPool(hero.transHuDun);
			hero.transHuDun = null;
			Transform transform = BattleEffectManager.Instance.PlayAnimationTexiao("texiao/jinlun_hudun_appear", loop: false, 0f);
			transform.position = hero._transform.position;
			transform.localScale = Vector3.one * 0.5f;
			transform.SetParent(hero._transform, worldPositionStays: true);
			hero.RemoveBuff(this);
		}
	}

	public void OnCreateBuff(ESkeletonAnimation hero)
	{
		if (!isOnCreateBuff)
		{
			isOnCreateBuff = true;
			Transform transform = BattleEffectManager.Instance.PlayAnimationTexiao("texiao/jinlun_hudun_appear", loop: false, 0f, delegate
			{
				isOnCreateBuff = false;
				Transform transform2 = BattleEffectManager.Instance.PlayAnimationTexiao("texiao/jinlun_hudun_stand", loop: true, 0f);
				hero.transHuDun = transform2;
				transform2.position = hero._transform.position;
				transform2.localScale = Vector3.one * 0.5f;
				transform2.SetParent(hero._transform, worldPositionStays: true);
			});
			transform.position = hero._transform.position;
			transform.localScale = Vector3.one * 0.5f;
			transform.SetParent(hero._transform, worldPositionStays: true);
		}
	}
}
