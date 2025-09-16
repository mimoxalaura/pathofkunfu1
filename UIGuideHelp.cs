using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIGuideHelp : ViewMonoBehaviour
{
	private enum EHelpType
	{
		武学帮助,
		战斗帮助,
		轻功帮助,
		Max
	}

	[SerializeField]
	[BindField("BgImage/btn_Left")]
	private Button btn_Left;

	[SerializeField]
	[BindField("BgImage/btn_Right")]
	private Button btn_Right;

	[SerializeField]
	[BindField("BgImage/btn_Close")]
	private Button btn_Close;

	[SerializeField]
	[BindField("BgImage/txt_Page")]
	private Text txt_Page;

	[SerializeField]
	[BindField("BgImage/txt_Title")]
	private Text txt_Title;

	[SerializeField]
	[BindField("BgImage/trans_ToggleTips/Toggle/Background/Checkmark")]
	private Image img_CurHelp;

	[SerializeField]
	[BindField("BgImage/trans_HelpToggs")]
	private ToggleGroup tg_HelpType;

	[SerializeField]
	[Tooltip("武学帮助")]
	private List<Sprite> spriteListWuxue;

	[SerializeField]
	[Tooltip("战斗帮助")]
	private List<Sprite> spriteListFight;

	[Tooltip("轻功帮助")]
	[SerializeField]
	private List<Sprite> spriteListQinggong;

	private List<string> toggleTitles = new List<string> { "武学学习和使用方法说明", "战斗教程", "轻功教程" };

	private EHelpType curHelpType;

	private List<Sprite> listSprites = new List<Sprite>();

	private int curHelpIndex;

	private int curHelpCount;

	private void Awake()
	{
		btn_Close.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UIGuideHelp");
		});
		btn_Left.onClick.RemoveAllListeners();
		btn_Left.onClick.AddListener(delegate
		{
			curHelpIndex--;
			if (curHelpIndex < 0)
			{
				curHelpIndex = listSprites.Count - 1;
			}
			UpdateTypeTips();
		});
		btn_Right.onClick.RemoveAllListeners();
		btn_Right.onClick.AddListener(delegate
		{
			curHelpIndex++;
			if (curHelpIndex >= listSprites.Count)
			{
				curHelpIndex = 0;
			}
			UpdateTypeTips();
		});
		InitToggleTypes();
	}

	private void OnEnable()
	{
		tg_HelpType.SetAllTogglesOff();
		Toggle component = tg_HelpType.transform.GetChild(0).GetComponent<Toggle>();
		if (component != null)
		{
			component.isOn = true;
			component.onValueChanged?.Invoke(arg0: true);
		}
	}

	private void InitToggleTypes()
	{
		tg_HelpType.transform.SimplePool(3, delegate(Transform item, int idx)
		{
			Text component = item.FindChildByName("Label").GetComponent<Text>();
			EHelpType eHelpType = (EHelpType)idx;
			component.text = eHelpType.ToString();
			Toggle component2 = item.GetComponent<Toggle>();
			component2.onValueChanged.RemoveAllListeners();
			component2.onValueChanged.AddListener(delegate(bool ison)
			{
				if (ison)
				{
					curHelpType = (EHelpType)idx;
					curHelpIndex = 0;
					switch (curHelpType)
					{
					case EHelpType.武学帮助:
						listSprites = spriteListWuxue;
						break;
					case EHelpType.战斗帮助:
						listSprites = spriteListFight;
						break;
					case EHelpType.轻功帮助:
						listSprites = spriteListQinggong;
						break;
					}
					UpdateTypeTips();
				}
			});
		});
	}

	private void UpdateTypeTips()
	{
		txt_Title.text = toggleTitles[(int)curHelpType];
		txt_Page.text = $"{curHelpIndex + 1}/{listSprites.Count}";
		img_CurHelp.sprite = listSprites[curHelpIndex];
	}
}
