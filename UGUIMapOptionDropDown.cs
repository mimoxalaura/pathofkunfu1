using System.Collections.Generic;
using System.Linq;
using GProject.Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UGUIMapOptionDropDown : MonoBehaviour
{
	private bool inited;

	public UnityEvent<int> onValueChanged;

	private Dropdown dropDown;

	private static int defaultValue = 12000;

	private static List<int> optionValues;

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
			optionValues = new List<int> { 0 };
			optionValues.AddRange(Singleton<GDataManager>.Instance.dicMapConfig.Values.Select((MapConfig d) => d.地图ID).ToList());
		}
		if (optionNames == null)
		{
			optionNames = new List<string> { "当前地图" };
			optionNames.AddRange(Singleton<GDataManager>.Instance.dicMapConfig.Values.Select((MapConfig d) => d.地图名称).ToList());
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
		int arg = Option2Value(index);
		onValueChanged?.Invoke(arg);
	}

	public void SetInteractable(bool state)
	{
		Init();
		dropDown.interactable = state;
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
