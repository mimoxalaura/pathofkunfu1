using GProject;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class LiftSkillIcon : ViewMonoBehaviour, ICell
{
	[SerializeField]
	[BindField("Icon")]
	private Button btn_clickBtn;

	[SerializeField]
	[BindField("Icon/icon")]
	private Image image_icon;

	[SerializeField]
	[BindField("Icon/name")]
	private Text text_name;

	[SerializeField]
	[BindField("select")]
	private GameObject obj_select;

	[SerializeField]
	[BindField("mask")]
	private GameObject obj_mask;

	private UILiftSkill myUILiftSkill;

	private GItemData myitemData;

	public void SetData(UILiftSkill uILiftSkill, GItemData itemData, GEquipData gEquip = null, bool btn = true)
	{
		myUILiftSkill = uILiftSkill;
		if (gEquip != null)
		{
			Singleton<GDataManager>.Instance.LoadIcon(image_icon, gEquip.icon);
			text_name.color = new Color(0f, 0f, 0f, 1f);
			text_name.text = gEquip.道具名;
			return;
		}
		myitemData = itemData;
		Singleton<GDataManager>.Instance.LoadIcon(image_icon, itemData.icon);
		text_name.color = new Color(0f, 0f, 0f, 1f);
		text_name.text = itemData.道具名;
		if (btn)
		{
			btn_clickBtn.onClick.RemoveAllListeners();
			btn_clickBtn.onClick.AddListener(delegate
			{
				myUILiftSkill.SetItemIndex(itemData.id);
			});
			if (!uILiftSkill.isXueXi(itemData))
			{
				obj_mask.SetActive(value: true);
				text_name.color = new Color(0.5f, 0.5f, 0.5f, 1f);
			}
			else
			{
				obj_mask.SetActive(value: false);
			}
		}
	}

	public GItemData GetItemData()
	{
		return myitemData;
	}

	public void SetSelectState(bool isActive)
	{
		obj_select.SetActive(isActive);
	}
}
