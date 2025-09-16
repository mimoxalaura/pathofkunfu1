using GProject;
using UnityEngine;

public class UISandBoxNewGuide_WeaponItem : MonoBehaviour
{
	public WeaponTypeSmall weaponType;

	public long videoClipId;

	public string defaultWeaponName;

	public GameObject go_select;

	public void SetSelectState(bool state)
	{
		go_select.SetActive(state);
	}

	private void Start()
	{
		ButtonExtension.Get(base.transform).AddClick(delegate
		{
			UISandBoxNewGuide.Instance.OnSelectWeaponItem(weaponType);
		});
	}
}
