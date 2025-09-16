using System.Collections.Generic;
using Gamepad.GamepadEventSystem;
using Gamepad.Selectable;
using GProject.Data;
using UnityEngine;
using UnityEngine.UI;

public sealed class UIAttributeExtra
{
	private static UIAttributeExtra instance;

	public bool isDrag;

	public GameObject skillByIndexObj;

	public static UIAttributeExtra Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new UIAttributeExtra();
			}
			return instance;
		}
	}

	public Dictionary<int, Dictionary<int, string>> SkillList { get; set; }

	private UIAttributeExtra()
	{
	}

	public void SetSelectable(Transform trans, bool isBack = false)
	{
		GameEventManager.Instance.allSelectableItem.Clear();
		if (!trans)
		{
			return;
		}
		SelectableItem[] componentsInChildren = trans.GetComponentsInChildren<SelectableItem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!GameEventManager.Instance.allSelectableItem.Contains(componentsInChildren[i]))
			{
				GameEventManager.Instance.allSelectableItem.Add(componentsInChildren[i]);
			}
		}
		if (isBack)
		{
			if ((bool)skillByIndexObj)
			{
				GameEventManager.Instance.SetSelectGameObject(skillByIndexObj);
			}
		}
		else
		{
			GameEventManager.Instance.SetSelectGameObject(GameEventManager.Instance.allSelectableItem[0]);
		}
	}

	public void AddOkOrBack(Transform trans)
	{
		SelectableItem componentInChildren = trans.FindChildByName("Show/Ok").GetComponentInChildren<SelectableItem>();
		SelectableItem componentInChildren2 = trans.FindChildByName("Show/Back").GetComponentInChildren<SelectableItem>();
		if (!GameEventManager.Instance.allSelectableItem.Contains(componentInChildren))
		{
			GameEventManager.Instance.allSelectableItem.Add(componentInChildren);
		}
		if (!GameEventManager.Instance.allSelectableItem.Contains(componentInChildren2))
		{
			GameEventManager.Instance.allSelectableItem.Add(componentInChildren2);
		}
	}

	public void ChangeSkillData(string skillID)
	{
		if (!(skillByIndexObj == null))
		{
			BattleSkillData battleSkillDataByName = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(skillID);
			Singleton<GDataManager>.Instance.LoadIcon(skillByIndexObj.transform.Find("Icon").gameObject.GetComponent<Image>(), battleSkillDataByName.Icon);
			skillByIndexObj.name = skillID;
		}
	}
}
