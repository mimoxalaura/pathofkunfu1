using System.Collections.Generic;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIMiJuan : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Main/ZsHorizontalScrollView/Horizontal/Content")]
	private Transform m_zsTran;

	[SerializeField]
	[BindField("Main/Zan")]
	private Transform m_wxzCwTran;

	[SerializeField]
	[BindField("Main/WuXingZhi/UIProgressBar")]
	private UIProgressBar m_wxzBar;

	[SerializeField]
	[BindField("Main/WuXingZhi/UIProgressBar/Percent")]
	private Text m_wxzNum;

	[SerializeField]
	[BindField("Main/XlTip")]
	private GameObject m_noMiJuan;

	private bool[] isSkill = new bool[10];

	private int m_maxWxz;

	private int m_nowWxz;

	private int m_mfCaoWeiNum;

	private GameObject m_htlsObj;

	private void Awake()
	{
		EventSystem.Bind<string>(EventName.OnSkillMIJuan, OnSelectSkillData);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<string>(EventName.OnSkillMIJuan, OnSelectSkillData);
	}

	private void OnEnable()
	{
		base.transform.FindChildByName("Main").gameObject.SetActive(value: false);
		if ((bool)m_htlsObj)
		{
			m_htlsObj.GetComponent<UIHeTuLuoShu>().UpUiData();
		}
	}

	private void Start()
	{
		if (!m_htlsObj)
		{
			m_htlsObj = MonoSingleton<ResManager>.Instance.InstantiateObjByName(base.transform, "hetuluoshu");
		}
	}

	private void OnSelectSkillData(string id)
	{
		int result = 0;
		int.TryParse(id, out result);
		if (result == 0)
		{
			return;
		}
		Dictionary<int, MiJuanData> miJuanDataDic = Singleton<GDataManager>.Instance.m_miJuanDataDic;
		if (!miJuanDataDic.ContainsKey(result))
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		for (int i = 1; i < 11; i++)
		{
			if (!isSkill[i - 1])
			{
				continue;
			}
			if (playerData.MiJuanDic == null)
			{
				playerData.MiJuanDic = new Dictionary<int, int>();
			}
			if (playerData.MiJuanDic.ContainsKey(i) && playerData.MiJuanDic[i] != 0)
			{
				if (m_nowWxz - miJuanDataDic[playerData.MiJuanDic[i]].cost + miJuanDataDic[result].cost > m_maxWxz)
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "剩余悟性值不足", 0L);
					break;
				}
			}
			else if (miJuanDataDic[result].cost + m_nowWxz > m_maxWxz)
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "剩余悟性值不足", 0L);
				break;
			}
			foreach (int key in playerData.MiJuanDic.Keys)
			{
				if (playerData.MiJuanDic[key] == result)
				{
					if (playerData.MiJuanDic.ContainsKey(i))
					{
						playerData.MiJuanDic[key] = playerData.MiJuanDic[i];
					}
					else
					{
						playerData.MiJuanDic[key] = 0;
					}
					break;
				}
			}
			playerData.MiJuanDic[i] = result;
			SetMySkillData();
			SetBar();
		}
	}

	private void SetAllSkillData()
	{
		_ = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, MiJuanData> dataList = Singleton<GDataManager>.Instance.m_miJuanDataDic;
		List<int> mjIdList = new List<int>();
		int num = 0;
		m_zsTran.SimplePool(mjIdList.Count, delegate(Transform item, int index)
		{
			num++;
			int key = mjIdList[index];
			item.name = key.ToString();
			item.GetComponent<UIMiJuanIem>().SetUiData(dataList[key]);
			TipsShowContect tipsShowContect = new TipsShowContect();
			if (tipsShowContect != null)
			{
				tipsShowContect.m_title = dataList[key].name;
				tipsShowContect.m_content = dataList[key].textEffect + "\n" + $"悟性值要求：{dataList[key].cost}";
				item.transform.FindChildByName("GoBtn").GetComponent<CommonTips>().SetUiData(tipsShowContect);
			}
		});
		m_noMiJuan.SetActive(num == 0);
	}

	private void SetBar()
	{
		m_wxzBar.Value = (float)m_nowWxz * 1f / (float)m_maxWxz;
		m_wxzNum.text = $"{m_nowWxz}/{m_maxWxz}";
	}

	private void SetMySkillData()
	{
		m_mfCaoWeiNum = 0;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_nowWxz = playerData.MiJuanWuXingZhi;
		Dictionary<int, MiJuanCaoData> dataList = Singleton<GDataManager>.Instance.m_miJuanCaoDataDic;
		Dictionary<int, MiJuanData> dataList_m = Singleton<GDataManager>.Instance.m_miJuanDataDic;
		List<int> mjIdList = new List<int>();
		foreach (int key in dataList.Keys)
		{
			mjIdList.Add(key);
		}
		if (playerData.MiJuanDic == null)
		{
			playerData.MiJuanDic = new Dictionary<int, int>();
		}
		bool tfUs = true;
		float move = 110f;
		int mytfId = 0;
		foreach (int key2 in dataList.Keys)
		{
			if (dataList[key2].tfId != 0)
			{
				mytfId = dataList[key2].tfId;
			}
		}
		int miJuanCaoWei = playerData.MiJuanCaoWei;
		m_wxzCwTran.SimplePool(mjIdList.Count, delegate(Transform item, int index)
		{
			item.name = index.ToString();
			item.localPosition = new Vector3((float)index * move, 0f, 0f);
			if (dataList[mjIdList[index]].wxz == 0)
			{
				item.transform.FindChildByName("Open").gameObject.SetActive(value: true);
				item.transform.FindChildByName("Close").gameObject.SetActive(value: false);
				m_mfCaoWeiNum++;
			}
			else if (playerData.m_myTfList.Contains(mytfId) && tfUs)
			{
				tfUs = false;
				item.transform.FindChildByName("Open").gameObject.SetActive(value: true);
				item.transform.FindChildByName("Close").gameObject.SetActive(value: false);
			}
			else if (miJuanCaoWei > 0)
			{
				miJuanCaoWei--;
				item.transform.FindChildByName("Open").gameObject.SetActive(value: true);
				item.transform.FindChildByName("Close").gameObject.SetActive(value: false);
			}
			else
			{
				item.transform.FindChildByName("Open").gameObject.SetActive(value: false);
				item.transform.FindChildByName("Close").gameObject.SetActive(value: true);
			}
			if (playerData.MiJuanDic.ContainsKey(index + 1) && playerData.MiJuanDic[index + 1] != 0)
			{
				m_nowWxz += dataList_m[playerData.MiJuanDic[index + 1]].cost;
				item.transform.FindChildByName("Open/Zan_1item").gameObject.SetActive(value: true);
				item.transform.FindChildByName("Open/Zan_1item/name").GetComponent<Text>().text = dataList_m[playerData.MiJuanDic[index + 1]].name;
				item.transform.FindChildByName("Open/Zan_1item/icon").GetComponent<Image>().sprite = MonoSingleton<ResManager>.Instance.GetSpriteByAtlasName("Skill", dataList_m[playerData.MiJuanDic[index + 1]].id.ToString());
			}
			else
			{
				item.transform.FindChildByName("Open/Zan_1item").gameObject.SetActive(value: false);
			}
			item.transform.FindChildByName("Open/Zan_1").GetComponent<Button>().onClick.RemoveAllListeners();
			item.transform.FindChildByName("Open/Zan_1").GetComponent<Button>().onClick.AddListener(delegate
			{
				PlayerData playerData2 = Singleton<GDataManager>.Instance.playerData;
				if (playerData2.MiJuanDic.ContainsKey(index + 1) && playerData.MiJuanDic[index + 1] != 0)
				{
					m_nowWxz -= dataList_m[playerData2.MiJuanDic[index + 1]].cost;
					playerData2.MiJuanDic[index + 1] = 0;
					SetBar();
				}
				item.transform.FindChildByName("Open/Zan_1item").gameObject.SetActive(value: false);
			});
			item.transform.FindChildByName("Close/btn").GetComponent<Button>().onClick.RemoveAllListeners();
			item.transform.FindChildByName("Close/btn").GetComponent<Button>().onClick.AddListener(delegate
			{
				PlayerData playerData_1 = Singleton<GDataManager>.Instance.playerData;
				Dictionary<int, MiJuanCaoData> miJuanCaoDataDic = Singleton<GDataManager>.Instance.m_miJuanCaoDataDic;
				int num = m_mfCaoWeiNum + playerData_1.MiJuanCaoWei + 1;
				int consts = 0;
				if (num == miJuanCaoDataDic.Count)
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "该槽位需要天赋<昏昭智愚>才能开启", 0L);
				}
				else
				{
					foreach (int key3 in miJuanCaoDataDic.Keys)
					{
						if (num == key3)
						{
							consts = miJuanCaoDataDic[key3].wxz;
							break;
						}
					}
					UIManager.Instance.ShowUI<UITip>().ShowTip("提示", string.Format(WordManager.Singleton.Open ? "use wuxing to learn?" : "是否消耗{0}点悟性值开启1个密卷装备位？", consts), delegate
					{
						if (m_nowWxz + consts <= m_maxWxz)
						{
							playerData_1.MiJuanCaoWei++;
							playerData_1.MiJuanWuXingZhi += consts;
							SetMySkillData();
							SetBar();
						}
						else
						{
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "剩余悟性值不足", 0L);
						}
					}, null);
				}
			});
		});
	}

	public void OnCPointerSkillEnter(GameObject obj)
	{
		int result = 0;
		int.TryParse(obj.name, out result);
		for (int i = 0; i < isSkill.Length; i++)
		{
			isSkill[i] = false;
		}
		isSkill[result] = true;
	}

	public void OnCPointerSkillExit()
	{
		for (int i = 0; i < isSkill.Length; i++)
		{
			isSkill[i] = false;
		}
	}
}
