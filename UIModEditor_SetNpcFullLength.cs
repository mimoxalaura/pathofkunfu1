using System;
using System.Collections.Generic;
using System.Linq;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_SetNpcFullLength : ViewMonoBehaviour
{
	public static UIModEditor_SetNpcFullLength Instance;

	private static Mod_Avatar modInfo;

	private static StoryNpcData currNpc;

	private static List<StoryNpcData> npcDataList;

	public Button btn_close;

	public GameObject g_fullLength;

	public GameObject g_empty;

	public Image img_fullLength;

	public Image img_fullLength_icon;

	public Text txt_sex;

	public Text txt_name;

	public Button btn_prev;

	public Button btn_next;

	public Dropdown dropdown_index;

	public Button btn_apply;

	public Button btn_reset;

	public InputField input_search;

	public Transform tran_filterNpcRoot;

	public Transform tran_modifiedNpcRoot;

	public Transform tran_coreNpcRoot;

	private List<StoryNpcData> filterDataList;

	private List<int> coreNpcTouchIds = new List<int> { 1110001003, 1120001004, 1140005016, 1110002002, 1170001104, 1180000338, 1200001059, 1140005079 };

	private int defaultNpcId = 1110001003;

	private int currDropdowIndex;

	private List<string> currSexFullLengthNames;

	private int currSex;

	private Dictionary<int, StoryNpcData> npcDataDic => Singleton<GDataManager>.Instance.dicStoryNpc;

	public static UIModEditor_SetNpcFullLength OpenView(Mod_Avatar _modInfo)
	{
		modInfo = _modInfo;
		Instance = UIManager.Instance.OpenUI<UIModEditor_SetNpcFullLength>().GetComponent<UIModEditor_SetNpcFullLength>();
		return Instance;
	}

	public static void CloseView(bool destory = true)
	{
		UIManager.Instance.CloseUI<UIModEditor_SetNpcFullLength>(destory);
		if (destory)
		{
			Instance = null;
		}
	}

	private void Awake()
	{
		currDropdowIndex = 0;
		filterDataList = new List<StoryNpcData>();
		if (npcDataList == null && npcDataDic != null)
		{
			npcDataList = npcDataDic.Values.ToList();
		}
		InitCoreNpcList();
		UpdateModifiedNpcList();
		OnChangeNpcSelect(defaultNpcId);
	}

	private void Start()
	{
		btn_close.onClick.AddListener(OnClickClose);
		input_search.onSubmit.AddListener(OnEndEditSearch);
		dropdown_index.onValueChanged.AddListener(OnChangeDropdown);
		btn_prev.onClick.AddListener(delegate
		{
			OnClickPrev();
		});
		btn_next.onClick.AddListener(delegate
		{
			OnClickNext();
		});
		ButtonExtension.Get(btn_prev).RemoveAllPress().AddPress(OnPressPrev)
			.SetPressStep(0.1f);
		ButtonExtension.Get(btn_next).RemoveAllPress().AddPress(OnPressNext)
			.SetPressStep(0.1f);
	}

	private void OnEndEditSearch(string str)
	{
		filterDataList = npcDataList.FindAll((StoryNpcData d) => d.name.Contains(str, StringComparison.Ordinal));
		UpdateFilterNpcList();
	}

	private void UpdateFilterNpcList()
	{
		int count = filterDataList.Count;
		tran_filterNpcRoot.SimplePool(count, delegate(Transform tran, int index)
		{
			StoryNpcData storyNpcData = filterDataList[index];
			tran.GetComponent<UIModEditor_SetNpcFullLength_NpcItem>().SetInfo(storyNpcData.id, storyNpcData.name);
		});
	}

	private void UpdateModifiedNpcList()
	{
		List<int> ids = modInfo.StoryNpcFullLengthMap.Keys.ToList();
		int count = ids.Count;
		tran_modifiedNpcRoot.SimplePool(count, delegate(Transform tran, int index)
		{
			int num = ids[index];
			npcDataDic.TryGetValue(num, out var value);
			string text = ((value != null) ? value.name : string.Empty);
			tran.GetComponent<UIModEditor_SetNpcFullLength_NpcItem>().SetInfo(num, text);
		});
	}

	private void InitCoreNpcList()
	{
		List<int> ids = coreNpcTouchIds;
		int count = ids.Count;
		tran_coreNpcRoot.SimplePool(count, delegate(Transform tran, int index)
		{
			int num = ids[index];
			npcDataDic.TryGetValue(num, out var value);
			string text = ((value != null) ? value.name : string.Empty);
			UIModEditor_SetNpcFullLength_NpcItem uIModEditor_SetNpcFullLength_NpcItem = tran.GetComponent<UIModEditor_SetNpcFullLength_NpcItem>().SetInfo(num, text);
			if (num == defaultNpcId)
			{
				uIModEditor_SetNpcFullLength_NpcItem.SetSelect();
			}
		});
	}

	private void OnEnable()
	{
		UpdateDropdownOptions();
		EventSystem.Bind<int>(EventName.ModEditor_OnClickSetNpcFullLengthItem, OnChangeNpcSelect);
		EventSystem.Bind(EventName.ModEditor_OnNewSetNpcFullLength, OnNewSetNpcFullLength);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int>(EventName.ModEditor_OnClickSetNpcFullLengthItem, OnChangeNpcSelect);
		EventSystem.UnBind(EventName.ModEditor_OnNewSetNpcFullLength, OnNewSetNpcFullLength);
	}

	private void OnClickClose()
	{
		CloseView(destory: false);
	}

	private void OnNewSetNpcFullLength()
	{
		UpdateModifiedNpcList();
	}

	private void OnChangeNpcSelect(int touchId)
	{
		if (npcDataDic.TryGetValue(touchId, out currNpc))
		{
			int touchSexByAvatarData = CommonAvatar.GetTouchSexByAvatarData(touchId);
			int num = ((touchSexByAvatarData == 0) ? currNpc.sex : touchSexByAvatarData);
			txt_name.text = currNpc.name;
			txt_sex.text = ((num == 1) ? "男" : "女");
			currSexFullLengthNames = MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteNamesByTag(num, 11);
			int storyNpcFullLengthIndex = MonoSingleton<ModResManager>.Instance.GetStoryNpcFullLengthIndex(touchId);
			if (storyNpcFullLengthIndex == 0)
			{
				currDropdowIndex = 0;
			}
			else
			{
				string roleCanUseFullLengthAvatarNames = MonoSingleton<ModResManager>.Instance.GetRoleCanUseFullLengthAvatarNames(num, storyNpcFullLengthIndex);
				currDropdowIndex = currSexFullLengthNames.IndexOf(roleCanUseFullLengthAvatarNames) + 1;
			}
			UpdateFullLengthShow();
			if (currSex != num)
			{
				currSex = num;
				UpdateDropdownOptions();
			}
			dropdown_index.SetValueWithoutNotify(currDropdowIndex);
		}
	}

	private void OnClickPrev(int step = 1)
	{
		int num = 0;
		if (currDropdowIndex > num)
		{
			currDropdowIndex -= step;
			currDropdowIndex = Math.Max(num, currDropdowIndex);
			dropdown_index.value = currDropdowIndex;
			UpdateFullLengthIndex();
		}
	}

	private void OnPressPrev()
	{
		OnClickPrev(5);
	}

	private void OnClickNext(int step = 1)
	{
		int count = currSexFullLengthNames.Count;
		if (currDropdowIndex < count)
		{
			currDropdowIndex += step;
			currDropdowIndex = Math.Min(count, currDropdowIndex);
			dropdown_index.value = currDropdowIndex;
			UpdateFullLengthIndex();
		}
	}

	private void OnPressNext()
	{
		OnClickNext(5);
	}

	private void OnChangeDropdown(int val)
	{
		currDropdowIndex = val;
		UpdateFullLengthIndex();
	}

	private void UpdateFullLengthIndex()
	{
		btn_prev.gameObject.SetActive(currDropdowIndex > 0);
		btn_next.gameObject.SetActive(currDropdowIndex < currSexFullLengthNames.Count);
		int index = ((currDropdowIndex != 0) ? MonoSingleton<ModResManager>.Instance.GetRoleCanUseFullLengthAvatarIndex(currSex, currSexFullLengthNames[currDropdowIndex - 1]) : 0);
		modInfo.SetStoryNpcFullLengthIndex(currNpc.id, index);
		UpdateFullLengthShow();
	}

	private void UpdateDropdownOptions()
	{
		dropdown_index.ClearOptions();
		List<string> list = new List<string> { "无" };
		list.AddRange(currSexFullLengthNames);
		dropdown_index.AddOptions(list);
		dropdown_index.SetValueWithoutNotify(currDropdowIndex);
	}

	private void UpdateFullLengthShow()
	{
		bool flag = currDropdowIndex != 0;
		img_fullLength.gameObject.SetActive(flag);
		img_fullLength_icon.gameObject.SetActive(flag);
		g_empty.gameObject.SetActive(!flag);
		if (flag)
		{
			int style = 11;
			string text = currSexFullLengthNames[currDropdowIndex - 1];
			img_fullLength.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(style, text);
			img_fullLength_icon.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(style, text + "_icon");
			currDropdowIndex = currSexFullLengthNames.IndexOf(text) + 1;
		}
		else
		{
			currDropdowIndex = 0;
		}
	}
}
