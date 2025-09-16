using System;
using System.Collections.Generic;
using GProject;

public class GSpineAnimationData
{
	private WeaponType weaponType;

	private WeaponType weaponType2;

	private Dictionary<string, GSpineAnimationItem> dicGSpineAnimationItem;

	public string name { get; set; }

	public string weapon { get; set; }

	public string GeDang { get; set; }

	public string GongJi1 { get; set; }

	public string GongJi2 { get; set; }

	public string jifei { get; set; }

	public string jineng { get; set; }

	public float distance { get; set; }

	public float distanceSkill { get; set; }

	public string shanbi { get; set; }

	public string shouji { get; set; }

	public string tiaohui { get; set; }

	public string siwang { get; set; }

	public string yidong { get; set; }

	public string daiji { get; set; }

	public string gui { get; set; }

	public string tiaoru { get; set; }

	public string gui_daiji { get; set; }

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

	public GSpineAnimationItem GetSpineAnimationItem(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return null;
		}
		GSpineAnimationItem value = null;
		if (dicGSpineAnimationItem == null)
		{
			dicGSpineAnimationItem = new Dictionary<string, GSpineAnimationItem>();
		}
		dicGSpineAnimationItem.TryGetValue(key, out value);
		if (value == null)
		{
			value = new GSpineAnimationItem(key);
			dicGSpineAnimationItem.Add(key, value);
		}
		return value;
	}
}
