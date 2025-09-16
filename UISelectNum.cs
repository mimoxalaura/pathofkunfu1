using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Gamepad.GamepadEventSystem;
using UnityEngine;
using UnityEngine.UI;

public class UISelectNum : ViewMonoBehaviour
{
	public class SelectNumInfo
	{
		public string titleStr = "选择数量";

		public string nameStr = "数额";

		public string comfirmStr = "确认";

		public int defaultNum = 1;

		public int minNum;

		public int maxNum = int.MaxValue;

		public GameObject go;

		public int pressStepNum = 1;

		public Action<int> action_callback;

		public SelectNumInfo()
		{
		}

		public SelectNumInfo(Action<int> action_callback)
		{
			this.action_callback = action_callback;
		}
	}

	private const string viewName = "UISelectNum";

	private const string patternNotNumber = "[^0-9]+";

	[SerializeField]
	[BindField("BG")]
	[Tooltip("背景图")]
	public Image iamge_bg;

	[SerializeField]
	[BindField("Win/Center/Title")]
	[Tooltip("标题")]
	public Text text_title;

	[SerializeField]
	[BindField("Win/Center/Input/Top/Text")]
	[Tooltip("数额名字")]
	public Text text_name;

	[SerializeField]
	[BindField("Win/Center/Button")]
	[Tooltip("确定按钮")]
	public Button btn_comfirm;

	[SerializeField]
	[BindField("Win/Center/Button/Text")]
	[Tooltip("确定按钮")]
	public Text text_comfirm;

	[SerializeField]
	[BindField("Win/Center/Input/Top/Button_add")]
	[Tooltip("增加按钮")]
	public Button btn_add;

	[SerializeField]
	[BindField("Win/Center/Input/Top/Button_sub")]
	[Tooltip("减少按钮")]
	public Button btn_sub;

	[SerializeField]
	[BindField("Win/Center/Input/Bottom/NumKey/Key (11)")]
	[Tooltip("回退按钮")]
	public Button btn_backspace;

	[SerializeField]
	[BindField("Win/Center/Input/InputField")]
	[Tooltip("输入框")]
	public InputField inputField_num;

	[SerializeField]
	[Tooltip("数字键盘")]
	public List<Button> list_numBtn;

	private static SelectNumInfo selectNumInfo;

	private int currNum;

	public static UISelectNum OpenView(SelectNumInfo info, int layer = 0)
	{
		if (info.action_callback == null)
		{
			Debug.LogError("SelectNumInfo 错误:" + info.ToJsonString());
		}
		selectNumInfo = info;
		Transform transform = UIManager.Instance.OpenUI("UISelectNum");
		if (layer != 0)
		{
			transform.GetComponent<Canvas>().sortingOrder = layer;
		}
		return transform.GetComponent<UISelectNum>();
	}

	public static UISelectNum OpenView(Action<int> action_callback)
	{
		return OpenView(new SelectNumInfo(action_callback));
	}

	public static void CloseView()
	{
		selectNumInfo = null;
		UIManager.Instance.CloseUI("UISelectNum");
	}

	public override void HandleEsc()
	{
		CloseView();
	}

	public void CloseWindow()
	{
		if (selectNumInfo.go != null)
		{
			GameEventManager.Instance.SetSelectGameObject(selectNumInfo.go);
		}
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
		InitView();
	}

	private void OnDisable()
	{
	}

	private void AddUIEvent()
	{
		btn_comfirm.onClick.AddListener(OnClickComfirm);
		ButtonExtension.Get(iamge_bg).AddClick(CloseView);
		ButtonExtension.Get(btn_backspace).AddClick(OnClickBack).AddPress(OnPressBack)
			.SetPressStep(1f, 0.5f, onlyOnce: true);
		ButtonExtension.Get(btn_add).AddClick(OnClickAdd).AddPress(OnPressAdd)
			.SetPressStep(0.1f);
		ButtonExtension.Get(btn_sub).AddClick(OnClickSub).AddPress(OnPressSub)
			.SetPressStep(0.1f);
		for (int i = 0; i < list_numBtn.Count; i++)
		{
			int keyNum = i;
			list_numBtn[i].onClick.AddListener(delegate
			{
				OnClickNumKey(keyNum);
			});
		}
		inputField_num.onValueChanged.AddListener(OnInputValueChanged);
	}

	private void RemoveUIEvent()
	{
		btn_comfirm.onClick.RemoveAllListeners();
		ButtonExtension.Get(iamge_bg).RemoveClick(CloseView);
		ButtonExtension.Get(btn_backspace).RemovePress(OnPressBack).RemoveClick(OnClickBack);
		ButtonExtension.Get(btn_add).RemovePress(OnPressAdd).RemoveClick(OnClickAdd);
		ButtonExtension.Get(btn_sub).RemovePress(OnPressSub).RemoveClick(OnClickSub);
		for (int i = 0; i < list_numBtn.Count; i++)
		{
			list_numBtn[i].onClick.RemoveAllListeners();
		}
		inputField_num.onValueChanged.RemoveListener(OnInputValueChanged);
	}

	private void InitView()
	{
		if (selectNumInfo != null)
		{
			text_comfirm.text = selectNumInfo.comfirmStr;
			text_name.text = selectNumInfo.nameStr;
			text_title.text = selectNumInfo.titleStr;
			SetCurrNum(selectNumInfo.defaultNum);
		}
	}

	private void OnClickComfirm()
	{
		if (CheckInputContent())
		{
			selectNumInfo.action_callback?.Invoke(GetCurrNum());
			if (selectNumInfo.go != null)
			{
				GameEventManager.Instance.SetSelectGameObject(selectNumInfo.go);
			}
			CloseView();
		}
	}

	private void OnPressAdd()
	{
		SetCurrNum(GetCurrNum() + selectNumInfo.pressStepNum);
	}

	private void OnPressSub()
	{
		SetCurrNum(GetCurrNum() - selectNumInfo.pressStepNum);
	}

	public void OnClickAdd()
	{
		SetCurrNum(GetCurrNum() + 1);
	}

	public void OnClickSub()
	{
		SetCurrNum(GetCurrNum() - 1);
	}

	public void OnClickBack()
	{
		SetCurrNum(GetCurrNum() / 10);
	}

	private void OnPressBack()
	{
		SetCurrNum(0);
	}

	private void OnClickNumKey(int numKey)
	{
		SetCurrNum(GetCurrNum() * 10 + numKey);
	}

	private void OnInputValueChanged(string content)
	{
		CheckInputContent(content);
	}

	private bool CheckInputContent(string content = null)
	{
		content = content ?? inputField_num.text;
		string text = Regex.Replace(content, "[^0-9]+", "");
		int.TryParse(text, out var result);
		SetCurrNum(result);
		return text.Equals(content, StringComparison.Ordinal);
	}

	private int GetCurrNum()
	{
		return currNum;
	}

	private void SetCurrNum(int num)
	{
		num = Mathf.Clamp(num, selectNumInfo.minNum, selectNumInfo.maxNum);
		currNum = num;
		inputField_num.text = currNum.ToString();
	}
}
