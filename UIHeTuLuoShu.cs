using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHeTuLuoShu : ViewMonoBehaviour
{
	public GameObject[] hetuImage;

	public GameObject[] LuoshuImage;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/kuang2Image/hetu/Content")]
	private Transform m_hetuContent;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/kuang3Image/luoshu/Content")]
	private Transform m_luoshuContent;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/right")]
	private GameObject m_rightObj;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/rightNull")]
	private GameObject m_rightObjNull;

	[SerializeField]
	[BindField("UIProgressBar")]
	private UIProgressBar m_wxzBar;

	[SerializeField]
	[BindField("UIProgressBar/Percent")]
	private Text m_wxzNum;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/right/image/left/tip")]
	private Text m_heTuTip;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/right/image/right/tip")]
	private Text m_juanTip;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/right/hetumingImage/tip")]
	private Text m_juanName;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/right/mijuantextImage/tip")]
	private Text m_juanDes;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/right/UpBtn")]
	private Button m_upBtn;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/right/DownBtn")]
	private Button m_downBtn;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/right/image/iconImage")]
	private Image m_juanIcon;

	[SerializeField]
	[BindField("hetuluoshuAttribute/hetuluoshubg/BgPanel/right/Content/Viewport/ContentEquipList")]
	private Transform m_canZhanContent;

	private Dictionary<int, MiJuanData> dataList;

	private Dictionary<int, MiJuanNewData> dataNewList;

	private Dictionary<int, MiJuanCaoData> dataCaoList;

	private List<MiJuanData> showMiJuanData;

	private PlayerData playerData;

	private List<GameObject> checkObjList = new List<GameObject>();

	private List<GameObject> czCheckObjList = new List<GameObject>();

	private int m_maxWxz;

	private int m_nowWxz;

	private int hetuNum;

	private int m_nowSelectType;

	private bool m_hetuLuoShu;

	private int m_canJuanId;

	private int m_index;

	private GameObject m_selectObj;

	private void Awake()
	{
		dataList = Singleton<GDataManager>.Instance.m_miJuanDataDic;
		dataNewList = Singleton<GDataManager>.Instance.m_miJuanDataNewDic;
		playerData = Singleton<GDataManager>.Instance.playerData;
		showMiJuanData = new List<MiJuanData>();
		m_maxWxz = playerData.WxNum;
		m_nowWxz = playerData.MiJuanWuXingZhi;
		if (playerData.HeTuCaoWeiZb == null)
		{
			playerData.HeTuCaoWeiZb = new Dictionary<int, int>();
		}
		if (playerData.LuoshuCaoWeiZb == null)
		{
			playerData.LuoshuCaoWeiZb = new Dictionary<int, int>();
		}
	}

	public void UpUiData()
	{
		Init();
	}

	private void Start()
	{
		Init();
	}

	private void Init()
	{
		playerData = Singleton<GDataManager>.Instance.playerData;
		Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeData(playerData);
		m_maxWxz = playerData.WxNum;
		m_nowWxz = playerData.MiJuanWuXingZhi;
		InitHeTuLuoShuImage();
		InitHeTuLuoShuCaoWei();
		SetBar();
		m_upBtn.onClick.RemoveAllListeners();
		m_upBtn.onClick.AddListener(delegate
		{
			if (!m_hetuLuoShu)
			{
				if (playerData.HeTuCaoWei.ContainsKey(m_nowSelectType) && playerData.HeTuCaoWei[m_nowSelectType])
				{
					if (m_nowWxz + dataList[m_canJuanId].cost <= m_maxWxz)
					{
						if (playerData.HeTuCaoWeiZb.ContainsKey(m_nowSelectType))
						{
							int num = playerData.HeTuCaoWeiZb[m_nowSelectType];
							if (num != 0)
							{
								playerData.MiJuanWuXingZhi -= dataList[num].cost;
							}
						}
						playerData.HeTuCaoWeiZb[m_nowSelectType] = m_canJuanId;
						m_upBtn.gameObject.SetActive(value: false);
						m_downBtn.gameObject.SetActive(value: true);
						checkObjList[m_index].GetComponent<UIHeTuLuoShuCaoItem>().CloseLock();
						playerData.MiJuanWuXingZhi += dataList[m_canJuanId].cost;
						if ((bool)m_selectObj)
						{
							m_selectObj.GetComponent<UIHeTuLuoShuCaoItem>().SetOkImage(isShow: true, dataList[m_canJuanId]);
						}
					}
					else
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "剩余悟性值不足", 0L);
					}
				}
				else
				{
					dataNewList.TryGetValue(m_nowSelectType, out var value);
					UIManager.Instance.ShowTipOnlyOne2("请先解锁<<" + value.name + ">>");
				}
			}
			else if (playerData.LuoshuCaoWei.ContainsKey(m_nowSelectType) && playerData.LuoshuCaoWei[m_nowSelectType])
			{
				if (m_nowWxz + dataList[m_canJuanId].cost <= m_maxWxz)
				{
					if (playerData.LuoshuCaoWeiZb.ContainsKey(m_nowSelectType))
					{
						int num2 = playerData.LuoshuCaoWeiZb[m_nowSelectType];
						if (num2 != 0)
						{
							playerData.MiJuanWuXingZhi -= dataList[num2].cost;
						}
					}
					playerData.LuoshuCaoWeiZb[m_nowSelectType] = m_canJuanId;
					playerData.MiJuanWuXingZhi += dataList[m_canJuanId].cost;
					m_upBtn.gameObject.SetActive(value: false);
					m_downBtn.gameObject.SetActive(value: true);
					checkObjList[m_index].GetComponent<UIHeTuLuoShuCaoItem>().CloseLock();
					playerData.MiJuanWuXingZhi += dataList[m_canJuanId].cost;
					if ((bool)m_selectObj)
					{
						m_selectObj.GetComponent<UIHeTuLuoShuCaoItem>().SetOkImage(isShow: true, dataList[m_canJuanId]);
					}
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "剩余悟性值不足", 0L);
				}
			}
			else
			{
				dataNewList.TryGetValue(m_nowSelectType, out var value2);
				UIManager.Instance.ShowTipOnlyOne2("请先解锁<<" + value2.name + ">>");
			}
			SetBar();
		});
		m_downBtn.onClick.RemoveAllListeners();
		m_downBtn.onClick.AddListener(delegate
		{
			if (!m_hetuLuoShu)
			{
				playerData.HeTuCaoWeiZb[m_nowSelectType] = 0;
			}
			else
			{
				playerData.LuoshuCaoWeiZb[m_nowSelectType] = 0;
			}
			if ((bool)m_selectObj)
			{
				m_selectObj.GetComponent<UIHeTuLuoShuCaoItem>().SetOkImage(isShow: false);
			}
			playerData.MiJuanWuXingZhi -= dataList[m_canJuanId].cost;
			m_upBtn.gameObject.SetActive(value: true);
			m_downBtn.gameObject.SetActive(value: false);
			SetBar();
		});
	}

	private void InitHeTuLuoShuImage()
	{
		if (playerData.HeTuCaoWei == null)
		{
			playerData.HeTuCaoWei = new Dictionary<int, bool>();
		}
		if (playerData.LuoshuCaoWei == null)
		{
			playerData.LuoshuCaoWei = new Dictionary<int, bool>();
		}
		for (int i = 0; i < hetuImage.Length; i++)
		{
			hetuImage[i].SetActive(value: false);
		}
		for (int j = 0; j < LuoshuImage.Length; j++)
		{
			LuoshuImage[j].SetActive(value: false);
		}
		foreach (int key in playerData.HeTuCaoWei.Keys)
		{
			hetuImage[key - 1001].SetActive(value: true);
		}
		foreach (int key2 in playerData.LuoshuCaoWei.Keys)
		{
			LuoshuImage[key2 - 2001].SetActive(value: true);
		}
	}

	private void InitHeTuLuoShuCaoWei()
	{
		checkObjList.Clear();
		if (playerData.HeTuCaoWeiZb == null)
		{
			playerData.HeTuCaoWeiZb = new Dictionary<int, int>();
		}
		if (playerData.LuoshuCaoWeiZb == null)
		{
			playerData.LuoshuCaoWeiZb = new Dictionary<int, int>();
		}
		List<MiJuanNewData> hetuList = new List<MiJuanNewData>();
		List<MiJuanNewData> luoshuList = new List<MiJuanNewData>();
		foreach (KeyValuePair<int, MiJuanNewData> dataNew in dataNewList)
		{
			if (dataNew.Value.type == 1)
			{
				hetuList.Add(dataNew.Value);
				if (dataNew.Value.wxz == 0)
				{
					playerData.HeTuCaoWei[dataNew.Value.id] = true;
				}
			}
			else
			{
				luoshuList.Add(dataNew.Value);
				if (dataNew.Value.wxz == 0)
				{
					playerData.LuoshuCaoWei[dataNew.Value.id] = true;
				}
			}
		}
		hetuNum = hetuList.Count;
		m_hetuContent.SimplePool(hetuList.Count, delegate(Transform trans, int num2)
		{
			int isZhangZId = (playerData.HeTuCaoWeiZb.ContainsKey(hetuList[num2].id) ? playerData.HeTuCaoWeiZb[hetuList[num2].id] : 0);
			trans.GetComponent<UIHeTuLuoShuCaoItem>().UpUiData(hetuList[num2], playerData.HeTuCaoWei.ContainsKey(hetuList[num2].id), isZhangZId);
			trans.FindChildByName("select").gameObject.SetActive(num2 == 0);
			checkObjList.Add(trans.gameObject);
		});
		m_luoshuContent.SimplePool(luoshuList.Count, delegate(Transform trans, int num2)
		{
			int isZhangZId = (playerData.LuoshuCaoWeiZb.ContainsKey(luoshuList[num2].id) ? playerData.LuoshuCaoWeiZb[luoshuList[num2].id] : 0);
			trans.GetComponent<UIHeTuLuoShuCaoItem>().UpUiData(luoshuList[num2], playerData.LuoshuCaoWei.ContainsKey(luoshuList[num2].id), isZhangZId);
			trans.FindChildByName("select").gameObject.SetActive(num2 == 0);
			checkObjList.Add(trans.gameObject);
		});
		CheckTaskBtn(0);
		for (int num = 0; num < checkObjList.Count; num++)
		{
			int index = num;
			Button component = checkObjList[num].transform.FindChildByName("item").GetComponent<Button>();
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(delegate
			{
				CheckTaskBtn(index);
			});
			GameObject gameObject = checkObjList[num].transform.FindChildByName("NOImage/Lock").gameObject;
			if (!gameObject.activeSelf)
			{
				continue;
			}
			gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
			gameObject.GetComponent<Button>().onClick.AddListener(delegate
			{
				int consts = 0;
				string text = "";
				if (index >= hetuNum)
				{
					consts = luoshuList[index - hetuNum].wxz;
					text = luoshuList[index - hetuNum].name;
				}
				else
				{
					consts = hetuList[index].wxz;
					text = hetuList[index].name;
				}
				UIManager.Instance.ShowUI<UITip>().ShowTip("提示", $"是否占用{consts}点悟性值进行<<{text}>>的开启？", delegate
				{
					if (m_nowWxz + consts <= m_maxWxz)
					{
						playerData.MiJuanWuXingZhi += consts;
						if (index >= hetuNum)
						{
							playerData.LuoshuCaoWei[luoshuList[index - hetuNum].id] = true;
						}
						else
						{
							playerData.HeTuCaoWei[hetuList[index].id] = true;
						}
						checkObjList[index].GetComponent<UIHeTuLuoShuCaoItem>().CloseLock();
						SetBar();
						InitHeTuLuoShuImage();
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "ok" : "开启成功", 0L);
					}
					else
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "剩余悟性值不足", 0L);
					}
				}, null);
			});
		}
	}

	private void CheckTaskBtn(int index)
	{
		if (index >= checkObjList.Count)
		{
			return;
		}
		for (int i = 0; i < checkObjList.Count; i++)
		{
			checkObjList[i].transform.FindChildByName("select").gameObject.SetActive(i == index);
			if (i == index)
			{
				m_selectObj = checkObjList[i];
			}
		}
		m_index = index;
		m_nowSelectType = checkObjList[index].GetComponent<UIHeTuLuoShuCaoItem>().GetMiJuanNewData().id;
		string text = checkObjList[index].GetComponent<UIHeTuLuoShuCaoItem>().GetMiJuanNewData().name;
		SetRightData(index >= hetuNum, text);
	}

	private void SetBar()
	{
		m_nowWxz = playerData.MiJuanWuXingZhi;
		m_wxzBar.Value = (float)m_nowWxz * 1f / (float)m_maxWxz;
		m_wxzNum.text = $"悟性值:{m_nowWxz}/{m_maxWxz}";
	}

	private void SetRightData(bool isHeTu, string name)
	{
		m_hetuLuoShu = isHeTu;
		m_heTuTip.text = (isHeTu ? "河图" : "洛书");
		m_juanTip.text = name;
		m_canJuanId = 0;
		showMiJuanData.Clear();
		foreach (KeyValuePair<int, MiJuanData> data in dataList)
		{
			_ = data;
		}
		m_rightObj.SetActive(showMiJuanData.Count > 0);
		m_rightObjNull.SetActive(showMiJuanData.Count == 0);
		czCheckObjList.Clear();
		m_canZhanContent.SimplePool(showMiJuanData.Count, delegate(Transform trans, int num2)
		{
			trans.FindChildByName("tip").GetComponent<Text>().text = showMiJuanData[num2].name;
			trans.FindChildByName("select").gameObject.SetActive(num2 == 0);
			czCheckObjList.Add(trans.gameObject);
			CheckCzTaskBtn(0);
		});
		for (int num = 0; num < czCheckObjList.Count; num++)
		{
			int index = num;
			czCheckObjList[num].GetComponent<Button>().onClick.RemoveAllListeners();
			czCheckObjList[num].GetComponent<Button>().onClick.AddListener(delegate
			{
				CheckCzTaskBtn(index);
			});
		}
	}

	private void CheckCzTaskBtn(int index)
	{
		if (index >= czCheckObjList.Count)
		{
			return;
		}
		for (int i = 0; i < czCheckObjList.Count; i++)
		{
			czCheckObjList[i].transform.FindChildByName("select").gameObject.SetActive(i == index);
		}
		m_juanName.text = showMiJuanData[index].name;
		m_juanDes.text = showMiJuanData[index].textEffect;
		Singleton<GDataManager>.Instance.LoadIcon(m_juanIcon, "Sorcery/hetuluoshu/" + showMiJuanData[index].icon, delegate
		{
			m_juanIcon.SetNativeSize();
		});
		m_canJuanId = showMiJuanData[index].id;
		if (!m_hetuLuoShu)
		{
			if (playerData.HeTuCaoWeiZb.ContainsKey(m_nowSelectType) && playerData.HeTuCaoWeiZb[m_nowSelectType] == m_canJuanId)
			{
				m_upBtn.gameObject.SetActive(value: false);
				m_downBtn.gameObject.SetActive(value: true);
			}
			else
			{
				m_upBtn.gameObject.SetActive(value: true);
				m_downBtn.gameObject.SetActive(value: false);
			}
		}
		else if (playerData.LuoshuCaoWeiZb.ContainsKey(m_nowSelectType) && playerData.LuoshuCaoWeiZb[m_nowSelectType] == m_canJuanId)
		{
			m_upBtn.gameObject.SetActive(value: false);
			m_downBtn.gameObject.SetActive(value: true);
		}
		else
		{
			m_upBtn.gameObject.SetActive(value: true);
			m_downBtn.gameObject.SetActive(value: false);
		}
	}
}
