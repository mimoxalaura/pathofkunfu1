using System.Collections.Generic;
using IEvent;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UGUITaskNpcOptionDropDown : MonoBehaviour
{
	private bool inited;

	public UnityEvent<int> onValueChanged;

	[HideInInspector]
	public Dropdown dropDown;

	private bool incluedPlayer;

	private static int defaultValue;

	public void Init()
	{
		if (!inited)
		{
			inited = true;
			dropDown = GetComponent<Dropdown>();
			dropDown.onValueChanged.AddListener(OnChangeDropdown);
			UpdateOptions();
		}
	}

	private void Awake()
	{
		Init();
	}

	private void OnEnable()
	{
		EventSystem.Bind<NPCData>(EventName.ModEditor_OnCreateNpc, OnCreateNpc);
		EventSystem.Bind<NPCData>(EventName.ModEditor_OnDelNpc, OnDelNpc);
		EventSystem.Bind<NPCData>(EventName.ModEditor_OnEditorNpcBase, OnEditorNpcBase);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<NPCData>(EventName.ModEditor_OnCreateNpc, OnCreateNpc);
		EventSystem.UnBind<NPCData>(EventName.ModEditor_OnDelNpc, OnDelNpc);
		EventSystem.UnBind<NPCData>(EventName.ModEditor_OnEditorNpcBase, OnEditorNpcBase);
	}

	private void OnChangeDropdown(int index)
	{
		int arg = Option2Value(index);
		onValueChanged?.Invoke(arg);
	}

	public void SetOption(int value, bool _incluedPlayer = false)
	{
		incluedPlayer = _incluedPlayer;
		Init();
		dropDown.value = Value2Option(value);
	}

	private int Option2Value(int index)
	{
		List<string> currNpcNames = UIModEditor_Task.GetCurrNpcNames(incluedPlayer);
		if (index > currNpcNames.Count)
		{
			return defaultValue;
		}
		return index;
	}

	private int Value2Option(int value)
	{
		List<string> currNpcNames = UIModEditor_Task.GetCurrNpcNames(incluedPlayer);
		if (value + 1 > currNpcNames.Count)
		{
			return defaultValue;
		}
		return value;
	}

	private void OnCreateNpc(NPCData npcData)
	{
		dropDown.options.Add(new Dropdown.OptionData(npcData.GetOriginName()));
		dropDown.RefreshShownValue();
	}

	private void OnDelNpc(NPCData npcData)
	{
		UpdateOptions();
	}

	private void OnEditorNpcBase(NPCData npcData)
	{
		UpdateOptions();
	}

	private void UpdateOptions()
	{
		int value = dropDown.value;
		List<string> currNpcNames = UIModEditor_Task.GetCurrNpcNames(incluedPlayer);
		dropDown.ClearOptions();
		dropDown.AddOptions(currNpcNames);
		dropDown.value = ((value < currNpcNames.Count) ? value : 0);
	}
}
