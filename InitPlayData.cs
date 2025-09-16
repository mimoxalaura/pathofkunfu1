using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GProject;
using GProject.Data;
using IEvent;
using Newtonsoft.Json;
using UnityEngine;

public class InitPlayData
{
	public static void IntItVersionData(PlayerData player)
	{
		PropertyInfo[] properties = player.GetType().GetProperties();
		bool flag = false;
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (!flag && propertyInfo.Name.Equals("m_deathNpcTouchId"))
			{
				flag = !flag;
			}
			else if (!flag)
			{
				continue;
			}
			if (flag && propertyInfo.GetCustomAttributes(typeof(JsonIgnoreAttribute), inherit: false).Length == 0 && propertyInfo.GetValue(player) == null)
			{
				object value = Activator.CreateInstance(propertyInfo.PropertyType);
				propertyInfo.SetValue(player, value);
			}
		}
		if (player.m_allBattle == null)
		{
			player.m_allBattle = new Dictionary<int, NPCData>();
		}
		OnPlayerDataInit(player);
	}

	public static void ExtraForNewPlayerData(PlayerData playerData)
	{
		if (playerData.m_myTfList != null)
		{
			Dictionary<int, InbornData> inbornDataDic = Singleton<GDataManager>.Instance.m_inbornDataDic;
			for (int i = 0; i < playerData.m_myTfList.Count; i++)
			{
				string[] array = null;
				switch (playerData.m_myTfList[i])
				{
				case 2007:
				{
					List<GItemData> list = Singleton<GDataManager>.Instance.dicGItemData5.Values.Where((GItemData b) => b.类型.Contains("武学研本") && b.道具名.Contains("（全本）") && b.品质 >= 5 && !b.附属名.Contains("内功") && !b.附属名.Contains("轻功")).ToList();
					if (list.Count != 0)
					{
						playerData.AddItem(list[UnityEngine.Random.Range(0, list.Count)].id, 1L, 0, showTip: false);
					}
					break;
				}
				case 2004:
				{
					int num = 0;
					array = inbornDataDic[playerData.m_myTfList[i]].c1.Split(",");
					if (array.Length >= 2)
					{
						num = (int)((float)playerData.SP * array[1].ToFloat());
					}
					playerData.SP += num;
					break;
				}
				}
			}
			Singleton<PlayerDataManager>.Instance.SetSanCaiBookState(playerData);
		}
		playerData.gameTime = 480L;
		playerData.m_bTraceWudao = false;
		if (!playerData.isSandBoxMode)
		{
			playerData.AddItem(908175, 5L, 0, showTip: false);
		}
		if (playerData.m_myTfList.Contains(4003))
		{
			playerData.sliver += 20000L;
		}
		Singleton<PlayerDataManager>.Instance.AddQingJi(1);
		Singleton<PlayerDataManager>.Instance.AddZhongji(1);
	}

	private static void OnPlayerDataInit(PlayerData playerData)
	{
		playerData.GiveDLCItems();
		playerData.UpdatePlayerModDataOnEnterGame();
		playerData.RepairJiaoQing();
		GamePlaySingleton<GymsManager>.Instance.ReBindStaffNpcData();
		Singleton<NpcManager>.Instance.RepairAllBossNpcData();
		if (playerData.monsterZbSuijI == 0)
		{
			GamePlaySingleton<WorldEvolutionManager>.Instance.GoSetAllJqNpcData(changeZb: true);
		}
		Singleton<NpcManager>.Instance.RepairAllNpcInvalidItems();
		Singleton<NpcManager>.Instance.RepairAllTouchNpcData();
		GamePlaySingleton<WorldEvolutionManager>.Instance.InitSjNpcFromTouch();
		RoleAttributeData roleAttributeData = (playerData.startRoleAttribute = GetStartMyData(playerData));
		playerData.m_gjOutList[10] = (int)((float)roleAttributeData.attack * 0.5f);
		playerData.m_fyOutList[10] = (int)((float)roleAttributeData.defensive * 0.5f);
		playerData.m_qxsxList[10] = roleAttributeData.blood;
		playerData.m_mzList[10] = roleAttributeData.hit;
		playerData.m_sdList[10] = roleAttributeData.move;
		playerData.m_sbList[10] = roleAttributeData.dodge;
		playerData.m_tizzList[10] = roleAttributeData.strength;
		playerData.m_tihfList[10] = roleAttributeData.strengthRecovery;
		playerData.m_njzzList[10] = roleAttributeData.njgrowth;
		playerData.m_cszqList[10] = roleAttributeData.zhenQ;
		playerData.m_zqsxfList[10] = roleAttributeData.zhenQSx;
		playerData.m_bjshfList[10] = (int)roleAttributeData.mBaoShang;
		playerData.m_bjjmfList[10] = (int)roleAttributeData.mJianBao;
		playerData.m_gjOutNeiList[10] = (int)((float)roleAttributeData.attack * 0.5f);
		playerData.m_fyOutNeiList[10] = (int)((float)roleAttributeData.defensive * 0.5f);
		if (playerData.cookLv != null && playerData.cookLv.Count == 0)
		{
			for (int i = 1; i < 4; i++)
			{
				playerData.cookLv[i] = 1;
			}
		}
		if (playerData.cookExp != null && playerData.cookExp.Count == 0)
		{
			for (int j = 1; j < 4; j++)
			{
				playerData.cookExp[j] = 0;
			}
		}
		if (!playerData.cookLv.ContainsKey(4))
		{
			playerData.cookLv[4] = 1;
			playerData.cookExp[4] = 0;
		}
		Dictionary<int, int> wqzy = playerData.wqzy;
		if (wqzy != null)
		{
			int num = 0;
			foreach (KeyValuePair<int, int> item in wqzy)
			{
				if (item.Key != 7 && item.Key != 8 && item.Value >= 300)
				{
					num++;
				}
			}
			if (num >= 1)
			{
				EventSystem.Fire(EventName.OnChengJiu, ChengJiuType.ChengJiu_25);
			}
			if (num >= 3)
			{
				EventSystem.Fire(EventName.OnChengJiu, ChengJiuType.ChengJiu_26);
			}
			if (num >= 10)
			{
				EventSystem.Fire(EventName.OnChengJiu, ChengJiuType.ChengJiu_27);
			}
		}
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		if (playerData.m_nPCDataDic == null)
		{
			return;
		}
		foreach (KeyValuePair<int, NPCData> item2 in playerData.m_nPCDataDic)
		{
			if (item2.Value.inTeam == PlayerTeamType.Player || !item2.Value.IsAlive() || !item2.Value.CanJoinBattle() || item2.Value.attribute == 0 || item2.Value.IsGetWeapon())
			{
				continue;
			}
			foreach (KeyValuePair<int, Dictionary<int, string>> myWxSkill in item2.Value.m_myWxSkillList)
			{
				if (dicBattleWuxueToSkillData.ContainsKey(myWxSkill.Key))
				{
					MyEuipData myEuipData = new MyEuipData();
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "1")
					{
						myEuipData.quipId = 101001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "2")
					{
						myEuipData.quipId = 102001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "3")
					{
						myEuipData.quipId = 103001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "4")
					{
						myEuipData.quipId = 104001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "5")
					{
						myEuipData.quipId = 105001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "6")
					{
						myEuipData.quipId = 106001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "9")
					{
						myEuipData.quipId = 109001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "10")
					{
						myEuipData.quipId = 110001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "11")
					{
						myEuipData.quipId = 111001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "12")
					{
						myEuipData.quipId = 112001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "13")
					{
						myEuipData.quipId = 113001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "14")
					{
						myEuipData.quipId = 114001 + (item2.Value.attribute - 1);
					}
					if (dicBattleWuxueToSkillData[myWxSkill.Key].weapon == "15")
					{
						myEuipData.quipId = 115001 + (item2.Value.attribute - 1);
					}
					MyEuipData euipDAttributeBaseData = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(myEuipData, item2.Value.attribute);
					myEuipData.quality = euipDAttributeBaseData.quality;
					myEuipData.guid = MyEuipData.GetNewGuid();
					myEuipData.addAtributeZhu = euipDAttributeBaseData.addAtributeZhu;
					myEuipData.addAtributeFu = euipDAttributeBaseData.addAtributeFu;
					myEuipData.addAtributeFuShow = euipDAttributeBaseData.addAtributeFuShow;
					myEuipData.zhuShuXingType = euipDAttributeBaseData.zhuShuXingType;
					item2.Value.listEquip[2] = myEuipData;
					item2.Value.listDiaoEquip[2] = 50;
					break;
				}
			}
		}
	}

	private static RoleAttributeData GetStartMyData(PlayerData playerData)
	{
		return new RoleAttributeData
		{
			attributeWl = playerData.attributeWl_Start,
			attributeJg = playerData.attributeJg_Start,
			attributeSf = playerData.attributeSf_Start,
			attributeNx = playerData.attributeNx_Start,
			attributeWx = playerData.attributeWx_Start,
			attack = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[26].c1,
			move = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[27].c1,
			hit = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[28].c1,
			dodge = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[29].c1,
			defensive = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[30].c1,
			blood = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[31].c1,
			bloodRecovery = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[32].c1,
			strength = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[36].c1,
			strengthRecovery = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[33].c1,
			njgrowth = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[34].c1,
			zhenQSx = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[47].c1,
			zhenQ = 0,
			mBaoShang = (int)(Singleton<GDataManager>.Instance.m_worldParameterDataDic[45].c1 * 10f),
			mJianBao = (int)(Singleton<GDataManager>.Instance.m_worldParameterDataDic[46].c1 * 10f)
		};
	}
}
