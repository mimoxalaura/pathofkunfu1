using System.Collections.Generic;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIQiZiItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("hui")]
	private GameObject m_hui;

	[SerializeField]
	[BindField("bai/sart")]
	private GameObject m_sart;

	[SerializeField]
	[BindField("bai/end")]
	private GameObject m_end;

	[SerializeField]
	[BindField("fu")]
	private GameObject m_fu;

	[SerializeField]
	[BindField("bai")]
	private GameObject m_bai;

	[SerializeField]
	[BindField("bai/select")]
	private GameObject m_select;

	[SerializeField]
	[BindField("ze")]
	private GameObject m_ze;

	[SerializeField]
	[BindField("fu/tip")]
	private Text m_fuTip;

	public List<GameObject> m_baiAllObjLIst = new List<GameObject>();

	private int nowEnurlNum;

	private float nowEnurlEulerAngles;

	private int m_baiNum;

	private int m_style;

	private string m_name = "";

	private string m_tip = "";

	private GameObject myObj;

	public void CheckXwYm()
	{
		OnCheckBtn();
	}

	public void CheckXwHx()
	{
	}

	public void SetZe(bool isZe)
	{
		m_ze.SetActive(isZe);
		if (myObj != null)
		{
			if (m_ze.activeSelf)
			{
				myObj.SetActive(value: false);
			}
			else
			{
				myObj.SetActive(value: true);
			}
		}
	}

	public bool GetZe()
	{
		return m_ze.activeSelf;
	}

	public void SetSelectIsShow(bool isShow)
	{
		m_select.SetActive(isShow);
	}

	public void SetUiData(int style, int baiNum = 0, string name = "", string tip = "")
	{
		m_style = style;
		switch (style)
		{
		case 1:
			m_hui.SetActive(value: true);
			break;
		case 2:
		{
			m_sart.SetActive(value: true);
			m_bai.SetActive(value: true);
			for (int k = 0; k < m_baiAllObjLIst.Count; k++)
			{
				m_baiAllObjLIst[k].GetComponent<Image>().enabled = false;
			}
			nowEnurlNum = 0;
			nowEnurlEulerAngles = 0f;
			int index = (m_baiNum = Random.Range(0, 12));
			m_baiAllObjLIst[index].transform.localEulerAngles = Vector3.zero;
			m_baiAllObjLIst[index].SetActive(value: true);
			myObj = m_baiAllObjLIst[index];
			int num2 = Random.Range(1, 6);
			for (int l = 0; l < num2; l++)
			{
				OnCheckBtn(noSendEvent: false);
			}
			m_ze.SetActive(value: false);
			if (myObj != null)
			{
				if (m_ze.activeSelf)
				{
					myObj.SetActive(value: false);
				}
				else
				{
					myObj.SetActive(value: true);
				}
			}
			break;
		}
		case 3:
		{
			m_end.SetActive(value: true);
			m_bai.SetActive(value: true);
			for (int m = 0; m < m_baiAllObjLIst.Count; m++)
			{
				m_baiAllObjLIst[m].GetComponent<Image>().enabled = false;
			}
			nowEnurlNum = 0;
			nowEnurlEulerAngles = 0f;
			int index2 = (m_baiNum = Random.Range(0, 12));
			m_baiAllObjLIst[index2].transform.localEulerAngles = Vector3.zero;
			m_baiAllObjLIst[index2].SetActive(value: true);
			myObj = m_baiAllObjLIst[index2];
			int num3 = Random.Range(1, 6);
			for (int n = 0; n < num3; n++)
			{
				OnCheckBtn(noSendEvent: false);
			}
			m_ze.SetActive(value: false);
			if (myObj != null)
			{
				if (m_ze.activeSelf)
				{
					myObj.SetActive(value: false);
				}
				else
				{
					myObj.SetActive(value: true);
				}
			}
			break;
		}
		case 4:
			m_fu.SetActive(value: true);
			m_bai.GetComponent<Image>().enabled = false;
			m_bai.GetComponent<Toggle>().enabled = false;
			m_fuTip.text = name;
			m_fu.GetComponent<ButtonExtension>().AddEnter(PointerEnter);
			m_fu.GetComponent<ButtonExtension>().AddExit(PointerExit);
			m_name = name;
			m_tip = tip;
			m_ze.SetActive(value: false);
			if (myObj != null)
			{
				myObj.SetActive(value: true);
			}
			break;
		case 5:
		{
			for (int i = 0; i < m_baiAllObjLIst.Count; i++)
			{
				m_baiAllObjLIst[i].SetActive(value: false);
			}
			m_bai.SetActive(value: true);
			nowEnurlNum = 0;
			nowEnurlEulerAngles = 0f;
			m_baiNum = baiNum;
			m_baiAllObjLIst[baiNum].transform.localEulerAngles = Vector3.zero;
			m_baiAllObjLIst[baiNum].SetActive(value: true);
			myObj = m_baiAllObjLIst[baiNum];
			int num = Random.Range(1, 6);
			for (int j = 0; j < num; j++)
			{
				OnCheckBtn(noSendEvent: false);
			}
			if (myObj != null)
			{
				if (m_ze.activeSelf)
				{
					myObj.SetActive(value: false);
				}
				else
				{
					myObj.SetActive(value: true);
				}
			}
			break;
		}
		}
	}

	private void OnCheckBtn(bool noSendEvent = true)
	{
		nowEnurlNum++;
		nowEnurlEulerAngles += 60f;
		nowEnurlNum = ((nowEnurlNum < 6) ? nowEnurlNum : 0);
		nowEnurlEulerAngles = ((nowEnurlEulerAngles >= 360f) ? 0f : nowEnurlEulerAngles);
		m_baiAllObjLIst[m_baiNum].transform.localEulerAngles = new Vector3(0f, 0f, nowEnurlEulerAngles);
		if (noSendEvent)
		{
			EventSystem.Fire(EventName.OnCheckLianTong, base.gameObject);
		}
	}

	private void PointerEnter()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isShow = true;
		tipsShowContect.m_title = m_name;
		tipsShowContect.m_content = m_tip;
		tipsShowContect.m_triger = base.transform;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}

	private void PointerExit()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isShow = false;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}

	public int GetBaiNum()
	{
		return m_baiNum;
	}

	public int GetEnurlNum()
	{
		return nowEnurlNum;
	}

	public List<int> GetLianTongNum()
	{
		if (m_style == 2 || m_style == 3 || m_style == 5)
		{
			List<int> list = new List<int>();
			float z = m_baiAllObjLIst[m_baiNum].transform.localEulerAngles.z;
			switch (m_baiNum)
			{
			case 0:
			{
				int[] styNum12 = new int[2] { 1, 4 };
				SetList(list, styNum12, z);
				break;
			}
			case 1:
			{
				int[] styNum11 = new int[2] { 1, 2 };
				SetList(list, styNum11, z);
				break;
			}
			case 2:
			{
				int[] styNum10 = new int[2] { 1, 3 };
				SetList(list, styNum10, z);
				break;
			}
			case 3:
			{
				int[] styNum9 = new int[3] { 1, 3, 5 };
				SetList(list, styNum9, z);
				break;
			}
			case 4:
			{
				int[] styNum8 = new int[3] { 1, 2, 6 };
				SetList(list, styNum8, z);
				break;
			}
			case 5:
			{
				int[] styNum7 = new int[3] { 1, 4, 6 };
				SetList(list, styNum7, z);
				break;
			}
			case 6:
			{
				int[] styNum6 = new int[3] { 1, 4, 5 };
				SetList(list, styNum6, z);
				break;
			}
			case 7:
			{
				int[] styNum5 = new int[4] { 1, 3, 4, 5 };
				SetList(list, styNum5, z);
				break;
			}
			case 8:
			{
				int[] styNum4 = new int[4] { 1, 2, 3, 4 };
				SetList(list, styNum4, z);
				break;
			}
			case 9:
			{
				int[] styNum3 = new int[4] { 1, 2, 4, 5 };
				SetList(list, styNum3, z);
				break;
			}
			case 10:
			{
				int[] styNum2 = new int[5] { 1, 2, 3, 4, 6 };
				SetList(list, styNum2, z);
				break;
			}
			case 11:
			{
				int[] styNum = new int[6] { 1, 2, 3, 4, 5, 6 };
				SetList(list, styNum, z);
				break;
			}
			}
			return list;
		}
		if (m_style == 1 || m_style == 4)
		{
			return new List<int> { 1, 2, 3, 4, 5, 6 };
		}
		return null;
	}

	private void SetList(List<int> numList, int[] styNum, float zEuler)
	{
		for (int i = 0; i < 6; i++)
		{
			float num = 5 + i * 60;
			num = ((num >= 360f) ? 360f : num);
			if (!(zEuler >= (float)(-5 + i * 60)) || !(zEuler <= num))
			{
				continue;
			}
			for (int j = 0; j < styNum.Length; j++)
			{
				styNum[j] -= i;
				if (styNum[j] < 1)
				{
					styNum[j] += 6;
				}
				numList.Add(styNum[j]);
			}
		}
	}
}
