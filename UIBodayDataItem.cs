using System.Collections.Generic;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIBodayDataItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Name")]
	private Text m_nameShow;

	[SerializeField]
	[BindField("Num")]
	private Text m_numShow;

	[SerializeField]
	[BindField("FineTuningName")]
	private Text m_fineTuningName;

	[SerializeField]
	[BindField("FineTuningNum")]
	private Text m_fineTuningNum;

	[SerializeField]
	[BindField("Left")]
	private Button m_buttonLeft;

	[SerializeField]
	[BindField("Right")]
	private Button m_buttonRight;

	[SerializeField]
	[BindField("FineTuningLeft")]
	private Button m_buttonFineTuningLeft;

	[SerializeField]
	[BindField("FineTuningRight")]
	private Button m_buttoFineTuningnRight;

	[SerializeField]
	[BindField("FineTuning")]
	private GameObject m_fineTuning;

	[SerializeField]
	[BindField("icon")]
	private ImageGroup m_icon;

	private int m_nowNum = 1;

	private int m_minNum = 1;

	private int m_maxNum = 10;

	private int m_fineTuningNumAdd = 5;

	private int m_fineTuningminNum = 1;

	private int m_fineTuningmaxNum = 10;

	private int m_fineTuningConstNum = 5;

	private CreateRoleAvatarData m_myData;

	private CommonAvatarData m_avatardata = new CommonAvatarData();

	private bool m_isFirstGoGame = true;

	private bool showAll;

	public string GetAvatarWord(int Index)
	{
		return WordManager.Singleton.GetWord(Index + 18);
	}

	public void SetData(CreateRoleAvatarData data, bool showAll = false)
	{
		if (data.m_style == 8 && data.m_sex == 2)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		int result = 0;
		if (data.m_imageName.ToCharArray().Length <= 2)
		{
			int.TryParse(data.m_imageName, out result);
			m_nowNum = result;
		}
		if (data.m_style == 11)
		{
			m_minNum = 0;
			if (!showAll)
			{
				m_nowNum = 0;
			}
			else
			{
				int.TryParse(data.m_imageName, out result);
				if (result == 0)
				{
					m_nowNum = 0;
				}
				else
				{
					int currModsCreatedFullLengthAvatarCount = Mod_Avatar.GetCurrModsCreatedFullLengthAvatarCount(data.m_sex);
					if (Mod_Avatar.IsModsCreatedFullLengthAvatar(data.m_sex, result))
					{
						m_nowNum = currModsCreatedFullLengthAvatarCount - result + 99 + 1;
					}
					else if (result <= 99)
					{
						m_nowNum = currModsCreatedFullLengthAvatarCount + result;
					}
					else
					{
						m_nowNum = 99 + currModsCreatedFullLengthAvatarCount + (1000 - result);
					}
				}
			}
		}
		this.showAll = showAll;
		m_myData = data;
		m_avatardata.m_sex = m_myData.m_sex;
		m_avatardata.m_bodyIndex = m_myData.m_style;
		m_icon.Set(data.m_style);
		m_numShow.text = m_nowNum.ToString();
		m_fineTuningName.text = Singleton<GDataManager>.Instance.GetlanguageDataByKey("CreateRole_12").text;
		m_fineTuningNumAdd = m_myData.m_offset;
		m_fineTuningNum.text = m_fineTuningNumAdd.ToString();
		if (!showAll && data.m_style == 1)
		{
			if (data.m_sex == 1)
			{
				m_maxNum = Singleton<GDataManager>.Instance.m_changeHairMale.Count;
				Singleton<GDataManager>.Instance.m_maleNowHairNum = 1;
			}
			else
			{
				m_maxNum = Singleton<GDataManager>.Instance.m_changeHairFeMale.Count;
				Singleton<GDataManager>.Instance.m_femMaleNowHairNum = 1;
			}
		}
		else if (!showAll && data.m_style == 2)
		{
			int num = 0;
			if (data.m_sex == 1)
			{
				foreach (KeyValuePair<int, List<int>> item in Singleton<GDataManager>.Instance.m_changeHairMale)
				{
					num++;
					if (num == Singleton<GDataManager>.Instance.m_maleNowHairNum)
					{
						m_maxNum = item.Value.Count;
						break;
					}
				}
			}
			else
			{
				foreach (KeyValuePair<int, List<int>> item2 in Singleton<GDataManager>.Instance.m_changeHairFeMale)
				{
					num++;
					if (num == Singleton<GDataManager>.Instance.m_femMaleNowHairNum)
					{
						m_maxNum = item2.Value.Count;
						break;
					}
				}
			}
		}
		else if (data.m_style == 11)
		{
			if (showAll)
			{
				m_maxNum = MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteNamesByTag(data.m_sex, data.m_style).Count;
			}
			else
			{
				m_maxNum = MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteCount(data.m_sex, data.m_style);
			}
		}
		else
		{
			m_maxNum = data.m_maxNum;
		}
		ChangeCommonAvatarData();
		m_buttonLeft.onClick.RemoveAllListeners();
		m_buttonLeft.onClick.AddListener(delegate
		{
			ButtonLeft();
		});
		ButtonExtension.Get(m_buttonLeft).RemoveAllPress().AddPress(OnPressLeft)
			.SetPressStep(0.1f);
		ButtonExtension.Get(m_buttonRight).RemoveAllPress().AddPress(OnPressRight)
			.SetPressStep(0.1f);
		m_buttonRight.onClick.RemoveAllListeners();
		m_buttonRight.onClick.AddListener(delegate
		{
			ButtonRight();
		});
		int style = data.m_style;
		if ((uint)(style - 3) <= 3u)
		{
			m_fineTuning.SetActive(value: true);
			m_buttonFineTuningLeft.onClick.RemoveAllListeners();
			m_buttonFineTuningLeft.onClick.AddListener(delegate
			{
				if (m_fineTuningNumAdd > m_fineTuningminNum)
				{
					m_fineTuningNumAdd--;
					m_fineTuningNum.text = m_fineTuningNumAdd.ToString();
					ChangeCommonAvatarData();
				}
			});
			m_buttoFineTuningnRight.onClick.RemoveAllListeners();
			m_buttoFineTuningnRight.onClick.AddListener(delegate
			{
				if (m_fineTuningNumAdd < m_fineTuningmaxNum)
				{
					m_fineTuningNumAdd++;
					m_fineTuningNum.text = m_fineTuningNumAdd.ToString();
					ChangeCommonAvatarData();
				}
			});
		}
		if (WordManager.Singleton.Open)
		{
			if (int.Parse(base.gameObject.name) > 8)
			{
				m_nameShow.text = WordManager.Singleton.GetWord(int.Parse(base.gameObject.name) + 17);
			}
			else
			{
				m_nameShow.text = WordManager.Singleton.GetWord(int.Parse(base.gameObject.name) + 18);
			}
		}
		else
		{
			m_nameShow.text = data.m_showName;
		}
	}

	private void ButtonLeft(int step = 1)
	{
		m_nowNum -= step;
		if (m_nowNum < m_minNum)
		{
			m_nowNum += m_maxNum - m_minNum + 1;
		}
		ChangeCommonAvatarItem();
		if (m_myData.m_style == 1)
		{
			EventSystem.Fire(EventName.UpDateBehindHair, m_myData.m_sex);
		}
	}

	private void OnPressLeft()
	{
		ButtonLeft(5);
	}

	private void ButtonRight(int step = 1)
	{
		m_nowNum += step;
		if (m_nowNum > m_maxNum)
		{
			m_nowNum -= m_maxNum - m_minNum + 1;
		}
		ChangeCommonAvatarItem();
		if (m_myData.m_style == 1)
		{
			EventSystem.Fire(EventName.UpDateBehindHair, m_myData.m_sex);
		}
	}

	private void OnPressRight()
	{
		ButtonRight(5);
	}

	public void SetOutData(int index)
	{
		string text = "";
		if (m_myData.m_sex == 1)
		{
			text = Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(m_myData.m_style, index);
			m_nowNum = Singleton<CreateRoleDataManager>.Instance.GetCreratRoleMaleIndexByKey(m_myData.m_style, text);
			if (m_myData.m_style == 1)
			{
				Singleton<GDataManager>.Instance.m_maleNowHairNum = m_nowNum;
			}
			else if (m_myData.m_style == 2)
			{
				int num = 0;
				foreach (KeyValuePair<int, List<int>> item in Singleton<GDataManager>.Instance.m_changeHairMale)
				{
					num++;
					if (num == Singleton<GDataManager>.Instance.m_maleNowHairNum)
					{
						m_maxNum = item.Value.Count;
						break;
					}
				}
			}
		}
		else
		{
			text = Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(m_myData.m_style, index);
			m_nowNum = Singleton<CreateRoleDataManager>.Instance.GetCreratRoleFeMaleIndexByKey(m_myData.m_style, text);
			if (m_myData.m_style == 1)
			{
				Singleton<GDataManager>.Instance.m_femMaleNowHairNum = m_nowNum;
			}
			else if (m_myData.m_style == 2)
			{
				int num2 = 0;
				foreach (KeyValuePair<int, List<int>> item2 in Singleton<GDataManager>.Instance.m_changeHairFeMale)
				{
					num2++;
					if (num2 == Singleton<GDataManager>.Instance.m_femMaleNowHairNum)
					{
						m_maxNum = item2.Value.Count;
						break;
					}
				}
			}
		}
		ChangeCommonAvatarItem();
	}

	public void SetNowIndex(int index)
	{
		m_nowNum = index;
		ChangeCommonAvatarItem();
	}

	public void InitFrontAvatarData(int index)
	{
		if (m_myData.m_style == 1)
		{
			if (m_myData.m_sex == 1)
			{
				m_maxNum = Singleton<GDataManager>.Instance.m_changeHairMale.Count;
				Singleton<GDataManager>.Instance.m_maleNowHairNum = index;
			}
			else
			{
				m_maxNum = Singleton<GDataManager>.Instance.m_changeHairFeMale.Count;
				Singleton<GDataManager>.Instance.m_femMaleNowHairNum = index;
			}
		}
	}

	public void InitHouAvatarData(int index)
	{
		if (m_myData.m_style != 2)
		{
			return;
		}
		int num = 0;
		if (m_myData.m_sex == 1)
		{
			foreach (KeyValuePair<int, List<int>> item in Singleton<GDataManager>.Instance.m_changeHairMale)
			{
				num++;
				if (num == Singleton<GDataManager>.Instance.m_maleNowHairNum)
				{
					m_maxNum = item.Value.Count;
					break;
				}
			}
			return;
		}
		foreach (KeyValuePair<int, List<int>> item2 in Singleton<GDataManager>.Instance.m_changeHairFeMale)
		{
			num++;
			if (num == Singleton<GDataManager>.Instance.m_femMaleNowHairNum)
			{
				m_maxNum = item2.Value.Count;
				break;
			}
		}
	}

	public void SetNowFontHair(int sex)
	{
		if (m_myData.m_style != 2)
		{
			return;
		}
		int num = 0;
		if (m_myData.m_sex == 1)
		{
			foreach (KeyValuePair<int, List<int>> item in Singleton<GDataManager>.Instance.m_changeHairMale)
			{
				num++;
				if (num == Singleton<GDataManager>.Instance.m_maleNowHairNum)
				{
					m_maxNum = item.Value.Count;
					break;
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, List<int>> item2 in Singleton<GDataManager>.Instance.m_changeHairFeMale)
			{
				num++;
				if (num == Singleton<GDataManager>.Instance.m_femMaleNowHairNum)
				{
					m_maxNum = item2.Value.Count;
					break;
				}
			}
		}
		m_nowNum = 1;
		ChangeCommonAvatarItem();
	}

	private void ChangeCommonAvatarItem()
	{
		m_numShow.text = m_nowNum.ToString();
		if (m_myData.m_style == 1)
		{
			if (m_myData.m_sex == 1)
			{
				Singleton<GDataManager>.Instance.m_maleNowHairNum = m_nowNum;
			}
			else
			{
				Singleton<GDataManager>.Instance.m_femMaleNowHairNum = m_nowNum;
			}
		}
		ChangeCommonAvatarData();
		m_fineTuningNumAdd = m_fineTuningConstNum;
		m_fineTuningNum.text = m_fineTuningNumAdd.ToString();
	}

	private void ChangeCommonAvatarData()
	{
		m_avatardata.m_fineTuningNum = m_fineTuningNumAdd;
		if (m_myData.m_sex == 1)
		{
			if (!showAll && m_myData.m_style == 1)
			{
				int num = 0;
				foreach (int key in Singleton<GDataManager>.Instance.m_changeHairMale.Keys)
				{
					num++;
					if (num == m_nowNum)
					{
						m_avatardata.m_imageName = (102000 + key).ToString();
						break;
					}
				}
			}
			else if (!showAll && m_myData.m_style == 2)
			{
				int num2 = 0;
				foreach (int key2 in Singleton<GDataManager>.Instance.m_changeHairMale.Keys)
				{
					num2++;
					if (num2 != Singleton<GDataManager>.Instance.m_maleNowHairNum)
					{
						continue;
					}
					num2 = 0;
					for (int i = 0; i < Singleton<GDataManager>.Instance.m_changeHairMale[key2].Count; i++)
					{
						num2++;
						if (m_nowNum == num2)
						{
							m_avatardata.m_imageName = (Singleton<GDataManager>.Instance.m_changeHairMale[key2][i] + 103000).ToString();
							break;
						}
					}
					break;
				}
			}
			else if (m_myData.m_style == 11)
			{
				List<string> list = ((!showAll) ? MonoSingleton<ModResManager>.Instance.GetRoleCanUseFullLengthAvatarNames(m_myData.m_sex) : MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteNamesByTag(m_myData.m_sex, 11));
				if (m_nowNum == 0 || list.Count == 0 || list.Count < m_nowNum)
				{
					m_avatardata.m_imageName = string.Empty;
				}
				else
				{
					m_avatardata.m_imageName = list[m_nowNum - 1];
				}
			}
			else
			{
				m_avatardata.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(m_myData.m_style, m_nowNum, !showAll);
			}
		}
		else if (!showAll && m_myData.m_style == 1)
		{
			int num3 = 0;
			foreach (int key3 in Singleton<GDataManager>.Instance.m_changeHairFeMale.Keys)
			{
				num3++;
				if (num3 == m_nowNum)
				{
					m_avatardata.m_imageName = (202000 + key3).ToString();
					break;
				}
			}
		}
		else if (!showAll && m_myData.m_style == 2)
		{
			int num4 = 0;
			foreach (int key4 in Singleton<GDataManager>.Instance.m_changeHairFeMale.Keys)
			{
				num4++;
				if (num4 != Singleton<GDataManager>.Instance.m_femMaleNowHairNum)
				{
					continue;
				}
				num4 = 0;
				for (int j = 0; j < Singleton<GDataManager>.Instance.m_changeHairFeMale[key4].Count; j++)
				{
					num4++;
					if (m_nowNum == num4)
					{
						m_avatardata.m_imageName = (Singleton<GDataManager>.Instance.m_changeHairFeMale[key4][j] + 203000).ToString();
						break;
					}
				}
				break;
			}
		}
		else if (m_myData.m_style == 11)
		{
			List<string> list2 = ((!showAll) ? MonoSingleton<ModResManager>.Instance.GetRoleCanUseFullLengthAvatarNames(m_myData.m_sex) : MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteNamesByTag(m_myData.m_sex, 11));
			if (m_nowNum == 0 || list2.Count == 0 || list2.Count < m_nowNum)
			{
				m_avatardata.m_imageName = string.Empty;
			}
			else
			{
				m_avatardata.m_imageName = list2[m_nowNum - 1];
			}
		}
		else
		{
			m_avatardata.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(m_myData.m_style, m_nowNum, !showAll);
		}
		m_avatardata.m_imageIndex = m_nowNum;
		if (!showAll && m_myData.m_style == 11)
		{
			m_avatardata.m_imageIndex = MonoSingleton<ModResManager>.Instance.GetRoleCanUseFullLengthAvatarIndex(m_myData.m_sex, m_avatardata.m_imageName);
		}
		EventSystem.Fire(EventName.OnAvatarDataChange, m_avatardata);
	}

	private void OnEnable()
	{
		EventSystem.Bind<CommonAvatarData>(EventName.OnAvatarDataChange, OnAvatarDataUpdate);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<CommonAvatarData>(EventName.OnAvatarDataChange, OnAvatarDataUpdate);
	}

	private void OnAvatarDataUpdate(CommonAvatarData m_avatardata_source)
	{
		if (m_avatardata_source.m_sex == m_avatardata.m_sex && m_avatardata_source.m_bodyIndex != 11 && m_avatardata.m_bodyIndex == 11)
		{
			m_avatardata.m_imageIndex = 1;
		}
	}

	public CreateRoleAvatarData GetCreateRoleAvatarData()
	{
		return m_myData;
	}

	public CommonAvatarData GetCommobAvatarData()
	{
		return m_avatardata;
	}

	public int GetIndex()
	{
		if (m_myData != null)
		{
			if (m_myData.m_style == 1)
			{
				int num = 0;
				int result = 1;
				if (m_myData.m_sex == 1)
				{
					foreach (int key in Singleton<GDataManager>.Instance.m_changeHairMale.Keys)
					{
						num++;
						if (num == m_nowNum)
						{
							result = key;
							break;
						}
					}
				}
				else
				{
					foreach (int key2 in Singleton<GDataManager>.Instance.m_changeHairFeMale.Keys)
					{
						num++;
						if (num == m_nowNum)
						{
							result = key2;
							break;
						}
					}
				}
				return result;
			}
			if (m_myData.m_style == 2)
			{
				int num2 = 0;
				int result2 = 1;
				if (m_myData.m_sex == 1)
				{
					foreach (int key3 in Singleton<GDataManager>.Instance.m_changeHairMale.Keys)
					{
						num2++;
						if (num2 != Singleton<GDataManager>.Instance.m_maleNowHairNum)
						{
							continue;
						}
						num2 = 0;
						for (int i = 0; i < Singleton<GDataManager>.Instance.m_changeHairMale[key3].Count; i++)
						{
							num2++;
							if (m_nowNum == num2)
							{
								result2 = Singleton<GDataManager>.Instance.m_changeHairMale[key3][i];
								break;
							}
						}
						break;
					}
				}
				else
				{
					foreach (int key4 in Singleton<GDataManager>.Instance.m_changeHairFeMale.Keys)
					{
						num2++;
						if (num2 != Singleton<GDataManager>.Instance.m_femMaleNowHairNum)
						{
							continue;
						}
						num2 = 0;
						for (int j = 0; j < Singleton<GDataManager>.Instance.m_changeHairFeMale[key4].Count; j++)
						{
							num2++;
							if (m_nowNum == num2)
							{
								result2 = Singleton<GDataManager>.Instance.m_changeHairFeMale[key4][j];
								break;
							}
						}
						break;
					}
				}
				return result2;
			}
			if (m_myData.m_style == 11)
			{
				return MonoSingleton<ModResManager>.Instance.GetRoleCanUseFullLengthAvatarIndex(m_myData.m_sex, m_avatardata.m_imageName);
			}
			return Singleton<CreateRoleDataManager>.Instance.GetCjImageByIndex(m_myData.m_style, m_nowNum, m_myData.m_sex);
		}
		return m_nowNum;
	}

	public int GetIndexOther()
	{
		if (m_myData != null && m_myData.m_style == 11)
		{
			return MonoSingleton<ModResManager>.Instance.GetRoleCanUseFullLengthAvatarIndex(m_myData.m_sex, m_avatardata.m_imageName);
		}
		return m_nowNum;
	}
}
