using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using GProject;
using GProject.Data;
using IEvent;
using Manager;
using UI.UIRoleAttribute;
using UnityEngine;

public class PlayerDataManager : Singleton<PlayerDataManager>
{
	private NPCData teamNpcData;

	private List<string> hasRandomSkillIDList = new List<string>();

	public bool GetItemInPlayerOnBody(int itemId)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		foreach (int key in playerData.myEuipList.Keys)
		{
			if (playerData.myEuipList[key] != null && playerData.myEuipList[key].quipId == itemId)
			{
				return true;
			}
		}
		return false;
	}

	public Dictionary<int, List<LimitMapPos>> GetDicLimitMapPos()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.dicNoFlyMapPos == null)
		{
			playerData.dicNoFlyMapPos = new Dictionary<int, List<LimitMapPos>>();
		}
		return playerData.dicNoFlyMapPos;
	}

	public void AddNoFlyMapPos(int map, int x, int y)
	{
		LimitMapPos limitMapPos = new LimitMapPos();
		limitMapPos.map = map;
		limitMapPos.x = x;
		limitMapPos.y = y;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData != null)
		{
			GetDicLimitMapPos();
			List<LimitMapPos> value = null;
			playerData.dicNoFlyMapPos.TryGetValue(limitMapPos.map, out value);
			if (value == null)
			{
				value = new List<LimitMapPos>();
			}
			if (!value.Contains(limitMapPos))
			{
				value.Add(limitMapPos);
				playerData.dicNoFlyMapPos[limitMapPos.map] = value;
			}
		}
	}

	public void DeleteNoFlyMapPos(int map, int x, int y)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null || playerData.dicNoFlyMapPos == null || playerData.dicNoFlyMapPos.Count == 0)
		{
			return;
		}
		List<LimitMapPos> value = null;
		playerData.dicNoFlyMapPos.TryGetValue(map, out value);
		if (value == null)
		{
			return;
		}
		int count = value.Count;
		for (int i = 0; i < count; i++)
		{
			for (int j = 0; j < value.Count; j++)
			{
				if (value[j].EqualsPos(map, x, y))
				{
					value.RemoveAt(j);
					break;
				}
			}
		}
	}

	public LimitMapPos GetLimitMapPos(int map, int x, int y)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			return null;
		}
		if (playerData.dicNoFlyMapPos == null || playerData.dicNoFlyMapPos.Count == 0)
		{
			return null;
		}
		List<LimitMapPos> value = null;
		playerData.dicNoFlyMapPos.TryGetValue(map, out value);
		if (value != null)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].EqualsPos(map, x, y))
				{
					return value[i];
				}
			}
		}
		return null;
	}

	public void SetMapFrontImageShow(int mapId, string imageShowName, bool show)
	{
		mapId = MapManager.GetRealMapId(mapId);
		if (string.IsNullOrEmpty(imageShowName))
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData != null)
		{
			if (playerData.m_allMapFrontImageShow == null)
			{
				playerData.m_allMapFrontImageShow = new Dictionary<int, Dictionary<string, bool>>();
			}
			if (!playerData.m_allMapFrontImageShow.ContainsKey(mapId))
			{
				playerData.m_allMapFrontImageShow[mapId] = new Dictionary<string, bool>();
			}
			playerData.m_allMapFrontImageShow[mapId][imageShowName] = show;
			if (MapManager.Instance != null && MapManager.Instance.curretMapView != null)
			{
				MapManager.Instance.curretMapView.UpdateMapFontImageShow();
			}
		}
	}

	public void AddRoleJq(long num)
	{
		if (num != 0L)
		{
			ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, num);
		}
	}

	public bool ChangeCurrency(CurrencyStyle style, long num, bool useTipGetAward = false)
	{
		if (num == 0L)
		{
			return false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		switch (style)
		{
		case CurrencyStyle.CurrencyStyle_XiuWei:
			if (num < 0 && playerData.xiuWei < Math.Abs(num))
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "修为不足", 0L);
				return false;
			}
			playerData.xiuWei += num;
			if (num > 0)
			{
				if (useTipGetAward)
				{
					UIManager.Instance.OnGetAward(1001, num);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "EXP+" : ("修为+" + num), 0L);
				}
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "EXP-" : ("修为-" + Math.Abs(num)), 0L);
			}
			break;
		case CurrencyStyle.CurrencyStyle_Sliver:
		{
			if (num < 0 && playerData.sliver < Math.Abs(num))
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "No Money" : "银两不足", 0L);
				return false;
			}
			playerData.sliver += num;
			string param = ((num > 0) ? ("+" + num) : ("-" + Math.Abs(num)));
			if (num > 0)
			{
				if (useTipGetAward)
				{
					UIManager.Instance.OnGetAward(1001, num);
				}
				else
				{
					FunTool.ParamTips(param, num);
				}
			}
			else
			{
				FunTool.ParamTips(param, Math.Abs(num));
			}
			break;
		}
		case CurrencyStyle.CurrencyStyle_BangGx:
		{
			playerData.gangCoin += num;
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GangCoin");
			UIManager.Instance.ShowGetItemAddToList(null, (num > 0) ? $"{textByKey}+ {num}" : $"{textByKey}- {Math.Abs(num)}", 0L);
			break;
		}
		case CurrencyStyle.CurrencyStyle_SeartGx:
			if (num > 0)
			{
				playerData.sectcoin += num;
				UIManager.Instance.ShowGetItemAddToList(null, $"门派功勋+ {num}", 0L);
			}
			else
			{
				playerData.sectcoin -= num;
				UIManager.Instance.ShowGetItemAddToList(null, $"门派功勋 {num}", 0L);
			}
			break;
		case CurrencyStyle.CurrencyStyle_AreaPrestige:
			AreaPrestigeHelper.ChangeCurrentAreaPrestige(num);
			break;
		case CurrencyStyle.Skill_AreaPrestige:
			if (num > 0)
			{
				playerData.SkillerShengWang += num;
				UIManager.Instance.ShowGetItemAddToList(null, $"杀手声望+ {num}", 0L);
			}
			else
			{
				long num2 = Math.Abs(num);
				playerData.SkillerShengWang -= num2;
				UIManager.Instance.ShowGetItemAddToList(null, $"杀手声望- {num2}", 0L);
			}
			break;
		}
		return true;
	}

	public long GetPlayerCurrency(CurrencyStyle cStyle)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		return cStyle switch
		{
			CurrencyStyle.CurrencyStyle_XiuWei => playerData.xiuWei, 
			CurrencyStyle.CurrencyStyle_Sliver => playerData.sliver, 
			CurrencyStyle.CurrencyStyle_BangGx => playerData.gangCoin, 
			CurrencyStyle.CurrencyStyle_SeartGx => playerData.sectcoin, 
			CurrencyStyle.CurrencyStyle_AreaPrestige => AreaPrestigeHelper.GetCurrentAreaPrestige(), 
			CurrencyStyle.Skill_AreaPrestige => playerData.SkillerShengWang, 
			_ => 0L, 
		};
	}

	public bool isSatisfyPlayerCurrency(int currencyId, int num)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		return currencyId switch
		{
			1001 => playerData.xiuWei >= num, 
			1002 => playerData.sliver >= num, 
			1003 => playerData.gangCoin >= num, 
			1004 => playerData.sectcoin >= num, 
			1005 => AreaPrestigeHelper.GetCurrentAreaPrestige() >= num, 
			_ => false, 
		};
	}

	public float CalcXiuweiNeed(float originValue)
	{
		float result = originValue;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_myTfList != null)
		{
			Dictionary<int, InbornData> inbornDataDic = Singleton<GDataManager>.Instance.m_inbornDataDic;
			for (int i = 0; i < playerData.m_myTfList.Count; i++)
			{
				string[] array = null;
				if (playerData.m_myTfList[i] == 4005)
				{
					array = inbornDataDic[playerData.m_myTfList[i]].c1.Split(",");
					if (array.Length >= 2)
					{
						float num = array[1].ToFloat();
						result = originValue * (1f + num);
					}
				}
			}
		}
		return result;
	}

	public void GetData()
	{
	}

	public WeaponTypeSmall GetWeaponTypeSmall()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			return WeaponTypeSmall.None;
		}
		MyEuipData euipOnWear = playerData.GetEuipOnWear(EquipType.武器);
		if (euipOnWear != null)
		{
			int quipId = euipOnWear.quipId;
			if (Singleton<GDataManager>.Instance.dicGEquipData != null && Singleton<GDataManager>.Instance.dicGEquipData.ContainsKey(quipId))
			{
				return (WeaponTypeSmall)Singleton<GDataManager>.Instance.dicGEquipData[quipId].子类;
			}
		}
		return WeaponTypeSmall.拳掌;
	}

	public int GetWeaponTypeSpeed()
	{
		int weaponTypeSmall = (int)GetWeaponTypeSmall();
		Singleton<GDataManager>.Instance.m_wuqiTypeData.TryGetValue(weaponTypeSmall, out var value);
		return value?.speed ?? 1000;
	}

	public int GetWeaponTypeSpeedNPC(int id)
	{
		Singleton<GDataManager>.Instance.m_wuqiTypeData.TryGetValue(id, out var value);
		return value?.speed ?? 1000;
	}

	public void CheckMapBuffer()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null || playerData.mapBufferList == null)
		{
			return;
		}
		List<string> list = new List<string>();
		if (playerData.mapBufferList == null)
		{
			playerData.mapBufferList = new Dictionary<string, long>();
		}
		foreach (string key in playerData.mapBufferList.Keys)
		{
			MapBufferData mapBufferData = Singleton<GDataManager>.Instance.GetMapBufferData(key);
			if (mapBufferData == null)
			{
				continue;
			}
			int time = mapBufferData.GetTime();
			if (time != -1)
			{
				long num = playerData.gameTime - playerData.mapBufferList[key];
				num = ((num <= 0) ? 0 : num);
				if (time - num <= 0)
				{
					list.Add(key);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (string item in list)
		{
			if (playerData.mapBufferList.ContainsKey(item))
			{
				playerData.mapBufferList.Remove(item);
			}
		}
		EventSystem.Fire(EventName.UpDateMapBuff);
	}

	public void SetMapBuffer(string bufferId, bool show)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.mapBufferList == null)
		{
			playerData.mapBufferList = new Dictionary<string, long>();
		}
		if (playerData.mapBufferList.ContainsKey(bufferId))
		{
			if (!show)
			{
				playerData.mapBufferList.Remove(bufferId);
			}
			else
			{
				playerData.mapBufferList[bufferId] = playerData.gameTime;
			}
		}
		else if (show)
		{
			playerData.mapBufferList[bufferId] = playerData.gameTime;
		}
		EventSystem.Fire(EventName.UpDateMapBuff);
		if (show)
		{
			EventSystem.Fire(EventName.OnAddPlayerMapBuff, int.Parse(bufferId));
		}
	}

	public void SetMapBuffer(string bufferId, bool show, NPCData npcData)
	{
		SetMapBuffer(bufferId, show, npcData, Singleton<GDataManager>.Instance.playerData.gameTime);
	}

	public void SetMapBuffer(string bufferId, bool show, NPCData npcData, long time)
	{
		if (npcData.mapBufferList == null)
		{
			npcData.mapBufferList = new Dictionary<string, long>();
		}
		if (npcData.mapBufferList.ContainsKey(bufferId))
		{
			if (!show)
			{
				npcData.mapBufferList.Remove(bufferId);
			}
			else
			{
				npcData.mapBufferList[bufferId] = time;
			}
		}
		else if (show)
		{
			npcData.mapBufferList[bufferId] = time;
		}
		EventSystem.Fire(EventName.UpdateNpcBuffer);
	}

	public TouchData AddTouchData(string touchName, string touchIconName, AddTouchDataType type, string specialCs, int mapId, int pointX, int pointY, string touchSceneIconName = "", TsTouchData tsdata = null)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		TouchData touchData = new TouchData();
		touchData.name = Singleton<GDataManager>.Instance.GetLangText(touchName);
		touchData.imageTile = touchIconName;
		touchData.addTouchDataType = (int)type;
		touchData.specialCs = specialCs;
		touchData.posX = pointX;
		touchData.posY = pointY;
		if (tsdata != null)
		{
			touchData.posMoveX = tsdata.touchScenePosX;
			touchData.posMoveY = tsdata.touchScenePosY;
			touchData.isSpine = tsdata.isSpineName;
			touchData.iconOrder = tsdata.sortingOrder;
		}
		touchData.touchType = 0;
		touchData.id = 6;
		touchData.imageScene = touchSceneIconName;
		if (playerData.addNewTouchData == null)
		{
			playerData.addNewTouchData = new Dictionary<int, List<TouchData>>();
		}
		mapId = MapManager.GetRealMapId(mapId);
		if (playerData.addNewTouchData.ContainsKey(mapId))
		{
			playerData.addNewTouchData[mapId].Add(touchData);
		}
		else
		{
			playerData.addNewTouchData[mapId] = new List<TouchData> { touchData };
		}
		EventSystem.Fire(EventName.UpDateTsSceneImage, arg1: true);
		return touchData;
	}

	public void RemoveTouchData(int mapId, TouchData data, bool reMoveAll = false)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.addNewTouchData == null)
		{
			return;
		}
		mapId = MapManager.GetRealMapId(mapId);
		if (!playerData.addNewTouchData.ContainsKey(mapId) || !playerData.addNewTouchData[mapId].Contains(data))
		{
			return;
		}
		if (reMoveAll)
		{
			int count = playerData.addNewTouchData[mapId].Count;
			for (int i = 0; i < count; i++)
			{
				TouchData touchData = null;
				foreach (TouchData item in playerData.addNewTouchData[mapId])
				{
					if (item.posX == data.posX && item.posY == data.posY)
					{
						touchData = item;
						break;
					}
				}
				if (touchData != null)
				{
					playerData.addNewTouchData[mapId].Remove(touchData);
				}
			}
		}
		else
		{
			playerData.addNewTouchData[mapId].Remove(data);
		}
		EventSystem.Fire(EventName.UpDateTsSceneImage, arg1: true);
		EventSystem.Fire(EventName.OnUpDataTouch);
	}

	public TouchData GetSpecialTouchData(int mapId, AddTouchDataType type, Point point, string specialCs)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			return null;
		}
		if (playerData.addNewTouchData == null)
		{
			return null;
		}
		if (!playerData.addNewTouchData.TryGetValue(mapId, out var value) || value == null)
		{
			return null;
		}
		foreach (TouchData item in value)
		{
			if (item.addTouchDataType == (int)type && item.id == 6 && (item.specialCs == specialCs || (item.posMoveX == (float)point.X && item.posMoveY == (float)point.Y)))
			{
				return item;
			}
		}
		return null;
	}

	public List<TouchData> GetNpcTounchData(int mapId, Point point)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<TouchData> list = new List<TouchData>();
		if (playerData.addNewTouchData == null)
		{
			playerData.addNewTouchData = new Dictionary<int, List<TouchData>>();
		}
		else if (playerData.addNewTouchData.ContainsKey(10001) || playerData.addNewTouchData.ContainsKey(10002))
		{
			if (!playerData.addNewTouchData.ContainsKey(11000))
			{
				playerData.addNewTouchData[11000] = new List<TouchData>();
			}
			if (!playerData.addNewTouchData.ContainsKey(12000))
			{
				playerData.addNewTouchData[12000] = new List<TouchData>();
			}
			foreach (KeyValuePair<int, List<TouchData>> addNewTouchDatum in playerData.addNewTouchData)
			{
				if (addNewTouchDatum.Key == 10001)
				{
					playerData.addNewTouchData[11000].AddRange(addNewTouchDatum.Value);
				}
				if (addNewTouchDatum.Key == 10002)
				{
					playerData.addNewTouchData[12000].AddRange(addNewTouchDatum.Value);
				}
			}
			playerData.addNewTouchData.Remove(10001);
			playerData.addNewTouchData.Remove(10002);
		}
		mapId = MapManager.GetRealMapId(mapId);
		foreach (int key in playerData.addNewTouchData.Keys)
		{
			if (mapId != key)
			{
				continue;
			}
			for (int i = 0; i < playerData.addNewTouchData[key].Count; i++)
			{
				if (playerData.addNewTouchData[key][i].posX == point.X && playerData.addNewTouchData[key][i].posY == point.Y)
				{
					list.Add(playerData.addNewTouchData[key][i]);
				}
			}
			break;
		}
		return list;
	}

	public bool CheckLearnQingji(string zsName, NPCData nPCData = null)
	{
		if (string.IsNullOrEmpty(zsName))
		{
			return false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, Dictionary<int, string>> dictionary = ((nPCData == null) ? playerData.m_allQingji : nPCData.m_allQingji);
		if (dictionary == null)
		{
			return false;
		}
		foreach (Dictionary<int, string> value in dictionary.Values)
		{
			if (value.ContainsValue(zsName))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckLearnQingjiByWeapon(WeaponTypeSmall wpType, NPCData nPCData = null)
	{
		foreach (BattleQingjiSkillData value in Singleton<GDataManager>.Instance.dicBattleQingjiData.Values)
		{
			if (value.type == (int)wpType)
			{
				string[] allZhaoshi = value.GetAllZhaoshi();
				return CheckLearnQingji(allZhaoshi[0], nPCData);
			}
		}
		return false;
	}

	public bool CheckLearnZhongji(string zsName, NPCData nPCData = null)
	{
		if (string.IsNullOrEmpty(zsName))
		{
			return false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, List<string>> dictionary = ((nPCData == null) ? playerData.m_zhongjiLearned : nPCData.m_zhongjiLearned);
		if (dictionary == null)
		{
			return false;
		}
		foreach (List<string> value in dictionary.Values)
		{
			if (value.Contains(zsName))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckLearnSanxue(string zsName, NPCData nPCData = null)
	{
		if (string.IsNullOrEmpty(zsName))
		{
			return false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		return ((nPCData == null) ? playerData.m_sanxueLearned : nPCData.m_sanxueLearned)?.Contains(zsName) ?? false;
	}

	public bool CheckLearnTongshi(string zsName, NPCData nPCData = null)
	{
		if (string.IsNullOrEmpty(zsName))
		{
			return false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		return ((nPCData == null) ? playerData.m_tongYongZhaoShi : nPCData.m_tongYongZhaoShi)?.Contains(zsName) ?? false;
	}

	public bool CheckLearnWuxueZhaoshi(string zsName, NPCData nPCData = null)
	{
		if (string.IsNullOrEmpty(zsName))
		{
			return false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, List<string>> dictionary = ((nPCData == null) ? playerData.m_allSkillList : nPCData.m_allSkillList);
		if (dictionary == null)
		{
			return false;
		}
		foreach (List<string> value in dictionary.Values)
		{
			if (value.Contains(zsName))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckLearnZhaoshi(string zsName, NPCData nPCData = null)
	{
		if (string.IsNullOrEmpty(zsName))
		{
			return false;
		}
		_ = Singleton<GDataManager>.Instance.playerData;
		if (CheckLearnQingji(zsName, nPCData))
		{
			return true;
		}
		if (CheckLearnZhongji(zsName, nPCData))
		{
			return true;
		}
		if (CheckLearnSanxue(zsName, nPCData))
		{
			return true;
		}
		if (CheckLearnTongshi(zsName, nPCData))
		{
			return true;
		}
		if (CheckLearnWuxueZhaoshi(zsName, nPCData))
		{
			return true;
		}
		return false;
	}

	public bool CheckEquipSkill(int skillId)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_myNxSkillList != null && playerData.m_myNxSkillList.ContainsKey(skillId))
		{
			return true;
		}
		if (playerData.m_myQgSkillList != null && playerData.m_myQgSkillList.ContainsKey(skillId))
		{
			return true;
		}
		if (playerData.m_myWxSkillList != null && playerData.m_myWxSkillList.ContainsKey(skillId))
		{
			return true;
		}
		return false;
	}

	public bool CheckEquipSkill(int skillID, NPCData npcData)
	{
		if (npcData == null)
		{
			return false;
		}
		if (npcData.m_myNxSkillList != null && npcData.m_myNxSkillList.ContainsKey(skillID))
		{
			return true;
		}
		if (npcData.m_myQgSkillList != null && npcData.m_myQgSkillList.ContainsKey(skillID))
		{
			return true;
		}
		if (npcData.m_myWxSkillList != null && npcData.m_myWxSkillList.ContainsKey(skillID))
		{
			return true;
		}
		return false;
	}

	public void SetCurrOperateTeamNpcData(NPCData data)
	{
		teamNpcData = data;
	}

	public bool UseItem(MyItemData myIData, Action callback = null, GameObject delGo = null, NPCData npcData = null)
	{
		if (myIData == null)
		{
			return false;
		}
		Dictionary<int, GItemData> dicItemDataAll = Singleton<GDataManager>.Instance.dicItemDataAll;
		if (!dicItemDataAll.ContainsKey(myIData.itemId))
		{
			return false;
		}
		SetCurrOperateTeamNpcData(npcData);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		GItemData iData = dicItemDataAll[myIData.itemId];
		if (iData.GetItemType() == GProject.ItemType.艺能)
		{
			if (Singleton<GDataManager>.Instance.playerData.dicCookBook == null)
			{
				Singleton<GDataManager>.Instance.playerData.dicCookBook = new Dictionary<ECookType, List<int>>();
			}
			string[] array = iData.使用效果.Split(',');
			if (array.Length == 2)
			{
				int cookid = int.Parse(array[1]);
				Dictionary<int, CookBookData> dicCookBookData = Singleton<GDataManager>.Instance.dicCookBookData;
				if (dicCookBookData.ContainsKey(cookid))
				{
					CookBookData cookBookData = dicCookBookData[cookid];
					ECookType cooktype = (ECookType)cookBookData.type;
					if (!Singleton<GDataManager>.Instance.playerData.dicCookBook.ContainsKey(cooktype))
					{
						Singleton<GDataManager>.Instance.playerData.dicCookBook[cooktype] = new List<int>();
					}
					if (!Singleton<GDataManager>.Instance.playerData.dicCookBook[cooktype].Contains(cookid))
					{
						ShowUseBar(delegate
						{
							EventSystem.Fire(EventName.PlaySound, "12017");
							playerData.RemoveItem(myIData);
							UIManager.Instance.ShowGetItemAddToList(null, iData.道具名 + "学习成功", 0L);
							Singleton<GDataManager>.Instance.playerData.dicCookBook[cooktype].Add(cookid);
							_ = delGo != null;
							callback?.Invoke();
							EventSystem.Fire(EventName.UpdateBagItem);
						});
					}
					else
					{
						UIManager.Instance.ShowGetItemAddToList(null, iData.道具名 + "已经学习", 0L);
						_ = delGo != null;
						callback?.Invoke();
					}
				}
				else
				{
					Debug.LogError($"{iData.id}配方cookid错误{cookid}");
				}
			}
			return true;
		}
		if (iData.mapBuff > 0)
		{
			Dictionary<string, long> dictionary = npcData?.mapBufferList ?? playerData.mapBufferList;
			if (dictionary == null)
			{
				UIManager.Instance.ShowGetItemAddToList(null, iData.buffTxt, 0L);
				return false;
			}
			if (!dictionary.ContainsKey(iData.mapBuff.ToString()))
			{
				UIManager.Instance.ShowGetItemAddToList(null, iData.buffTxt, 0L);
				return false;
			}
		}
		Dictionary<int, BattleWuxueToSkillData> dataList = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		string[] array2 = iData.使用效果.Split(';');
		if (array2.Length >= 2)
		{
			int num = int.Parse(array2[0]);
			int skillId = int.Parse(array2[1]);
			switch (num)
			{
			case 1:
				if (!dataList.ContainsKey(skillId))
				{
					return false;
				}
				ShowUseBar(delegate
				{
					if (npcData != null && npcData.m_allSkillList == null)
					{
						npcData.m_allSkillList = new Dictionary<int, List<string>>();
					}
					Dictionary<int, List<string>> dictionary2 = ((npcData == null) ? playerData.m_allSkillList : npcData.m_allSkillList);
					if (!dictionary2.ContainsKey(skillId))
					{
						dictionary2[skillId] = new List<string>();
					}
					BattleWuxueToSkillData battleWuxueToSkillData = dataList[skillId];
					battleWuxueToSkillData.Skill.Split(';');
					Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
					List<string> list2 = new List<string>();
					list2.AddRange(myIData.zhudongId);
					List<string> beidongSkill = battleWuxueToSkillData.GetBeidongSkill();
					foreach (string item in list2)
					{
						if (!dictionary2[skillId].Contains(item))
						{
							dictionary2[skillId].Add(item);
							LearnWuxueZhaoshi(item);
						}
						List<string> list3 = ((npcData == null) ? playerData.m_allOnSkillList : npcData.m_allOpenSkillList);
						if (list3 == null)
						{
							list3 = new List<string>();
						}
						if (!list3.Contains(item) && dicBattleSkillData[item].attribute <= (npcData?.attribute ?? playerData.attribute))
						{
							list3.Add(item);
							GamePlaySingleton<WorldEvolutionControl>.Instance.SetSkillZosYi(item, npcData);
						}
					}
					List<string> list4 = new List<string>();
					for (int i = 0; i < beidongSkill.Count; i++)
					{
						if (myIData.skillList != null)
						{
							if (myIData.skillList.Count == 0)
							{
								if (!dictionary2[skillId].Contains(beidongSkill[i]) && i < 9 && myIData.bCanTrue == 0)
								{
									list4.Add(beidongSkill[i]);
								}
							}
							else if (myIData.skillList.Contains(i) && !dictionary2[skillId].Contains(beidongSkill[i]))
							{
								list4.Add(beidongSkill[i]);
							}
						}
					}
					foreach (string item2 in list4)
					{
						Singleton<PlayerDataManager>.Instance.LearnWuxueZhaoshi(item2);
					}
					dictionary2[skillId].AddRange(list4);
					AddNpcLove(myIData, npcData);
					playerData.RemoveItem(myIData);
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Success" : "秘籍修习成功", 0L);
					EventSystem.Fire(EventName.UpDataMiJi);
					EventSystem.Fire(EventName.PlaySound, "12017");
					callback?.Invoke();
				});
				break;
			case 2:
			{
				if (npcData != null && npcData.m_allXinJue == null)
				{
					npcData.m_allXinJue = new List<int>();
				}
				List<int> allXinJue = ((npcData == null) ? playerData.m_allXinJue : npcData.m_allXinJue);
				if (allXinJue.Contains(skillId))
				{
					UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>._instance.GetTextByKey("StudyMJTipTxt"), 0L);
					return false;
				}
				Dictionary<int, BattleXinJueData> dicBattleXinJueData = Singleton<GDataManager>.Instance.dicBattleXinJueData;
				if (!dicBattleXinJueData[skillId].skill.IsNullOrZero())
				{
					List<string> list = dicBattleXinJueData[skillId].skill.ToStringList();
					bool flag = false;
					foreach (string item3 in list)
					{
						if (CheckLearnZhaoshi(item3, npcData))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						UIManager.Instance.ShowGetItemAddToList(null, "需要先学习该武学招式", 0L);
						return false;
					}
				}
				ShowUseBar(delegate
				{
					Singleton<PlayerDataManager>.Instance.LearnWuxueZhaoshi(skillId.ToString());
					allXinJue.Add(skillId);
					playerData.RemoveItem(myIData);
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "success" : "秘籍修习成功", 0L);
					EventSystem.Fire(EventName.UpDataMiJi);
					EventSystem.Fire(EventName.PlaySound, "12017");
					callback?.Invoke();
				});
				break;
			}
			case 4:
			{
				if (npcData != null && npcData.m_tongYongZhaoShi == null)
				{
					npcData.m_tongYongZhaoShi = new List<string>();
				}
				List<string> allTongYongZhaoShi = ((npcData == null) ? playerData.m_tongYongZhaoShi : npcData.m_tongYongZhaoShi);
				if (allTongYongZhaoShi.Contains(skillId.ToString()))
				{
					UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>._instance.GetTextByKey("StudyMJTipTxt"), 0L);
					return false;
				}
				ShowUseBar(delegate
				{
					Singleton<PlayerDataManager>.Instance.LearnWuxueZhaoshi(skillId.ToString());
					allTongYongZhaoShi.Add(skillId.ToString());
					if (npcData == null)
					{
						playerData.AutoEquipTongshi(skillId.ToString());
					}
					else
					{
						npcData.AutoEquipTongshi(skillId.ToString());
					}
					playerData.RemoveItem(myIData);
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "success" : "秘籍修习成功", 0L);
					EventSystem.Fire(EventName.UpDataMiJi);
					EventSystem.Fire(EventName.PlaySound, "12017");
					callback?.Invoke();
				});
				break;
			}
			case 5:
			{
				if (npcData != null && npcData.m_sanxueLearned == null)
				{
					npcData.m_sanxueLearned = new List<string>();
				}
				List<string> allSanXue = ((npcData == null) ? playerData.m_sanxueLearned : npcData.m_sanxueLearned);
				if (allSanXue.Contains(skillId.ToString()))
				{
					UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>._instance.GetTextByKey("StudyMJTipTxt"), 0L);
					return false;
				}
				ShowUseBar(delegate
				{
					Singleton<PlayerDataManager>.Instance.LearnWuxueZhaoshi(skillId.ToString());
					allSanXue.Add(skillId.ToString());
					playerData.RemoveItem(myIData);
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "success" : "秘籍修习成功", 0L);
					EventSystem.Fire(EventName.UpDataMiJi);
					EventSystem.Fire(EventName.PlaySound, "12017");
					callback?.Invoke();
				});
				break;
			}
			case 7:
			{
				if (npcData != null && npcData.m_zhongjiLearned == null)
				{
					npcData.m_zhongjiLearned = new Dictionary<int, List<string>>();
				}
				Dictionary<int, List<string>> allZhongJi = ((npcData == null) ? playerData.m_zhongjiLearned : npcData.m_zhongjiLearned);
				string zjSkillId = skillId.ToString();
				foreach (KeyValuePair<int, List<string>> item4 in allZhongJi)
				{
					if (item4.Value.Contains(zjSkillId))
					{
						UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>._instance.GetTextByKey("StudyMJTipTxt"), 0L);
						return false;
					}
				}
				foreach (BattleZhongjiSkillData zjCfg in Singleton<GDataManager>.Instance.dicBattleZhongjiData.Values)
				{
					string[] allZhaoshi = zjCfg.GetAllZhaoshi();
					if (allZhaoshi == null)
					{
						continue;
					}
					for (int num2 = 0; num2 < allZhaoshi.Length; num2++)
					{
						if (!(allZhaoshi[num2] == zjSkillId))
						{
							continue;
						}
						ShowUseBar(delegate
						{
							int type = zjCfg.type;
							if (!allZhongJi.ContainsKey(type))
							{
								allZhongJi[type] = new List<string>();
							}
							Singleton<PlayerDataManager>.Instance.LearnWuxueZhaoshi(zjSkillId);
							allZhongJi[type].Add(zjSkillId);
							string 自动学习招式 = iData.自动学习招式;
							Singleton<PlayerDataManager>.Instance.LearnWuxueZhaoshi(自动学习招式);
							allZhongJi[type].Add(自动学习招式);
							if (npcData == null && playerData.m_zhongjiEquip == null)
							{
								playerData.m_zhongjiEquip = new Dictionary<int, string>();
							}
							else if (npcData != null && npcData.m_zhongjiEquip == null)
							{
								npcData.m_zhongjiEquip = new Dictionary<int, string>();
							}
							Dictionary<int, string> dictionary2 = ((npcData == null) ? playerData.m_zhongjiEquip : npcData.m_zhongjiEquip);
							if (!dictionary2.ContainsKey(type))
							{
								dictionary2[type] = zjSkillId;
							}
							playerData.RemoveItem(myIData);
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "success" : "修习秘籍成功", 0L);
							EventSystem.Fire(EventName.UpDataMiJi);
							EventSystem.Fire(EventName.PlaySound, "12017");
							GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.MainWuxue);
							callback?.Invoke();
						});
						return true;
					}
				}
				break;
			}
			case 6:
			{
				string strSkillId = skillId.ToString();
				if (npcData != null && npcData.m_allQingji == null)
				{
					npcData.m_allQingji = new Dictionary<int, Dictionary<int, string>>();
				}
				Dictionary<int, Dictionary<int, string>> allQingJi = ((npcData == null) ? playerData.m_allQingji : npcData.m_allQingji);
				foreach (Dictionary<int, string> value in allQingJi.Values)
				{
					if (value.Values.Contains(strSkillId))
					{
						UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>._instance.GetTextByKey("StudyMJTipTxt"), 0L);
						return false;
					}
				}
				ShowUseBar(delegate
				{
					foreach (BattleQingjiSkillData value2 in Singleton<GDataManager>.Instance.dicBattleQingjiData.Values)
					{
						string[] allZhaoshi2 = value2.GetAllZhaoshi();
						if (allZhaoshi2 != null)
						{
							bool flag2 = false;
							string[] array3 = allZhaoshi2;
							for (int i = 0; i < array3.Length; i++)
							{
								if (array3[i] == strSkillId)
								{
									flag2 = true;
									break;
								}
							}
							if (flag2)
							{
								if (npcData != null && npcData.m_myQingji == null)
								{
									npcData.m_myQingji = new Dictionary<int, string>();
								}
								for (int j = 0; j < allZhaoshi2.Length; j++)
								{
									Singleton<PlayerDataManager>.Instance.LearnWuxueZhaoshi(strSkillId);
									if (!allQingJi.ContainsKey(value2.type))
									{
										allQingJi[value2.type] = new Dictionary<int, string>();
									}
									allQingJi[value2.type][j] = allZhaoshi2[j];
									foreach (KeyValuePair<int, string> item5 in allQingJi[value2.type])
									{
										if (!(item5.Value != "0"))
										{
											break;
										}
										((npcData == null) ? playerData.m_myQingji : npcData.m_myQingji)[value2.type] = item5.Value;
									}
								}
							}
						}
					}
					playerData.RemoveItem(myIData);
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "success" : "修习秘籍成功", 0L);
					EventSystem.Fire(EventName.UpDataMiJi);
					EventSystem.Fire(EventName.PlaySound, "12017");
					callback?.Invoke();
				});
				break;
			}
			case 8:
			{
				if (npcData != null && npcData.m_allOpenSkillList == null)
				{
					npcData.m_allOpenSkillList = new List<string>();
				}
				List<string> allOpenSkill = ((npcData == null) ? playerData.m_allOnSkillList : npcData.m_allOpenSkillList);
				if (allOpenSkill.Contains(skillId.ToString()))
				{
					UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>._instance.GetTextByKey("StudyMJTipTxt"), 0L);
					return false;
				}
				Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
				bool learnZjSuccess = false;
				foreach (BattleWuxueToSkillData wx in dicBattleWuxueToSkillData.Values)
				{
					if (!wx.GetListSkill().Contains(skillId.ToString()))
					{
						continue;
					}
					Dictionary<int, List<string>> allSkillList = ((npcData == null) ? playerData.m_allSkillList : npcData.m_allSkillList);
					if (allSkillList.ContainsKey(wx.Id))
					{
						ShowUseBar(delegate
						{
							Singleton<PlayerDataManager>.Instance.LearnWuxueZhaoshi(skillId.ToString());
							allSkillList[wx.Id].Add(skillId.ToString());
							allOpenSkill.Add(skillId.ToString());
							playerData.RemoveItem(myIData);
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "success" : "修习秘籍成功", 0L);
							EventSystem.Fire(EventName.UpDataMiJi);
							EventSystem.Fire(EventName.PlaySound, "12017");
							learnZjSuccess = true;
							callback?.Invoke();
						});
						break;
					}
				}
				if (!learnZjSuccess)
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "can not do it" : "需要先学习该武学总章", 0L);
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	public bool CanUseMiji(MyItemData myIData, NPCData npcData = null)
	{
		GItemData gItemData = Singleton<GDataManager>.Instance.dicItemDataAll[myIData.itemId];
		_ = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		string[] array = gItemData.使用效果.Split(';');
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<int> list = ((npcData == null) ? playerData.m_allXinJue : npcData.m_allXinJue);
		if (array.Length >= 2)
		{
			int num = int.Parse(array[0]);
			int item = int.Parse(array[1]);
			switch (num)
			{
			case 2:
				if (list == null)
				{
					list = new List<int>();
					return true;
				}
				if (list.Contains(item))
				{
					return false;
				}
				break;
			case 3:
				return false;
			case 4:
			{
				List<string> list4 = ((npcData == null) ? playerData.m_tongYongZhaoShi : npcData.m_tongYongZhaoShi);
				if (list4 == null)
				{
					list4 = new List<string>();
					return true;
				}
				if (list4.Contains(item.ToString()))
				{
					return false;
				}
				break;
			}
			case 5:
			{
				List<string> list3 = ((npcData == null) ? playerData.m_sanxueLearned : npcData.m_sanxueLearned);
				if (list3 == null)
				{
					list3 = new List<string>();
					return true;
				}
				if (list3.Contains(item.ToString()))
				{
					return false;
				}
				break;
			}
			case 7:
			{
				Dictionary<int, List<string>> dictionary2 = ((npcData == null) ? playerData.m_zhongjiLearned : npcData.m_zhongjiLearned);
				if (dictionary2 == null)
				{
					dictionary2 = new Dictionary<int, List<string>>();
					return true;
				}
				string item2 = item.ToString();
				foreach (KeyValuePair<int, List<string>> item3 in dictionary2)
				{
					if (item3.Value.Contains(item2))
					{
						return false;
					}
				}
				break;
			}
			case 6:
			{
				string value = item.ToString();
				Dictionary<int, Dictionary<int, string>> dictionary = ((npcData == null) ? playerData.m_allQingji : npcData.m_allQingji);
				if (dictionary == null)
				{
					return true;
				}
				foreach (Dictionary<int, string> value2 in dictionary.Values)
				{
					if (value2.Values.Contains(value))
					{
						return false;
					}
				}
				break;
			}
			case 8:
			{
				List<string> list2 = ((npcData == null) ? playerData.m_allOnSkillList : npcData.m_allOnSkillList);
				if (list2 == null)
				{
					return true;
				}
				if (list2.Contains(item.ToString()))
				{
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	public bool CanUseYn(MyItemData myIData)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myIData.itemId);
		if (gItemDataById != null)
		{
			List<int> list = gItemDataById.使用效果.ToIntList();
			if (list.Count >= 2 && playerData.dicCookBook != null && playerData.dicCookBook.ContainsKey((ECookType)list[0]) && playerData.dicCookBook[(ECookType)list[0]].Contains(list[1]))
			{
				return true;
			}
		}
		return false;
	}

	public void UseItemFood(MyItemData myIData, int count = 1, UIXingLiangItem xlItem = null, NPCData npcData = null)
	{
		if (myIData == null)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		SetCurrOperateTeamNpcData(npcData);
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myIData.itemId);
		if (gItemDataById.id == UIZzResetView.zzResetFoodId)
		{
			EventSystem.Fire(EventName.UpdateBagItem);
			UIManager.Instance.CloseUI<UIRoleAttribute>();
			UIZzResetView.OpenView(npcData);
		}
		else
		{
			if (playerData.RemoveItemNew(myIData) == 0)
			{
				_ = xlItem != null;
			}
			EventSystem.Fire(EventName.UpdateBagItem);
			if (gItemDataById.使用条件.Equals(99.ToString()))
			{
				ItemAddPlayerShuXing(gItemDataById.使用效果, gItemDataById.tips, npcData);
			}
			else
			{
				List<(string, string)> itemUseDes = gItemDataById.GetItemUseDes();
				if (itemUseDes != null && itemUseDes.Count > 0)
				{
					Singleton<PlayerDataManager>.Instance.AddTiLi(itemUseDes[0].Item2.ToInt());
				}
			}
		}
		if (gItemDataById.饱食度 > 0)
		{
			playerData.AddFullness(gItemDataById.饱食度);
		}
	}

	public void ItemAddPlayerShuXing(string tip, string tipShow, NPCData npcData = null)
	{
		if (StringTool.IsNoNullOrEmptyOrZero(tip))
		{
			AttributeBaseData attributeBaseData = new AttributeBaseData();
			Singleton<UIRoleAttributeDataManager>.Instance.SetAttributeBase(attributeBaseData, tip);
			if (npcData == null)
			{
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				playerData.attributeWl_AllTime += attributeBaseData.attributeWl;
				playerData.attributeSf_AllTime += attributeBaseData.attributeSf;
				playerData.attributeJg_AllTime += attributeBaseData.attributeJg;
				playerData.attributeNx_AllTime += attributeBaseData.attributeNx;
				playerData.attributeWx_AllTime += attributeBaseData.attributeWx;
			}
			else
			{
				npcData.attributeWl_AllTime += attributeBaseData.attributeWl;
				npcData.attributeSf_AllTime += attributeBaseData.attributeSf;
				npcData.attributeJg_AllTime += attributeBaseData.attributeJg;
				npcData.attributeNx_AllTime += attributeBaseData.attributeNx;
				npcData.attributeWx_AllTime += attributeBaseData.attributeWx;
			}
			UIManager.Instance.ShowGetItemAddToList(null, tipShow, 0L);
		}
	}

	public void UseItemOther(MyItemData myIData, Action callback, GameObject delGo = null, NPCData npcData = null)
	{
		if (myIData == null)
		{
			return;
		}
		if (Singleton<GDataManager>.Instance.playerData.dicCookBook == null)
		{
			Singleton<GDataManager>.Instance.playerData.dicCookBook = new Dictionary<ECookType, List<int>>();
		}
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myIData.itemId);
		if (gItemDataById != null)
		{
			if (gItemDataById.使用调用特殊界面 != "0")
			{
				List<string> list = new List<string>();
				list = list.GetNumList(gItemDataById.使用调用特殊界面, ',');
				if (list.Count >= 2)
				{
					int result = 0;
					int.TryParse(list[1], out result);
					if (list[0].Contains("cook") && result != 0)
					{
						Dictionary<int, CookBookData> dicCookBookData = Singleton<GDataManager>.Instance.dicCookBookData;
						if (dicCookBookData.ContainsKey(result))
						{
							ECookType type = (ECookType)dicCookBookData[result].type;
							if (!Singleton<GDataManager>.Instance.playerData.dicCookBook.ContainsKey(type))
							{
								Singleton<GDataManager>.Instance.playerData.dicCookBook[type] = new List<int>();
							}
							if (!Singleton<GDataManager>.Instance.playerData.dicCookBook[type].Contains(myIData.itemId))
							{
								Singleton<GDataManager>.Instance.playerData.dicCookBook[type].Add(myIData.itemId);
							}
						}
						if (!(delGo != null))
						{
						}
					}
					else if (list[0].Contains("read") && result != 0)
					{
						ReadData readDataById = Singleton<GDataManager>.Instance.GetReadDataById(result);
						if (readDataById != null)
						{
							UIManager.Instance.ShowRead(readDataById);
						}
					}
					else if (list[0].Contains("task") && result != 0)
					{
						if (UIManager.Instance.GetUI<UIMain>().GetIsTalkIng())
						{
							Singleton<LanguageManager>.Instance.ShowLanguageTips("taskTip002");
							return;
						}
						if (MapManager.Instance.GetCurrMapId() != gItemDataById.UsderMapId)
						{
							MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(gItemDataById.UsderMapId);
							Singleton<LanguageManager>.Instance.ShowLanguageTips("taskTip001", (mapConfigById == null) ? "" : mapConfigById.地图名称);
							return;
						}
						UIManager.Instance.CloseAllPopWinItems();
						GamePlaySingleton<TaskManager>.Instance.AddRunningTask(result);
						if (StringTool.IsNoNullOrEmptyOrZero(gItemDataById.tips))
						{
							UIManager.Instance.ShowGetItemAddToList(null, gItemDataById.tips, 0L);
						}
						Singleton<GDataManager>.Instance.playerData.RemoveItemNew(myIData);
						EventSystem.Fire(EventName.UpdateBagItem);
						if (result == 1)
						{
							EventSystem.Fire(EventName.OnUseItem, myIData.itemId);
						}
						else
						{
							GamePlaySingleton<TaskManager>.Instance.AddRunningTask(result);
							UIManager.Instance.GetUI<UIMain>().UsderItemTask(result);
							UIManager.Instance.CloseUI("UIRoleAttribute");
						}
					}
				}
			}
			else
			{
				UIManager.Instance.CloseAllPopWinItems();
			}
		}
		else
		{
			UIManager.Instance.CloseAllPopWinItems();
		}
		if (gItemDataById != null && int.Parse(gItemDataById.使用条件) == 1)
		{
			if ((npcData != null && npcData.AgeState != NpcAgeState.Adult) || !Singleton<GDataManager>.Instance.allSkinEquipConfig.TryGetValue(gItemDataById.id, out var value))
			{
				return;
			}
			int num = (((npcData?.sex ?? Singleton<GDataManager>.Instance.playerData.sex) != 2) ? 1 : 0);
			if (value.Sex != num)
			{
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("SkinEquipOnUpTips");
				UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
				return;
			}
			_ = delGo != null;
			EventSystem.Fire(EventName.OnUpSkinEquip, gItemDataById.id);
		}
		else if (gItemDataById != null && int.Parse(gItemDataById.使用条件) == 2)
		{
			if (npcData != null)
			{
				return;
			}
			if (!GamePlaySingleton<CaptorsManager>.Instance.SatisfyArrest())
			{
				UITip uITip = UIManager.Instance.ShowUI<UITip>();
				if ((bool)uITip)
				{
					string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("Tips");
					uITip.ShowTip(textByKey2, Singleton<LanguageManager>.Instance.GetTextByKey("UpdateArrestNumTipTxt"), delegate
					{
						UseItemByArrest(myIData);
					}, null);
				}
				return;
			}
			UseItemByArrest(myIData);
		}
		callback?.Invoke();
	}

	private void UseItemByArrest(MyItemData myIData)
	{
		AddArrestNum(-20);
		Singleton<GDataManager>.Instance.playerData.RemoveItemNew(myIData);
		if (!GamePlaySingleton<CaptorsManager>.Instance.SatisfyArrest())
		{
			GamePlaySingleton<CaptorsManager>.Instance.isAgainst = false;
			GamePlaySingleton<CaptorsManager>.Instance.ShowCaptorsAgainst(isShow: false);
		}
		EventSystem.Fire(EventName.UpdateBagItem);
	}

	public void UpDataBagUI()
	{
		EventSystem.Fire(EventName.UpdateBagItem);
	}

	private void ShowUseBar(Action callback)
	{
		ShowUICollect(SliderType.Esoterica, 3f, delegate
		{
			UIManager.Instance.CloseUI("UICollect");
			callback?.Invoke();
		});
	}

	public void ShowUICollect(SliderType type, float time = 3f, Action callBack = null)
	{
		Transform transform = UIManager.Instance.OpenUI("UICollect");
		UICollect component = transform.GetComponent<UICollect>();
		if (component != null && transform.gameObject.activeSelf)
		{
			SoundManager.Instance.PlaySound("12015");
			component.ShowCollectInfo(type, time, callBack);
		}
	}

	public void ShowUICollect(Sprite sprite, string showTxt, float time = 3f, Action callBack = null, bool needClick = true)
	{
		Transform transform = UIManager.Instance.OpenUI("UICollect");
		UICollect component = transform.GetComponent<UICollect>();
		if (component != null && transform.gameObject.activeSelf)
		{
			SoundManager.Instance.PlaySound("12015");
			component.ShowCollectInfo(sprite, showTxt, time, callBack, needClick);
		}
	}

	public void LearnWuxueZhaoshi(string zsName)
	{
		if (teamNpcData == null)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (playerData.m_listZhaoshiNew == null)
			{
				playerData.m_listZhaoshiNew = new List<string>();
			}
			if (!playerData.m_listZhaoshiNew.Contains(zsName))
			{
				playerData.m_listZhaoshiNew.Add(zsName);
				GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.MainWuxue);
			}
		}
	}

	public void LearnWuxueZhaoshiList(List<string> zsNameList)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_listZhaoshiNew == null)
		{
			playerData.m_listZhaoshiNew = new List<string>();
		}
		foreach (string zsName in zsNameList)
		{
			if (playerData.m_listZhaoshiNew.Contains(zsName))
			{
				return;
			}
			playerData.m_listZhaoshiNew.Add(zsName);
		}
		GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.MainWuxue);
	}

	public string GetLiChangTitle()
	{
		return "";
	}

	public int GetLiChangDefaultValue(int idx)
	{
		int result = 1;
		Dictionary<int, LichangData> lichangDataDic = Singleton<GDataManager>.Instance.m_lichangDataDic;
		if (lichangDataDic != null && lichangDataDic.ContainsKey(idx))
		{
			result = (lichangDataDic[idx].min + lichangDataDic[idx].max) / 2;
		}
		return result;
	}

	public string GetFameTitle()
	{
		string result = "默默无闻";
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData != null)
		{
			result = GetFameTitle(playerData.friendsSan, playerData.friendsEr);
		}
		return result;
	}

	public string GetFameTitle(int friendsSan, int friendsEr)
	{
		string result = "默默无闻";
		if (Math.Abs(friendsEr) + Math.Abs(friendsSan) < 10)
		{
			return result;
		}
		int value = friendsSan + friendsEr;
		value = Math.Clamp(value, -100, 100);
		Dictionary<int, FameData> fameDataDic = Singleton<GDataManager>.Instance.m_fameDataDic;
		if (fameDataDic != null)
		{
			foreach (FameData value2 in fameDataDic.Values)
			{
				if (value <= value2.max && value >= value2.min)
				{
					result = value2.name;
					break;
				}
			}
		}
		return result;
	}

	public string GetSanxueZhaosiByWeapon(string zsId)
	{
		string text = GetWeaponTypeSmall().ToString();
		return zsId + "_" + text;
	}

	public void AddTiLi(int num)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (teamNpcData == null)
		{
			if (playerData.SP < playerData.GetMaxSP())
			{
				playerData.SP += num;
				if (playerData.SP > playerData.GetMaxSP())
				{
					playerData.SP = playerData.GetMaxSP();
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Energy Max" : "精力值已恢复至上限", 0L);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? $"Energy add{num}" : $"精力增加{num}", 0L);
				}
				EventSystem.Fire(EventName.UpDataJingLi);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Energy Max" : "精力值已恢复至上限", 0L);
			}
			return;
		}
		int maxSp = Singleton<NpcDataManager>.Instance.GetMaxSp(teamNpcData);
		if (teamNpcData.energy < maxSp)
		{
			teamNpcData.energy += num;
			if (teamNpcData.energy > maxSp)
			{
				teamNpcData.energy = maxSp;
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("key6");
				UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			}
			else
			{
				string itemName = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("key7"), num);
				UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
			}
		}
		else
		{
			string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("key6");
			UIManager.Instance.ShowGetItemAddToList(null, textByKey2, 0L);
		}
	}

	public void AddTiLiMax()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.SP < playerData.GetMaxSP())
		{
			int num = playerData.GetMaxSP() - playerData.SP;
			AddTiLi(num);
		}
	}

	public void AddTiliAtTime(float sT)
	{
		AddTiLi(Mathf.RoundToInt(sT) * 20);
		if (sT > 0f)
		{
			_ = Singleton<GDataManager>.Instance.playerData.attribute;
			int num = (int)sT;
			ChangeCurrency(CurrencyStyle.CurrencyStyle_XiuWei, num);
		}
	}

	public int GetOtherSp()
	{
		int result = 0;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_myTfList != null)
		{
			for (int i = 0; i < playerData.m_myTfList.Count; i++)
			{
				if (playerData.m_myTfList[i] == 2004)
				{
					AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(playerData.attribute);
					string[] array = Singleton<GDataManager>.Instance.m_inbornDataDic[playerData.m_myTfList[i]].c1.Split(",");
					if (array.Length >= 2)
					{
						result = (int)((float)jingjieData.energy * array[1].ToFloat());
					}
				}
			}
		}
		return result;
	}

	public void DownEquip(MyEuipData myEData, NPCData npcData = null)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.myEuipList == null)
		{
			return;
		}
		foreach (KeyValuePair<int, MyEuipData> item in (npcData == null) ? playerData.myEuipList : npcData.listEquip)
		{
			if (item.Value != null && item.Value.guid == myEData.guid)
			{
				if (npcData == null)
				{
					playerData.myEuipList[item.Key] = null;
				}
				else
				{
					npcData.listEquip[item.Key] = null;
				}
				playerData.listMyEuipData.Add(myEData);
				EventSystem.Fire(EventName.OnDownEuipData, myEData.guid);
				if (npcData == null && item.Key == 2)
				{
					EventSystem.Fire(EventName.OnChangeWeaponType, WeaponType.拳);
				}
				EventSystem.Fire(EventName.OnChangeEquip, arg1: true);
				break;
			}
		}
	}

	public void AddQingJi(int WeaponId)
	{
		Singleton<GDataManager>.Instance.playerData.AutoLearnQingji(WeaponId);
	}

	public void AddZhongji(int WeaponId)
	{
		Singleton<GDataManager>.Instance.playerData.AutoLearnZhongji(WeaponId);
	}

	public bool UpEquip(MyEuipData data, NPCData npcData = null)
	{
		if (data == null)
		{
			return false;
		}
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(data.quipId);
		if (gEquipData == null)
		{
			return false;
		}
		_ = Singleton<GDataManager>.Instance.playerData;
		if (gEquipData.GetEquipType() == GProject.EquipType.武器 && !CheckLearnQingjiByWeapon((WeaponTypeSmall)gEquipData.GetWeaponId(), npcData) && Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon && Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue)
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "can not do it" : "需学习武器对应的江湖散学，方可装配此武器。", 0L);
			return false;
		}
		if (FunTool.GetAttributeOnUpEquip(npcData) < gEquipData.等级限制)
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "need level" : ("穿戴此装备需要境界：" + Singleton<UIRoleAttributeDataManager>.Instance.GetAttributeName(gEquipData.等级限制)), 0L);
			return false;
		}
		EventSystem.Fire(EventName.OnUpEuipData, data.guid);
		if (gEquipData.GetEquipType() == GProject.EquipType.武器)
		{
			EventSystem.Fire(EventName.PlaySound, "12010");
		}
		else
		{
			EventSystem.Fire(EventName.PlaySound, "12011");
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, MyEuipData> dictionary = ((npcData == null) ? playerData.myEuipList : npcData.listEquip);
		if (dictionary != null && playerData.listMyEuipData != null)
		{
			foreach (KeyValuePair<int, MyEuipData> item in dictionary)
			{
				if (playerData.listMyEuipData.Contains(item.Value))
				{
					playerData.listMyEuipData.Remove(item.Value);
				}
			}
		}
		return true;
	}

	public void AddZaoYiByWuXueSkillId(string zsId)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<string, SkillGrowData> dicSkillGrowData = Singleton<GDataManager>.Instance.dicSkillGrowData;
		SkillGrowData skillGrowData = null;
		if (dicSkillGrowData.ContainsKey(zsId))
		{
			skillGrowData = dicSkillGrowData[zsId];
		}
		if (skillGrowData == null)
		{
			return;
		}
		List<string> list = new List<string>();
		list = list.GetNumList(skillGrowData.addPoint, ';');
		for (int i = 0; i < list.Count; i++)
		{
			List<int> list2 = new List<int>();
			list2 = list2.GetNumList(list[i], '+');
			if (list2.Count >= 2)
			{
				playerData.wqzy[list2[0]] += (int)(playerData.m_aptitudeData[list2[0] - 1] * (float)list2[1]);
			}
		}
	}

	public void AutoLearnDefaultWuxue()
	{
	}

	public bool CheckItemRedTip(string itemGuid)
	{
		if (itemGuid == null)
		{
			return false;
		}
		if (Singleton<GDataManager>.Instance.playerData == null)
		{
			return true;
		}
		if (Singleton<GDataManager>.Instance.playerData.bagItemRedDic_new.ContainsKey(itemGuid))
		{
			return true;
		}
		return false;
	}

	public void RemoveItemRed(string itemGuid)
	{
		if (Singleton<GDataManager>.Instance.playerData != null)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (itemGuid != null && playerData.bagItemRedDic_new.ContainsKey(itemGuid))
			{
				playerData.bagItemRedDic_new.Remove(itemGuid);
			}
		}
	}

	public void UpdateItemTypeRed(int itemType)
	{
		switch (itemType)
		{
		case 1:
			GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.XL_Equip);
			break;
		case 2:
			GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.XL_Medicine);
			break;
		case 3:
			GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.XL_Food);
			break;
		case 5:
			GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.XL_Book);
			break;
		case 6:
			GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.XL_Material);
			break;
		case 7:
			GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.XL_Task);
			break;
		case 8:
			GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.XL_Other);
			break;
		case 4:
			GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.XL_Skill);
			break;
		}
	}

	public bool CheckShowItemNewTip(int id)
	{
		Dictionary<int, bool> dicOnceOwnedItem = Singleton<GDataManager>.Instance.playerData.dicOnceOwnedItem;
		if (dicOnceOwnedItem != null)
		{
			dicOnceOwnedItem.TryAdd(id, value: true);
			return dicOnceOwnedItem[id];
		}
		return false;
	}

	public bool CheckShowItemNewTip(MyItemData itemData)
	{
		if (Singleton<GDataManager>.Instance.playerData.redItemList == null)
		{
			Singleton<GDataManager>.Instance.playerData.redItemList = new Dictionary<string, bool>();
		}
		Singleton<GDataManager>.Instance.playerData.redItemList.TryAdd(itemData._guid, value: true);
		return Singleton<GDataManager>.Instance.playerData.redItemList[itemData._guid];
	}

	public bool CheckShowItemNewTip(MyEuipData equipData)
	{
		if (Singleton<GDataManager>.Instance.playerData.redEquipList == null)
		{
			Singleton<GDataManager>.Instance.playerData.redEquipList = new Dictionary<string, bool>();
		}
		Singleton<GDataManager>.Instance.playerData.redEquipList.TryAdd(equipData.guid, value: true);
		return Singleton<GDataManager>.Instance.playerData.redEquipList[equipData.guid];
	}

	public void CheckMapBossRefresh()
	{
		if (MapManager.Instance == null || MapManager.Instance.curretMapView == null)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null || (playerData.mapBossList == null && playerData.gameTime < 60))
		{
			return;
		}
		int currMapId = MapManager.Instance.GetCurrMapId();
		if (playerData.mapBossList == null)
		{
			playerData.mapBossList = new Dictionary<int, MapBossData>();
		}
		foreach (KeyValuePair<int, RefreshData> refreshDatum in Singleton<GDataManager>.Instance.m_refreshData)
		{
			if (refreshDatum.Value.map != currMapId || !refreshDatum.Value.IsMatchGameMode())
			{
				continue;
			}
			if (playerData.mapBossList.ContainsKey(refreshDatum.Value.id))
			{
				if (playerData.mapBossList[refreshDatum.Value.id].isLive != 1 && refreshDatum.Value.time >= 0 && (int)((float)(TimeTool.Now() - playerData.mapBossList[refreshDatum.Value.id].time) * 0.001f) >= refreshDatum.Value.time)
				{
					SetMapBossRefresh(refreshDatum.Value.id, show: true);
				}
			}
			else if (refreshDatum.Value.time < 0)
			{
				if (playerData.mapBossDataLinShiList != null && !playerData.mapBossDataLinShiList.ContainsKey(refreshDatum.Value.id))
				{
					MakeMapBossData(refreshDatum.Value.id, refreshDatum.Value, playerData, saveLinShiData: true);
				}
			}
			else
			{
				SetMapBossRefresh(refreshDatum.Value.id, show: true);
			}
		}
		EventSystem.Fire(EventName.UpDateMapBoss);
	}

	public void SetMapBossRefresh(int bossId, bool show)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.mapBossList == null)
		{
			playerData.mapBossList = new Dictionary<int, MapBossData>();
		}
		RefreshData refreshData = Singleton<GDataManager>.Instance.m_refreshData[bossId];
		if (playerData.mapBossList.ContainsKey(bossId))
		{
			if (show)
			{
				MakeMapBossData(bossId, refreshData, playerData);
				if (playerData.mapBossDataLinShiList == null)
				{
					playerData.mapBossDataLinShiList = new Dictionary<int, NPCData>();
				}
				playerData.mapBossDataLinShiList.Clear();
				{
					foreach (KeyValuePair<int, RefreshData> refreshDatum in Singleton<GDataManager>.Instance.m_refreshData)
					{
						MakeMapBossData(refreshDatum.Value.id, refreshDatum.Value, playerData, saveLinShiData: true);
					}
					return;
				}
			}
			playerData.mapBossList[bossId].isLive = 0;
			playerData.mapBossList[bossId].time = TimeTool.Now();
			EventSystem.Fire(EventName.UpDateMapBoss);
		}
		else
		{
			if (!show)
			{
				return;
			}
			MakeMapBossData(bossId, refreshData, playerData);
			if (playerData.mapBossDataLinShiList == null)
			{
				playerData.mapBossDataLinShiList = new Dictionary<int, NPCData>();
			}
			playerData.mapBossDataLinShiList.Clear();
			foreach (KeyValuePair<int, RefreshData> refreshDatum2 in Singleton<GDataManager>.Instance.m_refreshData)
			{
				MakeMapBossData(refreshDatum2.Value.id, refreshDatum2.Value, playerData, saveLinShiData: true);
			}
		}
	}

	private void MakeMapBossData(int bossId, RefreshData refreshData, PlayerData playerData, bool saveLinShiData = false)
	{
		if (!refreshData.IsMatchGameMode())
		{
			return;
		}
		MapBossData mapBossData = new MapBossData();
		mapBossData.id = bossId;
		mapBossData.name = refreshData.name;
		if (refreshData.species < 3)
		{
			mapBossData.avatarName = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar((refreshData.species != 1) ? 1 : 2);
			if (!string.IsNullOrEmpty(refreshData.Style))
			{
				mapBossData.avatarName = Singleton<CreateRoleDataManager>.Instance.ReplaceAvatar(mapBossData.avatarName, refreshData.Style);
			}
		}
		mapBossData.time = TimeTool.Now();
		List<string> list = null;
		list = list.GetNumList(refreshData.pos, ';');
		int index = new System.Random().Next(0, list.Count);
		List<int> list2 = null;
		list2 = list2.GetNumList(list[index], ',');
		if (list2.Count >= 2)
		{
			mapBossData.posX = list2[0];
			mapBossData.posY = list2[1];
		}
		mapBossData.isLive = 1;
		mapBossData.icon = refreshData.icon;
		mapBossData.mapId = refreshData.map;
		mapBossData.species = refreshData.species;
		mapBossData.lv = refreshData.lv;
		mapBossData.talkId = refreshData.talkId;
		mapBossData.monsterTeamId = refreshData.monsterTeamId;
		if (refreshData.species < 3)
		{
			if (playerData.mapBossDataList == null)
			{
				playerData.mapBossDataList = new Dictionary<int, NPCData>();
			}
			NPCData nPCData = new NPCData();
			nPCData.id = bossId;
			nPCData.avatarName = mapBossData.avatarName;
			nPCData.sex = ((refreshData.species != 1) ? 1 : 2);
			nPCData.name = mapBossData.name;
			Dictionary<int, MonsterData> monsterDataList = Singleton<GDataManager>.Instance.GetMonsterDataList(playerData.gameLv);
			MonsterData data = new MonsterData();
			foreach (int key in monsterDataList.Keys)
			{
				if (monsterDataList[key].id == refreshData.monsterId)
				{
					data = monsterDataList[key];
					break;
				}
			}
			GamePlaySingleton<WorldEvolutionManager>.Instance.SetJqNpcData(nPCData, playerData, GamePlaySingleton<WorldEvolutionManager>.Instance.GetWuXueList(), data, isLinShi: true);
			if (!saveLinShiData)
			{
				playerData.mapBossDataList[bossId] = nPCData;
			}
			else
			{
				if (playerData.mapBossDataLinShiList == null)
				{
					playerData.mapBossDataLinShiList = new Dictionary<int, NPCData>();
				}
				playerData.mapBossDataLinShiList[bossId] = nPCData;
			}
		}
		if (!saveLinShiData)
		{
			playerData.mapBossList[bossId] = mapBossData;
		}
	}

	public bool IsTaskTraced(long taskId)
	{
		List<MyTaskData> listTraceTask = Singleton<GDataManager>.Instance.playerData.listTraceTask;
		if (listTraceTask == null)
		{
			listTraceTask = new List<MyTaskData>();
			return false;
		}
		foreach (MyTaskData item in listTraceTask)
		{
			if (item.taskId == taskId)
			{
				return true;
			}
		}
		return false;
	}

	public void AddTraceTask(MyTaskData taskdata)
	{
		if (taskdata == null)
		{
			return;
		}
		List<MyTaskData> list = Singleton<GDataManager>.Instance.playerData.listTraceTask;
		if (list == null)
		{
			list = new List<MyTaskData>();
		}
		if (list.Contains(taskdata))
		{
			EventSystem.Fire(EventName.TraceTask);
			return;
		}
		foreach (MyTaskData item in list)
		{
			if (taskdata.taskId == item.taskId)
			{
				EventSystem.Fire(EventName.TraceTask);
				return;
			}
		}
		if (list.Count < 4)
		{
			list.Add(taskdata);
			Singleton<GDataManager>.Instance.playerData.listTraceTask = list;
			EventSystem.Fire(EventName.TraceTask);
		}
	}

	public void RemoveTraceTask(long taskId)
	{
		List<MyTaskData> listTraceTask = Singleton<GDataManager>.Instance.playerData.listTraceTask;
		if (listTraceTask == null)
		{
			return;
		}
		for (int i = 0; i < listTraceTask.Count; i++)
		{
			if (listTraceTask[i].taskId == taskId)
			{
				listTraceTask.RemoveAt(i);
				EventSystem.Fire(EventName.TraceTask);
				break;
			}
		}
	}

	public List<MyTaskData> GetTraceTasks()
	{
		if (Singleton<GDataManager>.Instance.playerData.listTraceTask == null)
		{
			Singleton<GDataManager>.Instance.playerData.listTraceTask = new List<MyTaskData>();
		}
		return Singleton<GDataManager>.Instance.playerData.listTraceTask;
	}

	public int GetAttackSceneIdByPoint(Point point)
	{
		if (MapManager.Instance == null)
		{
			return 0;
		}
		TileView tileView = MapManager.Instance.GetTileView(point);
		if (tileView == null)
		{
			return 0;
		}
		string customAttributeByKey = tileView.GetCustomAttributeByKey("Fightbackground");
		if (!(customAttributeByKey == string.Empty))
		{
			return int.Parse(customAttributeByKey);
		}
		return 0;
	}

	public List<MyItemData> GetListMyItemDataByType(ItemStyle itemstyle, Func<MyItemData, bool> filter = null)
	{
		GProject.ItemType itemType = GProject.ItemType.Null;
		switch (itemstyle)
		{
		case ItemStyle.Item_Yp:
			itemType = GProject.ItemType.药品;
			break;
		case ItemStyle.Item_Sw:
			itemType = GProject.ItemType.食物;
			break;
		case ItemStyle.Item_Mj:
			itemType = GProject.ItemType.秘籍;
			break;
		case ItemStyle.Item_Cl:
			itemType = GProject.ItemType.材料;
			break;
		case ItemStyle.Item_Rw:
			itemType = GProject.ItemType.任务;
			break;
		case ItemStyle.Item_Qt:
			itemType = GProject.ItemType.其他;
			break;
		case ItemStyle.ITem_Yn:
			itemType = GProject.ItemType.艺能;
			break;
		}
		return (from d in Singleton<GDataManager>.Instance.playerData.GetListMyItemDataByType(itemType)
			where filter?.Invoke(d) ?? true
			select d).ToList();
	}

	public List<MyItemData> GetListMyDepotItemDataByType(int depotId, ItemStyle itemstyle)
	{
		GProject.ItemType itemType = GProject.ItemType.Null;
		switch (itemstyle)
		{
		case ItemStyle.Item_Yp:
			itemType = GProject.ItemType.药品;
			break;
		case ItemStyle.Item_Sw:
			itemType = GProject.ItemType.食物;
			break;
		case ItemStyle.Item_Mj:
			itemType = GProject.ItemType.秘籍;
			break;
		case ItemStyle.Item_Cl:
			itemType = GProject.ItemType.材料;
			break;
		case ItemStyle.Item_Rw:
			itemType = GProject.ItemType.任务;
			break;
		case ItemStyle.Item_Qt:
			itemType = GProject.ItemType.其他;
			break;
		case ItemStyle.ITem_Yn:
			itemType = GProject.ItemType.艺能;
			break;
		}
		return Singleton<GDataManager>.Instance.playerData.GetListMyDepotItemDataByType(depotId, itemType);
	}

	public void TakeNPCAllItems(NPCData m_nPCData)
	{
		if (m_nPCData == null)
		{
			return;
		}
		if (m_nPCData.listMyEuipData != null)
		{
			List<MyEuipData> list = new List<MyEuipData>();
			foreach (MyEuipData listMyEuipDatum in m_nPCData.listMyEuipData)
			{
				list.Add(listMyEuipDatum);
			}
			Singleton<NpcManager>.Instance.AddEuipItemByNpc(list, null, null, showTip: true, useTipGetAward: true);
		}
		if (m_nPCData.itemList != null)
		{
			foreach (KeyValuePair<int, int> item in m_nPCData.itemList)
			{
				AddItem(item.Key, item.Value, 0, showTip: true, null, null, 0, useTipGetAward: true);
			}
		}
		if (m_nPCData.miJiitemList == null)
		{
			return;
		}
		foreach (MyItemData miJiitem in m_nPCData.miJiitemList)
		{
			AddItem(miJiitem.itemId, miJiitem.count, 0, showTip: true, null, miJiitem, 0, useTipGetAward: true);
		}
	}

	public void AddItem(int id, long num = 1L, int wearId = 0, bool showTip = true, MyKidnapInfo kidnap = null, MyItemData _myIData = null, int quality = 0, bool useTipGetAward = false)
	{
		if (Singleton<GDataManager>.Instance == null)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (id <= 10000)
		{
			CurrencyData currencyById = Singleton<GDataManager>.Instance.GetCurrencyById(id);
			if (currencyById != null)
			{
				ChangeCurrency((CurrencyStyle)currencyById.货币类型, num, useTipGetAward);
			}
			return;
		}
		int num2 = (int)num;
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(id);
		if (gEquipData != null)
		{
			if (playerData.listMyEuipData == null)
			{
				playerData.listMyEuipData = new List<MyEuipData>();
			}
			if (num2 >= 0)
			{
				MyEuipData myEuipData = null;
				for (int i = 0; i < num2; i++)
				{
					myEuipData = new MyEuipData();
					myEuipData.guid = MyEuipData.GetNewGuid();
					myEuipData.quipId = gEquipData.id;
					myEuipData.wearId = wearId;
					MyEuipData euipDAttributeBaseData = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(myEuipData, playerData.attribute, quality);
					myEuipData.quality = euipDAttributeBaseData.quality;
					myEuipData.addAtributeZhu = euipDAttributeBaseData.addAtributeZhu;
					myEuipData.addAtributeFu = euipDAttributeBaseData.addAtributeFu;
					myEuipData.addAtributeFuShow = euipDAttributeBaseData.addAtributeFuShow;
					myEuipData.zhuShuXingType = euipDAttributeBaseData.zhuShuXingType;
					playerData.listMyEuipData.Add(myEuipData);
					EventSystem.Fire(EventName.OnAddItem, id);
				}
				if (showTip && id > 10000 && useTipGetAward)
				{
					UIManager.Instance.OnShowGetReward(myEuipData, num2);
				}
			}
			else
			{
				num2 = Math.Abs(num2);
				for (int j = 0; j < num2; j++)
				{
					for (int k = 0; k < playerData.listMyEuipData.Count; k++)
					{
						if (playerData.listMyEuipData[k].quipId == gEquipData.id && playerData.listMyEuipData[k].wearId == wearId)
						{
							playerData.listMyEuipData.RemoveAt(k);
							break;
						}
					}
				}
			}
			if (showTip && id > 10000 && (!useTipGetAward || num2 < 0))
			{
				UIManager.Instance.ShowGetItemAddToList(gEquipData.icon, gEquipData.道具名, num2);
			}
			return;
		}
		GItemData gItemData = ((id > 10000) ? Singleton<GDataManager>.Instance.GetGItemDataById(id) : null);
		int num3 = 1;
		if (gItemData == null)
		{
			return;
		}
		if (gItemData.最大叠加 <= 0)
		{
			Debug.LogError("物品的最大叠加异常" + gItemData.id);
			return;
		}
		List<MyItemData> listMyItemData = playerData.GetListMyItemData();
		if (_myIData != null && gItemData.最大叠加 == 1)
		{
			if (_myIData.count > 0)
			{
				if (gItemData.最大叠加 < _myIData.count)
				{
					int num4 = Mathf.CeilToInt((float)num / (float)gItemData.最大叠加);
					for (int l = 1; l <= num4; l++)
					{
						num3 = (_myIData.count = ((l < num4) ? gItemData.最大叠加 : (num2 % gItemData.最大叠加)));
						AddItem(id, num3, wearId, showTip, kidnap, _myIData, quality, useTipGetAward);
					}
					return;
				}
				listMyItemData.Add(_myIData);
				GamePlaySingleton<CaptureManager>.Instance.CheckNewServantDeedItem(_myIData, kidnap);
				EventSystem.Fire(EventName.OnAddItem, id);
				if (showTip && useTipGetAward && id > 10000)
				{
					UIManager.Instance.OnShowGetReward(_myIData, _myIData.count);
				}
			}
		}
		else
		{
			if (num2 == 0)
			{
				return;
			}
			if (num2 > 0)
			{
				MyItemData myItemData = playerData.GetMyItemData(id, lackFirst: true);
				if (gItemData.GetItemType() == GProject.ItemType.秘籍 && !string.IsNullOrEmpty(gItemData.指定被动招式))
				{
					myItemData = playerData.GetMyItemData(id);
				}
				if (myItemData != null)
				{
					num3 = Mathf.Min(num2, gItemData.最大叠加 - myItemData.count);
					myItemData.count += num3;
					num2 -= num3;
					GamePlaySingleton<CaptureManager>.Instance.CheckNewServantDeedItem(myItemData, kidnap);
				}
				while (num2 > 0 && num3 > 0 && gItemData.最大叠加 > 0)
				{
					num3 = Mathf.Min(num2, gItemData.最大叠加);
					myItemData = new MyItemData();
					myItemData.itemId = gItemData.id;
					myItemData.count = num3;
					myItemData._guid = MyItemData.GetItemGuid();
					playerData.listMyItemData.Add(myItemData);
					num2 -= num3;
					GamePlaySingleton<CaptureManager>.Instance.CheckNewServantDeedItem(myItemData, kidnap);
				}
				if (_myIData == null && gItemData.GetItemType() == GProject.ItemType.秘籍 && !string.IsNullOrEmpty(gItemData.使用调用特殊界面))
				{
					myItemData.skillList = new List<int>();
					myItemData.AddSkillList();
				}
				EventSystem.Fire(EventName.OnAddItem, id);
				if (showTip && useTipGetAward && id > 10000)
				{
					UIManager.Instance.OnShowGetReward(myItemData, (int)num);
				}
			}
			else
			{
				num2 = Math.Abs(num2);
				MyItemData myItemData = playerData.GetMyItemData(id, lackFirst: true) ?? playerData.GetMyItemData(id);
				while (num2 > 0 && myItemData != null && num3 > 0)
				{
					num3 = Mathf.Min(num2, myItemData.count);
					if (num3 == myItemData.count)
					{
						listMyItemData.Remove(myItemData);
						if (myItemData.kidnapInfo != null)
						{
							GamePlaySingleton<CaptureManager>.Instance.CheckDelServantDeedItem(myItemData, toDepot: false);
						}
						myItemData = playerData.GetMyItemData(id, lackFirst: true) ?? playerData.GetMyItemData(id);
					}
					else
					{
						myItemData.count -= num3;
					}
					num2 -= num3;
				}
			}
		}
		if (showTip && id > 10000 && !useTipGetAward)
		{
			long num6 = num;
			if (num < 0)
			{
				num6 = num + num2;
			}
			if (num6 != 0L)
			{
				UIManager.Instance.ShowGetItemAddToList(gItemData.icon, gItemData.道具名, num6);
			}
		}
	}

	public void AddBeenMapId(int mapid)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData != null)
		{
			if (playerData.m_BeenMapIds == null)
			{
				playerData.m_BeenMapIds = new List<int>();
			}
			if (!playerData.m_BeenMapIds.Contains(mapid))
			{
				playerData.m_BeenMapIds.Add(mapid);
			}
		}
	}

	public BattleQingjiSkillData GetQingjiData(string zhaoshiId)
	{
		foreach (BattleQingjiSkillData value in Singleton<GDataManager>.Instance.dicBattleQingjiData.Values)
		{
			string[] allZhaoshi = value.GetAllZhaoshi();
			foreach (string text in allZhaoshi)
			{
				if (zhaoshiId == text)
				{
					return value;
				}
			}
		}
		return null;
	}

	public BattleZhongjiSkillData GetZhongjiData(string zhaoshiId)
	{
		foreach (BattleZhongjiSkillData value in Singleton<GDataManager>.Instance.dicBattleZhongjiData.Values)
		{
			string[] allZhaoshi = value.GetAllZhaoshi();
			foreach (string text in allZhaoshi)
			{
				if (zhaoshiId == text)
				{
					return value;
				}
			}
		}
		return null;
	}

	public Dictionary<long, bool> GetJingJieTaskData()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<long, bool> dictionary = new Dictionary<long, bool>();
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(playerData.attribute);
		if (jingjieData.getItem == null)
		{
			return null;
		}
		string[] array = jingjieData.getItem.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			if (playerData.acupointJlDataList != null && playerData.acupointJlDataList.Contains(num))
			{
				dictionary[num] = true;
			}
			else
			{
				dictionary[num] = false;
			}
		}
		string[] ptTasks = jingjieData.GetPtTasks();
		for (int j = 0; j < ptTasks.Length; j++)
		{
			long num2 = long.Parse(ptTasks[j]);
			if (Singleton<GDataManager>.Instance.GetTaskDataById(num2) != null)
			{
				dictionary[num2] = true;
			}
		}
		return dictionary;
	}

	public List<long> GetAllJingJieTaskData()
	{
		List<long> list = new List<long>();
		for (int i = 1; i <= 10; i++)
		{
			string[] ptTasks = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(i).GetPtTasks();
			for (int j = 0; j < ptTasks.Length; j++)
			{
				long num = long.Parse(ptTasks[j]);
				if (Singleton<GDataManager>.Instance.GetTaskDataById(num) != null)
				{
					list.Add(num);
				}
			}
		}
		return list;
	}

	public List<long> GetJingJieWuDaoTask()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<int, AttributeData> item in Singleton<GDataManager>.Instance.m_attributeDataDic)
		{
			string[] ptTasks = item.Value.GetPtTasks();
			for (int i = 0; i < ptTasks.Length; i++)
			{
				long num = long.Parse(ptTasks[i]);
				if (Singleton<GDataManager>.Instance.GetTaskDataById(num) != null)
				{
					list.Add(num);
				}
			}
		}
		return list;
	}

	public bool IsShowMapWg()
	{
		return PlayerPrefs.GetInt("ShowMapWg") == 1;
	}

	public List<Dictionary<int, int>> GetOtherItemList(string collect2)
	{
		List<Dictionary<int, int>> list = new List<Dictionary<int, int>>();
		if (!string.IsNullOrEmpty(collect2))
		{
			string[] array = collect2.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				if (array2.Length > 2)
				{
					int num = UnityEngine.Random.Range(0, 100);
					int.TryParse(array2[2], out var result);
					if (num < result)
					{
						Dictionary<int, int> dictionary = new Dictionary<int, int>();
						int.TryParse(array2[0], out var result2);
						int.TryParse(array2[1], out var result3);
						dictionary[result2] = result3;
						list.Add(dictionary);
					}
				}
			}
		}
		return list;
	}

	public bool IsOneFangGe(Transform trager)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null || MapManager.Instance == null || MapManager.Instance.curretMapView == null)
		{
			return false;
		}
		Point point = MapManager.Instance.curretMapView.WorldToMap(trager.position - MapManager.Instance.curretMapView._transform.position);
		if (playerData.posX == point.X)
		{
			return playerData.posY == point.Y;
		}
		return false;
	}

	public void PlayerTeamChange(int npcId, bool inTeam = true, NPCData npc = null, Action callback = null, bool isJqInTeam = false, bool donotChangeLove = false, bool isGymsGuarder = false, bool IsWorkOnShop = false)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			DeBugHelper.LogError("主角数据为空");
			return;
		}
		if (!IsWorkOnShop && !isGymsGuarder && playerData.jqNpcSkill == 1 && npc.touchId >= 10000 && !isJqInTeam && inTeam)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("key13");
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			return;
		}
		if (npc == null)
		{
			playerData.m_nPCDataDic.TryGetValue(npcId, out npc);
		}
		if (inTeam)
		{
			if (npc.IsOnPlayerTeam())
			{
				UIManager.Instance.ShowGetItemAddToList(null, npc.name + "已存在队伍中!", 0L);
				return;
			}
			npc.inTeam = PlayerTeamType.Player;
			npc.battleId = 0;
			npc.onceInTeam = 1;
			if (npc.inTeamMapId == 0)
			{
				npc.inTeamMapId = npc.birthplace;
				npc.inTeamPoint = npc.GetPoint();
				if (npc.inTeamMapId <= 0 || !FunTool.IsPointValid(npc.inTeamPoint))
				{
					npc.inTeamMapId = MapManager.Instance?.GetCurrMapId() ?? 0;
					npc.inTeamPoint = npc.GetNpcEntity()?.GetPoint() ?? new Point(0, 0);
				}
			}
			AddItemOrEquipByPlayer(npc.itemList, npc.miJiitemList, npc.listMyEuipData);
			if (GamePlaySingleton<NpcFollowManager>.Instance.IsNewPartnerAutoSetFollow() && npc.CanFollowRole() && !isGymsGuarder)
			{
				GamePlaySingleton<NpcFollowManager>.Instance.SetNpcFollowRole(npc, follow: true);
			}
			else
			{
				Singleton<NpcManager>.Instance.DeleteNpcEntity(npc);
			}
			npc.StopAction(finish: false);
			GamePlaySingleton<NpcWageManager>.Instance.CheckNpcWageNotice(npc);
		}
		else
		{
			if (npc.jiaoQingId != 0 && playerData.m_allBattle != null)
			{
				foreach (int key in playerData.m_allBattle.Keys)
				{
					if (playerData.m_allBattle[key].jiaoQingId == npc.jiaoQingId)
					{
						playerData.m_allBattle.Remove(key);
						break;
					}
				}
			}
			EventSystem.Fire(EventName.OnUpDataTouch);
			npc.inTeam = PlayerTeamType.None;
			npc.StopAction(finish: false);
			if (npc.IsFollowRole())
			{
				GamePlaySingleton<NpcFollowManager>.Instance.SetNpcFollowRole(npc, follow: false);
			}
			npc.LeavePlayerTeam(isJqInTeam || npc.touchId >= 10000);
		}
		if (callback != null)
		{
			callback?.Invoke();
		}
	}

	public void AddItemOrEquipByPlayer(Dictionary<int, int> npcItemData, List<MyItemData> npcMiJiData, List<MyEuipData> npcEquipData)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			return;
		}
		if (npcItemData != null)
		{
			if (playerData.listMyItemData == null)
			{
				playerData.listMyItemData = new List<MyItemData>();
			}
			foreach (int itemID in npcItemData.Keys)
			{
				MyItemData myItemData = playerData.listMyItemData.Find((MyItemData data) => data.itemId == itemID);
				if (myItemData != null)
				{
					myItemData.count += npcItemData[itemID];
					continue;
				}
				MyItemData myItemData2 = new MyItemData();
				myItemData2.itemId = itemID;
				myItemData2.count = npcItemData[itemID];
				myItemData2._guid = MyItemData.GetItemGuid();
				playerData.listMyItemData.Add(myItemData2);
			}
			npcItemData.Clear();
		}
		if (npcMiJiData != null)
		{
			if (playerData.listMyItemData == null)
			{
				playerData.listMyItemData = new List<MyItemData>();
			}
			int i;
			for (i = 0; i < npcMiJiData.Count; i++)
			{
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(npcMiJiData[i].itemId);
				if (gItemDataById != null && gItemDataById.最大叠加 > 1)
				{
					MyItemData myItemData3 = playerData.listMyItemData.Find((MyItemData x) => x.itemId == npcMiJiData[i].itemId);
					if (myItemData3 != null)
					{
						myItemData3.count++;
					}
					else
					{
						playerData.listMyItemData.Add(npcMiJiData[i]);
					}
				}
				else
				{
					playerData.listMyItemData.Add(npcMiJiData[i]);
				}
			}
			npcMiJiData.Clear();
		}
		if (npcEquipData != null)
		{
			if (playerData.listMyEuipData == null)
			{
				playerData.listMyEuipData = new List<MyEuipData>();
			}
			for (int num = 0; num < npcEquipData.Count; num++)
			{
				npcEquipData[num].wearId = 0;
				npcEquipData[num].guid = MyEuipData.GetNewGuid();
				playerData.listMyEuipData.Add(npcEquipData[num]);
			}
			npcEquipData.Clear();
		}
	}

	public void ChangeBattleTeam(NPCData nPCData, int index, bool inTeam, Action callBack = null)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			return;
		}
		if (playerData.m_allBattle == null)
		{
			playerData.m_allBattle = new Dictionary<int, NPCData>();
		}
		NPCData value;
		bool flag = playerData.m_allBattle.TryGetValue(index, out value);
		if (inTeam)
		{
			if (!flag)
			{
				playerData.m_allBattle.Add(index, nPCData);
			}
			else
			{
				playerData.m_allBattle[index] = nPCData;
			}
		}
		else if (flag)
		{
			playerData.m_allBattle.Remove(index);
		}
		callBack?.Invoke();
	}

	public void SetOutfit(OutfitData outfitData)
	{
		if (outfitData == null)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		string text = ((outfitData.npc == null) ? playerData.avatarData : outfitData.npc.avatarName);
		int num = ((outfitData.npc == null) ? playerData.sex : outfitData.npc.sex);
		if (outfitData.outfitValue == null || outfitData.outfitValue.Count == 0)
		{
			outfitData.outfitValue = new Dictionary<CreateRoleBodyDataStyle, int>();
			outfitData.outfitValue.Add(CreateRoleBodyDataStyle.Clothes, 1);
		}
		if (!outfitData.outfitUp)
		{
			text = Singleton<CreateRoleDataManager>.Instance.ReplaceAvatar(text, CreateRoleBodyDataStyle.Clothes, (num == 1) ? 65 : 31);
			if (outfitData.npc == null)
			{
				playerData.avatarData = text;
			}
			else
			{
				outfitData.npc.avatarName = text;
			}
		}
		else
		{
			foreach (KeyValuePair<CreateRoleBodyDataStyle, int> item in outfitData.outfitValue)
			{
				text = Singleton<CreateRoleDataManager>.Instance.ReplaceAvatar(text, item.Key, item.Value);
				if (outfitData.npc == null)
				{
					playerData.avatarData = text;
				}
				else
				{
					outfitData.npc.avatarName = text;
				}
			}
		}
		EventSystem.Fire(EventName.UpDataAvatarShow);
		EventSystem.Fire(EventName.UpDataAvatarShowTou);
		EventSystem.Fire(EventName.UpDataAvatarShowSpine, outfitData.npc);
	}

	public void SetZhuiZhongTaskPos(long taskId, int mapId, int posX, int posY)
	{
		if (taskId == 0L)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<MyTaskData> list = playerData.listTraceTask;
		if (list == null)
		{
			list = new List<MyTaskData>();
		}
		playerData.m_traceTaskMapIdTemp.Clear();
		playerData.m_traceTaskMapPosTemp.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			long taskId2 = list[i].taskId;
			if (taskId2 == taskId)
			{
				playerData.m_traceTaskMapIdTemp.Add(taskId2, mapId);
				playerData.m_traceTaskMapPosTemp.Add(taskId2, new Point(posX, posY));
				continue;
			}
			if (playerData.m_traceTaskMapId.ContainsKey(taskId2))
			{
				playerData.m_traceTaskMapIdTemp.Add(taskId2, playerData.m_traceTaskMapId[taskId2]);
			}
			if (playerData.m_traceTaskMapPos.ContainsKey(taskId2))
			{
				playerData.m_traceTaskMapPosTemp.Add(taskId2, playerData.m_traceTaskMapPos[taskId2]);
			}
		}
		playerData.m_traceTaskMapId.Clear();
		playerData.m_traceTaskMapPos.Clear();
		foreach (KeyValuePair<long, int> item in playerData.m_traceTaskMapIdTemp)
		{
			playerData.m_traceTaskMapId.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<long, Point> item2 in playerData.m_traceTaskMapPosTemp)
		{
			playerData.m_traceTaskMapPos.Add(item2.Key, item2.Value);
		}
	}

	public (int, int, int) GetTaskProcessMapId(long taskId)
	{
		if (taskId == 0L)
		{
			return (0, 0, 0);
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<MyTaskData> listDoTask = playerData.GetListDoTask();
		List<MyTaskData> list = new List<MyTaskData>();
		list.AddRange(listDoTask);
		if (playerData.m_zhiYingTipShow.Count > 0)
		{
			foreach (KeyValuePair<long, string> item in playerData.m_zhiYingTipShow)
			{
				MyTaskData myTaskData = new MyTaskData();
				myTaskData.finish = false;
				myTaskData.taskId = item.Key;
				myTaskData.taskValue = 0;
				list.Add(myTaskData);
			}
		}
		MyTaskData myTaskData2 = new MyTaskData();
		myTaskData2.finish = false;
		myTaskData2.taskId = taskId;
		myTaskData2.taskValue = 0;
		if (!list.Contains(myTaskData2))
		{
			list.Add(myTaskData2);
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (taskId != list[i].taskId)
			{
				continue;
			}
			GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(taskId);
			if (taskDataById == null || taskDataById.IsMainTask())
			{
				break;
			}
			TaskProcess taskProcessByIndex = taskDataById.GetTaskProcessByIndex(list[i].taskValue);
			if (taskProcessByIndex == null)
			{
				break;
			}
			List<TaskProcessTouch> listTouchsMain = taskProcessByIndex.GetListTouchsMain();
			for (int j = 0; j < listTouchsMain.Count; j++)
			{
				if (j != 0)
				{
					continue;
				}
				int touchId = listTouchsMain[j].GetTouchId();
				TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(touchId);
				if (touchDataById == null)
				{
					return (listTouchsMain[j].GetMapPos().Item1, listTouchsMain[j].GetMapPos().Item2, listTouchsMain[j].GetMapPos().Item3);
				}
				if (playerData.touchMoveMap != null && playerData.touchMoveMap.ContainsKey(touchDataById.id))
				{
					foreach (TouchObjPos touchObjPo in playerData.GetTouchObjPos(playerData.touchMoveMap[touchDataById.id]))
					{
						if (touchObjPo.id == touchDataById.id)
						{
							return (playerData.touchMoveMap[touchDataById.id], touchObjPo.x, touchObjPo.y);
						}
					}
					return (playerData.touchMoveMap[touchDataById.id], 1, 1);
				}
				TouchShowCondition touchShowCondition = touchDataById.GetListTouchShowCondition()[0];
				return (touchShowCondition.mapId, touchShowCondition.x, touchShowCondition.y);
			}
			break;
		}
		return (0, 0, 0);
	}

	private void AddNpcLove(MyItemData itemData, NPCData npcData)
	{
		if (npcData == null)
		{
			return;
		}
		Dictionary<int, GItemData> dicItemDataAll = Singleton<GDataManager>.Instance.dicItemDataAll;
		if (!dicItemDataAll.ContainsKey(itemData.itemId))
		{
			return;
		}
		List<(string, string)> itemUseDes = dicItemDataAll[itemData.itemId].GetItemUseDes(itemData, npcData);
		if (itemUseDes == null || itemUseDes.Count <= 0)
		{
			return;
		}
		int num = 0;
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("MiJiDesContentTipTxt");
		for (int i = 0; i < itemUseDes.Count; i++)
		{
			string value = itemUseDes[i].Item2.Substring(15, 6);
			if (!textByKey.Contains(value))
			{
				num++;
			}
		}
		npcData.love += num;
		npcData.love = Mathf.Clamp(npcData.love, -100, 100);
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("AddNpcLoveTipTxt");
		UIManager.Instance.ShowGetItemAddToList(null, string.Format(textByKey2, npcData.name, num), 0L);
	}

	public NpcEntity MakeJqNpcByNpcId(TouchData touch, Point point)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (Singleton<NpcDataManager>.Instance.IsTouchNpcNeedIgnore(touch.id))
		{
			return null;
		}
		Dictionary<int, NPCData> touch2 = playerData.m_touch;
		MakeNpcData makeNpcData = new MakeNpcData();
		if (touch2 != null && touch2.ContainsKey(touch.id))
		{
			touch2[touch.id].avatarName = touch.avatarData;
			makeNpcData.MyData = touch2[touch.id];
			if (makeNpcData.MyData.isGymsGuarder || makeNpcData.MyData.IsOnBag() || (makeNpcData.MyData.IsOnPlayerTeam() && !makeNpcData.MyData.IsFollowRole()))
			{
				return null;
			}
		}
		else
		{
			makeNpcData.MyData.name = touch.name;
			makeNpcData.MyData.avatarName = touch.avatarData;
		}
		makeNpcData.targetTran = MapManager.Instance.tran_npcRoot;
		makeNpcData.WeaponType = WeaponType.拳;
		makeNpcData.point = point;
		makeNpcData.myDirection = Singleton<NpcDataManager>.Instance.GetJqNpcDefaultDirection(touch.id);
		int id = touch.id;
		if (playerData.touchMoveMap != null && playerData.touchMoveMap.ContainsKey(id))
		{
			makeNpcData.mapId = playerData.touchMoveMap[id];
		}
		else
		{
			makeNpcData.mapId = touch.GetListTouchShowCondition()[0].mapId;
		}
		makeNpcData.npcId_createType = "jq_" + id;
		makeNpcData.touchId = id;
		makeNpcData.jqNpc = true;
		makeNpcData.roleType = touch.roleType;
		makeNpcData.MyData.birthplace = makeNpcData.mapId;
		return Singleton<NpcManager>.Instance.MakeNpcEntity(makeNpcData);
	}

	public bool IsCanUpByConditions(int Style, string typeNum, NPCData nPCData = null)
	{
		List<int> list = typeNum.ToIntList_2();
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		bool flag = false;
		int num = 0;
		if (nPCData == null)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			switch (Style)
			{
			case 1:
				return list.Contains((int)GetWeaponTypeSmall());
			case 2:
				return playerData.sex == 1;
			case 3:
				return playerData.sex == 2;
			case 4:
				return true;
			case 5:
				if (StringTool.IsNoNullOrEmptyOrZero(typeNum))
				{
					num = GetSkillWxId(playerData.m_myWxSkillList);
					if (num > 0 && dicBattleWuxueToSkillData.ContainsKey(num))
					{
						flag = list.Contains(dicBattleWuxueToSkillData[num].weapon.ToInt());
					}
					return playerData.friendsSan + playerData.friendsEr > 0 && flag;
				}
				return playerData.friendsSan + playerData.friendsEr > 0;
			case 6:
				if (StringTool.IsNoNullOrEmptyOrZero(typeNum))
				{
					num = GetSkillWxId(playerData.m_myWxSkillList);
					if (num > 0 && dicBattleWuxueToSkillData.ContainsKey(num))
					{
						flag = list.Contains(dicBattleWuxueToSkillData[num].weapon.ToInt());
					}
					return playerData.friendsSan + playerData.friendsEr < 0 && flag;
				}
				return playerData.friendsSan + playerData.friendsEr < 0;
			case 7:
				return Singleton<LanguageManager>.Instance.GetTextByKey("Xing_1").Equals(playerData.firstName);
			case 8:
				num = GetSkillWxId(playerData.m_myWxSkillList);
				if (num > 0 && dicBattleWuxueToSkillData.ContainsKey(num))
				{
					flag = list.Contains(dicBattleWuxueToSkillData[num].weapon.ToInt());
				}
				return flag;
			}
		}
		else
		{
			switch (Style)
			{
			case 1:
				return list.Contains((int)nPCData.GetWeaponTypeSmall());
			case 2:
				return nPCData.sex == 1;
			case 3:
				return nPCData.sex == 2;
			case 4:
				return false;
			case 5:
				if (StringTool.IsNoNullOrEmptyOrZero(typeNum))
				{
					num = GetSkillWxId(nPCData.m_myWxSkillList);
					if (num > 0 && dicBattleWuxueToSkillData.ContainsKey(num))
					{
						flag = list.Contains(dicBattleWuxueToSkillData[num].weapon.ToInt());
					}
					return nPCData.good + nPCData.evil > 0 && flag;
				}
				return nPCData.good + nPCData.evil > 0;
			case 6:
				if (StringTool.IsNoNullOrEmptyOrZero(typeNum))
				{
					num = GetSkillWxId(nPCData.m_myWxSkillList);
					if (num > 0 && dicBattleWuxueToSkillData.ContainsKey(num))
					{
						flag = list.Contains(dicBattleWuxueToSkillData[num].weapon.ToInt());
					}
					return nPCData.good + nPCData.evil < 0 && flag;
				}
				return nPCData.good + nPCData.evil < 0;
			case 7:
				return Singleton<LanguageManager>.Instance.GetTextByKey("Xing_1").Equals(nPCData.firstName);
			case 8:
				num = GetSkillWxId(nPCData.m_myWxSkillList);
				if (num > 0 && dicBattleWuxueToSkillData.ContainsKey(num))
				{
					flag = list.Contains(dicBattleWuxueToSkillData[num].weapon.ToInt());
				}
				return flag;
			}
		}
		return false;
	}

	public int GetSkillWxId(Dictionary<int, Dictionary<int, string>> wxkillDic)
	{
		if (wxkillDic != null && wxkillDic.Count > 0)
		{
			using Dictionary<int, Dictionary<int, string>>.KeyCollection.Enumerator enumerator = wxkillDic.Keys.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return 0;
	}

	public string GetTipsByBattleZsId(string zsId, string mutexGroup)
	{
		int.TryParse(mutexGroup, out var result);
		if (result == 0)
		{
			return string.Empty;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		int num = 0;
		foreach (KeyValuePair<int, Dictionary<int, string>> myWxSkill in playerData.m_myWxSkillList)
		{
			if (myWxSkill.Value.ContainsValue(zsId))
			{
				num = myWxSkill.Key;
				break;
			}
		}
		if (num == 0)
		{
			return string.Empty;
		}
		if (dicBattleWuxueToSkillData.ContainsKey(num))
		{
			List<string> list = dicBattleWuxueToSkillData[num].Skill.ToStringList_1();
			int result2 = 0;
			List<string> list2 = new List<string>();
			List<int> list3 = new List<int>();
			foreach (string item2 in list)
			{
				if (playerData.m_allOnSkillList.Contains(item2) && dicBattleSkillData.ContainsKey(item2) && StringTool.IsNoNullOrEmptyOrZero(dicBattleSkillData[item2].mutexGroup) && StringTool.IsNoNullOrEmptyOrZero(dicBattleSkillData[item2].mutexPriority))
				{
					int.TryParse(dicBattleSkillData[item2].mutexGroup, out result2);
					int.TryParse(dicBattleSkillData[item2].mutexPriority, out var result3);
					if (result2 == result)
					{
						list2.Add(item2);
						list3.Add(result3);
					}
				}
			}
			if (list2.Count > 0 && list3.Count > 0)
			{
				int item = list3.Max();
				int index = list3.IndexOf(item);
				if (dicBattleSkillData.ContainsKey(list2[index]))
				{
					return dicBattleSkillData[list2[index]].Des;
				}
			}
		}
		return string.Empty;
	}

	public void AddArrestNum(int num, NPCData npcData = null)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int arrestNum = playerData.ArrestNum;
		playerData.ArrestNum = Math.Max(0, playerData.ArrestNum + num);
		int num2 = playerData.ArrestNum - arrestNum;
		if (num2 != 0)
		{
			if (num2 < 0 && playerData.ArrestNum == 0)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("ArrestByZeroTipTxt"), 0L);
			}
			string itemName = ((num2 < 0) ? Singleton<LanguageManager>.Instance.GetTextByKey("MinusArrestTipTxt", Mathf.Abs(num)) : ((npcData == null) ? Singleton<LanguageManager>.Instance.GetTextByKey("AddArrestTipTxt2", num) : Singleton<LanguageManager>.Instance.GetTextByKey("AddArrestTipTxt1", npcData.name, num)));
			UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L, isWarning: true);
		}
	}

	public bool CheckZaoyiFull(int ID, NPCData npc = null)
	{
		if (ID == 0)
		{
			return true;
		}
		float num = 1f;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (npc != null)
		{
			if (npc.m_aptitudeData.Count > ID - 1)
			{
				num = ((npc.m_aptitudeData[ID - 1] == 0f) ? 1f : npc.m_aptitudeData[ID - 1]);
			}
			return (int)(num * 10f * (float)Singleton<GDataManager>.Instance.GetWuqiTypeData(ID).formula + 0.5f) <= npc.wqzy[ID];
		}
		if (playerData.m_aptitudeData.Count > ID - 1)
		{
			num = ((playerData.m_aptitudeData[ID - 1] == 0f) ? 1f : playerData.m_aptitudeData[ID - 1]);
		}
		return (int)(num * 10f * (float)Singleton<GDataManager>.Instance.GetWuqiTypeData(ID).formula + 0.5f) <= playerData.wqzy[ID];
	}

	public bool ZhuiZhongTaskIsFull()
	{
		List<long> list = new List<long>();
		Dictionary<long, bool> jingJieTaskData = GetJingJieTaskData();
		if (jingJieTaskData != null)
		{
			foreach (KeyValuePair<long, bool> item in jingJieTaskData)
			{
				if (item.Key > 1000)
				{
					list.Add(item.Key);
				}
			}
		}
		List<MyTaskData> listTraceTask = Singleton<GDataManager>.Instance.playerData.listTraceTask;
		int num = listTraceTask.Count;
		List<long> list2 = new List<long>();
		for (int num2 = listTraceTask.Count - 1; num2 >= 0; num2--)
		{
			list2.Add(listTraceTask[num2].taskId);
			if (list.Contains(listTraceTask[num2].taskId) || Singleton<GDataManager>.Instance.playerData.IsTaskClose(listTraceTask[num2].taskId) || listTraceTask[num2].taskId <= 10 || listTraceTask[num2].finish || Singleton<GDataManager>.Instance.GetTaskDataById(listTraceTask[num2].taskId) == null || (Singleton<GDataManager>.Instance.playerData.setTaskDongJie != null && Singleton<GDataManager>.Instance.playerData.setTaskDongJie.Contains(listTraceTask[num2].taskId)))
			{
				list2.Remove(listTraceTask[num2].taskId);
				num--;
			}
		}
		DeBugHelper.LogErrorList("追踪的任务=====", list2);
		if (num >= 4)
		{
			return true;
		}
		return false;
	}

	public void SetSanCaiBookState(Dictionary<int, Dictionary<int, bool>> dict)
	{
		for (int i = 1; i < 4; i++)
		{
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			Dictionary<int, bool> value;
			bool flag = dict.TryGetValue(i, out value);
			for (int j = 0; j < 5; j++)
			{
				if (flag)
				{
					if (!value.ContainsKey(j))
					{
						value.TryAdd(j, j == 0);
					}
				}
				else
				{
					dictionary.TryAdd(j, j == 0);
				}
			}
			dict.TryAdd(i, dictionary);
		}
	}

	public void SetSanCaiBookState(PlayerData playerData)
	{
		SetSanCaiBookState(playerData.m_sanCaiBookPosLockState);
		if (!playerData.m_sanCaiBookPosLockState.TryGetValue(3, out var value))
		{
			return;
		}
		foreach (int key in value.Keys)
		{
			if (!value[key] && playerData.m_myTfList.Contains(4002))
			{
				value[key] = true;
				break;
			}
		}
	}

	public void SetSkillZsData(PlayerData playerData)
	{
		if (!playerData.m_myTfList.Contains(3005))
		{
			return;
		}
		hasRandomSkillIDList.Clear();
		_ = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<string, BattleSkillData> skillZsDict = Singleton<GDataManager>.Instance.dicBattleSkillData;
		List<int> list = playerData.m_allSkillList.Keys.ToList();
		if (playerData.m_allOnSkillList == null)
		{
			playerData.m_allOnSkillList = new List<string>();
		}
		list.ForEach(delegate(int wxID)
		{
			playerData.m_allSkillList[wxID].ForEach(delegate(string zsID)
			{
				if (skillZsDict.ContainsKey(zsID) && skillZsDict[zsID].ActiveType == BattleSkillActiveType.被动 && playerData.attribute >= skillZsDict[zsID].attribute && !playerData.m_allOnSkillList.Contains(zsID))
				{
					hasRandomSkillIDList.Add(zsID);
				}
			});
		});
		if (hasRandomSkillIDList.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, hasRandomSkillIDList.Count);
			playerData.m_allOnSkillList.Add(hasRandomSkillIDList[index]);
		}
	}

	public long GetPaiMaiJiShouTime(long time)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int num = WorldTime.Standard_day * 5 - 120 - 1;
		return playerData.gameTime - (num + time);
	}

	public string GetPaiMaiJiShouShow(long time)
	{
		int num = (int)GetPaiMaiJiShouTime(time);
		if (num < 0)
		{
			num = Mathf.Abs(num);
			WorldTime.GetTime(num, out var _, out var _, out var paramD, out var paramS);
			if (paramD == 0)
			{
				return $"{0}日{paramS}时辰 ";
			}
			return $"{paramD - 1}日{paramS}时辰 ";
		}
		return string.Empty;
	}

	public void CheckPaiMaiJiShou()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<int> list = null;
		foreach (KeyValuePair<int, PaiMaiHang> jiShowItem in playerData.jiShowItemList)
		{
			if (jiShowItem.Value == null)
			{
				continue;
			}
			long num = 0L;
			long result = 0L;
			long num2 = 0L;
			if (jiShowItem.Value.myEuip != null)
			{
				num = jiShowItem.Value.myEuip.paiTime;
				_ = jiShowItem.Value.myEuip.paiNum;
				num2 = jiShowItem.Value.myEuip.paiSuccessTime;
				long.TryParse(jiShowItem.Value.myEuip.paiPlayerNum, out result);
			}
			else if (jiShowItem.Value.myItem != null)
			{
				num = jiShowItem.Value.myItem.paiTime;
				_ = jiShowItem.Value.myItem.paiNum;
				num2 = jiShowItem.Value.myItem.paiSuccessTime;
				long.TryParse(jiShowItem.Value.myItem.paiPlayerNum, out result);
			}
			if (num2 == -1)
			{
				if (GetPaiMaiJiShouTime(num) >= 0)
				{
					if (list == null)
					{
						list = new List<int>();
					}
					list.Add(jiShowItem.Key);
					if (jiShowItem.Value.myEuip != null)
					{
						playerData.listMyEuipData.Add(jiShowItem.Value.myEuip);
					}
					else if (jiShowItem.Value.myItem != null)
					{
						playerData.listMyItemData.Add(jiShowItem.Value.myItem);
					}
					PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, Singleton<LanguageManager>.Instance.GetTextByKey("UIPaiMaiHangMsg_1"), Singleton<LanguageManager>.Instance.GetTextByKey("UIPaiMaiHangMsg_2"), jiShowItem.Value.NPC);
				}
			}
			else if (GetPaiMaiJiShouTime(num) >= 0 || num + num2 <= playerData.gameTime)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(jiShowItem.Key);
				long num3 = 1L;
				if (jiShowItem.Value.myEuip != null)
				{
					long.TryParse(jiShowItem.Value.myEuip.paiPlayerNum, out var result2);
					num3 = jiShowItem.Value.myEuip.paiNum * result2;
				}
				else if (jiShowItem.Value.myItem != null)
				{
					long.TryParse(jiShowItem.Value.myItem.paiPlayerNum, out var result3);
					num3 = jiShowItem.Value.myItem.paiNum * result3;
				}
				PigeonMsgHelper.SendPigeonMsgWithAwards(new List<(int, int)> { (1002, (int)num3) }, Singleton<LanguageManager>.Instance.GetTextByKey("UIPaiMaiHangMsg_3"), Singleton<LanguageManager>.Instance.GetTextByKey("UIPaiMaiHangMsg_4"), jiShowItem.Value.NPC);
			}
		}
		if (list != null && list.Count > 0)
		{
			foreach (int item in list)
			{
				playerData.jiShowItemList.Remove(item);
			}
		}
		if (playerData.buySkillData.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, long> buySkillDatum in playerData.buySkillData)
		{
			if (playerData.gameTime < buySkillDatum.Value + WorldTime.Standard_day * playerData.buySkillDays)
			{
				continue;
			}
			bool flag = false;
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			if (playerData.m_DeadNpcDataDic.ContainsKey((int)buySkillDatum.Key))
			{
				flag = true;
				text = playerData.m_DeadNpcDataDic[(int)buySkillDatum.Key].GetName();
			}
			else
			{
				foreach (NPCData value in playerData.m_nPCDataDic.Values)
				{
					if (value.id == buySkillDatum.Key)
					{
						value.itemList.Clear();
						value.miJiitemList.Clear();
						value.listMyEuipData.Clear();
						value.listEquip.Clear();
						value.money = 0;
						value.goldCoin = 0;
						value.Kill();
						text = value.name;
						MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(value.GetMapId());
						if (mapConfigById != null)
						{
							text2 = mapConfigById.地图名称;
						}
						text3 = value.point.X.ToString();
						text4 = value.point.Y.ToString();
						break;
					}
				}
			}
			if (flag)
			{
				PigeonMsgHelper.SendPigeonMsgWithAwards(new List<(int, int)> { (1002, (int)playerData.buySkillMoney) }, Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_9"), Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_20", text), playerData.buySkillNpc);
			}
			else
			{
				PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_9"), Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_8", text, text2, text3, text4), playerData.buySkillNpc);
			}
			playerData.buySkillData.Clear();
			break;
		}
	}

	public bool GetHuaFaIsOpenWqPiHui()
	{
		if (!SteamHelper.HasDLC_deluxe())
		{
			return false;
		}
		return PlayerPrefs.GetInt("ShowMapHaoHua") == 2;
	}

	public string GetHuaFaPiHuiName(int WeaponType, string WeaponName)
	{
		List<string> list = new List<string>
		{
			"", "wuqi/qingren/zhidao11", "wuqi/zhongren/zhongren11", "wuqi/changbing/gun12", "wuqi/shanzi/shanzi16", "wuqi/anqi/anqi12", "", "", "", "wuqi/shuangshouqingren/shuangshouqingren12",
			"wuqi/shengbiao/shengbiao12", "wuqi/gongjian/gongjian11", "wuqi/ruanbian/ruanbian11", "wuqi/huoqiang/huoqiang12", "wuqi/duanbing/duanbing14"
		};
		List<string> list2 = new List<string> { "wuqi/qingren/jian11", "wuqi/changbing/qiang12" };
		if (list.Count >= WeaponType)
		{
			string result = list[WeaponType - 1];
			if (StringTool.IsNoNullOrEmptyOrZero(WeaponName))
			{
				if (!WeaponName.Contains("gongjian") && WeaponName.Contains("jian"))
				{
					result = list2[0];
				}
				else if (!WeaponName.Contains("huoqiang") && WeaponName.Contains("qiang"))
				{
					result = list2[1];
				}
			}
			return result;
		}
		return string.Empty;
	}
}
