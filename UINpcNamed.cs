using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class UINpcNamed : ViewMonoBehaviour
{
	public struct NpcNamedData
	{
		public NPCData child;

		public Action<string, string> action_callback;

		public string title;

		public string content;

		public bool showCanelTip;
	}

	private const string viewName = "UINpcNamed";

	private const string patternNoChinese = "[^\\u4e00-\\u9fa5]";

	[SerializeField]
	[BindField("Win/Center/Tips/TextTitle")]
	[Tooltip("标题")]
	public Text text_title;

	[SerializeField]
	[BindField("Win/Center/Tips/TextContent")]
	[Tooltip("提示内容")]
	public Text text_tip;

	[SerializeField]
	[BindField("Win/Center/ButtonYes")]
	[Tooltip("确定按钮")]
	public Button btn_comfirm;

	[SerializeField]
	[BindField("Win/Center/ButtonNo")]
	[Tooltip("取消按钮")]
	public Button btn_cancel;

	[SerializeField]
	[BindField("Win/Center/ButtonRandom")]
	[Tooltip("随机按钮")]
	public Button btn_random;

	[SerializeField]
	[BindField("Win/Center/Input/InputField_x")]
	[Tooltip("输入框")]
	public InputField inputField_nameX;

	[SerializeField]
	[BindField("Win/Center/Input/InputField_m")]
	[Tooltip("输入框")]
	public InputField inputField_nameM;

	private static Queue<NpcNamedData> npcNamedDatas = new Queue<NpcNamedData>();

	public static NpcNamedData currData;

	private string currNameX = string.Empty;

	private string currNameM = string.Empty;

	private bool canRandomX;

	public static string CheckChinese(string content)
	{
		if (WordManager.Singleton != null && WordManager.Singleton.Open)
		{
			return content;
		}
		return Regex.Replace(content, "[^\\u4e00-\\u9fa5]", "");
	}

	public static void OpenView(NPCData child, Action<string, string> callback, string title = null, string content = null, bool showCanelTip = true)
	{
		NpcNamedData item = new NpcNamedData
		{
			child = child,
			action_callback = callback,
			title = title,
			content = content,
			showCanelTip = showCanelTip
		};
		npcNamedDatas.Enqueue(item);
		if (!UIManager.Instance.HaveOpenUI("UINpcNamed"))
		{
			CheckViewQueue();
		}
	}

	public static void CloseView()
	{
		UIManager.Instance.CloseUI("UINpcNamed");
		CheckViewQueue();
	}

	public static string ReplaceOldTex(string oldtex, NPCData npcData)
	{
		return oldtex.Replace(">" + npcData.oldName + "<", ">" + npcData.name + "<", StringComparison.Ordinal);
	}

	private static void CheckViewQueue()
	{
		if (npcNamedDatas.Count != 0)
		{
			UIManager.Instance.OpenUI("UINpcNamed");
		}
	}

	public static bool HasNamedQueue()
	{
		if (npcNamedDatas.Count <= 0)
		{
			return UIManager.Instance.HaveOpenUI("UINpcNamed");
		}
		return true;
	}

	public override void HandleEsc()
	{
		CloseView();
	}

	private void Awake()
	{
		AddUIEvent();
	}

	private void OnDestroy()
	{
		RemoveUIEvent();
	}

	private void OnEnable()
	{
		currData = npcNamedDatas.Dequeue();
		InitView();
	}

	private void OnDisable()
	{
	}

	private void AddUIEvent()
	{
		btn_comfirm.onClick.AddListener(OnClickComfirm);
		btn_cancel.onClick.AddListener(OnClickCancel);
		btn_random.onClick.AddListener(OnClickRandom);
		inputField_nameX.onValueChanged.AddListener(OnInputValueChangedX);
		inputField_nameM.onValueChanged.AddListener(OnInputValueChangedM);
	}

	private void RemoveUIEvent()
	{
		btn_comfirm.onClick.RemoveAllListeners();
		btn_cancel.onClick.RemoveAllListeners();
		btn_random.onClick.RemoveAllListeners();
		inputField_nameX.onValueChanged.RemoveListener(OnInputValueChangedX);
		inputField_nameM.onValueChanged.RemoveListener(OnInputValueChangedM);
	}

	private void InitView()
	{
		if (currData.child != null)
		{
			text_title.gameObject.SetActive(!string.IsNullOrEmpty(currData.title));
			text_tip.gameObject.SetActive(!string.IsNullOrEmpty(currData.content));
			if (currData.title != null)
			{
				text_title.text = currData.title;
			}
			if (currData.content != null)
			{
				text_tip.text = currData.content;
			}
			canRandomX = string.IsNullOrEmpty(currData.child.nameX);
			inputField_nameX.text = currData.child.nameX;
			inputField_nameM.text = currData.child.nameM;
		}
	}

	private void OnClickComfirm()
	{
		if (CheckInputContentX() && CheckInputContentM())
		{
			if (!GamePlaySingleton<NpcSpawnManager>.Instance.CheckNoSameName(currNameX, currNameM, currData.child))
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_SameNamedTip"), 0L);
				return;
			}
			currData.action_callback?.Invoke(currNameX, currNameM);
			CloseView();
		}
	}

	private void OnClickCancel()
	{
		if (!currData.showCanelTip)
		{
			CloseView();
			return;
		}
		UIManager.Instance.ShowUI<UITip>().ShowTip(Singleton<LanguageManager>.Instance.GetTextByKey("key4"), Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_RandomNamedTip"), delegate
		{
			currData.action_callback?.Invoke(null, null);
			CloseView();
		}, null);
	}

	private void OnClickRandom()
	{
		(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(currData.child.sex == 1);
		if (canRandomX)
		{
			inputField_nameX.text = aRangeName.Item1;
		}
		inputField_nameM.text = aRangeName.Item2;
	}

	private void OnInputValueChangedX(string content)
	{
		if (CheckInputContentX(content))
		{
			currNameX = content;
		}
	}

	private void OnInputValueChangedM(string content)
	{
		if (CheckInputContentM(content))
		{
			currNameM = content;
		}
	}

	private bool CheckInputContentX(string content = null)
	{
		content = content ?? inputField_nameX.text;
		string text = CheckChinese(content);
		inputField_nameX.text = text;
		return text.Equals(content, StringComparison.Ordinal);
	}

	private bool CheckInputContentM(string content = null)
	{
		content = content ?? inputField_nameM.text;
		string text = CheckChinese(content);
		inputField_nameM.text = text;
		return text.Equals(content, StringComparison.Ordinal);
	}
}
