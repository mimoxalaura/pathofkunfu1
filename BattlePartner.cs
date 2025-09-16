using System;
using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using UnityEngine;

public class BattlePartner : ViewMonoBehaviour
{
	private List<ESkeletonAnimation> myTeamNpcList = new List<ESkeletonAnimation>();

	private Dictionary<ESkeletonAnimation, EnemyItemUI> myPartnerUI = new Dictionary<ESkeletonAnimation, EnemyItemUI>();

	private Dictionary<int, BattlePartnerPosData> dicBattlePartnerPosData;

	private List<Vector3> dicBattlePartnerPos = new List<Vector3>();

	private List<ESkeletonAnimation> noSiwangNpcList = new List<ESkeletonAnimation>();

	private float partnerMoveYMin = -12f;

	private float partnerMoveYMax = -5f;

	private float partnerMoveXMin = -12f;

	private float partnerMoveXMax = -1f;

	private void Start()
	{
	}

	public void InitPartner(List<ESkeletonAnimation> monsters, Transform uITran)
	{
		myTeamNpcList = monsters.Where((ESkeletonAnimation m) => m.battleDataBehaviour.battleData.IsPartner).ToList();
		if (myTeamNpcList.Count == 0)
		{
			return;
		}
		foreach (ESkeletonAnimation myTeamNpc in myTeamNpcList)
		{
			myTeamNpc.gameObject.tag = "Player";
		}
		InitPartnerExcelData();
		InitPartnerData();
	}

	public bool HavePartner()
	{
		return myTeamNpcList.Count > 0;
	}

	public void TestSetPartnerPos()
	{
	}

	private void InitPartnerExcelData()
	{
		dicBattlePartnerPosData = ExcelUtil.GetDictionary<int, BattlePartnerPosData>("BattlePartner", "pos", "A2");
		if (!dicBattlePartnerPosData.ContainsKey(1))
		{
			return;
		}
		List<string> list = dicBattlePartnerPosData[1].c1.Split(";").ToList();
		List<string> list2 = dicBattlePartnerPosData[1].c2.Split(";").ToList();
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < list.Count; i++)
		{
			float.TryParse(list[i], out zero.x);
			float.TryParse(list2[i], out zero.y);
			if (!(zero == Vector3.zero))
			{
				dicBattlePartnerPos.Add(zero);
			}
		}
	}

	private void InitPartnerData()
	{
		TestSetPartnerPos();
	}

	private void InitPartnerUI(Transform uITran)
	{
		int count = myTeamNpcList.Count;
		uITran.SimplePool(count, delegate(Transform item, int index)
		{
			EnemyItemUI component = item.GetComponent<EnemyItemUI>();
			component.hero = myTeamNpcList[index];
			component.SetAvatar(myTeamNpcList[index].battleDataBehaviour.battleData.avatar);
			myPartnerUI.Add(myTeamNpcList[index], component);
		});
	}

	public void ClearPartnerData()
	{
		myTeamNpcList.Clear();
		myPartnerUI.Clear();
		if (dicBattlePartnerPosData != null)
		{
			dicBattlePartnerPosData.Clear();
		}
		noSiwangNpcList.Clear();
	}

	public List<ESkeletonAnimation> CheckPartnerActive()
	{
		noSiwangNpcList = myTeamNpcList.Where((ESkeletonAnimation m) => !m.battleDataBehaviour.IsDead()).ToList();
		return noSiwangNpcList;
	}

	public void RandomPartnerPos()
	{
		CheckPartnerActive();
		List<int> randomNumberList = GamePlaySingleton<WorldEvolutionManager>.Instance.GetRandomNumberList(0, dicBattlePartnerPos.Count, noSiwangNpcList.Count);
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < randomNumberList.Count; i++)
		{
			int index = UnityEngine.Random.Range(0, dicBattlePartnerPos.Count);
			zero = BattleARPG.Instance._hero.transform.position + dicBattlePartnerPos[index];
			zero.x = Math.Clamp(zero.x, partnerMoveXMin, partnerMoveXMax);
			zero.y = Math.Clamp(zero.y, partnerMoveYMin, partnerMoveYMax);
			if (zero == Vector3.zero)
			{
				zero = BattleARPG.Instance._hero.transform.position + Vector3.one;
			}
			noSiwangNpcList[i]._transParent.position = zero;
		}
	}

	private void InitMyPartnerUI()
	{
	}

	public void SetPartnerHp(ESkeletonAnimation Partner, float targetImgFloat)
	{
		if (myPartnerUI.Count != 0 && myPartnerUI.ContainsKey(Partner))
		{
			myPartnerUI[Partner].SetHp(targetImgFloat);
		}
	}

	public void SetPartnerTilI(ESkeletonAnimation Partner, float targetImgFloat)
	{
		if (myPartnerUI.Count != 0 && myPartnerUI.ContainsKey(Partner))
		{
			myPartnerUI[Partner].SetTili(targetImgFloat);
		}
	}

	public void ClosePartnerUI(ESkeletonAnimation Partner)
	{
		if (myTeamNpcList.Count != 0 && myPartnerUI.ContainsKey(Partner))
		{
			myPartnerUI[Partner].ClosePartnerUI();
		}
	}
}
