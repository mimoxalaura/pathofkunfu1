using System;
using System.Collections.Generic;
using DG.Tweening;
using GProject;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class MyDataHelper : MonoBehaviour
{
	public enum BattleTipType
	{
		掉血,
		回血,
		闪避,
		暴击,
		格挡,
		破闪避,
		破格挡,
		回蓝
	}

	public enum BattleTextColorType
	{
		蓝色 = 2,
		紫色,
		黄色
	}

	public static MyDataHelper Instance;

	[HideInInspector]
	public SettingComponent settingHelper;

	[HideInInspector]
	public Transform _transform;

	public int SPMax = 360;

	[SerializeField]
	public Transform[] transTips;

	public float time;

	public float serverTime;

	public static readonly string ModeZhuJue = "zhujiao";

	public static readonly string ModeZhuJue_UI = "zhujiao_ui";

	private List<MonsterData> listPartner;

	private PlayerData playerData;

	private string nameTransScrollViewBuff;

	private Transform transScrollViewBuff;

	private void Awake()
	{
		Instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		Singleton<GameLocalDataManager>.Instance.Init();
		Singleton<PersistentManager>.Instance.Init();
		Singleton<GDataManager>.Instance.Init();
		_transform = base.transform;
	}

	private void OnDestroy()
	{
		if (Singleton<GDataManager>.Instance != null)
		{
			Singleton<GDataManager>.Instance.OnDestroy();
		}
		Instance = null;
	}

	private void Start()
	{
		settingHelper = GameEntry.GetComponent<SettingComponent>();
	}

	private void OnApplicationPause(bool pause)
	{
	}

	private void OnApplicationQuit()
	{
	}

	public void ShowGetAwards(List<(ItemUseType, int, int)> listAwards)
	{
		if (listAwards == null || listAwards.Count <= 0 || listAwards == null || listAwards.Count <= 0)
		{
			return;
		}
		foreach (var listAward in listAwards)
		{
			ShowGetAward(listAward);
		}
	}

	public void ShowGetAward((ItemUseType, int, int) item)
	{
		if (playerData == null)
		{
			playerData = Singleton<GDataManager>.Instance.playerData;
		}
		if (listPartner == null)
		{
			listPartner = playerData.GetPartnerInBattle();
		}
		int num = 0;
		num = item.Item2;
		switch (item.Item1)
		{
		case ItemUseType.NULL:
			UIManager.Instance.ShowGetItemAddToList(null, "<color=red>未知奖励</color>", num);
			break;
		case ItemUseType.HP:
		{
			PartnerAttribute partnerAttribute3 = null;
			MonsterData monsterData2 = null;
			for (int j = 0; j < listPartner.Count; j++)
			{
				partnerAttribute3 = playerData.GetPartnerAttribute(listPartner[j].id);
				monsterData2 = playerData.GetBattlePartner(partnerAttribute3.id);
				if (num == 0)
				{
					num = monsterData2.GetTotalHP();
				}
				partnerAttribute3.AddHP(num, monsterData2.GetTotalHP());
				UIManager.Instance.ShowGetItemAddToList(null, listPartner[j].name + "<color=red>气血</color>", num);
			}
			break;
		}
		case ItemUseType.MP:
		{
			PartnerAttribute partnerAttribute4 = null;
			MonsterData monsterData3 = null;
			for (int k = 0; k < listPartner.Count; k++)
			{
				partnerAttribute4 = playerData.GetPartnerAttribute(listPartner[k].id);
				monsterData3 = playerData.GetBattlePartner(partnerAttribute4.id);
				if (num == 0)
				{
					num = monsterData3.GetTotalMP();
				}
				partnerAttribute4.AddMP(num, monsterData3.GetTotalMP());
				UIManager.Instance.ShowGetItemAddToList(null, listPartner[k].name + "<color=yellow>内力</color>", num);
			}
			break;
		}
		case ItemUseType.SP:
			playerData.SP += num;
			UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>精力</color>", num);
			break;
		case ItemUseType.Exp:
		{
			MonsterData monsterData = listPartner[0];
			PartnerAttribute partnerAttribute = playerData.GetPartnerAttribute(monsterData.id);
			LevelUPData levelUPData = null;
			PartnerAttribute partnerAttribute2 = null;
			for (int i = 0; i < 1; i++)
			{
				partnerAttribute2 = playerData.GetPartnerAttribute(listPartner[i].id);
				partnerAttribute2.EXP += num;
				UIManager.Instance.ShowGetItemAddToList(null, listPartner[i].name + "<color=yellow>经验值</color>", num);
				levelUPData = Singleton<GDataManager>.Instance.GetLevelUPDataById(partnerAttribute2.level);
				if (monsterData.id == partnerAttribute2.id)
				{
					if (levelUPData.EXP <= partnerAttribute2.EXP)
					{
						partnerAttribute.LevelUp(0);
					}
				}
				else if (levelUPData.EXP2 <= partnerAttribute2.EXP && partnerAttribute2.level < partnerAttribute.level)
				{
					partnerAttribute2.LevelUp(partnerAttribute.level);
				}
			}
			break;
		}
		case ItemUseType.YueLi:
			playerData.YueLi += num;
			UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>阅历</color>", num);
			break;
		case ItemUseType.silver:
			playerData.sliver += num;
			UIManager.Instance.ShowGetItemAddToList("item/silver", $"<color=yellow>银子</color> +{num}文", 0L);
			break;
		case ItemUseType.Sectcoin:
			playerData.sectcoin += num;
			UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>门派贡献</color>", num);
			break;
		case ItemUseType.item:
			playerData.AddItem(item.Item2, item.Item3);
			break;
		case ItemUseType.time:
		case ItemUseType.buff:
		case ItemUseType.skill:
			break;
		}
	}

	public Transform GetTransformScrollViewBuff()
	{
		if (transTips == null || transTips.Length < 7)
		{
			return null;
		}
		if (nameTransScrollViewBuff == null)
		{
			nameTransScrollViewBuff = transTips[6].name;
			transScrollViewBuff = UnityEngine.Object.Instantiate(transTips[6]);
			transScrollViewBuff.name = nameTransScrollViewBuff;
			ObjectPool.Instance.PutObjToPool(transScrollViewBuff);
		}
		return ObjectPool.Instance.GetObjByName(nameTransScrollViewBuff);
	}

	public void ShowAddHpAndMp(Transform transCanvas, int hpValue, int mpValue)
	{
		if (transTips != null && transTips.Length >= 6)
		{
			Transform transform = UnityEngine.Object.Instantiate(transTips[5]);
			string text = null;
			if (hpValue == 0)
			{
				transform.Find("hp").gameObject.SetActive(value: false);
			}
			else
			{
				text = string.Format((hpValue >= 0) ? "+ {0}" : "- {0}", Math.Abs(hpValue));
				transform.Find("hp").GetComponent<Text>().text = text;
			}
			if (mpValue == 0)
			{
				transform.Find("mp").gameObject.SetActive(value: false);
			}
			else
			{
				text = string.Format((mpValue >= 0) ? "+ {0}" : "- {0}", Math.Abs(mpValue));
				transform.Find("mp").GetComponent<Text>().text = text;
			}
			transform.SetParent(transCanvas);
			transform.localPosition = Vector3.up * 120f;
			transform.localScale = Vector3.one;
			transform.localEulerAngles = Vector3.zero;
			transform.GetComponent<DOTweenAnimation>().DORestart();
			UnityEngine.Object.Destroy(transform.gameObject, 1f);
		}
	}

	public void ShowBattleTip(BattleTipType battleTipType, Transform transCanvas, int showValue)
	{
		string text = string.Empty;
		int num = (int)battleTipType;
		switch (battleTipType)
		{
		case BattleTipType.掉血:
			text = $"- {showValue}";
			break;
		case BattleTipType.回血:
			text = $"+ {showValue}";
			break;
		case BattleTipType.回蓝:
			num = 2;
			text = $"内力 + {showValue}";
			break;
		case BattleTipType.闪避:
			text = "闪避";
			break;
		case BattleTipType.破闪避:
			num = 4;
			text = "破闪避";
			break;
		case BattleTipType.暴击:
			text = "暴击";
			break;
		case BattleTipType.格挡:
			text = "格挡";
			break;
		case BattleTipType.破格挡:
			num = 2;
			text = "破格挡";
			break;
		}
		Transform obj = UnityEngine.Object.Instantiate(transTips[num]);
		obj.SetParent(transCanvas);
		obj.localPosition = Vector3.up * 120f;
		obj.localScale = Vector3.one;
		obj.localEulerAngles = Vector3.zero;
		obj.GetComponent<Text>().text = text;
		obj.GetComponent<DOTweenAnimation>().DORestart();
		UnityEngine.Object.Destroy(obj.gameObject, 0.5f);
	}

	public Transform GetTransTextTip(BattleTextColorType colorType)
	{
		Transform obj = UnityEngine.Object.Instantiate(transTips[(int)colorType]);
		obj.localScale = Vector3.one;
		obj.localEulerAngles = Vector3.zero;
		return obj;
	}
}
