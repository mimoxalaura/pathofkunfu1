using Steamworks;
using UnityEngine;

public class WorkshopItemInfo
{
	public const string workshopItemUrl = "steam://url/CommunityFilePage/{0}";

	public SteamUGCDetails_t ugcInfo;

	public UGCQueryHandle_t ugcHandle;

	public uint index;

	public bool isExportMod;

	public string exportModPath;

	public ModProjShortInfo projInfo;

	public PublishedFileId_t m_nPublishedFileId => ugcInfo.m_nPublishedFileId;

	public string m_rgchTitle => ugcInfo.m_rgchTitle;

	public string m_rgchDescription => ugcInfo.m_rgchDescription;

	public string m_sTotalFilesSize => SteamHelper.FormatBytes(ugcInfo.m_ulTotalFilesSize);

	public bool IsMyCreate => ugcInfo.m_ulSteamIDOwner == SteamHelper.m_SteamID;

	public bool IsMySubscribe => MonoSingleton<SteamWorkshop>.Instance.GetAllMySubscribeWorkshopItemIds().Contains(m_nPublishedFileId);

	public WorkshopItemInfo()
	{
	}

	public WorkshopItemInfo(uint index, SteamUGCDetails_t ugcInfo, UGCQueryHandle_t ugcHandle)
	{
		this.index = index;
		this.ugcInfo = ugcInfo;
		this.ugcHandle = ugcHandle;
	}

	public WorkshopItemInfo(ModProjShortInfo projInfo)
	{
		isExportMod = true;
		SteamUGCDetails_t steamUGCDetails_t = new SteamUGCDetails_t
		{
			m_nPublishedFileId = projInfo.exportModId,
			m_rgchDescription = projInfo.desc,
			m_ulSteamIDOwner = projInfo.authorId,
			m_rtimeUpdated = (uint)projInfo.lastEditorTime,
			m_ulTotalFilesSize = projInfo.exportModSize,
			m_eResult = EResult.k_EResultOK,
			m_rgchTitle = projInfo.name
		};
		index = 9999u;
		ugcInfo = steamUGCDetails_t;
		ugcHandle = UGCQueryHandle_t.Invalid;
		this.projInfo = projInfo;
	}

	public string GetPreviewImageUrl()
	{
		if (isExportMod)
		{
			return MonoSingleton<ModProjManager>.Instance.GetExportModPath(m_nPublishedFileId) + "/" + projInfo.previewImageName;
		}
		SteamUGC.GetQueryUGCPreviewURL(ugcHandle, index, out var pchURL, 255u);
		return pchURL;
	}

	public string GetKeyValueTag(string key)
	{
		if (isExportMod)
		{
			if (!(key == "Author"))
			{
				if (key == "tags")
				{
					return projInfo.tags;
				}
				return string.Empty;
			}
			return projInfo.authorName;
		}
		if (!SteamUGC.GetQueryUGCKeyValueTag(ugcHandle, index, key, out var pchValue, 260u))
		{
			Debug.LogError("workshopItem GetKeyValueTag error: " + key);
		}
		return pchValue;
	}

	public bool IsModActive()
	{
		return MonoSingleton<ModActiveManager>.Instance.GetModActiveState(m_nPublishedFileId);
	}

	public void SetModActiveState(bool state)
	{
		MonoSingleton<ModActiveManager>.Instance.SetModActiveState(m_nPublishedFileId, state);
	}

	public string GetSteamUrl()
	{
		if (isExportMod)
		{
			return string.Empty;
		}
		return $"steam://url/CommunityFilePage/{m_nPublishedFileId}";
	}

	public void GoToSteamPage()
	{
		if (!isExportMod)
		{
			Application.OpenURL(GetSteamUrl());
		}
	}
}
