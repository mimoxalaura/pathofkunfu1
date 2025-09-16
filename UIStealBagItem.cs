using DG.Tweening;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIStealBagItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("default")]
	public Button btn_bg;

	[SerializeField]
	[BindField("selected")]
	public GameObject obj_selected;

	[SerializeField]
	[BindField("lock")]
	public GameObject obj_lock;

	[SerializeField]
	[BindField("result")]
	public GameObject obj_result;

	[SerializeField]
	[BindField("opening")]
	public Image image_opening;

	[SerializeField]
	[BindField("result/warning")]
	public GameObject obj_alert;

	[SerializeField]
	[BindField("result/empty")]
	public GameObject obj_empty;

	[SerializeField]
	[BindField("result/good")]
	public GameObject obj_good;

	[SerializeField]
	[BindField("result/good/UIXingliangItem")]
	public UIXingLiangItem uIXingLiangItem;

	public StealBagItemInfo stealBagItemInfo;

	private void Awake()
	{
		btn_bg.onClick.AddListener(OnClickBg);
	}

	public void InitState(StealBagItemInfo info)
	{
		stealBagItemInfo = info;
		image_opening.gameObject.SetActive(value: false);
		UpdateState();
	}

	public bool UpdateSelectedState()
	{
		bool flag = UIStealCtrler.currStealInfo.currSelectedItem == this;
		obj_selected.SetActive(flag);
		return flag;
	}

	public void OnClickBg()
	{
		if (UIStealCtrler.currStealInfo.timePast / UIStealCtrler.currStealInfo.timeLimit >= 1f || stealBagItemInfo.state != StealBagItemState.Unknow)
		{
			return;
		}
		if (UIStealCtrler.currStealInfo.currSelectedItem == this)
		{
			if (!UIStealCtrler.currStealInfo.isOnOpening)
			{
				OpenBagItem();
			}
		}
		else
		{
			OnSelected();
		}
	}

	public void OnSelected()
	{
		UIStealBagItem currSelectedItem = UIStealCtrler.currStealInfo.currSelectedItem;
		UIStealCtrler.currStealInfo.currSelectedItem = this;
		currSelectedItem?.UpdateSelectedState();
		UpdateSelectedState();
	}

	public void OpenBagItem()
	{
		UIStealCtrler.currStealInfo.currSelectedItem = null;
		stealBagItemInfo.state = StealBagItemState.Open;
		UpdateState();
		StartOpening();
		EventSystem.Fire(EventName.UISteal_OnOpenBagItem, stealBagItemInfo);
	}

	private void StartOpening()
	{
		UIStealCtrler.currStealInfo.isOnOpening = true;
		image_opening.gameObject.SetActive(value: true);
		image_opening.DOFillAmount(0f, UIStealCtrler.conf_OpenTime).OnKill(delegate
		{
			UIStealCtrler.currStealInfo.isOnOpening = false;
			image_opening.gameObject.SetActive(value: false);
		});
	}

	public void UpdateState()
	{
		UpdateSelectedState();
		bool active = stealBagItemInfo.state == StealBagItemState.Lock;
		obj_lock.SetActive(active);
		bool flag = stealBagItemInfo.state == StealBagItemState.Open;
		obj_result.SetActive(flag);
		if (flag)
		{
			obj_alert.SetActive(stealBagItemInfo.result == StealBagItemResult.Alert);
			obj_empty.SetActive(stealBagItemInfo.result == StealBagItemResult.Empty);
			obj_good.SetActive(stealBagItemInfo.result == StealBagItemResult.Item);
			if (stealBagItemInfo.stealble != null)
			{
				uIXingLiangItem.SetUiData(stealBagItemInfo.stealble, (int)stealBagItemInfo.stealble.GetConfType());
			}
		}
	}
}
