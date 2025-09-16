using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gamepad.GamepadEventSystem;
using IEvent;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UICreateRole : ViewMonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	public InputField[] inputFields;

	public Toggle[] toggles;

	public GameObject m_bodayDataItem;

	public Transform m_bodayDataParent;

	public GameObject m_bodayDataFemaleItem;

	public Transform m_bodayDataFemaleParent;

	public Toggle m_maleToggle;

	public Toggle m_femaleToggle;

	private Transform _transform;

	private GameObject _gameObject;

	private int sex = 1;

	private int m_savaAvatarNum = 128;

	private List<GameObject> m_allBodyObjList = new List<GameObject>();

	private List<GameObject> m_allBodyFemaleObjList = new List<GameObject>();

	public CommonAvatar m_commonAvatarMale;

	public CommonAvatar m_commonAvatarFemale;

	public GameObject m_commonAvatarMaleTran;

	public GameObject m_commonAvatarFemaleTran;

	public Button m_savaDataBtn;

	public Button m_outDataBtn;

	public GameObject m_savaDataWin;

	public Button m_savaDataWinNoBtn;

	public Button m_savaDataWinYesBtn;

	public InputField m_savaInputField;

	public GameObject m_outDataWin;

	public GameObject m_outDataWinTip;

	public Button m_outDataWinNoBtn;

	public Button m_outDataWinDelBtn;

	public Button m_outDataWinYesBtn;

	private List<OutDataWinItem> m_outDataWinItemList = new List<OutDataWinItem>();

	public Button m_addFineTuningLeft;

	public Button m_addFineTuningRight;

	public Text m_addFineTuningNum;

	public GameObject m_outDataWinItem;

	public Transform m_outDataWinItemParent;

	public Button m_backButton;

	public Button m_bodyDataRangeBtn;

	private List<string> m_localAllData;

	private string m_localAllName = "CreateRoleAvatarData";

	private bool m_loadData;

	private string[] localAllDataTips = new string[16]
	{
		"dataName:", "protagonist:", "npcId:", "sex:", "Face:", "FrontHair:", "BehindHair:", "Eyes:", "Eyebrow:", "Nose:",
		"Mouth:", "FaceDecoration:", "Beard:", "Clothes:", "Mask:", "FullLength:"
	};

	private string[] m_myTips1 = new string[9] { "新角色", "输入的模组名称不能为空", "该模组名称已经存在", "模组保存成功", "数据还没有准备好", "模组存储数量已达上线", "模组删除成功", "没有可读取的模组数据", "模组数据导出成功" };

	private string[] m_myTips = new string[9] { "新角色", "输入的模组名称不能为空", "该模组名称已经存在", "模组保存成功", "数据还没有准备好", "模组存储数量已达上线", "模组删除成功", "没有可读取的模组数据", "模组数据导出成功" };

	private string[] m_myTips2 = new string[9] { "New character", "Mod name cannot be empty", "Mod name already exists", "Mod saved successfully", "Data not ready", "Mod storage limit reached", "Mod deleted successfully", "No mod data available", "Mod data exported successfully" };

	private (string, string) _name;

	private void Awake()
	{
		m_myTips = (WordManager.Singleton.Open ? m_myTips2 : m_myTips1);
		_transform = base.transform;
		_gameObject = base.gameObject;
		Application.runInBackground = true;
		Screen.sleepTimeout = -1;
		m_commonAvatarMale.CanChangeAvatar(can: true);
		m_commonAvatarMale.SetAvataSex(1);
		m_commonAvatarMale.gameObject.GetComponent<RoleEyesAnmation>().SetAvataSex(1);
		m_commonAvatarMale.SetAvatarAnmation();
		m_commonAvatarFemale.CanChangeAvatar(can: true);
		m_commonAvatarFemale.SetAvataSex(2);
		m_commonAvatarFemale.gameObject.GetComponent<RoleEyesAnmation>().SetAvataSex(2);
		m_commonAvatarFemale.SetAvatarAnmation();
		AddLocalJsonData();
		EventSystem.Bind<int>(EventName.UpDateBehindHair, UpdateBehindHairZ);
	}

	private void UpdateBehindHairZ(int sex)
	{
		if (sex == 1)
		{
			for (int i = 0; i < m_allBodyObjList.Count; i++)
			{
				if (i == 2)
				{
					UIBodayDataItem component = m_allBodyObjList[i].GetComponent<UIBodayDataItem>();
					if ((bool)component)
					{
						component.SetNowFontHair(sex);
					}
				}
			}
			return;
		}
		for (int j = 0; j < m_allBodyFemaleObjList.Count; j++)
		{
			if (j == 2)
			{
				UIBodayDataItem component2 = m_allBodyFemaleObjList[j].GetComponent<UIBodayDataItem>();
				if ((bool)component2)
				{
					component2.SetNowFontHair(sex);
				}
			}
		}
	}

	private void AddLocalJsonData()
	{
		CreaterLocalData(m_localAllName).Forget();
	}

	private async UniTask CreaterLocalData(string name)
	{
		await Singleton<GameLocalDataManager>.Instance.CreaterLocalData(name);
		string[] jsonByName = Singleton<GameLocalDataManager>.Instance.GetJsonByName(name);
		if (jsonByName != null && jsonByName.Length != 0)
		{
			string[] collection = jsonByName[0].Split(',');
			m_localAllData = new List<string>(collection);
		}
		m_loadData = true;
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<int>(EventName.UpDateBehindHair, UpdateBehindHairZ);
		_transform = null;
	}

	private void Start()
	{
		InitButtons();
		Singleton<GDataManager>.Instance.LoadListNameData();
		OnRandomAName();
		InitCreateRoleData().Forget();
		m_commonAvatarMale.SetFullLengthState(state: false);
		m_commonAvatarFemale.SetFullLengthState(state: false);
		m_maleToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnToggleClick(m_maleToggle, isOn, 1);
		});
		m_femaleToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnToggleClick(m_femaleToggle, isOn, 2);
		});
		m_addFineTuningLeft.onClick.AddListener(delegate
		{
			if (Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum > 0.1f)
			{
				Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum -= 0.1f;
				m_addFineTuningNum.text = Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum.ToString();
			}
		});
		m_addFineTuningRight.onClick.AddListener(delegate
		{
			Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum += 0.1f;
			m_addFineTuningNum.text = Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum.ToString();
		});
		m_backButton.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI<UICreateRole>();
			UIManager.Instance.OpenUI("UILogin", isGoEnable: true);
		});
		m_bodyDataRangeBtn.onClick.AddListener(delegate
		{
			string randomAvatarZhujue = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatarZhujue(sex);
			AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(randomAvatarZhujue, isCj: true);
			SetOutAvatarData(avatarSavaData, isSuij: false);
			((sex == 1) ? m_commonAvatarMale : m_commonAvatarFemale).SetFullLengthState(state: false);
		});
		SetSaveData();
		SetOutData();
	}

	private void OnEnable()
	{
	}

	public void OpenSavaModeData()
	{
		if (!m_loadData)
		{
			UIManager.Instance.ShowGetItemAddToList(null, m_myTips[4], 0L);
			return;
		}
		m_savaDataWin.gameObject.SetActive(value: true);
		m_savaInputField.text = m_myTips[0] + TimeTool.GetLocalTime_2();
	}

	public void SaveModeData()
	{
		string text = m_savaInputField.text;
		if (string.IsNullOrEmpty(text))
		{
			UIManager.Instance.ShowGetItemAddToList(null, m_myTips[1], 0L);
			return;
		}
		if (m_localAllData != null)
		{
			if (m_localAllData.Count >= m_savaAvatarNum)
			{
				UIManager.Instance.ShowGetItemAddToList(null, m_myTips[5], 0L);
				return;
			}
			for (int i = 0; i < m_localAllData.Count; i++)
			{
				if (m_localAllData[i].Contains(localAllDataTips[0] + text + ";"))
				{
					UIManager.Instance.ShowGetItemAddToList(null, m_myTips[2], 0L);
					return;
				}
			}
		}
		string text2 = "";
		int num = (m_commonAvatarMaleTran.gameObject.activeSelf ? 1 : 2);
		text2 = text2 + localAllDataTips[0] + text + ";" + localAllDataTips[1] + "1;" + localAllDataTips[2] + "0;" + localAllDataTips[3] + num + ";";
		text2 = ((num != 1) ? (text2 + GetAvatarBodyDataOther(m_allBodyFemaleObjList)) : (text2 + GetAvatarBodyDataOther(m_allBodyObjList)));
		if (m_localAllData == null)
		{
			m_localAllData = new List<string>();
		}
		m_localAllData.Add(text2);
		Singleton<GameLocalDataManager>.Instance.SaveJsonByName(m_localAllData, m_localAllName);
		UIManager.Instance.ShowGetItemAddToList(null, m_myTips[3], 0L);
		m_savaDataWin.gameObject.SetActive(value: false);
	}

	private void SetSaveData()
	{
		m_savaDataBtn.onClick.AddListener(OpenSavaModeData);
		m_savaDataWinNoBtn.onClick.AddListener(delegate
		{
			m_savaDataWin.gameObject.SetActive(value: false);
		});
		m_savaDataWinYesBtn.onClick.AddListener(SaveModeData);
	}

	public void OpenOutModeData()
	{
		m_outDataWin.SetActive(value: true);
		SetOutDataItem().Forget();
	}

	public void DelModeData()
	{
		GameEventManager.Instance.SetSelectGameObject(m_outDataWinNoBtn.gameObject);
		if (m_outDataWinItemList.Count <= 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, m_myTips[7], 0L);
			m_outDataWinTip.SetActive(value: true);
			m_outDataWinDelBtn.gameObject.SetActive(value: false);
			return;
		}
		int num = 0;
		string item = "";
		for (int i = 0; i < m_outDataWinItemList.Count; i++)
		{
			if (m_outDataWinItemList[i].GetSelectObjActive())
			{
				num = i;
				item = m_outDataWinItemList[num].GetData();
				UnityEngine.Object.Destroy(m_outDataWinItemList[num].gameObject);
				m_outDataWinItemList.Remove(m_outDataWinItemList[num]);
				break;
			}
		}
		if (m_outDataWinItemList.Count > 0)
		{
			num = ((num <= 0) ? 1 : num);
			m_outDataWinItemList[num - 1].gameObject.GetComponent<Toggle>().isOn = true;
			m_outDataWinItemList[num - 1].SetSelectActive();
		}
		else
		{
			m_outDataWinTip.SetActive(value: true);
			m_outDataWinDelBtn.gameObject.SetActive(value: false);
		}
		if (m_localAllData != null && m_localAllData.Contains(item))
		{
			m_localAllData.Remove(item);
			Singleton<GameLocalDataManager>.Instance.SaveJsonByName(m_localAllData, m_localAllName);
		}
		UIManager.Instance.ShowGetItemAddToList(null, m_myTips[6], 0L);
	}

	public void SelectModeData()
	{
		if (m_outDataWinItemList.Count <= 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, m_myTips[7], 0L);
			return;
		}
		string json = "";
		for (int i = 0; i < m_outDataWinItemList.Count; i++)
		{
			if (m_outDataWinItemList[i].GetSelectObjActive())
			{
				json = m_outDataWinItemList[i].GetData();
				break;
			}
		}
		AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(json, isCj: true);
		SetOutAvatarData(avatarSavaData);
		UIManager.Instance.ShowGetItemAddToList(null, m_myTips[8], 0L);
		m_outDataWin.SetActive(value: false);
	}

	private void SetOutData()
	{
		m_outDataBtn.onClick.AddListener(OpenOutModeData);
		m_outDataWinNoBtn.onClick.AddListener(delegate
		{
			m_outDataWin.SetActive(value: false);
		});
		m_outDataWinDelBtn.onClick.AddListener(DelModeData);
		m_outDataWinYesBtn.onClick.AddListener(SelectModeData);
	}

	private async UniTask SetOutDataItem()
	{
		for (int i = 0; i < m_outDataWinItemList.Count; i++)
		{
			if ((bool)m_outDataWinItemList[i])
			{
				UnityEngine.Object.Destroy(m_outDataWinItemList[i].gameObject);
			}
		}
		m_outDataWinItemList.Clear();
		if (m_localAllData != null)
		{
			if (m_localAllData.Count <= 0)
			{
				m_outDataWinTip.SetActive(value: true);
				m_outDataWinDelBtn.gameObject.SetActive(value: false);
				return;
			}
			m_outDataWinTip.SetActive(value: false);
			m_outDataWinDelBtn.gameObject.SetActive(value: true);
			for (int k = m_localAllData.Count - 1; k >= 0; k--)
			{
				await UniTask.Yield();
				GameObject obj = UnityEngine.Object.Instantiate(m_outDataWinItem);
				obj.transform.SetParent(m_outDataWinItemParent, worldPositionStays: false);
				obj.name = k.ToString();
				obj.SetActive(value: true);
				OutDataWinItem component = obj.GetComponent<OutDataWinItem>();
				if ((bool)component)
				{
					string[] array = m_localAllData[k].Split(";");
					if (array.Length != 0)
					{
						string[] array2 = array[0].Split(localAllDataTips[0]);
						if (array2.Length > 1)
						{
							component.SetData(array2[1], m_localAllData[k]);
						}
					}
					m_outDataWinItemList.Add(component);
					if (k == m_localAllData.Count - 1)
					{
						component.gameObject.GetComponent<Toggle>().isOn = true;
						component.SetSelectActive();
					}
				}
			}
		}
		else
		{
			m_outDataWinTip.SetActive(value: true);
			m_outDataWinDelBtn.gameObject.SetActive(value: false);
		}
	}

	private string GetAvatarBodyData(List<GameObject> objList)
	{
		string text = "";
		for (int i = 0; i < objList.Count; i++)
		{
			UIBodayDataItem component = objList[i].GetComponent<UIBodayDataItem>();
			if ((bool)component)
			{
				CommonAvatarData commobAvatarData = component.GetCommobAvatarData();
				text = text + localAllDataTips[i + 4] + component.GetIndex() + "/" + commobAvatarData.m_fineTuningNum.ToJsonString() + ";";
			}
		}
		return text;
	}

	private string GetAvatarBodyDataOther(List<GameObject> objList)
	{
		string text = "";
		for (int i = 0; i < objList.Count; i++)
		{
			UIBodayDataItem component = objList[i].GetComponent<UIBodayDataItem>();
			if ((bool)component)
			{
				CommonAvatarData commobAvatarData = component.GetCommobAvatarData();
				text = text + localAllDataTips[i + 4] + component.GetIndexOther() + "/" + commobAvatarData.m_fineTuningNum.ToJsonString() + ";";
			}
		}
		return text;
	}

	private void SetOutAvatarData(AvatarSavaJsonData data, bool isSuij = true)
	{
		bool flag = data.m_sex == 1;
		if (isSuij)
		{
			m_maleToggle.isOn = flag;
			m_femaleToggle.isOn = !flag;
			OnToggleClickOther(data.m_sex);
		}
		int num = Enum.GetNames(typeof(CreateRoleBodyDataStyle)).Length;
		if (data.m_avatarData.Count != num)
		{
			if (data.m_avatarData.Count != num - 1)
			{
				Debug.LogError("Json数据异常====" + data.m_dataName);
				return;
			}
			CreateRoleAvatarData createRoleAvatarData = new CreateRoleAvatarData();
			createRoleAvatarData.m_style = 11;
			createRoleAvatarData.m_sex = data.m_sex;
			createRoleAvatarData.m_imageName = "0";
			createRoleAvatarData.m_showName = Singleton<LanguageManager>.Instance.GetTextByKey("AvatarPartName_" + createRoleAvatarData.m_style);
			data.m_avatarData.Add(createRoleAvatarData);
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < data.m_avatarData.Count; i++)
		{
			if (flag)
			{
				switch (i)
				{
				case 1:
					if (!isSuij)
					{
						num2 = int.Parse(data.m_avatarData[i].m_imageName);
						foreach (KeyValuePair<int, List<int>> item in Singleton<GDataManager>.Instance.m_changeHairMale)
						{
							num4++;
							if (item.Key == num2)
							{
								m_allBodyObjList[i].GetComponent<UIBodayDataItem>().InitFrontAvatarData(num4);
								m_allBodyObjList[i].GetComponent<UIBodayDataItem>().SetNowIndex(num4);
								break;
							}
						}
					}
					else
					{
						num2 = int.Parse(data.m_avatarData[i].m_imageName);
						m_allBodyObjList[i].GetComponent<UIBodayDataItem>().InitFrontAvatarData(num2);
						m_allBodyObjList[i].GetComponent<UIBodayDataItem>().SetNowIndex(num2);
					}
					break;
				case 2:
					if (!isSuij)
					{
						num3 = int.Parse(data.m_avatarData[i].m_imageName);
						foreach (KeyValuePair<int, List<int>> item2 in Singleton<GDataManager>.Instance.m_changeHairMale)
						{
							if (item2.Key != num2)
							{
								continue;
							}
							for (int j = 0; j < item2.Value.Count; j++)
							{
								if (item2.Value[j] == num3)
								{
									m_allBodyObjList[i].GetComponent<UIBodayDataItem>().InitHouAvatarData(num4);
									m_allBodyObjList[i].GetComponent<UIBodayDataItem>().SetNowIndex(j + 1);
									break;
								}
							}
							break;
						}
					}
					else
					{
						num2 = int.Parse(data.m_avatarData[i].m_imageName);
						m_allBodyObjList[i].GetComponent<UIBodayDataItem>().InitFrontAvatarData(num2);
						m_allBodyObjList[i].GetComponent<UIBodayDataItem>().SetNowIndex(num2);
					}
					break;
				default:
					m_allBodyObjList[i].GetComponent<UIBodayDataItem>().SetData(data.m_avatarData[i]);
					break;
				}
				continue;
			}
			num4 = 0;
			switch (i)
			{
			case 1:
				if (!isSuij)
				{
					num2 = int.Parse(data.m_avatarData[i].m_imageName);
					foreach (KeyValuePair<int, List<int>> item3 in Singleton<GDataManager>.Instance.m_changeHairFeMale)
					{
						num4++;
						if (item3.Key == num2)
						{
							m_allBodyFemaleObjList[i].GetComponent<UIBodayDataItem>().InitFrontAvatarData(num4);
							m_allBodyFemaleObjList[i].GetComponent<UIBodayDataItem>().SetNowIndex(num4);
							break;
						}
					}
				}
				else
				{
					num2 = int.Parse(data.m_avatarData[i].m_imageName);
					m_allBodyFemaleObjList[i].GetComponent<UIBodayDataItem>().InitFrontAvatarData(num2);
					m_allBodyFemaleObjList[i].GetComponent<UIBodayDataItem>().SetNowIndex(num2);
				}
				break;
			case 2:
				if (!isSuij)
				{
					num3 = int.Parse(data.m_avatarData[i].m_imageName);
					foreach (KeyValuePair<int, List<int>> item4 in Singleton<GDataManager>.Instance.m_changeHairFeMale)
					{
						if (item4.Key != num2)
						{
							continue;
						}
						for (int k = 0; k < item4.Value.Count; k++)
						{
							if (item4.Value[k] == num3)
							{
								m_allBodyFemaleObjList[i].GetComponent<UIBodayDataItem>().InitHouAvatarData(num4);
								m_allBodyFemaleObjList[i].GetComponent<UIBodayDataItem>().SetNowIndex(k + 1);
								break;
							}
						}
						break;
					}
				}
				else
				{
					num2 = int.Parse(data.m_avatarData[i].m_imageName);
					m_allBodyFemaleObjList[i].GetComponent<UIBodayDataItem>().InitFrontAvatarData(num2);
					m_allBodyFemaleObjList[i].GetComponent<UIBodayDataItem>().SetNowIndex(num2);
				}
				break;
			default:
				m_allBodyFemaleObjList[i].GetComponent<UIBodayDataItem>().SetData(data.m_avatarData[i]);
				break;
			}
		}
	}

	private void OnToggleClick(Toggle toggle, bool isOn, int sex1)
	{
		ToggleItem component = toggle.transform.GetComponent<ToggleItem>();
		if ((bool)component)
		{
			component.SetTextShow(isOn);
		}
		sex = sex1;
		m_bodayDataParent.gameObject.SetActive(isOn && sex1 == 1);
		m_bodayDataFemaleParent.gameObject.SetActive(isOn && sex1 == 2);
		m_commonAvatarMaleTran.gameObject.SetActive(isOn && sex1 == 1);
		m_commonAvatarFemaleTran.gameObject.SetActive(isOn && sex1 == 2);
	}

	public void SelectToggle(int type)
	{
		switch (type)
		{
		case 1:
			m_maleToggle.onValueChanged?.Invoke(arg0: true);
			break;
		case 2:
			m_femaleToggle.onValueChanged?.Invoke(arg0: true);
			break;
		}
	}

	private void OnToggleClickOther(int sex1)
	{
		m_bodayDataParent.gameObject.SetActive(sex1 == 1);
		m_bodayDataFemaleParent.gameObject.SetActive(sex1 == 2);
		m_commonAvatarMaleTran.gameObject.SetActive(sex1 == 1);
		m_commonAvatarFemaleTran.gameObject.SetActive(sex1 == 2);
		ToggleItem component = m_maleToggle.transform.GetComponent<ToggleItem>();
		ToggleItem component2 = m_femaleToggle.transform.GetComponent<ToggleItem>();
		if ((bool)component)
		{
			component.SetTextShow(sex1 == 1);
		}
		if ((bool)component2)
		{
			component2.SetTextShow(sex1 == 2);
		}
	}

	public string GetAvatarWord(int Index)
	{
		return WordManager.Singleton.GetWord(Index + 18);
	}

	private async UniTaskVoid InitCreateRoleData()
	{
		while (!Singleton<GDataManager>.Instance.LoadMustResData())
		{
			await this.DelayTime(1f);
		}
		int num = Enum.GetNames(typeof(CreateRoleBodyDataStyle)).Length;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_bodayDataItem);
			gameObject.transform.SetParent(m_bodayDataParent, worldPositionStays: false);
			gameObject.name = i.ToString();
			gameObject.SetActive(i != 8);
			UIBodayDataItem component = gameObject.GetComponent<UIBodayDataItem>();
			if ((bool)component)
			{
				CreateRoleAvatarData bodyMaleDataByKey = Singleton<CreateRoleDataManager>.Instance.GetBodyMaleDataByKey(i);
				component.SetData(bodyMaleDataByKey);
				if (MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteCount(bodyMaleDataByKey.m_sex, bodyMaleDataByKey.m_style) < 1)
				{
					gameObject.SetActive(value: false);
				}
			}
			m_allBodyObjList.Add(gameObject);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(m_bodayDataFemaleItem);
			gameObject2.transform.SetParent(m_bodayDataFemaleParent, worldPositionStays: false);
			gameObject2.name = i.ToString();
			gameObject2.SetActive(value: true);
			UIBodayDataItem component2 = gameObject2.GetComponent<UIBodayDataItem>();
			if ((bool)component2)
			{
				CreateRoleAvatarData bodyFemaleDataByKey = Singleton<CreateRoleDataManager>.Instance.GetBodyFemaleDataByKey(i);
				component2.SetData(bodyFemaleDataByKey);
				if (MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteCount(bodyFemaleDataByKey.m_sex, bodyFemaleDataByKey.m_style) < 1)
				{
					gameObject2.SetActive(value: false);
				}
			}
			m_allBodyFemaleObjList.Add(gameObject2);
			switch (i)
			{
			case 0:
				component.SetNowIndex(39);
				component2.SetNowIndex(1);
				break;
			case 1:
				component.SetNowIndex(1);
				component2.SetNowIndex(10);
				break;
			case 2:
				component.SetNowIndex(1);
				component2.SetNowIndex(4);
				break;
			case 3:
				component.SetNowIndex(3);
				component2.SetNowIndex(1);
				break;
			case 4:
				component.SetNowIndex(4);
				component2.SetNowIndex(1);
				break;
			case 5:
				component.SetNowIndex(1);
				component2.SetNowIndex(1);
				break;
			case 6:
				component.SetNowIndex(1);
				component2.SetNowIndex(1);
				break;
			case 7:
				component.SetNowIndex(1);
				component2.SetNowIndex(1);
				break;
			case 8:
				component.SetNowIndex(1);
				break;
			case 9:
				component.SetNowIndex(1);
				component2.SetNowIndex(1);
				break;
			case 10:
				component.SetNowIndex(1);
				component2.SetNowIndex(1);
				break;
			case 11:
				component.SetNowIndex(0);
				component2.SetNowIndex(0);
				break;
			}
		}
	}

	public void OnRandomAName()
	{
		_name = Singleton<GDataManager>.Instance.GetARangeName(sex == 1);
		inputFields[0].text = _name.Item1;
		inputFields[1].text = _name.Item2;
	}

	private void InitButtons()
	{
		toggles[0].isOn = sex == 1;
		toggles[1].isOn = sex != 1;
		UnityAction<bool> select1 = null;
		UnityAction<bool> select2 = null;
		select1 = delegate
		{
			toggles[1].onValueChanged.RemoveAllListeners();
			SetSex(toggles[0].isOn ? 1 : 2);
			toggles[1].isOn = !toggles[0].isOn;
			toggles[1].onValueChanged.AddListener(select2);
		};
		select2 = delegate
		{
			toggles[0].onValueChanged.RemoveAllListeners();
			SetSex((!toggles[1].isOn) ? 1 : 2);
			toggles[0].isOn = !toggles[1].isOn;
			toggles[0].onValueChanged.AddListener(select1);
		};
		toggles[0].onValueChanged.AddListener(select1);
		toggles[1].onValueChanged.AddListener(select2);
		Button.ButtonClickedEvent onClick = buttons[0].onClick;
		onClick.RemoveAllListeners();
		onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			OnRandomAName();
			buttons[0].enabled = true;
		});
		Button.ButtonClickedEvent onClick2 = buttons[1].onClick;
		onClick2.RemoveAllListeners();
		onClick2.AddListener(OpenInbornUI);
	}

	public void OpenInbornUI()
	{
		buttons[1].enabled = false;
		string avatar = "0";
		string text = inputFields[0].text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			UIManager.Instance.ShowGetItemAddToList(null, "请输入姓氏", 0L);
			buttons[1].enabled = true;
			return;
		}
		if (!text.IsChinese())
		{
			UIManager.Instance.ShowGetItemAddToList(null, "姓氏请输入中文", 0L);
			buttons[1].enabled = true;
			return;
		}
		if (text.Length > 3 && !WordManager.Singleton.Open)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "姓氏不能超过3位", 0L);
			buttons[1].enabled = true;
			return;
		}
		string text2 = inputFields[1].text.Trim();
		if (string.IsNullOrEmpty(text2))
		{
			UIManager.Instance.ShowGetItemAddToList(null, "请输入名字", 0L);
			buttons[1].enabled = true;
			return;
		}
		if (!text2.IsChinese())
		{
			UIManager.Instance.ShowGetItemAddToList(null, "名字请输入中文", 0L);
			buttons[1].enabled = true;
			return;
		}
		if (text2.Length > 3 && !WordManager.Singleton.Open)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "名字不能超过3位", 0L);
			buttons[1].enabled = true;
			return;
		}
		sex = (m_commonAvatarMaleTran.gameObject.activeSelf ? 1 : 2);
		string text3 = "";
		text3 = text3 + localAllDataTips[0] + "zhujue;" + localAllDataTips[1] + "1;" + localAllDataTips[2] + "0;" + localAllDataTips[3] + sex + ";";
		text3 = ((sex != 1) ? (text3 + GetAvatarBodyData(m_allBodyFemaleObjList)) : (text3 + GetAvatarBodyData(m_allBodyObjList)));
		buttons[1].enabled = true;
		Singleton<CreateRoleDataManager>.Instance.CreateRolePlayer = new PlayerData();
		PlayerData createRolePlayer = Singleton<CreateRoleDataManager>.Instance.CreateRolePlayer;
		createRolePlayer.firstName = text;
		createRolePlayer.lastName = text2;
		createRolePlayer.sex = sex;
		createRolePlayer.level = 1;
		createRolePlayer.avatar = avatar;
		createRolePlayer.myTime = new MyTime();
		createRolePlayer.SP = createRolePlayer.GetMaxSP();
		createRolePlayer.avatarData = text3;
		MonoSingleton<ModActiveManager>.Instance.InitNewPlayerActiveModInfos(createRolePlayer);
		string text4 = text3.Replace(";", "+");
		text4 = text4.Replace(":", "-");
		createRolePlayer.avatarArchiveData = text4;
		UIManager.Instance.CloseUI<UICreateRole>();
		UIManager.Instance.OpenUI<UIGameInbornSelect>();
		LogTool.TLog("创建新角色~ 选择avatar：" + text3);
	}

	public void OnClose()
	{
		_gameObject.SetActive(value: false);
	}

	private void SetSex(int _sex)
	{
		sex = _sex;
	}
}
