using System.Collections.Generic;
using Gamepad;
using Gamepad.GamepadEventSystem;
using Gamepad.Selectable;
using GProject.Data;
using IEvent;
using Manager;
using UnityEngine;
using UnityEngine.UI;

public class TouchOutPopWin : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("CommonPopWin_1/BgImage/bg/CloseBtn")]
	private Button m_closeBtn;

	[SerializeField]
	[BindField("CommonPopWin_1/BgImage/bg/HorizontalScroll/Viewport/Content")]
	private Transform m_itemTran;

	[SerializeField]
	[BindField("CommonPopWin_1/BgImage/bg/Tip")]
	private GameObject m_tip;

	private TipsShowContect myData;

	private List<TouchData> touchList_temp = new List<TouchData>();

	public override void HandleEsc()
	{
		UIManager.Instance.ClosePopWin("TouchOutPopWin");
	}

	private void OnDestroy()
	{
		GameEventManager.Instance.SetSelectGameObject(null, "Selectable");
		EventSystem.UnBind(EventName.OnUpDataTouch, InItUIData);
	}

	public override void OnShow(ViewData viewData = null)
	{
		base.OnShow(viewData);
		if (viewData != null)
		{
			myData = viewData as TipsShowContect;
		}
		InItUIData();
		if (m_itemTran.childCount > 1)
		{
			GameEventManager.Instance.SetSelectGameObject(m_itemTran.GetChild(1).gameObject);
		}
		EventSystem.Bind(EventName.OnUpDataTouch, InItUIData);
	}

	private void InItUIData()
	{
		if (myData == null)
		{
			return;
		}
		UIMain MainUI = UIManager.Instance.GetUI<UIMain>();
		if (MainUI != null)
		{
			List<TouchData> currShowTouchList = MainUI.GetCurrShowTouchList();
			if (currShowTouchList.Count == touchList_temp.Count)
			{
				bool flag = true;
				for (int i = 0; i < currShowTouchList.Count; i++)
				{
					TouchData touchData = currShowTouchList[i];
					TouchData touchData2 = touchList_temp[i];
					if (touchData != touchData2 && !touchData2.Equals(touchData2))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return;
				}
			}
			touchList_temp.Clear();
			touchList_temp.AddRange(currShowTouchList);
			currShowTouchList.Sort(delegate(TouchData a, TouchData b)
			{
				if (a.touchType == b.touchType)
				{
					return 0;
				}
				return (b.touchType == 1 && a.touchType != 1) ? 1 : (-1);
			});
			int num = 0;
			m_itemTran.DestroyAllChild();
			foreach (TouchData data in currShowTouchList)
			{
				num++;
				if (num != 1)
				{
					GameObject objOnPanel = data.objOnPanel;
					GameObject gameObject = Object.Instantiate(objOnPanel);
					gameObject.name = objOnPanel.name;
					gameObject.transform.SetParent(m_itemTran, worldPositionStays: false);
					gameObject.transform.localScale = Vector3.one;
					gameObject.GetComponent<CanvasGroup>().alpha = 100f;
					gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(120f, 200f);
					if ((bool)gameObject.transform.Find("ImagePre"))
					{
						gameObject.transform.Find("ImagePre").gameObject.SetActive(value: false);
					}
					if ((bool)gameObject.transform.Find("ImagePre2"))
					{
						gameObject.transform.Find("ImagePre2").gameObject.SetActive(value: true);
					}
					if ((bool)gameObject.transform.Find("IconBg"))
					{
						gameObject.transform.Find("IconBg").transform.localPosition = new Vector3(0f, 105f, 0f);
						gameObject.transform.Find("IconBg").transform.localScale = new Vector3(0.95f, 0.95f, 0.95f);
					}
					if ((bool)gameObject.transform.Find("TextName"))
					{
						gameObject.transform.Find("TextName").GetComponent<Text>().color = new Color(0f, 0f, 0f, 1f);
						gameObject.transform.Find("TextName").transform.localPosition = new Vector3(0f, 35f, 0f);
					}
					if ((bool)gameObject.transform.Find("dieTip"))
					{
						gameObject.transform.Find("dieTip").GetComponent<RectTransform>().sizeDelta = new Vector2(100f, 105f);
					}
					SelectableItem componentInChildren = gameObject.GetComponentInChildren<SelectableItem>();
					if (componentInChildren != null)
					{
						componentInChildren.SetSelectableNavigationType(NavigationType.Horizontal);
					}
					SetRoleAvatar componentInChildren2 = gameObject.GetComponentInChildren<SetRoleAvatar>();
					if (componentInChildren2 != null && componentInChildren2.gameObject.active)
					{
						string text = gameObject.transform.Find("avatarTip").GetComponent<Text>().text;
						componentInChildren2.SetData(text, RoleAvatarShowStrle.HeadFrame_2);
						componentInChildren2.transform.localScale = new Vector3(0.95f, 0.95f, 0.95f);
						componentInChildren2.transform.localPosition = new Vector3(0f, 105f, 0f);
					}
					gameObject.GetComponent<Button>().onClick.AddListener(delegate
					{
						UIManager.Instance.ClosePopWin("TouchOutPopWin");
						MainUI.OnCheckMapTouchOrNpc(data);
					});
					gameObject.SetActive(value: true);
				}
			}
			m_tip.SetActive(currShowTouchList.Count <= 1);
		}
		m_closeBtn.onClick.AddListener(delegate
		{
			UIManager.Instance.ClosePopWin("TouchOutPopWin");
		});
	}
}
