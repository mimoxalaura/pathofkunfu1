using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UINpcFind : MonoBehaviour
{
	public InputField input;

	public int sliver;

	private Action<string> cb;

	public void OnInit(Action<string> cb)
	{
		base.gameObject.SetActive(value: true);
		input.text = string.Empty;
		this.cb = cb;
	}

	public void OnFind()
	{
		string text = input.text;
		Dictionary<int, NPCData> nPCDataDic = Singleton<GDataManager>.Instance.playerData.m_nPCDataDic;
		Dictionary<string, ExplainData> explainDataDic = Singleton<GDataManager>.Instance.m_explainDataDic;
		foreach (KeyValuePair<int, NPCData> item in nPCDataDic)
		{
			if (item.Value.name.Equals(text))
			{
				if (Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, sliver))
				{
					string obj = string.Format(explainDataDic["findSucc"].txt, "", item.Value.age, Singleton<GDataManager>.Instance.m_cityDataDic[item.Value.birthplace].name);
					GetComponent<Animator>().Play("disappear");
					cb(obj);
				}
				return;
			}
		}
		GetComponent<Animator>().Play("disappear");
		cb(explainDataDic["findFail"].txt);
	}
}
