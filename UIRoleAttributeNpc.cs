using System.Collections.Generic;
using Gamepad;
using Gamepad.GamepadEventSystem;
using IEvent;
using Manager;
using Rewired;
using Sirenix.Utilities;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIRoleAttributeNpc : ViewMonoBehaviour
{
	public Transform mToggleTrans;

	public List<ViewMonoBehaviour> mMyAllObj;

	[SerializeField]
	[BindField("bgImage/CloseBtn")]
	private Button mCloseBtn;

	[SerializeField]
	[BindField("bgImage/Avatar/avatar/CommonRoleAvatar")]
	private SetRoleAvatar m_setRoleAvatar;

	[SerializeField]
	[BindField("bgImage/Avatar/RoleName")]
	private Text m_name;

	[SerializeField]
	[BindField("bgImage/Avatar/RoleName/nameEditor")]
	private UINpcReNameButton m_reNameBtn;

	[SerializeField]
	[BindField("bgImage/Avatar/love/text")]
	private Text m_loveNum;

	private int _pageIndex;

	private NPCData _mMyNpcData;

	[SerializeField]
	private GamepadUI gamepadUI;

	public override void OnAwake()
	{
		mCloseBtn.onClick.AddListener(OnBtnClose);
		for (int i = 0; i < mMyAllObj.Count; i++)
		{
			mMyAllObj[i].OnAwake();
		}
	}

	public override void OnShow(ViewData data = null)
	{
		if (data != null)
		{
			RoleAttributeViewData roleAttributeViewData = (RoleAttributeViewData)data;
			_mMyNpcData = roleAttributeViewData.NpcData;
			_pageIndex = roleAttributeViewData.PageIndex;
		}
		if (_mMyNpcData != null)
		{
			m_setRoleAvatar.SetData(_mMyNpcData.avatarName, RoleAvatarShowStrle.WholeBody, _mMyNpcData.GetRoleAvatarDieSign());
			m_name.text = _mMyNpcData.name.Replace("\n", string.Empty);
			m_loveNum.text = _mMyNpcData.love.ToString();
			mToggleTrans.GetChild(3).gameObject.SetActive(_mMyNpcData.IsSuiJi() || !_mMyNpcData.lifes.IsNullOrEmpty());
		}
		m_reNameBtn?.SetNpcData(_mMyNpcData);
		mToggleTrans.GetChild(5).gameObject.SetActive(value: false);
		GoPage(_pageIndex);
		ShowPageContent(_pageIndex);
		base.transform.FindChildByName("bgImage/MapBufferWin").gameObject.GetComponent<UIMapBufferWin>().SetUIData(1, _mMyNpcData);
		EventSystem.Fire(EventName.CloseTaskAvatar, arg1: false);
		GameEventManager.Instance.AddButtonDownInputEvent(ChangeToggleLeft, GameEventManager.Instance.UIEvents[7]);
		GameEventManager.Instance.AddButtonDownInputEvent(ChangeToggleRight, GameEventManager.Instance.UIEvents[8]);
		EventSystem.Bind<NPCData>(EventName.OnNpcReName, OnNpcReName);
	}

	public override void OnHide()
	{
		EventSystem.Fire(EventName.CloseTaskAvatar, arg1: true);
		GameEventManager.Instance.RemoveInputEvent(ChangeToggleLeft);
		GameEventManager.Instance.RemoveInputEvent(ChangeToggleRight);
		EventSystem.UnBind<NPCData>(EventName.OnNpcReName, OnNpcReName);
	}

	private void OnNpcReName(NPCData npcData)
	{
		if (npcData == _mMyNpcData)
		{
			m_name.text = npcData.name;
		}
	}

	private int GetPageIndex(int index, bool isLeft = true)
	{
		if (isLeft)
		{
			if (index < 0)
			{
				index = mToggleTrans.childCount - 1;
			}
		}
		else if (index >= mToggleTrans.childCount)
		{
			index = 0;
		}
		if (!mToggleTrans.GetChild(index).gameObject.activeInHierarchy)
		{
			index = GetPageIndex(isLeft ? (index - 1) : (index + 1));
		}
		return index;
	}

	private void ChangeToggleLeft(InputActionEventData eventData)
	{
		int pageIndex = GetPageIndex(_pageIndex - 1);
		ShowPageContent(pageIndex);
		SetGamepadUI(pageIndex);
	}

	private void ChangeToggleRight(InputActionEventData eventData)
	{
		int pageIndex = GetPageIndex(_pageIndex + 1, isLeft: false);
		ShowPageContent(pageIndex);
		SetGamepadUI(pageIndex);
	}

	public void SetGamepadUI(int index)
	{
		switch (index)
		{
		case 0:
		case 3:
			gamepadUI.SetComActive();
			break;
		case 1:
		case 2:
		case 4:
		case 6:
			gamepadUI.SetComTypeActive();
			break;
		}
	}

	public override void HandleEsc()
	{
		OnBtnClose();
	}

	private void OnBtnClose()
	{
		UIManager.Instance.CloseUI<UIRoleAttributeNpc>(destroy: true);
	}

	private void GoPage(int index)
	{
		for (int i = 0; i < mToggleTrans.childCount; i++)
		{
			mToggleTrans.GetChild(i).GetComponent<ToggleItem>().SetTextShow(index == i);
		}
	}

	public void ShowPageContent(int index)
	{
		_pageIndex = index;
		GoPage(index);
		for (int i = 0; i < mMyAllObj.Count; i++)
		{
			ViewMonoBehaviour viewMonoBehaviour = mMyAllObj[i];
			viewMonoBehaviour.SetVisible(visible: false);
			viewMonoBehaviour.OnHide();
		}
		PageContentViewData data = new PageContentViewData
		{
			NpcData = _mMyNpcData
		};
		mMyAllObj[index].SetVisible(visible: true);
		mMyAllObj[index].OnShow(data);
	}
}
