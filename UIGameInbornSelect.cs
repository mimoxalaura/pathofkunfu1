using System.Collections.Generic;
using System.Linq;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIGameInbornSelect : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("bgImage/num")]
	private Text m_inbornNum;

	[SerializeField]
	[BindField("bgImage/BackBtn")]
	private Button m_backBtn;

	[SerializeField]
	[BindField("bgImage/nextBtn")]
	private Button m_nextkBtn;

	[SerializeField]
	[BindField("bgImage/List")]
	private Transform m_list;

	[SerializeField]
	[BindField("bgImage/List_1")]
	private Transform m_list_1;

	[SerializeField]
	[BindField("bgImage/List/Item")]
	private GameObject m_listItem;

	[SerializeField]
	[BindField("bgImage/List_1/Item")]
	private GameObject m_listItem_1;

	[SerializeField]
	[BindField("bgImage/Point")]
	private Transform m_Point;

	private int m_myInbornNum;

	private Dictionary<int, InbornData> m_inbornDataList;

	private List<InbornData> m_myTfList = new List<InbornData>();

	private List<GameObject> m_myTfObj = new List<GameObject>();

	private List<UIGameInbornItem> m_allInbornItemList = new List<UIGameInbornItem>();

	private Vector2[] localAllDataPos = new Vector2[28]
	{
		new Vector2(-541f, -246f),
		new Vector2(-221f, -237f),
		new Vector2(481f, -255.4f),
		new Vector2(793f, -162f),
		new Vector2(458f, -60f),
		new Vector2(181f, -60f),
		new Vector2(-160f, -26f),
		new Vector2(-224f, -108f),
		new Vector2(-600f, -76f),
		new Vector2(-757f, 15f),
		new Vector2(-440f, 113f),
		new Vector2(-208f, 156f),
		new Vector2(208f, 51f),
		new Vector2(493f, 51f),
		new Vector2(847f, 42f),
		new Vector2(678f, 183f),
		new Vector2(524f, 229f),
		new Vector2(328f, 203f),
		new Vector2(-124f, 254f),
		new Vector2(-422f, 237f),
		new Vector2(-782f, 213f),
		new Vector2(-910f, 349f),
		new Vector2(-593f, 349f),
		new Vector2(-275f, 395f),
		new Vector2(-58f, 469f),
		new Vector2(252f, 455f),
		new Vector2(252f, 337f),
		new Vector2(1008f, 369f)
	};

	private void Awake()
	{
		m_myInbornNum = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[24].c1;
		Singleton<CreateRoleDataManager>.Instance.MyTfNum = m_myInbornNum;
		m_inbornDataList = Singleton<GDataManager>.Instance.m_inbornDataDic;
		EventSystem.Bind<InbornData, bool>(EventName.OnComeGetData_1, OnSelectTf);
	}

	private void Start()
	{
		InitUiData();
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<InbornData, bool>(EventName.OnComeGetData_1, OnSelectTf);
	}

	private void OnSelectTf(InbornData data, bool isSelect)
	{
		if (isSelect)
		{
			if (m_myTfList.Contains(data))
			{
				return;
			}
			if (data.id == 2003 || data.id == 4006)
			{
				bool isCanGo = false;
				m_myTfList.Where((InbornData t) => t.id == 2003 || t.id == 4006).ToList().IfTrue((List<InbornData> tfList) => tfList != null && tfList.Count > 0, delegate
				{
					isCanGo = true;
				}, delegate
				{
					isCanGo = false;
				});
				if (isCanGo)
				{
					for (int num = 0; num < m_allInbornItemList.Count; num++)
					{
						if (m_allInbornItemList[num].GetInbornDataData() == data)
						{
							Singleton<CreateRoleDataManager>.Instance.MyTfNum += data.cons;
							m_inbornNum.text = Singleton<CreateRoleDataManager>.Instance.MyTfNum.ToString();
							m_allInbornItemList[num].SetBtnState(isActive: false);
							break;
						}
					}
					if (WordManager.Singleton.Open)
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.GetWord(845), 0L);
					}
					else
					{
						Singleton<LanguageManager>.Instance.ShowLanguageTips("tfTips01");
					}
					return;
				}
			}
			m_myTfList.Add(data);
			InstantSelectedTF();
			m_inbornNum.text = Singleton<CreateRoleDataManager>.Instance.MyTfNum.ToString();
		}
		else if (m_myTfList.Contains(data))
		{
			m_myTfList.Remove(data);
			InstantSelectedTF();
			m_inbornNum.text = Singleton<CreateRoleDataManager>.Instance.MyTfNum.ToString();
		}
	}

	private void InstantSelectedTF()
	{
		for (int i = 0; i < m_myTfObj.Count; i++)
		{
			if (m_myTfObj[i] != null)
			{
				Object.Destroy(m_myTfObj[i]);
			}
		}
		m_myTfObj.Clear();
		for (int j = 0; j < m_myTfList.Count; j++)
		{
			GameObject gameObject = Object.Instantiate(m_listItem_1);
			gameObject.transform.SetParent(m_list_1, worldPositionStays: false);
			if (WordManager.Singleton.Open)
			{
				gameObject.transform.FindChildByName("show/text").GetComponent<Text>().text = WordManager.Singleton.GetTalentByID(m_myTfList[j].id);
			}
			else
			{
				gameObject.transform.FindChildByName("show/text").GetComponent<Text>().text = m_myTfList[j].name;
			}
			switch (m_myTfList[j].cons)
			{
			case 1:
				gameObject.transform.FindChildByName("show/style_1").gameObject.SetActive(value: true);
				break;
			case 2:
				gameObject.transform.FindChildByName("show/style_2").gameObject.SetActive(value: true);
				break;
			case 3:
				gameObject.transform.FindChildByName("show/style_3").gameObject.SetActive(value: true);
				break;
			}
			gameObject.SetActive(value: true);
			gameObject.name = m_myTfList[j].id.ToString();
			gameObject.transform.FindChildByName("show").GetComponent<Button>().onClick.RemoveAllListeners();
			int index = j;
			gameObject.transform.FindChildByName("show").GetComponent<Button>().onClick.AddListener(delegate
			{
				noSelect(index);
			});
			TipsShowContect tipsShowContect = new TipsShowContect();
			tipsShowContect.m_title = m_myTfList[j].name;
			if (WordManager.Singleton.Open)
			{
				tipsShowContect.m_title = WordManager.Singleton.GetTalentByID(m_myTfList[j].id);
				tipsShowContect.m_content = WordManager.Singleton.GetTanlentDes(m_myTfList[j].id);
			}
			else
			{
				tipsShowContect.m_content = m_myTfList[j].tip;
			}
			gameObject.transform.FindChildByName("show").GetComponent<CommonTips>().SetUiData(tipsShowContect);
			m_myTfObj.Add(gameObject);
		}
	}

	private void noSelect(int index)
	{
		InbornData inbornData = m_myTfList[index];
		Singleton<CreateRoleDataManager>.Instance.MyTfNum += inbornData.cons;
		OnSelectTf(inbornData, isSelect: false);
		for (int i = 0; i < m_allInbornItemList.Count; i++)
		{
			if (m_allInbornItemList[i].GetInbornDataData() == inbornData)
			{
				m_allInbornItemList[i].SetBtnState(isActive: false);
			}
		}
	}

	private void InitUiData()
	{
		m_inbornNum.text = Singleton<CreateRoleDataManager>.Instance.MyTfNum.ToString();
		List<int> allKey = m_inbornDataList.Keys.ToList();
		m_list.SimplePool(allKey.Count, delegate(Transform item, int index)
		{
			item.localPosition = new Vector3(m_Point.GetChild(index).localPosition.x, m_Point.GetChild(index).localPosition.y, 0f);
			UIGameInbornItem component = item.GetComponent<UIGameInbornItem>();
			if ((bool)component)
			{
				component.SetUiData(m_inbornDataList[allKey[index]].name, m_inbornDataList[allKey[index]].cons, m_inbornDataList[allKey[index]]);
				m_allInbornItemList.Add(component);
			}
			item.name = m_inbornDataList[allKey[index]].id.ToString();
			if (WordManager.Singleton.Open)
			{
				item.transform.Find("Text").GetComponent<Text>().text = WordManager.Singleton.GetTalentByID(m_inbornDataList[allKey[index]].id);
			}
		});
		m_backBtn.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI<UIGameInbornSelect>();
			UIManager.Instance.OpenUI<UICreateRole>();
		});
		m_nextkBtn.onClick.AddListener(delegate
		{
			if (Singleton<CreateRoleDataManager>.Instance.MyTfNum > 0)
			{
				UITip uITip = UIManager.Instance.ShowUI<UITip>();
				if (WordManager.Singleton.Open)
				{
					if (uITip != null)
					{
						uITip.SetOKText("OK");
						uITip.SetCancelText("Cancel");
						uITip.ShowTip("Tips", WordManager.Singleton.GetWord(623), delegate
						{
							GoNextUI();
						}, null, hideCancelBtn: false, isUp: false, null, m_nextkBtn.gameObject);
					}
				}
				else if (uITip != null)
				{
					uITip.ShowTip("提示", "还有剩余天赋点没有使用，是否继续？", delegate
					{
						GoNextUI();
					}, null, hideCancelBtn: false, isUp: false, null, m_nextkBtn.gameObject);
				}
			}
			else
			{
				GoNextUI();
			}
		});
	}

	private void GoNextUI()
	{
		PlayerData createRolePlayer = Singleton<CreateRoleDataManager>.Instance.CreateRolePlayer;
		if (createRolePlayer.m_myTfList == null)
		{
			createRolePlayer.m_myTfList = new List<int>();
		}
		createRolePlayer.m_myTfList.Clear();
		for (int i = 0; i < m_myTfList.Count; i++)
		{
			createRolePlayer.m_myTfList.Add(m_myTfList[i].id);
		}
		UIManager.Instance.CloseUI<UIGameInbornSelect>();
		UIManager.Instance.OpenUI<UIGameLiChangSelect>();
		LogTool.TLog("创建新角色~ 选择天赋：" + string.Join(',', m_myTfList.Select((InbornData d) => d.id)));
	}
}
