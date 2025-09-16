using System.Collections.Generic;

public class GymsGlobalData
{
	public Dictionary<int, GymsData> allGymsData = new Dictionary<int, GymsData>();

	public Dictionary<string, GymsStaffData> allDefierDataFromOldOwner = new Dictionary<string, GymsStaffData>();

	public string lastMonthlyIncomeTimeSign { get; set; }

	public long nextDefierGenerateTime { get; set; }

	public int nextDefierGenerateGymsId { get; set; }

	public long defierGenerateCDEndTime { get; set; }
}
