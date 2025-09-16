using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Common;
using DG.Tweening;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class UILogin : MonoBehaviour
{
	public class ServerZone
	{
		public int id { get; set; }

		public string zoneName { get; set; }

		public string zoneHost { get; set; }

		public int statusFlag { get; set; }

		public string characterName { get; set; }

		public string characterLevel { get; set; }

		public (string, string, string) GetZoneName()
		{
			string empty = string.Empty;
			string item = string.Empty;
			if (!string.IsNullOrEmpty(characterName))
			{
				empty = characterName;
				if (string.IsNullOrEmpty(characterLevel))
				{
					characterLevel = "0";
				}
				item = $"{characterLevel}级";
			}
			else
			{
				empty = "未创建角色";
			}
			return (zoneName, empty, item);
		}
	}

	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	public InputField[] inputFields;

	public Sprite[] FtSprites;

	public Image Ftimage;

	public DropdownServerList dropdownServerList;

	[SerializeField]
	private GameObject objImageLogo;

	[SerializeField]
	private GameObject objImageLogoFaXing;

	[SerializeField]
	private Image objImageLogoFaXingImage;

	[SerializeField]
	private GameObject videoLogo;

	[SerializeField]
	private Image imageLogo;

	[SerializeField]
	private Image imageLogoBg;

	private Transform _transform;

	[SerializeField]
	private Text m_verions;

	[SerializeField]
	private GameObject objAnimation;

	[SerializeField]
	private Transform transAnimation;

	[SerializeField]
	private Button btn_QQ;

	[SerializeField]
	private Button btn_Bilibili;

	[SerializeField]
	private Button btn_Weibo;

	[SerializeField]
	private Button btn_Wt;

	[SerializeField]
	private Button btn_Jh;

	[SerializeField]
	private Button btn_Gl;

	[SerializeField]
	private Button btn_JhClose;

	[SerializeField]
	private GameObject jhObj;

	[SerializeField]
	private Button btn_LsGx;

	[SerializeField]
	private Button btn_LsGxClose;

	[SerializeField]
	private GameObject lsGxObj;

	[SerializeField]
	private Image jhImage;

	[SerializeField]
	private Text gongGaoText;

	[SerializeField]
	private Text gongGaoHistoryText;

	[SerializeField]
	private Button btn_workshop;

	private bool isFirst;

	private List<ServerZone> listServerZone;

	private void Awake()
	{
		_transform = base.transform;
		isFirst = true;
	}

	private void OnDestroy()
	{
		_transform = null;
		objAnimation = null;
		transAnimation = null;
	}

	private void SetScale()
	{
		float x = _transform.localScale.x;
		if (x != 0f)
		{
			float num = (float)Screen.width / 2048f / x;
			transAnimation.localScale = new Vector3(num, num);
		}
	}

	private void Start()
	{
		SetScale();
		InitButtons();
		videoLogo.GetComponent<VideoPlayer>().targetTexture.Release();
		if (GameManager.IsFirstEnterGame)
		{
			objImageLogo.SetActive(value: true);
			LogoAnimation();
		}
		else
		{
			objImageLogo.SetActive(value: false);
			objImageLogoFaXing.SetActive(value: false);
			_transform.Find("Image/WinLogin/GameNotice").gameObject.SetActive(value: false);
		}
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.m_content = "1群 924797715(已满)\n2群 955023670(已满)\n3群 694299770(已满)\n4群 126092220(已满)\n5群 706496806(空位较多)\n6群 955749183(空位很多)";
		btn_QQ.GetComponent<CommonTips>().SetUiData(tipsShowContect);
		if (SteamHelper.IsGameLanguage(GameLanguage.tchinese))
		{
			btn_QQ.GetComponent<Image>().sprite = FtSprites[0];
			btn_Bilibili.GetComponent<Image>().sprite = FtSprites[1];
			btn_Weibo.GetComponent<Image>().sprite = FtSprites[2];
			Ftimage.GetComponent<Image>().sprite = FtSprites[3];
			jhImage.sprite = FtSprites[5];
			btn_QQ.onClick.AddListener(delegate
			{
				Application.OpenURL("https://discord.gg/J4srpJCHbB");
			});
			btn_Bilibili.onClick.AddListener(delegate
			{
				Application.OpenURL("https://x.com/CaptchaGame");
			});
			btn_Weibo.onClick.AddListener(delegate
			{
				Application.OpenURL("https://www.facebook.com/people/Path-of-Kung-Fu/61560466545661/");
			});
		}
		else
		{
			jhImage.sprite = FtSprites[4];
			btn_QQ.onClick.AddListener(delegate
			{
				Application.OpenURL("https://qm.qq.com/q/uTZNuUeUaA");
			});
			btn_Bilibili.onClick.AddListener(delegate
			{
				Application.OpenURL("https://space.bilibili.com/3546738067507620?spm_id_from=333.337.search-card.all.click");
			});
			btn_Weibo.onClick.AddListener(delegate
			{
				Application.OpenURL("https://weibo.com/u/7938611245");
			});
		}
		btn_Wt.onClick.AddListener(delegate
		{
			Application.OpenURL("https://docs.qq.com/form/page/DWERzanhKSk5ac2R0");
			OpenDialogDir.OpenWinFolder(Directory.GetParent(Application.persistentDataPath).FullName);
		});
		btn_Gl.onClick.AddListener(delegate
		{
			Application.OpenURL("https://wiki.biligame.com/pathofkungfu/%E6%AD%A6%E5%AD%A6%E7%AD%9B%E9%80%89");
		});
		btn_Jh.onClick.AddListener(delegate
		{
			jhObj.SetActive(value: true);
		});
		btn_JhClose.onClick.AddListener(delegate
		{
			jhObj.SetActive(value: false);
		});
		btn_LsGx.onClick.AddListener(delegate
		{
			lsGxObj.SetActive(value: true);
		});
		btn_LsGxClose.onClick.AddListener(delegate
		{
			lsGxObj.SetActive(value: false);
		});
		btn_workshop.gameObject.SetActive(MonoSingleton<SteamEntry>.Instance.Publish);
		btn_workshop.onClick.AddListener(delegate
		{
			UIWorkshopMain.OpenView();
		});
		List<string> list = Singleton<LanguageManager>.Instance.GetTextByKey("Version").ToStringList_2();
		if (list.Count >= 2)
		{
			Singleton<GDataManager>.Instance.m_version = list[1];
		}
		m_verions.text = "V" + Singleton<GDataManager>.Instance.m_version;
		AnnouncementData.GetCurrAnnouncement(delegate(string announcement)
		{
			if (!string.IsNullOrEmpty(announcement))
			{
				gongGaoText.text = announcement;
			}
		});
		AnnouncementData.GetCurrAnnouncementHistory(delegate(string announcement)
		{
			if (!string.IsNullOrEmpty(announcement))
			{
				gongGaoHistoryText.text = announcement;
			}
		});
	}

	private void LogoAnimation()
	{
		this.DelayDoSomething(3.8f, delegate
		{
			isFirst = false;
			objImageLogo.SetActive(value: false);
			objImageLogoFaXing.SetActive(value: true);
			StopCoroutine(IGSceenLightToBack());
			StartCoroutine(IGSceenLightToBack());
		});
	}

	private IEnumerator IGSceenLightToBack()
	{
		Color color1 = new Color(1f, 1f, 1f, 0f);
		Color endValue = new Color(1f, 1f, 1f, 1f);
		objImageLogoFaXingImage.color = color1;
		objImageLogoFaXingImage.DOColor(endValue, 2f);
		yield return new WaitForSeconds(2f);
		objImageLogoFaXingImage.DOColor(color1, 2f);
		yield return new WaitForSeconds(2f);
		objImageLogoFaXing.SetActive(value: false);
	}

	public bool HasLoginReady()
	{
		if (!objImageLogo.activeInHierarchy)
		{
			return !objImageLogoFaXing.activeInHierarchy;
		}
		return false;
	}

	private void ToWhite(Action callback)
	{
		imageLogo.color = Color.black;
		imageLogoBg.color = Color.black;
		DOTween.To(() => imageLogo.color, delegate(Color value)
		{
			imageLogo.color = value;
			imageLogoBg.color = value;
		}, Color.white, 1f).OnComplete(delegate
		{
			callback?.Invoke();
		});
	}

	private void ToBlack(Action callback)
	{
		imageLogo.color = Color.white;
		imageLogoBg.color = Color.white;
		DOTween.To(() => imageLogo.color, delegate(Color value)
		{
			imageLogo.color = value;
			imageLogoBg.color = value;
		}, Color.black, 1f).OnComplete(delegate
		{
			callback?.Invoke();
		});
	}

	public void PlayBgMusic()
	{
		if (SoundManager.Instance == null || !Singleton<GDataManager>.Instance.SettingDataLoaded)
		{
			this.DelayDoSomething(1f, delegate
			{
				PlayBgMusic();
			});
		}
		else
		{
			SoundManager.Instance.PlayBgMusicHome();
			InfoSettingData infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
			Screen.SetResolution(infoSettingData.weight, infoSettingData.height, infoSettingData.isFull);
		}
	}

	private void OnEnable()
	{
		GameManager.Instance.IsGameOver = false;
		GameManager.Instance.IsOnEndBattle = false;
		if (!isFirst && (bool)objAnimation)
		{
			objAnimation.SetActive(value: true);
		}
		ShowObj(4);
		GameManager.Instance.SetBgEffectState("loading", isShow: true);
		GameObject bgEffectState = GameManager.Instance.GetBgEffectState("loading");
		if ((bool)bgEffectState)
		{
			bgEffectState.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
		}
		PlayBgMusic();
	}

	private void LateUpdate()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && UIManager.Instance.HaveOpenUI("UISettingNew"))
		{
			UIManager.Instance.CloseUI("UISettingNew");
		}
	}

	private void OnDisable()
	{
		if (objAnimation != null)
		{
			objAnimation.SetActive(value: false);
		}
		GameManager.Instance.SetBgEffectState("loading", isShow: false);
	}

	private void InitButtons()
	{
		Button.ButtonClickedEvent onClick = buttons[0].onClick;
		onClick.RemoveAllListeners();
		onClick.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(buttons[0]);
		});
		Button.ButtonClickedEvent onClick2 = buttons[1].onClick;
		onClick2.RemoveAllListeners();
		onClick2.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(buttons[1]);
			Login();
		});
		Button.ButtonClickedEvent onClick3 = buttons[2].onClick;
		onClick3.RemoveAllListeners();
		onClick3.AddListener(delegate
		{
			buttons[2].enabled = false;
			ShowObj(1);
			buttons[2].enabled = true;
		});
		Button.ButtonClickedEvent onClick4 = buttons[3].onClick;
		onClick4.RemoveAllListeners();
		onClick4.AddListener(delegate
		{
			buttons[3].enabled = false;
			Register();
			buttons[3].enabled = true;
		});
		Button.ButtonClickedEvent onClick5 = buttons[4].onClick;
		onClick5.RemoveAllListeners();
		onClick5.AddListener(delegate
		{
			buttons[4].enabled = false;
			ShowObj(0);
			buttons[4].enabled = true;
		});
		Button.ButtonClickedEvent onClick6 = buttons[5].onClick;
		SpriteState spriteState = new SpriteState
		{
			highlightedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login02"),
			pressedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login02"),
			selectedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login02")
		};
		buttons[5].spriteState = spriteState;
		onClick6.RemoveAllListeners();
		onClick6.AddListener(EnterGame);
		Button.ButtonClickedEvent onClick7 = buttons[6].onClick;
		SpriteState spriteState2 = new SpriteState
		{
			highlightedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login04"),
			pressedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login04"),
			selectedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login04")
		};
		buttons[6].spriteState = spriteState2;
		onClick7.RemoveAllListeners();
		onClick7.AddListener(LoadGameSavaData);
		Button.ButtonClickedEvent onClick8 = buttons[7].onClick;
		SpriteState spriteState3 = new SpriteState
		{
			highlightedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login08"),
			pressedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login08"),
			selectedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login08")
		};
		buttons[7].spriteState = spriteState3;
		onClick8.RemoveAllListeners();
		onClick8.AddListener(OpenGameSetting);
		Button.ButtonClickedEvent onClick9 = buttons[8].onClick;
		onClick9.RemoveAllListeners();
		onClick9.AddListener(delegate
		{
		});
		Button.ButtonClickedEvent onClick10 = buttons[9].onClick;
		SpriteState spriteState4 = new SpriteState
		{
			highlightedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login06"),
			pressedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login06"),
			selectedSprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName("login06")
		};
		buttons[9].spriteState = spriteState4;
		onClick10.RemoveAllListeners();
		onClick10.AddListener(QuitGame);
	}

	public void EnterGame()
	{
		if (HasLoginReady())
		{
			GameManager.Instance.IsOnEndBattle = false;
			GamePlaySingleton<WorldEvolutionManager>.Instance.MakeRoleFirst = 1;
			if (MonoSingleton<ModActiveManager>.Instance.CheckActiveModsLoad())
			{
				StartCoroutine("CreateRoleData");
			}
		}
	}

	public void LoadGameSavaData()
	{
		if (HasLoginReady())
		{
			GameManager.Instance.IsOnEndBattle = false;
			if (MonoSingleton<ModActiveManager>.Instance.CheckActiveModsLoad())
			{
				Singleton<NpcManager>.Instance.ClearNpcListByFistGoMap();
				UIManager.Instance.CloseUI<UILogin>();
				UIManager.Instance.OpenUI("UIGameArchive").GetComponent<UIGameArchive>().LoginShowArchive();
			}
		}
	}

	public void OpenGameSetting()
	{
		if (HasLoginReady())
		{
			UIManager.Instance.CloseUI<UILogin>();
			UIManager.Instance.OpenUI("UISettingNew");
		}
	}

	public void QuitGame()
	{
		if (HasLoginReady())
		{
			Application.Quit();
		}
	}

	private void OnApplicationQuit()
	{
		Process.GetCurrentProcess().Kill();
	}

	private IEnumerator CreateRoleData()
	{
		yield return null;
		Singleton<NpcManager>.Instance.ClearNpcListByFistGoMap();
		objs[4].SetActive(value: false);
		UIManager.Instance.CloseUI<UILogin>();
		UIManager.Instance.OpenUI<UICreateRole>();
	}

	public void ShowObj(int index)
	{
		for (int i = 0; i < objs.Length; i++)
		{
			objs[i].SetActive(index == i);
		}
		switch (index)
		{
		case 0:
		{
			AccountData account = Singleton<GDataManager>.Instance.GetAccount();
			inputFields[0].text = account.account;
			inputFields[1].text = account.pwd;
			break;
		}
		case 1:
			inputFields[2].text = string.Empty;
			inputFields[3].text = string.Empty;
			inputFields[4].text = string.Empty;
			break;
		}
	}

	[Obsolete("对应的按钮已屏蔽")]
	private void OnEnterGame()
	{
		if (listServerZone != null && listServerZone.Count != 0)
		{
			ServerZone serverZone = listServerZone[dropdownServerList.value];
			Singleton<GDataManager>.Instance.hostId = serverZone.id;
			WebRequst.Instance.URLZoneServer = serverZone.zoneHost;
			if (string.IsNullOrEmpty(serverZone.characterName))
			{
				UIManager.Instance.OpenUI<UICreateRole>();
			}
		}
	}

	private void Login()
	{
		string text = inputFields[0].text.Trim();
		if (string.IsNullOrEmpty(text) || text.Length < 6 || text.Length > 20)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "请输入6~20位账号", 0L);
			return;
		}
		string text2 = inputFields[1].text.Trim();
		if (string.IsNullOrEmpty(text2) || text2.Length < 6 || text2.Length > 20)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "请输入6~20位密码", 0L);
		}
		else
		{
			Login(text, text2);
		}
	}

	public void Login(string loginName, string pwd)
	{
		WebRequst.Instance.Login(loginName, pwd, delegate
		{
			Singleton<GDataManager>.Instance.SaveAccount(loginName, pwd);
			GetServerList();
		});
	}

	private void Register()
	{
		string loginName = inputFields[2].text.Trim();
		if (string.IsNullOrEmpty(loginName) || loginName.Length < 6 || loginName.Length > 20)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "请输入6~20位账号", 0L);
			return;
		}
		string pwd = inputFields[3].text.Trim();
		if (string.IsNullOrEmpty(pwd) || pwd.Length < 6 || pwd.Length > 20)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "请输入6~20位密码", 0L);
			return;
		}
		string value = inputFields[4].text.Trim();
		if (string.IsNullOrEmpty(value) || !pwd.Equals(value))
		{
			UIManager.Instance.ShowGetItemAddToList(null, "两次密码不一致", 0L);
			return;
		}
		WebRequst.Instance.Register(loginName, pwd, delegate
		{
			Login(loginName, pwd);
		});
	}

	public void GetServerList()
	{
		WebRequst.Instance.ServerList(delegate(JObject jObj)
		{
			ShowObj(2);
			JArray jArray = JArray.FromObject(jObj["data"]);
			listServerZone = jArray.ToList<ServerZone>();
			listServerZone.Sort(delegate(ServerZone a, ServerZone b)
			{
				if (!string.IsNullOrEmpty(a.characterName))
				{
					if (!string.IsNullOrEmpty(b.characterName))
					{
						return b.id - a.id;
					}
					return -1;
				}
				return string.IsNullOrEmpty(b.characterName) ? (-1) : (a.id - b.id);
			});
			int value = listServerZone.Count - 1;
			List<DropdownServerList.OptionDataDave> list = new List<DropdownServerList.OptionDataDave>(listServerZone.Count);
			for (int num = 0; num < listServerZone.Count; num++)
			{
				(string, string, string) zoneName = listServerZone[num].GetZoneName();
				DropdownServerList.OptionDataDave item = new DropdownServerList.OptionDataDave(zoneName.Item1, zoneName.Item2, zoneName.Item3);
				list.Add(item);
				if (!string.IsNullOrEmpty(zoneName.Item3))
				{
					value = num;
				}
			}
			dropdownServerList.options.Clear();
			dropdownServerList.AddOptions(list);
			dropdownServerList.value = value;
		});
	}
}
