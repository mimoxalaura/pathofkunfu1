using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using GProject;
using GProject.Data;
using UnityEngine;

public static class BattleDataHelper
{
	public static (List<BattleData>, List<NPCData>) GenBattleDataListByMonsterTeam(MonsterTeamData monsterTeam, bool jqNpc, int battleId = 0, List<NPCData> npcList = null)
	{
		DeBugHelper.T("战斗组id：" + battleId);
		if (battleId > 599 && battleId < 609)
		{
			jqNpc = false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<NPCData> list = new List<NPCData>();
		Dictionary<int, MonsterData> monsterDataList = Singleton<GDataManager>.Instance.GetMonsterDataList(playerData.gameLv);
		Dictionary<int, NPCData> touch = playerData.m_touch;
		Dictionary<long, MonsterModleData> dicMonsterModleData = Singleton<GDataManager>.Instance.dicMonsterModleData;
		List<string> list2 = null;
		string text = playerData.m_allBattle.Count switch
		{
			0 => monsterTeam.monster, 
			1 => monsterTeam.monster1, 
			_ => monsterTeam.monster2, 
		};
		if (string.IsNullOrEmpty(text))
		{
			text = monsterTeam.monster;
		}
		list2 = list2.GetNumList(text, ';');
		int count = list2.Count;
		bool flag = false;
		if (count > 0)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				list2[i] = list2[i].Trim();
				list2[i] = list2[i].Replace("\n", "");
				list2[i] = list2[i].Replace("\\n", "");
				int key = list2[i].ToInt();
				if (monsterDataList.TryGetValue(key, out var value) && value.Boss != 0)
				{
					flag = true;
					break;
				}
			}
		}
		List<string> list3 = null;
		if (!string.IsNullOrWhiteSpace(monsterTeam.助战))
		{
			monsterTeam.助战 = monsterTeam.助战.Trim();
			if (!monsterTeam.助战.Equals("0"))
			{
				list3 = monsterTeam.助战.ToStringList_1();
				if (list3.Count > 0)
				{
					list2.AddRange(list3);
				}
			}
		}
		MonsterData monsterData = null;
		bool flag2 = true;
		NPCData nPCData = null;
		for (int j = 0; j < list2.Count; j++)
		{
			monsterData = null;
			list2[j] = list2[j].Trim();
			list2[j] = list2[j].Replace("\n", "");
			list2[j] = list2[j].Replace("\\n", "");
			int num = 0;
			long num2 = 0L;
			int boss = 0;
			int key2 = list2[j].ToInt();
			if (monsterDataList.TryGetValue(key2, out var value2))
			{
				if (value2.model.Length > 10)
				{
					monsterData = value2;
					num2 = long.Parse(value2.model);
				}
				else
				{
					num = int.Parse(value2.model);
					boss = value2.Boss;
					monsterData = value2;
				}
			}
			if (num > 0)
			{
				if (touch.ContainsKey(num))
				{
					Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(touch[num], isZhanDou: true);
					if (touch[num].roleAttribute != null && touch[num].roleAttribute.bufferList == null && !string.IsNullOrWhiteSpace(monsterData.buff组) && !monsterData.buff组.Equals("0"))
					{
						touch[num].roleAttribute.bufferList = monsterData.buff组.ToIntList(';');
					}
					touch[num].boss = boss;
					touch[num].battleId = monsterData.id;
					touch[num].skinAnimal = monsterData.动物皮肤;
					if (StringTool.IsNoNullOrEmptyOrZero(monsterData.动物皮肤))
					{
						touch[num].battleName = monsterData.name;
					}
					touch[num].atkDesire = monsterData.攻击欲望;
					touch[num].moveTime = monsterData.游走时间;
					touch[num].battleHeader = monsterData.战斗头像;
					touch[num].gedangDesire = monsterData.格挡欲望;
					touch[num].shanbiDesire = monsterData.闪避欲望;
					touch[num].tanfanDesire = monsterData.弹反欲望;
					bool flag3 = false;
					if (list3 != null && list3.Contains(list2[j]))
					{
						touch[num].battleTeamType = 2;
						flag3 = true;
					}
					if (monsterData.特殊战斗等级 > 0)
					{
						NPCData nPCData2 = new NPCData();
						Singleton<NpcManager>.Instance.CopyNpcBattleData(nPCData2, touch[num]);
						GamePlaySingleton<WorldEvolutionManager>.Instance.SetJqNpcData(nPCData2, null, GamePlaySingleton<WorldEvolutionManager>.Instance.GetWuXueList(), monsterData, isLinShi: true, monsterData.特殊战斗等级);
						Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(nPCData2, isZhanDou: true);
						if (nPCData2.roleAttribute != null && nPCData2.roleAttribute.bufferList == null && !string.IsNullOrWhiteSpace(monsterData.buff组) && !monsterData.buff组.Equals("0"))
						{
							nPCData2.roleAttribute.bufferList = monsterData.buff组.ToIntList(';');
						}
						nPCData2.name = touch[num].name;
						list.Add(nPCData2);
					}
					else if (monsterData.Boss == 0 && flag && !flag3)
					{
						NPCData nPCData3 = new NPCData();
						int battleAttribute = ((touch[num].attribute > 1) ? (touch[num].attribute - 1) : touch[num].attribute);
						Singleton<NpcManager>.Instance.CopyNpcBattleData(nPCData3, touch[num]);
						GamePlaySingleton<WorldEvolutionManager>.Instance.SetJqNpcData(nPCData3, null, GamePlaySingleton<WorldEvolutionManager>.Instance.GetWuXueList(), monsterData, isLinShi: true, battleAttribute);
						Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(nPCData3, isZhanDou: true);
						if (nPCData3.roleAttribute != null && nPCData3.roleAttribute.bufferList == null && !string.IsNullOrWhiteSpace(monsterData.buff组) && !monsterData.buff组.Equals("0"))
						{
							nPCData3.roleAttribute.bufferList = monsterData.buff组.ToIntList(';');
						}
						nPCData3.name = touch[num].name;
						nPCData3.battleName = touch[num].name;
						list.Add(nPCData3);
					}
					else
					{
						list.Add(touch[num]);
					}
					touch[num].roleAttribute.passiveSkillIdList = monsterData.PassiveSkillId.ToIntList(';');
				}
			}
			else if (flag2)
			{
				foreach (KeyValuePair<int, RefreshData> refreshDatum in Singleton<GDataManager>.Instance.m_refreshData)
				{
					if (refreshDatum.Value.monsterTeamId != battleId || monsterData == null)
					{
						continue;
					}
					int id = refreshDatum.Value.id;
					if (playerData.mapBossDataList != null && playerData.mapBossDataList.ContainsKey(id))
					{
						Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(playerData.mapBossDataList[id], isZhanDou: true);
						if (playerData.mapBossDataList[id].roleAttribute != null && playerData.mapBossDataList[id].roleAttribute.bufferList == null && !string.IsNullOrWhiteSpace(monsterData.buff组) && !monsterData.buff组.Equals("0"))
						{
							playerData.mapBossDataList[id].roleAttribute.bufferList = monsterData.buff组.ToIntList(';');
						}
						playerData.mapBossDataList[id].battleId = monsterData.id;
						list.Add(playerData.mapBossDataList[id]);
						flag2 = false;
						break;
					}
				}
			}
			else
			{
				int.TryParse(list2[j], out var result);
				if (result == 0)
				{
					continue;
				}
				if (playerData.mapBossDataLinShiList != null && playerData.mapBossDataLinShiList.ContainsKey(result))
				{
					Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(playerData.mapBossDataLinShiList[result], isZhanDou: true);
					playerData.mapBossDataLinShiList[result].battleId = monsterData.id;
					list.Add(playerData.mapBossDataLinShiList[result]);
					if (nPCData == null)
					{
						nPCData = playerData.mapBossDataLinShiList[result];
					}
				}
			}
			if (num2 == 0L || monsterData == null)
			{
				continue;
			}
			NPCData nPCData4 = new NPCData();
			GamePlaySingleton<WorldEvolutionManager>.Instance.SetJqNpcData(nPCData4, playerData, GamePlaySingleton<WorldEvolutionManager>.Instance.GetWuXueList(), monsterData, isLinShi: true);
			nPCData4.name = monsterData.name;
			foreach (long key3 in dicMonsterModleData.Keys)
			{
				if (key3.ToString() == monsterData.model)
				{
					string avatarByJqNpc = Singleton<NpcManager>.Instance.GetAvatarByJqNpc(dicMonsterModleData[key3]);
					nPCData4.avatarName = avatarByJqNpc;
					break;
				}
			}
			Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(nPCData4, isZhanDou: true);
			nPCData4.boss = monsterData.Boss;
			nPCData4.battleId = monsterData.id;
			nPCData4.skinAnimal = monsterData.动物皮肤;
			if (StringTool.IsNoNullOrEmptyOrZero(monsterData.动物皮肤))
			{
				touch[num].battleName = monsterData.name;
			}
			nPCData4.atkDesire = monsterData.攻击欲望;
			nPCData4.moveTime = monsterData.游走时间;
			nPCData4.battleHeader = monsterData.战斗头像;
			nPCData4.gedangDesire = monsterData.格挡欲望;
			nPCData4.shanbiDesire = monsterData.闪避欲望;
			nPCData4.tanfanDesire = monsterData.弹反欲望;
			if (nPCData4.roleAttribute != null)
			{
				if (!string.IsNullOrWhiteSpace(monsterData.buff组) && !monsterData.buff组.Equals("0"))
				{
					nPCData4.roleAttribute.bufferList = monsterData.buff组.ToIntList(';');
				}
				nPCData4.roleAttribute.passiveSkillIdList = monsterData.PassiveSkillId.ToIntList(';');
			}
			list.Add(nPCData4);
		}
		int num3 = 0;
		if (npcList != null)
		{
			foreach (NPCData npc in npcList)
			{
				Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(npc, isZhanDou: true);
				npc.battleTeamType = 4;
				list.Add(npc);
				num3++;
			}
		}
		List<NPCData> list4 = list.Where((NPCData a) => StringTool.IsContainsShiTi(a.name)).ToList();
		if (list4 != null && list4.Count > 0)
		{
			foreach (NPCData item in list4)
			{
				if (list.Contains(item))
				{
					list.Remove(item);
				}
			}
		}
		return (GenBattleDataListByNPCDataList(list, jqNpc, battleId, count + num3, isDropGear: true, nPCData), list);
	}

	public static List<BattleData> GenBattleDataListByNPCDataList(List<NPCData> npcDataList, bool sjNpc = false, int battleId = 0, int enemyCount = 0, bool isDropGear = true, NPCData yueWaiBossFirstNpc = null)
	{
		DeBugHelper.T("战斗组2222id：" + battleId);
		if (battleId > 599 && battleId < 609)
		{
			sjNpc = false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<BattleData> list = new List<BattleData>(1 + npcDataList.Count);
		PlayerData playerData2 = Singleton<GDataManager>.Instance.playerData;
		Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeData(playerData2, isZhanDou: true);
		MonsterTeamData monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(battleId);
		if (monsterTeamDataById != null && !monsterTeamDataById.剧情杀.Contains("TRUE"))
		{
			monsterTeamDataById.剧情杀.Contains("True");
		}
		BattleData battleData = new BattleData();
		BattleData battleData2 = new BattleData();
		battleData.SetAvatar(null);
		battleData.SetName(playerData2.firstName + playerData2.lastName);
		if (battleId == 0)
		{
			battleData.SetPos(0f, -5.71f);
		}
		else
		{
			battleData.SetPos(monsterTeamDataById.角色初始位置X, monsterTeamDataById.角色初始位置Y);
		}
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		string cw_r = null;
		string cw_f = null;
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		int num = 0;
		if (playerData2.m_myWxSkillList != null && playerData2.m_myWxSkillList.Count > 0)
		{
			foreach (int key in playerData2.m_myWxSkillList.Keys)
			{
				num = key;
				if (playerData.m_allOnSkillList != null && dicBattleWuxueToSkillData.ContainsKey(num) && !string.IsNullOrEmpty(dicBattleWuxueToSkillData[num].Skill))
				{
					List<string> list5 = new List<string>();
					list5 = list5.GetNumList(dicBattleWuxueToSkillData[num].Skill, ';');
					for (int i = 0; i < list5.Count; i++)
					{
						if (playerData.m_allOnSkillList.Contains(list5[i]) && dicBattleSkillData.ContainsKey(list5[i]) && dicBattleSkillData[list5[i]].ActiveType == BattleSkillActiveType.被动)
						{
							list2.Add(list5[i]);
						}
					}
				}
				foreach (int key2 in playerData2.m_myWxSkillList[key].Keys)
				{
					switch (key2)
					{
					case 1:
						text = playerData2.m_myWxSkillList[key][key2];
						break;
					case 2:
						text2 = playerData2.m_myWxSkillList[key][key2];
						break;
					case 3:
						text3 = playerData2.m_myWxSkillList[key][key2];
						break;
					}
				}
			}
		}
		text4 = playerData2.m_tongyongR;
		text5 = playerData2.m_tongyongF;
		if (playerData2.m_myNxSkillList != null && playerData2.m_myNxSkillList.Count > 0)
		{
			foreach (int key3 in playerData2.m_myNxSkillList.Keys)
			{
				cw_r = key3.ToString();
				if (playerData.m_allOnSkillList == null || !dicBattleWuxueToSkillData.ContainsKey(key3) || string.IsNullOrEmpty(dicBattleWuxueToSkillData[key3].Skill))
				{
					continue;
				}
				List<string> list6 = new List<string>();
				list6 = list6.GetNumList(dicBattleWuxueToSkillData[key3].Skill, ';');
				for (int j = 0; j < list6.Count; j++)
				{
					if (playerData.m_allOnSkillList.Contains(list6[j]) && dicBattleSkillData.ContainsKey(list6[j]) && dicBattleSkillData[list6[j]].ActiveType == BattleSkillActiveType.被动)
					{
						list3.Add(list6[j]);
					}
				}
			}
		}
		if (playerData2.m_myQgSkillList != null && playerData2.m_myQgSkillList.Count > 0)
		{
			foreach (int key4 in playerData2.m_myQgSkillList.Keys)
			{
				cw_f = key4.ToString();
				if (playerData.m_allOnSkillList == null || !dicBattleWuxueToSkillData.ContainsKey(key4) || string.IsNullOrEmpty(dicBattleWuxueToSkillData[key4].Skill))
				{
					continue;
				}
				List<string> list7 = new List<string>();
				list7 = list7.GetNumList(dicBattleWuxueToSkillData[key4].Skill, ';');
				for (int k = 0; k < list7.Count; k++)
				{
					if (playerData.m_allOnSkillList.Contains(list7[k]) && dicBattleSkillData.ContainsKey(list7[k]) && dicBattleSkillData[list7[k]].ActiveType == BattleSkillActiveType.被动)
					{
						list4.Add(list7[k]);
					}
				}
			}
		}
		if (!Singleton<GDataManager>.Instance.CheckLeanSkillId(text))
		{
			text = null;
		}
		if (!Singleton<GDataManager>.Instance.CheckLeanSkillId(text2))
		{
			text2 = null;
		}
		if (!Singleton<GDataManager>.Instance.CheckLeanSkillId(text3))
		{
			text3 = null;
		}
		if (!Singleton<GDataManager>.Instance.CheckLeanSkillId(text4))
		{
			text4 = null;
		}
		if (!Singleton<GDataManager>.Instance.CheckLeanSkillId(text5))
		{
			text5 = null;
		}
		battleData.SetSkillList(text, text2, text3, text4, text5, cw_r, cw_f, (playerData2.yaoPinC.ToString() == "0") ? null : playerData2.yaoPinC.ToString(), (playerData2.yaoPinV.ToString() == "0") ? null : playerData2.yaoPinV.ToString());
		battleData.SetPassivitySkillList(list2, list3, list4);
		battleData.SetValue(playerData2.roleAttribute.attributeWl + playerData2.attributeWl_Other, playerData2.roleAttribute.attributeSf + playerData2.attributeSf_Other, playerData2.roleAttribute.attributeJg + playerData2.attributeJg_Other, playerData2.roleAttribute.attributeNx + playerData2.attributeNx_Other, playerData2.roleAttribute.attributeWx + playerData2.attributeWx_Other, playerData2.roleAttribute.move, playerData2.roleAttribute.blood, playerData2.roleAttribute.strengthRecovery, playerData2.roleAttribute.njgrowth, playerData2.attribute, playerData2.roleAttribute.MianShang, playerData2.roleAttribute.PoJia, num, 80, playerData2.roleAttribute);
		if (playerData2.m_myXinJue != null)
		{
			List<int> list8 = new List<int>();
			foreach (int key5 in playerData2.m_myXinJue.Keys)
			{
				if (playerData2.m_myXinJue[key5] != 0)
				{
					list8.Add(playerData2.m_myXinJue[key5]);
				}
			}
			battleData.SetXinJueList(new List<int>(list8));
		}
		battleData.SetName(playerData2.firstName + playerData2.lastName);
		List<MyItemData> list9 = new List<MyItemData>();
		List<MyEuipData> list10 = new List<MyEuipData>();
		List<MyItemData> list11 = new List<MyItemData>();
		List<MyItemData> list12 = new List<MyItemData>();
		if (battleId != 0)
		{
			List<string> list13 = new List<string>();
			list13 = list13.GetNumList(monsterTeamDataById.award, ';');
			for (int l = 0; l < list13.Count; l++)
			{
				if (string.IsNullOrEmpty(list13[l]))
				{
					continue;
				}
				List<int> list14 = new List<int>();
				list14 = list14.GetNumList(list13[l], '+');
				if (list14.Count >= 2)
				{
					MyItemData myItemData = new MyItemData();
					myItemData.itemId = list14[0];
					myItemData.count = list14[1];
					if (Singleton<GDataManager>.Instance.playerData.isSandBoxMode && monsterTeamDataById != null && monsterTeamDataById.isRefreshBoss && myItemData.itemId == 1001)
					{
						myItemData.count *= 6;
					}
					list9.Add(myItemData);
				}
			}
		}
		if (Singleton<GDataManager>.Instance.playerData.isSandBoxMode && monsterTeamDataById != null && monsterTeamDataById.isRefreshBoss)
		{
			MyItemData myItemData2 = new MyItemData();
			myItemData2.itemId = 1005;
			myItemData2.count = 1260;
			list9.Add(myItemData2);
		}
		Dictionary<NPCData, List<int>> dictionary = new Dictionary<NPCData, List<int>>();
		for (int m = 0; m < npcDataList.Count; m++)
		{
			if (!isDropGear)
			{
				break;
			}
			if (enemyCount > 0 && m >= enemyCount)
			{
				break;
			}
			if (npcDataList[m].listEquip != null)
			{
				List<int> list15 = new List<int>();
				foreach (int key6 in npcDataList[m].listEquip.Keys)
				{
					int num2 = 0;
					if (npcDataList[m].listDiaoEquip != null && npcDataList[m].listDiaoEquip.ContainsKey(key6))
					{
						num2 = npcDataList[m].listDiaoEquip[key6];
					}
					if (num2 != 0 && Random.Range(0, 100) < num2)
					{
						MyItemData myItemData3 = new MyItemData();
						myItemData3.itemId = npcDataList[m].listEquip[key6].quipId;
						myItemData3.count = 1;
						list12.Add(myItemData3);
						list15.Add(myItemData3.itemId);
						list10.Add(npcDataList[m].listEquip[key6]);
					}
				}
				dictionary[npcDataList[m]] = list15;
			}
			if (battleId != 0)
			{
				continue;
			}
			if (npcDataList[m].miJiitemList != null)
			{
				for (int n = 0; n < npcDataList[m].miJiitemList.Count; n++)
				{
					MyItemData myItemData4 = new MyItemData();
					myItemData4.itemId = npcDataList[m].miJiitemList[n].itemId;
					myItemData4.count = 1;
					list12.Add(myItemData4);
					list11.Add(npcDataList[m].miJiitemList[n]);
				}
			}
			if (npcDataList[m].itemList == null)
			{
				continue;
			}
			foreach (int key7 in npcDataList[m].itemList.Keys)
			{
				MyItemData myItemData5 = new MyItemData();
				myItemData5.itemId = key7;
				myItemData5.count = npcDataList[m].itemList[key7];
				list9.Add(myItemData5);
			}
		}
		battleData.SetReward(list9, sjNpc ? 1 : 0);
		battleData.SetSex(playerData2.sex);
		battleData.SetReward_other(list10, list11, list12);
		GEquipData gEquipData = null;
		MyEuipData euipOnWear = playerData.GetEuipOnWear(EquipType.武器);
		if (euipOnWear != null)
		{
			gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(euipOnWear.quipId);
			if (gEquipData != null)
			{
				battleData.WeaponType = gEquipData.子类;
				battleData.WeaponName = gEquipData.皮肤;
			}
		}
		battleData.equipDict = playerData.myEuipList;
		list.Add(battleData);
		battleData2 = battleData;
		for (int num3 = 0; num3 < npcDataList.Count; num3++)
		{
			text = null;
			text2 = null;
			text3 = null;
			text4 = null;
			text5 = null;
			cw_r = null;
			cw_f = null;
			List<string> list16 = new List<string>();
			List<string> list17 = new List<string>();
			List<string> list18 = new List<string>();
			if (npcDataList[num3].m_myWxSkillList != null && npcDataList[num3].m_myWxSkillList.Count > 0)
			{
				foreach (int key8 in npcDataList[num3].m_myWxSkillList.Keys)
				{
					num = key8;
					if (npcDataList[num3].m_allOnSkillList != null && dicBattleWuxueToSkillData.ContainsKey(key8) && !string.IsNullOrEmpty(dicBattleWuxueToSkillData[key8].Skill))
					{
						List<string> list19 = new List<string>();
						list19 = list19.GetNumList(dicBattleWuxueToSkillData[num].Skill, ';');
						for (int num4 = 0; num4 < list19.Count; num4++)
						{
							if (npcDataList[num3].m_allOnSkillList.Contains(list19[num4]) && dicBattleSkillData.ContainsKey(list19[num4]) && dicBattleSkillData[list19[num4]].ActiveType == BattleSkillActiveType.被动)
							{
								list16.Add(list19[num4]);
							}
						}
					}
					foreach (int key9 in npcDataList[num3].m_myWxSkillList[key8].Keys)
					{
						switch (key9)
						{
						case 1:
							if (npcDataList[num3].m_allOpenSkillList.Contains(npcDataList[num3].m_myWxSkillList[key8][key9]))
							{
								text = npcDataList[num3].m_myWxSkillList[key8][key9];
							}
							break;
						case 2:
							if (npcDataList[num3].m_allOpenSkillList.Contains(npcDataList[num3].m_myWxSkillList[key8][key9]))
							{
								text2 = npcDataList[num3].m_myWxSkillList[key8][key9];
							}
							break;
						case 3:
							if (npcDataList[num3].m_allOpenSkillList.Contains(npcDataList[num3].m_myWxSkillList[key8][key9]))
							{
								text3 = npcDataList[num3].m_myWxSkillList[key8][key9];
							}
							break;
						}
					}
				}
			}
			text4 = npcDataList[num3].m_tongyongR;
			text5 = npcDataList[num3].m_tongyongF;
			if (npcDataList[num3].m_myNxSkillList != null && npcDataList[num3].m_myNxSkillList.Count > 0)
			{
				foreach (int key10 in npcDataList[num3].m_myNxSkillList.Keys)
				{
					cw_r = key10.ToString();
					if (npcDataList[num3].m_allOnSkillList == null || !dicBattleWuxueToSkillData.ContainsKey(key10) || string.IsNullOrEmpty(dicBattleWuxueToSkillData[key10].Skill))
					{
						continue;
					}
					List<string> list20 = new List<string>();
					list20 = list20.GetNumList(dicBattleWuxueToSkillData[key10].Skill, ';');
					for (int num5 = 0; num5 < list20.Count; num5++)
					{
						if (npcDataList[num3].m_allOnSkillList.Contains(list20[num5]) && dicBattleSkillData.ContainsKey(list20[num5]) && dicBattleSkillData[list20[num5]].ActiveType == BattleSkillActiveType.被动)
						{
							list17.Add(list20[num5]);
						}
					}
				}
			}
			if (npcDataList[num3].m_myQgSkillList != null && npcDataList[num3].m_myQgSkillList.Count > 0)
			{
				foreach (int key11 in npcDataList[num3].m_myQgSkillList.Keys)
				{
					cw_f = key11.ToString();
					if (npcDataList[num3].m_allOnSkillList == null || !dicBattleWuxueToSkillData.ContainsKey(key11) || string.IsNullOrEmpty(dicBattleWuxueToSkillData[key11].Skill))
					{
						continue;
					}
					List<string> list21 = new List<string>();
					list21 = list21.GetNumList(dicBattleWuxueToSkillData[key11].Skill, ';');
					for (int num6 = 0; num6 < list21.Count; num6++)
					{
						if (npcDataList[num3].m_allOnSkillList.Contains(list21[num6]) && dicBattleSkillData.ContainsKey(list21[num6]) && dicBattleSkillData[list21[num6]].ActiveType == BattleSkillActiveType.被动)
						{
							list18.Add(list21[num6]);
						}
					}
				}
			}
			battleData = new BattleData();
			battleData.SetAvatar(npcDataList[num3].avatarName);
			battleData.武器类型Id = (int)npcDataList[num3].GetWeaponTypeSmall();
			battleData.SetIsBoss(npcDataList[num3].boss);
			if (battleId != 0)
			{
				if (monsterTeamDataById != null)
				{
					List<string> list22 = new List<string>();
					list22 = list22.GetNumList(monsterTeamDataById.怪物出现位置, ';');
					battleData.SetPos(1f + (float)num3 * 0.25f, -5.71f);
					for (int num7 = 0; num7 < list22.Count; num7++)
					{
						list22[num7] = list22[num7].Replace("\n", "");
						list22[num7] = list22[num7].Replace("\\n", "");
						string[] array = list22[num7].Split(',');
						if (array.Length >= 2 && num7 == num3)
						{
							float result = 0f;
							float result2 = 0f;
							float.TryParse(array[0], out result);
							float.TryParse(array[1], out result2);
							battleData.SetPos(result, result2);
							break;
						}
					}
				}
			}
			else
			{
				battleData.SetPos(-5f + (float)num3 * 3f, -5.697f - (float)num3 * 1f);
			}
			battleData.SetValue(npcDataList[num3].roleAttribute.attributeWl + npcDataList[num3].attributeWl_Other, npcDataList[num3].roleAttribute.attributeSf + npcDataList[num3].attributeSf_Other, npcDataList[num3].roleAttribute.attributeJg + npcDataList[num3].attributeJg_Other, npcDataList[num3].roleAttribute.attributeNx + npcDataList[num3].attributeNx_Other, npcDataList[num3].roleAttribute.attributeWx + npcDataList[num3].attributeWx_Other, npcDataList[num3].roleAttribute.move, npcDataList[num3].roleAttribute.blood, npcDataList[num3].roleAttribute.strengthRecovery, npcDataList[num3].roleAttribute.njgrowth, npcDataList[num3].attribute, npcDataList[num3].roleAttribute.MianShang, npcDataList[num3].roleAttribute.PoJia, num, npcDataList[num3].battleAI, npcDataList[num3].roleAttribute);
			battleData.SetSkillList(text, text2, text3, text4, text5, cw_r, cw_f, null, null);
			battleData.SetPassivitySkillList(list16, list17, list18);
			if (npcDataList[num3].skinAnimal != null && npcDataList[num3].skinAnimal.Equals("0"))
			{
				npcDataList[num3].skinAnimal = null;
			}
			if (StringTool.IsNoNullOrEmptyOrZero(npcDataList[num3].skinAnimal))
			{
				battleData.SetName(npcDataList[num3].battleName);
			}
			else
			{
				battleData.SetName(npcDataList[num3].name);
			}
			battleData.SkinNameAnimal = npcDataList[num3].skinAnimal;
			battleData.攻击欲望 = npcDataList[num3].atkDesire;
			battleData.游走时间 = npcDataList[num3].moveTime;
			battleData.战斗头像 = npcDataList[num3].battleHeader;
			battleData.格挡欲望 = npcDataList[num3].gedangDesire;
			battleData.闪避欲望 = npcDataList[num3].shanbiDesire;
			battleData.弹反欲望 = npcDataList[num3].tanfanDesire;
			battleData.monsterId = npcDataList[num3].battleId;
			if (npcDataList[num3].m_myXinJue != null)
			{
				List<int> list23 = new List<int>();
				foreach (int key12 in npcDataList[num3].m_myXinJue.Keys)
				{
					if (npcDataList[num3].m_myXinJue[key12] != 0)
					{
						list23.Add(npcDataList[num3].m_myXinJue[key12]);
					}
				}
				battleData.SetXinJueList(new List<int>(list23));
			}
			List<MyItemData> rewardData = new List<MyItemData>();
			List<MyEuipData> list24 = new List<MyEuipData>();
			List<MyItemData> list25 = new List<MyItemData>();
			List<MyItemData> list26 = new List<MyItemData>();
			if (npcDataList[num3].listEquip != null)
			{
				foreach (int key13 in npcDataList[num3].listEquip.Keys)
				{
					if (npcDataList[num3].listEquip[key13] == null)
					{
						continue;
					}
					MyItemData myItemData6 = new MyItemData();
					myItemData6.itemId = npcDataList[num3].listEquip[key13].quipId;
					myItemData6.count = 1;
					if (dictionary.ContainsKey(npcDataList[num3]) && dictionary[npcDataList[num3]].Contains(myItemData6.itemId))
					{
						list26.Add(myItemData6);
						if (yueWaiBossFirstNpc != null && yueWaiBossFirstNpc != npcDataList[num3])
						{
							MyEuipData newEuipDataByItemId = Singleton<UIRoleAttributeDataManager>.Instance.GetNewEuipDataByItemId(npcDataList[num3].listEquip[key13].quipId);
							list24.Add(newEuipDataByItemId);
							if (list10.Contains(npcDataList[num3].listEquip[key13]))
							{
								list10.Remove(npcDataList[num3].listEquip[key13]);
								list10.Add(newEuipDataByItemId);
							}
						}
						else
						{
							list24.Add(npcDataList[num3].listEquip[key13]);
						}
					}
					gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myItemData6.itemId);
					if (gEquipData != null && gEquipData.GetEquipType() == GProject.EquipType.武器)
					{
						battleData.WeaponType = gEquipData.子类;
						battleData.WeaponName = gEquipData.皮肤;
					}
				}
			}
			if (npcDataList[num3].miJiitemList != null && battleId == 0)
			{
				for (int num8 = 0; num8 < npcDataList[num3].miJiitemList.Count; num8++)
				{
					MyItemData myItemData7 = new MyItemData();
					myItemData7.itemId = npcDataList[num3].miJiitemList[num8].itemId;
					myItemData7.count = 1;
					list26.Add(myItemData7);
					list25.Add(npcDataList[num3].miJiitemList[num8]);
				}
			}
			if (npcDataList[num3].itemList != null && battleId == 0)
			{
				foreach (int key14 in npcDataList[num3].itemList.Keys)
				{
					MyItemData myItemData8 = new MyItemData();
					myItemData8.itemId = key14;
					myItemData8.count = npcDataList[num3].itemList[key14];
					list9.Add(myItemData8);
				}
			}
			if (!string.IsNullOrWhiteSpace(npcDataList[num3].avatarName))
			{
				AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(npcDataList[num3].avatarName);
				if (avatarSavaData != null)
				{
					battleData.SetSex(avatarSavaData.m_sex);
				}
			}
			battleData.SetReward(rewardData, sjNpc ? 1 : 0);
			battleData.SetReward_other(list24, list25, list26);
			if (enemyCount > 0 && num3 >= enemyCount && monsterTeamDataById != null)
			{
				List<string> list27 = monsterTeamDataById.助战出现位置.ToStringList(';');
				int num9 = num3 - enemyCount;
				for (int num10 = 0; num10 < list27.Count; num10++)
				{
					if (num10 == num9)
					{
						list27[num10] = list27[num10].Trim();
						string[] array2 = list27[num10].Split(',');
						if (array2.Length >= 2)
						{
							float result3 = 0f;
							float result4 = 0f;
							float.TryParse(array2[0], out result3);
							float.TryParse(array2[1], out result4);
							battleData.SetPos(result3, result4);
							break;
						}
					}
				}
			}
			battleData.SetIsEnemy(npcDataList[num3].battleTeamType != 2);
			battleData.Id = npcDataList[num3].battleId;
			battleData.equipDict = npcDataList[num3].listEquip;
			battleData.passiveSkillIdList = new List<int>();
			if (npcDataList[num3].roleAttribute.passiveSkillIdList != null)
			{
				foreach (int passiveSkillId in npcDataList[num3].roleAttribute.passiveSkillIdList)
				{
					BattleSkillData battleSkillDataByName = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(passiveSkillId.ToString());
					if (battleSkillDataByName != null && battleData.境界等级 >= battleSkillDataByName.attribute)
					{
						battleData.passiveSkillIdList.Add(passiveSkillId);
					}
				}
			}
			battleData.characteristicList = npcDataList[num3].characteristicNew;
			list.Add(battleData);
			npcDataList[num3].battleTeamType = 0;
		}
		battleData2.SetReward_other(list10, list11, list12);
		return list;
	}
}
