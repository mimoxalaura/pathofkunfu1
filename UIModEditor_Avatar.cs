using System;
using System.Collections.Generic;
using System.Linq;
using IEvent;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIModEditor_Avatar : ViewMonoBehaviour
{
	private static UIModEditor_Avatar Instance;

	private static Mod_Avatar modInfo;

	public ToggleGroup tagToggleGroup;

	public Toggle m_fullLengthToggle;

	public Toggle m_maleToggle;

	public Toggle m_femaleToggle;

	public Transform avatarUnitRoot;

	public ScrollRect avatarUnitScrollRect;

	public CommonAvatar m_commonAvatarMale;

	public CommonAvatar m_commonAvatarFemale;

	public ScrollRect avatarPreviewScrollRect;

	public Button btn_close;

	public Text txt_tip;

	public GameObject go_fullLengthBtnRoot;

	public Button btn_createFullLength;

	public Button btn_clearFullLength;

	public UIModEditor_FullLengthWin fullLengthWin;

	public Button btn_setNpcFullLength;

	private int currSex = 1;

	private int defaultPreviewSex = 2;

	private const float defaultPreviewScale_Male = 0.4f;

	private const float defaultPreviewScale_Female = 0.5f;

	private CreateRoleBodyDataStyle currTag;

	private Dictionary<int, Dictionary<int, int>> currAvatarPreviewDic = new Dictionary<int, Dictionary<int, int>>();

	public static UIModEditor_Avatar OpenView(Mod_Avatar _modInfo)
	{
		modInfo = _modInfo;
		Instance = UIManager.Instance.OpenUI<UIModEditor_Avatar>().GetComponent<UIModEditor_Avatar>();
		return Instance;
	}

	public static void CloseView(bool destory = false)
	{
		UIManager.Instance.CloseUI<UIModEditor_Avatar>(destory);
		if (destory)
		{
			Instance = null;
		}
	}

	public static UIModEditor_FullLengthWin OpenFullLengthView(CommonAvatarData m_avatardata, Action callback)
	{
		if (Instance == null)
		{
			return null;
		}
		Instance.fullLengthWin.Open(modInfo, m_avatardata, callback);
		return Instance.fullLengthWin;
	}

	public static void CloseFullLengthView()
	{
		if (!(Instance == null))
		{
			Instance.fullLengthWin.Close();
		}
	}

	public static Mod_Avatar GetCurrEditorAvatarModInfo()
	{
		return modInfo;
	}

	private void Awake()
	{
	}

	private void Start()
	{
		m_maleToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnSexToggleClick(m_maleToggle, isOn, 1);
		});
		m_femaleToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnSexToggleClick(m_femaleToggle, isOn, 2);
		});
		btn_close.onClick.AddListener(OnClickClose);
		btn_createFullLength.onClick.AddListener(OnClickCreateFullLength);
		btn_clearFullLength.onClick.AddListener(OnClickClearFullLength);
		btn_setNpcFullLength.onClick.AddListener(OnClickSetNpcFullLength);
		InitTagToggles();
		InitPreviewAvatar();
		OnSexToggleClick(m_femaleToggle, isOn: true, defaultPreviewSex);
	}

	private void OnEnable()
	{
		this.DelayDoSomething(0.1f, delegate
		{
			CommonAvatar commonAvatar = ((currSex == 1) ? m_commonAvatarMale : m_commonAvatarFemale);
			if (commonAvatar != null)
			{
				commonAvatar.SetFullLengthState(currTag == CreateRoleBodyDataStyle.FullLength);
			}
		});
		IEvent.EventSystem.Bind<CommonAvatarData, bool>(EventName.ModEditor_ChangeAvatarPreviewData, OnPreviewAvatarDataChange);
	}

	private void OnDisable()
	{
		IEvent.EventSystem.UnBind<CommonAvatarData, bool>(EventName.ModEditor_ChangeAvatarPreviewData, OnPreviewAvatarDataChange);
	}

	private void OnPreviewAvatarDataChange(CommonAvatarData data, bool isSpriteUpdate)
	{
		if (isSpriteUpdate || currAvatarPreviewDic[data.m_sex][data.m_bodyIndex] != data.m_imageIndex)
		{
			currAvatarPreviewDic[data.m_sex][data.m_bodyIndex] = data.m_imageIndex;
			CommonAvatar obj = ((data.m_sex == 1) ? m_commonAvatarMale : m_commonAvatarFemale);
			obj.ChangeAvatarData(data);
			obj.SetFullLengthState(currTag == CreateRoleBodyDataStyle.FullLength);
		}
	}

	private int GetCurrAvatarPreviewDataSelect(int sex, int tag)
	{
		if (!currAvatarPreviewDic.TryGetValue(sex, out var _))
		{
			return 0;
		}
		return currAvatarPreviewDic[sex][tag];
	}

	private void InitPreviewAvatar()
	{
		m_commonAvatarMale.CanChangeAvatar(can: true);
		m_commonAvatarMale.SetAvataSex(1);
		m_commonAvatarMale.gameObject.GetComponent<RoleEyesAnmation>().SetAvataSex(1);
		m_commonAvatarMale.SetAvatarAnmation();
		m_commonAvatarFemale.CanChangeAvatar(can: true);
		m_commonAvatarFemale.SetAvataSex(2);
		m_commonAvatarFemale.gameObject.GetComponent<RoleEyesAnmation>().SetAvataSex(2);
		m_commonAvatarFemale.SetAvatarAnmation();
		avatarPreviewScrollRect.gameObject.GetComponent<ScrollEventListener>().onScroll.AddListener(OnPreviewScroll);
		CommonAvatarData commonAvatarData = new CommonAvatarData();
		for (int i = 1; i <= 2; i++)
		{
			commonAvatarData.m_sex = i;
			CommonAvatar commonAvatar = ((i == 1) ? m_commonAvatarMale : m_commonAvatarFemale);
			commonAvatar.gameObject.SetActive(i == defaultPreviewSex);
			currAvatarPreviewDic[i] = new Dictionary<int, int>();
			int num = Enum.GetNames(typeof(CreateRoleBodyDataStyle)).Length;
			for (int j = 0; j < num; j++)
			{
				if (j != 8)
				{
					int num2 = 0;
					currAvatarPreviewDic[i][j] = num2;
					commonAvatarData.m_bodyIndex = j;
					commonAvatarData.m_imageName = MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteName(i, j, num2);
					commonAvatarData.m_imageIndex = num2;
					commonAvatar.ChangeAvatarData(commonAvatarData);
				}
			}
		}
	}

	private void InitTagToggles()
	{
		currTag = CreateRoleBodyDataStyle.FullLength;
		List<Toggle> list = tagToggleGroup.gameObject.GetComponentsInChildren<Toggle>().ToList();
		list.Add(m_fullLengthToggle);
		for (int i = 0; i < list.Count; i++)
		{
			Toggle toggle = list[i];
			if (i == (int)currTag)
			{
				toggle.isOn = true;
			}
			int index = i;
			toggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				OnTagToggleClick(index, isOn);
			});
			if (i == 8)
			{
				toggle.gameObject.SetActive(value: false);
			}
		}
		go_fullLengthBtnRoot.SetActive(currTag == CreateRoleBodyDataStyle.FullLength);
	}

	private void OnPreviewScroll(PointerEventData eventData)
	{
		float y = eventData.scrollDelta.y;
		if (y != 0f)
		{
			CommonAvatar obj = ((currSex == 1) ? m_commonAvatarMale : m_commonAvatarFemale);
			float num = obj.transform.localScale.x;
			if (y < 0f)
			{
				num *= 0.95f;
			}
			if (y > 0f)
			{
				num *= 1.05f;
			}
			num = Mathf.Clamp(num, 0.3f, 1.5f);
			obj.transform.localScale = Vector3.one * num;
		}
	}

	private void ResetPreviewTransform()
	{
		m_commonAvatarMale.transform.localScale = Vector3.one * 0.4f;
		m_commonAvatarFemale.transform.localScale = Vector3.one * 0.5f;
		avatarPreviewScrollRect.content.transform.localPosition = Vector3.zero;
	}

	private void OnClickClose()
	{
		CloseView();
	}

	private void OnTagToggleClick(int index, bool isOn)
	{
		if (isOn && currTag != (CreateRoleBodyDataStyle)index)
		{
			currTag = (CreateRoleBodyDataStyle)index;
			UpdateAvatarUnitList();
			go_fullLengthBtnRoot.SetActive(currTag == CreateRoleBodyDataStyle.FullLength);
		}
	}

	private void OnSexToggleClick(Toggle toggle, bool isOn, int sex1)
	{
		ToggleItem component = toggle.transform.GetComponent<ToggleItem>();
		if ((bool)component)
		{
			component.SetTextShow(isOn);
		}
		m_commonAvatarMale.gameObject.SetActive(isOn && sex1 == 1);
		m_commonAvatarFemale.gameObject.SetActive(isOn && sex1 == 2);
		ResetPreviewTransform();
		if (isOn && currSex != sex1)
		{
			currSex = sex1;
			UpdateAvatarUnitList();
		}
	}

	private void UpdateAvatarUnitList()
	{
		List<string> sprites = MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteNamesByTag(currSex, (int)currTag);
		int selectIndex = GetCurrAvatarPreviewDataSelect(currSex, (int)currTag);
		int count = sprites.Count;
		avatarUnitRoot.SimplePool(count, delegate(Transform tran, int index)
		{
			string sprite = sprites[index];
			tran.GetComponent<UIModEditor_AvatarUnitItem>().SetInfo(modInfo, currSex, currTag, sprite, index).SetSelectState(index == selectIndex);
		});
		avatarUnitScrollRect.ScrollToItem(selectIndex, 0.5f);
		((currSex == 1) ? m_commonAvatarMale : m_commonAvatarFemale).SetFullLengthState(currTag == CreateRoleBodyDataStyle.FullLength);
	}

	private void OnClickCreateFullLength()
	{
		int fullLengthAvatarNextIndex = modInfo.GetFullLengthAvatarNextIndex(currSex);
		CommonAvatarData m_avatardata = new CommonAvatarData();
		m_avatardata.m_sex = currSex;
		m_avatardata.m_bodyIndex = (int)currTag;
		m_avatardata.m_imageName = MonoSingleton<ModResManager>.Instance.GetFullLengthAvatarUnitSpriteNewName(currSex, fullLengthAvatarNextIndex);
		m_avatardata.m_imageIndex = fullLengthAvatarNextIndex;
		OpenFullLengthView(m_avatardata, delegate
		{
			modInfo.SetFullLengthAvatarCount(currSex, modInfo.GetFullLengthAvatarCount(currSex) + 1);
			MonoSingleton<ModResManager>.Instance.AddFullLengthAvatarUnitSpriteNewName(currSex, m_avatardata.m_imageName);
			UpdateAvatarUnitList();
		});
	}

	private void OnClickClearFullLength()
	{
		UIManager.Instance.ShowUI<UITip>().ShowTip("", "确定清空所有创作的全身立绘资源？", delegate
		{
			int fullLengthAvatarCount = modInfo.GetFullLengthAvatarCount(currSex);
			List<string> list = new List<string>();
			for (int i = 0; i < fullLengthAvatarCount; i++)
			{
				int avatarUnitIndexByModIndex = MonoSingleton<ModResManager>.Instance.GetAvatarUnitIndexByModIndex(currSex, (int)currTag, i);
				int index = fullLengthAvatarCount - i - 1;
				CommonAvatarData commonAvatarData = new CommonAvatarData
				{
					m_sex = currSex,
					m_bodyIndex = (int)currTag,
					m_imageName = MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteName(currSex, (int)currTag, index),
					m_imageIndex = avatarUnitIndexByModIndex
				};
				modInfo?.ReplaceUnitSprites(null, commonAvatarData.m_imageName);
				MonoSingleton<ModProjManager>.Instance.RemoveModProjAvatarImage(commonAvatarData, ModProjManager.GetCurrEditorProjInfo());
				list.Add(commonAvatarData.m_imageName);
			}
			foreach (string item in list)
			{
				MonoSingleton<ModResManager>.Instance.DelFullLengthAvatarUnitSpriteName(currSex, item);
			}
			modInfo.SetFullLengthAvatarCount(currSex, 0);
			UpdateAvatarUnitList();
			if (avatarUnitRoot.childCount > 0)
			{
				avatarUnitRoot.GetChild(0).GetComponent<UIModEditor_AvatarUnitItem>().OnClick();
			}
			else
			{
				((currSex == 1) ? m_commonAvatarMale : m_commonAvatarFemale).SetFullLengthState(state: false);
			}
		}, null);
	}

	private void OnClickSetNpcFullLength()
	{
		UIModEditor_SetNpcFullLength.OpenView(modInfo);
	}
}
