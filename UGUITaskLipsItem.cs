using UnityEngine;
using UnityEngine.UI;
using XNode;

public class UGUITaskLipsItem : MonoBehaviour
{
	public static UGUITaskLipsItem currSelectItem;

	public string nodeGuid;

	public string portGuid;

	public MTaskLipsInfo mTaskLipsInfo;

	[HideInInspector]
	public UGUITaskBranchNode uGUITaskBranchNode;

	public GameObject g_select;

	public UGUIPort uPort;

	public InputField inputLipsName;

	public Toggle toggle_unfold;

	public GameObject toggle_fold_on;

	public GameObject toggle_fold_off;

	public void Start()
	{
		ButtonExtension.Get(base.transform).AddClick(OnClick);
		ButtonExtension.Get(toggle_unfold).AddClick(OnClickUnfoldToggle);
		inputLipsName.text = mTaskLipsInfo.name;
		inputLipsName.onValueChanged.AddListener(OnChangeLipsName);
	}

	private void OnEnable()
	{
	}

	private void OnChangeLipsName(string value)
	{
		mTaskLipsInfo.name = value;
	}

	private void OnClickUnfoldToggle()
	{
		bool isOn = toggle_unfold.isOn;
		SetUnfoldState(isOn);
		if (isOn)
		{
			uGUITaskBranchNode.UnfoldLipsConditions(this);
		}
		else
		{
			uGUITaskBranchNode.FoldLipsConditions();
		}
	}

	public void SetUnfoldState(bool unfold)
	{
		toggle_unfold.SetIsOnWithoutNotify(unfold);
		toggle_fold_on.SetActive(unfold);
		toggle_fold_off.SetActive(!unfold);
	}

	private void OnClick()
	{
		if ((bool)currSelectItem)
		{
			currSelectItem.SetSelectState(state: false);
			if (currSelectItem == this)
			{
				currSelectItem = null;
				return;
			}
		}
		SetSelectState(state: true);
		currSelectItem = this;
	}

	public void SetSelectState(bool state)
	{
		g_select.SetActive(state);
		if (uGUITaskBranchNode.currUnfoldLipsItem == this)
		{
			uGUITaskBranchNode.uGUITaskLipsConditionsItem.SetSelectState(state);
		}
		else if (state && (bool)uGUITaskBranchNode.currUnfoldLipsItem)
		{
			uGUITaskBranchNode.uGUITaskLipsConditionsItem.SetSelectState(state: false);
		}
	}

	public void SetPort(Node node, string name)
	{
		uPort.node = node;
		uPort.name = name;
		uPort.fieldName = name;
	}
}
