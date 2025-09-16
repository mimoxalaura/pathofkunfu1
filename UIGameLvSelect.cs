using System.Collections.Generic;
using System.Linq;
using Gamepad.Selectable;
using UnityEngine;
using UnityEngine.UI;

public class UIGameLvSelect : ViewMonoBehaviour
{
	public enum GameOption
	{
		SandBox,
		MonthDays,
		SuiJiNpcOver,
		JuQingNpcKill,
		NpcAmount,
		PregnancyTime,
		BattleTeamLimit,
		NpcGrowTime,
		__Max
	}

	[SerializeField]
	[BindField("bgImage/BackBtn")]
	private Button m_backBtn;

	[SerializeField]
	[BindField("bgImage/nextBtn")]
	private Button m_nextBtn;

	[SerializeField]
	[BindField("bgImage/Tip1")]
	private GameObject m_Tip1;

	[SerializeField]
	[BindField("bgImage/Tip2")]
	private GameObject m_Tip2;

	[SerializeField]
	[BindField("bgImage/Tip3")]
	private GameObject m_Tip3;

	[SerializeField]
	[BindField("bgImage/Tip0")]
	private GameObject m_Tip0;

	public List<Toggle> m_myAllToggle = new List<Toggle>();

	private Dictionary<GameOption, int> m_selectItem = new Dictionary<GameOption, int>();

	[SerializeField]
	private SelectableItem _selectableItem;

	[SerializeField]
	[BindField("bgImage/Scroll View/sandbox")]
	private Toggle toggle_sandbox;

	private Dictionary<GameOption, int> optionDefaultTable = new Dictionary<GameOption, int>
	{
		[GameOption.SandBox] = 0,
		[GameOption.MonthDays] = 0,
		[GameOption.SuiJiNpcOver] = 1,
		[GameOption.JuQingNpcKill] = 1,
		[GameOption.NpcAmount] = 0,
		[GameOption.PregnancyTime] = 1,
		[GameOption.BattleTeamLimit] = 0,
		[GameOption.NpcGrowTime] = 1
	};

	private void InitToggleDic()
	{
		m_selectItem.Clear();
		m_myAllToggle.Clear();
		Transform transform = base.transform.Find("bgImage/Scroll View/Viewport/Content");
		int num = 0;
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (!child.gameObject.activeSelf)
			{
				continue;
			}
			GameOption key = (GameOption)num;
			num++;
			if (key >= GameOption.__Max)
			{
				child.gameObject.SetActive(value: false);
				continue;
			}
			List<Toggle> list = child.GetComponentsInChildren<Toggle>(includeInactive: false).ToList();
			m_myAllToggle.AddRange(list);
			for (int j = 0; j < list.Count; j++)
			{
				int toggleIndex = j;
				Toggle toggle = list[toggleIndex];
				toggle.onValueChanged.AddListener(delegate(bool isOn)
				{
					OnToggleClick(toggle, isOn, key, toggleIndex);
				});
				if (optionDefaultTable.TryGetValue(key, out var value) && toggleIndex == value)
				{
					toggle.isOn = true;
					toggle.onValueChanged.Invoke(arg0: true);
				}
			}
		}
	}

	private void ConfirmOptionValue()
	{
		PlayerData createRolePlayer = Singleton<CreateRoleDataManager>.Instance.CreateRolePlayer;
		foreach (KeyValuePair<GameOption, int> item in m_selectItem)
		{
			GameOption key = item.Key;
			int value = item.Value;
			switch (key)
			{
			case GameOption.SandBox:
				createRolePlayer.isSandBoxMode = value == 1;
				break;
			case GameOption.MonthDays:
				createRolePlayer.day = value;
				break;
			case GameOption.SuiJiNpcOver:
				createRolePlayer.sjNpcOver = value;
				break;
			case GameOption.JuQingNpcKill:
				createRolePlayer.jqNpcSkill = value;
				break;
			case GameOption.NpcAmount:
				createRolePlayer.npcNum = value;
				break;
			case GameOption.PregnancyTime:
				createRolePlayer.pregnancyTime = value;
				break;
			case GameOption.BattleTeamLimit:
				createRolePlayer.teamCount = value;
				break;
			case GameOption.NpcGrowTime:
				createRolePlayer.npcGrowTimeOption = value;
				break;
			}
			LogTool.TLog($"创建新角色~ 环境设置：{key}：{value}");
		}
	}

	private void Start()
	{
		InitToggleDic();
		m_nextBtn.onClick.AddListener(delegate
		{
			if (Singleton<GDataManager>.Instance.IsDataLoadOver())
			{
				ConfirmOptionValue();
				UIManager.Instance.CloseUI<UIGameLvSelect>();
				UIManager.Instance.OpenUI<UIGameLvSelect2>();
			}
			else if (WordManager.Singleton.Open)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "Please wait", 0L);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, "数据还在加载中，请稍后重试！", 0L);
			}
		});
		m_backBtn.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI<UIGameLvSelect>();
			UIManager.Instance.OpenUI<UIGameLiChangSelect>();
		});
	}

	public void CheckTglEvent(int index)
	{
		m_myAllToggle[index].isOn = true;
		m_myAllToggle[index].onValueChanged.Invoke(arg0: true);
	}

	private void OnToggleClick(Toggle toggle, bool isOn, GameOption key, int toggleIndex)
	{
		ToggleItem component = toggle.transform.GetComponent<ToggleItem>();
		if ((bool)component)
		{
			component.SetTextShow(isOn);
		}
		m_selectItem[key] = toggleIndex;
	}
}
