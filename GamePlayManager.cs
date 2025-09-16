using ECA;
using GProject.Data;
using UnityEngine;
using WorldEvolution.Brothel;

public class GamePlayManager : MonoSingleton<GamePlayManager>
{
	public void OnEnterGame()
	{
		InitAllGamePlayManager();
	}

	public void OnReSetGame()
	{
		MonoBehaviour[] componentsInChildren = GetComponentsInChildren<MonoBehaviour>();
		foreach (MonoBehaviour monoBehaviour in componentsInChildren)
		{
			if (monoBehaviour != this)
			{
				Object.Destroy(monoBehaviour);
			}
		}
	}

	public void InitAllGamePlayManager()
	{
		GamePlaySingleton<RedPointManager>.Instance.Init();
		_ = GamePlaySingleton<SandBoxManager>.Instance;
		_ = GamePlaySingleton<WorldEvolutionManager>.Instance;
		_ = GamePlaySingleton<WorldEvolutionControl>.Instance;
		_ = GamePlaySingleton<GymsManager>.Instance;
		_ = GamePlaySingleton<CaptureManager>.Instance;
		_ = GamePlaySingleton<CaptorsManager>.Instance;
		_ = GamePlaySingleton<BrothelManager>.Instance;
		_ = GamePlaySingleton<NpcFollowManager>.Instance;
		_ = GamePlaySingleton<NpcSpawnManager>.Instance;
		_ = GamePlaySingleton<NpcWageManager>.Instance;
		_ = GamePlaySingleton<NpcScoutManager>.Instance;
		_ = GamePlaySingleton<ShopManager>.Instance;
		_ = GamePlaySingleton<TaskManager>.Instance;
		_ = GamePlaySingleton<MTaskManager>.Instance;
		_ = GamePlaySingleton<GangGroupManager>.Instance;
		if (SteamHelper.HasDLC_deluxe())
		{
			_ = GamePlaySingleton<PetManager>.Instance;
		}
		GamePlaySingleton<GuideManager>.Instance.Init();
		GamePlaySingleton<BattleDungeonManager>.Instance.Init();
		GamePlaySingleton<GangManager>.Instance.Init();
		GamePlaySingleton<EscortAgencyManager>.Instance.Init();
		GamePlaySingleton<PrisonManager>.Instance.Init();
		GamePlaySingleton<StorageBoxManager>.Instance.Init();
		GamePlaySingleton<PassiveSkillManager>.Instance.Init();
		GamePlaySingleton<EffectManager>.Instance.Init();
		GamePlaySingleton<BuffManager>.Instance.Init();
		GamePlaySingleton<SkillPropManager>.Instance.Init();
		GamePlaySingleton<FlyItemPropManager>.Instance.Init();
	}
}
