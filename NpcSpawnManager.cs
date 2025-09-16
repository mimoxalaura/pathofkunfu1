using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using IEvent;
using Manager;
using Sirenix.Utilities;
using UnityEngine;
using WorldEvolution.Characteristics;

public class NpcSpawnManager : GamePlaySingleton<NpcSpawnManager>
{
	private PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	private long nowTime => Singleton<GDataManager>.Instance.playerData.gameTime;

	public static string GetBabySexStr(IJiaoQingable data)
	{
		return Singleton<LanguageManager>.Instance.GetTextByKey((data.sex == 1) ? "Spawn_ChildSexName1" : "Spawn_ChildSexName2");
	}

	public static string GetAdultSexStr(IJiaoQingable data)
	{
		return Singleton<LanguageManager>.Instance.GetTextByKey((data.sex == 1) ? "Spawn_ParentSexName1" : "Spawn_ParentSexName2");
	}

	public long GetPregnancyTime()
	{
		return playerData.pregnancyTime switch
		{
			0 => 3, 
			1 => 5, 
			_ => 10, 
		} * WorldTime.Standard_month;
	}

	public IPregnable GetPregnableById(int id)
	{
		if (id == 1)
		{
			return playerData;
		}
		return playerData.m_nPCDataDic[id];
	}

	[ContextMenu("孕妇立即诞下婴儿（测试）", false)]
	private void Test_ChildBornAtOnce()
	{
		List<IPregnable> list = new List<IPregnable>(playerData.m_nPCDataDic.Values);
		list.Add(playerData);
		list.AddRange(playerData.m_touch.Values);
		foreach (IPregnable item in list)
		{
			if (item.IsPregnancy())
			{
				item.ChildBirth();
			}
		}
	}

	[ContextMenu("立即与此人怀孕（测试）", false)]
	private void Test_PregnancyWithCurrNpc()
	{
		NPCData npcData = UIManager.Instance.GetUI<UIMain>().m_npcTalk.GetNpcData();
		if (npcData != null && npcData.sex != playerData.sex)
		{
			if (npcData.sex == 2)
			{
				npcData.Pregnancy(playerData.id);
			}
			else
			{
				playerData.Pregnancy(npcData.jiaoQingId);
			}
		}
	}

	[ContextMenu("刷新繁衍配置（测试）", false)]
	private void RefreshAllNpcSpawnConfig()
	{
		NpcSpawnConfig.ReLoadAllConf();
	}

	private void OnEnable()
	{
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEnterMap);
		EventSystem.Bind<int>(EventName.WorldTimeY, OnWorldTimeYearUpdate);
		EventSystem.Bind<int>(EventName.WorldTimeM, OnWorldTimeMonthUpdate);
		EventSystem.Bind<int>(EventName.WorldTimeD, OnWorldTimeDayUpdate);
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEnterMap);
		EventSystem.UnBind<int>(EventName.WorldTimeY, OnWorldTimeYearUpdate);
		EventSystem.UnBind<int>(EventName.WorldTimeM, OnWorldTimeMonthUpdate);
		EventSystem.UnBind<int>(EventName.WorldTimeD, OnWorldTimeDayUpdate);
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
	}

	private void OnReSetGame()
	{
	}

	public void OnEnterMap(int mapId, int x, int y)
	{
		CheckChildGrowError();
	}

	private void CheckChildGrowError()
	{
		foreach (NPCData value in playerData.m_nPCDataDic.Values)
		{
			if (value.m_sanxueEquip == null)
			{
				value.AutoLearnSanxue();
			}
		}
	}

	public void OnWorldTimeYearUpdate(int delta)
	{
	}

	public void OnWorldTimeMonthUpdate(int delta)
	{
		for (int i = 0; i < delta; i++)
		{
			int timeAtTime = WorldTime.GetTimeAtTime(nowTime - (delta - i - 1) * WorldTime.Standard_month, TimeUnit.M);
			CheckNpcAgeGrowUp(timeAtTime);
			CheckNpcLifeEnd(timeAtTime);
		}
	}

	public void OnWorldTimeDayUpdate(int day)
	{
		for (int i = 0; i < day; i++)
		{
			long time = nowTime - (day - i - 1) * WorldTime.Standard_day;
			CheckPregnancy(time);
		}
	}

	public void OnWorldTimeHourUpdate(int shour)
	{
		CheckDeadNpcDestroy();
	}

	private void CheckNpcAgeGrowUp(int month)
	{
		StartCoroutine(co_CheckNpcAgeGrowUp(month));
	}

	private IEnumerator co_CheckNpcAgeGrowUp(int month)
	{
		yield return new WaitUntil(() => !UINpcNamed.HasNamedQueue());
		List<int> addAges = NpcSpawnConfig.GetAddAttrAges();
		foreach (NPCData value in playerData.m_nPCDataDic.Values)
		{
			checkNpc(value);
		}
		void checkNpc(NPCData n)
		{
			if (n.birthMonth == month)
			{
				n.age++;
				if ((n.fatherId == 1 || n.motherId == 1) && addAges.Contains(n.age))
				{
					n.surplusAttributeNum += NpcSpawnConfig.globalConfDic.AddAttrNum;
					PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_ChildGrowMailTile"), Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_ChildGrowMailContent", n.name), n);
				}
				if (n.age == NpcSpawnConfig.GetBabyEndAge())
				{
					OnNpcAgeBabyEnd(n);
				}
				if (n.age == NpcSpawnConfig.GetChildEndAge())
				{
					OnNpcAgeChildEnd(n);
				}
			}
		}
	}

	private void CheckNpcLifeEnd(int month)
	{
		if (Singleton<GDataManager>.Instance.playerData.sjNpcOver == 1)
		{
			return;
		}
		foreach (NPCData value in playerData.m_nPCDataDic.Values)
		{
			if (value.birthMonth <= month && value.lifeSpan > 0 && value.age > 0 && value.IsAlive() && value.age >= value.lifeSpan)
			{
				value.AddLife(string.Format(Singleton<GDataManager>.Instance.m_explainDataDic["npcOver"].txt, value.name));
				value.Kill(NpcDeathType.Natural);
			}
		}
	}

	private void CheckDeadNpcDestroy()
	{
		List<NPCData> list = new List<NPCData>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (NPCData value in playerData.m_nPCDataDic.Values)
		{
			if (!value.IsAlive() && nowTime >= value.destroyTime)
			{
				list.Add(value);
				hashSet.Add(value.hometownId);
			}
		}
		foreach (NPCData item in list)
		{
			Singleton<NpcDataManager>.Instance.RemoveNpcData(item);
		}
		foreach (int item2 in hashSet)
		{
			GamePlaySingleton<WorldEvolutionManager>.Instance.CheckCityNpcPopulation(item2);
		}
	}

	private void CheckPregnancy(long time)
	{
		List<IPregnable> list = new List<IPregnable>(playerData.m_nPCDataDic.Values);
		list.Add(playerData);
		list.AddRange(playerData.m_touch.Values);
		foreach (IPregnable item in list)
		{
			if (item.IsPregnancy())
			{
				if (item.pregnancyData.IsTimeToChildbirth(time))
				{
					item.ChildBirth();
					break;
				}
				if (item is NPCData npcData)
				{
					Singleton<PlayerDataManager>.Instance.SetMapBuffer("10026", show: true, npcData, item.pregnancyData.pregnancyStartTime);
				}
			}
		}
	}

	public void TryPregnancy(IPregnable src, int destId)
	{
		if (!FunTool.Prob(NpcSpawnConfig.globalConfDic.PregnacyPro))
		{
			return;
		}
		IPregnable pregnableById = GetPregnableById(destId);
		if (pregnableById == null)
		{
			Debug.LogError("同房失败，没有对象");
			return;
		}
		SexType sex = (SexType)src.sex;
		SexType sex2 = (SexType)pregnableById.sex;
		if (sex == sex2)
		{
			Debug.LogError("同房失败，性别相同");
		}
		else if (sex == SexType.Female)
		{
			src.Pregnancy(destId);
		}
		else
		{
			pregnableById.Pregnancy(src.jiaoQingId);
		}
	}

	public void OnPregnant(IPregnable mother, int fatherId)
	{
		if (mother.sex != 2)
		{
			Debug.LogError($"怀孕失败，不是女性：{mother.sex}");
			return;
		}
		List<int> list = NpcSpawnConfig.globalConfDic.PregnacyAgeLimit.ToIntList('_');
		if (mother.age < list[0] || mother.age > list[1])
		{
			Debug.LogError($"怀孕失败，年龄太小或太大：{mother.age}");
		}
		else if (!mother.IsPregnancy() && mother.ChildCount < NpcSpawnConfig.globalConfDic.PregnacyMaxTimes)
		{
			mother.pregnancyData = new PregnancyData
			{
				pregnancyStartTime = nowTime,
				motherId = mother.jiaoQingId,
				fatherId = fatherId
			};
			IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(fatherId);
			IJiaoQingable jiaoQingableById2 = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(mother.pregnancyData.motherId);
			bool flag = jiaoQingableById2.id == playerData.id;
			bool flag2 = false;
			if (jiaoQingableById.id == playerData.id)
			{
				flag2 = true;
				PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_PregnancyMailTile"), Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_PregnancyMailContent1", jiaoQingableById2.GetName()), jiaoQingableById2 as NPCData);
			}
			if (jiaoQingableById2.id == playerData.id)
			{
				flag2 = true;
				PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_PregnancyMailTile"), Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_PregnancyMailContent2", jiaoQingableById.GetName()), jiaoQingableById as NPCData);
			}
			jiaoQingableById2.AddLife(Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_PregnancyLifeContent1", jiaoQingableById.GetName(), jiaoQingableById2.GetName()));
			jiaoQingableById.AddLife(Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_PregnancyLifeContent2", jiaoQingableById2.GetName(), jiaoQingableById.GetName()));
			if (flag2)
			{
				NpcActionUtil.BroadcastWorldActionMsg(Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_PregnancyWorldMsg", jiaoQingableById2.GetName(), jiaoQingableById.GetName()), WorldMsgFiltrType.AllWorld);
			}
			else
			{
				NpcActionUtil.BroadcastWorldActionMsg(Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_PregnancyWorldMsg", jiaoQingableById2.GetName(), jiaoQingableById.GetName()), WorldMsgFiltrType.SameMap, 0, Singleton<NpcDataManager>.Instance.GetJiaoQingableById(mother.pregnancyData.motherId) as NPCData);
			}
			if (flag)
			{
				Singleton<PlayerDataManager>.Instance.SetMapBuffer("10026", show: true);
			}
			else
			{
				Singleton<PlayerDataManager>.Instance.SetMapBuffer("10026", show: true, Singleton<NpcDataManager>.Instance.GetJiaoQingableById(mother.pregnancyData.motherId) as NPCData);
			}
		}
	}

	public void ChildBirth(IPregnable mother)
	{
		List<int> list = NpcSpawnConfig.globalConfDic.PregnacyAgeLimit.ToIntList('_');
		if (mother.age < list[0])
		{
			return;
		}
		if (!mother.IsPregnancy())
		{
			Debug.LogError($"分娩失败，并未怀孕：{mother.id}");
			return;
		}
		IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(mother.pregnancyData.fatherId);
		IJiaoQingable data_mother = Singleton<NpcDataManager>.Instance.GetJiaoQingableById((mother.pregnancyData.motherId == 0) ? mother.touchId : mother.pregnancyData.motherId);
		if (jiaoQingableById == null || data_mother == null)
		{
			Debug.LogError("分娩失败，父母信息丢失");
			return;
		}
		bool isMyPregnancy = data_mother.id == playerData.id;
		bool flag = isMyPregnancy || jiaoQingableById.id == playerData.id;
		NPCData child = NewChildData(data_mother, jiaoQingableById);
		mother.pregnancyData = null;
		string childSexStr = GetBabySexStr(child);
		if (flag)
		{
			child.love = 80;
			Singleton<PlayerDataManager>.Instance.PlayerTeamChange(child.id, inTeam: true, child);
		}
		data_mother.AddLife(Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_ChildBornLifeContent1", childSexStr));
		jiaoQingableById.AddLife(Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_ChildBornLifeContent2", data_mother.GetName(), childSexStr));
		if (isMyPregnancy)
		{
			Singleton<PlayerDataManager>.Instance.SetMapBuffer("10026", show: false);
		}
		else
		{
			Singleton<PlayerDataManager>.Instance.SetMapBuffer("10026", show: false, Singleton<NpcDataManager>.Instance.GetJiaoQingableById(mother.jiaoQingId) as NPCData);
		}
		if (!flag)
		{
			return;
		}
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_ChildBornAndNamedTitle");
		string empty = string.Empty;
		UINpcNamed.OpenView(content: (!isMyPregnancy) ? Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_ChildBornAndNamedTip1", childSexStr) : Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_ChildBornAndNamedTip2", childSexStr), child: child, callback: delegate(string nameX, string nameM)
		{
			if (!string.IsNullOrEmpty(nameX))
			{
				child.nameX = nameX;
			}
			if (!string.IsNullOrEmpty(nameM))
			{
				child.nameM = nameM;
			}
			child.name = child.nameX + child.nameM;
			string itemName = string.Format(Singleton<GDataManager>.Instance.m_explainDataDic["giveKid"].txt, child.name);
			UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
			if (isMyPregnancy)
			{
				PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_PregnancyMailTile"), Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_ChildBornMailContent1", childSexStr), child);
			}
			else
			{
				PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_PregnancyMailTile"), Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_ChildBornMailContent2", data_mother.GetName(), childSexStr), child);
			}
		}, title: textByKey);
	}

	private NPCData NewChildData(IJiaoQingable mother, IJiaoQingable father)
	{
		NPCData nPCData = new NPCData();
		Singleton<NpcDataManager>.Instance.AddNpcData(nPCData);
		bool flag = mother.id == playerData.id || father.id == playerData.id;
		Singleton<GDataManager>.Instance.LoadListNameData();
		int num = (nPCData.sex = Random.Range(1, 3));
		nPCData.nameX = father.firstName;
		if (string.IsNullOrEmpty(nPCData.nameX))
		{
			nPCData.nameX = mother.firstName;
		}
		nPCData.nameM = Singleton<GDataManager>.Instance.GetARangeName(num == 1).Item2;
		nPCData.name = nPCData.nameX + nPCData.nameM;
		nPCData.avatarName = "baby";
		nPCData.birthplace = 0;
		nPCData.point = default(Point);
		nPCData.hometownId = (flag ? MapManager.Instance.GetCurrBigMapId() : (mother as NPCData).hometownId);
		nPCData.hometownPoint = (flag ? MapManager.GetMapDefaultPoint(nPCData.hometownId) : (mother as NPCData).hometownPoint);
		nPCData.houseId = ((mother.id == 1) ? father.houseId : ((father.id == 1) ? mother.houseId : mother.houseId));
		nPCData.age = NpcSpawnConfig.GetBirthAge();
		nPCData.birthDay = nowTime;
		nPCData.birthMonth = WorldTime.GetTimeAtTime(nowTime, TimeUnit.M);
		nPCData.born = ((Random.Range(0, 2) == 1) ? father.born : mother.born);
		nPCData.health = Random.Range(80, 101);
		nPCData.will = Random.Range(0, 101);
		int minInclusive = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[17].c1;
		int num3 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[17].c2;
		nPCData.lifeSpan = Random.Range(minInclusive, num3 + 1);
		nPCData.lichang = Random.Range(-5, 6) + (mother.lichang + father.lichang) / 2;
		nPCData.prestige = 0;
		nPCData.good = 0;
		nPCData.evil = 0;
		nPCData.attribute = 1;
		SetNewChildCharacteristic(nPCData, father, mother);
		SetNewChildLikeAndHate(nPCData);
		nPCData.AutoLearnSanxue();
		GamePlaySingleton<WorldEvolutionManager>.Instance.SetNpcBattleAI(nPCData);
		nPCData.AddRandomAptitude();
		nPCData.fatherId = father.jiaoQingId;
		nPCData.motherId = mother.jiaoQingId;
		nPCData.AddJiaoQing(JiaoQinType.FuMu, nPCData.motherId);
		nPCData.AddJiaoQing(JiaoQinType.FuMu, nPCData.fatherId);
		foreach (int jiaoQingId in Singleton<NpcDataManager>.Instance.GetJiaoQingIdList(mother, JiaoQinType.ZiNv))
		{
			NPCData npcData = FunTool.GetNpcData(jiaoQingId);
			if (npcData.fatherId == nPCData.fatherId)
			{
				nPCData.AddJiaoQing(JiaoQinType.TongHuai, npcData.id);
				npcData.AddJiaoQing(JiaoQinType.TongHuai, nPCData.id);
			}
		}
		foreach (int jiaoQingId2 in Singleton<NpcDataManager>.Instance.GetJiaoQingIdList(father, JiaoQinType.ZiNv))
		{
			NPCData npcData2 = FunTool.GetNpcData(jiaoQingId2);
			if (npcData2.motherId == nPCData.motherId)
			{
				nPCData.AddJiaoQing(JiaoQinType.TongHuai, npcData2.id);
				npcData2.AddJiaoQing(JiaoQinType.TongHuai, nPCData.id);
			}
		}
		mother.AddJiaoQing(JiaoQinType.ZiNv, nPCData.id);
		father.AddJiaoQing(JiaoQinType.ZiNv, nPCData.id);
		return nPCData;
	}

	public void SetNewChildLikeAndHate(NPCData child)
	{
		int minInclusive = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[12].c1;
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[12].c2;
		int minInclusive2 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[13].c1;
		int num2 = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[13].c2;
		int getCount = Random.Range(minInclusive, num + 1);
		int num3 = Random.Range(minInclusive2, num2 + 1);
		child.like = new List<int>();
		child.hate = new List<int>();
		List<int> randomNumberList = GamePlaySingleton<WorldEvolutionManager>.Instance.GetRandomNumberList(1, Singleton<GDataManager>.Instance.m_likeDataDic.Count, getCount);
		for (int i = 0; i < randomNumberList.Count; i++)
		{
			if (i < num3)
			{
				child.like.Add(randomNumberList[i]);
			}
			else
			{
				child.hate.Add(randomNumberList[i]);
			}
		}
	}

	public void SetNewChildCharacteristic(NPCData child, IJiaoQingable father, IJiaoQingable mother)
	{
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, CharacteristicData> dicCharacteristic = Singleton<GDataManager>.Instance.m_characteristicDataDic;
		if (father != null && father.characteristicNew != null)
		{
			hashSet.AddRange(FunTool.GetRandomItemListInCollection(father.characteristicNew, 10, (int d) => dicCharacteristic.ContainsKey(d) && dicCharacteristic[d].type == 2));
		}
		if (mother != null && mother.characteristicNew != null)
		{
			hashSet.AddRange(FunTool.GetRandomItemListInCollection(mother.characteristicNew, 10, (int d) => dicCharacteristic.ContainsKey(d) && dicCharacteristic[d].type == 2));
		}
		int num = Random.Range(0, 100);
		int a = ((num >= 20) ? ((num < 80) ? 1 : 2) : 0);
		a = Mathf.Min(a, hashSet.Count);
		for (int num2 = 0; num2 < a; num2++)
		{
			int item = hashSet.ElementAt(Random.Range(0, hashSet.Count));
			child.characteristicNew.Add(item);
			hashSet.Remove(item);
		}
		int randomCount = 2 - a;
		Singleton<CharacteristicsManager>.Instance.GeneratorNpcRandomCharacteristics(child, randomCount, randomYiQi: true);
	}

	private void OnNpcAgeBabyEnd(NPCData data)
	{
		bool num = data.motherId == playerData.id || data.fatherId == playerData.id;
		data.avatarName = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatarForChildren(data.sex);
		if (num && GamePlaySingleton<NpcFollowManager>.Instance.IsNewPartnerAutoSetFollow() && data.CanFollowRole())
		{
			GamePlaySingleton<NpcFollowManager>.Instance.SetNpcFollowRole(data, follow: true);
		}
	}

	private void OnNpcAgeChildEnd(NPCData data)
	{
		data.age = NpcSpawnConfig.GetRealAdultAge();
		bool num = data.motherId == playerData.id || data.fatherId == playerData.id;
		data.avatarName = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(data.sex);
		int roleType = ((data.sex == 2) ? 1 : 0);
		if (data.IsFollowRole())
		{
			GamePlaySingleton<NpcFollowManager>.Instance.SetNpcFollowRole(data, follow: false);
			GamePlaySingleton<NpcFollowManager>.Instance.SetNpcFollowRole(data, follow: true);
		}
		else if ((bool)data.entity)
		{
			MakeNpcData data2 = data.entity.GetData();
			data2.roleType = roleType;
			data.entity.SetData(data2);
		}
		if (num)
		{
			StartCoroutine(ShowChildAdultPopBoxTip(data));
		}
		EventSystem.Fire(EventName.OnUpDataTouch);
	}

	private IEnumerator ShowChildAdultPopBoxTip(NPCData data)
	{
		while (GameManager.Instance.IsOnTalk)
		{
			yield return null;
		}
		UIManager.Instance.ShowUI<UITip>().ShowTip(null, Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_ChildGrowEndNoticeContent", data.GetName()), null, null, hideCancelBtn: true);
	}

	public bool CheckNoSameName(string sX, string sM, NPCData npcData)
	{
		string value = sX + sM;
		if (playerData.GetName().Equals(value))
		{
			return false;
		}
		foreach (NPCData value2 in playerData.m_nPCDataDic.Values)
		{
			if (value2 != npcData && value2.GetOriginName().Equals(value))
			{
				return false;
			}
		}
		foreach (NPCData value3 in playerData.m_DeadNpcDataDic.Values)
		{
			if (value3 != npcData && value3.GetOriginName().Equals(value))
			{
				return false;
			}
		}
		return true;
	}
}
