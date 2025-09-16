using System.Collections.Generic;
using Gamepad.GamepadEventSystem;
using IEvent;
using UI.Shop.BatchSell;
using UnityEngine;
using UnityEngine.UI;

public class UIDepotMain : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("bgImage/CloseBtn")]
	private Button m_closeBtn;

	[SerializeField]
	private UIDepotXingLiang uIDepotXingLiang;

	[SerializeField]
	private UIDepot uIDepot;

	[SerializeField]
	private Button btnAttributeSelect;

	[SerializeField]
	private UIAttributeItem _uiAttributeItem;

	private HashSet<int> attributeSet;

	private int pageIndex;

	public GameObject selectableItem;

	private void Start()
	{
		m_closeBtn.onClick.AddListener(OnBtnClose);
		attributeSet = new HashSet<int>();
		uIDepotXingLiang.parent = this;
		uIDepot.parent = this;
		btnAttributeSelect.onClick.RemoveAllListeners();
		btnAttributeSelect.onClick.AddListener(delegate
		{
			GameEventManager.Instance.CopySelectToTempList();
			_uiAttributeItem.gameObject.SetActive(value: true);
			_uiAttributeItem.RefreshUI(attributeSet, delegate
			{
				if (pageIndex == 1)
				{
					GameEventManager.Instance.CopySelectToList();
					GameEventManager.Instance.SetSelectGameObject(selectableItem);
					uIDepotXingLiang.UpdateAttributeEquipItemData(attributeSet);
				}
			});
		});
	}

	private void OnEnable()
	{
		EventSystem.Bind<bool>(EventName.OnRefreshDepotItemTypeData, OnRefreshDepotItemTypeData);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<bool>(EventName.OnRefreshDepotItemTypeData, OnRefreshDepotItemTypeData);
	}

	private void OnRefreshDepotItemTypeData(bool isUpdate)
	{
		if (isUpdate)
		{
			uIDepot.OnRefreshDepotView();
		}
		else
		{
			uIDepotXingLiang.OnRefreshDepotView();
		}
		GameEventManager.Instance.SetSelectGameObject(selectableItem);
	}

	private void OnBtnClose()
	{
		UIManager.Instance.CloseUI("UIDepotMain");
	}

	public void GoPage(int index, bool isDepotXingLiang)
	{
		if (isDepotXingLiang)
		{
			uIDepotXingLiang.GoPage(index);
		}
		else
		{
			uIDepot.GoPage(index);
		}
		pageIndex = index;
		btnAttributeSelect.gameObject.SetActive(index == 1);
	}
}
