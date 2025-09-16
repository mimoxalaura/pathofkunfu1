using System.Drawing;
using GProject;
using GProject.Data;
using IEvent;
using UnityEngine;

public class SandBoxManager : GamePlaySingleton<SandBoxManager>
{
	public static string HungerBuffId = "10011";

	private static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	public static bool isSandBoxMode
	{
		get
		{
			if (playerData == null)
			{
				return false;
			}
			return playerData.isSandBoxMode;
		}
	}

	[ContextMenu("刷新配置（测试）", false)]
	private void RefreshAllConfig()
	{
		Singleton<GDataManager>.Instance.LoadSandBoxExcelData();
	}

	private void OnEnable()
	{
		if (isSandBoxMode)
		{
			EventSystem.Bind(EventName.WorldTimeFrame, OnWorldTimeFrameUpdate);
			EventSystem.Bind(EventName.OnCloseLoading, OnCloseLoading);
			EventSystem.Bind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
			EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
			EventSystem.Bind<bool>(EventName.OnEnterGame, OnEnterGame);
		}
	}

	private void OnDisable()
	{
		EventSystem.UnBind(EventName.WorldTimeFrame, OnWorldTimeFrameUpdate);
		EventSystem.UnBind(EventName.OnCloseLoading, OnCloseLoading);
		EventSystem.UnBind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.UnBind<bool>(EventName.OnEnterGame, OnEnterGame);
	}

	private void OnWorldTimeFrameUpdate()
	{
		CheckPlayerFullnessReduce();
		CheckPlayerHungerReduceSp();
	}

	private void OnEnterGame(bool IsFirstEnterGame)
	{
		foreach (SandBoxLight item in Singleton<GDataManager>.Instance.listSandBoxLight)
		{
			if (!string.IsNullOrEmpty(item.light_name))
			{
				if (item.light_control == 1)
				{
					playerData.OpenMapLight(item.map, item.light_name);
				}
				if (item.light_control == 0)
				{
					playerData.CloseMapLight(item.map, item.light_name);
				}
				if (item.light_control == 2)
				{
					playerData.RemoveLightFromContrl(item.map, item.light_name);
				}
			}
		}
	}

	private void OnPlayerSetPos(Point point)
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		foreach (SandBoxTransPos listSandBoxTransPo in Singleton<GDataManager>.Instance.listSandBoxTransPos)
		{
			if (listSandBoxTransPo.map_trigger == currMapId && listSandBoxTransPo.GetTriggerPos() == point)
			{
				GameManager.Instance.GoToMapPos(listSandBoxTransPo.map_target, listSandBoxTransPo.GetTargetPos().X, listSandBoxTransPo.GetTargetPos().Y, null, showLoadingView: true);
			}
		}
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
		foreach (SandBoxPrelayer item in Singleton<GDataManager>.Instance.listSandBoxPrelayer)
		{
			if (item.map == mapId && !string.IsNullOrEmpty(item.prelayer_name))
			{
				Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(mapId, item.prelayer_name, item.dispaly == 1);
			}
		}
	}

	private void OnCloseLoading()
	{
		if (!playerData.isSandBoxModeGuideEnd && !playerData.GuideEquipWeapon)
		{
			UISandBoxNewGuide.OpenView();
		}
	}

	public void OnNewGuideSelectWeapon(WeaponTypeSmall selectWeponType)
	{
		playerData.GuideEquipWeapon = true;
		SandBoxDefaultItem defaultItemData = SandBoxDefaultItem.GetDefaultItemData(selectWeponType);
		if (defaultItemData == null)
		{
			return;
		}
		playerData.AddItem(defaultItemData.weapon, 1L);
		MyEuipData myEuipData = playerData.GetMyEuipData(defaultItemData.weapon);
		playerData.myEuipList[2] = myEuipData;
		playerData.listMyEuipData.Remove(myEuipData);
		foreach (var item in defaultItemData.GetItemList())
		{
			playerData.AddItem(item.id, item.amount);
		}
		playerData.AutoLearnQingji((int)selectWeponType);
		playerData.AutoLearnZhongji((int)selectWeponType);
		foreach (var book in defaultItemData.GetBookList())
		{
			MyItemData myItemData = new MyItemData();
			myItemData.itemId = book.id;
			myItemData.count = 1;
			myItemData._guid = MyItemData.GetItemGuid();
			Singleton<PlayerDataManager>.Instance.UseItem(myItemData);
		}
		UIManager.Instance.ShowUI<UITip>().ShowTip("", Singleton<LanguageManager>.Instance.GetTextByKey("SandBoxBattleGuide"), delegate
		{
			UIManager.Instance.GetUI<UIMain>().ActionBattle(82, OnGuideBattleEnd);
		}, OnAllGuideEnd).SetOKText(Singleton<LanguageManager>.Instance.GetTextByKey("SandBoxBattleGuide_Go"))
			.SetCancelText(Singleton<LanguageManager>.Instance.GetTextByKey("SandBoxBattleGuide_NoGo"));
	}

	private void OnGuideBattleEnd(bool result)
	{
		OnAllGuideEnd();
	}

	private void OnAllGuideEnd()
	{
		playerData.GuideEquipWeapon = true;
		playerData.GuideEquipWuxue = true;
		playerData.isSandBoxModeGuideEnd = true;
	}

	private void CheckPlayerFullnessReduce()
	{
		if (playerData.lastFullnessReduceTime == 0L)
		{
			playerData.lastFullnessReduceTime = WorldTime.CurrTime;
			return;
		}
		(int, int) fullnessReduceConf = NpcActionUtil.worldTimeConfig.GetFullnessReduceConf();
		long num = WorldTime.CurrTime - playerData.lastFullnessReduceTime;
		if (num >= fullnessReduceConf.Item1)
		{
			long num2 = num / fullnessReduceConf.Item1;
			int delta = (int)num2 * -fullnessReduceConf.Item2;
			playerData.AddFullness(delta);
			playerData.lastFullnessReduceTime += num2 * fullnessReduceConf.Item1;
		}
	}

	private void CheckPlayerHungerReduceSp()
	{
		if (!playerData.IsHunger && !WorldTime.IsMeditation)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		if (playerData.IsHunger)
		{
			(int, int) tuple = NpcActionUtil.worldTimeConfig.GethungerReduceSPConf();
			long num3 = (WorldTime.CurrTime - playerData.lastHungerReduceSpTime) / tuple.Item1;
			if (num3 > 0)
			{
				num = (int)num3 * -tuple.Item2;
				playerData.lastHungerReduceSpTime += num3 * tuple.Item1;
			}
		}
		if (WorldTime.IsMeditation)
		{
			long num4 = (WorldTime.CurrTime - WorldTime.lastMeditationAddSpTime) / 120;
			if (num4 > 0)
			{
				num2 = (int)num4 * 2;
				WorldTime.lastMeditationAddSpTime += num4 * 120;
			}
		}
		int num5 = num + num2;
		if (num5 != 0)
		{
			playerData.LessenSP(num5);
		}
	}
}
