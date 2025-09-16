using System.Collections.Generic;
using DG.Tweening;
using GProject;
using GProject.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIBox : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	[HideInInspector]
	public Transform _transform;

	private GameObject _gameObject;

	private List<(ItemUseType, int, int)> awards;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
	}

	private void OnDestroy()
	{
		_transform = null;
		_gameObject = null;
		awards = null;
	}

	public void OnClose()
	{
		awards = null;
		_gameObject.SetActive(value: false);
	}

	public void OpenBox(BoxData boxData, TouchData searchTouchData)
	{
		texts[0].text = searchTouchData.name;
		awards = Singleton<GDataManager>.Instance.playerData.GetBoxAwardsById(searchTouchData.id);
		if (awards == null)
		{
			awards = boxData.GetAwards();
			Singleton<GDataManager>.Instance.playerData.GetDicBoxAwards()[searchTouchData.id] = awards;
		}
		GItemData itemData = null;
		GEquipData equipData = null;
		transforms[0].SimplePool(awards.Count, delegate(Transform trans, int index)
		{
			(ItemUseType, int, int) award = awards[index];
			int num = award.Item2;
			string imgName = null;
			string text = "未知";
			if (award.Item1 == ItemUseType.item)
			{
				num = award.Item3;
				equipData = Singleton<GDataManager>.Instance.GetGEquipData(award.Item2);
				if (equipData != null)
				{
					imgName = equipData.icon;
					text = equipData.道具名;
				}
				else
				{
					itemData = Singleton<GDataManager>.Instance.GetGItemDataById(award.Item2);
					if (itemData != null)
					{
						imgName = itemData.icon;
						text = itemData.道具名;
					}
				}
			}
			else if (award.Item1 == ItemUseType.silver)
			{
				imgName = "item/silver";
				text = "银子";
			}
			else if (award.Item1 == ItemUseType.Sectcoin)
			{
				imgName = "item/silver";
				text = "门派贡献";
			}
			Transform transform = trans.Find("Button");
			Image component = trans.Find("ImageIcon").GetComponent<Image>();
			trans.gameObject.SetActive(value: false);
			CanvasGroup canvasGroup = trans.GetComponent<CanvasGroup>();
			canvasGroup.alpha = 1f;
			Singleton<GDataManager>.Instance.LoadIcon(component, imgName, delegate
			{
				trans.gameObject.SetActive(value: true);
			});
			Toggle toggle = trans.Find("Toggle").GetComponent<Toggle>();
			toggle.isOn = false;
			Button button = transform.GetComponent<Button>();
			button.enabled = true;
			Button.ButtonClickedEvent onClick = button.onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				button.enabled = false;
				toggle.isOn = true;
				awards.Remove(award);
				Singleton<GDataManager>.Instance.ShowGetAward(award);
				DOTween.To(() => canvasGroup.alpha, delegate(float value)
				{
					canvasGroup.alpha = value;
				}, 0f, 0.5f).OnComplete(delegate
				{
					trans.gameObject.SetActive(value: false);
				});
			});
			Transform transform2 = trans.Find("TextNum");
			transform2.gameObject.SetActive(num > 1);
			if (num > 1)
			{
				transform2.GetComponent<Text>().text = num.ToString();
			}
			trans.Find("TextTitle").GetComponent<Text>().text = text;
		});
	}

	public Button GetButtonItemActive()
	{
		Button result = null;
		int childCount = transforms[0].childCount;
		Transform transform = null;
		for (int i = 0; i < childCount; i++)
		{
			transform = transforms[0].GetChild(i);
			if (transform.gameObject.activeSelf)
			{
				result = transform.Find("Button").GetComponent<Button>();
			}
		}
		return result;
	}

	public bool IsBoxEmpty()
	{
		if (awards != null && awards.Count > 0)
		{
			return false;
		}
		return true;
	}
}
