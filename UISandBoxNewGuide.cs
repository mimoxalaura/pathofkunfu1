using System.Collections.Generic;
using System.Linq;
using GProject;
using UnityEngine;
using UnityEngine.UI;

public class UISandBoxNewGuide : ViewMonoBehaviour
{
	public static UISandBoxNewGuide Instance;

	public UIComboVideo videoPlayer;

	public Button btn_close;

	public Button btn_confirm;

	public GameObject go_tipWin;

	public GameObject go_tipCh;

	public GameObject go_tipEn;

	public Button btn_tipWinclose;

	public Transform tran_WeaponItemRoot;

	private WeaponTypeSmall currSelectWeponType;

	private UISandBoxNewGuide_WeaponItem currSelectWeponItem;

	private List<UISandBoxNewGuide_WeaponItem> weaponItems;

	public static UISandBoxNewGuide OpenView()
	{
		Instance = UIManager.Instance.OpenUI<UISandBoxNewGuide>().GetComponent<UISandBoxNewGuide>();
		return Instance;
	}

	public static void CloseView(bool destory = true)
	{
		UIManager.Instance.CloseUI<UISandBoxNewGuide>(destory);
		Instance = null;
	}

	private void InitTipWin()
	{
		go_tipWin.SetActive(value: true);
		bool flag = SteamHelper.IsGameLanguage(GameLanguage.tchinese) || SteamHelper.IsGameLanguage(GameLanguage.schinese);
		go_tipCh.SetActive(flag);
		go_tipEn.SetActive(!flag);
		btn_tipWinclose.onClick.AddListener(delegate
		{
			go_tipWin.SetActive(value: false);
		});
	}

	private void InitWeaponItems()
	{
		weaponItems = tran_WeaponItemRoot.GetComponentsInChildren<UISandBoxNewGuide_WeaponItem>(includeInactive: false).ToList();
	}

	public void OnSelectWeaponItem(WeaponTypeSmall selectType)
	{
		if (currSelectWeponType == selectType)
		{
			return;
		}
		currSelectWeponType = selectType;
		foreach (UISandBoxNewGuide_WeaponItem weaponItem in weaponItems)
		{
			weaponItem.SetSelectState(weaponItem.weaponType == currSelectWeponType);
			if (weaponItem.weaponType == currSelectWeponType)
			{
				currSelectWeponItem = weaponItem;
			}
		}
		SetVideoPlayer();
	}

	private void SetVideoPlayer()
	{
		videoPlayer.Play(currSelectWeponItem.videoClipId);
	}

	private void Awake()
	{
		InitWeaponItems();
		OnSelectWeaponItem(WeaponTypeSmall.拳掌);
		InitTipWin();
	}

	private void Start()
	{
		btn_close.onClick.AddListener(OnClickClose);
		btn_confirm.onClick.AddListener(OnClickConfirm);
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnClickClose()
	{
		CloseView();
	}

	private void OnClickConfirm()
	{
		CloseView();
		GamePlaySingleton<SandBoxManager>.Instance.OnNewGuideSelectWeapon(currSelectWeponType);
	}
}
