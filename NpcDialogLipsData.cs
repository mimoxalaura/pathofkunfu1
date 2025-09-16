using System;

public class NpcDialogLipsData
{
	public int id { get; set; }

	public string name { get; set; }

	public string param { get; set; }

	public string term { get; set; }

	public string value { get; set; }

	public string eParam { get; set; }

	public string eTerm { get; set; }

	public string eValue { get; set; }

	public string lipsTips { get; set; }

	public string fun { get; set; }

	public string mathP { get; set; }

	public string mathN { get; set; }

	public string battle { get; set; }

	public int cdTime { get; set; }

	public string succParam { get; set; }

	public string succValue { get; set; }

	public string failParam { get; set; }

	public string failValue { get; set; }

	public int succDialog { get; set; }

	public int failDialog { get; set; }

	public int succAttackDialog { get; set; }

	public int failAttackDialog { get; set; }

	public int count { get; set; }

	public int regainTime { get; set; }

	public string tsParam { get; set; }

	public string succTips { get; set; }

	public string failTips { get; set; }

	public string RestrictTips { get; set; }

	private string GetTip(string tip, NPCData npcData, bool isNpc)
	{
		if (tip.Contains("{0}", StringComparison.Ordinal))
		{
			string text = npcData.GetName();
			string text2 = Singleton<GDataManager>.Instance.playerData.GetName();
			if (tip.Contains("{1}", StringComparison.Ordinal))
			{
				return string.Format(tip, isNpc ? text : text2, isNpc ? text2 : text);
			}
			return string.Format(tip, isNpc ? text : text2);
		}
		return tip;
	}

	public void ShowSuccTips(NPCData npcData, bool isNpcFirst = true)
	{
		if (string.IsNullOrEmpty(succTips))
		{
			return;
		}
		foreach (string item in succTips.ToStringList('_'))
		{
			string tip = GetTip(item, npcData, isNpcFirst);
			UIManager.Instance.ShowGetItemAddToList(null, tip, 0L);
		}
	}

	public void ShowFailTips(NPCData npcData, bool isNpcFirst = true)
	{
		if (string.IsNullOrEmpty(failTips))
		{
			return;
		}
		foreach (string item in failTips.ToStringList('_'))
		{
			GetTip(item, npcData, isNpcFirst);
		}
	}
}
