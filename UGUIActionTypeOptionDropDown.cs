using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UGUIActionTypeOptionDropDown : MonoBehaviour
{
	private bool inited;

	public UnityEvent<MTaskActionType> onValueChanged;

	private Dropdown dropDown;

	private static MTaskActionType defaultValue = MTaskActionType.Dialog;

	private static List<MTaskActionType> optionValues;

	private static List<string> optionNames;

	public void Init()
	{
		if (!inited)
		{
			inited = true;
			if (optionValues == null)
			{
				optionValues = new List<MTaskActionType>
				{
					MTaskActionType.Dialog,
					MTaskActionType.Partner,
					MTaskActionType.NpcLove,
					MTaskActionType.JiaoQing,
					MTaskActionType.ShowTip,
					MTaskActionType.NpcMotion,
					MTaskActionType.NpcDeath
				};
			}
			if (optionNames == null)
			{
				optionNames = new List<string> { "对白", "同伴关系", "好感度", "交情关系", "浮窗提示", "人物行动", "人物死亡" };
			}
			dropDown = GetComponent<Dropdown>();
			dropDown.onValueChanged.AddListener(OnChangeDropdown);
			initOptions();
		}
	}

	private void Awake()
	{
		Init();
	}

	private void OnChangeDropdown(int index)
	{
		MTaskActionType arg = Option2Value(index);
		onValueChanged?.Invoke(arg);
	}

	public void SetInteractable(bool state)
	{
		Init();
		dropDown.interactable = state;
	}

	public void SetOption(MTaskActionType value)
	{
		Init();
		dropDown.value = Value2Option(value);
	}

	private MTaskActionType Option2Value(int index)
	{
		if (index > optionValues.Count)
		{
			return defaultValue;
		}
		return optionValues[index];
	}

	private int Value2Option(MTaskActionType value)
	{
		return optionValues.IndexOf(value);
	}

	private void initOptions()
	{
		dropDown.ClearOptions();
		dropDown.AddOptions(optionNames);
	}
}
