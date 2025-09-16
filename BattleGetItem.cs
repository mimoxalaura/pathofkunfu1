using System;
using System.Collections.Generic;
using BattleScene;
using GProject;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class BattleGetItem : MonoBehaviour
{
	[HideInInspector]
	public SkeletonAnimation skeletonAnimation;

	[HideInInspector]
	public bool hasGetAward;

	private BoxCollider2D boxCollider;

	public BattleDungeon dungeon;

	private int quality = 1;

	private List<MyEuipData> listEuipData;

	private List<int> listItem;

	private void Awake()
	{
		if (skeletonAnimation == null)
		{
			skeletonAnimation = GetComponentInParent<SkeletonAnimation>();
		}
		if (boxCollider == null)
		{
			boxCollider = GetComponent<BoxCollider2D>();
		}
	}

	private void OnEnable()
	{
		hasGetAward = false;
	}

	public void Start()
	{
		HideCanvansBg();
	}

	public void HideCanvansBg()
	{
		base.transform.parent.Find("CanvasName/Image").GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
	}

	public void SetAward(List<MyEuipData> _listEuipData, MyEuipData myEuipData)
	{
		boxCollider.enabled = false;
		if (listEuipData == null)
		{
			listEuipData = new List<MyEuipData>();
		}
		else
		{
			listEuipData.Clear();
		}
		if (_listEuipData != null)
		{
			listEuipData.AddRange(_listEuipData);
		}
		if (myEuipData != null)
		{
			listEuipData.Add(myEuipData);
		}
		quality = 1;
		foreach (MyEuipData listEuipDatum in listEuipData)
		{
			if (listEuipDatum != null && quality < listEuipDatum.quality)
			{
				quality = listEuipDatum.quality;
			}
		}
		ShowAnimation();
	}

	private void ShowAnimation()
	{
		PlayAnimationByQulityOnShow();
		this.DelayDoSomething(0.3f, delegate
		{
			boxCollider.enabled = true;
		});
	}

	public void SetAward(int itemId)
	{
		if (listItem == null)
		{
			listItem = new List<int>();
		}
		listItem.Add(itemId);
		ShowAnimation();
	}

	public void PlayAnimationByQulityOnShow()
	{
		string animationNameByQuality = MyEuipDataUtil.GetAnimationNameByQuality(quality);
		if (!string.IsNullOrEmpty(animationNameByQuality))
		{
			PlayAnimation(animationNameByQuality, isLoop: true, null);
		}
	}

	public void PlayAnimationByQulityGet(Action callback)
	{
		string animationName2ByQuality = MyEuipDataUtil.GetAnimationName2ByQuality(quality);
		if (!string.IsNullOrEmpty(animationName2ByQuality))
		{
			PlayAnimation(animationName2ByQuality, isLoop: false, delegate
			{
				PutObjToPool();
				callback?.Invoke();
			});
		}
	}

	public void PutObjToPool()
	{
		ObjectPool.Instance.PutObjToPool(base.transform.parent);
	}

	public void PlayAnimation(string animationName, bool isLoop, Action onComplete)
	{
		if (skeletonAnimation == null)
		{
			skeletonAnimation = GetComponentInParent<SkeletonAnimation>();
		}
		if (!(skeletonAnimation != null))
		{
			return;
		}
		if (skeletonAnimation.state != null)
		{
			skeletonAnimation.state.ClearTracks();
		}
		skeletonAnimation.skeleton.SetBonesToSetupPose();
		skeletonAnimation.skeleton.SetToSetupPose();
		TrackEntry trackEntry = skeletonAnimation.AnimationState.SetAnimation(0, animationName, isLoop);
		if (onComplete != null)
		{
			trackEntry.Complete += delegate
			{
				onComplete?.Invoke();
			};
		}
		skeletonAnimation.Update(0f);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		OnGetAward();
	}

	public void OnGetAward(bool needPlayAnimation = true)
	{
		if (hasGetAward)
		{
			return;
		}
		hasGetAward = true;
		if (needPlayAnimation)
		{
			PlayAnimationByQulityGet(delegate
			{
				GetAward();
			});
		}
		else
		{
			PutObjToPool();
			GetAward();
		}
	}

	private void GetAward()
	{
		if (listEuipData != null && listEuipData.Count > 0)
		{
			listEuipData.Clear();
		}
		if (listItem != null && listItem.Count > 0)
		{
			int num = 0;
			BattleGroupData battleGroup = BattleARPG.Instance.Dungeon.DungeonRuntimeData.battleGroup;
			if (battleGroup != null)
			{
				num = battleGroup.id;
			}
			string sourceInfo = $"战斗组{num}";
			foreach (int item in listItem)
			{
				Singleton<GDataManager>.Instance.playerData.AddItem(item, 1L);
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(item);
				GamePlaySingleton<BattleDungeonManager>.Instance.LogMonitorReward(gItemDataById.id, gItemDataById.道具名, 1, BattleRewardSource.Fixed, sourceInfo);
			}
			listItem.Clear();
		}
		dungeon?.OnPlayerGetAward(this);
		dungeon = null;
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
	}

	public override string ToString()
	{
		return base.transform.parent.Find("CanvasName/Image/TextName").GetComponent<Text>().text;
	}
}
