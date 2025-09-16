using System;

public class LibraryAttributeText
{
	private PartnerBattleAttributeType partnerBattleAttributeType = PartnerBattleAttributeType.未知;

	public string name { get; set; }

	public string cn { get; set; }

	public PartnerBattleAttributeType GetPartnerBattleAttributeType()
	{
		if (partnerBattleAttributeType == PartnerBattleAttributeType.未知)
		{
			Enum.TryParse<PartnerBattleAttributeType>(cn, out partnerBattleAttributeType);
		}
		return partnerBattleAttributeType;
	}
}
