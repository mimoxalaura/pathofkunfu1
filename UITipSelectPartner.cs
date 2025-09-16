using System;
using System.Collections.Generic;
using GProject.Data;
using UnityEngine;
using UnityEngine.UI;

public class UITipSelectPartner : MonoBehaviour
{
	public enum ShowTypeSelectPartner
	{
		武学,
		经验,
		气血,
		内力,
		疲劳
	}

	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	private Transform _transform;

	private GameObject _gameObject;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
	}

	private void OnDestroy()
	{
		_transform = null;
		_gameObject = null;
	}

	public void Show(List<PartnerData> partnerDatas, ShowTypeSelectPartner showTypeSelectPartner, Action<PartnerData> selectCallback)
	{
		transforms[0].localPosition = Vector3.zero;
		transforms[0].SimplePool(partnerDatas.Count, delegate(Transform trans, int index)
		{
			PartnerData partnerData = partnerDatas[index];
			trans.Find("WuXue").gameObject.SetActive(showTypeSelectPartner == ShowTypeSelectPartner.武学);
			trans.Find("Level").gameObject.SetActive(showTypeSelectPartner == ShowTypeSelectPartner.经验);
			trans.Find("Item3").gameObject.SetActive(showTypeSelectPartner == ShowTypeSelectPartner.内力);
			Image component = trans.Find("ItemRole/Image").GetComponent<Image>();
			string imageName = partnerData.imageName;
			if (!string.IsNullOrEmpty(imageName))
			{
				imageName = $"talkHeader/{imageName}";
				Singleton<GDataManager>.Instance.LoadHeader(component, imageName);
			}
			Button.ButtonClickedEvent onClick = trans.Find("ButtonOK").GetComponent<Button>().onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				selectCallback?.Invoke(partnerData);
				_gameObject.SetActive(value: false);
			});
		});
	}

	public void Show(List<MonsterData> partners, ShowTypeSelectPartner showTypeSelectPartner, Action<MonsterData> selectCallback)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		transforms[0].localPosition = Vector3.zero;
		transforms[0].SimplePool(partners.Count, delegate(Transform trans, int index)
		{
			MonsterData partner = partners[index];
			PartnerAttribute partnerAttribute = playerData.GetPartnerAttribute(partner.id);
			trans.Find("WuXue").gameObject.SetActive(showTypeSelectPartner == ShowTypeSelectPartner.武学);
			switch (showTypeSelectPartner)
			{
			case ShowTypeSelectPartner.武学:
			{
				List<int> list = partnerAttribute.GetListZaoYi();
				trans.Find("WuXue").SimplePool(list.Count, delegate(Transform transform, int num)
				{
					transform.GetComponent<Text>().text = $"{((WuxueZaoYiType)(num + 1)/*cast due to .constrained prefix*/).ToString()}:";
					transform.Find("TextValue").GetComponent<Text>().text = list[num].ToString();
				});
				break;
			}
			}
			PartnerDataNew partnerDataNewById = Singleton<GDataManager>.Instance.GetPartnerDataNewById(partner.id);
			if (partnerDataNewById != null)
			{
				Image component = trans.Find("ItemRole/Image").GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadHeader(component, partnerDataNewById.icon);
			}
			trans.Find("ItemRole/TextName").GetComponent<Text>().text = partner.name;
			Button.ButtonClickedEvent onClick = trans.Find("ButtonOK").GetComponent<Button>().onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				selectCallback?.Invoke(partner);
				_gameObject.SetActive(value: false);
			});
		});
	}

	public Button GetFirstItemButton()
	{
		int childCount = transforms[0].childCount;
		Transform transform = null;
		for (int i = 0; i < childCount; i++)
		{
			transform = transforms[0].GetChild(i);
			if (transform.gameObject.activeSelf)
			{
				return transform.Find("ButtonOK").GetComponent<Button>();
			}
		}
		return null;
	}

	public void OnClose()
	{
		_gameObject.SetActive(value: false);
	}
}
