using System;
using System.Collections.Generic;
using System.Drawing;
using ActionFrame.Runtime;
using GProject;
using GProject.Data;
using Manager;
using Sirenix.Utilities;
using UI.UIBattleReady;
using UnityEngine;
using UnityEngine.UI;
using WorldEvolution.Characteristics;

public class NpcManager : Singleton<NpcManager>
{
	public static int npcLifeRecordLimit = 200;

	private Dictionary<string, NpcEntity> m_allNpcData = new Dictionary<string, NpcEntity>();

	private Dictionary<string, NpcEntity> m_allNpcData_Hei = new Dictionary<string, NpcEntity>();

	private Dictionary<string, NpcEntity> m_suijiNpcData = new Dictionary<string, NpcEntity>();

	private int m_upMapId;

	private List<string> npcIdList = new List<string>();

	public string[] tagList = new string[6] { "jq_", "sj_", "yw_", "gyms_", "Captors_", "Srcout_" };

	public Dictionary<int, NPCData> tempExAllBattle = new Dictionary<int, NPCData>();

	public int GetNpcWalkFrame(NpcMoveType wType)
	{
		if (wType != NpcMoveType.Walk)
		{
			return GamePlaySingleton<WorldEvolutionManager>.Instance.NpcWalkFrame_Run;
		}
		return GamePlaySingleton<WorldEvolutionManager>.Instance.NpcWalkFrame_Walk;
	}

	public NpcEntity MakeNpcEntity(MakeNpcData data, bool suijiNpc = false)
	{
		int loadingOrCurrMapId = MapManager.Instance.GetLoadingOrCurrMapId();
		if (data.mapId != loadingOrCurrMapId)
		{
			return null;
		}
		if (data == null || data.MyData == null || (data.MyData.IsOnPlayerTeam() && !data.MyData.IsFollowRole()))
		{
			return null;
		}
		if (data.MyData.IsOnBag())
		{
			return null;
		}
		if (MapManager.Instance == null || MapManager.Instance.curretMapView == null)
		{
			return null;
		}
		if (data.MyData.IsFollowRole() && loadingOrCurrMapId == 11000)
		{
			return null;
		}
		if (npcIdList.Contains(data.npcId_createType))
		{
			return null;
		}
		GameObject objByName = MonoSingleton<ResManager>.Instance.GetObjByName("NpcEntity");
		if (objByName == null || data.targetTran == null)
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(objByName);
		gameObject.transform.SetParent(data.targetTran, worldPositionStays: false);
		string text = (gameObject.name = data.MyData.guid);
		NpcEntity component = gameObject.GetComponent<NpcEntity>();
		if (suijiNpc && data.roleType == 0)
		{
			if (data.MyData.AgeState <= NpcAgeState.Child)
			{
				data.roleType = 2;
			}
			else if (data.MyData.sex == 2)
			{
				data.roleType = 1;
			}
			else
			{
				data.roleType = 0;
			}
		}
		component.guid = text;
		m_allNpcData[text] = component;
		data.MyData.entity = component;
		component.SetData(data);
		if (suijiNpc)
		{
			m_suijiNpcData[text] = component;
		}
		npcIdList.Add(data.npcId_createType);
		return component;
	}

	public void UpDataAllNpcPos(List<int> temp, bool isStopMpve = false)
	{
		int num = 999;
		if (MapManager.Instance == null)
		{
			return;
		}
		string text = "jq_" + temp[0];
		string key = "";
		foreach (string key2 in m_allNpcData_Hei.Keys)
		{
			if (m_allNpcData_Hei[key2].GetData().npcId_createType == text)
			{
				key = key2;
				break;
			}
		}
		if (temp[2] != num && m_allNpcData_Hei.ContainsKey(key) && !m_allNpcData.ContainsKey(key))
		{
			m_allNpcData[key] = m_allNpcData_Hei[key];
			m_allNpcData_Hei.Remove(key);
		}
		int currMapId = MapManager.Instance.GetCurrMapId();
		foreach (string key3 in m_allNpcData.Keys)
		{
			if (m_allNpcData[key3] != null && m_allNpcData[key3].GetData().npcId_createType == text)
			{
				if (isStopMpve)
				{
					m_allNpcData[key3].StopMove();
				}
				if (currMapId != temp[1] || temp[2] >= num)
				{
					YinCanEntity(key3, isYinCan: false);
					break;
				}
				YinCanEntity(key3, isYinCan: true);
				Point point = new Point(temp[2], temp[3]);
				m_allNpcData[key3].SetPoint(point);
				break;
			}
		}
	}

	public void ClearNpcList()
	{
		foreach (string key in m_allNpcData.Keys)
		{
			if (m_allNpcData[key] != null && m_allNpcData[key].gameObject != null)
			{
				UnityEngine.Object.Destroy(m_allNpcData[key].gameObject);
			}
		}
		m_allNpcData.Clear();
		foreach (string key2 in m_allNpcData_Hei.Keys)
		{
			if (m_allNpcData_Hei[key2] != null && m_allNpcData_Hei[key2].gameObject != null)
			{
				UnityEngine.Object.Destroy(m_allNpcData_Hei[key2].gameObject);
			}
		}
		m_allNpcData_Hei.Clear();
	}

	public void ClearNpcListByFistGoMap()
	{
		ClearNpcList();
		m_upMapId = 0;
		npcIdList.Clear();
		m_suijiNpcData.Clear();
	}

	public bool CheckNpcEntity(string npcId)
	{
		foreach (KeyValuePair<string, NpcEntity> allNpcDatum in m_allNpcData)
		{
			if (allNpcDatum.Value.GetData().npcId_createType == npcId)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckNpcEntity(ref NpcEntity entity, int npcId)
	{
		if (entity != null && entity.GetData().npcId_createType == "sj_" + npcId)
		{
			return true;
		}
		foreach (KeyValuePair<string, NpcEntity> allNpcDatum in m_allNpcData)
		{
			if (allNpcDatum.Value.GetData().MyData.id == npcId)
			{
				entity = allNpcDatum.Value;
				return true;
			}
		}
		return false;
	}

	public void OnNpcEnityRelease(NpcEntity entity, string npcId_createType = null, string guid = null)
	{
		if (!(entity.npcData.entity != entity))
		{
			entity.npcData.entity = null;
			m_allNpcData?.Remove((guid != null) ? guid : entity.guid);
			npcIdList?.Remove((npcId_createType != null) ? npcId_createType : entity.GetData().npcId_createType);
			m_suijiNpcData?.Remove((guid != null) ? guid : entity.guid);
		}
	}

	public void DestroyAndUnRefData(NpcEntity entity, string npcId_createType = null, string guid = null)
	{
		OnNpcEnityRelease(entity, npcId_createType, guid);
		if (!(entity == null))
		{
			UnityEngine.Object.Destroy(entity.gameObject);
		}
	}

	public void DeleteNpcEntityAtName(string npcId_createType)
	{
		foreach (KeyValuePair<string, NpcEntity> allNpcDatum in m_allNpcData)
		{
			if (allNpcDatum.Value.GetData().npcId_createType == npcId_createType)
			{
				DestroyAndUnRefData(allNpcDatum.Value, npcId_createType, allNpcDatum.Value.guid);
				break;
			}
		}
	}

	public void DeleteNpcEntity(NpcEntity entity)
	{
		foreach (KeyValuePair<string, NpcEntity> allNpcDatum in m_allNpcData)
		{
			if (allNpcDatum.Value == entity)
			{
				DestroyAndUnRefData(entity);
				break;
			}
		}
	}

	public void DeleteNpcEntity(string guid)
	{
		if (m_allNpcData.ContainsKey(guid))
		{
			DestroyAndUnRefData(m_allNpcData[guid], null, guid);
		}
	}

	public void DeleteNpcEntity(NPCData data)
	{
		if ((bool)data.entity)
		{
			DestroyAndUnRefData(data.entity);
			return;
		}
		foreach (string key in m_allNpcData.Keys)
		{
			if (m_allNpcData[key] != null && m_allNpcData[key].GetData().MyData == data)
			{
				DestroyAndUnRefData(m_allNpcData[key], m_allNpcData[key].GetData().npcId_createType, key);
				break;
			}
		}
	}

	public NpcEntity GetNpcEntity(NPCData data)
	{
		foreach (string key in m_allNpcData.Keys)
		{
			if (m_allNpcData[key] != null && m_allNpcData[key].GetData().MyData == data)
			{
				return m_allNpcData[key];
			}
		}
		return null;
	}

	public void SetActiveEntity(int npcID, bool isShow)
	{
		NpcEntity npcEntity = GetNpcEntity(npcID, "sj_", isIgnoreRunning: true);
		if (npcEntity != null)
		{
			npcEntity.gameObject.SetActive(isShow);
		}
	}

	public void YinCanEntity(string id, bool isYinCan)
	{
		if (!m_allNpcData.ContainsKey(id))
		{
			return;
		}
		if (m_allNpcData[id] != null)
		{
			m_allNpcData[id].gameObject.SetActive(isYinCan);
		}
		if (!isYinCan)
		{
			if (!m_allNpcData_Hei.ContainsKey(id))
			{
				m_allNpcData_Hei[id] = m_allNpcData[id];
			}
			m_allNpcData.Remove(id);
		}
	}

	public NpcEntity GetNpcEntityByGuid(string guid)
	{
		if (string.IsNullOrEmpty(guid))
		{
			return null;
		}
		NpcEntity value = null;
		m_allNpcData.TryGetValue(guid, out value);
		return value;
	}

	public NpcEntity GetNpcEntity(int id, string tag = "sj_", bool isIgnoreRunning = false)
	{
		return GetNpcEntityByCreateTypeId(tag + id, isIgnoreRunning);
	}

	public NpcEntity GetNpcEntityByCreateTypeId(string npcId_createType, bool isIgnoreMoving = false)
	{
		if (string.IsNullOrEmpty(npcId_createType))
		{
			return null;
		}
		foreach (string key in m_allNpcData.Keys)
		{
			if (m_allNpcData[key] != null && m_allNpcData[key].GetData().npcId_createType == npcId_createType && (isIgnoreMoving || !m_allNpcData[key].IsMoving()))
			{
				return m_allNpcData[key];
			}
		}
		return null;
	}

	public bool IfNpcIsPoint(Point point)
	{
		foreach (KeyValuePair<string, NpcEntity> allNpcDatum in m_allNpcData)
		{
			if (allNpcDatum.Value.GetPoint() == point)
			{
				return true;
			}
		}
		return false;
	}

	public List<NpcEntity> GetNpcEntitysByDistance(Point point, int dis)
	{
		List<NpcEntity> list = new List<NpcEntity>();
		foreach (NpcEntity value in m_allNpcData.Values)
		{
			if (FunTool.GetDirectDis(point, value.GetRealPoint()) <= dis)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<TouchData> GetNpcTounchData(Point point, List<TouchData> haveList)
	{
		List<TouchData> list = new List<TouchData>();
		foreach (string key in m_allNpcData.Keys)
		{
			string name = m_allNpcData[key].GetData().MyData.name;
			string avatarName = m_allNpcData[key].GetData().MyData.avatarName;
			int touchId = m_allNpcData[key].GetData().touchId;
			bool flag = true;
			for (int i = 0; i < haveList.Count; i++)
			{
				if (haveList[i].id == touchId || (haveList[i].name == name && haveList[i].avatarData == avatarName))
				{
					flag = false;
					break;
				}
			}
			if (flag && m_allNpcData[key] != null && m_allNpcData[key].m_currentPoint == point)
			{
				TouchData touchData = m_allNpcData[key].GetTouchData();
				list.Add(touchData);
			}
		}
		foreach (EscortCartEntity value in GamePlaySingleton<EscortAgencyManager>.Instance.GetAllCartEntity().Values)
		{
			if (!(value.GetRealPoint() == point))
			{
				continue;
			}
			bool flag2 = true;
			for (int j = 0; j < haveList.Count; j++)
			{
				if (haveList[j].name == value.GetCart().escortNpcData.name && haveList[j].avatarData == value.GetCart().escortNpcData.avatarName)
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				NPCData escortNpcData = value.GetCart().escortNpcData;
				TouchData touchData2 = new TouchData();
				touchData2.id = escortNpcData.touchId;
				touchData2.name = escortNpcData.name;
				touchData2.avatarData = escortNpcData.avatarName;
				touchData2.npcGuId = escortNpcData.guid;
				touchData2.imageTile = string.Empty;
				list.Add(touchData2);
			}
		}
		return list;
	}

	public Dictionary<string, NpcEntity> GetNpcEntityList()
	{
		return m_allNpcData;
	}

	public Dictionary<string, NpcEntity> GetNpcSjEntityList()
	{
		return m_suijiNpcData;
	}

	public void SetNpcEntityNameActivate(bool show)
	{
		foreach (string key in m_allNpcData.Keys)
		{
			m_allNpcData[key].SetNameActivate(show);
		}
	}

	public void SetCesNpc()
	{
		foreach (string key in m_suijiNpcData.Keys)
		{
			m_suijiNpcData[key].npcData.SetFollowTarget(Singleton<GDataManager>.Instance.playerData);
		}
	}

	public void GoToBattleGeDou(NpcEntity entity, Action<bool> callback, bool isDropGear = true, int sceneId = 0)
	{
		if (!(entity == null))
		{
			GoToBattleGeDouNPC(entity.GetData().MyData, entity.GetData().jqNpc, callback, isDropGear, sceneId);
		}
	}

	public void GoToBattleGeDou(MonsterTeamData monsterTeam, Action<bool> callback, bool jqNpc, int battleId = 0, int sceneId = 0, bool isNoPartner = false, List<NPCData> npcList = null)
	{
		(List<BattleData>, List<NPCData>) listBattleDatas = BattleDataHelper.GenBattleDataListByMonsterTeam(monsterTeam, jqNpc, battleId);
		List<NPCData> item = listBattleDatas.Item2;
		if (npcList != null)
		{
			foreach (NPCData npc in npcList)
			{
				Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(npc, isZhanDou: true);
				item.Add(npc);
			}
		}
		RemoveHelpNpcData(monsterTeam, item);
		BattleReadyViewData data = new BattleReadyViewData
		{
			YinCanXzBtn = (monsterTeam.脚本战斗 != 0 || monsterTeam.isHelp.Contains("1") || isNoPartner),
			MBattleMonsterNpcData = item,
			CallBackAction = delegate(UIBattleReady uiBattleReady)
			{
				listBattleDatas = BattleDataHelper.GenBattleDataListByMonsterTeam(monsterTeam, jqNpc, battleId, npcList);
				if (listBattleDatas.Item1.Count > 0)
				{
					listBattleDatas.Item1[0].suijiReward = monsterTeam.随机掉落;
					foreach (BattleData item2 in listBattleDatas.Item1)
					{
						if (item2.IsEnemy)
						{
							foreach (KeyValuePair<int, MonsterOtherRewardData> dicMonsterOtherRewardDatum in Singleton<GDataManager>.Instance.dicMonsterOtherRewardData)
							{
								if (dicMonsterOtherRewardDatum.Value.level == item2.境界等级 && dicMonsterOtherRewardDatum.Value.type == item2._boss)
								{
									listBattleDatas.Item1[0].xiuweiReward += dicMonsterOtherRewardDatum.Value.value;
									break;
								}
							}
							if (item2.IsBoss)
							{
								listBattleDatas.Item1[0].otherZbReward = 1;
								if (listBattleDatas.Item1[0].otherZbJingJieList == null)
								{
									listBattleDatas.Item1[0].otherZbJingJieList = new List<int>();
								}
								listBattleDatas.Item1[0].otherZbJingJieList.Add(item2.境界等级);
							}
						}
					}
				}
				if (!uiBattleReady.yinCanXzBtn)
				{
					SetPartnerData(listBattleDatas.Item1, uiBattleReady.m_myBattleTeam);
				}
				UIManager.Instance.GetUI<UIMain>().GoToBattleGeDouByWai(listBattleDatas.Item1, callback, jqNpc, battleId, sceneId);
			}
		};
		UIManager.Instance.OpenUI<UIBattleReady>(data);
	}

	public void GoToBattleGeDou2(MonsterTeamData monsterTeam, Action<bool> callback, bool jqNpc, int battleId = 0, int sceneId = 0, bool isNoPartner = false, List<NPCData> npcList = null)
	{
		(List<BattleData>, List<NPCData>) listBattleDatas = BattleDataHelper.GenBattleDataListByMonsterTeam(monsterTeam, jqNpc, battleId);
		List<NPCData> item = listBattleDatas.Item2;
		if (npcList != null)
		{
			foreach (NPCData npc in npcList)
			{
				Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(npc, isZhanDou: true);
				item.Add(npc);
			}
		}
		RemoveHelpNpcData(monsterTeam, item);
		BattleReadyViewData data = new BattleReadyViewData
		{
			YinCanXzBtn = (monsterTeam.脚本战斗 != 0 || monsterTeam.isHelp.Contains("1") || isNoPartner),
			MBattleMonsterNpcData = item,
			CallBackAction = delegate(UIBattleReady uiBattleReady)
			{
				listBattleDatas = BattleDataHelper.GenBattleDataListByMonsterTeam(monsterTeam, jqNpc, battleId, npcList);
				if (listBattleDatas.Item1.Count > 0)
				{
					listBattleDatas.Item1[0].suijiReward = monsterTeam.随机掉落;
					foreach (BattleData item2 in listBattleDatas.Item1)
					{
						if (item2.IsEnemy)
						{
							foreach (KeyValuePair<int, MonsterOtherRewardData> dicMonsterOtherRewardDatum in Singleton<GDataManager>.Instance.dicMonsterOtherRewardData)
							{
								if (dicMonsterOtherRewardDatum.Value.level == item2.境界等级 && dicMonsterOtherRewardDatum.Value.type == item2._boss)
								{
									listBattleDatas.Item1[0].xiuweiReward += dicMonsterOtherRewardDatum.Value.value;
									break;
								}
							}
							if (item2.IsBoss)
							{
								listBattleDatas.Item1[0].otherZbReward = 1;
								if (listBattleDatas.Item1[0].otherZbJingJieList == null)
								{
									listBattleDatas.Item1[0].otherZbJingJieList = new List<int>();
								}
								listBattleDatas.Item1[0].otherZbJingJieList.Add(item2.境界等级);
							}
						}
					}
					DeBugHelper.LogError($"额外的修为==={listBattleDatas.Item1[0].xiuweiReward}");
				}
				if (!uiBattleReady.yinCanXzBtn)
				{
					SetPartnerData(listBattleDatas.Item1, uiBattleReady.m_myBattleTeam);
				}
				UIManager.Instance.GetUI<UIMain>().GoToBattleGeDouByWai(listBattleDatas.Item1, callback, jqNpc, battleId, sceneId);
			}
		};
		UIManager.Instance.OpenUI<UIBattleReady>(data);
	}

	public void GoToBattleGeDouNPC(NPCData npcdata, bool jqNpc, Action<bool> callback, bool isDropGear = true, int battleSceneId = 0, bool isNoPartner = false, List<NPCData> npcList = null, bool isGangBattle = false)
	{
		if (npcdata == null && npcList == null)
		{
			return;
		}
		List<NPCData> npcDataList = new List<NPCData>();
		if (npcList != null)
		{
			foreach (NPCData npc in npcList)
			{
				Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(npc, isZhanDou: true);
				npc.battleTeamType = 4;
				npcDataList.Add(npc);
			}
		}
		else
		{
			Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(npcdata, isZhanDou: true);
			npcDataList.Add(npcdata);
		}
		if (npcdata != null && GangGroup.IsOnDiffGangGroup(npcdata, Singleton<GDataManager>.Instance.playerData))
		{
			GangGroup.SetGroupRelationDelta(npcdata.gang, -5);
		}
		BattleReadyViewData data = new BattleReadyViewData
		{
			isGangBattle = isGangBattle,
			YinCanXzBtn = isNoPartner,
			MBattleMonsterNpcData = npcDataList,
			CallBackAction = delegate(UIBattleReady uiBattleReady)
			{
				List<BattleData> list = BattleDataHelper.GenBattleDataListByNPCDataList(npcDataList, jqNpc, 0, 0, isDropGear);
				if (!uiBattleReady.yinCanXzBtn)
				{
					SetPartnerData(list, uiBattleReady.m_myBattleTeam);
				}
				UIManager.Instance.GetUI<UIMain>().GoToBattleGeDouByWai(list, callback, jqNpc, 0, battleSceneId);
			}
		};
		UIManager.Instance.OpenUI<UIBattleReady>(data);
	}

	public void SetPartnerData(List<BattleData> listBattleDatas, Dictionary<int, NPCData> myTeam = null, bool isAllPartner = true)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, NPCData> item in myTeam)
		{
			NPCData nPCData = null;
			if (isAllPartner)
			{
				foreach (NPCData item2 in Singleton<GDataManager>.Instance.playerData.m_TeamNpc)
				{
					if (item2.id == item.Value.id && item2.touchId == item.Value.touchId)
					{
						nPCData = item2;
						break;
					}
				}
			}
			else
			{
				nPCData = item.Value;
			}
			if (nPCData != null)
			{
				SetNpcBattleData(nPCData);
				list.Add(nPCData.name);
			}
		}
		foreach (KeyValuePair<int, NPCData> item3 in tempExAllBattle)
		{
			if (!list.Contains(item3.Value.name))
			{
				SetNpcBattleData(item3.Value);
			}
		}
		tempExAllBattle.Clear();
		void SetNpcBattleData(NPCData data)
		{
			if (data != null)
			{
				Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(data, isZhanDou: true);
				BattleData battleData = new BattleData();
				string cw_ = string.Empty;
				string cw_2 = string.Empty;
				string cw_3 = string.Empty;
				string empty = string.Empty;
				string empty2 = string.Empty;
				string cw_r = string.Empty;
				string cw_f = string.Empty;
				int num = 0;
				List<string> list2 = new List<string>();
				List<string> list3 = new List<string>();
				List<string> list4 = new List<string>();
				Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
				Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
				if (data.listEquip != null)
				{
					foreach (int key in data.listEquip.Keys)
					{
						if (data.listEquip[key] != null)
						{
							MyItemData myItemData = new MyItemData
							{
								itemId = data.listEquip[key].quipId,
								count = 1
							};
							GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myItemData.itemId);
							if (gEquipData != null && gEquipData.GetEquipType() == GProject.EquipType.武器)
							{
								battleData.WeaponType = gEquipData.子类;
								battleData.WeaponName = gEquipData.皮肤;
								break;
							}
						}
					}
				}
				if (data.m_myWxSkillList != null && data.m_myWxSkillList.Count > 0)
				{
					foreach (int key2 in data.m_myWxSkillList.Keys)
					{
						num = key2;
						if (data.m_allOnSkillList != null && dicBattleWuxueToSkillData.ContainsKey(key2) && !string.IsNullOrEmpty(dicBattleWuxueToSkillData[key2].Skill))
						{
							List<string> list5 = new List<string>();
							list5 = list5.GetNumList(dicBattleWuxueToSkillData[num].Skill, ';');
							for (int i = 0; i < list5.Count; i++)
							{
								if (data.m_allOnSkillList.Contains(list5[i]) && dicBattleSkillData.ContainsKey(list5[i]) && dicBattleSkillData[list5[i]].ActiveType == BattleSkillActiveType.被动 && data.attribute >= dicBattleSkillData[list5[i]].attribute)
								{
									list2.Add(list5[i]);
								}
							}
						}
						foreach (int key3 in data.m_myWxSkillList[key2].Keys)
						{
							switch (key3)
							{
							case 1:
								if (data.m_allOpenSkillList.Contains(data.m_myWxSkillList[key2][key3]))
								{
									cw_ = data.m_myWxSkillList[key2][key3];
								}
								break;
							case 2:
								if (data.m_allOpenSkillList.Contains(data.m_myWxSkillList[key2][key3]))
								{
									cw_2 = data.m_myWxSkillList[key2][key3];
								}
								break;
							case 3:
								if (data.m_allOpenSkillList.Contains(data.m_myWxSkillList[key2][key3]))
								{
									cw_3 = data.m_myWxSkillList[key2][key3];
								}
								break;
							}
						}
					}
				}
				empty = data.m_tongyongR;
				empty2 = data.m_tongyongF;
				if (data.m_myNxSkillList != null && data.m_myNxSkillList.Count > 0)
				{
					foreach (int key4 in data.m_myNxSkillList.Keys)
					{
						cw_r = key4.ToString();
						if (data.m_allOnSkillList != null && dicBattleWuxueToSkillData.ContainsKey(key4) && !string.IsNullOrEmpty(dicBattleWuxueToSkillData[key4].Skill))
						{
							List<string> list6 = new List<string>();
							list6 = list6.GetNumList(dicBattleWuxueToSkillData[key4].Skill, ';');
							for (int j = 0; j < list6.Count; j++)
							{
								if (data.m_allOnSkillList.Contains(list6[j]) && dicBattleSkillData.ContainsKey(list6[j]) && dicBattleSkillData[list6[j]].ActiveType == BattleSkillActiveType.被动 && data.attribute >= dicBattleSkillData[list6[j]].attribute)
								{
									list3.Add(list6[j]);
								}
							}
						}
					}
				}
				if (data.m_myQgSkillList != null && data.m_myQgSkillList.Count > 0)
				{
					foreach (int key5 in data.m_myQgSkillList.Keys)
					{
						cw_f = key5.ToString();
						if (data.m_allOnSkillList != null && dicBattleWuxueToSkillData.ContainsKey(key5) && !string.IsNullOrEmpty(dicBattleWuxueToSkillData[key5].Skill))
						{
							List<string> list7 = new List<string>();
							list7 = list7.GetNumList(dicBattleWuxueToSkillData[key5].Skill, ';');
							for (int k = 0; k < list7.Count; k++)
							{
								if (data.m_allOnSkillList.Contains(list7[k]) && dicBattleSkillData.ContainsKey(list7[k]) && dicBattleSkillData[list7[k]].ActiveType == BattleSkillActiveType.被动 && data.attribute >= dicBattleSkillData[list7[k]].attribute)
								{
									list4.Add(list7[k]);
								}
							}
						}
					}
				}
				battleData.SetAvatar(data.avatarName);
				battleData.武器类型Id = (int)data.GetWeaponTypeSmall();
				battleData.SetIsBoss(0);
				if (!string.IsNullOrWhiteSpace(data.avatarName))
				{
					AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(data.avatarName);
					if (avatarSavaData != null)
					{
						battleData.SetSex(avatarSavaData.m_sex);
					}
				}
				battleData.SetValue(data.roleAttribute.attributeWl + data.attributeWl_Other, data.roleAttribute.attributeSf + data.attributeSf_Other, data.roleAttribute.attributeJg + data.attributeJg_Other, data.roleAttribute.attributeNx + data.attributeNx_Other, data.roleAttribute.attributeWx + data.attributeWx_Other, data.roleAttribute.move, data.roleAttribute.blood, data.roleAttribute.strengthRecovery, data.roleAttribute.njgrowth, data.attribute, data.roleAttribute.MianShang, data.roleAttribute.PoJia, num, data.battleAI, data.roleAttribute);
				battleData.SetSkillList(cw_, cw_2, cw_3, empty, empty2, cw_r, cw_f, null, null);
				battleData.SetPassivitySkillList(list2, list3, list4);
				battleData.SetName(data.name);
				battleData.SkinNameAnimal = data.skinAnimal;
				battleData.攻击欲望 = data.atkDesire;
				battleData.游走时间 = data.moveTime;
				battleData.战斗头像 = data.battleHeader;
				battleData.格挡欲望 = data.gedangDesire;
				battleData.闪避欲望 = data.shanbiDesire;
				battleData.弹反欲望 = data.tanfanDesire;
				if (data.m_myXinJue != null)
				{
					List<int> list8 = new List<int>();
					foreach (int key6 in data.m_myXinJue.Keys)
					{
						if (data.m_myXinJue[key6] != 0)
						{
							list8.Add(data.m_myXinJue[key6]);
						}
					}
					battleData.SetXinJueList(new List<int>(list8));
				}
				battleData.SetIsEnemy(_IsEnemy: false);
				battleData.IsPartner = true;
				battleData.SetPos(0f, 0f);
				battleData.Id = data.battleId;
				listBattleDatas.Add(battleData);
			}
		}
	}

	public string GetAvatarByJqNpc(MonsterModleData data)
	{
		string[] array = new string[15]
		{
			"dataName:", "protagonist:", "npcId:", "sex:", "Face:", "FrontHair:", "BehindHair:", "Eyes:", "Eyebrow:", "Nose:",
			"Mouth:", "FaceDecoration:", "Beard:", "Clothes:", "Mask:"
		};
		string randomAvatar = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(data.sex);
		List<string> list = new List<string>();
		list = list.GetNumList(randomAvatar, ';');
		string text = "1";
		string text2 = "1";
		string text3 = "1";
		List<string> list2 = null;
		int num = 0;
		if (StringTool.IsNoNullOrEmptyOrZero(data.FrontHair))
		{
			list2 = list2.GetNumList(data.FrontHair, ',');
			num = UnityEngine.Random.Range(0, list2.Count);
			text = list2[num];
		}
		if (StringTool.IsNoNullOrEmptyOrZero(data.BehindHair))
		{
			list2 = list2.GetNumList(data.BehindHair, ',');
			num = UnityEngine.Random.Range(0, list2.Count);
			text2 = list2[num];
		}
		if (StringTool.IsNoNullOrEmptyOrZero(data.Clothes))
		{
			list2 = list2.GetNumList(data.Clothes, ',');
			num = UnityEngine.Random.Range(0, list2.Count);
			text3 = list2[num];
		}
		for (int i = 0; i < list.Count; i++)
		{
			switch (i)
			{
			case 4:
				if (data.Face != 0)
				{
					list[i] = array[i] + data.Face + "/5";
				}
				break;
			case 5:
				if (!(data.FrontHair == "0"))
				{
					list[i] = array[i] + text + "/5";
				}
				break;
			case 6:
				if (!(data.BehindHair == "0"))
				{
					list[i] = array[i] + text2 + "/5";
				}
				break;
			case 7:
				if (data.Eyes != 0)
				{
					list[i] = array[i] + data.Eyes + "/5";
				}
				break;
			case 8:
				if (data.Eyebrow != 0)
				{
					list[i] = array[i] + data.Eyebrow + "/5";
				}
				break;
			case 9:
				if (data.Nose != 0)
				{
					list[i] = array[i] + data.Nose + "/5";
				}
				break;
			case 10:
				if (data.Mouth != 0)
				{
					list[i] = array[i] + data.Mouth + "/5";
				}
				break;
			case 11:
				if (data.FaceDecoration != 0)
				{
					list[i] = array[i] + data.FaceDecoration + "/5";
				}
				break;
			case 12:
				if (data.Beard != 0)
				{
					list[i] = array[i] + data.Beard + "/5";
				}
				break;
			case 13:
				if (!(data.Clothes == "0"))
				{
					list[i] = array[i] + text3 + "/5";
				}
				break;
			case 14:
				if (data.Mask != 0)
				{
					list[i] = array[i] + data.Mask + "/5";
				}
				break;
			}
		}
		randomAvatar = "";
		for (int j = 0; j < list.Count; j++)
		{
			randomAvatar = randomAvatar + list[j] + ";";
		}
		return randomAvatar;
	}

	public void RemoveHelpNpcData(MonsterTeamData monsterTeam, List<NPCData> npcDataList)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(monsterTeam.助战))
		{
			monsterTeam.助战 = monsterTeam.助战.Trim();
			if (!monsterTeam.助战.Equals("0"))
			{
				string[] array = monsterTeam.助战.ToStringArray(';');
				if (array.Length != 0)
				{
					list.AddRange(array);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i] = list[i].Trim();
			list[i] = list[i].Replace("\n", "");
			list[i] = list[i].Replace("\\n", "");
		}
		for (int num = npcDataList.Count; num > 0; num--)
		{
			if (list.Contains(npcDataList[num - 1].battleId.ToString()))
			{
				npcDataList.RemoveAt(num - 1);
			}
		}
	}

	public void BackLoginUI()
	{
		UIManager.Instance.ShowUI<UILogin>();
		UIManager.Instance.CloseUI("UIMain");
	}

	public void AllImageTextHui(Transform tran)
	{
		AllImageHui(tran);
		Text[] componentsInChildren = tran.GetComponentsInChildren<Text>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].color = new UnityEngine.Color(0.5294118f, 0.5294118f, 0.5294118f, 1f);
		}
	}

	public void AllImageTextNoHui(Transform tran, UnityEngine.Color color)
	{
		AllImageNoHui(tran);
		Text[] componentsInChildren = tran.GetComponentsInChildren<Text>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].color = color;
		}
	}

	public void AllImageHui(Transform tran, bool incluedeInactive = false)
	{
		UnityEngine.UI.Image[] componentsInChildren = tran.GetComponentsInChildren<UnityEngine.UI.Image>(incluedeInactive);
		Material materialByName = MonoSingleton<ResManager>.Instance.GetMaterialByName("ImageHui");
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i].name == "select") && !(componentsInChildren[i].name == "go_New"))
			{
				componentsInChildren[i].material = materialByName;
			}
		}
	}

	public void AllImageNoHui(Transform tran, bool incluedeInactive = false)
	{
		UnityEngine.UI.Image[] componentsInChildren = tran.GetComponentsInChildren<UnityEngine.UI.Image>(incluedeInactive);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = null;
		}
	}

	public void AllImageNoHuiOther(Transform tran)
	{
		UnityEngine.UI.Image[] componentsInChildren = tran.GetComponentsInChildren<UnityEngine.UI.Image>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = null;
		}
	}

	public void AddEuipItemByNpc(List<MyEuipData> equipListW, List<MyItemData> miJiListW, List<MyItemData> equipMiJiListW, bool showTip = false, bool useTipGetAward = false)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (equipListW != null && equipListW.Count > 0)
		{
			if (playerData.listMyEuipData == null)
			{
				playerData.listMyEuipData = new List<MyEuipData>();
			}
			GEquipData gEquipData = null;
			for (int i = 0; i < equipListW.Count; i++)
			{
				if (equipListW[i] == null)
				{
					continue;
				}
				MyEuipData myEuipData = equipListW[i].Copy();
				myEuipData.wearId = 0;
				myEuipData.guid = MyEuipData.GetNewGuid();
				playerData.listMyEuipData.Add(myEuipData);
				if (!showTip)
				{
					continue;
				}
				gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(equipListW[i].quipId);
				if (gEquipData != null)
				{
					if (useTipGetAward)
					{
						UIManager.Instance.OnShowGetReward(equipListW[i], 1L);
					}
					else
					{
						UIManager.Instance.ShowGetItemAddToList(gEquipData.icon, gEquipData.道具名, 1L);
					}
				}
			}
		}
		if (miJiListW == null || miJiListW.Count <= 0)
		{
			return;
		}
		if (playerData.listMyItemData == null)
		{
			playerData.listMyItemData = new List<MyItemData>();
		}
		int k;
		for (k = 0; k < miJiListW.Count; k++)
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(miJiListW[k].itemId);
			if (gItemDataById != null && gItemDataById.最大叠加 > 1)
			{
				MyItemData myItemData = playerData.listMyItemData.Find((MyItemData x) => x.itemId == miJiListW[k].itemId);
				if (myItemData != null)
				{
					myItemData.count += miJiListW[k].count;
				}
				else
				{
					playerData.listMyItemData.Add(miJiListW[k]);
				}
			}
			else
			{
				playerData.listMyItemData.Add(miJiListW[k]);
			}
			if (miJiListW[k].kidnapInfo != null)
			{
				GamePlaySingleton<CaptureManager>.Instance.CheckNewServantDeedItem(miJiListW[k]);
			}
			if (showTip && gItemDataById != null)
			{
				if (useTipGetAward)
				{
					UIManager.Instance.OnShowGetReward(miJiListW[k], 1);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(gItemDataById.icon, gItemDataById.道具名, 1L);
				}
			}
		}
	}

	public NPCData GetTemporarilyNpcData(NpcTempData npcData)
	{
		if (npcData == null)
		{
			return null;
		}
		NPCData npcDataByTemporarily = GamePlaySingleton<WorldEvolutionManager>.Instance.GetNpcDataByTemporarily(npcData);
		Singleton<CharacteristicsManager>.Instance.GeneratorNpcRandomCharacteristics(npcDataByTemporarily, 2);
		return npcDataByTemporarily;
	}

	public NPCData NewBaseNpcData(int attribute)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Singleton<GDataManager>.Instance.LoadListNameData();
		int num = UnityEngine.Random.Range(1, 3);
		(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(num == 1);
		NpcTempData npcData = new NpcTempData
		{
			id = Singleton<NpcDataManager>.Instance.GetNextNpcId(),
			name = aRangeName.Item1 + aRangeName.Item2,
			sex = num,
			attribute = attribute,
			map = MapManager.Instance.GetCurrMapId(),
			point = new Point(playerData.posX, playerData.posY)
		};
		NPCData temporarilyNpcData = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcData);
		temporarilyNpcData.nameM = aRangeName.Item2;
		temporarilyNpcData.nameX = aRangeName.Item1;
		temporarilyNpcData.avatarName = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(num);
		return temporarilyNpcData;
	}

	public void CopyNpcBattleData(NPCData my, NPCData other)
	{
		my.avatarName = other.avatarName;
		my.sex = other.sex;
		my.name = other.name;
		my.battleId = other.battleId;
	}

	public void RepairBossNpcData(NPCData npc, bool atOnce = true)
	{
		if (npc.IsPartner() || npc.IsCapture() || npc.IsOnAction() || npc.entity != null)
		{
			npc.boss = 0;
			npc.battleId = 0;
		}
		if (npc.m_aptitudeData != null && npc.m_aptitudeData.Count < 15)
		{
			int num = 15 - npc.m_aptitudeData.Count;
			for (int i = 0; i < num; i++)
			{
				npc.m_aptitudeData.Add(0.3f);
			}
		}
		if (npc.will == 0 || npc.characteristicNew == null || npc.characteristicNew.Count <= 0 || npc.like == null || npc.like.Count <= 0 || npc.hate == null || npc.hate.Count <= 0)
		{
			npc.will = UnityEngine.Random.Range(0, 101);
			if (npc.birthplace > 0)
			{
				npc.hometownId = npc.birthplace;
				npc.hometownPoint = npc.point;
			}
			else if (atOnce)
			{
				npc.hometownId = MapManager.Instance.GetCurrBigMapId();
				npc.hometownPoint = MapManager.Instance.Player.currentPoint;
			}
			GamePlaySingleton<NpcSpawnManager>.Instance.SetNewChildCharacteristic(npc, null, null);
			GamePlaySingleton<NpcSpawnManager>.Instance.SetNewChildLikeAndHate(npc);
		}
	}

	public void RepairAllBossNpcData()
	{
		if (Singleton<GDataManager>.Instance.playerData.m_nPCDataDic == null)
		{
			return;
		}
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values)
		{
			RepairBossNpcData(value, atOnce: false);
		}
	}

	public void RepairAllNpcInvalidItems()
	{
		if (Singleton<GDataManager>.Instance.playerData.m_nPCDataDic == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values)
		{
			list.Clear();
			foreach (int key in value.itemList.Keys)
			{
				if (Singleton<GDataManager>.Instance.GetGItemDataById(key) == null)
				{
					list.Add(key);
				}
			}
			foreach (int item in list)
			{
				value.itemList.Remove(item);
			}
		}
	}

	public void RepairAllTouchNpcData()
	{
		if (Singleton<GDataManager>.Instance.playerData.m_touch == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_touch.Values)
		{
			value.InitTouchNpcPos();
			if (value.m_allOnSkillList.Count > 1)
			{
				hashSet.Clear();
				hashSet.AddRange(value.m_allOnSkillList);
				value.m_allOnSkillList.Clear();
				value.m_allOnSkillList.AddRange(hashSet);
			}
			if (value.m_allOpenSkillList.Count > 1)
			{
				hashSet.Clear();
				hashSet.AddRange(value.m_allOpenSkillList);
				value.m_allOpenSkillList.Clear();
				value.m_allOpenSkillList.AddRange(hashSet);
			}
		}
		hashSet.Clear();
		foreach (NPCData item in Singleton<GDataManager>.Instance.playerData.m_TeamNpc)
		{
			item.battleId = 0;
		}
	}
}
