using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_TaskUnitItem : MonoBehaviour
{
	[SerializeField]
	[BindField("name")]
	public InputField input_name;

	[SerializeField]
	[BindField("state")]
	public Text txt_state;

	[SerializeField]
	[BindField("enable")]
	public Toggle toggle_active;

	[SerializeField]
	[BindField("btn_del")]
	public Button btn_del;

	[SerializeField]
	[BindField("select")]
	public GameObject go_select;

	private int index;

	private Mod_Task modInfo;

	private ModTaskUnitInfo taskUnitInfo;

	private bool onSelectState;

	public UIModEditor_TaskUnitItem SetInfo(Mod_Task _modInfo, ModTaskUnitInfo _taskUnitInfo, int index)
	{
		modInfo = _modInfo;
		taskUnitInfo = _taskUnitInfo;
		this.index = index;
		UpdateShow();
		return this;
	}

	private void UpdateShow()
	{
		input_name.text = taskUnitInfo.name;
		toggle_active.isOn = taskUnitInfo.isActive;
		txt_state.text = (taskUnitInfo.isActive ? "启用" : "禁用");
		txt_state.color = (taskUnitInfo.isActive ? new Color(0f, 0.5f, 0f, 1f) : new Color(0.3f, 0.3f, 0.3f, 1f));
	}

	private void Start()
	{
		btn_del.gameObject.SetActive(value: false);
		btn_del.onClick.AddListener(OnClickBtnDel);
		input_name.onEndEdit.AddListener(OnReName);
		toggle_active.onValueChanged.AddListener(SetActiveState);
		ButtonExtension.Get(base.transform).AddClick(OnClick);
		ButtonExtension.Get(base.transform).AddEnter(OnEnter);
		ButtonExtension.Get(base.transform).AddExit(OnExit);
	}

	private void OnEnable()
	{
		EventSystem.Bind<ModTaskUnitInfo>(EventName.ModEditor_ChangeTaskUnitSelect, OnChangeSelect);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<ModTaskUnitInfo>(EventName.ModEditor_ChangeTaskUnitSelect, OnChangeSelect);
	}

	private void SetActiveState(bool state)
	{
		taskUnitInfo.isActive = state;
		txt_state.text = (state ? "启用" : "禁用");
		txt_state.color = (state ? new Color(0f, 0.5f, 0f, 1f) : new Color(0.3f, 0.3f, 0.3f, 1f));
	}

	private void OnReName(string value)
	{
		taskUnitInfo.name = value;
	}

	private void OnEnter()
	{
		btn_del.gameObject.SetActive(value: true);
	}

	private void OnExit()
	{
		btn_del.gameObject.SetActive(value: false);
	}

	private void OnClick()
	{
		if (!onSelectState)
		{
			EventSystem.Fire(EventName.ModEditor_ChangeTaskUnitSelect, taskUnitInfo);
		}
	}

	private void OnClickBtnDel()
	{
		UIManager.Instance.ShowUI<UITip>().ShowTip("删除确认", "一旦删除将无法恢复，是否删除该任务?", delegate
		{
			modInfo.DelTaskUnitInfo(taskUnitInfo);
			UIModEditor_Task.Instance.OnDelTaskUnit(taskUnitInfo);
		}, null);
	}

	public void OnChangeSelect(ModTaskUnitInfo info)
	{
		SetSelectState(info == taskUnitInfo);
	}

	public void SetSelectState(bool state)
	{
		onSelectState = state;
		go_select.SetActive(state);
	}
}
