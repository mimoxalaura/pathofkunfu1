using System;
using System.Collections.Generic;
using GProject;

public class WuxueData
{
	private WuxueType wuxueType = WuxueType.Null;

	private WeaponType weaponType;

	private WeaponType weaponType2;

	private List<int> listChildIds;

	private List<int> listConditon;

	public int id { get; set; }

	public string name { get; set; }

	public string level { get; set; }

	public string tip { get; set; }

	public string tip1 { get; set; }

	public string type { get; set; }

	public string sect { get; set; }

	public string weapon { get; set; }

	public string childIds { get; set; }

	public string NomalSkill { get; set; }

	public int lvMax { get; set; }

	public string condition { get; set; }

	public string study { get; set; }

	public string des { get; set; }

	public string icon { get; set; }

	public WuxueType GetWuxueType()
	{
		if (wuxueType == WuxueType.Null)
		{
			type = type.Trim();
			if (!Enum.TryParse<WuxueType>(type, ignoreCase: true, out wuxueType))
			{
				wuxueType = WuxueType.未知;
			}
		}
		return wuxueType;
	}

	public WeaponType GetWeaponType()
	{
		if (weaponType == WeaponType.Null)
		{
			weaponType = WeaponType.未知;
			weaponType2 = WeaponType.未知;
			weapon = weapon.Trim();
			if (!Enum.TryParse<WeaponType>(weapon, out weaponType))
			{
				if (weapon.StartsWith("奇门"))
				{
					weaponType = WeaponType.奇门;
					weapon = weapon.Replace("/", "-");
					weapon = weapon.Replace("奇门-", string.Empty);
					Enum.TryParse<WeaponType>(weapon, out weaponType2);
				}
				else if (weapon.StartsWith("拳"))
				{
					weaponType = WeaponType.拳;
					weaponType2 = weaponType;
				}
				else if (weapon.StartsWith("长兵"))
				{
					weaponType = WeaponType.奇门;
					weapon = weapon.Replace("/", "-");
					weapon = weapon.Replace("长兵-", string.Empty);
					Enum.TryParse<WeaponType>(weapon, out weaponType2);
				}
			}
			else
			{
				weaponType2 = weaponType;
				if (weaponType == WeaponType.枪 || weaponType == WeaponType.棍)
				{
					weaponType = WeaponType.长兵;
				}
			}
		}
		return weaponType;
	}

	public WeaponType GetWeaponTypeSmall()
	{
		GetWeaponType();
		return weaponType2;
	}

	public List<int> GetChildIds()
	{
		if (listChildIds == null)
		{
			listChildIds = childIds.ReplaceChineseStr().ToIntList(';');
		}
		return listChildIds;
	}

	public List<int> GetListCondition()
	{
		if (listConditon == null && !string.IsNullOrEmpty(condition))
		{
			condition = condition.ReplaceChineseStr().Replace("att,", string.Empty);
			listConditon = condition.ToIntList();
		}
		return listConditon;
	}
}
