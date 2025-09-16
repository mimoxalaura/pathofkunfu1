using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Gamepad.GamepadEventSystem;
using GProject.Data;
using IEvent;
using Spine.Unity;
using UI.PopWin;
using UI.UIComVideoContent;
using UI.UIRoleAttribute;
using UnityEngine;
using UnityEngine.UI;

public class UIJingJieNew : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("jingjiebg/Bg/LImage/nowJj/tip")]
	private Text m_nowJingjieText;

	[SerializeField]
	[BindField("jingjiebg/Bg/LImage/LdImage/tip")]
	private Text m_nowJingjieDesText;

	[SerializeField]
	[BindField("jingjiebg/Bg/LImage/jingjieImage")]
	private Image m_nowJingjieImage;

	[SerializeField]
	[BindField("jingjiebg/Bg/RImage/Content")]
	private Transform m_jingjieContent;

	[SerializeField]
	[BindField("jingjiebg/Bg/RImage/tiaojianmiaoshuImage/tip")]
	private Text m_taskDesText;

	[SerializeField]
	[BindField("jingjiebg/Bg/RImage/UpImage/Content")]
	private Transform m_shuXingContent;

	[SerializeField]
	[BindField("jingjiebg/Bg/RImage/UpAttr/UpButton")]
	private Button m_upButton;

	[SerializeField]
	[BindField("jingjiebg/Bg/RImage/UpButtonHui")]
	private GameObject m_yesBtn_H;

	[SerializeField]
	[BindField("jingjiebg/Bg/LImage/nowJj/bg/btnLeft")]
	private Button m_btnLeft;

	[SerializeField]
	[BindField("jingjiebg/Bg/LImage/nowJj/bg/btnRight")]
	private Button m_btnRight;

	[SerializeField]
	[BindField("BtnHelper")]
	private Button btnHelper;

	[SerializeField]
	[BindField("jingjiebg/Bg/RImage")]
	private GameObject m_rImage;

	[SerializeField]
	[BindField("jingjiebg/Bg/MaxTip")]
	private GameObject m_maxTip;

	[SerializeField]
	[BindField("jingjiebg/Bg/RImage/JingJieLv2")]
	private SkeletonGraphic m_jingJieLv2;

	[SerializeField]
	[BindField("jingjiebg/Bg/nameuu")]
	private Transform m_nameuu;

	[SerializeField]
	[BindField("jingjiebg/Bg/RImage/CzBtn")]
	private Button m_czBtn;

	[SerializeField]
	[BindField("jingjiebg/Bg/RImage/UpAttr/Btn_ForceUp")]
	private Button btn_ForceUp;

	[SerializeField]
	[BindField("jingjiebg/Bg/XWTrans/txtNum")]
	private Text txt_xw;

	public SkeletonGraphic[] m_allJingJieSkeleton;

	private string[] m_allJingJieSkeletonNum = new string[11]
	{
		"11", "09", "08", "07", "05", "06", "04", "03", "10", "02",
		"01"
	};

	private string[] txtNumberList = new string[7] { "壹", "贰", "叁", "肆", "伍", "陆", "柒" };

	private int m_nowLeftAnmationNum;

	private int m_oldNowLeftAnmationNum;

	private PlayerData playerData;

	private AttributeData atData;

	private List<GameObject> taskObjList = new List<GameObject>();

	private List<string> taskDes = new List<string>();

	private List<string> taskDesPtTask = new List<string>();

	private List<string> tipTanCShow = new List<string>();

	private int m_maxLv;

	private int m_nowLv;

	private List<Transform> itemList = new List<Transform>();

	private List<Transform> item2List = new List<Transform>();

	private bool m_hasPlayer;

	private NPCData m_npcData;

	private bool hasLving;

	private void Awake()
	{
		m_hasPlayer = true;
		playerData = Singleton<GDataManager>.Instance.playerData;
		atData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(playerData.attribute);
		m_maxLv = atData.open;
		m_nowLv = playerData.attribute;
	}

	public void UpUiData()
	{
		Init();
		m_nowLeftAnmationNum = (m_hasPlayer ? playerData.attribute : m_npcData.attribute);
		InitJingJieImagerData(m_nowLeftAnmationNum, isShow: true, "stand");
	}

	private void Start()
	{
		Init();
		m_nowLeftAnmationNum = playerData.attribute;
		InitJingJieImagerData(m_nowLeftAnmationNum, isShow: true, "stand");
		m_upButton.onClick.AddListener(delegate
		{
			TryLevelUp();
		});
		m_btnLeft.onClick.AddListener(delegate
		{
			if (m_nowLv > playerData.attribute)
			{
				m_nowLv--;
				Init(m_nowLv);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, "已达当前境界", 0L);
			}
		});
		m_btnRight.onClick.AddListener(delegate
		{
			if (m_nowLv < 10)
			{
				m_nowLv++;
				Init(m_nowLv);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, "已达当前版本最高境界", 0L);
			}
		});
		m_czBtn.onClick.AddListener(delegate
		{
			UIManager.Instance.GetUI("UIRoleAttribute").GetComponent<UIRoleAttribute>().ShowSelectViewContent(7);
		});
		btnHelper.GetComponent<CommonTips>().onPointEnter = delegate
		{
			UIVideoContent component = UIManager.Instance.OpenUI("UIComVideoContent").GetComponent<UIVideoContent>();
			if (component != null)
			{
				component.Play("Realm");
			}
		};
		btn_ForceUp.onClick.AddListener(delegate
		{
			string[] array = atData.getItem.Split(";");
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < array.Length; i++)
			{
				int item = int.Parse(array[i]);
				List<int> list = (m_hasPlayer ? playerData.acupointJlDataList : m_npcData.acupointJlDataList);
				if (list != null && list.Contains(item))
				{
					num++;
				}
				num2++;
			}
			if (num < num2)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("ForceLevelUpFailedTips"), 0L);
			}
			else
			{
				UITip uITip = UIManager.Instance.ShowUI<UITip>();
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Tips");
				string content = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("ForceLevelUpTips"), atData.getLeveExp);
				uITip.ShowTip(textByKey, content, delegate
				{
					if (Singleton<GDataManager>.Instance.playerData.xiuWei < atData.getLeveExp)
					{
						UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("key8"), 0L);
					}
					else if (TryLevelUp())
					{
						Singleton<GDataManager>.Instance.playerData.xiuWei -= atData.getLeveExp;
						List<string> collection = atData.GetPtTasks().ToList();
						List<string> collection2 = atData.breakTask.ToStringList_1();
						List<string> list2 = new List<string>();
						list2.AddRange(collection);
						list2.AddRange(collection2);
						for (int j = 0; j < list2.Count; j++)
						{
							long num3 = long.Parse(list2[j]);
							if (Singleton<GDataManager>.Instance.GetTaskDataById(num3) != null)
							{
								MyTaskData myTaskData = new MyTaskData
								{
									taskId = num3,
									taskValue = 999,
									taskJump = 0,
									finish = true
								};
								GamePlaySingleton<TaskManager>.Instance.AddDidTask(myTaskData);
							}
						}
					}
				}, null, hideCancelBtn: false, isUp: false, m_czBtn.gameObject, m_czBtn.gameObject);
			}
		});
	}

	public void SetNpcData(bool isPlayer, NPCData nPCData)
	{
		m_hasPlayer = isPlayer;
		m_npcData = nPCData;
		int num = (isPlayer ? playerData.attribute : nPCData.attribute);
		atData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(num);
		m_maxLv = atData.open;
		m_nowLv = num;
		for (int i = 0; i < m_allJingJieSkeleton.Length; i++)
		{
			m_allJingJieSkeleton[i].gameObject.SetActive(value: false);
		}
		UpUiData();
	}

	private IEnumerator FPAnmation()
	{
		yield return new WaitForSeconds(0.2f);
	}

	private IEnumerator FPAnmationDown()
	{
		Init();
		foreach (Transform item in item2List)
		{
			item.transform.Find("tip").GetComponent<Text>().DOFade(0f, 0.03f);
			yield return null;
			item.transform.Find("tip").GetComponent<Text>().DOFade(1f, 1f);
			yield return null;
		}
	}

	private IEnumerator FPLeftAnmation()
	{
		InitJingJieImagerData(m_nowLeftAnmationNum, isShow: true, "die", isLoop: false);
		yield return new WaitForSeconds(0.66f);
		InitJingJieImagerData(m_nowLeftAnmationNum, isShow: false, "die", isLoop: false);
		m_nowLeftAnmationNum++;
		InitJingJieImagerData(m_nowLeftAnmationNum, isShow: true, "appear", isLoop: false);
		yield return new WaitForSeconds(0.66f);
		InitJingJieImagerData(m_nowLeftAnmationNum, isShow: true, "stand");
	}

	private void Init(int nowAttribute = 0)
	{
		if (nowAttribute != 0)
		{
			atData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(nowAttribute);
		}
		if (atData != null)
		{
			UpdateXiuWeiCount();
			InitMyAttributeData();
			InitTaskData();
			InitNextAttributeShuxData();
			if (nowAttribute != 0 && m_nowLv != (m_hasPlayer ? playerData.attribute : m_npcData.attribute))
			{
				m_upButton.interactable = false;
			}
			btn_ForceUp.gameObject.SetActive(m_hasPlayer && atData.GetPtTasks().Length != 0);
		}
	}

	private void InitMyAttributeData()
	{
		if (WordManager.Singleton.Open)
		{
			m_nowJingjieText.text = atData.name2;
			m_nowJingjieDesText.text = atData.tip2;
		}
		else
		{
			m_nowJingjieText.text = atData.name;
			m_nowJingjieDesText.text = atData.tip;
		}
	}

	private void InitJingJieImagerData(int nowNum, bool isShow, string anmationName = "", bool isLoop = true)
	{
		if (!isShow)
		{
			m_allJingJieSkeleton[m_nowLeftAnmationNum].gameObject.SetActive(value: false);
			return;
		}
		m_allJingJieSkeleton[m_nowLeftAnmationNum].gameObject.SetActive(isShow);
		m_allJingJieSkeleton[m_nowLeftAnmationNum].AnimationState.ClearTracks();
		m_allJingJieSkeleton[m_nowLeftAnmationNum].Skeleton.SetToSetupPose();
		m_allJingJieSkeleton[m_nowLeftAnmationNum].AnimationState.SetAnimation(0, "jingjie" + m_allJingJieSkeletonNum[m_nowLeftAnmationNum] + "_" + anmationName, isLoop);
	}

	private void InitTaskData()
	{
		if (m_nowLv >= 10)
		{
			m_rImage.SetActive(value: false);
			m_maxTip.SetActive(value: true);
			m_maxTip.transform.localPosition = new Vector3(374f, -30f, 0f);
			return;
		}
		m_rImage.SetActive(value: true);
		m_maxTip.SetActive(value: false);
		taskObjList.Clear();
		taskDes.Clear();
		taskDesPtTask.Clear();
		string[] array = atData.getItem.Split(";");
		string[] array2 = ((!WordManager.Singleton.Open) ? atData.getTip.Split(";") : atData.getTip2.Split(";"));
		List<string> tipShow = new List<string>();
		List<bool> tipShowOver = new List<bool>();
		int num = 0;
		int num2 = 0;
		Dictionary<int, CollateralsData> collateralsData = Singleton<GDataManager>.Instance.m_collateralsDataDic;
		for (int i = 0; i < array.Length; i++)
		{
			int num3 = int.Parse(array[i]);
			bool item = false;
			tipShow.Add(array2[i]);
			List<int> list = (m_hasPlayer ? playerData.acupointJlDataList : m_npcData.acupointJlDataList);
			if (list != null && list.Contains(num3))
			{
				item = true;
				num++;
			}
			if (collateralsData.ContainsKey(num3))
			{
				if (WordManager.Singleton.Open)
				{
					taskDes.Add(collateralsData[num3].taskText2);
				}
				else
				{
					taskDes.Add(collateralsData[num3].taskText);
				}
			}
			else
			{
				taskDes.Add(array2[i]);
			}
			tipShowOver.Add(item);
			num2++;
		}
		if (m_hasPlayer)
		{
			string[] ptTasks = atData.GetPtTasks();
			for (int j = 0; j < ptTasks.Length; j++)
			{
				long num4 = long.Parse(ptTasks[j]);
				GProject.Data.TaskData taskDataById = Singleton<GDataManager>.Instance.GetTaskDataById(num4);
				if (taskDataById != null)
				{
					bool item2 = false;
					tipShow.Add(taskDataById.name);
					if (playerData.GetFinisthTask(num4) != null)
					{
						item2 = true;
						num++;
					}
					TaskDes taskDesById = Singleton<GDataManager>.Instance.GetTaskDesById(num4);
					if (taskDesById != null)
					{
						taskDesPtTask.Add(taskDesById.introduction);
					}
					else
					{
						taskDesPtTask.Add("请完成" + taskDataById.name + "任务");
					}
					tipShowOver.Add(item2);
					num2++;
				}
			}
		}
		int num5 = 7 - tipShow.Count;
		itemList.Clear();
		m_jingjieContent.SimplePool(tipShow.Count + num5, delegate(Transform trans, int num7)
		{
			itemList.Add(trans);
			if (num7 >= tipShow.Count)
			{
				trans.FindChildByName("txtNum").gameObject.SetActive(value: false);
				trans.FindChildByName("tip").gameObject.SetActive(value: false);
				trans.FindChildByName("tip").GetComponent<Text>().text = "";
				trans.FindChildByName("OKImage").gameObject.SetActive(value: false);
				trans.FindChildByName("select").gameObject.SetActive(value: false);
			}
			else
			{
				if (tipShowOver[num7])
				{
					trans.FindChildByName("tip").gameObject.SetActive(value: false);
					trans.FindChildByName("OKImage/tip").GetComponent<Text>().text = tipShow[num7];
					trans.FindChildByName("OKImage").gameObject.SetActive(value: true);
				}
				else
				{
					trans.FindChildByName("tip").gameObject.SetActive(value: true);
					trans.FindChildByName("tip").GetComponent<Text>().text = tipShow[num7];
					trans.FindChildByName("OKImage").gameObject.SetActive(value: false);
				}
				trans.FindChildByName("txtNum").gameObject.SetActive(value: true);
				trans.FindChildByName("txtNum").GetComponent<Text>().text = txtNumberList[num7];
				trans.FindChildByName("select").gameObject.SetActive(num7 == 0);
				taskObjList.Add(trans.gameObject);
				CheckTaskBtn(0);
				Button component = trans.Find("BtnClick").GetComponent<Button>();
				if (component != null)
				{
					component.onClick.RemoveAllListeners();
					component.onClick.AddListener(delegate
					{
						if (m_npcData == null || m_npcData.IsOnPlayerTeam())
						{
							for (int k = 0; k < m_jingjieContent.childCount; k++)
							{
								m_jingjieContent.GetChild(k).FindChildByName("select").gameObject.SetActive(k == num7);
							}
							if (!trans.FindChildByName("OKImage").gameObject.activeSelf)
							{
								string str = trans.FindChildByName("tip").GetComponent<Text>().text;
								if (UIManager.Instance.GetUI<UIRoleAttribute>() != null)
								{
									CollateralsData data = collateralsData.Values.ToList().Find((CollateralsData value) => str.Contains(value.name));
									if (data != null)
									{
										collateralsData.Values.ToList().FindIndex((CollateralsData value) => value.id.Equals(data.id));
									}
								}
							}
						}
					});
				}
			}
		});
		for (int num6 = 0; num6 < taskObjList.Count; num6++)
		{
			int index = num6;
			taskObjList[num6].transform.Find("BtnClick").GetComponent<Button>().onClick.RemoveAllListeners();
			taskObjList[num6].transform.Find("BtnClick").GetComponent<Button>().onClick.AddListener(delegate
			{
				CheckTaskBtn(index);
			});
		}
		m_upButton.interactable = !m_hasPlayer || num >= num2;
	}

	private void CheckTaskBtn(int index)
	{
		if (index < taskObjList.Count)
		{
			for (int i = 0; i < taskObjList.Count; i++)
			{
				taskObjList[i].transform.FindChildByName("select").gameObject.SetActive(i == index);
			}
			if (taskDes.Count > index)
			{
				m_taskDesText.text = taskDes[index];
			}
			else
			{
				m_taskDesText.text = taskDesPtTask[index - taskDes.Count];
			}
		}
	}

	private void InitNextAttributeShuxData()
	{
		if (m_nowLv >= 10)
		{
			return;
		}
		string text = "︻";
		string text2 = "︼";
		List<string> tipShow = new List<string>();
		tipTanCShow.Clear();
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(m_nowLv + 1);
		bool open = WordManager.Singleton.Open;
		tipShow.Add(string.Format("{0}{1}{2}{3}", GetText("Attr Points", "可分配属性点", open), text, atData.getAttribute, text2));
		tipTanCShow.Add(string.Format("<color=#000000>{0}:</color> +<color=#000000> {1}</color>\n", GetText("Attr Points", "可分配属性点", open), atData.getAttribute));
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (jingjieData.gj - atData.gj > 0)
		{
			num = (int)((float)(jingjieData.gj - atData.gj) * 0.5f);
			tipShow.Add(string.Format("{0}{1}{2}{3}", GetText("Phy Atk", "外功攻击", open), text, num, text2));
			tipTanCShow.Add(string.Format("<color=#000000>{0}:</color> +<color=#000000> {1}</color>\n", GetText("Phy Atk", "外功攻击", open), num));
			num3 = jingjieData.gj - atData.gj - num;
			tipShow.Add(string.Format("{0}{1}{2}{3}", GetText("Mag Atk", "内功攻击", open), text, num3, text2));
			tipTanCShow.Add(string.Format("<color=#000000>{0}:</color> +<color=#000000> {1}</color>\n", GetText("Mag Atk", "内功攻击", open), num3));
		}
		if (jingjieData.fy - atData.fy > 0)
		{
			num2 = (int)((float)(jingjieData.fy - atData.fy) * 0.5f);
			tipShow.Add(string.Format("{0}{1}{2}{3}", GetText("Phy Def", "外功防御", open), text, num2, text2));
			tipTanCShow.Add(string.Format("<color=#000000>{0}:</color> +<color=#000000> {1}</color>\n", GetText("Phy Def", "外功防御", open), num2));
			num4 = jingjieData.fy - atData.fy - num2;
			tipShow.Add(string.Format("{0}{1}{2}{3}", GetText("Mag Def", "内功防御", open), text, num4, text2));
			tipTanCShow.Add(string.Format("<color=#000000>{0}:</color> +<color=#000000> {1}</color>\n", GetText("Mag Def", "内功防御", open), num4));
		}
		if (jingjieData.qx - atData.qx > 0)
		{
			tipShow.Add(string.Format("{0}{1}{2}{3}", GetText("Max HP", "气血上限", open), text, jingjieData.qx - atData.qx, text2));
			tipTanCShow.Add(string.Format("<color=#000000>{0}:</color> +<color=#000000> {1}</color>\n", GetText("Max HP", "气血上限", open), jingjieData.qx - atData.qx));
		}
		int num5 = 7 - tipShow.Count;
		item2List.Clear();
		m_shuXingContent.SimplePool(tipShow.Count + num5, delegate(Transform trans, int index)
		{
			item2List.Add(trans);
			if (index >= tipShow.Count)
			{
				trans.FindChildByName("tip").GetComponent<Text>().text = "";
			}
			else
			{
				trans.FindChildByName("tip").GetComponent<Text>().text = tipShow[index];
			}
		});
		static string GetText(string english, string chinese, bool englishMode)
		{
			if (!englishMode)
			{
				return chinese;
			}
			return english;
		}
	}

	private void AutoOpenJM(List<int> needDoJM, NPCData npcData)
	{
		if (npcData.acupointJlDataList == null)
		{
			npcData.acupointJlDataList = new List<int>();
		}
		if (npcData.acupointDataList == null)
		{
			npcData.acupointDataList = new List<int>();
		}
		if (npcData.m_auxiliaryState == null)
		{
			npcData.m_auxiliaryState = new Dictionary<int, bool>();
		}
		foreach (int item in needDoJM)
		{
			if (npcData.acupointJlDataList.Contains(item))
			{
				continue;
			}
			Singleton<GDataManager>.Instance.m_collateralsDataDic.TryGetValue(item, out var value);
			if (value == null)
			{
				continue;
			}
			foreach (int item2 in value.acupointId.ToIntList(';'))
			{
				if (npcData.acupointDataList.Contains(item2))
				{
					continue;
				}
				Singleton<GDataManager>.Instance.m_acupointDataDic.TryGetValue(item2, out var value2);
				if (value2 != null)
				{
					npcData.acupointDataList.Add(item2);
					value2.auxiliary.ToIntList(';').ForEach(delegate(int sid)
					{
						npcData.m_auxiliaryState.TryAdd(sid, value: true);
					});
				}
			}
			npcData.acupointJlDataList.Add(item);
		}
	}

	private bool TryLevelUp()
	{
		if (hasLving)
		{
			return false;
		}
		int num = (m_hasPlayer ? playerData.attribute : m_npcData.attribute);
		if (num >= m_maxLv)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "当前版本仅开放至" + atData.name + "，更多精彩敬请期待后续版本", 0L);
			return false;
		}
		if (!m_hasPlayer && num >= playerData.attribute)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("PartnerLevelUpInValidTips"), 0L);
			return false;
		}
		if (!m_hasPlayer)
		{
			string[] array = atData.getItem.Split(";");
			List<int> needDoJM = new List<int>();
			int needXW = 0;
			for (int i = 0; i < array.Length; i++)
			{
				int num2 = int.Parse(array[i]);
				List<int> acupointJlDataList = m_npcData.acupointJlDataList;
				if (acupointJlDataList == null || !acupointJlDataList.Contains(num2))
				{
					needDoJM.Add(num2);
					needXW += Singleton<UIAcupointManager>.Instance.GetNPCMusclesOrVeinsChongHoleRemainXW(num2, m_npcData);
				}
			}
			if (needDoJM.Count > 0)
			{
				UIManager.Instance.ShowUI<UITip>().ShowTip("", Singleton<LanguageManager>.Instance.GetTextByKey("AutoChongHoleTip", needXW), delegate
				{
					if (ChangeHexagonXiuWeiNum(needXW))
					{
						AutoOpenJM(needDoJM, m_npcData);
						LevelUp();
					}
				}, null);
				return false;
			}
			LevelUp();
			return true;
		}
		LevelUp();
		return true;
	}

	private void LevelUp()
	{
		GameEventManager.Instance.isShowTip = true;
		hasLving = true;
		Singleton<PlayerDataManager>.Instance.ShowUICollect(SliderType.BrokenLens, m_hasPlayer ? 5f : 1f, delegate
		{
			if (m_hasPlayer)
			{
				Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeLv();
				Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeData(playerData);
			}
			else
			{
				Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeLv(m_npcData);
			}
			string text = "";
			foreach (string item in tipTanCShow)
			{
				text += item;
			}
			UITipContent uITipContent = UIManager.Instance.OpenUI<UITipContent>();
			if (uITipContent != null)
			{
				uITipContent.GetComponent<UITipContent>().SetContent(Singleton<LanguageManager>.Instance.GetTextByKey("TipContentTitleTuPoTxt"), text, delegate
				{
					hasLving = false;
					m_upButton.interactable = false;
					GameEventManager.Instance.isShowTip = false;
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "success" : "境界突破成功", 0L);
					int id = m_npcData?.attribute ?? playerData.attribute;
					atData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(id);
					m_nowLv = m_npcData?.attribute ?? playerData.attribute;
					EventSystem.Fire(EventName.UpDataJingLi);
					EventSystem.Fire(EventName.TaskFail, 0L);
					m_jingJieLv2.gameObject.SetActive(value: true);
					m_jingJieLv2.AnimationState.ClearTracks();
					m_jingJieLv2.AnimationState.SetAnimation(0, "effects", loop: false);
					StopCoroutine("FPAnmationDown");
					StartCoroutine("FPAnmationDown");
					StopCoroutine("FPLeftAnmation");
					StartCoroutine("FPLeftAnmation");
					Singleton<PlayerDataManager>.Instance.SetSkillZsData(playerData);
				});
			}
		});
	}

	private void UpdateXiuWeiCount()
	{
		long xiuWei = Singleton<GDataManager>.Instance.playerData.xiuWei;
		txt_xw.text = xiuWei.ToString();
	}

	private bool ChangeHexagonXiuWeiNum(int xiuwei)
	{
		if (Singleton<GDataManager>.Instance.playerData.xiuWei < xiuwei)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("key8");
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			return false;
		}
		Singleton<GDataManager>.Instance.playerData.xiuWei -= xiuwei;
		UpdateXiuWeiCount();
		return true;
	}
}
