using IEvent;
using Steamworks;
using UnityEngine;

public class SteamChenJiuManager : MonoBehaviour
{
	private void OnEnable()
	{
		EventSystem.Bind<ChengJiuType>(EventName.OnChengJiu, OnChengJiuOpen);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<ChengJiuType>(EventName.OnChengJiu, OnChengJiuOpen);
	}

	private void OnChengJiuOpen(ChengJiuType type)
	{
		Reach_Achievement(type);
	}

	public void Reach_Achievement(ChengJiuType ach_type)
	{
		Complete_Achievement($"NEW_ACHIEVEMENT_{(int)ach_type}");
	}

	private void Complete_Achievement(string achievementName)
	{
		if (SteamManager.Initialized && SteamUserStats.SetAchievement(achievementName))
		{
			SteamUserStats.StoreStats();
		}
	}
}
