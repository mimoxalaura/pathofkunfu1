using System.Collections.Generic;
using SpringGUI;

public class CaptureLipsNode : UITreeData
{
	public string dialog;

	public int healthDelta;

	public int obeyDelta;

	public int loveDelta;

	public string mapBuff;

	public string playImage;

	public string playImageTitle = string.Empty;

	public HashSet<SexType> sexNoAllow = new HashSet<SexType>();

	public CaptureLipsNode()
	{
	}

	public CaptureLipsNode(string name, int layer)
		: base(name, layer)
	{
	}

	public bool IsValid()
	{
		if (!string.IsNullOrEmpty(Name) || !string.IsNullOrEmpty(dialog) || GetChildCount() > 0)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(mapBuff) || !string.IsNullOrEmpty(playImage))
		{
			return true;
		}
		if (healthDelta != 0 || obeyDelta != 0 || loveDelta != 0)
		{
			return true;
		}
		return false;
	}

	public bool IsAllowShow(NPCData npc)
	{
		if (npc == null)
		{
			return true;
		}
		SexType sex = (SexType)npc.sex;
		if (sexNoAllow.Contains(sex))
		{
			return false;
		}
		return true;
	}
}
