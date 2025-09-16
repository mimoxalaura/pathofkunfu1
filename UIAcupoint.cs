using System;
using System.Collections.Generic;
using System.Linq;
using Gamepad.GamepadEventSystem;
using Manager;
using Rewired;
using UI.PopWin;
using UI.UIComVideoContent;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIAcupoint : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("MusclesOrVeinsMainContent")]
	private GameObject musclesOrVeinsMainContentTrans;

	[SerializeField]
	[BindField("TglGroup")]
	private Transform m_tglGroup;

	[SerializeField]
	[BindField("BtnViewContent")]
	private Transform m_btnViewContent;

	[SerializeField]
	[BindField("AcupointContent/AcupointList")]
	private Transform m_acupointNodeListTrans;

	[SerializeField]
	[BindField("BtnJinMaiChongHole")]
	private Button m_btnJinMaiChongHole;

	[SerializeField]
	[BindField("BtnHelper")]
	private Button btnHelper;

	[SerializeField]
	[BindField("JinMaiContent")]
	private GameObject m_jinmaiContentTrans;

	[SerializeField]
	[BindField("JinMaiContent/txtDes")]
	private Text m_jinmaiContentTxtName;

	[SerializeField]
	[BindField("JinMaiContent/AtWillBtn")]
	private Button m_atWillBtn;

	[SerializeField]
	[BindField("JinMaiContent/Content")]
	private Transform m_hexagonContent;

	[SerializeField]
	[BindField("JinMaiContent/ChangeHexagonContent")]
	private GameObject m_changeHexagon;

	[SerializeField]
	[BindField("JinMaiContent/ChangeHexagonContent/ChangeType_1")]
	private Button m_changeType_1_Btn;

	[SerializeField]
	[BindField("JinMaiContent/ChangeHexagonContent/ChangeType_2")]
	private Button m_changeType_2_Btn;

	[SerializeField]
	[BindField("JinMaiContent/ChangeHexagonContent/ChangeType_3")]
	private Button m_changeType_3_Btn;

	[SerializeField]
	[BindField("JinMaiContent/PulseProbingContent")]
	private GameObject m_pulseProbing;

	[SerializeField]
	[BindField("JinMaiContent/PulseProbingContent/LockBtn")]
	private Button m_pulseProbingBtn;

	[SerializeField]
	[BindField("JinMaiContent/ChongHoleContent")]
	private Transform m_chongHoleContentTrans;

	[SerializeField]
	[BindField("JinMaiContent/FXChongHoleContent")]
	private Transform m_fxChongHoleContentTrans;

	[SerializeField]
	[BindField("JinMaiContent/ShowTip")]
	private CommonTips m_showTipsObj;

	[SerializeField]
	[BindField("JinMaiContent/BtnHongHole")]
	private Button m_btnHongHole;

	[SerializeField]
	[BindField("JinMaiContent/BtnBack")]
	private Button m_btnBack;

	[SerializeField]
	[BindField("XWTrans")]
	private Transform xwTrans;

	[SerializeField]
	[BindField("XWTrans/txtNum")]
	private Text m_txtNum;

	public GameObject m_tipsViewObj;

	public Transform m_chongHoleFinishView;

	public Button m_chongHoleBtnClose;

	public Transform m_musclesOrVeinsChongHoleView;

	private bool m_hasPlayer;

	private bool m_isBack;

	private int m_curAcupointIndex;

	private int m_consumeXiuWeiNum;

	private NPCData m_npcData;

	private CollateralsData m_collateralsData;

	private AcupointData m_curSelectAcupointConfig;

	private HexagonItem m_curSelectHexagonItem;

	private int m_meridianTypeIndex;

	private int m_meridianIndex;

	public static GameObject _selectableItem;

	private bool hasChongHole;

	public static bool isReStar;

	public bool ChangeUI => m_isBack;

	public override void OnAwake()
	{
		m_btnJinMaiChongHole.onClick.RemoveAllListeners();
		m_btnJinMaiChongHole.onClick.AddListener(OnMusclesOrVeinsChongHole);
		m_changeType_1_Btn.onClick.RemoveAllListeners();
		m_changeType_1_Btn.onClick.AddListener(OnChangeHexagonStyle);
		m_changeType_2_Btn.onClick.RemoveAllListeners();
		m_changeType_2_Btn.onClick.AddListener(OnClockwiseChangeHexagonEulerAngle);
		m_changeType_3_Btn.onClick.RemoveAllListeners();
		m_changeType_3_Btn.onClick.AddListener(OnAnticlockwiseChangeHexagonEulerAngle);
		m_pulseProbingBtn.onClick.RemoveAllListeners();
		m_pulseProbingBtn.onClick.AddListener(OnPulseProbingClick);
		m_atWillBtn.onClick.RemoveAllListeners();
		m_atWillBtn.onClick.AddListener(OnAtWillClick);
		m_btnBack.onClick.RemoveAllListeners();
		m_btnBack.onClick.AddListener(delegate
		{
			OnCloseChongHoleSubWindowClick();
		});
		m_chongHoleBtnClose.onClick.RemoveAllListeners();
		m_chongHoleBtnClose.onClick.AddListener(delegate
		{
			m_chongHoleFinishView.gameObject.SetActive(value: false);
		});
		btnHelper.GetComponent<CommonTips>().onPointEnter = delegate
		{
			UIVideoContent component = UIManager.Instance.OpenUI("UIComVideoContent").GetComponent<UIVideoContent>();
			if (component != null)
			{
				component.Play("Meridians");
			}
		};
	}

	public override void OnShow(ViewData data = null)
	{
		if (data != null)
		{
			PageContentViewData pageContentViewData = (PageContentViewData)data;
			m_hasPlayer = pageContentViewData.NpcData == null;
			m_npcData = pageContentViewData.NpcData;
			m_meridianTypeIndex = pageContentViewData.MeridianType;
			m_meridianIndex = pageContentViewData.MeridianIndex;
		}
		m_isBack = false;
		_selectableItem = null;
		m_curAcupointIndex = 0;
		m_consumeXiuWeiNum = 0;
		m_jinmaiContentTrans.SetActive(value: false);
		musclesOrVeinsMainContentTrans.SetActive(value: true);
		m_changeHexagon.SetActive(value: false);
		m_pulseProbing.SetActive(value: false);
		m_tipsViewObj.SetActive(value: false);
		m_musclesOrVeinsChongHoleView.gameObject.SetActive(value: false);
		m_chongHoleFinishView.gameObject.SetActive(value: false);
		ShowTip();
		ShowDesTip();
		InitToggleState();
		UpdateXiuWeiCount();
		base.gameObject.SetActive(value: true);
		GameEventManager.Instance.AddButtonDownInputEvent(NiXuanAccupoint, GameEventManager.Instance.UIEvents[12]);
		GameEventManager.Instance.AddButtonDownInputEvent(SunXuanAccupoint, GameEventManager.Instance.UIEvents[11]);
		GameEventManager.Instance.AddButtonDownInputEvent(ChangeAccupoint, GameEventManager.Instance.UIEvents[10]);
	}

	public override void OnHide()
	{
		base.gameObject.SetActive(value: false);
		GameEventManager.Instance.RemoveInputEvent(NiXuanAccupoint);
		GameEventManager.Instance.RemoveInputEvent(SunXuanAccupoint);
		GameEventManager.Instance.RemoveInputEvent(ChangeAccupoint);
	}

	private void SunXuanAccupoint(InputActionEventData eventData)
	{
		if (m_changeHexagon.activeInHierarchy)
		{
			OnAnticlockwiseChangeHexagonEulerAngle();
		}
	}

	private void NiXuanAccupoint(InputActionEventData eventData)
	{
		if (m_changeHexagon.activeInHierarchy)
		{
			OnClockwiseChangeHexagonEulerAngle();
		}
	}

	private void ChangeAccupoint(InputActionEventData eventData)
	{
		if (m_changeHexagon.activeInHierarchy)
		{
			OnChangeHexagonStyle();
		}
	}

	public void BackEcsHandler(Action callBack = null)
	{
		if (UIManager.Instance.HasOpenUI<UICollect>())
		{
			return;
		}
		if (UIManager.Instance.HaveOpenUI("UIChongHoleTip"))
		{
			UIManager.Instance.CloseUI("UIChongHoleTip");
		}
		if (m_jinmaiContentTrans.activeSelf)
		{
			if (m_tipsViewObj.activeSelf)
			{
				m_tipsViewObj.SetActive(value: false);
			}
			OnCloseChongHoleSubWindowClick(isClick: true);
			m_jinmaiContentTrans.SetActive(value: false);
			musclesOrVeinsMainContentTrans.SetActive(value: true);
			if (_selectableItem != null)
			{
				GameEventManager.Instance.SetSelectGameObject(_selectableItem);
			}
		}
		else
		{
			callBack?.Invoke();
		}
	}

	private void InitToggleState()
	{
		for (int i = 0; i < m_tglGroup.childCount; i++)
		{
			int index = i;
			Transform child = m_tglGroup.GetChild(i);
			child.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
			child.GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					m_meridianTypeIndex = index;
					m_meridianIndex = 0;
					SetToggleSelectState(m_tglGroup, index);
					SetAcupointInfo(index);
				}
			});
		}
		SetToggleSelectState(m_tglGroup, m_meridianTypeIndex);
		SetAcupointInfo(m_meridianTypeIndex);
	}

	private void SetToggleSelectState(Transform parent, int index)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			ToggleItem component = parent.GetChild(i).GetComponent<ToggleItem>();
			component.SetTextShow(index == i);
			component.GetComponent<Toggle>().isOn = i == index;
		}
	}

	private void SetAcupointInfo(int type)
	{
		List<CollateralsData> mCollateralsDataDic = Singleton<GDataManager>.Instance.m_collateralsDataDic.Values.ToList().FindAll((CollateralsData data) => data.type == type + 1);
		if (m_meridianIndex > mCollateralsDataDic.Count)
		{
			m_meridianIndex = 0;
		}
		for (int num = 0; num < m_btnViewContent.childCount; num++)
		{
			int index = num;
			Transform child = m_btnViewContent.GetChild(num);
			ToggleItem component = child.GetComponent<ToggleItem>();
			child.gameObject.SetActive(num < mCollateralsDataDic.Count);
			if (num < mCollateralsDataDic.Count)
			{
				if (WordManager.Singleton.Open)
				{
					component.SetText(mCollateralsDataDic[num].nameEnglish);
				}
				else
				{
					component.SetText(mCollateralsDataDic[num].name);
				}
			}
			child.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
			child.GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					m_meridianIndex = index;
					SetToggleSelectState(m_btnViewContent, index);
					SetAcupointState(mCollateralsDataDic[index]);
				}
			});
		}
		m_btnViewContent.GetChild(m_meridianIndex).GetComponent<Toggle>().isOn = true;
		SetToggleSelectState(m_btnViewContent, m_meridianIndex);
		if (mCollateralsDataDic.Count > 0)
		{
			SetAcupointState(mCollateralsDataDic[m_meridianIndex]);
		}
	}

	private void SetAcupointState(CollateralsData acupointData)
	{
		m_collateralsData = acupointData;
		Singleton<UIAcupointManager>.Instance.CreateTendonsItem(m_acupointNodeListTrans, 1, acupointData, m_npcData, AcupointNodeEvent);
		ChangeMusclesOrVeinsChongHoleBtnState(Singleton<UIAcupointManager>.Instance.GetMusclesOrVeinsChongHoleState(acupointData, m_npcData));
	}

	private void UpdateXiuWeiCount()
	{
		long xiuWei = Singleton<GDataManager>.Instance.playerData.xiuWei;
		m_txtNum.text = xiuWei.ToString();
	}

	private bool ChangeHexagonXiuWeiNum(int xiuwei)
	{
		if (Singleton<GDataManager>.Instance.playerData.xiuWei < xiuwei)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("key8");
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			return false;
		}
		Singleton<GDataManager>.Instance.playerData.xiuWei -= xiuwei;
		m_consumeXiuWeiNum += xiuwei;
		UpdateXiuWeiCount();
		return true;
	}

	private void ChangeMusclesOrVeinsChongHoleBtnState(int state = 0)
	{
		for (int i = 0; i < m_btnJinMaiChongHole.transform.childCount; i++)
		{
			m_btnJinMaiChongHole.transform.GetChild(i).gameObject.SetActive(i == 2 && state == 2);
		}
		if (state == 2)
		{
			TipsShowContect tipsShowContect = new TipsShowContect();
			tipsShowContect.m_title = m_collateralsData.name;
			if (WordManager.Singleton.Open)
			{
				tipsShowContect.m_content = m_collateralsData.tip2;
			}
			else
			{
				tipsShowContect.m_content = m_collateralsData.tip;
			}
			m_btnJinMaiChongHole.GetComponent<CommonTips>().SetUiData(tipsShowContect);
		}
		else
		{
			m_btnJinMaiChongHole.GetComponent<CommonTips>().ClearUiData();
		}
	}

	private void SetFinishAcupoint()
	{
		if (m_hasPlayer)
		{
			if (Singleton<GDataManager>.Instance.playerData.acupointDataList == null)
			{
				Singleton<GDataManager>.Instance.playerData.acupointDataList = new List<int>();
			}
			if (!Singleton<GDataManager>.Instance.playerData.acupointDataList.Contains(m_curSelectAcupointConfig.id))
			{
				Singleton<GDataManager>.Instance.playerData.acupointDataList.Add(m_curSelectAcupointConfig.id);
			}
		}
		else
		{
			if (m_npcData.acupointDataList == null)
			{
				m_npcData.acupointDataList = new List<int>();
			}
			if (!m_npcData.acupointDataList.Contains(m_curSelectAcupointConfig.id))
			{
				m_npcData.acupointDataList.Add(m_curSelectAcupointConfig.id);
			}
		}
	}

	private void ForceFinishAcupoint(AcupointData acupointData)
	{
		Dictionary<int, bool> dataList = ((m_npcData == null) ? Singleton<GDataManager>.Instance.playerData.m_auxiliaryState : m_npcData.m_auxiliaryState);
		if (acupointData != null && acupointData.auxiliary != null)
		{
			acupointData.auxiliary.ToIntList(';').ForEach(delegate(int id)
			{
				dataList.TryAdd(id, value: true);
			});
		}
	}

	private void ShowAcupointChongHoleView(bool isShow, AcupointData data, Transform chongHoleTrans = null, Transform fxChongHoleTrans = null)
	{
		if (!isShow)
		{
			chongHoleTrans = m_chongHoleContentTrans;
			fxChongHoleTrans = m_fxChongHoleContentTrans;
		}
		if (!(chongHoleTrans == null) && !(fxChongHoleTrans == null))
		{
			Text component = chongHoleTrans.Find("txtTips").GetComponent<Text>();
			if (WordManager.Singleton.Open)
			{
				component.text = data.tip1.Replace("内功攻击", "ATTACK").Replace("外功攻击", "ATTACK").Replace("气血上限", "Max HP")
					.Replace("内劲增长", "Inner Power Growth")
					.Replace("体力上限", "Max Stamina")
					.Replace("体力回复", "Stamina Recovery")
					.Replace("反伤", "Damage Reflection");
			}
			else
			{
				component.text = data.tip1;
			}
			SetAuxiliaryAttributeData(isShow, data, fxChongHoleTrans);
		}
	}

	private void SetAuxiliaryAttributeData(bool isShow, AcupointData data, Transform fxChongHoleTrans)
	{
		if (fxChongHoleTrans == null)
		{
			return;
		}
		Transform transform = fxChongHoleTrans.Find("FXContent");
		string[] array = data.auxiliary.Split(";");
		Dictionary<int, bool> dictionary = ((m_npcData == null) ? Singleton<GDataManager>.Instance.playerData.m_auxiliaryState : m_npcData.m_auxiliaryState);
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			child.gameObject.SetActive(value: false);
			if (data.auxiliary != null && i < array.Length && !string.IsNullOrEmpty(array[i]))
			{
				child.gameObject.SetActive(value: true);
				Text component = child.Find("txtTips").GetComponent<Text>();
				string text = (dictionary.ContainsKey(int.Parse(array[i])) ? Singleton<GDataManager>.Instance.m_auxiliaryDataDic[int.Parse(array[i])].tip : string.Empty);
				if (!isShow)
				{
					text = Singleton<GDataManager>.Instance.m_auxiliaryDataDic[int.Parse(array[i])].tip;
					child.GetChild(0).gameObject.SetActive(!dictionary.ContainsKey(int.Parse(array[i])));
					child.GetChild(1).gameObject.SetActive(dictionary.ContainsKey(int.Parse(array[i])));
				}
				component.text = text;
			}
		}
	}

	private void ShowDesTip()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.m_title = Singleton<LanguageManager>.Instance.GetTextByKey("AcupointShowTipTitle");
		tipsShowContect.m_content = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("AcupointShowTips"), "\n", "\n", "\n", "\n", "\n", "\n", "\n", "\n");
		m_showTipsObj.SetUiData(tipsShowContect);
	}

	private void ShowTip()
	{
	}

	private void ChangeSubWindowActive(bool isShow)
	{
		m_pulseProbing.SetActive(!isShow);
		m_changeHexagon.SetActive(isShow);
		GameObject obj = (isShow ? m_changeHexagon : m_pulseProbing);
		obj.transform.position = m_curSelectHexagonItem.transform.position;
		obj.transform.localPosition += new Vector3(200f, 0f, 0f);
	}

	private void ShowAcupointStartChongHoleView(AcupointItem acupointItem, AcupointData acupointConfig)
	{
		if (hasChongHole)
		{
			return;
		}
		UIChongHoleTip uIChongHoleTip = UIManager.Instance.ShowUI<UIChongHoleTip>();
		if (uIChongHoleTip != null)
		{
			m_curSelectAcupointConfig = acupointConfig;
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("ChongHoleTitleTxt");
			string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("ManualChongHoleTxt");
			string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("ForcedChongHoleTxt");
			uIChongHoleTip.SetTipData(string.Format(textByKey, m_collateralsData.name), textByKey2, string.Format(textByKey3, acupointConfig.ChongHoleCount), delegate
			{
				ForcedChongHole(acupointItem, acupointConfig);
			}, delegate
			{
				ManualChongHole(acupointConfig);
			}, delegate
			{
				GameEventManager.Instance.isShowTip = false;
			});
		}
	}

	private void ForcedChongHole(AcupointItem acupointItem, AcupointData acupointConfig)
	{
		if (Singleton<GDataManager>.Instance.playerData.xiuWei < acupointConfig.ChongHoleCount)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("key8");
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			return;
		}
		hasChongHole = true;
		Singleton<PlayerDataManager>.Instance.ShowUICollect(SliderType.ChongHole, 3f, delegate
		{
			UITipChongHoleFinish component = UIManager.Instance.OpenUI("UITipChongHoleFinish").GetComponent<UITipChongHoleFinish>();
			if (component != null)
			{
				SetFinishAcupoint();
				ForceFinishAcupoint(acupointConfig);
				ChangeHexagonXiuWeiNum(acupointConfig.ChongHoleCount);
				acupointItem.SetUIInfo(2, isShowTips: true, acupointConfig);
				component.ShowChongHoleFinishView(acupointConfig, m_npcData, delegate
				{
					hasChongHole = false;
					if (Singleton<UIAcupointManager>.Instance.MusclesOrVeinsChongHoleState(m_collateralsData, m_npcData))
					{
						MusclesOrVerinsFinish();
					}
				});
				ChangeMusclesOrVeinsChongHoleBtnState(Singleton<UIAcupointManager>.Instance.GetMusclesOrVeinsChongHoleState(m_collateralsData, m_npcData));
			}
		});
	}

	private void ManualChongHole(AcupointData acupointConfig)
	{
		m_isBack = true;
		m_consumeXiuWeiNum = 0;
		if (!Singleton<GDataManager>.Instance.playerData.AcupointTipStack)
		{
			Singleton<GDataManager>.Instance.playerData.AcupointTipStack = true;
			m_tipsViewObj.SetActive(value: true);
		}
		else
		{
			GameEventManager.Instance.SetSelectGameObject(m_hexagonContent.GetChild(0).gameObject);
		}
		musclesOrVeinsMainContentTrans.SetActive(value: false);
		m_jinmaiContentTrans.SetActive(value: true);
		m_jinmaiContentTxtName.text = "【" + acupointConfig.name + "】";
		ShowAcupointChongHoleView(isShow: false, acupointConfig);
		Singleton<UIAcupointManager>.Instance.SetAcupointPos(acupointConfig, m_hexagonContent.GetChild(0), m_hexagonContent, OnSelectClick, OnChongHoleClick);
	}

	private void ReStartChonghole(AcupointItem acupointItem, AcupointData acupointConfig)
	{
		UITip uITip = UIManager.Instance.ShowUI<UITip>();
		if ((bool)uITip)
		{
			isReStar = true;
			uITip.ShowTip(Singleton<LanguageManager>.Instance.GetTextByKey("key4"), Singleton<LanguageManager>.Instance.GetTextByKey("ReChongHoleTipTxt"), delegate
			{
				isReStar = false;
				m_curSelectAcupointConfig = acupointConfig;
				ManualChongHole(acupointConfig);
			}, delegate
			{
				isReStar = false;
			}, hideCancelBtn: false, isUp: false, acupointItem.gameObject, acupointItem.gameObject);
		}
	}

	private void ShowMusclesOrVeinsChongHoleView()
	{
		Singleton<UIAcupointManager>.Instance.m_allAcupointFinishNode.ClearObjList();
		m_musclesOrVeinsChongHoleView.Find("AcupointList");
		Transform transform = m_musclesOrVeinsChongHoleView.Find("TxtContent");
		Button component = m_musclesOrVeinsChongHoleView.Find("BtnAtWill").GetComponent<Button>();
		string[] array = m_collateralsData.tip.Split(";");
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).gameObject.SetActive(i < array.Length);
			if (i < array.Length)
			{
				transform.GetChild(i).gameObject.SetActive(!string.IsNullOrEmpty(array[i]));
				transform.GetChild(i).GetComponent<Text>().text = array[i];
			}
		}
		component.onClick.RemoveAllListeners();
		component.onClick.AddListener(delegate
		{
			m_musclesOrVeinsChongHoleView.gameObject.SetActive(value: false);
		});
	}

	private void AcupointNodeEvent(int index)
	{
		if (m_npcData != null && !m_npcData.IsOnPlayerTeam())
		{
			return;
		}
		m_curAcupointIndex = index;
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("AcupointAttributeTipTxt");
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("AcupointTipsTxt");
		Singleton<LanguageManager>.Instance.GetTextByKey("AcupointFinishTipsTxt");
		AcupointItem component = Singleton<UIAcupointManager>.Instance.m_allNodeItem[index].GetComponent<AcupointItem>();
		AcupointData acupointConfig = Singleton<GDataManager>.Instance.m_acupointDataDic[int.Parse(component.name)];
		if ((m_hasPlayer ? Singleton<GDataManager>.Instance.playerData.attribute : m_npcData.attribute) < m_collateralsData.open)
		{
			AttributeData attributeData = Singleton<GDataManager>.Instance.m_attributeDataDic[m_collateralsData.open + 1];
			UIManager.Instance.ShowGetItemAddToList(null, string.Format(textByKey, attributeData.name), 0L);
		}
		else if (component.GetNodeState() == 0)
		{
			ShowAcupointStartChongHoleView(component, acupointConfig);
		}
		else if (component.GetNodeState() == 1)
		{
			AcupointItem component2 = Singleton<UIAcupointManager>.Instance.m_allNodeItem[index - 1].GetComponent<AcupointItem>();
			if (component2.GetNodeState() == 2)
			{
				ShowAcupointStartChongHoleView(component, acupointConfig);
				return;
			}
			AcupointData value;
			bool flag = Singleton<GDataManager>.Instance.m_acupointDataDic.TryGetValue(Convert.ToInt32(component2.name), out value);
			UIManager.Instance.ShowGetItemAddToList(null, string.Format(textByKey2, flag ? value.name : string.Empty), 0L);
		}
		else
		{
			ReStartChonghole(component, acupointConfig);
		}
	}

	private void OnSelectClick(HexagonItem hexagonItem)
	{
		m_pulseProbing.SetActive(value: false);
		m_changeHexagon.SetActive(value: false);
		int siblingIndex = hexagonItem.transform.GetSiblingIndex();
		for (int i = 0; i < m_hexagonContent.childCount; i++)
		{
			HexagonItem component = m_hexagonContent.GetChild(i).GetComponent<HexagonItem>();
			component.SetSelectActive(isShow: false);
			if (siblingIndex == i && hexagonItem.HexagonStyle == 0)
			{
				m_curSelectHexagonItem = hexagonItem;
				component.SetSelectActive(isShow: true);
				bool isShow = hexagonItem.HexagonStyle != 0 || hexagonItem.LineStyleActive;
				ChangeSubWindowActive(isShow);
			}
		}
	}

	private void OnChangeHexagonStyle()
	{
		if (m_curSelectHexagonItem == null || !ChangeHexagonXiuWeiNum(m_curSelectAcupointConfig.yjXw))
		{
			return;
		}
		int randomLineStyle = Singleton<UIAcupointManager>.Instance.GetRandomLineStyle();
		m_curSelectHexagonItem.LineStyle = randomLineStyle;
		m_curSelectHexagonItem.ChangeHexagonEulerAngle(isRest: true);
		Singleton<UIAcupointManager>.Instance.ChangeHexagonChongHole(m_npcData);
		SetAuxiliaryAttributeData(isShow: false, m_curSelectAcupointConfig, m_fxChongHoleContentTrans);
		if (!Singleton<UIAcupointManager>.Instance.AllHexagonChongHoleFinsh())
		{
			return;
		}
		List<Vector2> auxiliaryHexagonV = Singleton<UIAcupointManager>.Instance.GetAuxiliaryHexagonV2();
		for (int i = 0; i < auxiliaryHexagonV.Count; i++)
		{
			if (Singleton<UIAcupointManager>.Instance.AllAuxiliaryHexagonChongHoleFinsh(auxiliaryHexagonV[i], m_npcData))
			{
				continue;
			}
			int auxiliaryHexagonID = Singleton<UIAcupointManager>.Instance.GetAuxiliaryHexagonID(auxiliaryHexagonV[i]);
			if (auxiliaryHexagonID > 0)
			{
				if (m_hasPlayer)
				{
					Singleton<GDataManager>.Instance.playerData.m_auxiliaryState.Remove(auxiliaryHexagonID);
				}
				else
				{
					m_npcData.m_auxiliaryState.Remove(auxiliaryHexagonID);
				}
			}
		}
		OnChongHoleClick();
	}

	private void OnClockwiseChangeHexagonEulerAngle()
	{
		OnChangeHexagonEulerAngle(isClockwise: true);
	}

	private void OnAnticlockwiseChangeHexagonEulerAngle()
	{
		OnChangeHexagonEulerAngle();
	}

	private void OnChangeHexagonEulerAngle(bool isClockwise = false)
	{
		if (m_curSelectHexagonItem == null || !ChangeHexagonXiuWeiNum(m_curSelectAcupointConfig.tgXw))
		{
			return;
		}
		m_curSelectHexagonItem.ChangeHexagonEulerAngle(isRest: false, isClockwise);
		Singleton<UIAcupointManager>.Instance.ChangeHexagonChongHole(m_npcData);
		SetAuxiliaryAttributeData(isShow: false, m_curSelectAcupointConfig, m_fxChongHoleContentTrans);
		if (!Singleton<UIAcupointManager>.Instance.AllHexagonChongHoleFinsh())
		{
			return;
		}
		List<Vector2> auxiliaryHexagonV = Singleton<UIAcupointManager>.Instance.GetAuxiliaryHexagonV2();
		for (int i = 0; i < auxiliaryHexagonV.Count; i++)
		{
			if (Singleton<UIAcupointManager>.Instance.AllAuxiliaryHexagonChongHoleFinsh(auxiliaryHexagonV[i], m_npcData))
			{
				continue;
			}
			int auxiliaryHexagonID = Singleton<UIAcupointManager>.Instance.GetAuxiliaryHexagonID(auxiliaryHexagonV[i]);
			if (auxiliaryHexagonID > 0)
			{
				if (m_hasPlayer)
				{
					Singleton<GDataManager>.Instance.playerData.m_auxiliaryState.Remove(auxiliaryHexagonID);
				}
				else
				{
					m_npcData.m_auxiliaryState.Remove(auxiliaryHexagonID);
				}
			}
		}
		OnChongHoleClick();
	}

	private void OnPulseProbingClick()
	{
		if (m_curSelectHexagonItem == null || !ChangeHexagonXiuWeiNum(m_curSelectAcupointConfig.jsXw))
		{
			return;
		}
		m_curSelectHexagonItem.LineStyleActive = true;
		ChangeSubWindowActive(isShow: true);
		m_curSelectHexagonItem.ChangeHexagonEulerAngle(isRest: true);
		Singleton<UIAcupointManager>.Instance.ChangeHexagonChongHole(m_npcData);
		SetAuxiliaryAttributeData(isShow: false, m_curSelectAcupointConfig, m_fxChongHoleContentTrans);
		if (!Singleton<UIAcupointManager>.Instance.AllHexagonChongHoleFinsh())
		{
			return;
		}
		List<Vector2> auxiliaryHexagonV = Singleton<UIAcupointManager>.Instance.GetAuxiliaryHexagonV2();
		for (int i = 0; i < auxiliaryHexagonV.Count; i++)
		{
			if (Singleton<UIAcupointManager>.Instance.AllAuxiliaryHexagonChongHoleFinsh(auxiliaryHexagonV[i], m_npcData))
			{
				continue;
			}
			int auxiliaryHexagonID = Singleton<UIAcupointManager>.Instance.GetAuxiliaryHexagonID(auxiliaryHexagonV[i]);
			if (auxiliaryHexagonID > 0)
			{
				if (m_hasPlayer)
				{
					Singleton<GDataManager>.Instance.playerData.m_auxiliaryState.Remove(auxiliaryHexagonID);
				}
				else
				{
					m_npcData.m_auxiliaryState.Remove(auxiliaryHexagonID);
				}
			}
		}
		OnChongHoleClick();
	}

	private void OnAtWillClick()
	{
		if (!(m_curSelectHexagonItem == null))
		{
			if (m_changeHexagon.activeSelf)
			{
				m_changeHexagon.SetActive(value: false);
			}
			if (m_pulseProbing.activeSelf)
			{
				m_pulseProbing.SetActive(value: false);
			}
			m_curSelectHexagonItem.SetSelectActive(isShow: false);
		}
	}

	private void OnChongHoleClick()
	{
		Singleton<PlayerDataManager>.Instance.ShowUICollect(SliderType.ChongHole, 3f, delegate
		{
			UITipChongHoleFinish component = UIManager.Instance.OpenUI("UITipChongHoleFinish").GetComponent<UITipChongHoleFinish>();
			if (component != null)
			{
				m_isBack = false;
				m_pulseProbing.SetActive(value: false);
				m_changeHexagon.SetActive(value: false);
				m_jinmaiContentTrans.gameObject.SetActive(value: false);
				musclesOrVeinsMainContentTrans.SetActive(value: true);
				Singleton<UIAcupointManager>.Instance.m_allNodeItem[m_curAcupointIndex].GetComponent<AcupointItem>().SetUIInfo(2, isShowTips: true, m_curSelectAcupointConfig);
				component.ShowChongHoleFinishView(m_curSelectAcupointConfig, m_npcData, delegate
				{
					if (Singleton<UIAcupointManager>.Instance.MusclesOrVeinsChongHoleState(m_collateralsData, m_npcData))
					{
						MusclesOrVerinsFinish();
					}
				});
				SetFinishAcupoint();
				ChangeMusclesOrVeinsChongHoleBtnState(Singleton<UIAcupointManager>.Instance.GetMusclesOrVeinsChongHoleState(m_collateralsData, m_npcData));
			}
		});
	}

	private void OnMusclesOrVeinsChongHole()
	{
		if (m_npcData == null || m_npcData.IsOnPlayerTeam())
		{
			List<int> list = ((m_npcData == null) ? Singleton<GDataManager>.Instance.playerData.acupointJlDataList : m_npcData.acupointJlDataList);
			if (list == null)
			{
				list = new List<int>();
			}
			if (list.Contains(m_collateralsData.id))
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("MusclesOrVeinsFinishTips"), 0L);
			}
			else if (!Singleton<UIAcupointManager>.Instance.MusclesOrVeinsChongHoleState(m_collateralsData, m_npcData))
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("MusclesOrVeinsTips"), 0L);
			}
			else
			{
				MusclesOrVerinsFinish();
			}
		}
	}

	private void MusclesOrVerinsFinish()
	{
		List<int> list = ((m_npcData == null) ? Singleton<GDataManager>.Instance.playerData.acupointJlDataList : m_npcData.acupointJlDataList);
		if (list.Contains(m_collateralsData.id))
		{
			return;
		}
		list.Add(m_collateralsData.id);
		Singleton<PlayerDataManager>.Instance.ShowUICollect(SliderType.CutThrough, 3f, delegate
		{
			UITipContent component = UIManager.Instance.OpenUI("UITipContent").GetComponent<UITipContent>();
			if (component != null)
			{
				component.SetContent(Singleton<LanguageManager>.Instance.GetTextByKey("CutThroughFinishTipsTxt"), m_collateralsData.tip, delegate
				{
					UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("MusclesOrVeinsTipTxt"), 0L);
					ChangeMusclesOrVeinsChongHoleBtnState(Singleton<UIAcupointManager>.Instance.GetMusclesOrVeinsChongHoleState(m_collateralsData, m_npcData));
				});
			}
		});
	}

	private void OnCloseChongHoleSubWindowClick(bool isClick = false)
	{
		if (!m_isBack)
		{
			return;
		}
		UITip uITip = UIManager.Instance.ShowUI<UITip>();
		if (!(uITip != null))
		{
			return;
		}
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("key4");
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("CloseChongHoleSubWindow");
		uITip.ShowTip(textByKey, textByKey2, delegate
		{
			m_isBack = false;
			Singleton<GDataManager>.Instance.playerData.xiuWei += m_consumeXiuWeiNum;
			UpdateXiuWeiCount();
			m_pulseProbing.SetActive(value: false);
			m_changeHexagon.SetActive(value: false);
			m_jinmaiContentTrans.SetActive(value: false);
			musclesOrVeinsMainContentTrans.SetActive(value: true);
			if (!(m_hasPlayer ? Singleton<GDataManager>.Instance.playerData.acupointDataList : m_npcData.acupointDataList).Contains(m_curSelectAcupointConfig.id))
			{
				List<string> list = m_curSelectAcupointConfig.auxiliary.ToStringList(';');
				for (int i = 0; i < list.Count; i++)
				{
					if (!string.IsNullOrEmpty(list[i]))
					{
						if (m_hasPlayer)
						{
							Singleton<GDataManager>.Instance.playerData.m_auxiliaryState.Remove(int.Parse(list[i]));
						}
						else
						{
							m_npcData.m_auxiliaryState.Remove(int.Parse(list[i]));
						}
					}
				}
			}
		}, null);
		if (isClick)
		{
			uITip.InvokeEvent();
		}
	}
}
