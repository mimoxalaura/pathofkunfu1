using System;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;

[DisallowMultipleComponent]
public class SteamEntry : MonoSingleton<SteamEntry>
{
	[SerializeField]
	public uint MyAppId = 2361680u;

	[SerializeField]
	public uint DLCAppId_deluxe = 3686660u;

	public EWorkshopFileType defaultEWorkshopFileType;

	public bool Publish = true;

	public Sprite previewImageLoadingSprite;

	protected override void Awake()
	{
		if ((object)GetComponent<ModResManager>() == null)
		{
			base.gameObject.AddComponent<ModResManager>();
		}
		if ((object)GetComponent<ModProjManager>() == null)
		{
			base.gameObject.AddComponent<ModProjManager>();
		}
		if ((object)GetComponent<ModActiveManager>() == null)
		{
			base.gameObject.AddComponent<ModActiveManager>();
		}
		if (!Publish)
		{
			return;
		}
		if ((object)GetComponent<SteamManager>() == null)
		{
			base.gameObject.AddComponent<SteamManager>();
		}
		if ((object)GetComponent<SteamChenJiuManager>() == null)
		{
			base.gameObject.AddComponent<SteamChenJiuManager>();
		}
		base.gameObject.AddComponent<SteamWorkshop>();
		string steamName = SteamHelper.m_SteamName;
		LogTool.TLog("steam 用户名：" + steamName);
		string currentBetaName = SteamHelper.GetCurrentBetaName();
		Debug.Log("steam 版本分支：" + (currentBetaName ?? "正式版"));
		string currentGameLanguage = SteamHelper.GetCurrentGameLanguage();
		Debug.Log("steam 语言版本：" + currentGameLanguage);
		DateTime dateTime = DateTimeOffset.FromUnixTimeSeconds((long)SteamHelper.m_PurchaseTime).DateTime;
		Debug.Log($"游戏购买时间：{dateTime:yyyy-MM-dd HH:mm:ss}");
		string text = (SteamHelper.HasDLC_deluxe() ? "是" : "否");
		Debug.Log("是否拥有豪华版DLC：" + text);
		List<PublishedFileId_t> allMySubscribeWorkshopItemIds = MonoSingleton<SteamWorkshop>.Instance.GetAllMySubscribeWorkshopItemIds();
		Debug.Log("steam 订阅创意工坊物品列表：");
		foreach (PublishedFileId_t item in allMySubscribeWorkshopItemIds)
		{
			string arg = (MonoSingleton<ModActiveManager>.Instance.GetModActiveState(item) ? "激活" : "未激活");
			Debug.Log($"{item}（{arg}）");
		}
		List<PublishedFileId_t> currExportModIdList = MonoSingleton<ModProjManager>.Instance.GetCurrExportModIdList();
		Debug.Log($"外部模组数量：{currExportModIdList.Count}");
	}
}
