using UnityEngine;
using UnityEngine.UI;

public class UGUITaskStartNode : UGUIBaseUnitNode
{
	public InputField inputTitle;

	public InputField inputDesc;

	public GameObject g_portOpen;

	public GameObject g_portClose;

	public Toggle toggle_active;

	public Toggle toggle_showTriggerTip;

	public Dropdown dropDown_triggerMode;

	public GameObject g_triggerOption;

	public GameObject g_triggerContent;

	public GameObject g_trigger_position;

	public GameObject g_trigger_npcTouch;

	public UGUIMapOptionDropDown dropDownhandle_map;

	public InputField input_posX;

	public InputField input_posY;

	public UGUITaskNpcOptionDropDown dropDownHandle_Npc;

	private TaskStartNode taskStartNode;

	private bool isFirstStartNode;

	public override void Start()
	{
		base.Start();
		taskStartNode = node as TaskStartNode;
		taskStartNode.triggerInfo = taskStartNode.triggerInfo ?? new MTaskTriggerInfo();
		isFirstStartNode = taskStartNode.indexOnGraph == 0;
		inputTitle.text = taskStartNode.title;
		inputDesc.text = taskStartNode.desc;
		g_portOpen.SetActive(!isFirstStartNode);
		g_portClose.SetActive(!isFirstStartNode);
		toggle_active.isOn = taskStartNode.isActive;
		toggle_active.onValueChanged.AddListener(OnToggleActive);
		toggle_showTriggerTip.isOn = taskStartNode.showTriggerTip;
		toggle_showTriggerTip.onValueChanged.AddListener(OnToggleShowTriggerTip);
		dropDown_triggerMode.value = (int)taskStartNode.triggerInfo.triggerMode;
		SetTriggerContent();
		inputTitle.onValueChanged.AddListener(OnChangeTitle);
		inputDesc.onValueChanged.AddListener(OnChangeDesc);
		dropDown_triggerMode.onValueChanged.AddListener(OnChangeDropdownTriggerMode);
		dropDownhandle_map.onValueChanged.AddListener(OnChangeDropdownMap);
		input_posX.onValueChanged.AddListener(OnChangePosX);
		input_posY.onValueChanged.AddListener(OnChangePosY);
		dropDownHandle_Npc.onValueChanged.AddListener(OnChangeDropdownNpc);
		SetTriggerModeRoot();
		UpdateGUI();
	}

	public override void UpdateGUI()
	{
		node.GetInputPort("condition");
	}

	private void OnToggleActive(bool state)
	{
		taskStartNode.isActive = state;
	}

	private void OnToggleShowTriggerTip(bool state)
	{
		taskStartNode.showTriggerTip = state;
	}

	private void UpdateActiveShow()
	{
		bool isActive = taskStartNode.isActive;
		g_triggerContent.SetActive(isActive);
		g_triggerOption.SetActive(isActive);
	}

	private void OnChangeTitle(string value)
	{
		taskStartNode.title = value;
	}

	private void OnChangeDesc(string value)
	{
		taskStartNode.desc = value;
	}

	private void OnChangeDropdownTriggerMode(int val)
	{
		taskStartNode.triggerInfo.triggerMode = (MTaskTriggerMode)val;
		SetTriggerContent();
		SetTriggerModeRoot();
	}

	private void SetTriggerContent()
	{
		if (taskStartNode.triggerInfo.triggerMode == MTaskTriggerMode.Position)
		{
			dropDownhandle_map.SetOption(taskStartNode.triggerInfo.map);
			input_posX.text = taskStartNode.triggerInfo.position.x.ToString();
			input_posY.text = taskStartNode.triggerInfo.position.y.ToString();
		}
		if (taskStartNode.triggerInfo.triggerMode == MTaskTriggerMode.Touch)
		{
			dropDownHandle_Npc.SetOption(taskStartNode.triggerInfo.npcIndex);
		}
	}

	private void OnChangeDropdownMap(int val)
	{
		if (val == 0)
		{
			dropDownhandle_map.SetOption(taskStartNode.triggerInfo.map);
		}
		else
		{
			taskStartNode.triggerInfo.map = val;
		}
	}

	private void OnChangePosX(string value)
	{
		taskStartNode.triggerInfo.position = new SIntVector2(value.ToInt(), input_posY.text.ToInt());
	}

	private void OnChangePosY(string value)
	{
		taskStartNode.triggerInfo.position = new SIntVector2(input_posX.text.ToInt(), value.ToInt());
	}

	private void OnChangeDropdownNpc(int val)
	{
		taskStartNode.triggerInfo.npcIndex = val;
	}

	private void SetTriggerModeRoot()
	{
		MTaskTriggerMode triggerMode = taskStartNode.triggerInfo.triggerMode;
		g_trigger_position.SetActive(triggerMode == MTaskTriggerMode.Position);
		g_trigger_npcTouch.SetActive(triggerMode == MTaskTriggerMode.Touch);
	}
}
