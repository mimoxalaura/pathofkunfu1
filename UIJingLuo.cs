using System.Collections.Generic;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIJingLuo : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Main/BtnList/1")]
	private Toggle m_seToggle;

	[SerializeField]
	[BindField("Main/BtnList/2")]
	private Toggle m_baToggle;

	[SerializeField]
	[BindField("Main/List1")]
	private Transform m_list;

	[SerializeField]
	[BindField("Main/List1/Item")]
	private GameObject m_listItem;

	[SerializeField]
	[BindField("Main/List2")]
	private Transform m_list_other;

	[SerializeField]
	[BindField("Main/List2/Item")]
	private GameObject m_list_otherItem;

	[SerializeField]
	[BindField("Main/JyBtnList")]
	private Transform m_list_xw;

	[SerializeField]
	[BindField("Main/JyBtnList/item")]
	private GameObject m_list_xwItem;

	[SerializeField]
	[BindField("Main/nowNum")]
	private Text m_text;

	[SerializeField]
	[BindField("GuanTongBtn_H")]
	private GameObject m_guanTongBtn_H;

	[SerializeField]
	[BindField("GuanTongBtn")]
	private GameObject m_guanTongBt;

	[SerializeField]
	[BindField("Main/style_1")]
	private GameObject m_guanTongStyleObj1;

	[SerializeField]
	[BindField("Main/style_2")]
	private GameObject m_guanTongStyleObj2;

	[SerializeField]
	[BindField("Main/BtnList_1")]
	private GameObject m_btnList_1;

	[SerializeField]
	[BindField("Main/BtnList_2")]
	private GameObject m_btnList_2;

	private List<GameObject> m_allSeObjList = new List<GameObject>();

	private List<GameObject> m_allBaObjList = new List<GameObject>();

	private List<GameObject> m_allXwObjList = new List<GameObject>();

	public GameObject m_minGameWin;

	public GameObject m_minGameWinClose;

	private int m_seNum;

	private int m_baNum;

	private int m_btnStyle;

	private int m_guantongStyle = 1;

	private int m_id;

	private string[] m_myTips = new string[1] { "我的修为:" };

	private Vector3[] m_myPos1 = new Vector3[3]
	{
		new Vector3(-286f, 200f, 0f),
		new Vector3(0f, 0f, 0f),
		new Vector3(286f, 0f, 0f)
	};

	private Vector3[] m_myPos2 = new Vector3[6]
	{
		new Vector3(-286f, 150f, 0f),
		new Vector3(0f, 215f, 0f),
		new Vector3(286f, 100f, 0f),
		new Vector3(0f, 0f, 0f),
		new Vector3(-176f, -241f, 0f),
		new Vector3(139f, -241f, 0f)
	};

	private void Awake()
	{
		EventSystem.Bind(EventName.OnCxSuccess, BackSuccess);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind(EventName.OnCxSuccess, BackSuccess);
	}

	private void OnEnable()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_text.text = playerData.xiuWei.ToString();
		if (m_seNum != 0)
		{
			SetCollateralsData(m_seNum);
		}
	}

	private void Start()
	{
		m_seToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnToggleClick(m_seToggle, isOn, 0);
		});
		m_baToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnToggleClick(m_baToggle, isOn, 1);
		});
		SetUIData();
		m_guanTongBt.GetComponent<Button>().onClick.AddListener(delegate
		{
			for (int i = 0; i < m_allXwObjList.Count; i++)
			{
				if (i == 0)
				{
					UIManager.Instance.ShowGetItemAddToList(null, "经脉贯通成功", 0L);
					EventSystem.Fire(EventName.PlaySound, "12021");
					Dictionary<int, CollateralsData> collateralsDataDic = Singleton<GDataManager>.Instance.m_collateralsDataDic;
					if (collateralsDataDic.ContainsKey(m_id))
					{
						TipsShowContect uiData = new TipsShowContect
						{
							m_title = collateralsDataDic[m_id].name,
							m_content = collateralsDataDic[m_id].tip
						};
						m_guanTongBtn_H.GetComponent<CommonTips>().SetUiData(uiData);
					}
					m_guanTongBtn_H.SetActive(value: true);
					m_guanTongBt.SetActive(value: false);
					PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
					if (playerData.acupointJlDataList == null)
					{
						playerData.acupointJlDataList = new List<int>();
					}
					playerData.acupointJlDataList.Add(m_id);
					if (m_guantongStyle <= 1)
					{
						m_guanTongStyleObj1.SetActive(m_guantongStyle != -1);
						m_guanTongStyleObj2.SetActive(value: false);
						GameObject gameObject = m_guanTongStyleObj1.transform.Find("style_1").gameObject;
						if ((bool)gameObject)
						{
							gameObject.SetActive(m_guantongStyle == 1);
						}
					}
					else
					{
						m_guanTongStyleObj1.SetActive(value: false);
						m_guanTongStyleObj2.SetActive(value: true);
					}
					break;
				}
			}
		});
	}

	private void BackSuccess()
	{
		if (m_btnStyle == 0)
		{
			SetCollateralsData(m_seNum);
		}
		else
		{
			SetCollateralsData(m_baNum);
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_text.text = playerData.xiuWei.ToString();
	}

	private void SetUIData()
	{
		Dictionary<int, CollateralsData> collateralsDataDic = Singleton<GDataManager>.Instance.m_collateralsDataDic;
		_ = Singleton<GDataManager>.Instance.m_acupointDataDic;
		_ = Singleton<GDataManager>.Instance.m_auxiliaryDataDic;
		foreach (int key in collateralsDataDic.Keys)
		{
			if (collateralsDataDic[key].type == 1)
			{
				GameObject obj = Object.Instantiate(m_listItem);
				obj.transform.SetParent(m_list, worldPositionStays: false);
				obj.name = key.ToString();
				obj.SetActive(value: true);
				obj.GetComponent<Button>().onClick.RemoveAllListeners();
				obj.GetComponent<Button>().onClick.AddListener(delegate
				{
					GoSeBtnClick(obj, key);
					SetCollateralsData(key, isShowSx: true);
					m_seNum = key;
				});
				obj.GetComponent<ToggleItem>().SetText(collateralsDataDic[key].name);
				m_allSeObjList.Add(obj);
			}
			else
			{
				GameObject obj2 = Object.Instantiate(m_list_otherItem);
				obj2.transform.SetParent(m_list_other, worldPositionStays: false);
				obj2.name = key.ToString();
				obj2.SetActive(value: true);
				obj2.GetComponent<Button>().onClick.RemoveAllListeners();
				obj2.GetComponent<Button>().onClick.AddListener(delegate
				{
					GoBaBtnClick(obj2, key);
					SetCollateralsData(key, isShowSx: true);
					m_baNum = key;
				});
				obj2.GetComponent<ToggleItem>().SetText(collateralsDataDic[key].name);
				m_allBaObjList.Add(obj2);
			}
		}
		for (int num = 0; num < m_allBaObjList.Count; num++)
		{
			if (num == 0)
			{
				int num2 = int.Parse(m_allBaObjList[num].name);
				GoBaBtnClick(m_allBaObjList[num], num2);
				SetCollateralsData(num2, isShowSx: true);
				m_baNum = num2;
				break;
			}
		}
		for (int num3 = 0; num3 < m_allSeObjList.Count; num3++)
		{
			if (num3 == 0)
			{
				int num4 = int.Parse(m_allSeObjList[num3].name);
				GoSeBtnClick(m_allSeObjList[num3], num4);
				SetCollateralsData(num4, isShowSx: true);
				m_seNum = num4;
				break;
			}
		}
	}

	private void GoSeBtnClick(GameObject obj, int id)
	{
		for (int i = 0; i < m_allSeObjList.Count; i++)
		{
			m_allSeObjList[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
			m_allSeObjList[i].transform.Find("Select").gameObject.SetActive(value: false);
			if (m_allSeObjList[i].name == id.ToString())
			{
				m_allSeObjList[i].GetComponent<ToggleItem>().SetTextShow(isShow: true);
				m_allSeObjList[i].transform.Find("Select").gameObject.SetActive(value: true);
			}
		}
	}

	private void GoBaBtnClick(GameObject obj, int id)
	{
		for (int i = 0; i < m_allBaObjList.Count; i++)
		{
			m_allBaObjList[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
			m_allBaObjList[i].transform.Find("Select").gameObject.SetActive(value: false);
			if (m_allBaObjList[i].name == id.ToString())
			{
				m_allBaObjList[i].GetComponent<ToggleItem>().SetTextShow(isShow: true);
				m_allBaObjList[i].transform.Find("Select").gameObject.SetActive(value: true);
			}
		}
	}

	private void SetCollateralsData(int id, bool isShowSx = false)
	{
		Dictionary<int, CollateralsData> collateralsData = Singleton<GDataManager>.Instance.m_collateralsDataDic;
		Dictionary<int, AcupointData> acupointData = Singleton<GDataManager>.Instance.m_acupointDataDic;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_allXwObjList.ClearObjList();
		int num = 0;
		foreach (int key in collateralsData.Keys)
		{
			if (key != id)
			{
				continue;
			}
			string[] array = collateralsData[key].acupointId.Split(";");
			for (int i = 0; i < array.Length; i++)
			{
				int nowId = 0;
				int.TryParse(array[i], out nowId);
				if (!acupointData.ContainsKey(nowId))
				{
					continue;
				}
				GameObject gameObject = Object.Instantiate(m_list_xwItem);
				gameObject.transform.SetParent(m_list_xw, worldPositionStays: false);
				if (array.Length <= 3)
				{
					gameObject.transform.localPosition = m_myPos1[i];
					m_guantongStyle = array.Length - 2;
				}
				else
				{
					gameObject.transform.localPosition = m_myPos2[i];
					m_guantongStyle = 2;
				}
				gameObject.name = nowId.ToString();
				gameObject.SetActive(value: true);
				if (Singleton<UIRoleAttributeDataManager>.Instance.GetAcupointData(nowId))
				{
					gameObject.GetComponent<UIAcupointItem>().SetUiData(3, acupointData[nowId], i);
					gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
					gameObject.GetComponent<Button>().onClick.AddListener(delegate
					{
						if (playerData.attribute < collateralsData[key].open)
						{
							UIManager.Instance.ShowGetItemAddToList(null, "该穴道已冲穴", 0L);
						}
					});
					num++;
				}
				else if (playerData.attribute < collateralsData[key].open)
				{
					int index = collateralsData[key].open;
					gameObject.GetComponent<UIAcupointItem>().SetUiData(1, acupointData[nowId], i);
					gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
					gameObject.GetComponent<Button>().onClick.AddListener(delegate
					{
						GoCheckItem(index);
					});
				}
				else if (num == i)
				{
					gameObject.GetComponent<UIAcupointItem>().SetUiData(2, acupointData[nowId], i);
					gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
					gameObject.GetComponent<Button>().onClick.AddListener(delegate
					{
						UITip uITip = UIManager.Instance.ShowUI<UITip>();
						if (uITip != null)
						{
							uITip.ShowTip("提示", $"是否进入{acupointData[nowId].name}穴道进行冲穴?", delegate
							{
								m_minGameWin.GetComponent<UIJingLuoMinGame>().SetUIData(acupointData[nowId]);
								m_minGameWin.SetActive(value: true);
								m_minGameWinClose.SetActive(value: true);
							}, null);
						}
					});
				}
				else
				{
					gameObject.GetComponent<UIAcupointItem>().SetUiData(1, acupointData[nowId], i);
				}
				m_allXwObjList.Add(gameObject);
			}
			break;
		}
		m_id = id;
		if (num == m_allXwObjList.Count)
		{
			if (playerData.acupointJlDataList == null)
			{
				playerData.acupointJlDataList = new List<int>();
			}
			if (playerData.acupointJlDataList.Contains(id))
			{
				if (m_guantongStyle <= 1)
				{
					m_guanTongStyleObj1.SetActive(m_guantongStyle != -1);
					m_guanTongStyleObj2.SetActive(value: false);
					GameObject gameObject2 = m_guanTongStyleObj1.transform.Find("style_1").gameObject;
					if ((bool)gameObject2)
					{
						gameObject2.SetActive(m_guantongStyle == 1);
					}
				}
				else
				{
					m_guanTongStyleObj1.SetActive(value: false);
					m_guanTongStyleObj2.SetActive(value: true);
				}
				if (collateralsData.ContainsKey(id) && isShowSx)
				{
					TipsShowContect tipsShowContect = new TipsShowContect();
					tipsShowContect.m_title = collateralsData[id].name;
					tipsShowContect.m_content = collateralsData[id].tip;
					m_guanTongBtn_H.GetComponent<CommonTips>().SetUiData(tipsShowContect);
				}
			}
			else
			{
				m_guanTongBtn_H.SetActive(value: false);
				m_guanTongBt.SetActive(value: true);
				m_guanTongStyleObj1.SetActive(value: false);
				m_guanTongStyleObj2.SetActive(value: false);
			}
		}
		else
		{
			if (collateralsData.ContainsKey(id) && isShowSx)
			{
				TipsShowContect tipsShowContect2 = new TipsShowContect();
				tipsShowContect2.m_title = collateralsData[id].name;
				tipsShowContect2.m_content = collateralsData[id].tip;
				m_guanTongBtn_H.GetComponent<CommonTips>().SetUiData(tipsShowContect2);
			}
			m_guanTongBtn_H.SetActive(value: true);
			m_guanTongBt.SetActive(value: false);
			m_guanTongStyleObj1.SetActive(value: false);
			m_guanTongStyleObj2.SetActive(value: false);
		}
	}

	private void GoCheckItem(int index)
	{
		string arg = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(index).name;
		UIManager.Instance.ShowGetItemAddToList(null, $"该穴道需{arg}境界开启", 0L);
	}

	private void OnToggleClick(Toggle toggle, bool isOn, int index)
	{
		if (isOn)
		{
			if (index == 0)
			{
				m_btnStyle = 0;
				m_list.gameObject.SetActive(value: true);
				m_list_other.gameObject.SetActive(value: false);
				m_seToggle.GetComponent<ToggleItem>().SetTextShow(isShow: true);
				m_baToggle.GetComponent<ToggleItem>().SetTextShow(isShow: false);
				SetCollateralsData(m_seNum, isShowSx: true);
				m_btnList_1.SetActive(value: true);
				m_btnList_2.SetActive(value: false);
			}
			else
			{
				m_btnStyle = 1;
				m_list.gameObject.SetActive(value: false);
				m_list_other.gameObject.SetActive(value: true);
				m_seToggle.GetComponent<ToggleItem>().SetTextShow(isShow: false);
				m_baToggle.GetComponent<ToggleItem>().SetTextShow(isShow: true);
				SetCollateralsData(m_baNum, isShowSx: true);
				m_btnList_1.SetActive(value: false);
				m_btnList_2.SetActive(value: true);
			}
		}
	}
}
