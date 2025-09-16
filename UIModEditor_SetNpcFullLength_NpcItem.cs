using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_SetNpcFullLength_NpcItem : MonoBehaviour
{
	private static UIModEditor_SetNpcFullLength_NpcItem currSelectItem;

	public Text txt_name;

	public GameObject g_select;

	public int touchId;

	private void Awake()
	{
		ButtonExtension.Get(base.transform).RemoveAllClick();
		ButtonExtension.Get(base.transform).AddClick(OnClick);
	}

	public UIModEditor_SetNpcFullLength_NpcItem SetInfo(int touchId, string name)
	{
		this.touchId = touchId;
		txt_name.text = name;
		ShowSelectState(state: false);
		return this;
	}

	private void OnClick()
	{
		if (touchId != 0)
		{
			SetSelect();
		}
	}

	public void SetSelect()
	{
		if (!(currSelectItem == this))
		{
			if (currSelectItem != null)
			{
				currSelectItem.ShowSelectState(state: false);
			}
			ShowSelectState(state: true);
			currSelectItem = this;
			EventSystem.Fire(EventName.ModEditor_OnClickSetNpcFullLengthItem, touchId);
		}
	}

	public void ShowSelectState(bool state)
	{
		g_select.SetActive(state);
	}
}
