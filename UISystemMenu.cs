using System.IO;
using Common;
using IEvent;
using Manager;
using UI.Data;
using UnityEngine;
using UnityEngine.UI;

public class UISystemMenu : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("BgImage/Menus/btn_BattleHelp")]
	private Button btn_BattleHelp;

	[SerializeField]
	[BindField("BgImage/Menus/btn_ReturnGame")]
	private Button btn_ReturnGame;

	[SerializeField]
	[BindField("BgImage/Menus/btn_SaveArchive")]
	private Button btn_SaveArchive;

	[SerializeField]
	[BindField("BgImage/Menus/btn_ReadArchive")]
	private Button btn_ReadArchive;

	[SerializeField]
	[BindField("BgImage/Menus/btn_Setting")]
	private Button btn_Setting;

	[SerializeField]
	[BindField("BgImage/Menus/btn_Quit")]
	private Button btn_Quit;

	[SerializeField]
	[BindField("BgImage/mod")]
	private Button btn_mod;

	[SerializeField]
	[BindField("BgImage/logPath")]
	private Button btn_logPath;

	private ESystemMenuType _menuType;

	private bool _isBattle;

	public override void OnAwake()
	{
		InitButtons();
	}

	public override void OnShow(ViewData data = null)
	{
		if (data != null)
		{
			SystemMenuViewData systemMenuViewData = (SystemMenuViewData)data;
			_isBattle = systemMenuViewData.IsBattle;
			_menuType = systemMenuViewData.MenuType;
		}
		ResumeGame();
		ShowButtons();
		btn_mod.gameObject.SetActive(Singleton<GDataManager>.Instance.playerData.activeModList.Count > 0);
	}

	public override void OnHide()
	{
		ResumeGame(isResumeTime: true);
	}

	private void ResumeGame(bool isResumeTime = false)
	{
		if (_isBattle)
		{
			if (BattleARPG.Instance != null)
			{
				BattleARPG.Instance.shakeCamera.StopShake();
			}
		}
		else if (isResumeTime)
		{
			Time.timeScale = 1f;
		}
		else
		{
			Time.timeScale = 0f;
		}
	}

	private void ShowButtons()
	{
		switch (_menuType)
		{
		case ESystemMenuType.Normal:
			btn_BattleHelp.gameObject.SetActive(value: false);
			btn_ReturnGame.gameObject.SetActive(value: true);
			btn_SaveArchive.gameObject.SetActive(value: true);
			btn_ReadArchive.gameObject.SetActive(value: true);
			btn_Setting.gameObject.SetActive(value: true);
			btn_Quit.gameObject.SetActive(value: true);
			break;
		case ESystemMenuType.Dead:
			btn_BattleHelp.gameObject.SetActive(value: false);
			btn_ReturnGame.gameObject.SetActive(value: false);
			btn_SaveArchive.gameObject.SetActive(value: false);
			btn_Setting.gameObject.SetActive(value: false);
			btn_ReadArchive.gameObject.SetActive(value: false);
			btn_Quit.gameObject.SetActive(value: true);
			break;
		case ESystemMenuType.Battle:
			btn_BattleHelp.gameObject.SetActive(value: true);
			btn_ReturnGame.gameObject.SetActive(value: true);
			btn_SaveArchive.gameObject.SetActive(value: false);
			btn_Setting.gameObject.SetActive(value: false);
			btn_ReadArchive.gameObject.SetActive(value: true);
			btn_Quit.gameObject.SetActive(value: true);
			break;
		}
	}

	public ESystemMenuType GetMenuType()
	{
		return _menuType;
	}

	private void InitButtons()
	{
		btn_mod.onClick.AddListener(delegate
		{
			UIActiveModOnPlayer.OpenView(Singleton<GDataManager>.Instance.playerData.activeModList);
		});
		btn_logPath.onClick.AddListener(OpenLogPath);
		btn_BattleHelp.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UISystemMenu");
			if (_isBattle && !(BattleARPG.Instance == null))
			{
				BattleARPG.Instance.ShowHelp();
			}
		});
		btn_ReturnGame.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UISystemMenu");
			if (_isBattle)
			{
				if (!(BattleARPG.Instance == null))
				{
					BattleARPG.Instance.Resume();
				}
			}
			else
			{
				EventSystem.Fire(EventName.SetLockRun, arg1: true);
			}
		});
		btn_SaveArchive.onClick.AddListener(delegate
		{
			if (GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty)
			{
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("DisableSaveArchiveTips");
				UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
				UIManager.Instance.CloseUI("UISystemMenu");
			}
			else if (!SandBoxManager.isSandBoxMode && (!Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon || !Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue))
			{
				UIManager.Instance.ShowGetItemAddToList(null, "新手引导过后才能进行此操作", 0L);
				UIManager.Instance.CloseUI("UISystemMenu");
			}
			else
			{
				UIMain uI = UIManager.Instance.GetUI<UIMain>();
				if ((uI != null && uI.IsInPlot()) || MTaskManager.IsOnMTaskTrigger())
				{
					UIManager.Instance.ShowGetItemAddToList(null, "剧情中无法存档", 0L);
					UIManager.Instance.CloseUI("UISystemMenu");
				}
				else
				{
					UIManager.Instance.CloseUI("UISystemMenu");
					UIManager.Instance.OpenUI("UIGameArchive").GetComponent<UIGameArchive>().ShowAddNewArchive();
				}
			}
		});
		btn_ReadArchive.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UISystemMenu");
			UIGameArchive component = UIManager.Instance.OpenUI("UIGameArchive").GetComponent<UIGameArchive>();
			component.ShowAddNewArchive(bShow: false);
			if (_isBattle)
			{
				component.GetComponent<Canvas>().sortingOrder = 20000;
			}
		});
		btn_Setting.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UISystemMenu");
			UIManager.Instance.OpenUI("UISettingNew");
		});
		btn_Quit.onClick.AddListener(delegate
		{
			if (GameManager.Instance.IsGameOver)
			{
				Singleton<GDataManager>.Instance.ExitGame();
			}
			else
			{
				UITip uITip = UIManager.Instance.ShowUI<UITip>();
				if (uITip != null)
				{
					uITip.ShowTip(WordManager.Singleton.Open ? "Tips" : "提示", WordManager.Singleton.Open ? "Exit to StartPanel?" : "是否退出游戏进入登录界面？", delegate
					{
						UIManager.Instance.CloseUI("UISystemMenu");
						if (_isBattle && BattleARPG.Instance != null)
						{
							BattleARPG.Instance.Resume();
						}
						Singleton<GDataManager>.Instance.ExitGame();
					}, delegate
					{
						UIManager.Instance.CloseUI("UISystemMenu");
						if (_isBattle)
						{
							if (!(BattleARPG.Instance == null))
							{
								BattleARPG.Instance.Resume();
							}
						}
						else
						{
							EventSystem.Fire(EventName.SetLockRun, arg1: true);
						}
					});
					_ = _isBattle;
				}
			}
		});
	}

	private void OpenLogPath()
	{
		OpenDialogDir.OpenWinFolder(Directory.GetParent(Application.persistentDataPath).FullName);
	}
}
