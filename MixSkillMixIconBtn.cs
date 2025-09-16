using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MixSkillMixIconBtn : MonoBehaviour
{
	public GameObject ShowIcon;

	public GameObject HideIcon;

	public GameObject tipobj;

	public GameObject tipobj2;

	public void Update()
	{
		ShowIcon.SetActive(CheckKeyID());
		HideIcon.SetActive(!CheckKeyID());
	}

	public bool CheckKeyID()
	{
		if (Singleton<GDataManager>.Instance.playerData.m_myWxSkillList.FirstOrDefault().Key == 999999)
		{
			tipobj2.GetComponent<CommonTips>().enabled = false;
			tipobj.GetComponent<CommonTips>().enabled = false;
			if ((bool)tipobj2.GetComponent<ButtonExtension>())
			{
				tipobj2.GetComponent<ButtonExtension>().enabled = false;
			}
			return true;
		}
		tipobj.GetComponent<CommonTips>().enabled = true;
		tipobj2.GetComponent<CommonTips>().enabled = true;
		if ((bool)tipobj2.GetComponent<ButtonExtension>())
		{
			tipobj2.GetComponent<ButtonExtension>().enabled = true;
		}
		return false;
	}

	public bool CheckFirstSkillPrefix()
	{
		if (Singleton<GDataManager>.Instance.playerData.m_myWxSkillList == null || Singleton<GDataManager>.Instance.playerData.m_myWxSkillList.Count == 0)
		{
			return false;
		}
		KeyValuePair<int, Dictionary<int, string>> keyValuePair = Singleton<GDataManager>.Instance.playerData.m_myWxSkillList.FirstOrDefault();
		if (keyValuePair.Value == null || keyValuePair.Value.Count == 0)
		{
			return false;
		}
		Dictionary<int, string>.ValueCollection values = keyValuePair.Value.Values;
		if (values.Distinct().Count() != values.Count())
		{
			return true;
		}
		string prefix = GetPrefix(keyValuePair.Value.First().Value);
		foreach (KeyValuePair<int, string> item in keyValuePair.Value)
		{
			if (GetPrefix(item.Value) != prefix)
			{
				return true;
			}
		}
		return false;
	}

	private string GetPrefix(string str)
	{
		if (str.Length >= 7)
		{
			return str.Substring(0, 7);
		}
		return str;
	}
}
