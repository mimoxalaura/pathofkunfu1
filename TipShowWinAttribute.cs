using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TipShowWinAttribute : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("BgContent")]
	private Transform bgContent;

	[SerializeField]
	[BindField("BgContent/txtTitle")]
	private Text txtTitle;

	[SerializeField]
	[BindField("BgContent/Content")]
	private RectTransform contentTrans;

	private Vector3 m_mouseWorldPos_1;

	private Vector3 m_mouseWorldPos_2;

	private float moveX;

	private float cacheX;

	private float cacheY;

	private List<string> txtContentList;

	public void ShowTipData(TipsShowContect content, NPCData npcData = null)
	{
		if (txtContentList == null)
		{
			txtContentList = new List<string>();
		}
		txtContentList.Clear();
		txtContentList = content.tipsType switch
		{
			2 => GetAttributeNameList(), 
			3 => Singleton<GDataManager>.Instance.m_fameDataDic.Values.Select((FameData data) => data.name).ToList(), 
			_ => new List<string>(), 
		};
		txtTitle.text = content.m_title;
		string txtCondition = content.m_content;
		contentTrans.SimplePool(txtContentList.Count, delegate(Transform item, int index)
		{
			ToggleItem component = item.GetComponent<ToggleItem>();
			string text = (Singleton<LanguageManager>.Instance.GetTextByKey("PrestigeTipTxtContent").Contains(txtContentList[index]) ? Singleton<LanguageManager>.Instance.GetTextByKey("PrestigeTipTxtDes") : txtContentList[index]);
			component.SetText(text);
			bool flag = content.tipsType switch
			{
				2 => int.Parse(txtCondition) == index + 1, 
				3 => text.Contains(txtCondition), 
				_ => false, 
			};
			component.SetTextShow(flag);
			item.Find("imgSelect").gameObject.SetActive(flag);
		});
		float num = (float)(Screen.width / 2) - Input.mousePosition.x + 150f;
		Vector3 localPosition = base.transform.localPosition;
		base.transform.localPosition = new Vector3(localPosition.x + num, localPosition.y, localPosition.z);
		LayoutRebuilder.ForceRebuildLayoutImmediate(bgContent.GetComponent<RectTransform>());
	}

	private List<string> GetAttributeNameList()
	{
		List<string> list = Singleton<GDataManager>.Instance.m_attributeDataDic.Values.Select((AttributeData data) => (WordManager.Singleton == null || !WordManager.Singleton.Open) ? data.name : data.name2).ToList();
		string txt = Singleton<LanguageManager>.Instance.GetTextByKey("AttributeTipTxtContent");
		int num = list.FindIndex((string value) => txt.Contains(value));
		if (num != -1)
		{
			list.RemoveAt(num);
		}
		return list;
	}
}
