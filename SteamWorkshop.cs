using System;
using System.Collections.Generic;
using System.Linq;
using IEvent;
using Steamworks;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class SteamWorkshop : MonoSingleton<SteamWorkshop>
{
	private List<PublishedFileId_t> m_allMySubscribeWorkshopItemIds = new List<PublishedFileId_t>();

	public bool b_modContentUpdateAndDownloading;

	public bool b_modContentUpdateAndDownloadFinish;

	public bool b_modContentUpdateAndDownloadOverTime;

	private HashSet<PublishedFileId_t> needDownloadWorkshopItemIds = new HashSet<PublishedFileId_t>();

	private AppId_t myAppId => SteamUtils.GetAppID();

	private EWorkshopFileType defaultEWorkshopFileType => MonoSingleton<SteamEntry>.Instance.defaultEWorkshopFileType;

	public List<PublishedFileId_t> GetAllMySubscribeWorkshopItemIds()
	{
		ReqMySubscribeWorkshopItemIds();
		return m_allMySubscribeWorkshopItemIds;
	}

	private void Start()
	{
		ReqModContentUpdateAndDownload(onInit: true);
	}

	public void ReqModContentUpdateAndDownload(bool onInit)
	{
		if (b_modContentUpdateAndDownloading)
		{
			return;
		}
		b_modContentUpdateAndDownloading = true;
		if (!SteamManager.Initialized)
		{
			OnModContentUpdateAndDownloadFinish();
			return;
		}
		b_modContentUpdateAndDownloadFinish = false;
		b_modContentUpdateAndDownloadOverTime = false;
		ReqMySubscribeWorkshopItemIds();
		if (m_allMySubscribeWorkshopItemIds.Count == 0)
		{
			OnModContentUpdateAndDownloadFinish();
			return;
		}
		foreach (PublishedFileId_t allMySubscribeWorkshopItemId in m_allMySubscribeWorkshopItemIds)
		{
			if (!MonoSingleton<ModActiveManager>.Instance.GetModActiveState(allMySubscribeWorkshopItemId))
			{
				continue;
			}
			SteamUGC.GetItemInstallInfo(allMySubscribeWorkshopItemId, out var _, out var pchFolder, 255u, out var _);
			bool num = FileUtil.IsExistsDirectory(pchFolder);
			bool flag = (SteamUGC.GetItemState(allMySubscribeWorkshopItemId) & 8) != 0;
			if ((!num || flag) && ReqDownloadWorkshopItem(allMySubscribeWorkshopItemId, !onInit))
			{
				needDownloadWorkshopItemIds.Add(allMySubscribeWorkshopItemId);
				if (flag)
				{
					MonoSingleton<ModActiveManager>.Instance.SetDirty();
				}
			}
		}
		if (needDownloadWorkshopItemIds.Count == 0)
		{
			OnModContentUpdateAndDownloadFinish();
		}
		else
		{
			if (onInit)
			{
				return;
			}
			this.DelayDoSomething(120f, delegate
			{
				if (needDownloadWorkshopItemIds.Count != 0)
				{
					b_modContentUpdateAndDownloadOverTime = true;
					MonoSingleton<ModActiveManager>.Instance.SetDirty();
					UIManager.Instance.ShowGetItemAddToList(null, "模组下载超时~", 0L);
				}
			});
		}
	}

	private void OnModContentUpdateAndDownloadFinish()
	{
		b_modContentUpdateAndDownloadFinish = true;
		b_modContentUpdateAndDownloading = false;
	}

	public bool ReqDownloadWorkshopItem(PublishedFileId_t publishedFileId, bool bHighPriority)
	{
		bool result = SteamUGC.DownloadItem(publishedFileId, bHighPriority);
		Callback<DownloadItemResult_t>.Create(OnResDownloadWorkshopItem);
		return result;
	}

	private void OnResDownloadWorkshopItem(DownloadItemResult_t result)
	{
		needDownloadWorkshopItemIds.Remove(result.m_nPublishedFileId);
		if (needDownloadWorkshopItemIds.Count == 0)
		{
			OnModContentUpdateAndDownloadFinish();
		}
	}

	public void ReqCreateWorkshopItem(ModProjShortInfo currModProjInfo)
	{
		SteamAPICall_t hAPICall = SteamUGC.CreateItem(myAppId, defaultEWorkshopFileType);
		CallResult<CreateItemResult_t>.Create(_OnResCreateWorkshopItem).Set(hAPICall);
		void _OnResCreateWorkshopItem(CreateItemResult_t result, bool bIOFailure)
		{
			OnResCreateWorkshopItem(result, bIOFailure, currModProjInfo);
		}
	}

	private void OnResCreateWorkshopItem(CreateItemResult_t result, bool bIOFailure, ModProjShortInfo currModProjInfo)
	{
		if (bIOFailure)
		{
			Debug.LogError("Cannot create workshop item.Error: I/O Failure!");
			return;
		}
		if (result.m_bUserNeedsToAcceptWorkshopLegalAgreement)
		{
			string text = $"steam://url/CommunityFilePage/{result.m_nPublishedFileId}";
			Debug.LogError("Cannot create workshop item. Please accept workshop legal agreement: " + text);
			Application.OpenURL(text);
		}
		if (result.m_eResult != EResult.k_EResultOK)
		{
			string text2 = string.Empty;
			switch (result.m_eResult)
			{
			case EResult.k_EResultInsufficientPrivilege:
				text2 = "Error: Unfortunately, you're banned by the community from uploading to the workshop! Bummer. :(";
				break;
			case EResult.k_EResultTimeout:
				text2 = "Error: Timeout :S";
				break;
			case EResult.k_EResultNotLoggedOn:
				text2 = "Error: You're not logged into Steam!";
				break;
			case EResult.k_EResultBanned:
				text2 = "You don't have permission to upload content to this hub because they have an active VAC or Game ban.";
				break;
			case EResult.k_EResultServiceUnavailable:
				text2 = "The workshop server hosting the content is having issues - please retry.";
				break;
			case EResult.k_EResultInvalidParam:
				text2 = "One of the submission fields contains something not being accepted by that field.";
				break;
			case EResult.k_EResultAccessDenied:
				text2 = "There was a problem trying to save the title and description. Access was denied.";
				break;
			case EResult.k_EResultLimitExceeded:
				text2 = "You have exceeded your Steam Cloud quota. Remove some items and try again.";
				break;
			case EResult.k_EResultFileNotFound:
				text2 = "The uploaded file could not be found.";
				break;
			case EResult.k_EResultDuplicateRequest:
				text2 = "The file was already successfully uploaded. Please refresh.";
				break;
			case EResult.k_EResultDuplicateName:
				text2 = "You already have a Steam Workshop item with that name.";
				break;
			case EResult.k_EResultServiceReadOnly:
				text2 = "Due to a recent password or email change, you are not allowed to upload new content. Usually this restriction will expire in 5 days, but can last up to 30 days if the account has been inactive recently. ";
				break;
			}
			Debug.LogError("Workshop item creation failed: " + text2);
		}
		else
		{
			Debug.Log($"Workshop item created! (https://steamcommunity.com/sharedfiles/filedetails/?id={result.m_nPublishedFileId})");
			currModProjInfo.workshopItemId = result.m_nPublishedFileId;
			currModProjInfo.lastPublishTime = TimeTool.Now();
			EventSystem.Fire(EventName.ModPublish_OnCreateWorkshopItem, result.m_nPublishedFileId);
			ReqUpdateWorkshopItem(currModProjInfo);
		}
	}

	public void ReqUpdateWorkshopItem(ModProjShortInfo currModProjInfo)
	{
		UGCUpdateHandle_t uGCUpdateHandle_t = SteamUGC.StartItemUpdate(myAppId, currModProjInfo.workshopItemId);
		currModProjInfo.currUGCUpdateHandle = uGCUpdateHandle_t;
		SteamUGC.SetItemContent(uGCUpdateHandle_t, currModProjInfo.contentPath);
		if (!string.IsNullOrEmpty(currModProjInfo.previewImagePath))
		{
			SteamUGC.SetItemPreview(uGCUpdateHandle_t, currModProjInfo.previewImagePath);
		}
		SteamUGC.RemoveAllItemKeyValueTags(uGCUpdateHandle_t);
		SteamUGC.AddItemKeyValueTag(uGCUpdateHandle_t, "Author", SteamHelper.m_SteamName);
		SteamUGC.AddItemKeyValueTag(uGCUpdateHandle_t, "tags", currModProjInfo.tags);
		SteamUGC.AddItemKeyValueTag(uGCUpdateHandle_t, "Encrypt", currModProjInfo.encryptPublish ? "true" : "false");
		SteamUGC.SetItemTitle(uGCUpdateHandle_t, currModProjInfo.name);
		SteamUGC.SetItemDescription(uGCUpdateHandle_t, currModProjInfo.desc);
		SteamUGC.SetItemVisibility(uGCUpdateHandle_t, currModProjInfo.privatePublish ? ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPrivate : ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPublic);
		SteamAPICall_t hAPICall = SteamUGC.SubmitItemUpdate(uGCUpdateHandle_t, currModProjInfo.changeNotes);
		CallResult<SubmitItemUpdateResult_t>.Create(_OnResUpdateWorkshopItem).Set(hAPICall);
		void _OnResUpdateWorkshopItem(SubmitItemUpdateResult_t result, bool bIOFailure)
		{
			OnResUpdateWorkshopItem(result, bIOFailure, currModProjInfo);
		}
	}

	private void OnResUpdateWorkshopItem(SubmitItemUpdateResult_t result, bool bIOFailure, ModProjShortInfo currModProjInfo)
	{
		if (bIOFailure)
		{
			Debug.LogError("Error: I/O Failure! :(");
			return;
		}
		currModProjInfo.currUGCUpdateHandle = UGCUpdateHandle_t.Invalid;
		if (result.m_eResult != EResult.k_EResultOK)
		{
			Debug.LogError($"Workshop item update failed: {result.m_eResult}");
			UIManager.Instance.ShowGetItemAddToList(null, "发布失败,无差异需要提交,或网络异常", 0L);
			EventSystem.Fire(EventName.ModPublish_OnUpdateWorkshopItem, result.m_nPublishedFileId, arg2: false);
		}
		else
		{
			string text = $"steam://url/CommunityFilePage/{result.m_nPublishedFileId}";
			Debug.Log("Update Item success! (" + text + ")");
			UIManager.Instance.ShowGetItemAddToList(null, "发布成功", 0L);
			currModProjInfo.lastPublishTime = TimeTool.Now();
			EventSystem.Fire(EventName.ModPublish_OnUpdateWorkshopItem, result.m_nPublishedFileId, arg2: true);
		}
	}

	public UGCQueryHandle_t ReqAllMySubscribeSteamWorkshopItemsDetail()
	{
		if (!SteamManager.Initialized)
		{
			return UGCQueryHandle_t.Invalid;
		}
		AppId_t appID = SteamUtils.GetAppID();
		UGCQueryHandle_t uGCQueryHandle_t = SteamUGC.CreateQueryUserUGCRequest(SteamUser.GetSteamID().GetAccountID(), EUserUGCList.k_EUserUGCList_Subscribed, EUGCMatchingUGCType.k_EUGCMatchingUGCType_Items_ReadyToUse, EUserUGCListSortOrder.k_EUserUGCListSortOrder_VoteScoreDesc, appID, appID, 1u);
		SteamUGC.SetReturnKeyValueTags(uGCQueryHandle_t, bReturnKeyValueTags: true);
		SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(uGCQueryHandle_t);
		CallResult<SteamUGCQueryCompleted_t>.Create(OnResAllMySubscribeSteamWorkshopItemsDetail).Set(hAPICall);
		return uGCQueryHandle_t;
	}

	private void OnResAllMySubscribeSteamWorkshopItemsDetail(SteamUGCQueryCompleted_t response, bool bIOFailure)
	{
		if (response.m_eResult != EResult.k_EResultOK)
		{
			Debug.LogError($"AllMySubscribe query failed: {response.m_eResult}");
			UIManager.Instance.ShowGetItemAddToList(null, "查询订阅列表发生错误，请确保网络通畅", 0L);
			return;
		}
		List<WorkshopItemInfo> list = new List<WorkshopItemInfo>();
		for (uint num = 0u; num < response.m_unNumResultsReturned; num++)
		{
			SteamUGC.GetQueryUGCResult(response.m_handle, num, out var pDetails);
			WorkshopItemInfo item = new WorkshopItemInfo(num, pDetails, response.m_handle);
			list.Add(item);
		}
		list.AddRange(MonoSingleton<ModProjManager>.Instance.GetCurrExportModList());
		list.Sort(delegate(WorkshopItemInfo a, WorkshopItemInfo b)
		{
			if (a == b)
			{
				return 0;
			}
			int modActiveOrder = MonoSingleton<ModActiveManager>.Instance.GetModActiveOrder(a.m_nPublishedFileId);
			int modActiveOrder2 = MonoSingleton<ModActiveManager>.Instance.GetModActiveOrder(b.m_nPublishedFileId);
			return (modActiveOrder > modActiveOrder2) ? 1 : (-1);
		});
		EventSystem.Fire(EventName.ModLocal_OnQueryAllMyWorkshopItemsDetail, list);
	}

	public UGCQueryHandle_t ReqQuerySingleWorkshopItemDetail(ModProjShortInfo info)
	{
		if (!SteamManager.Initialized)
		{
			return UGCQueryHandle_t.Invalid;
		}
		UGCQueryHandle_t uGCQueryHandle_t = SteamUGC.CreateQueryUGCDetailsRequest(new PublishedFileId_t[1] { info.workshopItemId }, 1u);
		SteamUGC.SetReturnKeyValueTags(uGCQueryHandle_t, bReturnKeyValueTags: true);
		SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(uGCQueryHandle_t);
		CallResult<SteamUGCQueryCompleted_t>.Create(OnResQuerySingleWorkshopItemDetail).Set(hAPICall);
		info.currUGCQueryHandle = uGCQueryHandle_t;
		return uGCQueryHandle_t;
	}

	private void OnResQuerySingleWorkshopItemDetail(SteamUGCQueryCompleted_t response, bool bIOFailure)
	{
		if (response.m_eResult != EResult.k_EResultOK)
		{
			Debug.LogError($"Workshop item query failed: {response.m_eResult}");
			SteamUGC.ReleaseQueryUGCRequest(response.m_handle);
		}
		else
		{
			SteamUGC.GetQueryUGCResult(response.m_handle, 0u, out var pDetails);
			OnQuerySingleWorkshopItemDetail(pDetails, response.m_handle);
			SteamUGC.ReleaseQueryUGCRequest(response.m_handle);
		}
	}

	public void ReqQuerySingleWorkshopItemDetail(PublishedFileId_t publishedFileId, UnityAction<SteamUGCDetails_t> callback)
	{
		if (!SteamManager.Initialized)
		{
			return;
		}
		if (SteamHelper.IsExportMod(publishedFileId))
		{
			WorkshopItemInfo exportModInfo = MonoSingleton<ModProjManager>.Instance.GetExportModInfo(publishedFileId);
			if (exportModInfo != null)
			{
				callback?.Invoke(exportModInfo.ugcInfo);
			}
		}
		else
		{
			UGCQueryHandle_t handle = SteamUGC.CreateQueryUGCDetailsRequest(new PublishedFileId_t[1] { publishedFileId }, 1u);
			SteamUGC.SetReturnKeyValueTags(handle, bReturnKeyValueTags: true);
			SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(handle);
			CallResult<SteamUGCQueryCompleted_t>.Create(_OnResQuerySingleWorkshopItemDetail).Set(hAPICall);
		}
		void _OnResQuerySingleWorkshopItemDetail(SteamUGCQueryCompleted_t response, bool bIOFailure)
		{
			if (response.m_eResult != EResult.k_EResultOK)
			{
				Debug.LogError($"Workshop item query failed: {response.m_eResult}");
				SteamUGC.ReleaseQueryUGCRequest(response.m_handle);
			}
			else
			{
				SteamUGC.GetQueryUGCResult(response.m_handle, 0u, out var pDetails);
				SteamUGC.ReleaseQueryUGCRequest(response.m_handle);
				callback?.Invoke(pDetails);
			}
		}
	}

	private void OnQuerySingleWorkshopItemDetail(SteamUGCDetails_t workshopItem, UGCQueryHandle_t m_handle)
	{
		EventSystem.Fire(EventName.ModLocal_OnQuerySingleWorkshopItemDetail, workshopItem, m_handle);
	}

	[Obsolete("这个方法存在问题提，有的id会查询失败")]
	public UGCQueryHandle_t ReqSteamWorkshopItemsDetail(List<PublishedFileId_t> pvecPublishedFileID, UnityAction<List<SteamUGCDetails_t>> callback)
	{
		if (!SteamManager.Initialized)
		{
			return UGCQueryHandle_t.Invalid;
		}
		UGCQueryHandle_t uGCQueryHandle_t = SteamUGC.CreateQueryUGCDetailsRequest(pvecPublishedFileID.ToArray(), (uint)pvecPublishedFileID.Count);
		SteamUGC.SetReturnKeyValueTags(uGCQueryHandle_t, bReturnKeyValueTags: true);
		SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(uGCQueryHandle_t);
		CallResult<SteamUGCQueryCompleted_t>.Create(OnResItemsDetail).Set(hAPICall);
		return uGCQueryHandle_t;
		void OnResItemsDetail(SteamUGCQueryCompleted_t response, bool bIOFailure)
		{
			if (response.m_eResult != EResult.k_EResultOK)
			{
				Debug.LogError($"ReqSteamWorkshopItemsDetail failed: {response.m_eResult}");
				SteamUGC.ReleaseQueryUGCRequest(response.m_handle);
				callback?.Invoke(new List<SteamUGCDetails_t>());
			}
			else
			{
				List<SteamUGCDetails_t> list = new List<SteamUGCDetails_t>();
				for (uint num = 0u; num < response.m_unNumResultsReturned; num++)
				{
					SteamUGC.GetQueryUGCResult(response.m_handle, num, out var pDetails);
					list.Add(pDetails);
				}
				callback?.Invoke(list);
				SteamUGC.ReleaseQueryUGCRequest(response.m_handle);
			}
		}
	}

	public void ReqMySubscribeWorkshopItemIds()
	{
		if (SteamManager.Initialized)
		{
			uint numSubscribedItems = SteamUGC.GetNumSubscribedItems();
			PublishedFileId_t[] array = new PublishedFileId_t[numSubscribedItems];
			if (SteamUGC.GetSubscribedItems(array, numSubscribedItems) != 0)
			{
				m_allMySubscribeWorkshopItemIds = array.ToList();
			}
		}
	}

	public UGCQueryHandle_t ReqMySubscribeSteamWorkshopItemsName(List<PublishedFileId_t> ids, UnityAction<List<string>> callback)
	{
		if (!SteamManager.Initialized)
		{
			return UGCQueryHandle_t.Invalid;
		}
		AppId_t appID = SteamUtils.GetAppID();
		UGCQueryHandle_t uGCQueryHandle_t = SteamUGC.CreateQueryUserUGCRequest(SteamUser.GetSteamID().GetAccountID(), EUserUGCList.k_EUserUGCList_Subscribed, EUGCMatchingUGCType.k_EUGCMatchingUGCType_Items_ReadyToUse, EUserUGCListSortOrder.k_EUserUGCListSortOrder_VoteScoreDesc, appID, appID, 1u);
		SteamUGC.SetReturnKeyValueTags(uGCQueryHandle_t, bReturnKeyValueTags: true);
		SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(uGCQueryHandle_t);
		CallResult<SteamUGCQueryCompleted_t>.Create(OnResItemsDetail).Set(hAPICall);
		return uGCQueryHandle_t;
		void OnResItemsDetail(SteamUGCQueryCompleted_t response, bool bIOFailure)
		{
			if (response.m_eResult != EResult.k_EResultOK)
			{
				Debug.LogError($"ReqMySubscribeSteamWorkshopItemsName  failed: {response.m_eResult}");
				SteamUGC.ReleaseQueryUGCRequest(response.m_handle);
				callback?.Invoke(new List<string>());
			}
			else
			{
				Dictionary<PublishedFileId_t, string> dictionary = new Dictionary<PublishedFileId_t, string>();
				for (uint num = 0u; num < response.m_unNumResultsReturned; num++)
				{
					if (SteamUGC.GetQueryUGCResult(response.m_handle, num, out var pDetails))
					{
						dictionary.Add(pDetails.m_nPublishedFileId, pDetails.m_rgchTitle);
					}
				}
				List<string> list = new List<string>();
				foreach (PublishedFileId_t id in ids)
				{
					if (dictionary.ContainsKey(id))
					{
						list.Add(dictionary[id]);
					}
				}
				callback?.Invoke(list);
			}
		}
	}

	public void ReqSubscribeWorkshopItem(PublishedFileId_t nPublishedFileID)
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUGC.SubscribeItem(nPublishedFileID);
			CallResult<RemoteStorageUpdatePublishedFileResult_t>.Create(OnResSubscribeWorkshopItem).Set(hAPICall);
		}
	}

	private void OnResSubscribeWorkshopItem(RemoteStorageUpdatePublishedFileResult_t result, bool bIOFailure)
	{
		if (result.m_eResult != EResult.k_EResultOK)
		{
			Debug.LogError($"Workshop item ({result.m_nPublishedFileId}) Subscribe failed: {result.m_eResult}");
			return;
		}
		m_allMySubscribeWorkshopItemIds.Add(result.m_nPublishedFileId);
		EventSystem.Fire(EventName.ModLocal_OnSubscribeWorkshopItem, result.m_nPublishedFileId);
	}

	public void ReqUnsubscribeItemWorkshopItem(PublishedFileId_t nPublishedFileID)
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUGC.UnsubscribeItem(nPublishedFileID);
			CallResult<RemoteStorageUnsubscribePublishedFileResult_t>.Create(OnResUnsubscribeItemWorkshopItem).Set(hAPICall);
		}
	}

	private void OnResUnsubscribeItemWorkshopItem(RemoteStorageUnsubscribePublishedFileResult_t result, bool bIOFailure)
	{
		if (result.m_eResult != EResult.k_EResultOK)
		{
			Debug.LogError($"Workshop item ({result.m_nPublishedFileId}) UnsubscribeItem failed: {result.m_eResult}");
			return;
		}
		m_allMySubscribeWorkshopItemIds.Remove(result.m_nPublishedFileId);
		EventSystem.Fire(EventName.ModLocal_OnUnSubscribeWorkshopItem, result.m_nPublishedFileId);
	}

	public static bool IsDLCAvailability(uint id)
	{
		AppId_t appID = new AppId_t(id);
		if (!SteamAPI.Init())
		{
			return false;
		}
		if (SteamApps.BIsSubscribedApp(appID))
		{
			return true;
		}
		return false;
	}
}
