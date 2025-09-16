using System.Drawing;
using IEvent;
using UnityEngine;

public class PetManager : GamePlaySingleton<PetManager>
{
	private PetEntity petEntity;

	private static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	private Role playerEntity => MapManager.Instance.Player;

	[ContextMenu("刷新配置（测试）", false)]
	private void RefreshAllConfig()
	{
		Singleton<GDataManager>.Instance.LoadSandBoxExcelData();
	}

	public PetEntity GetPetEntity()
	{
		return petEntity;
	}

	private void CreatPetEntity()
	{
		if (petEntity != null)
		{
			return;
		}
		GameObject objByName = MonoSingleton<ResManager>.Instance.GetObjByName("Pet_dog");
		if (!(objByName == null))
		{
			GameObject gameObject = Object.Instantiate(objByName, MapManager.Instance.tran_npcRoot);
			petEntity = gameObject.GetComponent<PetEntity>();
			if (playerEntity != null)
			{
				petEntity.transform.position = playerEntity._transform.position;
			}
		}
	}

	private void OnEnable()
	{
		EventSystem.Bind(EventName.WorldTimeFrame, OnWorldTimeFrameUpdate);
		EventSystem.Bind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		EventSystem.Bind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.Bind<bool>(EventName.OnEnterGame, OnEnterGame);
	}

	private void OnDisable()
	{
		EventSystem.UnBind(EventName.WorldTimeFrame, OnWorldTimeFrameUpdate);
		EventSystem.UnBind<Point>(EventName.OnPlayerSetPos, OnPlayerSetPos);
		EventSystem.UnBind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.UnBind<bool>(EventName.OnEnterGame, OnEnterGame);
	}

	private void OnWorldTimeFrameUpdate()
	{
	}

	private void OnEnterGame(bool IsFirstEnterGame)
	{
	}

	private void OnPlayerSetPos(Point point)
	{
		MapManager.Instance.GetCurrMapId();
		petEntity?.OnPlayerSetPos(point);
	}

	private void OnBeginLoadMap(int mapId, int x, int y)
	{
		petEntity?.OnBeginLoadMap();
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
		CreatPetEntity();
		petEntity?.OnEndLoadMap();
	}
}
