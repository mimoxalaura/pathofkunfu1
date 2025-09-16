public class GymsStaffData
{
	public string guid;

	public int id;

	public NPCData npcData;

	public GymsStaffType staffType;

	public GymsStaffData Owner2Defier(int gymsId)
	{
		staffType = GymsStaffType.Defier;
		UpdateNpcData(gymsId);
		return this;
	}

	public GymsStaffData Owner2DefierWaiting(int gymsId)
	{
		staffType = GymsStaffType.DefierWaiting;
		UpdateNpcData(gymsId);
		return this;
	}

	public GymsStaffData Defier2Owner(int gymsId)
	{
		staffType = GymsStaffType.Owner;
		UpdateNpcData(gymsId);
		return this;
	}

	public void UpdateNpcData(int gymsId = 999)
	{
		GymsData gymsDataByNpcData = GamePlaySingleton<GymsManager>.Instance.GetGymsDataByNpcData(npcData);
		if (staffType != GymsStaffType.Guarder)
		{
			npcData.id = GymsConfig.GetGymsStaffNpcId(staffType, gymsId);
			if (staffType != GymsStaffType.Defier)
			{
				gymsDataByNpcData?.MakeJiaoQing();
			}
			else
			{
				GymsConfig.ClearGymsStaffJiaoQing(npcData);
			}
		}
		if (staffType != GymsStaffType.DefierWaiting)
		{
			npcData.name = GymsConfig.GetGymsStaffName(this, gymsId);
			npcData.dialogTsID = GymsConfig.GetGymsJobDialogId(gymsId, staffType);
			npcData.point = GymsConfig.GetGymsStaffPoint(gymsId, staffType);
			if (staffType == GymsStaffType.Defier)
			{
				npcData.birthplace = 0;
			}
			else
			{
				npcData.birthplace = GymsConfig.GetGymsMapId(gymsId);
			}
			npcData.SetTagIcon(null);
			if (staffType == GymsStaffType.Owner || (staffType == GymsStaffType.PupilBig && gymsDataByNpcData.IsMyOwn))
			{
				string tagIcon = "Tag/1003";
				npcData.SetTagIcon(tagIcon);
				npcData.entity?.UpdateTagIcon();
			}
		}
	}
}
