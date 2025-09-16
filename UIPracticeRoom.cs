using System;
using System.Collections;
using System.Collections.Generic;
using ActionFrame.Runtime;
using Gamepad;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIPracticeRoom : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Btn_Bg")]
	private Button btn_Bg;

	[SerializeField]
	[BindField("Btn_PracticeSetting")]
	private Button btn_PracticeSetting;

	[SerializeField]
	[BindField("Go_SettingPanel")]
	private GameObject go_SettingPanel;

	[SerializeField]
	[BindField("Drop_Attribute")]
	private Dropdown drop_Attribute;

	[SerializeField]
	[BindField("Toggle_SuperArmor")]
	private Toggle toggle_SuperArmor;

	[SerializeField]
	[BindField("Drop_Countdown")]
	private Dropdown drop_Countdown;

	[SerializeField]
	[BindField("Btn_Summon")]
	private Button btn_Summon;

	[SerializeField]
	[BindField("Btn_ExitBattle")]
	private Button btn_ExitBattle;

	[SerializeField]
	[BindField("Txt_TotalDamage")]
	private Text txt_TotalDamage;

	[SerializeField]
	[BindField("Txt_Countdown")]
	private Text txt_Countdown;

	private PracticeRoomSettingData settingData = Singleton<GDataManager>.Instance.practiceRoomSettingData;

	private BattleDungeon dungeon;

	private int curSelectAttribute;

	private int curSelectCountdown;

	private bool isSuperArmor;

	private ESkeletonAnimation curWoodenDummy;

	private Coroutine countDownCoroutine;

	private int totalDamage;

	public bool IsShow { get; private set; }

	private void Start()
	{
		EventSystem.Bind<OnHurtedEventArgs>(EventName.OnHurted, OnHurted);
		btn_Bg.onClick.AddListener(delegate
		{
			ShowSettingPanel(isShow: false);
		});
		btn_PracticeSetting.onClick.AddListener(delegate
		{
			ShowSettingPanel(!go_SettingPanel.activeSelf);
		});
		btn_Summon.onClick.AddListener(OnBtnSummonClick);
		btn_ExitBattle.onClick.AddListener(delegate
		{
			ShowSettingPanel(isShow: false);
			base.transform.parent.parent.gameObject.SetActive(value: false);
			BattleARPG.Instance.callbackOnBattleEnd?.Invoke(obj: true);
		});
		List<string> list = new List<string>();
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("None");
		list.Add(textByKey);
		foreach (int item in settingData.attributeRange)
		{
			AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(item);
			list.Add(jingjieData.name);
		}
		drop_Attribute.ClearOptions();
		drop_Attribute.AddOptions(list);
		drop_Attribute.onValueChanged.AddListener(delegate(int index)
		{
			curSelectAttribute = index;
		});
		List<string> cdList = new List<string>();
		cdList.Add(textByKey);
		foreach (int item2 in settingData.countdownRange)
		{
			cdList.Add($"{item2}s");
		}
		drop_Countdown.ClearOptions();
		drop_Countdown.AddOptions(cdList);
		drop_Countdown.onValueChanged.AddListener(delegate(int index)
		{
			if (index > 0)
			{
				string s = cdList[index].Remove(cdList[index].Length - 1, 1);
				curSelectCountdown = int.Parse(s) * 1000;
			}
			else
			{
				curSelectCountdown = 0;
			}
		});
		toggle_SuperArmor.onValueChanged.AddListener(delegate(bool isOn)
		{
			isSuperArmor = isOn;
		});
	}

	public void OnAttribute()
	{
	}

	public void OnDestroy()
	{
		EventSystem.UnBind<OnHurtedEventArgs>(EventName.OnHurted, OnHurted);
	}

	public void RefreshView(BattleDungeon dungeon)
	{
		this.dungeon = dungeon;
		ShowSettingPanel(isShow: true);
	}

	private void RefreshTotalDamage()
	{
		txt_TotalDamage.text = totalDamage.ToString();
	}

	public void ShowSettingPanel(bool isShow)
	{
		IsShow = isShow;
		if (IsShow)
		{
			BattleARPG.Instance.Pause();
		}
		else
		{
			BattleARPG.Instance.Resume();
		}
		MonoSingleton<GameInputManager>.Instance.isShowBattleMuTouRen = isShow;
		btn_Bg.gameObject.SetActive(IsShow);
		go_SettingPanel.gameObject.SetActive(IsShow);
	}

	private void StartCountdown()
	{
		countDownCoroutine = StartCoroutine(Countdown());
	}

	private void CancelCountdown()
	{
		if (countDownCoroutine != null)
		{
			StopCoroutine(countDownCoroutine);
			countDownCoroutine = null;
		}
	}

	private IEnumerator Countdown()
	{
		WaitForSeconds wait001s = new WaitForSeconds(0.01f);
		long totalMillisecondsByDateTime = TimeUtil.GetTotalMillisecondsByDateTime(TimeUtil.GetLocalTime());
		long targetTimeStamp = totalMillisecondsByDateTime + curSelectCountdown;
		while (CalCountdown(targetTimeStamp) > 0)
		{
			yield return wait001s;
		}
		txt_Countdown.text = "00:00:00";
		DestroyCurWoodenDummy();
		CancelCountdown();
	}

	private long CalCountdown(long targetTimeStamp)
	{
		long totalMillisecondsByDateTime = TimeUtil.GetTotalMillisecondsByDateTime(TimeUtil.GetLocalTime());
		long num = targetTimeStamp - totalMillisecondsByDateTime;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(num);
		txt_Countdown.text = timeSpan.ToString("mm\\:ss\\:ff");
		return num;
	}

	private void DestroyCurWoodenDummy()
	{
		if (!(curWoodenDummy == null))
		{
			UnityEngine.Object.Destroy(curWoodenDummy._transform.parent.gameObject);
			dungeon.DungeonRuntimeData.actors.RemoveAt(1);
			curWoodenDummy = null;
		}
	}

	private void OnBtnSummonClick()
	{
		CancelCountdown();
		ShowSettingPanel(isShow: false);
		totalDamage = 0;
		RefreshTotalDamage();
		if (curSelectCountdown == 0)
		{
			txt_Countdown.gameObject.SetActive(value: false);
		}
		else
		{
			txt_Countdown.gameObject.SetActive(value: true);
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(curSelectCountdown);
			txt_Countdown.text = timeSpan.ToString("mm\\:ss\\:ff");
		}
		BattleARPG.Instance.Dungeon.UiComboCounter.ResetCombo();
		if (curWoodenDummy != null)
		{
			DestroyCurWoodenDummy();
		}
		int id = ((curSelectAttribute != 0) ? settingData.monsterTeamIdList[curSelectAttribute - 1] : settingData.monsterTeamIdList[0]);
		BattleData battleData = BattleDataHelper.GenBattleDataListByMonsterTeam(Singleton<GDataManager>.Instance.GetMonsterTeamDataById(id), jqNpc: false).Item1[1];
		curWoodenDummy = dungeon.CreateActor(battleData, battleData.LocalPos);
		curWoodenDummy.PlayIdle();
		curWoodenDummy.transform.parent.GetComponent<EnemyLogic>().Play = false;
		if (isSuperArmor)
		{
			curWoodenDummy.AddBuffBati(float.MaxValue);
		}
	}

	private void OnHurted(OnHurtedEventArgs eventArgs)
	{
		if (!(eventArgs.hurter != curWoodenDummy))
		{
			if (curSelectCountdown > 0 && countDownCoroutine == null && curWoodenDummy != null)
			{
				StartCountdown();
			}
			totalDamage += eventArgs.damage;
			RefreshTotalDamage();
			if (eventArgs.hurter.IsDead())
			{
				OnWoodenDummyDead();
			}
		}
	}

	private void OnWoodenDummyDead()
	{
		CancelCountdown();
	}
}
