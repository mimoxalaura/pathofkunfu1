using DG.Tweening;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIStealView : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Bg/center/Grid")]
	[Tooltip("列表节点")]
	public Transform tran_bagPosGrid;

	[SerializeField]
	[BindField("Bg/center/Grid/Item")]
	[Tooltip("栏位节点")]
	public Transform tran_bagPosItem;

	[SerializeField]
	[BindField("Bg/center/maskOnTimeEnd")]
	public Transform tran_maskOnTimeEnd;

	[SerializeField]
	[BindField("Bg/center/Slider/jindu")]
	public Image image_timeSlider;

	[SerializeField]
	[BindField("Bg/center/BtnOK")]
	public Button btn_StealOk;

	[SerializeField]
	[BindField("Bg/center/BtnOK/Text (Legacy)")]
	public Text text_stealBtnText;

	[SerializeField]
	[BindField("Bg/center/State/Text (Legacy)")]
	public Text text_stateTip;

	[Range(0f, 1f)]
	public float stealTimeWarningThreshold = 0.8f;

	private Material mt_timeSlider;

	private static int propId_fillValue;

	private static int propId_flashThreshold;

	private StealInfo currStealInfo;

	private bool isStealTimeEnd;

	private bool isStealTimeSliderFillEnd;

	private bool isStealTimeWarning;

	private float timeSliderFillValue;

	private Tweener tween_okBtnTextScaleYoyo;

	private void Awake()
	{
		propId_fillValue = Shader.PropertyToID("_FillValue");
		propId_flashThreshold = Shader.PropertyToID("FlashThreshold");
		image_timeSlider.material.SetFloat(propId_flashThreshold, stealTimeWarningThreshold);
		mt_timeSlider = new Material(image_timeSlider.material);
		image_timeSlider.material = mt_timeSlider;
		btn_StealOk.onClick.AddListener(OnClickBtnStealOk);
	}

	private void Update()
	{
		UpdateStealTime();
	}

	private void OnEnable()
	{
		isStealTimeEnd = false;
		isStealTimeSliderFillEnd = false;
		isStealTimeWarning = false;
		timeSliderFillValue = 0f;
		tween_okBtnTextScaleYoyo = null;
		currStealInfo = UIStealCtrler.currStealInfo;
		if (currStealInfo != null)
		{
			InitBag();
			text_stateTip.text = string.Empty;
			tran_maskOnTimeEnd.gameObject.SetActive(value: false);
			text_stealBtnText.text = Singleton<LanguageManager>.Instance.GetTextByKey("UISteal_StealButton_Default");
			EventSystem.Bind<StealBagItemInfo>(EventName.UISteal_OnOpenBagItem, OnOpenBagItem);
		}
	}

	private void OnDisable()
	{
		EventSystem.UnBind<StealBagItemInfo>(EventName.UISteal_OnOpenBagItem, OnOpenBagItem);
		tween_okBtnTextScaleYoyo = null;
	}

	private void OnOpenBagItem(StealBagItemInfo info)
	{
		currStealInfo.timePast += UIStealCtrler.GetStealResultCostTime(info.result);
		text_stateTip.text = UIStealCtrler.GetStealResultStateTip(info, currStealInfo.target);
	}

	private void InitBag()
	{
		tran_bagPosGrid.SimplePool(currStealInfo.bagItemList.Count, delegate(Transform tran, int index)
		{
			StealBagItemInfo info = currStealInfo.bagItemList[index];
			tran.GetComponent<UIStealBagItem>().InitState(info);
		});
	}

	private void OnClickBtnStealOk()
	{
		if (isStealTimeEnd)
		{
			UIStealCtrler.EndSteal(StealResult.Fail);
		}
		else
		{
			UIStealCtrler.EndSteal(StealResult.Succeed);
		}
	}

	private void UpdateStealTime()
	{
		if (currStealInfo != null && !isStealTimeSliderFillEnd)
		{
			currStealInfo.timePast += Time.deltaTime;
			float num = currStealInfo.timePast / currStealInfo.timeLimit;
			if (num >= 1f && !isStealTimeEnd)
			{
				isStealTimeEnd = true;
				OnStealTimeEnd();
			}
			if (!isStealTimeWarning && num > stealTimeWarningThreshold)
			{
				isStealTimeWarning = true;
				OnStealTimeWarningStart();
			}
			UpdateTimeSlider(num);
		}
	}

	private void UpdateTimeSlider(float value)
	{
		timeSliderFillValue = Mathf.Lerp(timeSliderFillValue, value, 0.1f);
		if (timeSliderFillValue >= 1f)
		{
			isStealTimeSliderFillEnd = true;
		}
		mt_timeSlider.SetFloat(propId_fillValue, timeSliderFillValue);
	}

	private void OnStealTimeEnd()
	{
		tween_okBtnTextScaleYoyo?.Kill(complete: true);
		tran_maskOnTimeEnd.gameObject.SetActive(value: true);
		text_stateTip.text = Singleton<LanguageManager>.Instance.GetTextByKey("UISteal_StateTip_TimeEnd");
		text_stealBtnText.text = Singleton<LanguageManager>.Instance.GetTextByKey("UISteal_StealButton_TimeEnd");
	}

	private void OnStealTimeWarningStart()
	{
		tween_okBtnTextScaleYoyo = text_stealBtnText.transform.DoScaleYoyo(0.9f, 0.3f, -1);
	}
}
