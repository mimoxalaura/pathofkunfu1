using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ActionFrame.Runtime;
using BattleScene;
using BehaviorDesigner.Runtime;
using Cinemachine;
using Cysharp.Threading.Tasks;
using ECA;
using GProject;
using GProject.Data;
using IEvent;
using Loxodon.Framework.Bundles;
using PolyNav;
using UnityEngine;
using UnityEngine.UI;

public class BattleDungeon
{
	private enum TouchBornCondition
	{
		None,
		AllEnemyDead
	}

	private static Vector3[] posList = new Vector3[6]
	{
		new Vector3(1f, 0f),
		new Vector3(0.5f, 0.5f),
		new Vector3(0.5f, -0.5f),
		new Vector3(-1f, 0f),
		new Vector3(-0.5f, 0.5f),
		new Vector3(-0.5f, -0.5f)
	};

	private const string defaultBattleScenePath = "resgame/changjing/zdcj01_nongjiacunyuan/zdcj01_nongjiacunyuan.prefab";

	private static List<Renderer> cachedRenderers = new List<Renderer>();

	private static WaitForSeconds wait1S = new WaitForSeconds(1f);

	private BattleDungeonInitParams initParams;

	private bool isInit;

	private BattleDungeonAssetManager assetManager = new BattleDungeonAssetManager();

	private MapPortData? mapPortData;

	private UIDungeonMinimap uiMinimap;

	private UIPracticeRoom uiPracticeRoom;

	private GameObject touchTemplate;

	public BattleDungeonRuntimeData DungeonRuntimeData { get; } = new BattleDungeonRuntimeData();

	public UIComboCounter UiComboCounter { get; private set; }

	private void HandleTest()
	{
		BattleData battleData = DungeonRuntimeData.battleDataList[0];
		if (GamePlaySingleton<BattleDungeonManager>.Instance.testSkillIdList != null)
		{
			List<int?> testSkillIdList = GamePlaySingleton<BattleDungeonManager>.Instance.testSkillIdList;
			if (testSkillIdList[0] != 0)
			{
				battleData.cw_1 = testSkillIdList[0].ToString();
			}
			if (testSkillIdList[1] != 0)
			{
				battleData.cw_2 = testSkillIdList[1].ToString();
			}
			if (testSkillIdList[2] != 0)
			{
				battleData.cw_3 = testSkillIdList[2].ToString();
			}
			if (testSkillIdList[3] != 0)
			{
				battleData.cw_4 = testSkillIdList[3].ToString();
			}
			if (testSkillIdList[4] != 0)
			{
				battleData.cw_5 = testSkillIdList[4].ToString();
			}
			if (testSkillIdList[5] != 0)
			{
				battleData.cw_r = testSkillIdList[5].ToString();
			}
			if (testSkillIdList[6] != 0)
			{
				battleData.cw_f = testSkillIdList[6].ToString();
			}
			battleData.SetSkillList(battleData.cw_1, battleData.cw_2, battleData.cw_3, battleData.cw_4, battleData.cw_5, battleData.cw_r, battleData.cw_f, "", "");
			GamePlaySingleton<BattleDungeonManager>.Instance.testSkillIdList = null;
		}
	}

	private void SetActorHeadLightMat(ESkeletonAnimation actor)
	{
		BattleAvatarControl component = actor.transform.parent.GetComponent<BattleAvatarControl>();
		if (!(component == null))
		{
			Image[] componentsInChildren = component.GetFightMale().GetComponentsInChildren<Image>();
			Material mapLightMaterial = MonoSingleton<ResManager>.Instance.GetMapLightMaterial();
			Image[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material = mapLightMaterial;
			}
		}
	}

	private void InitPlayer()
	{
		HandleTest();
		BattleGroupData battleGroup = DungeonRuntimeData.battleGroup;
		BattleData battleData = DungeonRuntimeData.battleDataList[0];
		(Transform, Transform, Transform, Transform) playerTemplates = BattleARPG.Instance.GetPlayerTemplates();
		var (transform, _, _, _) = playerTemplates;
		Debug.Log(battleData.武学Id);
		if (battleData.WeaponType >= 11)
		{
			transform = ((battleData.sex == 1) ? playerTemplates.Item3 : playerTemplates.Item4);
		}
		else if (battleData.sex != 1)
		{
			transform = playerTemplates.Item2;
		}
		BattleARPG.Instance.SetTransPlayer(transform);
		ESkeletonAnimation eSkeletonAnimation = BattleARPG.Instance.InitHero();
		DungeonRuntimeData.player = eSkeletonAnimation;
		eSkeletonAnimation.battleDataBehaviour = eSkeletonAnimation.GetComponent<BattleDataBehaviour>();
		battleData.SetIsPlayer(_isPlayer: true);
		eSkeletonAnimation.battleDataBehaviour.battleData = battleData;
		eSkeletonAnimation.battleDataBehaviour.battleDataTemp = (BattleData)battleData.Clone();
		eSkeletonAnimation.battleDataBehaviour.SetInfo();
		WuqiTypeData wuqiTypeData = Singleton<GDataManager>.Instance.GetWuqiTypeData(battleData.WeaponType);
		if (wuqiTypeData != null)
		{
			eSkeletonAnimation.defaultStateName = wuqiTypeData.DefatultState;
		}
		else
		{
			eSkeletonAnimation.defaultStateName = battleData.DefatultState;
		}
		if (battleGroup != null && battleGroup.playerPos != null)
		{
			transform.localPosition = battleGroup.playerPos[0];
		}
		else
		{
			Vector3 localPos = battleData.LocalPos;
			Rect curRoomOpenAreaRect = GetCurRoomOpenAreaRect();
			float num = 1f;
			localPos.x = Mathf.Clamp(localPos.x, curRoomOpenAreaRect.xMin + num, curRoomOpenAreaRect.xMax - num);
			localPos.y = Mathf.Clamp(localPos.y, curRoomOpenAreaRect.yMin + num, curRoomOpenAreaRect.yMax - num);
			transform.localPosition = localPos;
		}
		Transform transHearthBar = BattleARPG.Instance.GetTransHearthBar();
		if (battleData.nameShow != null && transHearthBar != null)
		{
			eSkeletonAnimation.AddTransformHP(UnityEngine.Object.Instantiate(transHearthBar));
			eSkeletonAnimation.SetName(battleData.nameShow);
		}
		BattleAvatarControl component = transform.GetComponent<BattleAvatarControl>();
		if (component != null)
		{
			if (battleData.SkinName != null)
			{
				component.SetSkinName(battleData.SkinName);
			}
			if (Singleton<PlayerDataManager>.Instance.GetHuaFaIsOpenWqPiHui())
			{
				string huaFaPiHuiName = Singleton<PlayerDataManager>.Instance.GetHuaFaPiHuiName(battleData.WeaponType, battleData.WeaponName);
				if (!string.IsNullOrWhiteSpace(huaFaPiHuiName))
				{
					component.SetWeaponName(huaFaPiHuiName);
				}
			}
			else if (!string.IsNullOrWhiteSpace(battleData.WeaponName))
			{
				component.SetWeaponName(battleData.WeaponName);
			}
			BattleARPG.Instance.GetRoleAvatar(0).SetData(Singleton<GDataManager>.Instance.playerData.avatarData, RoleAvatarShowStrle.HeadFrame_1);
		}
		transform.gameObject.SetActive(value: true);
		GlobalVariables.Instance.SetVariableValue("transPlayer", transform);
		BattleARPG.Instance.UpdateUI(eSkeletonAnimation);
		DungeonRuntimeData.actors.Clear();
		DungeonRuntimeData.actors.Add(eSkeletonAnimation);
		eSkeletonAnimation.indexId = DungeonRuntimeData.actors.Count;
		BattleARPG.Instance.InitBuffManager();
		try
		{
			if (eSkeletonAnimation.IsPlayer)
			{
				if (Singleton<GDataManager>.Instance.playerData.m_allOnSkillList != null)
				{
					string cw_ = eSkeletonAnimation.battleDataBehaviour.battleData.cw_1;
					string cw_2 = eSkeletonAnimation.battleDataBehaviour.battleData.cw_2;
					string cw_3 = eSkeletonAnimation.battleDataBehaviour.battleData.cw_3;
					List<string> list = new List<string>();
					string text = "";
					string text2 = "";
					string text3 = "";
					if (!cw_.IsNullOrZero())
					{
						text = cw_.Substring(0, 5);
					}
					if (!cw_2.IsNullOrZero())
					{
						text2 = cw_2.Substring(0, 5);
					}
					if (!cw_3.IsNullOrZero())
					{
						text3 = cw_3.Substring(0, 5);
					}
					string text4 = "";
					foreach (string allOnSkill in Singleton<GDataManager>.Instance.playerData.m_allOnSkillList)
					{
						string text5 = allOnSkill.Substring(0, 5);
						if ((text5 == text || text5 == text2 || text5 == text3) && !new List<string> { "01", "03", "05", "_1", "_2", "_3" }.Any(allOnSkill.EndsWith))
						{
							list.Add(allOnSkill);
							text4 += allOnSkill;
						}
					}
					eSkeletonAnimation.battleDataBehaviour.battleData.WgPassivitySkill = list;
				}
				if (Singleton<GDataManager>.Instance.playerData.m_myWxSkillList != null && Singleton<GDataManager>.Instance.playerData.m_myWxSkillList.FirstOrDefault().Key == 999999)
				{
					Debug.LogError("使用混合武学ID");
					eSkeletonAnimation.battleDataBehaviour.battleData.AIID = 999999;
				}
				if (eSkeletonAnimation.battleDataBehaviour.battleData.AIID == 999999 && Singleton<GDataManager>.Instance.playerData.m_allXinJue != null)
				{
					Dictionary<int, BattleXinJueData> dicBattleXinJueData = Singleton<GDataManager>.Instance.dicBattleXinJueData;
					eSkeletonAnimation.battleDataBehaviour.battleData.listXinJue.Clear();
					if (dicBattleXinJueData != null)
					{
						for (int i = 0; i < Singleton<GDataManager>.Instance.playerData.m_allXinJue.Count; i++)
						{
							int num2 = Singleton<GDataManager>.Instance.playerData.m_allXinJue[i];
							if (!eSkeletonAnimation.battleDataBehaviour.battleData.listXinJue.Contains(num2))
							{
								BattleXinJueData battleXinJueData = Singleton<GDataManager>.Instance.GetBattleXinJueData(num2);
								if (battleXinJueData.skill == eSkeletonAnimation.battleDataBehaviour.battleData.cw_1 || battleXinJueData.skill == eSkeletonAnimation.battleDataBehaviour.battleData.cw_2 || battleXinJueData.skill == eSkeletonAnimation.battleDataBehaviour.battleData.cw_3)
								{
									DeBugHelper.T("新加的心决：" + num2);
									eSkeletonAnimation.battleDataBehaviour.battleData.listXinJue.Add(num2);
								}
							}
						}
					}
				}
			}
		}
		catch (Exception)
		{
			Debug.LogError("混合武学初始化异常！");
		}
		GamePlaySingleton<PassiveSkillManager>.Instance.InitPassiveSkill(eSkeletonAnimation);
		GamePlaySingleton<BuffManager>.Instance.InitPlayerBuff(eSkeletonAnimation);
		BattleARPG.Instance.VMCamera.Follow = eSkeletonAnimation.transform.parent;
		BattleARPG.Instance.VMCamera.LookAt = eSkeletonAnimation.transform.parent;
		SetActorHeadLightMat(eSkeletonAnimation);
	}

	private void CreateActors(MonsterTeamData monsterTeamData, List<BattleData> listBattleData)
	{
		if (monsterTeamData == null)
		{
			BattleARPG.Instance.battleName = ((listBattleData.Count > 1) ? listBattleData[1].nameShow : "非战斗组");
		}
		else
		{
			BattleARPG.Instance.battleName = monsterTeamData.name;
			GameManager.Instance.monsterTeam = 999;
			int 脚本战斗 = monsterTeamData.脚本战斗;
			BattleJiaoBenData battleJiaoBenData = Singleton<GDataManager>.Instance.GetBattleJiaoBenData(脚本战斗);
			BattleARPG.Instance.BattleJiaoBenData = battleJiaoBenData;
		}
		if (BattleARPG.Instance.BattleJiaoBenData != null)
		{
			if (DungeonRuntimeData.battleGroup == null)
			{
				return;
			}
			List<Pos> listPos = DungeonRuntimeData.battleGroup.listPos;
			for (int i = 1; i < listBattleData.Count; i++)
			{
				if (listPos != null && i <= listPos.Count)
				{
					listBattleData[i].LocalPos = listPos[i - 1];
				}
			}
			return;
		}
		List<Pos> list = null;
		if (DungeonRuntimeData.battleGroup != null)
		{
			list = DungeonRuntimeData.battleGroup.listPos;
		}
		int num = 0;
		int num2 = 0;
		for (int j = 1; j < listBattleData.Count; j++)
		{
			BattleData battleData = listBattleData[j];
			Vector3 vector;
			if (battleData.IsEnemy)
			{
				if (list == null || list.Count == 0)
				{
					vector = battleData.LocalPos;
					Rect curRoomOpenAreaRect = GetCurRoomOpenAreaRect();
					float num3 = 1f;
					vector.x = Mathf.Clamp(vector.x, curRoomOpenAreaRect.xMin + num3, curRoomOpenAreaRect.xMax - num3);
					vector.y = Mathf.Clamp(vector.y, curRoomOpenAreaRect.yMin + num3, curRoomOpenAreaRect.yMax - num3);
				}
				else if (num < list.Count)
				{
					vector = list[num];
					num++;
				}
				else
				{
					vector = battleData.LocalPos;
					if (vector == Vector3.zero)
					{
						vector = list[num2];
						num2++;
						num2 %= list.Count;
					}
				}
			}
			else
			{
				vector = listBattleData[j].LocalPos;
			}
			ESkeletonAnimation eSkeletonAnimation = CreateActor(battleData, vector);
			if (eSkeletonAnimation == null)
			{
				Debug.LogError("创建角色失败:" + battleData.nameShow);
				continue;
			}
			if (eSkeletonAnimation.IsPlayerSide && !eSkeletonAnimation.IsPlayer)
			{
				eSkeletonAnimation.gameObject.tag = "Player";
			}
			GamePlaySingleton<PassiveSkillManager>.Instance.InitPassiveSkill(eSkeletonAnimation);
			GamePlaySingleton<BuffManager>.Instance.InitMonsterBuff(eSkeletonAnimation);
			if (battleData.IsBoss)
			{
				BattleARPG.Instance.UpdateUI(eSkeletonAnimation);
			}
			SetActorHeadLightMat(eSkeletonAnimation);
		}
	}

	public ESkeletonAnimation CreateActor(BattleData battleData, Vector3 pos)
	{
		GameObject gameObject = null;
		(GameObject, GameObject, GameObject, GameObject) enemyTemplates = BattleARPG.Instance.GetEnemyTemplates();
		if (StringTool.IsNoNullOrEmptyOrZero(battleData.SkinNameAnimal))
		{
			Transform modelTransBySkinName = BattleEffectManager.Instance.GetModelTransBySkinName(battleData.SkinNameAnimal);
			if (modelTransBySkinName == null)
			{
				return null;
			}
			gameObject = UnityEngine.Object.Instantiate(modelTransBySkinName).gameObject;
		}
		else if (battleData.WeaponType >= 11)
		{
			gameObject = UnityEngine.Object.Instantiate((battleData.sex == 1) ? enemyTemplates.Item3 : enemyTemplates.Item4);
		}
		else
		{
			GameObject original;
			if (battleData.sex == 1)
			{
				(original, _, _, _) = enemyTemplates;
			}
			else
			{
				original = enemyTemplates.Item2;
			}
			gameObject = UnityEngine.Object.Instantiate(original);
		}
		Transform transform = gameObject.transform;
		ESkeletonAnimation componentInChildren = gameObject.GetComponentInChildren<ESkeletonAnimation>();
		componentInChildren.battleDataBehaviour = componentInChildren.GetComponent<BattleDataBehaviour>();
		componentInChildren.battleDataBehaviour.battleData = battleData;
		componentInChildren.battleDataBehaviour.battleDataTemp = (BattleData)battleData.Clone();
		componentInChildren.battleDataBehaviour.SetInfo();
		if (!transform.name.Contains("动物"))
		{
			WuqiTypeData wuqiTypeData = Singleton<GDataManager>.Instance.GetWuqiTypeData(battleData.WeaponType);
			componentInChildren.defaultStateName = wuqiTypeData.DefatultState;
		}
		DeBugHelper.Log("设置怪物出生默认状态：" + componentInChildren.defaultStateName);
		componentInChildren.IsPlayerSide = !battleData.IsEnemy;
		if (battleData.nameShow != null)
		{
			Transform transHearthBar = BattleARPG.Instance.GetTransHearthBar();
			if (transHearthBar != null)
			{
				componentInChildren.AddTransformHP(UnityEngine.Object.Instantiate(transHearthBar));
				componentInChildren.SetName(battleData.nameShow);
			}
		}
		BattleAvatarControl component = componentInChildren.transform.parent.GetComponent<BattleAvatarControl>();
		if (component != null)
		{
			component.SetAvatarData(battleData.avatar);
			if (!string.IsNullOrWhiteSpace(battleData.SkinName))
			{
				component.SetSkinName(battleData.SkinName);
			}
			if (!string.IsNullOrWhiteSpace(battleData.WeaponName))
			{
				component.SetWeaponName(battleData.WeaponName);
			}
		}
		transform.localPosition = pos;
		transform.SetParent(BattleARPG.Instance.GetEnemyParent(), worldPositionStays: false);
		gameObject.SetActive(value: true);
		DungeonRuntimeData.actors.Add(componentInChildren);
		componentInChildren.indexId = DungeonRuntimeData.actors.Count;
		GamePlaySingleton<PassiveSkillManager>.Instance.InitPassiveSkill(componentInChildren);
		return componentInChildren;
	}

	private void OnActorDead(ESkeletonAnimation deadActor)
	{
		if (deadActor == null || !deadActor.IsDead())
		{
			return;
		}
		EnemyLogic component = deadActor.transform.parent.GetComponent<EnemyLogic>();
		if (!(component != null) || !component.IsDie)
		{
			if (!deadActor.IsPlayerSide)
			{
				OnEnemyDead(deadActor);
			}
			CheckBattleResult();
		}
	}

	private void OnEnemyDead(ESkeletonAnimation deadActor)
	{
		deadActor.ClearCheck(deadActor);
		BattleDungeonInitParams.Mode mode = initParams.mode;
		if ((uint)mode > 1u)
		{
			_ = 2;
		}
		else
		{
			HandleEnemyDeadAward(deadActor);
		}
	}

	private void HandleEnemyDeadAward(ESkeletonAnimation deadActor)
	{
		if (deadActor.IsPlayerSide || deadActor.battleDataBehaviour.battleData.equipList == null)
		{
			return;
		}
		List<MyEuipData> equipList = deadActor.battleDataBehaviour.battleData.equipList;
		if (equipList.Count <= 0)
		{
			return;
		}
		int minInclusive = ((!(deadActor._transform.position.x > DungeonRuntimeData.player._transform.position.x)) ? 3 : 0);
		foreach (MyEuipData item in equipList)
		{
			int num = UnityEngine.Random.Range(minInclusive, posList.Length);
			int num2 = 0;
			Vector3 vector;
			do
			{
				vector = posList[num] + deadActor._transParent.position;
				vector.x += UnityEngine.Random.Range(-0.2f, 0.2f);
				vector.y += UnityEngine.Random.Range(-0.2f, 0.2f);
				num2++;
			}
			while (num2 <= 100 && !DungeonRuntimeData.player.CanMoveToPos(vector));
			vector.y -= 0.2f;
			CreateAward(vector, 5, item);
		}
	}

	private async void RepeatCheckBattleResult()
	{
		LogTool.TLog("Battle RepeatCheckBattleResult Start");
		if (initParams.mode != BattleDungeonInitParams.Mode.PracticeRoom)
		{
			CancellationToken token = BattleARPG.Instance.GetCancellationTokenOnDestroy();
			while (BattleARPG.Instance != null && !DungeonRuntimeData.CurrentRoom.IsClear && !CheckBattleResult())
			{
				await UniTask.Yield(token);
			}
			LogTool.TLog("Battle RepeatCheckBattleResult End");
		}
	}

	private bool CheckBattleResult()
	{
		if (DungeonRuntimeData.player == null)
		{
			return false;
		}
		if (DungeonRuntimeData.player.IsDead() && BattleARPG.Instance.IsEndBattleWhenPlayerDead)
		{
			BattleARPG.Instance.ShowBattleResult(isWin: false);
			return true;
		}
		if (DungeonRuntimeData.actors.Count < DungeonRuntimeData.battleDataList.Count)
		{
			return false;
		}
		foreach (ESkeletonAnimation actor in DungeonRuntimeData.actors)
		{
			if (!actor.IsPlayerSide && !actor.IsDead())
			{
				return false;
			}
		}
		if (initParams.mode == BattleDungeonInitParams.Mode.Dungeon)
		{
			if (DungeonRuntimeData.battleGroup.id == DungeonRuntimeData.DungeonData.finalBattleGroupId)
			{
				GetCurRoomAward();
				BattleARPG.Instance.ShowBattleResult(isWin: true);
			}
			else
			{
				OnAllEnemyDead();
			}
			DungeonRuntimeData.CurrentRoom.IsClear = true;
			return true;
		}
		if (initParams.mode == BattleDungeonInitParams.Mode.SingeBattleRoom)
		{
			GetCurRoomAward();
			BattleARPG.Instance.ShowBattleResult(isWin: true);
			DungeonRuntimeData.CurrentRoom.IsClear = true;
			return true;
		}
		return false;
	}

	private void OnAllEnemyDead()
	{
		CreateTouches(TouchBornCondition.AllEnemyDead);
		ActiveAllMaport(active: true);
		BattleController.Singleton.PlayAllAI(open: false);
	}

	private void CreateAward(Vector3 pos, int orderOffset, MyEuipData equipData)
	{
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(equipData.quipId);
		CreateAward(pos, orderOffset, gEquipData.道具名, equipData.quality).SetAward(null, equipData);
	}

	public void CreateAward(Vector3 pos, int orderOffset, int itemId)
	{
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(itemId);
		string text = null;
		int num = 1;
		if (gEquipData != null)
		{
			text = gEquipData.道具名;
			num = gEquipData.品质;
		}
		else
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(itemId);
			if (gItemDataById == null)
			{
				return;
			}
			text = gItemDataById.道具名;
			num = gItemDataById.品质;
		}
		CreateAward(pos, orderOffset, text, num).SetAward(itemId);
	}

	private BattleGetItem CreateAward(Vector3 pos, int orderOffset, string name, int quality)
	{
		Transform transformTexiaoZhanLiPin = BattleEffectManager.Instance.GetTransformTexiaoZhanLiPin();
		if (transformTexiaoZhanLiPin == null)
		{
			return null;
		}
		transformTexiaoZhanLiPin.position = pos;
		transformTexiaoZhanLiPin.SetParent(BattleARPG.Instance._transform, worldPositionStays: true);
		transformTexiaoZhanLiPin.gameObject.SetActive(value: true);
		BattleGetItem componentInChildren = transformTexiaoZhanLiPin.GetComponentInChildren<BattleGetItem>();
		if (componentInChildren != null)
		{
			componentInChildren.dungeon = this;
			if (componentInChildren.skeletonAnimation != null)
			{
				componentInChildren.skeletonAnimation.GetComponent<Renderer>().sortingOrder = (int)((0f - transformTexiaoZhanLiPin.position.y) * 1000f) + orderOffset;
			}
		}
		Text component = transformTexiaoZhanLiPin.Find("CanvasName/Image/TextName").GetComponent<Text>();
		component.text = name;
		component.color = BattleEffectManager.Instance.GetColorByQuality(quality);
		DungeonRuntimeData.CurrentRoom.NotGetAwardSet.Add(componentInChildren);
		return componentInChildren;
	}

	private Vector3 GetPosShowGetItem(int indexStart, Transform transItem)
	{
		int num = 0;
		int num2 = posList.Length;
		Vector3 position = transItem.position;
		for (int i = indexStart; i < num2; i++)
		{
			num++;
			Vector3 vector = posList[i] + position;
			if (DungeonRuntimeData.player.CanMoveToPos(vector))
			{
				indexStart = i + 1;
				return vector;
			}
		}
		if (num < num2)
		{
			if (indexStart > num2)
			{
				indexStart = num2;
			}
			for (int j = 0; j < indexStart; j++)
			{
				num++;
				Vector3 vector = posList[j] + position;
				if (DungeonRuntimeData.player.CanMoveToPos(vector))
				{
					indexStart = j + 1;
					return vector;
				}
			}
		}
		return position;
	}

	private void ShowCurBattleRoomAward(bool isShow)
	{
		foreach (BattleGetItem item in DungeonRuntimeData.CurrentRoom.NotGetAwardSet)
		{
			item.transform.parent.gameObject.SetActive(isShow);
		}
	}

	private void GetCurRoomAward()
	{
		foreach (BattleGetItem item in DungeonRuntimeData.CurrentRoom.NotGetAwardSet)
		{
			item.OnGetAward();
		}
	}

	public void OnPlayerGetAward(BattleGetItem battleGetItem)
	{
		DungeonRuntimeData.CurrentRoom.NotGetAwardSet.Remove(battleGetItem);
	}

	private BattleSceneData GetValidBattleSceneData(int battleSceneId, BattleGroupData battleGroupData)
	{
		BattleSceneData battleSceneData = null;
		battleSceneData = ((battleGroupData == null) ? Singleton<GDataManager>.Instance.GetBattleSceneDataById(battleSceneId) : Singleton<GDataManager>.Instance.GetBattleSceneDataById(battleGroupData.battleSceneId));
		if (battleSceneData == null)
		{
			battleSceneData = Singleton<GDataManager>.Instance.listBattleSceneData[0];
		}
		return battleSceneData;
	}

	private string GetValidBattleScenePath(BattleSceneData battleSceneData)
	{
		if (battleSceneData != null)
		{
			return battleSceneData.resPath;
		}
		return "resgame/changjing/zdcj01_nongjiacunyuan/zdcj01_nongjiacunyuan.prefab";
	}

	public async UniTask InitBattleDungeon(List<ESkeletonAnimation> actors)
	{
		initParams = GamePlaySingleton<BattleDungeonManager>.Instance.initParams;
		DungeonRuntimeData.actors = actors;
		assetManager.Init();
		LogTool.TLog("Battle InitBattleDungeon: assetManager Init Finish");
		Transform transTouchObj = BattleARPG.Instance.GetTransTouchObj();
		touchTemplate = transTouchObj.GetChild(0).gameObject;
		uiMinimap = GameObject.Find("CanvasDungeon/Minimap").GetComponent<UIDungeonMinimap>();
		uiMinimap.gameObject.SetActive(value: false);
		uiPracticeRoom = GameObject.Find("CanvasDungeon/PracticeRoom").GetComponent<UIPracticeRoom>();
		uiPracticeRoom.gameObject.SetActive(value: false);
		UiComboCounter = GameObject.Find("CanvasDungeon/ComboCounter").GetComponent<UIComboCounter>();
		EventSystem.Bind<ESkeletonAnimation>(EventName.OnDungeonActorDead, OnActorDead);
		EventSystem.Bind(EventName.GenerateMap, OnGenerateMap);
		switch (initParams.mode)
		{
		case BattleDungeonInitParams.Mode.SingeBattleRoom:
			DungeonRuntimeData.InitBattleRooms(initParams.monsterTeamId, null);
			UiComboCounter.OnInit();
			LoadBattleRoom(initParams.battleSceneId, initParams.monsterTeamId, initParams.battleDataList);
			break;
		case BattleDungeonInitParams.Mode.Dungeon:
		{
			BattleDungeonData battleDungeonData = Singleton<GDataManager>.Instance.dictBattleDungeonData[initParams.dungeonId];
			int num = battleDungeonData.firstBattleGroupId;
			DungeonRuntimeData.InitBattleRooms(num, battleDungeonData);
			uiMinimap.gameObject.SetActive(value: true);
			uiMinimap.RefreshView(this);
			UiComboCounter.OnInit();
			if (GamePlaySingleton<BattleDungeonManager>.Instance.testTargetBattleGroupId.HasValue)
			{
				num = GamePlaySingleton<BattleDungeonManager>.Instance.testTargetBattleGroupId.Value;
				GamePlaySingleton<BattleDungeonManager>.Instance.testTargetBattleGroupId = null;
			}
			List<BattleData> item = BattleDataHelper.GenBattleDataListByMonsterTeam(Singleton<GDataManager>.Instance.GetMonsterTeamDataById(num), jqNpc: true, num).Item1;
			if (item.Count > 0)
			{
				BattleData battleData = item[0];
				battleData.xiuweiReward = initParams.xiuweiReward;
				battleData.otherZbReward = initParams.otherZbReward;
				if (battleData.otherZbJingJieList == null)
				{
					battleData.otherZbJingJieList = new List<int>();
				}
				if (initParams.otherZbJingJieList != null)
				{
					battleData.otherZbJingJieList.AddRange(initParams.otherZbJingJieList);
				}
			}
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			Singleton<NpcManager>.Instance.SetPartnerData(item, playerData.m_allBattle);
			LoadBattleRoom(0, num, item);
			break;
		}
		case BattleDungeonInitParams.Mode.PracticeRoom:
			DungeonRuntimeData.InitBattleRooms(initParams.monsterTeamId, null);
			uiPracticeRoom.gameObject.SetActive(value: true);
			UiComboCounter.OnInit(isHideWhenComboBreak: false);
			LoadBattleRoom(initParams.battleSceneId, initParams.monsterTeamId, initParams.battleDataList);
			break;
		}
		DayStage dayStage = WorldTime.GetDayStage();
		Color lightColorByDayState = MapManager.GetLightColorByDayState(dayStage);
		BattleARPG.Instance.light.color = lightColorByDayState;
		if (dayStage == DayStage.Night)
		{
			BattleARPG.Instance.light.intensity = 2.3f;
		}
		else
		{
			BattleARPG.Instance.light.intensity = 1f;
		}
		LogTool.TLog("Battle InitBattleDungeon: mode Init Finish");
		InitPlayer();
		LogTool.TLog("Battle InitBattleDungeon: InitPlayer Finish");
		float percent = 0.8f;
		while (!isInit)
		{
			await UniTask.Yield();
			if (percent < 0.99f)
			{
				percent += 0.01f;
				EventSystem.Fire(EventName.OnLoadingValue, percent);
			}
		}
		LogTool.TLog("Battle InitBattleDungeon: Loading Finish");
		BattleGuide guide = null;
		if (initParams.monsterTeamId == 82)
		{
			guide = new BattleGuide();
			guide.Init(this);
		}
		await BattleARPG.Instance.DelayStart();
		LogTool.TLog("Battle InitBattleDungeon: DelayStart Finish");
		guide?.StartGuide();
		if (initParams.mode == BattleDungeonInitParams.Mode.PracticeRoom)
		{
			uiPracticeRoom.RefreshView(this);
		}
	}

	public void OnDestroy()
	{
		foreach (KeyValuePair<string, (IBundle, GameObject)> item in DungeonRuntimeData.GetAllTouchPrefabCache())
		{
			string name = item.Value.Item2.name;
			ObjectPool.Instance.RemoveObj(name);
			item.Value.Item1.Dispose();
		}
		foreach (KeyValuePair<int, BattleRoomRuntimeData> item2 in DungeonRuntimeData.GetAllBattleRoom())
		{
			item2.Value.PreloadAssets.Unload();
		}
		assetManager.OnDestroy();
		ScreenFadeHelper.ClearCache();
		EventSystem.UnBind<ESkeletonAnimation>(EventName.OnDungeonActorDead, OnActorDead);
		EventSystem.UnBind(EventName.GenerateMap, OnGenerateMap);
		GamePlaySingleton<PassiveSkillManager>.Instance.OnBattleEnd();
		GamePlaySingleton<EffectManager>.Instance.OnBattleEnd();
		GamePlaySingleton<BuffManager>.Instance.OnBattleEnd();
		GamePlaySingleton<SkillPropManager>.Instance.OnBattleEnd();
		GamePlaySingleton<FlyItemPropManager>.Instance.OnBattleEnd();
	}

	public void LoadBattleRoomByMapPort(MapPortData data)
	{
		mapPortData = data;
		ClearLastBattleRoom();
		MonsterTeamData monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(data.targetBattleGroupId);
		int targetBattleGroupId = data.targetBattleGroupId;
		(List<BattleData>, List<NPCData>) tuple = BattleDataHelper.GenBattleDataListByMonsterTeam(monsterTeamDataById, jqNpc: true, targetBattleGroupId);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Singleton<NpcManager>.Instance.SetPartnerData(tuple.Item1, playerData.m_allBattle);
		LoadBattleRoom(0, targetBattleGroupId, tuple.Item1);
	}

	private void ClearLastBattleRoom()
	{
		DungeonRuntimeData.CurrentRoom.PreloadAssets.battleSceneInstace.SetActive(value: false);
		for (int num = DungeonRuntimeData.actors.Count - 1; num >= 1; num--)
		{
			ESkeletonAnimation eSkeletonAnimation = DungeonRuntimeData.actors[num];
			UnityEngine.Object.Destroy(eSkeletonAnimation._transform.parent.gameObject);
			DungeonRuntimeData.actors.RemoveAt(num);
			DeBugHelper.Log($"清理角色:{eSkeletonAnimation.battleDataBehaviour.battleData.nameShow},索引:{num},IndexId:{eSkeletonAnimation.indexId}", "red");
		}
		BattleController.Singleton.ClearAIList();
		DungeonRuntimeData.mapPorts.Clear();
		foreach (GameObject item in DungeonRuntimeData.touchResGoSet)
		{
			ObjectPool.Instance.PutObjToPool(item.transform, item.name);
		}
		DungeonRuntimeData.touchResGoSet.Clear();
		foreach (GameObject objTouchGo in DungeonRuntimeData.objTouchGoList)
		{
			UnityEngine.Object.Destroy(objTouchGo);
		}
		DungeonRuntimeData.objTouchGoList.Clear();
		ShowCurBattleRoomAward(isShow: false);
	}

	private void LoadBattleRoom(int battleSceneId, int monsterTeamId, List<BattleData> battleDataList)
	{
		DungeonRuntimeData.battleGroup = Singleton<GDataManager>.Instance.GetBattleGroupDataById(monsterTeamId);
		DungeonRuntimeData.battleScene = GetValidBattleSceneData(battleSceneId, DungeonRuntimeData.battleGroup);
		DungeonRuntimeData.monsterTeam = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(monsterTeamId);
		List<BattleData> list = battleDataList.Where((BattleData a) => BattleARPG.Instance.dieNameList.Contains(a.nameShow)).ToList();
		if (list != null)
		{
			foreach (BattleData item in list)
			{
				if (item.IsPartner && battleDataList.Contains(item))
				{
					battleDataList.Remove(item);
				}
			}
		}
		DungeonRuntimeData.battleDataList = battleDataList;
		BattleRoomPreloadAssets preloadAssets = DungeonRuntimeData.CurrentRoom.PreloadAssets;
		if (preloadAssets.battleSceneInstace == null)
		{
			string validBattleScenePath = GetValidBattleScenePath(DungeonRuntimeData.battleScene);
			BattleARPG.Instance.StartCoroutine(LoadBattleScene(validBattleScenePath, preloadAssets, isPreload: false));
		}
		else
		{
			preloadAssets.battleSceneInstace.SetActive(value: true);
			OnBattleSceneReady(preloadAssets.battleSceneInstace);
		}
	}

	private IEnumerator LoadBattleScene(string battleScenePath, BattleRoomPreloadAssets preloadAssets, bool isPreload)
	{
		yield return assetManager.LoadAssetAsync<GameObject>(battleScenePath, preloadAssets, OnBattleSceneLoaded);
		preloadAssets.battleSceneInstace.SetActive(!isPreload);
		if (!isPreload)
		{
			OnBattleSceneReady(preloadAssets.battleSceneInstace);
		}
	}

	private async void OnBattleSceneLoaded(IBundle bundle, GameObject battleScenePrefab, object userdata)
	{
		BattleRoomPreloadAssets obj = (BattleRoomPreloadAssets)userdata;
		obj.bundleDict[bundle.Name] = bundle;
		obj.battleScenePrefab = battleScenePrefab;
		obj.battleSceneInstace = UnityEngine.Object.Instantiate(battleScenePrefab, BattleARPG.Instance._transform, worldPositionStays: true);
		Transform transform = obj.battleSceneInstace.transform.Find("1");
		if (!(transform != null))
		{
			return;
		}
		transform.GetComponentsInChildren(cachedRenderers);
		foreach (Renderer cachedRenderer in cachedRenderers)
		{
			cachedRenderer.sortingOrder += 30000;
		}
		cachedRenderers.Clear();
	}

	private void OnBattleSceneReady(GameObject obj)
	{
		LogTool.TLog("Battle OnBattleSceneReady");
		Transform transform = obj.transform;
		Transform transBg = transform.Find("3");
		BattleARPG.Instance.transBg3 = transBg;
		transBg = transform.Find("4");
		BattleARPG.Instance.transBg4 = transBg;
		transBg = transform.Find("5");
		BattleARPG.Instance.transBg5 = transBg;
		if (mapPortData.HasValue)
		{
			MovePlayerToTargetPos(mapPortData.Value);
			mapPortData = null;
			float fadeDuration = 0.5f;
			BattleARPG.Instance.DelayDoSomething(fadeDuration, delegate
			{
				ScreenFadeHelper.FadeTo(0f, fadeDuration);
				BattleARPG.Instance.DelayDoSomething(fadeDuration, delegate
				{
					BattleARPG.Instance.ResumeAvatar();
				});
			});
		}
		SetMapOpenArea(DungeonRuntimeData.battleScene.id);
		ShowCurBattleRoomAward(isShow: true);
		CreateTouches(TouchBornCondition.None);
		if (!DungeonRuntimeData.CurrentRoom.IsClear)
		{
			LogTool.TLog("Battle OnBattleSceneReady: CreateActors");
			CreateActors(DungeonRuntimeData.monsterTeam, DungeonRuntimeData.battleDataList);
			LogTool.TLog("Battle OnBattleSceneReady: CreateActors End");
			RepeatCheckBattleResult();
			BattleController.Singleton.PlayAllAI(open: true);
			if (initParams.mode == BattleDungeonInitParams.Mode.Dungeon && DungeonRuntimeData.CurrentRoom.ID != DungeonRuntimeData.DungeonData.firstBattleGroupId)
			{
				BattleData battleData = DungeonRuntimeData.player.battleDataBehaviour.battleData;
				if (!StringTool.IsNoNullOrEmptyOrZero(DungeonRuntimeData.monsterTeam.随机掉落))
				{
					battleData.suijiReward += DungeonRuntimeData.monsterTeam.随机掉落;
				}
				BattleData battleData2 = DungeonRuntimeData.battleDataList[0];
				battleData.equipList.AddRange(battleData2.equipList);
				battleData.miJiList.AddRange(battleData2.miJiList);
				battleData.rewardList.AddRange(battleData2.rewardList);
			}
		}
		else
		{
			OnAllEnemyDead();
		}
		if (initParams.mode == BattleDungeonInitParams.Mode.Dungeon)
		{
			uiMinimap.SetExplored(DungeonRuntimeData.battleGroup.id);
			uiMinimap.SetPlayerRoom(DungeonRuntimeData.battleGroup.id);
			if (DungeonRuntimeData.battleGroup.id != DungeonRuntimeData.DungeonData.finalBattleGroupId)
			{
				BattleARPG.Instance.StartCoroutine(PreloadLinkRoom());
			}
			UnloadUnlinkRoom();
		}
		PolygonCollider2D orAddComponent = obj.GetOrAddComponent<PolygonCollider2D>();
		orAddComponent.isTrigger = true;
		List<Vector2> curRoomCameraAreaPointList = GetCurRoomCameraAreaPointList();
		if (curRoomCameraAreaPointList.Count == 0)
		{
			int id = DungeonRuntimeData.battleScene.id;
			BattleSceneOpenArea battleSceneOpenArea = Singleton<GDataManager>.Instance.dicBattleSceneOpenArea[id];
			List<Vector2> list = new List<Vector2>();
			list.Add(new Vector2(battleSceneOpenArea.minX, battleSceneOpenArea.minY));
			list.Add(new Vector2(battleSceneOpenArea.maxX, battleSceneOpenArea.minY));
			list.Add(new Vector2(battleSceneOpenArea.maxX, battleSceneOpenArea.maxY));
			list.Add(new Vector2(battleSceneOpenArea.minX, battleSceneOpenArea.maxY));
			orAddComponent.pathCount = list.Count;
			orAddComponent.SetPath(0, list);
		}
		else
		{
			orAddComponent.pathCount = curRoomCameraAreaPointList.Count;
			orAddComponent.SetPath(0, curRoomCameraAreaPointList);
		}
		BattleARPG.Instance.VMCamera.GetComponent<CinemachineConfiner>().m_BoundingShape2D = orAddComponent;
		EventSystem.Fire(EventName.OnBattleRoomLoaded);
		isInit = true;
	}

	private void OnGenerateMap()
	{
		PolyNav2D.current.GenerateMap(generateMaster: true);
	}

	private void SetMapOpenArea(int battleSceneId)
	{
		BattleSceneOpenArea battleSceneOpenArea = Singleton<GDataManager>.Instance.GetBattleSceneOpenArea(battleSceneId);
		Vector4 vector;
		if (battleSceneOpenArea != null)
		{
			List<Vector2> listPositionOpenArea = battleSceneOpenArea.GetListPositionOpenArea();
			if (listPositionOpenArea != null)
			{
				PolyNav2D.current.SetMasterColliderPoints(listPositionOpenArea.ToArray());
				PolyNav2D.current.GenerateMap(generateMaster: true);
			}
			vector = new Vector4(battleSceneOpenArea.minX, battleSceneOpenArea.minY, battleSceneOpenArea.maxX, battleSceneOpenArea.maxY);
		}
		else
		{
			vector = new Vector4(-10f, -10f, 10f, 10f);
		}
		BattleARPG.Instance.minX = vector.x;
		BattleARPG.Instance.minY = vector.y;
		BattleARPG.Instance.maxX = vector.z;
		BattleARPG.Instance.maxY = vector.w;
		BattleARPG.Instance.InitCameraPos();
	}

	private IEnumerator PreloadLinkRoom()
	{
		Dictionary<int, MapPortData> mapPortDataDict = DungeonRuntimeData.CurrentRoom.MapPortDataDict;
		foreach (KeyValuePair<int, MapPortData> item in mapPortDataDict)
		{
			int targetBattleGroupId = item.Value.targetBattleGroupId;
			BattleRoomPreloadAssets preloadAssets = DungeonRuntimeData.GetBattleRoom(targetBattleGroupId).PreloadAssets;
			if (!(preloadAssets.battleSceneInstace != null))
			{
				BattleGroupData battleGroupDataById = Singleton<GDataManager>.Instance.GetBattleGroupDataById(targetBattleGroupId);
				BattleSceneData validBattleSceneData = GetValidBattleSceneData(0, battleGroupDataById);
				string validBattleScenePath = GetValidBattleScenePath(validBattleSceneData);
				yield return BattleARPG.Instance.StartCoroutine(LoadBattleScene(validBattleScenePath, preloadAssets, isPreload: true));
				yield return wait1S;
			}
		}
	}

	private void UnloadUnlinkRoom()
	{
		Dictionary<int, MapPortData> mapPortDataDict = DungeonRuntimeData.CurrentRoom.MapPortDataDict;
		foreach (KeyValuePair<int, BattleRoomRuntimeData> item in DungeonRuntimeData.GetAllBattleRoom())
		{
			int key = item.Key;
			if (key == DungeonRuntimeData.CurrentRoom.ID)
			{
				continue;
			}
			bool flag = false;
			foreach (KeyValuePair<int, MapPortData> item2 in mapPortDataDict)
			{
				if (item2.Value.targetBattleGroupId == key)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				BattleRoomPreloadAssets preloadAssets = item.Value.PreloadAssets;
				if (!(preloadAssets.battleSceneInstace == null))
				{
					preloadAssets.Unload();
				}
			}
		}
	}

	public List<(Vector2, Vector2)> GetCurRoomOpenAreaEdgeList()
	{
		int id = DungeonRuntimeData.battleScene.id;
		List<Vector2> listPositionOpenArea = Singleton<GDataManager>.Instance.dicBattleSceneOpenArea[id].GetListPositionOpenArea();
		List<(Vector2, Vector2)> list = new List<(Vector2, Vector2)>();
		for (int i = 0; i < listPositionOpenArea.Count; i++)
		{
			Vector2 item = listPositionOpenArea[i];
			Vector2 vector = default(Vector2);
			vector = ((i != listPositionOpenArea.Count - 1) ? listPositionOpenArea[i + 1] : listPositionOpenArea[0]);
			list.Add((item, vector));
		}
		return list;
	}

	public Rect GetCurRoomOpenAreaRect()
	{
		int id = DungeonRuntimeData.battleScene.id;
		List<Vector2> listPositionOpenArea = Singleton<GDataManager>.Instance.dicBattleSceneOpenArea[id].GetListPositionOpenArea();
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		foreach (Vector2 item in listPositionOpenArea)
		{
			if (item.x > num3)
			{
				num3 = item.x;
			}
			else if (item.x < num)
			{
				num = item.x;
			}
			if (item.y >= num4)
			{
				num4 = item.y;
			}
			else if (item.y < num2)
			{
				num2 = item.y;
			}
		}
		return new Rect
		{
			min = new Vector2(num, num2),
			max = new Vector2(num3, num4)
		};
	}

	public List<Vector2> GetCurRoomCameraAreaPointList()
	{
		int id = DungeonRuntimeData.battleScene.id;
		return Singleton<GDataManager>.Instance.dicBattleSceneOpenArea[id].GetCameraAreaPointList();
	}

	private void CreateTouches(TouchBornCondition cond)
	{
		int curBattleRoomId = DungeonRuntimeData.GetCurBattleRoomId();
		List<BattleTouchData> listBattleTouchDataById = Singleton<GDataManager>.Instance.GetListBattleTouchDataById(curBattleRoomId, DungeonRuntimeData.battleScene.id);
		if (listBattleTouchDataById == null)
		{
			return;
		}
		for (int i = 0; i < listBattleTouchDataById.Count; i++)
		{
			BattleTouchData battleTouchData = listBattleTouchDataById[i];
			switch (cond)
			{
			case TouchBornCondition.None:
				if (string.IsNullOrWhiteSpace(battleTouchData.bornCondition))
				{
					CreateTouch(battleTouchData);
				}
				break;
			case TouchBornCondition.AllEnemyDead:
				if (battleTouchData.bornCondition == "0")
				{
					CreateTouch(battleTouchData);
				}
				break;
			}
		}
	}

	private void CreateTouch(BattleTouchData data)
	{
		BattleResData battleResDataById = Singleton<GDataManager>.Instance.GetBattleResDataById(data.resId);
		if ((data.needBox != 0 && data.needBox != 2) || !DungeonRuntimeData.CurrentRoom.TouchLifeObjHpDict.TryGetValue(data.id, out var value) || value > 0 || BattleTouchLifeObj.HasZeroHpRes(data))
		{
			Transform transTouchObj = BattleARPG.Instance.GetTransTouchObj();
			GameObject gameObject = UnityEngine.Object.Instantiate(touchTemplate, transTouchObj);
			gameObject.name = data.name;
			DungeonRuntimeData.objTouchGoList.Add(gameObject);
			Transform transform = gameObject.transform;
			transform.position = new Vector3(data.x, data.y);
			LoadTouchRes(battleResDataById, data, transform, ProcessTouchLogic);
		}
	}

	public void LoadTouchRes(BattleResData battleResData, BattleTouchData data, Transform objTouchTrans, Action<Transform, GameObject, BattleTouchData> callback)
	{
		if (objTouchTrans == null || battleResData == null || battleResData.resPath == null || data == null)
		{
			return;
		}
		Transform objResTrans = objTouchTrans.Find("ObjRes");
		if (battleResData.IsPrefab())
		{
			GameObject touchPrefab = DungeonRuntimeData.GetTouchPrefab(battleResData.resPath);
			if (touchPrefab == null)
			{
				BattleARPG.Instance.StartCoroutine(assetManager.LoadAssetAsync(battleResData.resPath, null, delegate(IBundle bundle, GameObject prefab, object userdata)
				{
					prefab.name = battleResData.resPath;
					DungeonRuntimeData.AddTouchPrefabCache(battleResData.resPath, bundle, prefab);
					GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
					ObjectPool.Instance.PutObjToPool(gameObject.transform, battleResData.resPath);
					OnTouchPrefabReady(objTouchTrans, objResTrans, prefab, data, callback);
				}));
			}
			else
			{
				OnTouchPrefabReady(objTouchTrans, objResTrans, touchPrefab, data, callback);
			}
		}
		else if (battleResData.IsImg())
		{
			Debug.LogError("不支持img类型的交互物了，请统一做成prefab");
		}
	}

	private void OnTouchPrefabReady(Transform objTouchTrans, Transform objResTrans, GameObject touchPrefab, BattleTouchData data, Action<Transform, GameObject, BattleTouchData> callback)
	{
		GameObject gameObject = ObjectPool.Instance.GetObjByName(touchPrefab.name).gameObject;
		gameObject.name = touchPrefab.name;
		gameObject.SetActive(value: true);
		gameObject.transform.SetParent(objResTrans);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.GetComponentsInChildren(includeInactive: true, cachedRenderers);
		foreach (Renderer cachedRenderer in cachedRenderers)
		{
			cachedRenderer.sortingOrder = -(int)(data.y * 1000f);
		}
		cachedRenderers.Clear();
		DungeonRuntimeData.touchResGoSet.Add(gameObject);
		callback?.Invoke(objTouchTrans, gameObject, data);
	}

	private void ProcessTouchLogic(Transform objTouchTrans, GameObject touchGo, BattleTouchData data)
	{
		bool flag = data.needBox == 0 || data.needBox == 1;
		bool flag2 = data.needBox == 0 || data.needBox == 2;
		bool flag3 = data.mapPortData.targetBattleGroupId != 0;
		Transform transform = objTouchTrans.Find("Collider");
		transform.gameObject.SetActive(flag);
		if (flag)
		{
			if (flag3)
			{
				SetMapPort(data, touchGo, transform.gameObject);
			}
			else
			{
				CreateTouchCollider(data, transform.gameObject);
			}
		}
		Transform transform2 = objTouchTrans.Find("HitBox");
		transform2.gameObject.SetActive(flag2);
		if (!flag2)
		{
			return;
		}
		CreateTouchHitBox(data, transform2.gameObject);
		if (data.atkCount <= 0 && data.hp <= 0)
		{
			return;
		}
		BattleTouchLifeObj orAddComponent = objTouchTrans.GetOrAddComponent<BattleTouchLifeObj>();
		if (DungeonRuntimeData.CurrentRoom.TouchLifeObjHpDict.TryGetValue(data.id, out var value))
		{
			orAddComponent.SetBattleSceneData(data, touchGo, value, this);
			if (value == 0 && !data.isKeepBoxOnDead)
			{
				transform.gameObject.SetActive(value: false);
			}
		}
		else
		{
			orAddComponent.SetBattleSceneData(data, touchGo, null, this);
		}
	}

	private void SetMapPort(BattleTouchData data, GameObject touchGo, GameObject colliderGo)
	{
		InitCollider2D(data, colliderGo).isTrigger = true;
		colliderGo.GetComponent<LineRenderer>().enabled = false;
		BattleMapPort orAddComponent = colliderGo.GetOrAddComponent<BattleMapPort>();
		orAddComponent.SetMapPort(data.mapPortData, touchGo, this);
		DungeonRuntimeData.mapPorts.Add(orAddComponent);
		if (DungeonRuntimeData.CurrentRoom.IsClear)
		{
			orAddComponent.ActiveMapPort(active: true);
		}
	}

	private void CreateTouchCollider(BattleTouchData data, GameObject colliderGo)
	{
		InitCollider2D(data, colliderGo);
		colliderGo.GetOrAddComponent<PolyNavObstacle>().shapeType = PolyNavObstacle.ShapeType.Polygon;
		colliderGo.GetComponent<LineRenderer>().enabled = false;
	}

	private PolygonCollider2D InitCollider2D(BattleTouchData data, GameObject colliderGo)
	{
		PolygonCollider2D orAddComponent = colliderGo.GetOrAddComponent<PolygonCollider2D>();
		orAddComponent.isTrigger = false;
		List<Pos> listColliderPos = data.GetListColliderPos();
		int count = listColliderPos.Count;
		Vector2[] array = new Vector2[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = listColliderPos[i];
		}
		orAddComponent.SetPath(0, array);
		return orAddComponent;
	}

	private void CreateTouchHitBox(BattleTouchData data, GameObject colliderGo)
	{
		PolygonCollider2D component = colliderGo.GetComponent<PolygonCollider2D>();
		List<Pos> listHitBoxPos = data.GetListHitBoxPos();
		int count = listHitBoxPos.Count;
		Vector2[] array = new Vector2[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = listHitBoxPos[i];
		}
		component.SetPath(0, array);
		component.enabled = false;
		colliderGo.GetComponent<LineRenderer>().enabled = false;
	}

	private void ActiveAllMaport(bool active)
	{
		foreach (BattleMapPort mapPort in DungeonRuntimeData.mapPorts)
		{
			mapPort.ActiveMapPort(active);
		}
	}

	private void MovePlayerToTargetPos(MapPortData data)
	{
		if (DungeonRuntimeData.battleGroup.playerPos == null || DungeonRuntimeData.battleGroup.playerPos.Count == 0)
		{
			Debug.LogError($"战斗组{DungeonRuntimeData.battleGroup.id}的玩家位置数据为空");
			{
				foreach (ESkeletonAnimation actor in DungeonRuntimeData.actors)
				{
					actor._transParent.localPosition = Vector3.zero;
				}
				return;
			}
		}
		int num = data.targetPlayerPosId;
		if (DungeonRuntimeData.battleGroup.playerPos.Count <= num)
		{
			Debug.LogError($"玩家位置数据错误，当前战斗组{DungeonRuntimeData.battleGroup.id}的玩家位置数量为{DungeonRuntimeData.battleGroup.playerPos.Count}，传送的目标玩家位置id为{data.targetPlayerPosId}");
			num = 0;
		}
		Pos pos = DungeonRuntimeData.battleGroup.playerPos[num];
		foreach (ESkeletonAnimation actor2 in DungeonRuntimeData.actors)
		{
			actor2._transParent.localPosition = pos;
			DeBugHelper.Log($"设置actor位置:{actor2.battleDataBehaviour.battleData.nameShow},{pos}", "red");
		}
	}

	public void ReleaseTouchResGo(GameObject touchGo)
	{
		DungeonRuntimeData.touchResGoSet.Remove(touchGo);
		ObjectPool.Instance.PutObjToPool(touchGo.transform, touchGo.name);
	}

	public void UpdateTouchLifeObjHp(int id, int curHp)
	{
		DungeonRuntimeData.CurrentRoom.TouchLifeObjHpDict[id] = curHp;
	}
}
