using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GProject;
using UnityEngine;

public class GymsDataGenerator : Singleton<GymsDataGenerator>
{
	public void CheckNewGymsGen()
	{
		List<GymsData> list = new List<GymsData>();
		List<GymsData> list2 = new List<GymsData>();
		Dictionary<int, GymsData> allGymsData = GamePlaySingleton<GymsManager>.Instance.GetAllGymsData();
		foreach (GymsMainConf value in GymsConfig.gymsMainConfDic.Values)
		{
			if (value.id == 0)
			{
				Debug.LogError("武馆配置存在异常Id：{conf.id}");
			}
			else if (allGymsData.ContainsKey(value.id))
			{
				GymsData gymsData = allGymsData[value.id];
				if (gymsData.shopItemIds == null || gymsData.shopItemIds.Count == 0)
				{
					gymsData.shopItemIds = new List<int>();
					list2.Add(gymsData);
				}
			}
			else
			{
				GymsData gymsData2 = GenerateGymsData(value);
				allGymsData[value.id] = gymsData2;
				list.Add(gymsData2);
			}
		}
		if (list.Count != 0)
		{
			List<List<int>> list3 = GetAllTypeShopItemIdList().Select(delegate(List<int> list7)
			{
				List<int> list6 = new List<int>();
				foreach (int item in list7)
				{
					if (!GamePlaySingleton<GymsManager>.Instance.IsShopItemSellOnGyms(item))
					{
						list6.Add(item);
					}
				}
				return list6;
			}).ToList().FindAll((List<int> d) => d.Count > 0);
			if (list3.Count == 0)
			{
				Debug.LogError("秘籍品类数量不够分配给武馆");
				return;
			}
			foreach (GymsData item2 in list)
			{
				if (list3.Count == 0)
				{
					Debug.LogError("秘籍品类数量不够分配给武馆");
					break;
				}
				item2.shopItemIds = list3[0];
				list3.RemoveAt(0);
			}
			int _last = 0;
			foreach (List<int> item3 in list3)
			{
				int key = (_last = FunTool.GetRandomItemListInCollection(list, 1, (GymsData d) => allGymsData.Count == 1 || d.id != _last)[0].id);
				allGymsData[key].shopItemIds.AddRange(item3);
			}
		}
		foreach (GymsData item4 in list)
		{
			if (item4.shopItemIds == null || item4.shopItemIds.Count == 0)
			{
				item4.shopItemIds = new List<int>();
				list2.Add(item4);
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		List<List<int>> list4 = GetAllTypeShopItemIdList().FindAll((List<int> d) => d.Count > 0);
		List<int> list5 = new List<int>();
		foreach (List<int> item5 in list4)
		{
			list5.AddRange(item5);
		}
		if (list5.Count == 0)
		{
			return;
		}
		int num = 0;
		int a = list5.Count / list2.Count + 1;
		a = Mathf.Min(a, 10);
		foreach (GymsData item6 in list2)
		{
			for (int num2 = 0; num2 < a; num2++)
			{
				if (num >= list5.Count)
				{
					break;
				}
				item6.shopItemIds.Add(list5[num]);
				num++;
			}
		}
	}

	public IEnumerator GenerateAllGymsData()
	{
		Singleton<GDataManager>.Instance.playerData.m_gymsGlobalData = new GymsGlobalData();
		GymsGlobalData gymsGlobalData = Singleton<GDataManager>.Instance.playerData.m_gymsGlobalData;
		Dictionary<int, GymsData> allGymsData = gymsGlobalData.allGymsData;
		allGymsData.Clear();
		foreach (GymsMainConf value2 in GymsConfig.gymsMainConfDic.Values)
		{
			if (allGymsData.ContainsKey(value2.id))
			{
				Debug.LogError("武馆配置存在重复Id");
			}
			if (value2.id == 0)
			{
				Debug.LogError("武馆配置存在异常Id：{conf.id}");
				continue;
			}
			GymsData value = GenerateGymsData(value2);
			allGymsData[value2.id] = value;
		}
		List<List<int>> allTypeShopItemIdList = GetAllTypeShopItemIdList();
		foreach (GymsData value3 in allGymsData.Values)
		{
			if (allTypeShopItemIdList.Count == 0)
			{
				Debug.LogError("秘籍品类数量不够分配给武馆");
				break;
			}
			value3.shopItemIds = allTypeShopItemIdList[0];
			allTypeShopItemIdList.RemoveAt(0);
		}
		int _last = 0;
		foreach (List<int> item in allTypeShopItemIdList)
		{
			int key = (_last = FunTool.GetRandomItemListInCollection(allGymsData.Keys, 1, (int d) => allGymsData.Count == 1 || d != _last)[0]);
			allGymsData[key].shopItemIds.AddRange(item);
		}
		gymsGlobalData.allDefierDataFromOldOwner.Clear();
		gymsGlobalData.lastMonthlyIncomeTimeSign = string.Empty;
		gymsGlobalData.nextDefierGenerateTime = 0L;
		gymsGlobalData.nextDefierGenerateGymsId = 0;
		gymsGlobalData.defierGenerateCDEndTime = 0L;
		yield return null;
	}

	public GymsData GenerateGymsData(GymsMainConf conf)
	{
		GymsData gymsData = new GymsData
		{
			id = conf.id,
			mapId = conf.MapId,
			staffList = new List<GymsStaffData>(),
			ownerId = 0,
			shopItemIds = new List<int>(),
			monthlyIncome = GymsConfig.GetGymsMonthlyIncome(conf.id),
			defierOwnTime = 0L
		};
		foreach (int item2 in conf.Staffs.ToIntList('_'))
		{
			if (!GymsConfig.gymsJobConfDic.TryGetValue(item2, out var value))
			{
				Debug.LogError($"未定义武馆job id:{item2}");
				continue;
			}
			GymsStaffData item = GenerateGymsStaffData(value, gymsData);
			gymsData.staffList.Add(item);
		}
		gymsData.MakeJiaoQing();
		gymsData.UpdateOwnerId();
		return gymsData;
	}

	public GymsStaffData GenerateGymsStaffData(GymsJobConf conf, GymsData gymsData)
	{
		NPCData npcData = GenerateGymsNpcData(conf, gymsData);
		return new GymsStaffData
		{
			guid = Guid.NewGuid().ToString(),
			id = conf.id,
			staffType = conf.Type,
			npcData = npcData
		};
	}

	public GymsStaffData GenerateGymsStaffData(GymsStaffType staffType, GymsData gymsData)
	{
		List<KeyValuePair<int, GymsJobConf>> randomItemListInCollection = FunTool.GetRandomItemListInCollection(GymsConfig.gymsJobConfDic, 1, (KeyValuePair<int, GymsJobConf> conf) => conf.Value.Type == staffType);
		if (randomItemListInCollection.Count == 0)
		{
			Debug.LogError($"武馆job配置缺少{staffType}类型");
			return null;
		}
		GymsJobConf value = randomItemListInCollection[0].Value;
		return GenerateGymsStaffData(value, gymsData);
	}

	public NPCData GenerateGymsNpcData(GymsJobConf conf, GymsData gymsData)
	{
		Singleton<GDataManager>.Instance.LoadListNameData();
		int num = UnityEngine.Random.Range(1, 3);
		(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(num == 1);
		NpcTempData npcData = new NpcTempData
		{
			id = GymsConfig.GetGymsStaffNpcId(conf.Type, gymsData.id),
			name = GymsConfig.GetGymsStaffName(aRangeName.Item1 + aRangeName.Item2, conf.Type, gymsData.id),
			sex = num,
			attribute = GymsConfig.GetGymsStaffAttribute(conf),
			map = gymsData.mapId,
			point = GymsConfig.GetGymsStaffPoint(gymsData.id, conf.Type)
		};
		NPCData temporarilyNpcData = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcData);
		temporarilyNpcData.nameM = aRangeName.Item2;
		(temporarilyNpcData.nameX, _) = aRangeName;
		if (!string.IsNullOrEmpty(conf.Avatar))
		{
			temporarilyNpcData.avatarName = conf.Avatar;
		}
		temporarilyNpcData.dialogTsID = GymsConfig.GetGymsJobDialogId(gymsData.id, conf.Type);
		return temporarilyNpcData;
	}

	public GymsStaffData GenerateGymsDefierData(GymsData gymsData)
	{
		Dictionary<string, GymsStaffData> allDefierDataFromOldOwner = GamePlaySingleton<GymsManager>.Instance.GetAllDefierDataFromOldOwner();
		if (allDefierDataFromOldOwner.Count > 0 && FunTool.Prob(GamePlaySingleton<GymsManager>.Instance.defierGenerateFromOldOwnerPro))
		{
			GymsStaffData randomItemInCollection = FunTool.GetRandomItemInCollection(allDefierDataFromOldOwner.Values);
			if (randomItemInCollection != null)
			{
				allDefierDataFromOldOwner.Remove(randomItemInCollection.guid);
				return randomItemInCollection.Owner2Defier(gymsData.id);
			}
		}
		int gymsRandomDefierId = GymsConfig.GetGymsRandomDefierId(gymsData.id);
		GymsJobConf gymsJobConf;
		if (gymsRandomDefierId != 0)
		{
			gymsJobConf = GymsConfig.gymsJobConfDic[gymsRandomDefierId];
		}
		else
		{
			gymsJobConf = FunTool.GetRandomItemInCollection(GymsConfig.gymsJobConfDic.Values, (GymsJobConf d) => d.Type == GymsStaffType.Defier);
			if (gymsJobConf == null)
			{
				Debug.LogError("武馆生成挑战者错误");
				return null;
			}
		}
		return GenerateGymsStaffData(gymsJobConf, gymsData);
	}

	public List<List<int>> GetAllTypeShopItemIdList()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ShopItemData value3 in Singleton<GDataManager>.Instance.m_listShopItemData.Values)
		{
			if (value3.type == GymsConfig.gymsShopTypeId)
			{
				dictionary[value3.itemId] = value3.id;
			}
		}
		Dictionary<string, List<int>> dictionary2 = new Dictionary<string, List<int>>();
		foreach (KeyValuePair<int, GItemData> item in Singleton<GDataManager>.Instance.dicGItemData5)
		{
			if (!(item.Value.类型 == "江湖散学") && !(item.Value.类型 == "江湖通式"))
			{
				continue;
			}
			if (!dictionary.TryGetValue(item.Key, out var value))
			{
				Debug.LogError($"武馆秘籍商品未开放出售， itemId: {item.Key}");
				continue;
			}
			string 附属名 = item.Value.附属名;
			if (!dictionary2.TryGetValue(附属名, out var value2))
			{
				value2 = (dictionary2[附属名] = new List<int>());
			}
			value2.Add(value);
		}
		new List<List<int>>(dictionary2.Keys.Count);
		System.Random random = new System.Random();
		return (from v in dictionary2.Values
			select new
			{
				ran = random.Next(),
				value = v
			} into x
			orderby x.ran
			select x.value).ToList();
	}
}
