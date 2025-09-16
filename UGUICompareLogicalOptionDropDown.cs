using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UGUICompareLogicalOptionDropDown : MonoBehaviour
{
	private bool inited;

	public bool keepCustomOptionName;

	public UnityEvent<MCompareLogical> onValueChanged;

	private Dropdown dropDown;

	private static MCompareLogical defaultValue;

	private List<MCompareLogical> optionValues = new List<MCompareLogical>();

	private List<string> optionNames = new List<string>();

	public void Init()
	{
		if (!inited)
		{
			inited = true;
			dropDown = GetComponent<Dropdown>();
			dropDown.onValueChanged.AddListener(OnChangeDropdown);
		}
	}

	private void Awake()
	{
		Init();
	}

	private void OnChangeDropdown(int index)
	{
		MCompareLogical arg = Option2Value(index);
		onValueChanged?.Invoke(arg);
	}

	public void SetOptionList(List<MCompareLogical> allowList)
	{
		optionValues = allowList;
		if (!keepCustomOptionName)
		{
			optionNames = optionValues.Select((MCompareLogical e) => MTaskConditionInfo.GetLogicSign(e)).ToList();
			initOptions();
		}
	}

	public void SetInteractable(bool state)
	{
		Init();
		dropDown.interactable = state;
	}

	public void SetOption(MCompareLogical value)
	{
		Init();
		dropDown.value = Value2Option(value);
	}

	private MCompareLogical Option2Value(int index)
	{
		if (index > optionValues.Count)
		{
			return defaultValue;
		}
		return optionValues[index];
	}

	private int Value2Option(MCompareLogical value)
	{
		return optionValues.IndexOf(value);
	}

	private void initOptions()
	{
		Init();
		dropDown.ClearOptions();
		dropDown.AddOptions(optionNames);
	}
}
