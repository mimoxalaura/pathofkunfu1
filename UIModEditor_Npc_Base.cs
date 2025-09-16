using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_Npc_Base : ViewMonoBehaviour
{
	private NPCData npc;

	public InputField input_nameX;

	public InputField input_nameM;

	public Button randomName;

	public Toggle sex_male;

	public Toggle sex_female;

	public CommonAvatar m_commonAvatarMale;

	public CommonAvatar m_commonAvatarFemale;

	public Button randomAvatar;

	public Transform avatarUnitRoot_male;

	public Transform avatarUnitRoot_female;

	public Dropdown dropDown_attribute;

	public UGUIMapOptionDropDown dropDownhandle_map;

	public InputField input_posX;

	public InputField input_posY;

	public InputField input_life;

	private void Awake()
	{
		npc = UIModEditor_Npc.GetCurrEditorNpc();
		input_nameX.text = npc.nameX;
		input_nameM.text = npc.nameM;
		input_nameX.onValueChanged.AddListener(OnChangeNameX);
		input_nameM.onValueChanged.AddListener(OnChangeNameM);
		randomName.onClick.AddListener(OnClickRandomName);
		randomAvatar.onClick.AddListener(OnClickRandomAvatar);
		sex_male.onValueChanged.AddListener(OnToggleSexMale);
		sex_female.onValueChanged.AddListener(OnToggleSexFeMale);
		m_commonAvatarMale.CanChangeAvatar(can: true);
		m_commonAvatarMale.SetAvataSex(1);
		m_commonAvatarMale.gameObject.GetComponent<RoleEyesAnmation>().SetAvataSex(1);
		m_commonAvatarMale.SetAvatarAnmation();
		m_commonAvatarFemale.CanChangeAvatar(can: true);
		m_commonAvatarFemale.SetAvataSex(2);
		m_commonAvatarFemale.gameObject.GetComponent<RoleEyesAnmation>().SetAvataSex(2);
		m_commonAvatarFemale.SetAvatarAnmation();
		input_posX.text = npc.point.X.ToString();
		input_posY.text = npc.point.Y.ToString();
		input_posX.onValueChanged.AddListener(OnChangePosX);
		input_posY.onValueChanged.AddListener(OnChangePosY);
		dropDownhandle_map.onValueChanged.AddListener(OnChangeDropdownMap);
		dropDown_attribute.value = npc.attribute - 1;
		dropDown_attribute.onValueChanged.AddListener(OnChangeAttribute);
		input_life.text = npc.GetFirstLife();
		input_life.onValueChanged.AddListener(OnChangeLife);
	}

	private void Start()
	{
		dropDownhandle_map.SetOption(npc.birthplace);
		int count = Enum.GetNames(typeof(CreateRoleBodyDataStyle)).Length;
		avatarUnitRoot_male.SimplePool(count, delegate
		{
		});
		avatarUnitRoot_female.SimplePool(count, delegate
		{
		});
		OnSexUpdate();
		InitAvatarPreview();
	}

	private void OnEnable()
	{
		EventSystem.Bind<CommonAvatarData>(EventName.OnAvatarDataChange, OnAvatarDataUpdate);
	}

	private void OnDisable()
	{
		npc.avatarName = GetAvatarJsonByPreview();
		EventSystem.UnBind<CommonAvatarData>(EventName.OnAvatarDataChange, OnAvatarDataUpdate);
		EventSystem.Fire(EventName.ModEditor_OnEditorNpcBase, npc);
	}

	private void OnChangeAttribute(int val)
	{
		npc.attribute = val + 1;
	}

	private void OnChangeDropdownMap(int val)
	{
		if (val == 0)
		{
			dropDownhandle_map.SetOption(npc.birthplace);
			return;
		}
		npc.birthplace = val;
		npc.hometownId = val;
	}

	private void OnChangePosX(string value)
	{
		npc.point = new Point(value.ToInt(), npc.point.Y);
		npc.hometownPoint = npc.point;
	}

	private void OnChangePosY(string value)
	{
		npc.point = new Point(npc.point.X, value.ToInt());
		npc.hometownPoint = npc.point;
	}

	private void OnChangeLife(string value)
	{
		npc.SetFirstLife(value);
	}

	private void OnAvatarDataUpdate(CommonAvatarData m_avatardata_source)
	{
		_ = m_avatardata_source.m_sex;
		_ = npc.sex;
	}

	private void InitAvatarPreview()
	{
		List<UIBodayDataItem> list = ((npc.sex == 2) ? avatarUnitRoot_male : avatarUnitRoot_female).GetComponentsInChildren<UIBodayDataItem>(includeInactive: true).ToList();
		string json = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(3 - npc.sex);
		AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(json);
		if (avatarSavaData.m_avatarData.Count != list.Count)
		{
			Debug.LogError("InitAvatarPreview error, ui和数据长度不匹配！");
		}
		for (int i = 0; i < list.Count; i++)
		{
			UIBodayDataItem uIBodayDataItem = list[i];
			CreateRoleAvatarData createRoleAvatarData = avatarSavaData.m_avatarData[i];
			if (i == 11 && createRoleAvatarData.m_imageName.Length > 3)
			{
				createRoleAvatarData.m_imageName = createRoleAvatarData.m_imageName.Substring(createRoleAvatarData.m_imageName.Length - 3, 3);
			}
			uIBodayDataItem.SetData(createRoleAvatarData, showAll: true);
		}
		((npc.sex == 2) ? m_commonAvatarMale : m_commonAvatarFemale).SetFullLengthState(state: false);
		SetAvatarPreviewByJson(npc.avatarName);
	}

	private void OnClickRandomAvatar()
	{
		string text = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(npc.sex);
		SetAvatarPreviewByJson(text);
		npc.avatarName = text;
	}

	private string GetAvatarJsonByPreview()
	{
		string text = "";
		string[] localAllDataTips = Singleton<CreateRoleDataManager>.Instance.LocalAllDataTips;
		text = text + localAllDataTips[0] + "npc;" + localAllDataTips[1] + "1;" + localAllDataTips[2] + "0;" + localAllDataTips[3] + npc.sex + ";";
		List<UIBodayDataItem> list = ((npc.sex == 1) ? avatarUnitRoot_male : avatarUnitRoot_female).GetComponentsInChildren<UIBodayDataItem>(includeInactive: true).ToList();
		int num = 4;
		foreach (UIBodayDataItem item in list)
		{
			CommonAvatarData commobAvatarData = item.GetCommobAvatarData();
			text = text + localAllDataTips[num] + item.GetIndexOther() + "/" + commobAvatarData.m_fineTuningNum.ToJsonString() + ";";
			num++;
		}
		return text;
	}

	private void SetAvatarPreviewByJson(string str)
	{
		AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(str);
		List<UIBodayDataItem> list = ((npc.sex == 1) ? avatarUnitRoot_male : avatarUnitRoot_female).GetComponentsInChildren<UIBodayDataItem>(includeInactive: true).ToList();
		bool fullLengthState = false;
		foreach (CreateRoleAvatarData avatarDatum in avatarSavaData.m_avatarData)
		{
			list[avatarDatum.m_style].SetData(avatarDatum, showAll: true);
			if (avatarDatum.m_style == 11 && avatarDatum.m_imageName.ToInt() > 0)
			{
				fullLengthState = true;
			}
		}
		((npc.sex == 1) ? m_commonAvatarMale : m_commonAvatarFemale).SetFullLengthState(fullLengthState);
	}

	private void OnToggleSexMale(bool state)
	{
		if (state)
		{
			npc.sex = 1;
			OnSexUpdate();
		}
	}

	private void OnToggleSexFeMale(bool state)
	{
		if (state)
		{
			npc.sex = 2;
			OnSexUpdate();
		}
	}

	private void OnSexUpdate()
	{
		avatarUnitRoot_male.gameObject.SetActive(npc.sex == 1);
		avatarUnitRoot_female.gameObject.SetActive(npc.sex == 2);
		m_commonAvatarMale.gameObject.SetActive(npc.sex == 1);
		m_commonAvatarFemale.gameObject.SetActive(npc.sex == 2);
		sex_male.transform.GetComponent<ToggleItem>()?.SetTextShow(npc.sex == 1);
		sex_female.transform.GetComponent<ToggleItem>()?.SetTextShow(npc.sex == 2);
	}

	private void OnClickRandomName()
	{
		(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(npc.sex == 1);
		input_nameX.text = aRangeName.Item1;
		input_nameM.text = aRangeName.Item2;
		npc.nameX = aRangeName.Item1;
		npc.nameM = aRangeName.Item2;
		npc.name = npc.nameX + npc.nameM;
	}

	private void OnChangeNameX(string value)
	{
		string text = UINpcNamed.CheckChinese(value);
		if (!string.IsNullOrEmpty(value) && text.Equals(value, StringComparison.Ordinal))
		{
			npc.nameX = value;
			npc.name = npc.nameX + npc.nameM;
		}
		else
		{
			input_nameX.text = npc.nameX;
		}
	}

	private void OnChangeNameM(string value)
	{
		string text = UINpcNamed.CheckChinese(value);
		if (!string.IsNullOrEmpty(value) && text.Equals(value, StringComparison.Ordinal))
		{
			npc.nameM = value;
			npc.name = npc.nameX + npc.nameM;
		}
		else
		{
			input_nameM.text = npc.nameM;
		}
	}
}
