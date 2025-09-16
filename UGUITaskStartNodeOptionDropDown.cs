using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UGUITaskStartNodeOptionDropDown : MonoBehaviour
{
	private bool inited;

	public UnityEvent<int> onValueChanged;

	[HideInInspector]
	public Dropdown dropDown;

	private static int defaultValue = -1;

	public void Init()
	{
		if (!inited)
		{
			inited = true;
			dropDown = GetComponent<Dropdown>();
			dropDown.onValueChanged.AddListener(OnChangeDropdown);
			ButtonExtension.Get(dropDown).AddClick(RefreshOptionsOnShow);
			UpdateOptions();
		}
	}

	private void Awake()
	{
		Init();
	}

	private void RefreshOptionsOnShow()
	{
		this.DelayDoSomething(0f, UpdateOptions);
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
		List<TaskStartNode> currTaskStartNodes = UIModEditor_Task.GetCurrTaskStartNodes();
		if (index <= 0 || index > currTaskStartNodes.Count)
		{
			return defaultValue;
		}
		return currTaskStartNodes[index - 1].indexOnGraph;
	}

	private int Value2Option(int value)
	{
		List<TaskStartNode> currTaskStartNodes = UIModEditor_Task.GetCurrTaskStartNodes();
		for (int i = 0; i < currTaskStartNodes.Count; i++)
		{
			if (currTaskStartNodes[i].indexOnGraph == value)
			{
				return i + 1;
			}
		}
		return 0;
	}

	private void UpdateOptions()
	{
		int value = dropDown.value;
		List<TaskStartNode> currTaskStartNodes = UIModEditor_Task.GetCurrTaskStartNodes();
		List<string> list = new List<string> { "无" };
		foreach (TaskStartNode item in currTaskStartNodes)
		{
			list.Add($"{item.indexOnGraph}.{item.title}");
		}
		dropDown.ClearOptions();
		dropDown.AddOptions(list);
		dropDown.value = ((value < list.Count) ? value : 0);
	}
}
