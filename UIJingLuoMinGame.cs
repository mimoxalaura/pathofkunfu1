using System.Collections.Generic;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIJingLuoMinGame : ViewMonoBehaviour
{
	public Button m_closeBtn;

	private AcupointData m_acupointData;

	private string[] posName = new string[29]
	{
		"A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
		"K", "L", "M", "N", "O", "P", "Q", "R", "T", "U",
		"V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD"
	};

	private int[] posIndex_x = new int[29];

	private int[] posIndex_y = new int[29];

	private float minDis = 25f;

	[SerializeField]
	[BindField("AllBtnList")]
	private Transform m_list;

	[SerializeField]
	[BindField("AllBtnList/item")]
	private GameObject m_list_Item;

	[SerializeField]
	[BindField("Yjhx/YjhxNum")]
	private Text m_yjhxNum;

	[SerializeField]
	[BindField("Tgym/TgymNum")]
	private Text m_tgymNum;

	[SerializeField]
	[BindField("Lock/LockNum")]
	private Text m_lockNum;

	[SerializeField]
	[BindField("MyXiuWeiNum")]
	private Text m_myXiuwei;

	[SerializeField]
	[BindField("Tip0")]
	private Text m_tip0;

	[SerializeField]
	[BindField("Tip1")]
	private Text m_tip1;

	[SerializeField]
	[BindField("Tip2")]
	private Text m_tip2;

	[SerializeField]
	[BindField("Tip3")]
	private Text m_tip3;

	[SerializeField]
	[BindField("Tip4")]
	private Text m_tip4;

	[SerializeField]
	[BindField("Tip5")]
	private Text m_tip5;

	[SerializeField]
	[BindField("Tip6")]
	private Text m_tip6;

	[SerializeField]
	[BindField("Yjhx/YjhxBtn")]
	private Button m_yjhxBtn;

	[SerializeField]
	[BindField("Tgym/TgymBtn")]
	private Button m_tgymBtn;

	[SerializeField]
	[BindField("Lock/LockBtn")]
	private Button m_lockBtn;

	[SerializeField]
	[BindField("Yjhx")]
	private GameObject m_yjhx;

	[SerializeField]
	[BindField("Tgym")]
	private GameObject m_tgym;

	[SerializeField]
	[BindField("Lock")]
	private GameObject m_lock;

	private List<GameObject> m_allObjList = new List<GameObject>();

	private float m_startPosX = -951f;

	private float m_startPosY = 486.5f;

	private GameObject startObj;

	private GameObject endObj;

	private List<GameObject> fuXueObj = new List<GameObject>();

	private List<GameObject> baiseObjList = new List<GameObject>();

	private int m_yjhxNums;

	private int m_tgymNums;

	private int m_jsNums;

	private long m_myNums;

	private bool m_firstLianTong;

	private bool m_firstGoGame = true;

	private bool m_canCheckBtn = true;

	private UIQiZiItem m_qiZiItem;

	private string[] m_myTips = new string[1] { "我的修为:" };

	private void Awake()
	{
		EventSystem.Bind<GameObject>(EventName.OnCheckLianTong, CheckLianTong);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<GameObject>(EventName.OnCheckLianTong, CheckLianTong);
	}

	private void OnDisable()
	{
		m_closeBtn.transform.parent.gameObject.SetActive(value: false);
	}

	private void Start()
	{
		m_closeBtn.onClick.AddListener(delegate
		{
			UITip uITip = UIManager.Instance.ShowUI<UITip>();
			if (uITip != null)
			{
				uITip.ShowTip("提示", "如果放弃冲穴，这个穴道的脉路会被重置。之前消耗的修为会进行返还。是否放弃冲穴退回上一级？", delegate
				{
					base.gameObject.SetActive(value: false);
					m_closeBtn.transform.parent.gameObject.SetActive(value: false);
				}, null);
			}
		});
		m_yjhxBtn.onClick.AddListener(delegate
		{
			if (m_canCheckBtn)
			{
				if (m_myNums >= m_yjhxNums)
				{
					m_myNums -= m_yjhxNums;
					ChangeMyXiuWei();
					int num = Random.Range(1, 100);
					int num2 = 0;
					if (num <= 1)
					{
						num2 = 11;
					}
					else if (num <= 3)
					{
						num2 = 10;
					}
					else if (num <= 7)
					{
						num2 = 9;
					}
					else if (num <= 11)
					{
						num2 = 8;
					}
					else if (num <= 15)
					{
						num2 = 7;
					}
					else if (num <= 25)
					{
						num2 = 6;
					}
					else if (num <= 35)
					{
						num2 = 5;
					}
					else if (num <= 45)
					{
						num2 = 4;
					}
					else if (num <= 55)
					{
						num2 = 3;
					}
					else if (num <= 70)
					{
						num2 = 2;
					}
					else if (num <= 85)
					{
						num2 = 1;
					}
					else if (num <= 100)
					{
						num2 = 0;
					}
					if (m_qiZiItem.GetBaiNum() == num2)
					{
						num2++;
						if (num2 > 11)
						{
							num2 = 0;
						}
					}
					m_qiZiItem.SetUiData(5, num2);
					CheckLianTong(m_qiZiItem.gameObject);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, "修为不够", 0L);
					EventSystem.Fire(EventName.PlaySound, "12028");
				}
			}
		});
		m_tgymBtn.onClick.AddListener(delegate
		{
			if (m_canCheckBtn)
			{
				if (m_myNums >= m_tgymNums)
				{
					m_myNums -= m_tgymNums;
					ChangeMyXiuWei();
					m_qiZiItem.CheckXwYm();
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, "修为不够", 0L);
				}
			}
		});
		m_lockBtn.onClick.AddListener(delegate
		{
			if (m_canCheckBtn)
			{
				if (m_myNums >= m_jsNums)
				{
					m_myNums -= m_jsNums;
					ChangeMyXiuWei();
					ClearZe(m_qiZiItem.gameObject);
					m_lock.gameObject.SetActive(value: false);
					OnToggleClick(m_qiZiItem.transform.FindChildByName("bai").GetComponent<Toggle>(), isOn: true);
					CheckLianTong(m_qiZiItem.gameObject);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, "修为不够", 0L);
				}
			}
		});
	}

	private void ChangeMyXiuWei()
	{
		m_myXiuwei.text = m_myTips[0] + m_myNums;
	}

	public void SetUIData(AcupointData data)
	{
		m_firstLianTong = false;
		m_firstGoGame = true;
		m_canCheckBtn = true;
		m_yjhx.gameObject.SetActive(value: false);
		m_tgym.gameObject.SetActive(value: false);
		m_lock.gameObject.SetActive(value: false);
		m_yjhxNums = data.yjXw;
		m_tgymNums = data.tgXw;
		m_jsNums = data.jsXw;
		int num = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[42].c1;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_myTfList != null)
		{
			Dictionary<int, InbornData> inbornDataDic = Singleton<GDataManager>.Instance.m_inbornDataDic;
			for (int i = 0; i < playerData.m_myTfList.Count; i++)
			{
				string[] array = null;
				if (playerData.m_myTfList[i] == 4005)
				{
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					array = inbornDataDic[playerData.m_myTfList[i]].c1.Split(",");
					if (array.Length >= 2)
					{
						float num6 = array[1].ToFloat();
						num2 = (int)((float)m_yjhxNums * num6);
						num3 = (int)((float)m_tgymNums * num6);
						num4 = (int)((float)m_jsNums * num6);
						num5 = (int)((float)num5 * num6);
					}
					m_yjhxNums += num2;
					m_tgymNums += num3;
					m_jsNums += num4;
					num += num5;
				}
			}
		}
		m_tip0.text = data.name;
		m_tip1.text = data.des;
		if (WordManager.Singleton.Open)
		{
			m_tip2.text = data.tip1.Replace("内功攻击", "ATTACK").Replace("外功攻击", "ATTACK").Replace("气血上限", "Max HP")
				.Replace("内劲增长", "Inner Power Growth")
				.Replace("体力上限", "Max Stamina")
				.Replace("体力回复", "Stamina Recovery")
				.Replace("反伤", "Damage Reflection");
		}
		else
		{
			m_tip2.text = data.tip1;
		}
		m_tip3.text = data.tip2;
		m_tip4.text = $"消耗{m_yjhxNums}修为";
		m_tip5.text = $"消耗{m_tgymNums}修为";
		m_tip6.text = $"消耗{m_jsNums}修为";
		m_yjhxNum.text = $"(消耗修为:{m_yjhxNums})";
		m_tgymNum.text = $"(消耗修为:{m_tgymNums})";
		m_lockNum.text = $"(消耗修为:{num})";
		m_myNums = playerData.xiuWei;
		m_myXiuwei.text = m_myTips[0] + m_myNums;
		int num7 = 2;
		posIndex_x[0] = num7;
		posIndex_y[0] = 2;
		for (int j = 1; j < 29; j++)
		{
			num7 += 4;
			posIndex_x[j] = num7;
			if (j % 2 == 0)
			{
				posIndex_y[j] = 2;
			}
			else
			{
				posIndex_y[j] = 4;
			}
		}
		m_acupointData = data;
		m_allObjList.ClearObjList();
		fuXueObj.ClearObjList();
		baiseObjList.ClearObjList();
		if (startObj != null)
		{
			Object.Destroy(startObj);
		}
		SetAcupointPos();
		if (m_firstLianTong)
		{
			SetUIData(m_acupointData);
		}
		m_firstGoGame = false;
	}

	private void ClearZe(GameObject obj)
	{
		for (int i = 0; i < m_allObjList.Count; i++)
		{
			if (m_allObjList[i] == obj)
			{
				m_allObjList[i].GetComponent<UIQiZiItem>().SetZe(isZe: false);
			}
		}
	}

	private void ClearAllZe()
	{
		for (int i = 0; i < m_allObjList.Count; i++)
		{
			m_allObjList[i].GetComponent<UIQiZiItem>().SetZe(isZe: false);
		}
	}

	private bool HabaZe(GameObject obj)
	{
		for (int i = 0; i < m_allObjList.Count; i++)
		{
			if (!(m_allObjList[i] == obj) && !(m_allObjList[i] == startObj) && !(m_allObjList[i] == endObj) && !fuXueObj.Contains(m_allObjList[i]) && Vector3.Distance(m_allObjList[i].transform.localPosition, obj.transform.localPosition) < 110f && m_allObjList[i].GetComponent<UIQiZiItem>().GetZe())
			{
				return true;
			}
		}
		return false;
	}

	private void SetAcupointPos()
	{
		Dictionary<int, AuxiliaryData> auxiliaryDataDic = Singleton<GDataManager>.Instance.m_auxiliaryDataDic;
		int num = 0;
		int num2 = 0;
		if (m_acupointData.pos.Split(",").Length < 2)
		{
			return;
		}
		string[] array = m_acupointData.auxiliary.Split(";");
		string[] array2 = m_acupointData.StartOrEndPos.Split(";");
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, AuxiliaryData> dictionary2 = new Dictionary<int, AuxiliaryData>();
		string value = "";
		for (int i = 0; i < array.Length; i++)
		{
			int key = int.Parse(array[i]);
			if (auxiliaryDataDic.ContainsKey(key))
			{
				if (auxiliaryDataDic[key].close == 1)
				{
					value = auxiliaryDataDic[key].pos;
					continue;
				}
				dictionary[key] = 0;
				dictionary2[key] = auxiliaryDataDic[key];
			}
			else
			{
				dictionary2[key] = null;
			}
		}
		if (!StringTool.IsNoNullOrEmptyOrZero(m_acupointData.noMove))
		{
			return;
		}
		string[] array3 = m_acupointData.noMove.Split(";");
		Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
		Dictionary<int, string> dictionary4 = new Dictionary<int, string>();
		for (int j = 0; j < array3.Length; j++)
		{
			dictionary3[j] = 0;
			dictionary4[j] = array3[j];
		}
		if (!string.IsNullOrEmpty(value))
		{
			dictionary4[array3.Length] = value;
		}
		for (int k = 0; k < posName.Length; k++)
		{
			if (array2[0].Contains(posName[k]))
			{
				num = k;
			}
			if (array2[1].Contains(posName[k]))
			{
				num2 = k;
			}
			foreach (int key2 in dictionary2.Keys)
			{
				if (dictionary2[key2] != null && dictionary2[key2].pos.Contains(posName[k]))
				{
					dictionary[key2] = k;
				}
			}
			foreach (int key3 in dictionary4.Keys)
			{
				if (dictionary4[key3].Contains(posName[k]))
				{
					dictionary3[key3] = k;
				}
			}
		}
		foreach (int key4 in dictionary4.Keys)
		{
			GameObject gameObject = Object.Instantiate(m_list_Item);
			gameObject.transform.SetParent(m_list, worldPositionStays: false);
			gameObject.transform.localPosition = new Vector3(GetPosX(dictionary3[key4]), GetPosY(dictionary3[key4], dictionary4[key4]));
			int num3 = Random.Range(1, 100);
			int baiNum = 0;
			if (num3 <= 1)
			{
				baiNum = 11;
			}
			else if (num3 <= 3)
			{
				baiNum = 10;
			}
			else if (num3 <= 7)
			{
				baiNum = 9;
			}
			else if (num3 <= 11)
			{
				baiNum = 8;
			}
			else if (num3 <= 15)
			{
				baiNum = 7;
			}
			else if (num3 <= 25)
			{
				baiNum = 6;
			}
			else if (num3 <= 35)
			{
				baiNum = 5;
			}
			else if (num3 <= 45)
			{
				baiNum = 4;
			}
			else if (num3 <= 55)
			{
				baiNum = 3;
			}
			else if (num3 <= 70)
			{
				baiNum = 2;
			}
			else if (num3 <= 85)
			{
				baiNum = 1;
			}
			else if (num3 <= 100)
			{
				baiNum = 0;
			}
			gameObject.GetComponent<UIQiZiItem>().SetUiData(5, baiNum);
			gameObject.name = key4.ToString();
			gameObject.SetActive(value: true);
			m_allObjList.Add(gameObject);
			baiseObjList.Add(gameObject);
			Toggle myToggle = gameObject.transform.FindChildByName("bai").GetComponent<Toggle>();
			if (myToggle != null)
			{
				myToggle.onValueChanged.AddListener(delegate(bool isOn)
				{
					OnToggleClick(myToggle, isOn);
				});
			}
		}
		startObj = Object.Instantiate(m_list_Item);
		startObj.transform.SetParent(m_list, worldPositionStays: false);
		startObj.transform.localPosition = new Vector3(GetPosX(num), GetPosY(num, array2[0]));
		startObj.GetComponent<UIQiZiItem>().SetUiData(2);
		startObj.SetActive(value: true);
		startObj.name = array2[0];
		endObj = Object.Instantiate(m_list_Item);
		endObj.transform.SetParent(m_list, worldPositionStays: false);
		endObj.transform.localPosition = new Vector3(GetPosX(num2), GetPosY(num2, array2[1]));
		endObj.GetComponent<UIQiZiItem>().SetUiData(3);
		endObj.SetActive(value: true);
		endObj.name = array2[1];
		m_allObjList.Add(endObj);
		foreach (int key5 in dictionary.Keys)
		{
			GameObject gameObject2 = Object.Instantiate(m_list_Item);
			gameObject2.transform.SetParent(m_list, worldPositionStays: false);
			gameObject2.transform.localPosition = new Vector3(GetPosX(dictionary[key5]), GetPosY(dictionary[key5], dictionary2[key5].pos));
			gameObject2.GetComponent<UIQiZiItem>().SetUiData(4, 0, dictionary2[key5].name, dictionary2[key5].tip);
			gameObject2.SetActive(value: true);
			gameObject2.name = key5.ToString();
			m_allObjList.Add(gameObject2);
			fuXueObj.Add(gameObject2);
		}
		baiseObjList.Add(startObj);
		baiseObjList.Add(endObj);
		Toggle myToggle_end = endObj.transform.FindChildByName("bai").GetComponent<Toggle>();
		if (myToggle_end != null)
		{
			myToggle_end.onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(myToggle_end, isOn);
			});
		}
		Toggle myToggle_start = startObj.transform.FindChildByName("bai").GetComponent<Toggle>();
		if (myToggle_start != null)
		{
			myToggle_start.onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(myToggle_start, isOn);
			});
		}
		CheckLianTong(null);
	}

	private void OnToggleClick(Toggle toggle, bool isOn)
	{
		for (int i = 0; i < baiseObjList.Count; i++)
		{
			baiseObjList[i].GetComponent<UIQiZiItem>().SetSelectIsShow(isShow: false);
			if (isOn && toggle.transform.parent.gameObject.name == baiseObjList[i].name)
			{
				m_qiZiItem = baiseObjList[i].GetComponent<UIQiZiItem>();
				m_qiZiItem.SetSelectIsShow(isShow: true);
				if (!m_qiZiItem.GetZe())
				{
					m_yjhx.transform.position = m_qiZiItem.transform.position;
					m_tgym.transform.position = m_qiZiItem.transform.position;
					m_yjhx.transform.localPosition += new Vector3(200f, -55f, 0f);
					m_tgym.transform.localPosition += new Vector3(200f, 0f, 0f);
					m_yjhx.gameObject.SetActive(value: true);
					m_tgym.gameObject.SetActive(value: true);
					m_lock.gameObject.SetActive(value: false);
				}
				else
				{
					m_lock.transform.position = m_qiZiItem.transform.position;
					m_lock.transform.localPosition += new Vector3(200f, 0f, 0f);
					m_yjhx.gameObject.SetActive(value: false);
					m_tgym.gameObject.SetActive(value: false);
					m_lock.gameObject.SetActive(value: true);
				}
			}
		}
	}

	private void CheckLianTong(GameObject obj)
	{
		Dictionary<GameObject, bool> dictionary = new Dictionary<GameObject, bool>();
		dictionary.Clear();
		dictionary[startObj] = false;
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < m_allObjList.Count; i++)
		{
			if (!m_allObjList[i].GetComponent<UIQiZiItem>().GetZe())
			{
				list.Add(m_allObjList[i]);
			}
		}
		int num = 0;
		while (!dictionary.ContainsKey(endObj))
		{
			num++;
			bool flag = false;
			foreach (GameObject key in dictionary.Keys)
			{
				if (dictionary[key])
				{
					continue;
				}
				flag = true;
				for (int j = 0; j < list.Count; j++)
				{
					if (!(list[j] == key) && Vector3.Distance(list[j].transform.localPosition, key.transform.localPosition) < 110f && LianTong(list[j], key))
					{
						if (list[j] == endObj)
						{
							LianTongSuccess(flag, obj);
							return;
						}
						if (!dictionary.ContainsKey(list[j]))
						{
							dictionary[list[j]] = false;
						}
					}
				}
				dictionary[key] = true;
				break;
			}
			if (!flag || num > 1000000)
			{
				break;
			}
		}
	}

	private void LianTongSuccess(bool conOver, GameObject obj)
	{
		if (m_firstGoGame)
		{
			m_firstLianTong = true;
			return;
		}
		conOver = false;
		UITip uITip = UIManager.Instance.ShowUI<UITip>();
		bool isShunTong = true;
		string text = "";
		List<int> fuList = new List<int>();
		if (fuXueObj.Count == 1)
		{
			bool num = FuXueIsLiantong(fuXueObj[0], startObj, 1, null);
			bool flag = FuXueIsLiantong(fuXueObj[0], endObj, 2, null);
			if (num && flag)
			{
				fuList.Add(int.Parse(fuXueObj[0].name));
			}
		}
		else if (fuXueObj.Count == 2)
		{
			bool num2 = FuXueIsLiantong(fuXueObj[0], startObj, 1, fuXueObj[1]);
			bool flag2 = FuXueIsLiantong(fuXueObj[1], startObj, 1, fuXueObj[0]);
			if (num2)
			{
				if (flag2)
				{
					if (FuXueIsLiantong(fuXueObj[0], endObj, 2, fuXueObj[1]))
					{
						fuList.Add(int.Parse(fuXueObj[0].name));
					}
					else if (FuXueIsLiantong(fuXueObj[1], endObj, 2, fuXueObj[0]))
					{
						fuList.Add(int.Parse(fuXueObj[1].name));
					}
				}
				else if (FuXueIsLiantong(fuXueObj[0], endObj, 2, fuXueObj[1]))
				{
					fuList.Add(int.Parse(fuXueObj[0].name));
				}
				else if (FuXueIsLiantong(fuXueObj[1], endObj, 2, fuXueObj[0]) && FuXueIsLiantong(fuXueObj[0], fuXueObj[1], 3, null))
				{
					fuList.Add(int.Parse(fuXueObj[0].name));
					fuList.Add(int.Parse(fuXueObj[1].name));
				}
			}
			else if (flag2)
			{
				if (FuXueIsLiantong(fuXueObj[1], endObj, 2, fuXueObj[0]))
				{
					fuList.Add(int.Parse(fuXueObj[1].name));
				}
				else if (FuXueIsLiantong(fuXueObj[0], endObj, 2, fuXueObj[1]) && FuXueIsLiantong(fuXueObj[0], fuXueObj[1], 3, null))
				{
					fuList.Add(int.Parse(fuXueObj[0].name));
					fuList.Add(int.Parse(fuXueObj[1].name));
				}
			}
		}
		string text2 = "";
		if (fuList.Count > 0)
		{
			text2 = ",已贯通的辅穴:";
		}
		Dictionary<int, AuxiliaryData> auxiliaryDataDic = Singleton<GDataManager>.Instance.m_auxiliaryDataDic;
		for (int i = 0; i < fuList.Count; i++)
		{
			if (auxiliaryDataDic.ContainsKey(fuList[i]))
			{
				text2 = ((i != fuList.Count - 1) ? (text2 + auxiliaryDataDic[fuList[i]].name + ",") : (text2 + auxiliaryDataDic[fuList[i]].name + ";"));
			}
		}
		if (!(uITip != null))
		{
			return;
		}
		m_canCheckBtn = false;
		uITip.ShowTip("提示", "冲穴已成功" + text + text2 + "\n是否保存本次操作?", delegate
		{
			Singleton<UIRoleAttributeDataManager>.Instance.SetAcupointData(m_acupointData.id);
			Singleton<UIRoleAttributeDataManager>.Instance.SetAcupointShunData(m_acupointData.id, isShunTong ? 1 : 2);
			for (int j = 0; j < fuList.Count; j++)
			{
				Singleton<UIRoleAttributeDataManager>.Instance.SetAcupointData(fuList[j]);
			}
			CloseUI();
			Singleton<GDataManager>.Instance.playerData.xiuWei = m_myNums;
			EventSystem.Fire(EventName.OnCxSuccess);
			EventSystem.Fire(EventName.PlaySound, "12029");
		}, CloseUI, hideCancelBtn: false, isUp: true);
	}

	private bool FuXueIsLiantong(GameObject obj, GameObject Target, int isEndNum, GameObject removeObj)
	{
		Dictionary<GameObject, bool> dictionary = new Dictionary<GameObject, bool>();
		dictionary.Clear();
		dictionary[obj] = false;
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < m_allObjList.Count; i++)
		{
			if (!m_allObjList[i].GetComponent<UIQiZiItem>().GetZe())
			{
				list.Add(m_allObjList[i]);
			}
		}
		if (removeObj != null && list.Contains(removeObj))
		{
			list.Remove(removeObj);
		}
		switch (isEndNum)
		{
		case 1:
			if (list.Contains(endObj))
			{
				list.Remove(endObj);
			}
			if (!list.Contains(startObj))
			{
				list.Add(startObj);
			}
			break;
		case 2:
			if (list.Contains(startObj))
			{
				list.Remove(startObj);
			}
			break;
		default:
			if (list.Contains(endObj))
			{
				list.Remove(endObj);
			}
			if (list.Contains(startObj))
			{
				list.Remove(startObj);
			}
			break;
		}
		int num = 0;
		while (!dictionary.ContainsKey(Target))
		{
			num++;
			bool flag = false;
			foreach (GameObject key in dictionary.Keys)
			{
				if (dictionary[key])
				{
					continue;
				}
				flag = true;
				for (int j = 0; j < list.Count; j++)
				{
					if (!(list[j] == key) && Vector3.Distance(list[j].transform.localPosition, key.transform.localPosition) < 110f && LianTong(list[j], key))
					{
						if (list[j] == Target)
						{
							list.Clear();
							return true;
						}
						if (!dictionary.ContainsKey(list[j]))
						{
							dictionary[list[j]] = false;
						}
					}
				}
				dictionary[key] = true;
				break;
			}
			if (!flag)
			{
				break;
			}
			if (num > 1000000)
			{
				list.Clear();
				return false;
			}
		}
		list.Clear();
		return false;
	}

	private void CloseUI()
	{
		base.gameObject.SetActive(value: false);
	}

	private bool LianTong(GameObject obj_1, GameObject obj_2)
	{
		UIQiZiItem component = obj_1.GetComponent<UIQiZiItem>();
		UIQiZiItem component2 = obj_2.GetComponent<UIQiZiItem>();
		if (component == null || component2 == null)
		{
			return false;
		}
		List<int> lianTongNum = component.GetLianTongNum();
		List<int> lianTongNum2 = component2.GetLianTongNum();
		if (lianTongNum == null || lianTongNum2 == null)
		{
			return false;
		}
		switch (GetAngle(obj_1.transform, obj_2.transform))
		{
		case 0:
			return false;
		case 1:
			if (lianTongNum2.Contains(1) && lianTongNum.Contains(4))
			{
				return true;
			}
			break;
		case 2:
			if (lianTongNum2.Contains(2) && lianTongNum.Contains(5))
			{
				return true;
			}
			break;
		case 3:
			if (lianTongNum2.Contains(3) && lianTongNum.Contains(6))
			{
				return true;
			}
			break;
		case 4:
			if (lianTongNum2.Contains(4) && lianTongNum.Contains(1))
			{
				return true;
			}
			break;
		case 5:
			if (lianTongNum2.Contains(5) && lianTongNum.Contains(2))
			{
				return true;
			}
			break;
		case 6:
			if (lianTongNum2.Contains(6) && lianTongNum.Contains(3))
			{
				return true;
			}
			break;
		}
		return false;
	}

	public int GetAngle(Transform target, Transform trs)
	{
		if (target.localPosition.x - trs.localPosition.x >= -5f && target.localPosition.x - trs.localPosition.x <= 5f)
		{
			if (target.localPosition.y > trs.localPosition.y)
			{
				return 1;
			}
			return 4;
		}
		if (target.localPosition.x - trs.localPosition.x >= 50f)
		{
			if (target.localPosition.y > trs.localPosition.y)
			{
				return 2;
			}
			return 3;
		}
		if (target.localPosition.x - trs.localPosition.x <= -50f)
		{
			if (target.localPosition.y > trs.localPosition.y)
			{
				return 6;
			}
			return 5;
		}
		return 0;
	}

	private float GetPosX(int k)
	{
		return m_startPosX + (float)(posIndex_x[k] * 17) - 34f;
	}

	private float GetPosY(int h, string name)
	{
		float num = m_startPosY - (float)posIndex_y[h] * 19.5f + 39f;
		string separator = "";
		for (int i = 0; i < posName.Length; i++)
		{
			if (name.Contains(posName[i]))
			{
				separator = posName[i];
			}
		}
		string[] array = name.Split(separator);
		if (array.Length > 1)
		{
			int result = 0;
			int.TryParse(array[1], out result);
			if (result != 0)
			{
				num -= (float)((result - 1) * 78);
			}
		}
		return num;
	}

	private float GetPosYOther(int h, int num)
	{
		return m_startPosY + (float)(posIndex_y[h] * 25) + 50f - (float)((num - 1) * 4);
	}
}
