using UnityEngine;
using UnityEngine.EventSystems;

public class UI_DudouBuffCard : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	public bool Selelct = true;

	public int index;

	private UI_DuDou UI;

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			Selelct.IfFalse(delegate
			{
				UI.SelectImage(index);
			}, delegate
			{
				UI.CancleSelectImage(index);
			});
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		UI.BuffTipsObj.SetActive(value: true);
		UI.BuffTipsObj.transform.position = base.gameObject.transform.position;
		UI.BuffTipsText.text = "第" + index + "号Buff的描述：";
		int num = 0;
		switch (index)
		{
		case 0:
			num = Data_DuDou.Singleton.GetBuff0_Price(1);
			break;
		case 1:
			num = Data_DuDou.Singleton.GetBuff1_Price(1);
			break;
		case 2:
			num = Data_DuDou.Singleton.GetBuff2_Price(1);
			break;
		case 3:
			num = Data_DuDou.Singleton.GetBuff3_Price(1);
			break;
		case 4:
			num = Data_DuDou.Singleton.GetBuff4_Price(1);
			break;
		}
		UI.BuyTipsText.text = "第" + index + "号Buff的价格：" + num;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		UI.BuffTipsObj.SetActive(value: false);
	}

	public void Start()
	{
		UI = Object.FindObjectOfType<UI_DuDou>();
	}
}
