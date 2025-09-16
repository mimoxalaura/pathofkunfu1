using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UGUIConditionTypeOptionDropDown : MonoBehaviour
{
	public bool isLipsCondition;

	private bool inited;

	public UnityEvent<MTaskConditionType> onValueChanged;

	private Dropdown dropDown;

	private static MTaskConditionType defaultValue = MTaskConditionType.RoleSex;

	private static List<MTaskConditionType> optionValues;

	private static List<string> optionNames;

	public void Init()
	{
		if (inited)
		{
			return;
		}
		inited = true;
		if (optionValues == null)
		{
			optionValues = new List<MTaskConditionType>
			{
				MTaskConditionType.RoleSex,
				MTaskConditionType.NpcLove,
				MTaskConditionType.JiaoQing,
				MTaskConditionType.StartNodeState
			};
		}
		if (optionNames == null)
		{
			if (isLipsCondition)
			{
				optionNames = new List<string> { "性别", "NPC好感度", "交情关系", "触发器状态" };
			}
			else
			{
				optionNames = new List<string> { "主角性别", "NPC好感度", "交情关系", "触发器状态" };
			}
		}
		dropDown = GetComponent<Dropdown>();
		dropDown.onValueChanged.AddListener(OnChangeDropdown);
		initOptions();
	}

	private void Awake()
	{
		Init();
	}

	private void OnChangeDropdown(int index)
	{
		MTaskConditionType arg = Option2Value(index);
		onValueChanged?.Invoke(arg);
	}

	public void SetInteractable(bool state)
	{
		Init();
		dropDown.interactable = state;
	}

	public void SetOption(MTaskConditionType value)
	{
		Init();
		dropDown.value = Value2Option(value);
	}

	private MTaskConditionType Option2Value(int index)
	{
		if (index > optionValues.Count)
		{
			return defaultValue;
		}
		return optionValues[index];
	}

	private int Value2Option(MTaskConditionType value)
	{
		return optionValues.IndexOf(value);
	}

	private void initOptions()
	{
		dropDown.ClearOptions();
		dropDown.AddOptions(optionNames);
	}
}
