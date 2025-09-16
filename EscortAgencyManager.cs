using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Cysharp.Threading.Tasks;
using GProject;
using GProject.Data;
using IEvent;
using UnityEngine;

public class EscortAgencyManager : GamePlaySingleton<EscortAgencyManager>
{
	public struct PortalInfo
	{
		public Point pos;

		public int targetMapId;

		public Point targetPos;
	}

	private float defaultCartSingleFrameCrossMapSpeed;

	private List<EscortCart> tempList = new List<EscortCart>();

	private Dictionary<int, EscortCartEntity> cartEntityDict = new Dictionary<int, EscortCartEntity>();

	private Dictionary<int, EscortCart> CartDict => Singleton<GDataManager>.Instance.playerData.escortCartDict ?? new Dictionary<int, EscortCart>();

	private Dictionary<int, long> LastGenEscortCartTimeStampDict => Singleton<GDataManager>.Instance.playerData.lastGenEscortCartTimeStampDict ?? new Dictionary<int, long>();

	private Dictionary<int, int> PrestigeDict => Singleton<GDataManager>.Instance.playerData.escortAgencyPrestigeDict ?? new Dictionary<int, int>();

	public Dictionary<int, Dictionary<int, PortalInfo>> PortalInfoDict { get; private set; }

	private Dictionary<int, NPCData> BossDict => Singleton<GDataManager>.Instance.playerData.escortAgencyBossDict ?? new Dictionary<int, NPCData>();

	public bool IsDoingEscortTask
	{
		get
		{
			foreach (KeyValuePair<int, EscortCart> item in CartDict)
			{
				if (item.Value.isDoingEscortTask)
				{
					return true;
				}
			}
			return false;
		}
	}

	private EscortCart GenCart(int agencyId, int mapId)
	{
		Dictionary<int, EscortTaskData> escortTaskDataDict = Singleton<GDataManager>.Instance.escortTaskDataDict;
		int taskId = UnityEngine.Random.Range(1, escortTaskDataDict.Count + 1);
		Dictionary<int, EscortTaskLvData> escortTaskLvDataDict = Singleton<GDataManager>.Instance.escortTaskLvDataDict;
		int taskLvId = UnityEngine.Random.Range(1, escortTaskLvDataDict.Count);
		EscortCart escortCart = new EscortCart();
		escortCart.id = FunTool.GetUniqueID();
		CartDict.Add(escortCart.id, escortCart);
		escortCart.agencyId = agencyId;
		escortCart.taskId = taskId;
		escortCart.taskLvId = taskLvId;
		escortCart.escortNpcData = GenEscortNpcData(escortCart);
		escortCart.CalPath(mapId);
		int index = UnityEngine.Random.Range(0, escortCart.TaskData.endPointList.Count);
		escortCart.endPoint = escortCart.TaskData.endPointList[index];
		return escortCart;
	}

	public NPCData GenEscortNpcData(EscortCart cart)
	{
		NpcTempData npcTempData = new NpcTempData
		{
			sex = UnityEngine.Random.Range(1, 3),
			attribute = cart.TaskLvData.robNpcAttribute,
			map = -1,
			point = new Point(0, 0)
		};
		npcTempData.id = GamePlaySingleton<WorldEvolutionManager>.Instance.GenNpcId(FunTool.GetUniqueID());
		Singleton<GDataManager>.Instance.LoadListNameData();
		(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(npcTempData.sex == 1);
		string text = aRangeName.Item1 + aRangeName.Item2;
		npcTempData.name = text;
		return Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcTempData);
	}

	public EscortCart GetCart(int cartId)
	{
		CartDict.TryGetValue(cartId, out var value);
		return value;
	}

	public void RemoveCart(int cartId)
	{
		CartDict.Remove(cartId);
	}

	private void UpdateCartProgress()
	{
		if (Singleton<GDataManager>.Instance.playerData == null || CartDict.Count == 0 || GameManager.Instance.IsLoadingMap() || BattleARPG.Instance != null)
		{
			return;
		}
		tempList.Clear();
		foreach (KeyValuePair<int, EscortCart> item in CartDict)
		{
			tempList.Add(item.Value);
		}
		foreach (EscortCart temp in tempList)
		{
			cartEntityDict.TryGetValue(temp.id, out var value);
			if (value == null)
			{
				temp.OnUpdateProgress(defaultCartSingleFrameCrossMapSpeed);
				continue;
			}
			if (temp.isDoingEscortTask)
			{
				if (UIManager.Instance.HaveOpenOtherUI())
				{
					if (!value.IsStop)
					{
						value.IsStop = true;
						MapManager.Instance.Player.StopRun();
					}
					continue;
				}
				value.IsStop = false;
			}
			if (!value.IsStop)
			{
				temp.OnUpdateProgress(value.SingleFrameCrossMapSpeed);
			}
		}
	}

	public Dictionary<int, EscortCartEntity> GetAllCartEntity()
	{
		return cartEntityDict;
	}

	public EscortCartEntity GenCartEntity(int cartId)
	{
		EscortCart cart = GetCart(cartId);
		EscortCartEntity component = UnityEngine.Object.Instantiate(MonoSingleton<ResManager>.Instance.GetObjByName("EscortCartEntity"), MapManager.Instance.tran_npcRoot, worldPositionStays: true).GetComponent<EscortCartEntity>();
		cartEntityDict.Add(cart.id, component);
		component.OnCreate(cart);
		return component;
	}

	public EscortCartEntity GetCartEntity(int cartId)
	{
		cartEntityDict.TryGetValue(cartId, out var value);
		return value;
	}

	public EscortCartEntity GetCartEntity(string guid)
	{
		foreach (EscortCartEntity value in cartEntityDict.Values)
		{
			if (value.GetCart().escortNpcData.guid == guid)
			{
				return value;
			}
		}
		return null;
	}

	public void RemoveCartEntity(int cartId)
	{
		if (cartEntityDict.TryGetValue(cartId, out var value))
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value.gameObject);
			}
			cartEntityDict.Remove(cartId);
		}
	}

	public void ClearAllCartEntity()
	{
		foreach (KeyValuePair<int, EscortCartEntity> item in cartEntityDict)
		{
			if ((bool)item.Value)
			{
				UnityEngine.Object.Destroy(item.Value.gameObject);
			}
		}
		cartEntityDict.Clear();
	}

	public EscortCart GetPlayerDoingTaskEscort()
	{
		foreach (KeyValuePair<int, EscortCart> item in CartDict)
		{
			if (item.Value.isDoingEscortTask)
			{
				return item.Value;
			}
		}
		return null;
	}

	public void Init()
	{
		defaultCartSingleFrameCrossMapSpeed = 1f / (1f / Time.fixedDeltaTime * 60f);
		PortalInfoDict = new Dictionary<int, Dictionary<int, PortalInfo>>();
		foreach (KeyValuePair<int, MapConfig> item4 in Singleton<GDataManager>.Instance.dicMapConfig)
		{
			MapConfig value = item4.Value;
			if (string.IsNullOrEmpty(value.EscortCartTransferPoints))
			{
				continue;
			}
			Dictionary<int, PortalInfo> dictionary = new Dictionary<int, PortalInfo>();
			PortalInfoDict.Add(value.地图ID, dictionary);
			foreach (string item5 in value.EscortCartTransferPoints.ToStringList('|'))
			{
				(int, int, int) tuple = item5.ToIntValueTuple3('_');
				int item = tuple.Item1;
				int item2 = tuple.Item2;
				int item3 = tuple.Item3;
				PortalInfo value2 = default(PortalInfo);
				value2.pos = new Point(item2, item3);
				value2.targetMapId = item;
				value2.targetPos = NpcActionUtil.GetTransferPoint(value2.targetMapId, value.地图ID, isEscortCart: true);
				dictionary.Add(value2.targetMapId, value2);
			}
		}
	}

	private void OnEnable()
	{
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeS);
		EventSystem.Bind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeS);
		EventSystem.UnBind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
	}

	private void OnWorldTimeS(int sNum)
	{
		foreach (KeyValuePair<int, EscortAgencyData> item in Singleton<GDataManager>.Instance.escortAgencyDataDict)
		{
			EscortAgencyData value = item.Value;
			long gameTime = Singleton<GDataManager>.Instance.playerData.gameTime;
			if (!LastGenEscortCartTimeStampDict.TryGetValue(value.id, out var value2))
			{
				LastGenEscortCartTimeStampDict[value.id] = gameTime;
			}
			else if (WorldTime.GetTimeAtTime(gameTime - value2, TimeUnit.S) - 1 >= value.escortTaskIntervalTime)
			{
				EscortCart escortCart = GenCart(value.id, value.mapId);
				if (value.mapId == MapManager.Instance.GetCurrMapId())
				{
					GenCartEntity(escortCart.id);
				}
				LastGenEscortCartTimeStampDict[value.id] = gameTime;
			}
		}
	}

	private void OnBeginLoadMap(int mapId, int x, int y)
	{
		ClearAllCartEntity();
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
		if (BossDict.TryGetValue(mapId, out var value))
		{
			NpcEntity npcEntity = value.SetPoint(value.point, value.birthplace, warpEntity: true);
			npcEntity.fixedStandStyle = true;
			npcEntity.SetNpcStandStyle(NpcStandStyle.Stand_Middle);
		}
		try
		{
			foreach (EscortCart item in CartDict.Values.ToList())
			{
				if (item.InMapId == mapId)
				{
					EscortCartEntity escortCartEntity = GetCartEntity(item.id);
					if (escortCartEntity == null)
					{
						escortCartEntity = GenCartEntity(item.id);
					}
					if (item.robNpcData != null)
					{
						escortCartEntity.GenRobNpcEntity(item.robNpcData);
					}
				}
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	private void FixedUpdate()
	{
		UpdateCartProgress();
	}

	public void GenEscortAgency()
	{
		GenNpcData();
	}

	private void GenTouch()
	{
		foreach (KeyValuePair<int, EscortAgencyData> item in Singleton<GDataManager>.Instance.escortAgencyDataDict)
		{
			EscortAgencyData value = item.Value;
			if (string.IsNullOrEmpty(value.newBuildName))
			{
				Debug.LogError($"EscortAgencyData:{value.id} 的newBuildName为空");
				continue;
			}
			Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(value.mapId, value.oldBuildName, show: false);
			Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(value.mapId, value.newBuildName, show: true);
			Point point = FunTool.GetPoint(value.posStr);
			string text = item.Key.ToString();
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("EscortAgencyBoss");
			TsTouchData tsdata = new TsTouchData
			{
				sortingOrder = value.touchSceneOrder,
				touchScenePosX = value.touchScenePos.x,
				touchScenePosY = value.touchScenePos.y
			};
			Singleton<PlayerDataManager>.Instance.AddTouchData(textByKey, value.touchId, AddTouchDataType.AddTouchData_EscortAgency, text, value.mapId, point.X, point.Y, value.touchSceneId, tsdata);
			Debug.Log("已生成镖局，id:" + text);
		}
	}

	private void GenNpcData()
	{
		BossDict.Clear();
		Singleton<GDataManager>.Instance.LoadListNameData();
		foreach (KeyValuePair<int, EscortAgencyData> item in Singleton<GDataManager>.Instance.escortAgencyDataDict)
		{
			EscortAgencyData value = item.Value;
			int sex = UnityEngine.Random.Range(1, 2);
			Point point = FunTool.GetPoint(value.posStr);
			NpcTempData npcTempData = new NpcTempData
			{
				name = Singleton<LanguageManager>.Instance.GetTextByKey("EscortAgencyBoss"),
				sex = sex,
				attribute = 6,
				map = value.mapId,
				point = point
			};
			npcTempData.id = GamePlaySingleton<WorldEvolutionManager>.Instance.GenNpcId(FunTool.GetUniqueID());
			NPCData temporarilyNpcData = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcTempData);
			temporarilyNpcData.dialogTsID = 420;
			BossDict.Add(value.mapId, temporarilyNpcData);
		}
	}

	public void ChangePrestige(int escortAgencyId, int num)
	{
		if (num != 0)
		{
			PrestigeDict.TryGetValue(escortAgencyId, out var value);
			int num2 = value + num;
			PrestigeDict[escortAgencyId] = value;
			EscortAgencyData escortAgencyData = Singleton<GDataManager>.Instance.escortAgencyDataDict[escortAgencyId];
			int num3 = num2 - value;
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Prestige");
			if (num3 > 0)
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"{escortAgencyData.name}{textByKey}+ {num3}", 0L);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"{escortAgencyData.name}{textByKey}- {Math.Abs(num3)}", 0L);
			}
		}
	}

	public async void GetEscortTask(int agencyId)
	{
		EscortCart escortCart = GenCart(agencyId, MapManager.Instance.GetCurrMapId());
		foreach (int mapPath in escortCart.mapPathList)
		{
			if (!Singleton<GDataManager>.Instance.playerData.m_allMapId.Contains(mapPath))
			{
				RemoveCart(escortCart.id);
				MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[mapPath];
				string itemName = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GetEscortTaskFailed"), mapConfig.地图名称);
				UIManager.Instance.ShowGetItem(null, itemName, 0L);
				return;
			}
		}
		escortCart.isDoingEscortTask = true;
		EscortCartEntity entity = GenCartEntity(escortCart.id);
		UIManager.Instance.ShowGetItem(null, Singleton<LanguageManager>.Instance.GetTextByKey("GetEscortTask"), 0L);
		await UniTask.Delay(100);
		entity.PlayerRunToStart();
	}

	public NPCData GenRobNpcData(int targetCartId, Point robNpcPoint)
	{
		EscortCart cart = GetCart(targetCartId);
		NpcTempData npcTempData = new NpcTempData
		{
			sex = UnityEngine.Random.Range(1, 3),
			attribute = cart.TaskLvData.robNpcAttribute,
			map = MapManager.Instance.GetCurrMapId(),
			point = robNpcPoint
		};
		npcTempData.id = GamePlaySingleton<WorldEvolutionManager>.Instance.GenNpcId(FunTool.GetUniqueID());
		Singleton<GDataManager>.Instance.LoadListNameData();
		(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(npcTempData.sex == 1);
		string text = aRangeName.Item1 + aRangeName.Item2;
		npcTempData.name = text;
		return cart.robNpcData = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcTempData);
	}

	public NpcEntity GenRobNpcEntity(NPCData robNpcData)
	{
		MakeNpcData data = new MakeNpcData
		{
			MyData = robNpcData,
			targetTran = MapManager.Instance.tran_npcRoot,
			WeaponType = WeaponType.拳,
			point = robNpcData.point,
			myDirection = MyDirection.Down,
			npcId_createType = "sj_" + robNpcData.id,
			mapId = robNpcData.birthplace
		};
		return Singleton<NpcManager>.Instance.MakeNpcEntity(data);
	}

	public void PlayerRobCart(int cartId)
	{
		EscortCart cart = GetCart(cartId);
		MonsterTeamData monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(cart.TaskLvData.escortMonsterTeamId);
		List<NPCData> npcList = new List<NPCData> { cart.escortNpcData };
		Singleton<NpcManager>.Instance.GoToBattleGeDou(monsterTeamDataById, delegate(bool isWin)
		{
			if (isWin)
			{
				foreach (var item in cart.TaskLvData.itemList)
				{
					Singleton<PlayerDataManager>.Instance.AddItem(item.itemId, item.num, 0, showTip: true, null, null, 0, useTipGetAward: true);
				}
				RemoveCart(cart.id);
				RemoveCartEntity(cart.id);
				ChangePrestige(cart.agencyId, -cart.TaskLvData.robWinValue.escortAgencyPrestige);
				AreaPrestigeHelper.ChangeAreaPrestige(cart.AgencyData.mapId, -cart.TaskLvData.robWinValue.areaPrestige);
				cart.escortNpcData.AddPlayerArrestNum(cart.TaskLvData.robWinValue.arrest);
				ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.EscortCart)
				{
					escortCartTalkData = new EscortCartTalkData(EscortCartTalkData.Type.HandleEscortNpc, cart, cart.agencyId)
				};
				UIManager.Instance.GetUI<UIMain>().m_npcTalk.SetUiData(null, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData);
			}
			else
			{
				GetCartEntity(cart.id).IsStop = false;
			}
		}, jqNpc: false, 0, 0, isNoPartner: false, npcList);
	}

	public void NpcRobCart(int cartId)
	{
		EscortCart cart = GetCart(cartId);
		EscortCartEntity entity = GetCartEntity(cart.id);
		NPCData robNpcData = cart.robNpcData;
		Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(robNpcData, jqNpc: false, delegate(bool isWin)
		{
			if (isWin)
			{
				MapManager.Instance.SetPauseRun();
				ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.EscortCart)
				{
					escortCartTalkData = new EscortCartTalkData(EscortCartTalkData.Type.HandleRobNpc, cart, cart.agencyId)
				};
				UIManager.Instance.GetUI<UIMain>().m_npcTalk.SetUiData(cart.robNpcData, entity.robNpcEntity, isYeWaiBoss: false, captors: false, 0, scriptTalkData);
			}
			else
			{
				MapManager.Instance.ResumeRun();
				MapManager.Instance.Player.StopMove();
				Singleton<NpcManager>.Instance.DeleteNpcEntity(entity.robNpcEntity);
				RemoveCart(cart.id);
				RemoveCartEntity(cart.id);
			}
		}, isDropGear: false);
	}
}
