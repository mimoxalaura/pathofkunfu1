using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UGUIBattleIdOptionDropDown : MonoBehaviour
{
	private bool inited;

	public UnityEvent<int> onValueChanged;

	private Dropdown dropDown;

	private static int defaultValue;

	private static List<int> optionValues;

	private static List<string> optionNames;

	public void Init()
	{
		if (!inited)
		{
			inited = true;
			if (optionValues == null)
			{
				optionValues = new List<int> { 0, 1001, 1002 };
			}
			if (optionNames == null)
			{
				optionNames = new List<string> { "无", "一群土匪", "几个女贼" };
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
		int arg = Option2Value(index);
		onValueChanged?.Invoke(arg);
	}

	public void SetOption(int value)
	{
		Init();
		dropDown.value = Value2Option(value);
	}

	private int Option2Value(int index)
	{
		if (index > optionValues.Count)
		{
			return defaultValue;
		}
		return optionValues[index];
	}

	private int Value2Option(int value)
	{
		return optionValues.IndexOf(value);
	}

	private void initOptions()
	{
		dropDown.ClearOptions();
		dropDown.AddOptions(optionNames);
	}
}
