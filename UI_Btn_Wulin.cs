using System;
using System.Collections.Generic;
using System.Linq;
using IEvent;
using UnityEngine;

public class UI_Btn_Wulin : MonoBehaviour
{
	public GameObject ShowBtn;

	public GameObject HideBtn;

	public GameObject Image1;

	public GameObject Image2;

	public GameObject Red;

	public void Start()
	{
		WorldTime.GetTime(TimeUnit.M);
		EventSystem.Bind<int>(EventName.WorldTimeY, OnWorldTimeYearUpdate1);
		EventSystem.Bind<int>(EventName.WorldTimeM, OnWorldTimeYearUpdate2);
	}

	public void OnWorldTimeYearUpdate1(int delta)
	{
		Debug.LogError("当前年份：" + (int)(Singleton<GDataManager>.Instance.playerData.gameTime / WorldTime.Standard_month + 1));
		WulinModel wulinModel = Singleton<GDataManager>.Instance.playerData.WulinModel;
		if (wulinModel != null)
		{
			wulinModel.StartThisYear = false;
			wulinModel.HasJoin = false;
		}
		if (wulinModel != null && wulinModel.LastBiwuList == null)
		{
			UIExtraManager.Singleton.SetLastBiwuNpcList();
		}
		if (UIExtraManager.Singleton.HasJoin)
		{
			UIExtraManager.Singleton.HasJoin = false;
		}
		else
		{
			UIExtraManager.Singleton.SetLastBiwuNpcList();
		}
	}

	public void OnWorldTimeYearUpdate2(int delta)
	{
		if ((int)(Singleton<GDataManager>.Instance.playerData.gameTime / WorldTime.Standard_month % 12 + 1) > 3)
		{
			WulinModel wulinModel = Singleton<GDataManager>.Instance.playerData.WulinModel;
			if (wulinModel != null)
			{
				wulinModel.StartThisYear = true;
				wulinModel.HasJoin = false;
			}
		}
	}

	public void OnWorldTimeYearUpdate(int delta)
	{
		WulinModel wulinModel = Singleton<GDataManager>.Instance.playerData.WulinModel;
		if (wulinModel == null)
		{
			return;
		}
		if (UIExtraManager.Singleton.HasJoin)
		{
			UIExtraManager.Singleton.HasJoin = false;
		}
		else
		{
			Dictionary<int, int> lastBiwuListRank = wulinModel.LastBiwuListRank;
			List<int> source = lastBiwuListRank.Keys.ToList();
			System.Random rnd = new System.Random();
			source = source.OrderBy((int _) => rnd.Next()).ToList();
			int[] array = new int[16]
			{
				1, 2, 4, 4, 8, 8, 8, 8, 16, 16,
				16, 16, 16, 16, 16, 16
			};
			int num = 0;
			foreach (int item in source)
			{
				lastBiwuListRank[item] = ((num < array.Length) ? array[num++] : 32);
			}
			if (lastBiwuListRank.TryGetValue(9999999, out var value))
			{
				lastBiwuListRank.Remove(9999999);
				lastBiwuListRank[99999] = value;
			}
		}
		UIExtraManager.Singleton.BiwuOpen = delta == 1;
	}

	public void Update()
	{
		bool flag = Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon && Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue;
		ShowBtn.SetActive(flag);
		Image1.SetActive(flag);
		Image2.SetActive(flag);
		Red.SetActive(flag && UIExtraManager.Singleton.GetStartEnable());
	}

	public void OpenWulin(bool open)
	{
		if (!open)
		{
			UIManager.Instance.ShowTipOnlyOne("由于当前参赛人数不足，故暂时无法举办武林大会。");
		}
		else
		{
			UIManager.Instance.OpenUI<UI_WulinReady>();
		}
	}
}
