using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIQualitySelect : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Btn_Bg2")]
	private Button Btn_Bg2;

	[SerializeField]
	[BindField("Trans_Content")]
	private Transform trans_Content;

	[SerializeField]
	private List<Sprite> qualityTextImgList;

	[SerializeField]
	private List<Sprite> qualityBgImgList;

	private HashSet<int> qualitySet;

	private Action onClose;

	private void Start()
	{
		Btn_Bg2.onClick.AddListener(delegate
		{
			base.gameObject.SetActive(value: false);
			onClose?.Invoke();
		});
	}

	public void RefreshView(HashSet<int> qualitySet, Action onClose)
	{
		this.qualitySet = qualitySet;
		this.onClose = onClose;
		RefreshQualityItem();
	}

	private void RefreshQualityItem()
	{
		trans_Content.SimplePool(qualityTextImgList.Count, delegate(Transform transItem, int index)
		{
			Sprite sprite = qualityBgImgList[index];
			transItem.Find("Img_QualityBg").GetComponent<Image>().sprite = sprite;
			sprite = qualityTextImgList[index];
			transItem.Find("Img_Quality").GetComponent<Image>().sprite = sprite;
			Toggle component = transItem.GetComponent<Toggle>();
			int quality = index + 1;
			component.isOn = qualitySet.Contains(quality);
			transItem.GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					qualitySet.Add(quality);
				}
				else
				{
					qualitySet.Remove(quality);
				}
			});
		});
	}
}
