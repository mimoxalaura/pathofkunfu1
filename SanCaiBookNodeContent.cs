using System;
using System.Collections.Generic;
using System.Linq;
using Gamepad.GamepadEventSystem;
using GProject;
using UnityEngine;
using UnityEngine.UI;

public class SanCaiBookNodeContent : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Right/imgTitle/txtTitle")]
	private Text m_txtTitle;

	[SerializeField]
	[BindField("Right/DesBg/txtDes")]
	private Text m_txtDes;

	[SerializeField]
	[BindField("Right/BtnClick")]
	private Button m_btnClick;

	[SerializeField]
	[BindField("Right/MiJuanList")]
	private Transform m_miJuanListTrans;

	[SerializeField]
	[BindField("Left/barBg/txtNum")]
	private Text txtNum;

	public List<GameObject> m_leftAllObj;

	public List<GameObject> m_allBgObj;

	[SerializeField]
	[BindField("Left/barBg/slider")]
	private Image m_imgSlider;

	private bool m_hasPlayer;

	private NPCData m_npcData;

	private int m_mijuanType;

	private int m_mijuanNodeIndex;

	private int m_canZhangIndex;

	private float residueNum;

	private List<MiJuanData> m_allMiJuanCanZhangConfig;

	private List<MiJuanNewData> m_allMiJuanCaoWeiConfig;

	private List<int> allSanCaiBookData = new List<int>();

	private bool isSelect;

	public void InitUIData(int index, bool isPlayer, NPCData npcData, List<int> data)
	{
		if (m_allMiJuanCanZhangConfig == null)
		{
			m_allMiJuanCanZhangConfig = new List<MiJuanData>();
		}
		if (m_allMiJuanCaoWeiConfig == null)
		{
			m_allMiJuanCaoWeiConfig = new List<MiJuanNewData>();
		}
		m_mijuanNodeIndex = 0;
		m_canZhangIndex = 0;
		m_mijuanType = index;
		m_hasPlayer = isPlayer;
		m_npcData = npcData;
		allSanCaiBookData = data;
		ChangeState();
		SaveMiJuanNodeState();
		SetLeftContent();
		UpdateXuXingCount();
	}

	public bool SetSelectable()
	{
		if (isSelect)
		{
			isSelect = false;
			GameEventManager.Instance.CopySelectToList();
			Transform transform = m_leftAllObj[m_mijuanType - 1].transform.Find("NodeList");
			GameEventManager.Instance.SetSelectGameObject(transform.GetChild(m_mijuanNodeIndex).gameObject);
			return true;
		}
		return false;
	}

	public void OnFunc()
	{
		if (m_btnClick.gameObject.activeInHierarchy)
		{
			m_btnClick.onClick?.Invoke();
		}
	}

	private void UpdateXuXingCount()
	{
		float num = (m_hasPlayer ? Singleton<GDataManager>.Instance.playerData.WxNum : m_npcData.WxNum);
		residueNum = num - (float)(m_hasPlayer ? Singleton<GDataManager>.Instance.playerData.MiJuanWuXingZhi : m_npcData.MiJuanWuXingZhi);
		if (residueNum < 0f)
		{
			if (m_hasPlayer)
			{
				Singleton<GDataManager>.Instance.playerData.MiJuanWuXingZhi = 0;
			}
			else
			{
				m_npcData.MiJuanWuXingZhi = 0;
			}
			Dictionary<int, Dictionary<int, bool>> dictionary = (m_hasPlayer ? Singleton<GDataManager>.Instance.playerData.m_sanCaiBookPosLockState : m_npcData.m_sanCaiBookPosLockState);
			if (dictionary != null)
			{
				int i;
				for (i = 1; i <= 3; i++)
				{
					if (!dictionary.ContainsKey(i))
					{
						continue;
					}
					List<MiJuanNewData> list = Singleton<GDataManager>.Instance.m_miJuanDataNewDic.Values.Where((MiJuanNewData data) => data.type == i).ToList();
					for (int num2 = 0; num2 < list.Count; num2++)
					{
						if (dictionary[i].ContainsKey(num2) && dictionary[i][num2])
						{
							if (m_hasPlayer)
							{
								Singleton<GDataManager>.Instance.playerData.MiJuanWuXingZhi += list[num2].wxz;
							}
							else
							{
								m_npcData.MiJuanWuXingZhi += list[num2].wxz;
							}
						}
					}
				}
			}
			residueNum = num - (float)(m_hasPlayer ? Singleton<GDataManager>.Instance.playerData.MiJuanWuXingZhi : m_npcData.MiJuanWuXingZhi);
		}
		txtNum.text = (WordManager.Singleton.Open ? $"Remain:{residueNum}" : $"剩余悟性:{residueNum}");
		float fillAmount = (float)(m_hasPlayer ? Singleton<GDataManager>.Instance.playerData.MiJuanWuXingZhi : m_npcData.MiJuanWuXingZhi) / num;
		m_imgSlider.fillAmount = fillAmount;
	}

	private void ChangeState()
	{
		for (int i = 0; i < m_allBgObj.Count; i++)
		{
			m_allBgObj[i].SetActive(i + 1 == m_mijuanType);
		}
		for (int j = 0; j < m_leftAllObj.Count; j++)
		{
			m_leftAllObj[j].SetActive(j + 1 == m_mijuanType);
		}
	}

	private void SetLeftContent()
	{
		Transform transform = m_leftAllObj[m_mijuanType - 1].transform.Find("NodeList");
		m_allMiJuanCaoWeiConfig = GetAllMiJuanNewConfig();
		GetAllHasMiJuanData(m_allMiJuanCaoWeiConfig[m_mijuanNodeIndex].id);
		for (int i = 0; i < transform.childCount; i++)
		{
			int index = i;
			Transform child = transform.GetChild(i);
			bool flag = CheckMiJuanNodeState(index);
			bool flag2 = CheckNodeFitOutCanZhang(index) != 0;
			child.Find("State_1").gameObject.SetActive(!flag && !flag2);
			child.Find("State_2").gameObject.SetActive(flag && !flag2);
			child.Find("State_3").gameObject.SetActive(flag && flag2);
			child.Find("Tgl").GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
			child.Find("Tgl").GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					m_mijuanNodeIndex = index;
					GetAllHasMiJuanData(m_allMiJuanCaoWeiConfig[index].id);
					SetRightState(CheckMiJuanNodeState(index));
					SetToggleClick();
				}
			});
		}
		SetRightContent();
		SetRightState(CheckMiJuanNodeState(m_mijuanNodeIndex));
	}

	private void SetToggleClick()
	{
		if (m_mijuanNodeIndex != 0 && !CheckMiJuanNodeState(m_mijuanNodeIndex))
		{
			int index = ((m_mijuanNodeIndex - 1 >= 0) ? (m_mijuanNodeIndex - 1) : 0);
			bool num = CheckMiJuanNodeState(index);
			UpdateButtonState(unLock: false);
			if (num)
			{
				int num2 = Singleton<GDataManager>.Instance.m_miJuanCaoDataDic[m_allMiJuanCaoWeiConfig[m_mijuanNodeIndex].id].wxz;
				UITip uITip = UIManager.Instance.ShowUI<UITip>();
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("key4");
				string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("BookUnLockWuXinNumTipTxt");
				uITip.ShowTip(textByKey, string.Format(textByKey2, num2), delegate
				{
					if (residueNum < (float)num2)
					{
						UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("WuXingNumTipTxt"), 0L);
					}
					else
					{
						if (m_npcData == null)
						{
							Singleton<GDataManager>.Instance.playerData.MiJuanWuXingZhi += num2;
						}
						else
						{
							m_npcData.MiJuanWuXingZhi += num2;
						}
						CheckMiJuanNodeState(m_mijuanNodeIndex, isSetValue: true);
						UpdateXuXingCount();
						SetLeftContent();
					}
				}, null, hideCancelBtn: false, isUp: false, m_leftAllObj[m_mijuanType - 1].transform.Find("NodeList").GetChild(m_mijuanNodeIndex).gameObject, m_leftAllObj[m_mijuanType - 1].transform.Find("NodeList").GetChild(m_mijuanNodeIndex).gameObject);
			}
			else
			{
				string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("BookUnLockTipTxt");
				string arg = GetAllMiJuanNewConfig()[m_mijuanNodeIndex - 1].name;
				UIManager.Instance.ShowGetItemAddToList(null, string.Format(textByKey3, arg), 0L);
			}
		}
		else
		{
			isSelect = m_allMiJuanCanZhangConfig.Count > 0;
			if (m_allMiJuanCanZhangConfig.Count > 0)
			{
				GameEventManager.Instance.CopySelectToTempList();
			}
			SetRightContent();
		}
	}

	private void SetRightContent()
	{
		bool unLock = CheckMiJuanNodeState(m_mijuanNodeIndex);
		for (int i = 0; i < m_miJuanListTrans.childCount; i++)
		{
			int canZhangIndex = i;
			Transform child = m_miJuanListTrans.GetChild(i);
			child.gameObject.SetActive(value: false);
			if (i >= m_allMiJuanCanZhangConfig.Count)
			{
				continue;
			}
			child.gameObject.SetActive(value: true);
			Toggle component = child.GetComponent<Toggle>();
			child.GetComponent<ToggleItem>().SetText(m_allMiJuanCanZhangConfig[i].name);
			component.onValueChanged.RemoveAllListeners();
			component.onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					m_canZhangIndex = canZhangIndex;
					UpdateMiJuanCanZhangInfo(canZhangIndex);
					UpdateMiJuanCanZhangState(canZhangIndex);
					UpdateButtonState(unLock);
				}
			});
		}
		if (unLock && m_allMiJuanCanZhangConfig.Count > 0)
		{
			m_canZhangIndex = ((m_canZhangIndex <= m_allMiJuanCanZhangConfig.Count) ? m_canZhangIndex : 0);
			UpdateMiJuanCanZhangInfo(m_canZhangIndex);
			UpdateMiJuanCanZhangState(m_canZhangIndex);
		}
		if (isSelect)
		{
			GameEventManager.Instance.SetSelectGameObject(m_miJuanListTrans.GetChild(m_canZhangIndex).gameObject);
		}
		UpdateButtonState(unLock);
	}

	private void UpdateButtonState(bool unLock)
	{
		int fitOutID = CheckNodeFitOutCanZhang(m_mijuanNodeIndex);
		m_btnClick.gameObject.SetActive(unLock && m_allMiJuanCanZhangConfig.Count != 0);
		if (m_allMiJuanCanZhangConfig.Count != 0)
		{
			m_btnClick.GetComponent<ToggleItem>().SetTextShow(fitOutID == m_allMiJuanCanZhangConfig[m_canZhangIndex].id);
		}
		MyItemData itemData = null;
		if (m_allMiJuanCanZhangConfig.Count != 0)
		{
			itemData = GetItemData(m_allMiJuanCanZhangConfig[m_canZhangIndex].ItemID);
		}
		m_btnClick.onClick.RemoveAllListeners();
		m_btnClick.onClick.AddListener(delegate
		{
			if (m_allMiJuanCanZhangConfig[m_canZhangIndex].id == fitOutID)
			{
				if (itemData == null)
				{
					itemData = new MyItemData();
					itemData.itemId = m_allMiJuanCanZhangConfig[m_canZhangIndex].ItemID;
					itemData.count = 1;
					Singleton<GDataManager>.Instance.playerData.listMyItemData.Add(itemData);
				}
				else
				{
					itemData.count++;
				}
				CheckNodeFitOutCanZhang(m_mijuanNodeIndex, 0, isSetValue: true);
				SetLeftContent();
			}
			else
			{
				if (fitOutID == 0)
				{
					if (itemData != null)
					{
						itemData.count--;
						if (itemData.count <= 0)
						{
							Singleton<GDataManager>.Instance.playerData.listMyItemData.Remove(itemData);
						}
					}
				}
				else
				{
					MiJuanData miJuanData = m_allMiJuanCanZhangConfig.Find((MiJuanData value) => value.id.Equals(fitOutID));
					MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.GetMyItemData(miJuanData.ItemID);
					if (myItemData != null)
					{
						myItemData.count++;
					}
					else
					{
						myItemData = new MyItemData
						{
							itemId = miJuanData.ItemID,
							count = 1
						};
						Singleton<GDataManager>.Instance.playerData.listMyItemData.Add(myItemData);
					}
					if (itemData != null)
					{
						itemData.count--;
						if (itemData.count <= 0)
						{
							Singleton<GDataManager>.Instance.playerData.listMyItemData.Remove(itemData);
						}
					}
				}
				CheckNodeFitOutCanZhang(m_mijuanNodeIndex, m_allMiJuanCanZhangConfig[m_canZhangIndex].id, isSetValue: true);
				SetLeftContent();
			}
		});
	}

	private MyItemData GetItemData(int id)
	{
		return Singleton<GDataManager>.Instance.playerData.GetMyItemData(id);
	}

	private void SetRightState(bool isShow)
	{
		m_txtTitle.gameObject.SetActive(isShow && m_allMiJuanCanZhangConfig.Count != 0);
		m_txtDes.gameObject.SetActive(isShow && m_allMiJuanCanZhangConfig.Count != 0);
		m_miJuanListTrans.gameObject.SetActive(isShow && m_allMiJuanCanZhangConfig.Count != 0);
	}

	private void UpdateMiJuanCanZhangState(int index)
	{
		for (int i = 0; i < m_miJuanListTrans.childCount; i++)
		{
			m_miJuanListTrans.GetChild(i).GetComponent<Toggle>().isOn = index == i;
			m_miJuanListTrans.GetChild(i).GetComponent<ToggleItem>().SetTextShow(index == i);
		}
	}

	private void UpdateMiJuanCanZhangInfo(int canZhangIndex)
	{
		m_txtTitle.text = m_allMiJuanCanZhangConfig[canZhangIndex].name;
		m_txtDes.text = m_allMiJuanCanZhangConfig[canZhangIndex].textEffect;
	}

	private void SaveMiJuanNodeState()
	{
		Transform transform = m_leftAllObj[m_mijuanType - 1].transform.Find("NodeList");
		Dictionary<int, Dictionary<int, bool>> dictionary = (m_hasPlayer ? Singleton<GDataManager>.Instance.playerData.m_sanCaiBookPosLockState : m_npcData.m_sanCaiBookPosLockState);
		Dictionary<int, bool> value;
		bool flag = dictionary.TryGetValue(m_mijuanType, out value);
		Dictionary<int, bool> dictionary2 = new Dictionary<int, bool>();
		for (int i = 0; i < transform.childCount; i++)
		{
			if (flag)
			{
				if (!value.ContainsKey(i))
				{
					value.TryAdd(i, i == 0);
				}
			}
			else
			{
				dictionary2.TryAdd(i, i == 0);
			}
		}
		dictionary.TryAdd(m_mijuanType, dictionary2);
	}

	private bool CheckMiJuanNodeState(int index, bool isSetValue = false)
	{
		Dictionary<int, bool> value;
		bool flag = (m_hasPlayer ? Singleton<GDataManager>.Instance.playerData.m_sanCaiBookPosLockState : m_npcData.m_sanCaiBookPosLockState).TryGetValue(m_mijuanType, out value);
		bool result = false;
		if (flag && value.TryGetValue(index, out var value2))
		{
			result = value2;
		}
		if (isSetValue && flag && value.ContainsKey(index))
		{
			value[index] = true;
		}
		return result;
	}

	private int CheckNodeFitOutCanZhang(int index, int canZhangID = 0, bool isSetValue = false)
	{
		Dictionary<int, Dictionary<int, int>> dictionary = (m_hasPlayer ? Singleton<GDataManager>.Instance.playerData.m_sanCaiBookData : m_npcData.m_sanCaiBookData);
		Dictionary<int, int> value;
		bool flag = dictionary.TryGetValue(m_mijuanType, out value);
		int result = 0;
		if (flag && value.TryGetValue(index, out var value2))
		{
			result = value2;
		}
		if (isSetValue)
		{
			if (flag)
			{
				if (value.ContainsKey(index))
				{
					value[index] = canZhangID;
				}
				else
				{
					value.TryAdd(index, canZhangID);
				}
			}
			else
			{
				Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
				dictionary2.TryAdd(index, canZhangID);
				dictionary.TryAdd(m_mijuanType, dictionary2);
			}
		}
		return result;
	}

	private List<MiJuanNewData> GetAllMiJuanNewConfig()
	{
		return Singleton<GDataManager>.Instance.m_miJuanDataNewDic.Values.ToList().FindAll((MiJuanNewData config) => config.type == m_mijuanType);
	}

	private void GetAllHasMiJuanData(int miJuanID)
	{
		m_allMiJuanCanZhangConfig.Clear();
		List<MiJuanData> list = Singleton<GDataManager>.Instance.m_miJuanDataDic.Values.ToList().FindAll((MiJuanData data) => Convert.ToInt32(data.type) == miJuanID);
		for (int num = 0; num < list.Count; num++)
		{
			if (allSanCaiBookData.Contains(list[num].id))
			{
				m_allMiJuanCanZhangConfig.Add(list[num]);
			}
		}
	}
}
