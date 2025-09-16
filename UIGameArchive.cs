using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Gamepad;
using Gamepad.GamepadEventSystem;
using IEvent;
using UI.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIGameArchive : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("BtnBack")]
	private Button m_backBtn;

	[SerializeField]
	[BindField("bgImage/zd")]
	private UIGameArchiveItem m_ziArchiveItem;

	[SerializeField]
	[BindField("bgImage/VerticalScrollView/Viewport/Content")]
	private Transform m_archiveItemList;

	[SerializeField]
	[BindField("bgImage/VerticalScrollView/Viewport/Content/item")]
	private UIGameArchiveItem m_archiveItem;

	[SerializeField]
	[BindField("kong")]
	private GameObject m_kong;

	[SerializeField]
	[BindField("bgImage/AutoSava/SavaList/Viewport/Content")]
	private Transform savaListTrans;

	[SerializeField]
	[BindField("bgImage/VerticalScrollView/Viewport/Content/go_NewArchive")]
	private GameObject go_NewArchive;

	[SerializeField]
	[BindField("bgImage/VerticalScrollView/Viewport/Content/go_NewArchive/btn_NewArchive")]
	private Button btn_NewArchive;

	[SerializeField]
	[BindField("bgImage/mask")]
	private GameObject m_mask;

	[SerializeField]
	[BindField("bgImage/Btns/Save")]
	private GameObject saveObj;

	[SerializeField]
	[BindField("bgImage/Btns/Read")]
	private GameObject readObj;

	[SerializeField]
	[BindField("bgImage/Btns/Btn_Setting")]
	private GameObject settingObj;

	[SerializeField]
	[BindField("bgImage/Btns/Btn_Setting")]
	private Button m_btn_goSetting;

	private List<GameObject> m_allObjList = new List<GameObject>();

	private ArchiveOpType _curArchiveOpType = ArchiveOpType.Read;

	private SystemMenuViewData _viewData;

	[SerializeField]
	private GamepadUI _gamepadUI;

	private bool bSaving;

	private int saveErrorCode;

	private bool bEditingArchiveData;

	public ArchiveOpType CurArchiveOpType
	{
		get
		{
			return _curArchiveOpType;
		}
		set
		{
			_curArchiveOpType = value;
		}
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
		Singleton<GDataManager>.Instance.canReadDangAn = 1;
		bEditingArchiveData = false;
		InitData();
		InitSavaData();
		_gamepadUI.SetShowGameArchive(CurArchiveOpType == ArchiveOpType.Read);
		EventSystem.Bind<int>(EventName.OnComeGetData_2, OnSelectTf);
		EventSystem.Bind<int>(EventName.UIArchiveNoCheck, OnUIArchiveNoCheck);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int>(EventName.OnComeGetData_2, OnSelectTf);
		EventSystem.UnBind<int>(EventName.UIArchiveNoCheck, OnUIArchiveNoCheck);
	}

	private void Start()
	{
		base.transform.Find("bgImage/VerticalScrollView").GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;
		m_archiveItemList.GetComponent<RectTransform>().DOLocalMoveY(0f, 1f).SetDelay(0.2f);
		m_backBtn.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UIGameArchive");
			if (BattleARPG.Instance != null)
			{
				BattleARPG.Instance.Resume();
			}
			else
			{
				EventSystem.Fire(EventName.SetLockRun, arg1: true);
				if (GameManager.Instance.IsGameOver)
				{
					if (_viewData == null)
					{
						_viewData = new SystemMenuViewData();
					}
					_viewData.IsBattle = false;
					_viewData.MenuType = ESystemMenuType.Dead;
					UIManager.Instance.ShowUI<UISystemMenu>(_viewData);
				}
				if (CurArchiveOpType == ArchiveOpType.Login)
				{
					UIManager.Instance.OpenUI<UILogin>();
				}
			}
		});
		btn_NewArchive.onClick.AddListener(delegate
		{
			if (MonoSingleton<ResManager>.Instance.UploadArchive())
			{
				bSaving = true;
				StartCoroutine(CoPlayAnim());
			}
			else
			{
				UITip uITip = UIManager.Instance.ShowUI<UITip>();
				GameObject gameObject = btn_NewArchive.gameObject;
				uITip.ShowTip("提示", "档案存储中，请稍后再试", null, null, hideCancelBtn: true, isUp: false, gameObject, gameObject);
			}
		});
		m_btn_goSetting.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI("UIGameArchive");
			UISettingsNew component = UIManager.Instance.OpenUI("UISettingNew").GetComponent<UISettingsNew>();
			if (IsBattling())
			{
				component.GetComponent<Canvas>().sortingOrder = 20000;
			}
		});
	}

	private IEnumerator CoPlayAnim()
	{
		WaitForSeconds waitSec = new WaitForSeconds(1f);
		while (true)
		{
			btn_NewArchive.GetComponentInChildren<Text>().text = "存档中";
			btn_NewArchive.GetComponentInChildren<Text>().DOText("存档中。。。", 1f);
			yield return waitSec;
		}
	}

	private void OnDestroy()
	{
		bSaving = false;
		bEditingArchiveData = false;
		_viewData = null;
	}

	private void OnSelectTf(int id)
	{
		saveErrorCode = id;
		bEditingArchiveData = true;
		InitData();
		InitSavaData();
		if (base.gameObject.activeInHierarchy && MonoSingleton<ResManager>.Instance.GetArchiveList.Count > 0)
		{
			GameEventManager.Instance.SetSelectGameObject(m_ziArchiveItem.gameObject);
		}
	}

	private void OnUIArchiveNoCheck(int id)
	{
	}

	private void Update()
	{
		if (bEditingArchiveData)
		{
			bEditingArchiveData = false;
			StopAllCoroutines();
			this.DelayDoSomething(1f, delegate
			{
				btn_NewArchive.GetComponentInChildren<Text>().text = "点击储存档案";
			});
			if (saveErrorCode == 0)
			{
				InitData();
			}
			else
			{
				bSaving = false;
			}
		}
	}

	private void InitData()
	{
		List<ArchiveData> getArchiveList = MonoSingleton<ResManager>.Instance.GetArchiveList;
		m_allObjList.ClearObjList();
		m_ziArchiveItem.gameObject.SetActive(value: false);
		int num = 0;
		for (int num2 = getArchiveList.Count - 1; num2 >= 0; num2--)
		{
			if (!string.IsNullOrEmpty(getArchiveList[num2].name))
			{
				if (getArchiveList[num2].id == MonoSingleton<ResManager>.Instance.autoArchiveNum - 1)
				{
					if (m_ziArchiveItem != null)
					{
						m_ziArchiveItem.gameObject.SetActive(value: true);
						m_ziArchiveItem.InitData(getArchiveList[num2], CurArchiveOpType);
					}
				}
				else if (getArchiveList[num2].id >= MonoSingleton<ResManager>.Instance.autoArchiveNum && (getArchiveList[num2].playerId <= 10000 || getArchiveList[num2].playerId > MonoSingleton<ResManager>.Instance.autoSavaEndID))
				{
					GameObject gameObject = Object.Instantiate(m_archiveItem.gameObject);
					gameObject.transform.SetParent(m_archiveItemList, worldPositionStays: false);
					gameObject.name = getArchiveList[num2].id.ToString();
					gameObject.SetActive(value: true);
					if (bSaving && num2 == getArchiveList.Count - 1)
					{
						gameObject.transform.localScale = new Vector3(0.1f, 0.1f);
						gameObject.transform.DOScale(Vector3.one, 1f).OnKill(delegate
						{
							bSaving = false;
							btn_NewArchive.GetComponentInChildren<Text>().text = "点击生成新存档";
						});
					}
					UIGameArchiveItem component = gameObject.GetComponent<UIGameArchiveItem>();
					if ((bool)component)
					{
						component.InitData(getArchiveList[num2], CurArchiveOpType);
					}
					num++;
					m_allObjList.Add(gameObject);
				}
			}
		}
		if (CurArchiveOpType == ArchiveOpType.Save)
		{
			go_NewArchive.SetActive(value: true);
			go_NewArchive.transform.SetAsFirstSibling();
		}
		m_kong.SetActive(num == 0);
		SetActiveObj();
	}

	private void InitSavaData()
	{
		List<ArchiveData> savaDataList = MonoSingleton<ResManager>.Instance.GetArchiveList.FindAll((ArchiveData data) => data.playerId > 10000 && data.playerId <= MonoSingleton<ResManager>.Instance.autoSavaEndID);
		savaDataList.Sort((ArchiveData a, ArchiveData b) => a.id.CompareTo(b.id));
		savaListTrans.SimplePool(savaDataList.Count, delegate(Transform item, int index)
		{
			item.gameObject.SetActive(index < 8);
			UIGameArchiveItem component = item.GetComponent<UIGameArchiveItem>();
			if (component != null)
			{
				component.InitData(savaDataList[index], CurArchiveOpType);
			}
		});
	}

	public void SetActiveObj()
	{
		if (saveObj != null)
		{
			saveObj.SetActive(CurArchiveOpType == ArchiveOpType.Save);
		}
		if (readObj != null)
		{
			readObj.SetActive(CurArchiveOpType != ArchiveOpType.Save);
		}
		if (settingObj != null)
		{
			settingObj.SetActive(value: false);
		}
	}

	private bool IsBattling()
	{
		return BattleARPG.Instance != null;
	}

	public void ShowAddNewArchive(bool bShow = true)
	{
		CurArchiveOpType = ((!bShow) ? ArchiveOpType.Read : ArchiveOpType.Save);
		go_NewArchive.SetActive(bShow);
		if (bShow)
		{
			go_NewArchive.transform.SetAsFirstSibling();
		}
		UpdateArchiveItem();
		SetActiveObj();
	}

	private void UpdateArchiveItem()
	{
		m_ziArchiveItem.SetArchiveOpType(CurArchiveOpType);
		for (int i = 0; i < m_allObjList.Count; i++)
		{
			UIGameArchiveItem component = m_allObjList[i].GetComponent<UIGameArchiveItem>();
			if (component != null)
			{
				component.SetArchiveOpType(CurArchiveOpType);
			}
		}
		for (int j = 0; j < savaListTrans.childCount; j++)
		{
			UIGameArchiveItem component2 = savaListTrans.GetChild(j).GetComponent<UIGameArchiveItem>();
			if (component2 != null)
			{
				component2.SetArchiveOpType(CurArchiveOpType);
			}
		}
	}

	public void LoginShowArchive()
	{
		CurArchiveOpType = ArchiveOpType.Login;
		go_NewArchive.SetActive(value: false);
		UpdateArchiveItem();
		SetActiveObj();
	}
}
