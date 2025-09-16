using System.Collections.Generic;

public class KillerOrgTaskData
{
	private List<int> paramList;

	public int id { get; set; }

	public string title { get; set; }

	public string desc { get; set; }

	public string param { get; set; }

	public int prestige { get; set; }

	public int coin { get; set; }

	public List<int> GetParamList()
	{
		if (paramList == null)
		{
			paramList = param.ToIntList();
		}
		return paramList;
	}
}
