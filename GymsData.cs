using System;
using System.Collections.Generic;

public class GymsData
{
	public int id { get; set; }

	public int mapId { get; set; }

	public List<GymsStaffData> staffList { get; set; }

	public int ownerId { get; set; }

	public List<int> shopItemIds { get; set; }

	public (int itemId, int amount) monthlyIncome { get; set; }

	public long defierGenerateCDEndTime { get; set; }

	public long defierOwnTime { get; set; }

	public bool IsMyOwn => ownerId == 1;

	public GymsStaffData GetStaffData(GymsStaffType staffType)
	{
		foreach (GymsStaffData staff in staffList)
		{
			if (staff.staffType == staffType)
			{
				return staff;
			}
		}
		return null;
	}

	public void SetStaffData(GymsStaffType staffType, GymsStaffData staffData = null)
	{
		for (int num = staffList.Count - 1; num >= 0; num--)
		{
			if (staffList[num].staffType == staffType)
			{
				staffList.RemoveAt(num);
			}
		}
		if (staffData != null)
		{
			staffList.Add(staffData);
		}
		if (staffType == GymsStaffType.Owner)
		{
			UpdateOwnerId();
		}
	}

	public void UpdateOwnerId()
	{
		ownerId = 1;
		foreach (GymsStaffData staff in staffList)
		{
			if (staff.staffType == GymsStaffType.Owner)
			{
				ownerId = staff.id;
				break;
			}
		}
	}

	public bool NeedShowGymsStaffNpcEntity(GymsStaffType staffType)
	{
		return staffType switch
		{
			GymsStaffType.Defier => GetStaffData(staffType) != null, 
			GymsStaffType.Owner => true, 
			GymsStaffType.PupilBig => true, 
			GymsStaffType.PupilLittle => true, 
			GymsStaffType.Guarder => GetStaffData(staffType) != null, 
			_ => false, 
		};
	}

	public bool GenerateDifier()
	{
		GymsStaffData gymsStaffData = Singleton<GymsDataGenerator>.Instance.GenerateGymsDefierData(this);
		if (gymsStaffData == null)
		{
			return false;
		}
		if (DoGuard(gymsStaffData))
		{
			return false;
		}
		SetStaffData(GymsStaffType.Defier, gymsStaffData);
		defierOwnTime = Singleton<GDataManager>.Instance.playerData.gameTime + GymsConfig.GetGymsChallengeTimeLimit();
		GamePlaySingleton<GymsManager>.Instance.UpdateGymsNpcEntity(this, GymsStaffType.Defier);
		defierGenerateCDEndTime = GymsConfig.GetDefierGenerateNextCDEndTIme(defierGenerateCDEndTime == 0);
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_DefierMsgTitle");
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_DefierMsgContent", MapManager.GetMapName(mapId), GymsConfig.GetGymsName(id));
		PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, textByKey, textByKey2, gymsStaffData.npcData);
		return true;
	}

	public bool DoGuard(GymsStaffData defier)
	{
		GymsStaffData staffData = GetStaffData(GymsStaffType.Guarder);
		if (staffData == null)
		{
			return false;
		}
		bool flag = true;
		int attribute = defier.npcData.attribute;
		int attribute2 = staffData.npcData.attribute;
		if (attribute2 == attribute)
		{
			flag = FunTool.Prob(80);
		}
		if (attribute2 < attribute)
		{
			flag = FunTool.Prob(80 - (attribute - attribute2) * 30);
		}
		if (flag)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_DoGuardSucc_MsgTitle");
			string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_DoGuardSucc_MsgContent", staffData.npcData.GetOriginName(), MapManager.GetMapName(mapId), GymsConfig.GetGymsName(id), defier.npcData.GetOriginName());
			PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, textByKey, textByKey2, staffData.npcData);
			GamePlaySingleton<GymsManager>.Instance.GymsKeep(defier.npcData);
		}
		else
		{
			GamePlaySingleton<GymsManager>.Instance.DoGymsGuardRemove(staffData.npcData);
			UIManager.Instance.ShowUI<UITip>().ShowTip(Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_DoGuardFail_MsgTitle"), Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_DoGuardFail_MsgContent", staffData.npcData.name, MapManager.GetMapName(mapId), GymsConfig.GetGymsName(id), defier.npcData.GetOriginName()), null, null, hideCancelBtn: true);
		}
		return flag;
	}

	public void SetGuarder(NPCData npcData)
	{
		if (npcData == null)
		{
			SetStaffData(GymsStaffType.Guarder);
			return;
		}
		GymsStaffData staffData = new GymsStaffData
		{
			guid = Guid.NewGuid().ToString(),
			id = npcData.jiaoQingId,
			staffType = GymsStaffType.Guarder,
			npcData = npcData
		};
		SetStaffData(GymsStaffType.Guarder, staffData);
	}

	public void MakeJiaoQing()
	{
		NPCData nPCData = GetStaffData(GymsStaffType.Owner)?.npcData;
		NPCData npcData = GetStaffData(GymsStaffType.PupilBig).npcData;
		NPCData npcData2 = GetStaffData(GymsStaffType.PupilLittle).npcData;
		GymsConfig.ClearGymsStaffJiaoQing(npcData);
		GymsConfig.ClearGymsStaffJiaoQing(npcData2);
		if (nPCData != null)
		{
			GymsConfig.ClearGymsStaffJiaoQing(nPCData);
			nPCData.AddJiaoQing(JiaoQinType.TuDi, npcData.id);
			nPCData.AddJiaoQing(JiaoQinType.TuDi, npcData2.id);
			npcData.AddJiaoQing(JiaoQinType.ShiFu, nPCData.id);
			npcData2.AddJiaoQing(JiaoQinType.ShiFu, nPCData.id);
		}
	}
}
