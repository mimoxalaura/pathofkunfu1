using System.Collections.Generic;
using System.Linq;
using IEvent;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

public class UIZzReset : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("tran")]
	private Transform m_zzTran;

	[SerializeField]
	[BindField("tran/item")]
	private GameObject m_zzItem;

	[SerializeField]
	[BindField("CzBtn")]
	private Button m_zzCzBtn;

	[SerializeField]
	[BindField("HelpBtn1")]
	private CommonTips m_helpBtn1;

	[SerializeField]
	[BindField("zzNum")]
	private Text txtZzNum;

	private bool m_isRefreshZz;

	private List<GameObject> zzObjList = new List<GameObject>();

	private List<int> zzLockIndex = new List<int>();

	private Dictionary<int, float> zzLockIndexNum = new Dictionary<int, float>();

	private Dictionary<int, string> zzLockIndexChengWei = new Dictionary<int, string>();

	private Dictionary<int, string> zzLockIndexColor = new Dictionary<int, string>();

	private int zzAddCount;

	private Dictionary<int, int> zzAddNumList = new Dictionary<int, int>();

	private List<float> m_zzNowNum = new List<float>();

	private List<string> m_zzNowData = new List<string>();

	private List<string> m_chengWeiNowData = new List<string>();

	private List<string> m_colorNowData = new List<string>();

	private List<string> m_zzTips = new List<string>();

	private string m_suijiStr = "";

	private string m_gaiLiStr = "";

	private string m_chengWeiStr = "";

	private string m_colorStr = "";

	private float m_allZiZhiNum;

	private float m_minZiZhiNum;

	private float m_maxZiZhiNum;

	private IWuXue_Zz defaultZZ;

	private int minNum;

	private int maxNum;

	private int totalNum;

	private List<string> randomList = new List<string>();

	private List<string> nameDataList = new List<string>();

	private List<string> colorList = new List<string>();

	private List<int> probabilityList = new List<int>();

	private List<int> hightQualityIndex = new List<int>();

	private List<int> zzNumList = new List<int>();

	private Dictionary<int, bool> zzLockStateList = new Dictionary<int, bool>();

	public int GetAddCount()
	{
		return zzAddCount;
	}

	public bool Confirm(IWuXue_Zz wuXue_Zz = null)
	{
		if (wuXue_Zz == null)
		{
			wuXue_Zz = Singleton<GDataManager>.Instance.playerData ?? Singleton<CreateRoleDataManager>.Instance.CreateRolePlayer;
		}
		if (wuXue_Zz == null)
		{
			return false;
		}
		if (zzAddCount > 0)
		{
			if (WordManager.Singleton.Open)
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.GetWord(634), 0L);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("ZZMaxNumTipTxt"), 0L);
			}
			return false;
		}
		List<AptitudeData> list = Singleton<GDataManager>.Instance.dicAptitudeData.Values.ToList();
		wuXue_Zz.m_aptitudeNameData = new List<string>();
		wuXue_Zz.m_aptitudeData = new List<float>();
		wuXue_Zz.m_chengWeiNowData = new List<string>();
		wuXue_Zz.m_colorNowData = new List<string>();
		for (int i = 0; i < zzNumList.Count; i++)
		{
			List<int> list2 = randomList[0].ToIntList();
			List<int> list3 = randomList[1].ToIntList();
			if (zzNumList[i] >= list2[0] && zzNumList[i] <= list2[1])
			{
				wuXue_Zz.m_chengWeiNowData.Add(nameDataList[0]);
				wuXue_Zz.m_colorNowData.Add(colorList[0]);
			}
			else if (zzNumList[i] >= list3[0] && zzNumList[i] <= list3[1])
			{
				wuXue_Zz.m_chengWeiNowData.Add(nameDataList[1]);
				wuXue_Zz.m_colorNowData.Add(colorList[1]);
			}
			else
			{
				wuXue_Zz.m_chengWeiNowData.Add("0");
				wuXue_Zz.m_colorNowData.Add("0");
			}
			wuXue_Zz.m_aptitudeNameData.Add(list[i].name);
			wuXue_Zz.m_aptitudeData.Add((float)zzNumList[i] / 10f);
		}
		return true;
	}

	public void SetDefaultZZ(IWuXue_Zz wuXue_Zz)
	{
		defaultZZ = wuXue_Zz;
	}

	private void Awake()
	{
	}

	private void Start()
	{
		InitUiData();
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.m_content = "资质影响相应武学的伤害或者效果。";
		m_helpBtn1.GetComponent<CommonTips>().SetUiData(tipsShowContect);
	}

	private void InitUiData()
	{
		InitZzData(isStart: true);
		m_zzCzBtn.onClick.AddListener(delegate
		{
			defaultZZ = null;
			InitZzData();
		});
	}

	private void InitZzData(bool isStart = false)
	{
		InitZzInfoData(isStart);
	}

	private void InitZzInfoData(bool isFirst = true)
	{
		List<AptitudeData> list = Singleton<GDataManager>.Instance.dicAptitudeData.Values.ToList();
		hightQualityIndex.Clear();
		if (isFirst)
		{
			zzNumList.Clear();
			colorList.Clear();
			randomList.Clear();
			nameDataList.Clear();
			probabilityList.Clear();
			minNum = list[0].min;
			maxNum = list[0].dmax;
			totalNum = list[0].max;
			colorList = list[0].color.ToStringList(';');
			randomList = list[0].suiji.ToStringList(';');
			if (WordManager.Singleton.Open)
			{
				nameDataList = list[0].chengWei2.ToStringList(';');
			}
			else
			{
				nameDataList = list[0].chengWei.ToStringList(';');
			}
			probabilityList = list[0].gaiLi.ToIntList(';');
		}
		zzAddCount = 0;
		if (defaultZZ != null)
		{
			zzAddCount = totalNum;
			foreach (float aptitudeDatum in defaultZZ.m_aptitudeData)
			{
				zzAddCount -= Mathf.RoundToInt(aptitudeDatum * 10f);
			}
		}
		else if (isFirst)
		{
			zzAddCount = totalNum;
			foreach (AptitudeData item in list)
			{
				_ = item;
				zzAddCount -= 10;
			}
		}
		UpdateZzMaxCount();
		SetZzInfoData(list, isFirst);
	}

	private void SetZzInfoData(List<AptitudeData> aptitudeDataList, bool isFirst = true)
	{
		for (int i = 0; i < aptitudeDataList.Count; i++)
		{
			if (defaultZZ != null)
			{
				zzNumList.Add(Mathf.RoundToInt(defaultZZ.m_aptitudeData[i] * 10f));
				zzLockStateList.Add(i, value: false);
			}
			else if (isFirst)
			{
				zzNumList.Add(10);
				zzLockStateList.Add(i, value: false);
			}
			else if (!zzLockStateList[i])
			{
				zzNumList[i] = minNum;
			}
		}
		if (!isFirst && defaultZZ == null)
		{
			for (int j = 0; j < probabilityList.Count; j++)
			{
				List<int> list = randomList[j].ToIntList();
				if (j < 2)
				{
					int num = 0;
					while (true)
					{
						int num2 = Random.Range(0, zzNumList.Count);
						if (!zzLockStateList[num2] && zzNumList[num2] <= minNum)
						{
							if (Random.Range(0, 100) <= probabilityList[j])
							{
								hightQualityIndex.Add(num2);
								zzNumList[num2] = Random.Range(list[0], list[1] + 1);
								break;
							}
						}
						else
						{
							num++;
							if (num >= 100)
							{
								break;
							}
						}
					}
					continue;
				}
				for (int k = 0; k < zzNumList.Count; k++)
				{
					if (!zzLockStateList[k] && zzNumList[k] <= minNum)
					{
						int value = Random.Range(list[0], list[1] + 1);
						zzNumList[k] = value;
					}
				}
			}
			bool flag = false;
			int num3 = 0;
			int num4 = zzNumList.Sum();
			while ((float)Mathf.Abs(totalNum - num4) > 0.1f)
			{
				int num5 = ((totalNum > num4) ? 1 : (-1));
				for (int l = 0; l < zzNumList.Count; l++)
				{
					if (!zzLockStateList[l] && !hightQualityIndex.Contains(l))
					{
						if (zzNumList[l] + num5 >= minNum && zzNumList[l] + num5 <= maxNum)
						{
							num4 += num5;
							zzNumList[l] += num5;
						}
						if ((float)Mathf.Abs(totalNum - num4) < 0.1f)
						{
							flag = true;
							break;
						}
					}
				}
				num3++;
				if (flag || num3 >= 1000)
				{
					break;
				}
			}
		}
		m_zzTran.SimplePool(zzNumList.Count, delegate(Transform item, int index)
		{
			int nowIndex = index;
			item.name = nowIndex.ToString();
			Text tip = item.transform.FindChildByName("Info/LeftItem/tip").GetComponent<Text>();
			Text num6 = item.transform.FindChildByName("Info/RightItem/num").GetComponent<Text>();
			Transform lockItem = item.FindChildByName("unlock/lock");
			Transform com = item.transform.FindChildByName("Info/LeftItem/Left");
			Transform com2 = item.transform.FindChildByName("Info/RightItem/Right");
			Button component = item.transform.FindChildByName("BtnClick").GetComponent<Button>();
			lockItem.gameObject.SetActive(zzLockStateList[nowIndex]);
			if (WordManager.Singleton.Open)
			{
				UpdateZzAddNumTxt(index, WordManager.Singleton.GetWord(index + 40), tip, num6);
			}
			else
			{
				UpdateZzAddNumTxt(index, aptitudeDataList[index].name, tip, num6);
			}
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(delegate
			{
				int result = 0;
				zzLockStateList.Values.ForEach(delegate(bool d)
				{
					if (d)
					{
						result++;
					}
				});
				if (result >= 2)
				{
					if (zzLockStateList[nowIndex])
					{
						zzLockStateList[nowIndex] = false;
						lockItem.gameObject.SetActive(value: false);
					}
					else
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "同时至多可锁定两项资质。", 0L);
					}
				}
				else if (zzLockStateList[nowIndex])
				{
					zzLockStateList[nowIndex] = false;
					lockItem.gameObject.SetActive(value: false);
				}
				else
				{
					zzLockStateList[nowIndex] = true;
					lockItem.gameObject.SetActive(value: true);
				}
			});
			ButtonExtension.Get(com2).RemoveAllListener().AddClick(delegate
			{
				UpdateZzNumEvent(nowIndex);
				UpdateZzAddNumTxt(index, aptitudeDataList[nowIndex].name, tip, num6);
			})
				.AddPress(delegate
				{
					UpdateZzNumEvent(nowIndex);
					UpdateZzAddNumTxt(index, aptitudeDataList[nowIndex].name, tip, num6);
				});
			ButtonExtension.Get(com).RemoveAllListener().AddClick(delegate
			{
				UpdateZzNumEvent(nowIndex, isAdd: false);
				UpdateZzAddNumTxt(index, aptitudeDataList[nowIndex].name, tip, num6);
			})
				.AddPress(delegate
				{
					UpdateZzNumEvent(nowIndex, isAdd: false);
					UpdateZzAddNumTxt(index, aptitudeDataList[nowIndex].name, tip, num6);
				});
		});
	}

	private void UpdateZzNumEvent(int index, bool isAdd = true)
	{
		if (zzLockStateList[index])
		{
			return;
		}
		if (isAdd)
		{
			if (zzAddCount <= 0 || zzNumList[index] + 1 > maxNum)
			{
				return;
			}
			zzNumList[index]++;
			zzAddCount--;
		}
		else
		{
			if (zzNumList[index] - 1 < minNum)
			{
				return;
			}
			zzNumList[index]--;
			zzAddCount++;
		}
		UpdateZzMaxCount();
	}

	private void UpdateZzMaxCount()
	{
		txtZzNum.text = $"{(float)zzAddCount / 10f}";
	}

	private void UpdateZzAddNumTxt(int index, string tipTxt, Text tip, Text num)
	{
		int num2 = zzNumList[index];
		int index2 = 2;
		for (int i = 0; i < randomList.Count; i++)
		{
			List<int> list = randomList[i].ToIntList();
			if (num2 >= list[0] && num2 <= list[1])
			{
				index2 = i;
				break;
			}
		}
		string text = colorList[index2];
		string arg = nameDataList[index2];
		num.text = $"{(float)num2 / 10f}";
		if (WordManager.Singleton.Open)
		{
			tip.text = WordManager.Singleton.GetWord(index + 40);
		}
		else
		{
			tip.text = tipTxt;
		}
		if (!int.TryParse(text, out var _))
		{
			tip.text = "<color=" + text + ">" + tip.text + "</color>";
			num.text = $"<color={text}>{(float)num2 / 10f}({arg})</color>";
		}
	}

	private void SetSuiJiData(bool isStart = false)
	{
		if (string.IsNullOrEmpty(m_suijiStr) || string.IsNullOrEmpty(m_gaiLiStr))
		{
			return;
		}
		List<string> list = new List<string>();
		list = list.GetNumList(m_suijiStr, ';');
		List<int> list2 = new List<int>();
		list2 = list2.GetNumList(m_gaiLiStr, ';');
		List<string> list3 = new List<string>();
		list3 = list3.GetNumList(m_chengWeiStr, ';');
		List<string> list4 = new List<string>();
		list4 = list4.GetNumList(m_colorStr, ';');
		List<int> list5 = new List<int>();
		List<bool> list6 = new List<bool>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = 0;
		int num2 = 0;
		if (list.Count > 1)
		{
			List<int> numList = new List<int>().GetNumList(list[list.Count - 1], ',');
			num = numList[0];
			num2 = numList[1];
			for (int i = 0; i < m_zzNowNum.Count; i++)
			{
				list5.Add(num);
			}
		}
		int num3 = 0;
		for (int j = 0; j < list.Count; j++)
		{
			list6.Add(item: false);
			if (j == list.Count - 1)
			{
				continue;
			}
			int num4 = Random.Range(0, 100);
			List<int> list7 = new List<int>();
			list7 = list7.GetNumList(list[j], ',');
			if (list7.Count < 2)
			{
				continue;
			}
			list6[j] = ((num4 <= list2[j]) ? true : false);
			if (!list6[j])
			{
				continue;
			}
			do
			{
				int num5 = Random.Range(0, m_zzNowNum.Count);
				if (list5[num5] == num)
				{
					list5[num5] = list7[0];
					dictionary[num5] = j;
					break;
				}
				num3++;
			}
			while (num3 < 1000);
		}
		for (int k = 0; k < list5.Count; k++)
		{
			if (list5[k] == num)
			{
				float value = (float)Random.Range(num, num2) * 0.1f;
				m_zzNowNum[k] = value;
				m_chengWeiNowData[k] = "0";
				m_colorNowData[k] = "0";
			}
			else if (dictionary.ContainsKey(k))
			{
				for (int l = 0; l < list2.Count; l++)
				{
					if (dictionary[k] == l)
					{
						List<int> list8 = new List<int>();
						list8 = list8.GetNumList(list[l], ',');
						if (list8.Count >= 2)
						{
							float value2 = (float)Random.Range(list8[0], list8[1] + 1) * 0.1f;
							m_zzNowNum[k] = value2;
							m_chengWeiNowData[k] = list3[l];
							m_colorNowData[k] = list4[l];
							break;
						}
					}
				}
			}
			else
			{
				float value3 = (float)Random.Range(num, num2) * 0.1f;
				m_zzNowNum[k] = value3;
				m_chengWeiNowData[k] = "0";
				m_colorNowData[k] = "0";
			}
		}
		float num6 = (float)num * 0.1f;
		float num7 = (float)(num2 - 1) * 0.1f;
		float num8 = 0f;
		for (int m = 0; m < m_zzNowNum.Count; m++)
		{
			num8 += m_zzNowNum[m];
		}
		int num9 = 0;
		num3 = 0;
		while (Mathf.Abs(m_allZiZhiNum - num8) > 0.1f)
		{
			float num10 = ((m_allZiZhiNum > num8) ? 0.1f : (-0.1f));
			for (int n = 0; n < m_zzNowNum.Count; n++)
			{
				if (m_zzNowNum[n] > num6 && m_zzNowNum[n] < num7)
				{
					m_zzNowNum[n] += num10;
					num8 += num10;
					if (Mathf.Abs(m_allZiZhiNum - num8) < 0.1f)
					{
						num9 = 1;
						break;
					}
				}
			}
			if (num9 == 1)
			{
				break;
			}
			num3++;
			if (num3 >= 1000)
			{
				break;
			}
		}
		for (int num11 = 0; num11 < m_zzNowNum.Count; num11++)
		{
			m_zzNowNum[num11] = NumTool.GetFloatNum(m_zzNowNum[num11], 1);
		}
		num8 = 0f;
		for (int num12 = 0; num12 < m_zzNowNum.Count; num12++)
		{
			m_zzNowNum[num12] = NumTool.GetFloatNum(m_zzNowNum[num12], 1);
			num8 += m_zzNowNum[num12];
		}
		if (m_allZiZhiNum != num8)
		{
			float num13 = ((m_allZiZhiNum > num8) ? 0.1f : (-0.1f));
			for (int num14 = 0; num14 < m_zzNowNum.Count; num14++)
			{
				if (m_zzNowNum[num14] >= num6 && m_zzNowNum[num14] < num7 && m_zzNowNum[num14] > m_minZiZhiNum)
				{
					m_zzNowNum[num14] += num13;
					break;
				}
			}
		}
		if (isStart)
		{
			for (int num15 = 0; num15 < m_zzNowNum.Count; num15++)
			{
				m_zzNowNum[num15] = 1f;
				m_chengWeiNowData[num15] = "0";
				m_colorNowData[num15] = "0";
			}
		}
		else
		{
			for (int num16 = 0; num16 < m_zzNowNum.Count; num16++)
			{
				if (zzLockIndex.Contains(num16))
				{
					m_zzNowNum[num16] = zzLockIndexNum[num16];
					m_chengWeiNowData[num16] = zzLockIndexChengWei[num16];
					m_colorNowData[num16] = zzLockIndexColor[num16];
				}
			}
		}
		Transform transNg = null;
		Transform transQg = null;
		zzObjList.Clear();
		m_zzTran.SimplePool(m_zzNowNum.Count, delegate(Transform item, int index)
		{
			zzObjList.Add(item.gameObject);
			Text component = item.transform.FindChildByName("Info/LeftItem/tip").GetComponent<Text>();
			item.name = index.ToString();
			Text component2 = item.transform.FindChildByName("Info/RightItem/num").GetComponent<Text>();
			if (zzLockIndex.Contains(index))
			{
				item.FindChildByName("unlock/lock").gameObject.SetActive(value: true);
			}
			Transform com = item.transform.FindChildByName("Info/LeftItem/Left");
			Transform com2 = item.transform.FindChildByName("Info/RightItem/Right");
			Button component3 = item.GetComponent<Button>();
			int nowIndex = index;
			component3.onClick.RemoveAllListeners();
			component3.onClick.AddListener(delegate
			{
				ShowLockIsShow(nowIndex);
			});
			if ((bool)component && (bool)component2 && m_zzNowData.Count > index && m_zzNowNum.Count > index && m_chengWeiNowData.Count > index)
			{
				_ = m_colorNowData.Count;
				_ = index;
			}
			item.gameObject.SetActive(value: true);
			if (component.text == "内功" || component.text == "Heavy Blade")
			{
				transNg = item;
			}
			if (component.text == "轻功" || component.text == "Lightness Skill")
			{
				transQg = item;
			}
			ButtonExtension.Get(com2).RemoveAllListener().AddClick(delegate
			{
				ZzAddAction(isAdd: true);
			})
				.AddPress(delegate
				{
					ZzAddAction(isAdd: true);
				});
			ButtonExtension.Get(com).RemoveAllListener().AddClick(delegate
			{
				ZzAddAction(isAdd: false);
			})
				.AddPress(delegate
				{
					ZzAddAction(isAdd: false);
				});
			void ZzAddAction(bool isAdd)
			{
				if (!zzLockIndex.Contains(index))
				{
					if (isAdd)
					{
						if (zzAddCount >= 0)
						{
							return;
						}
					}
					else if (zzAddCount <= 0)
					{
						return;
					}
					UpdateZzMaxCount();
				}
			}
		});
	}

	private void ShowLockIsShow(int index)
	{
		if (zzLockIndex.Count >= 2)
		{
			if (zzLockIndex.Contains(index))
			{
				zzLockIndex.Remove(index);
				zzObjList[index].transform.FindChildByName("unlock/lock").gameObject.SetActive(value: false);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "同时至多可锁定两项资质。", 0L);
			}
			return;
		}
		if (zzLockIndex.Contains(index))
		{
			zzLockIndex.Remove(index);
			zzObjList[index].transform.FindChildByName("unlock/lock").gameObject.SetActive(value: false);
			return;
		}
		zzLockIndex.Add(index);
		zzObjList[index].transform.FindChildByName("unlock/lock").gameObject.SetActive(value: true);
		zzLockIndexNum[index] = m_zzNowNum[index];
		zzLockIndexChengWei[index] = m_chengWeiNowData[index];
		zzLockIndexColor[index] = m_colorNowData[index];
		if (m_chengWeiNowData[index].Contains("天才") || m_chengWeiNowData[index].Contains("Peerless"))
		{
			m_isRefreshZz = false;
		}
	}

	public void OnGjPointerEnter(CommonTips tipWin)
	{
		int result = 0;
		int.TryParse(tipWin.transform.parent.transform.name, out result);
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.m_title = "";
		tipsShowContect.m_content = ((m_zzTips.Count > result) ? m_zzTips[result] : "");
		tipWin.SetUiData(tipsShowContect).ShowTip();
	}

	public void OnGjPointerExit(int index)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isShow = false;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}
}
