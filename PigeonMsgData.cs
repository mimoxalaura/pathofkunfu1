using System.Collections.Generic;

public class PigeonMsgData
{
	public int id { get; set; }

	public int type { get; set; }

	public string title { get; set; }

	public string content { get; set; }

	public int npcId { get; set; }

	public int taskId { get; set; }

	public string awards { get; set; }

	public List<(int itemId, int amount)> GetAwards()
	{
		List<(int, int)> list = new List<(int, int)>();
		if (string.IsNullOrEmpty(awards))
		{
			return list;
		}
		List<string> list2 = awards.ToStringList('#');
		if (list2.Count == 0)
		{
			return list;
		}
		foreach (string item2 in FunTool.GetRandomItemInCollection(list2).ToStringList('|'))
		{
			(int, int) item = item2.ToIntValueTuple('_');
			list.Add(item);
		}
		return list;
	}
}
