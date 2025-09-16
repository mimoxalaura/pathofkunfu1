using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using IEvent;
using Steamworks;
using UnityEngine;

[DisallowMultipleComponent]
public class ModActiveManager : MonoSingleton<ModActiveManager>
{
	public static string MonActiveStateSaveKey = "ModActiveStateDic";

	private Dictionary<PublishedFileId_t, ModActiveInfo> modActiveInfoDic = new Dictionary<PublishedFileId_t, ModActiveInfo>();

	private bool LoadModActiveInfoDicFinish;

	private bool CurrLoadedActiveModDirty = true;

	public bool IsLoadingActiveMods;

	public bool activeAvatarMiniImage;

	private Coroutine co_loadMod;

	private void Start()
	{
		LoadModActiveInfoDic();
		CurrLoadedActiveModDirty = GetAllActiveModInfoList().Count > 0;
		if (co_loadMod != null)
		{
			StopCoroutine(co_loadMod);
		}
		co_loadMod = StartCoroutine(DoActiveModsLoad());
	}

	private void OnEnable()
	{
		EventSystem.Bind<int, int>(EventName.ModLocal_OnActiveOrderUpdate, OnActiveOrderUpdate);
		EventSystem.Bind<PublishedFileId_t>(EventName.ModLocal_OnSubscribeWorkshopItem, OnSubscribeWorkshopItem);
		EventSystem.Bind<PublishedFileId_t>(EventName.ModLocal_OnUnSubscribeWorkshopItem, OnUnSubscribeWorkshopItem);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int, int>(EventName.ModLocal_OnActiveOrderUpdate, OnActiveOrderUpdate);
		EventSystem.UnBind<PublishedFileId_t>(EventName.ModLocal_OnSubscribeWorkshopItem, OnSubscribeWorkshopItem);
		EventSystem.UnBind<PublishedFileId_t>(EventName.ModLocal_OnUnSubscribeWorkshopItem, OnUnSubscribeWorkshopItem);
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus && LoadModActiveInfoDicFinish)
		{
			CheckModActiveInfoDic();
		}
	}

	public void InitNewPlayerActiveModInfos(PlayerData playerData)
	{
		try
		{
			playerData.activeModList = new List<PlayerActiveModInfo>();
			PlayerActiveModInfo currMainTaskActiveInfo = null;
			Mod_Task mainTaskMod = null;
			List<PublishedFileId_t> list = (from d in GetAllActiveModInfoList()
				where !d.isDebugMod
				select d.publishedFileId).ToList();
			if (list.Count == 0)
			{
				AddDebuggingMod();
			}
			else
			{
				mainTaskMod = Mod_Task.CurrActiveMainTaskMod;
				for (int num = 0; num < list.Count; num++)
				{
					PlayerActiveModInfo info = new PlayerActiveModInfo();
					info.publishedFileId = list[num];
					info.name = list[num].ToString();
					MonoSingleton<SteamWorkshop>.Instance.ReqQuerySingleWorkshopItemDetail(list[num], delegate(SteamUGCDetails_t detail)
					{
						info.name = detail.m_rgchTitle;
					});
					if (mainTaskMod != null)
					{
						IModable activeTypeMod = GetActiveTypeMod(info.publishedFileId, ModType.Task);
						if (activeTypeMod != null && activeTypeMod.guid != null && mainTaskMod.guid == activeTypeMod.guid)
						{
							if (currMainTaskActiveInfo != null)
							{
								currMainTaskActiveInfo.isMainTaskMod = false;
							}
							info.isMainTaskMod = true;
							currMainTaskActiveInfo = info;
						}
					}
					playerData.activeModList.Add(info);
				}
				AddDebuggingMod();
			}
			playerData.InitPlayerMTaskModData(mainTaskMod);
			void AddDebuggingMod()
			{
				if (ModProjManager.IsDebugging)
				{
					PlayerActiveModInfo playerActiveModInfo = new PlayerActiveModInfo
					{
						publishedFileId = PublishedFileId_t.Invalid,
						name = ModProjManager.currDebugModProj.name
					};
					if (mainTaskMod == null && ModProjManager.currDebugModProj.HasMod(ModType.Task))
					{
						if (currMainTaskActiveInfo != null)
						{
							currMainTaskActiveInfo.isMainTaskMod = false;
						}
						playerActiveModInfo.isMainTaskMod = true;
						currMainTaskActiveInfo = playerActiveModInfo;
						mainTaskMod = ModProjManager.currDebugModProj.GetMod(ModType.Task) as Mod_Task;
					}
					playerData.activeModList.Add(playerActiveModInfo);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("记录新号用到的mod列表出现错误：" + ex.Message);
		}
	}

	public string GetPlayerAvtiveModDesc(List<PlayerActiveModInfo> modList)
	{
		if (modList == null || modList.Count == 0)
		{
			return "未使用任何模组";
		}
		string text = string.Empty;
		bool flag = false;
		for (int num = modList.Count - 1; num >= 0; num--)
		{
			PlayerActiveModInfo playerActiveModInfo = modList[num];
			string text2 = (playerActiveModInfo.isMainTaskMod ? "<color=#FF9B00>【任务生效】</color>" : string.Empty);
			if (playerActiveModInfo.publishedFileId == PublishedFileId_t.Invalid)
			{
				flag = true;
				text = text + "<color=#FF003A>【测试模组：" + playerActiveModInfo.name + "】</color>" + text2 + "\n ";
			}
			else
			{
				bool modActiveState = GetModActiveState(playerActiveModInfo.publishedFileId);
				string text3 = (modActiveState ? "当前激活" : "当前未激活或未订阅");
				string text4 = (modActiveState ? "#00B01A" : "#FF003A");
				text += $"(ID:{playerActiveModInfo.publishedFileId}) {playerActiveModInfo.name}<color={text4}>【{text3}】</color>{text2}\n";
			}
		}
		if (flag)
		{
			text = "注意：该存档使用了<color=#FF003A>测试模组！</color>\n " + text;
		}
		return text;
	}

	public bool CheckPlayerAvtiveModMatch(List<PlayerActiveModInfo> playerList, out string matchDesc)
	{
		matchDesc = "该存档使用模组与当前生效的模组不匹配，这可能<color=#FF003A>导致游戏异常或者存档损坏！</color>可前往本地模组界面进行检查和调整。";
		if (ModProjManager.IsDebugging)
		{
			matchDesc = "<color=#FF003A>当前处于模组测试模式，读取存档可能会对其造成破坏！</color>建议创建新档或使用存档副本进行测试。";
			return false;
		}
		List<ModActiveInfo> allActiveModInfoList = GetAllActiveModInfoList();
		if ((playerList == null || playerList.Count == 0) && allActiveModInfoList.Count == 0)
		{
			return true;
		}
		if (allActiveModInfoList.Count != playerList.Count)
		{
			return false;
		}
		for (int i = 0; i < allActiveModInfoList.Count; i++)
		{
			if (allActiveModInfoList[i].publishedFileId != playerList[i].publishedFileId)
			{
				return false;
			}
		}
		return true;
	}

	public void SetDirty()
	{
		StopLoadActiveMods();
		ReleaseActiveMods();
		CurrLoadedActiveModDirty = true;
	}

	public bool IsDirty()
	{
		return CurrLoadedActiveModDirty;
	}

	public bool CheckActiveModsLoad()
	{
		if (IsDirty())
		{
			if (!IsLoadingActiveMods)
			{
				if (co_loadMod != null)
				{
					StopCoroutine(co_loadMod);
				}
				co_loadMod = StartCoroutine(DoActiveModsLoad());
				return false;
			}
			UIManager.Instance.ShowGetItemAddToList(null, "当前生效模组正在加载中……", 0L);
			return false;
		}
		return true;
	}

	public void StopLoadActiveMods()
	{
		UIModLoading.CloseView();
		if (co_loadMod != null)
		{
			StopCoroutine(co_loadMod);
		}
		co_loadMod = null;
		CurrLoadedActiveModDirty = false;
		IsLoadingActiveMods = false;
	}

	public IEnumerator DoActiveModsLoad()
	{
		if (!IsDirty())
		{
			yield break;
		}
		IsLoadingActiveMods = true;
		UIModLoading.OpenView();
		yield return null;
		if (SteamManager.Initialized)
		{
			Debug.Log("~~~检查生效Mod更新并下载");
			MonoSingleton<SteamWorkshop>.Instance.ReqModContentUpdateAndDownload(onInit: false);
			yield return new WaitForSeconds(1f);
			while (!MonoSingleton<SteamWorkshop>.Instance.b_modContentUpdateAndDownloadFinish)
			{
				if (MonoSingleton<SteamWorkshop>.Instance.b_modContentUpdateAndDownloadOverTime)
				{
					yield break;
				}
				yield return null;
			}
		}
		while (!Singleton<GDataManager>.Instance.IsDataLoadOver())
		{
			yield return null;
		}
		Debug.Log("~~~开始加载生效Mod");
		MonoSingleton<ModResManager>.Instance.ClearModRes();
		foreach (ModActiveInfo allActiveModInfo in GetAllActiveModInfoList())
		{
			try
			{
				if (!allActiveModInfo.IsModProjDebug())
				{
					allActiveModInfo.LoadModables();
				}
			}
			catch (Exception ex)
			{
				string text = $"error模组生效时出错, 出错的steam 物品id:{allActiveModInfo.publishedFileId}";
				Debug.LogError(text + ex.Message);
				UIManager.Instance.ShowGetItemAddToList(null, text, 0L);
			}
		}
		if (activeAvatarMiniImage)
		{
			yield return MonoSingleton<ModResManager>.Instance.GenModAvatarPacker();
		}
		Debug.Log("~~~结束加载生效Mod");
		yield return new WaitForSeconds(1f);
		CurrLoadedActiveModDirty = false;
		IsLoadingActiveMods = false;
		UIModLoading.CloseView();
		UIManager.Instance.ShowGetItemAddToList(null, "生效模组加载完毕~", 0L);
	}

	public void ReleaseActiveMods()
	{
		foreach (ModActiveInfo allActiveModInfo in GetAllActiveModInfoList())
		{
			allActiveModInfo.ReleaseModables();
		}
	}

	public List<ModActiveInfo> GetAllActiveModInfoList()
	{
		List<ModActiveInfo> list = new List<ModActiveInfo>();
		foreach (ModActiveInfo value in modActiveInfoDic.Values)
		{
			if ((SteamManager.Initialized || value.IsExportMod) && value.isActive)
			{
				list.Add(value);
			}
		}
		list.Sort(delegate(ModActiveInfo a, ModActiveInfo b)
		{
			if (a == b)
			{
				return 0;
			}
			return (a.order < b.order) ? 1 : (-1);
		});
		if (ModProjManager.IsDebugging)
		{
			ModActiveInfo modActiveInfo = new ModActiveInfo();
			modActiveInfo.publishedFileId = ModProjManager.currDebugModProj.workshopItemId;
			modActiveInfo.modables = ModProjManager.currDebugModProj.modables;
			modActiveInfo.isActive = true;
			modActiveInfo.m_rtimeUpdated = ModProjManager.currDebugModProj.lastEditorTime;
			modActiveInfo.isDebugMod = true;
			list.Add(modActiveInfo);
		}
		return list;
	}

	public bool GetModActiveState(PublishedFileId_t publishedFileId)
	{
		if (modActiveInfoDic.TryGetValue(publishedFileId, out var value))
		{
			return value.isActive;
		}
		return false;
	}

	public void SetModActiveState(PublishedFileId_t publishedFileId, bool state)
	{
		if (!modActiveInfoDic.TryGetValue(publishedFileId, out var value))
		{
			Debug.LogError("MOD生效状态记录数据异常:漏记");
			value = AddModActiveInfo(publishedFileId);
		}
		SetDirty();
		value.isActive = state;
		SaveModActiveInfoDic();
	}

	public int GetModActiveOrder(PublishedFileId_t publishedFileId)
	{
		if (modActiveInfoDic.TryGetValue(publishedFileId, out var value))
		{
			return value.order;
		}
		return modActiveInfoDic.Count;
	}

	private void OnActiveOrderUpdate(int order_old, int order_new)
	{
		if (order_new == order_old)
		{
			return;
		}
		ModActiveInfo modActiveInfo = null;
		foreach (ModActiveInfo value in modActiveInfoDic.Values)
		{
			if (value.order == order_old)
			{
				modActiveInfo = value;
			}
			if (order_new > order_old && value.order > order_old && value.order <= order_new)
			{
				value.order--;
			}
			if (order_new < order_old && value.order >= order_new && value.order < order_old)
			{
				value.order++;
			}
		}
		modActiveInfo.order = order_new;
		SetDirty();
		SaveModActiveInfoDic();
	}

	public bool IsActiveHasModType(PublishedFileId_t publishedFileId, ModType modType)
	{
		if (modActiveInfoDic.TryGetValue(publishedFileId, out var value))
		{
			return value.HasMod(modType);
		}
		return false;
	}

	public IModable GetActiveTypeMod(PublishedFileId_t publishedFileId, ModType modType)
	{
		if (modActiveInfoDic.TryGetValue(publishedFileId, out var value))
		{
			return value.GetMod(modType);
		}
		return null;
	}

	public void OnSubscribeWorkshopItem(PublishedFileId_t publishedFileId)
	{
		if (modActiveInfoDic.TryGetValue(publishedFileId, out var _))
		{
			Debug.LogError("MOD生效状态记录数据异常:多记");
		}
		AddModActiveInfo(publishedFileId);
		SaveModActiveInfoDic();
	}

	public void OnUnSubscribeWorkshopItem(PublishedFileId_t publishedFileId)
	{
		if (modActiveInfoDic.TryGetValue(publishedFileId, out var value))
		{
			RemoveModActiveInfo(value);
			SaveModActiveInfoDic();
		}
	}

	private ModActiveInfo AddModActiveInfo(PublishedFileId_t publishedFileId)
	{
		ModActiveInfo modActiveInfo = new ModActiveInfo();
		modActiveInfo.publishedFileId = publishedFileId;
		modActiveInfo.isActive = false;
		modActiveInfo.order = 0;
		foreach (ModActiveInfo value in modActiveInfoDic.Values)
		{
			value.order++;
		}
		modActiveInfoDic.TryAdd(publishedFileId, modActiveInfo);
		return modActiveInfo;
	}

	private void RemoveModActiveInfo(ModActiveInfo info)
	{
		modActiveInfoDic.Remove(info.publishedFileId);
		foreach (ModActiveInfo value in modActiveInfoDic.Values)
		{
			if (value.order > info.order)
			{
				value.order--;
			}
		}
		if (info.isActive)
		{
			SetDirty();
		}
	}

	private void CheckModActiveInfoDic()
	{
		if (!SteamManager.Initialized)
		{
			return;
		}
		bool flag = false;
		List<PublishedFileId_t> allMySubscribeWorkshopItemIds = MonoSingleton<SteamWorkshop>.Instance.GetAllMySubscribeWorkshopItemIds();
		allMySubscribeWorkshopItemIds.AddRange(MonoSingleton<ModProjManager>.Instance.GetCurrExportModIdList());
		List<PublishedFileId_t> list = new List<PublishedFileId_t>();
		foreach (ModActiveInfo value2 in modActiveInfoDic.Values)
		{
			if (!allMySubscribeWorkshopItemIds.Contains(value2.publishedFileId))
			{
				flag = true;
				list.Add(value2.publishedFileId);
			}
		}
		foreach (PublishedFileId_t item in list)
		{
			RemoveModActiveInfo(modActiveInfoDic[item]);
		}
		foreach (PublishedFileId_t item2 in allMySubscribeWorkshopItemIds)
		{
			if (!modActiveInfoDic.TryGetValue(item2, out var _))
			{
				flag = true;
				AddModActiveInfo(item2);
			}
		}
		int num = 0;
		foreach (ModActiveInfo item3 in modActiveInfoDic.OrderBy(delegate(KeyValuePair<PublishedFileId_t, ModActiveInfo> pair)
		{
			KeyValuePair<PublishedFileId_t, ModActiveInfo> keyValuePair = pair;
			return keyValuePair.Value.order;
		}).Select(delegate(KeyValuePair<PublishedFileId_t, ModActiveInfo> pair)
		{
			KeyValuePair<PublishedFileId_t, ModActiveInfo> keyValuePair = pair;
			return keyValuePair.Value;
		}).ToList())
		{
			item3.order = num++;
		}
		if (flag)
		{
			SaveModActiveInfoDic();
		}
	}

	public void LoadModActiveInfoDic()
	{
		modActiveInfoDic = Singleton<PersistentManager>.Instance.LoadFromJson<Dictionary<PublishedFileId_t, ModActiveInfo>>(MonActiveStateSaveKey);
		if (modActiveInfoDic == null)
		{
			modActiveInfoDic = new Dictionary<PublishedFileId_t, ModActiveInfo>();
		}
		else
		{
			CheckModActiveInfoDic();
		}
		LoadModActiveInfoDicFinish = true;
	}

	public void SaveModActiveInfoDic()
	{
		Singleton<PersistentManager>.Instance.SaveToJson(modActiveInfoDic, MonActiveStateSaveKey);
	}
}
