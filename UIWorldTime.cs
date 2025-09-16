using System;
using System.Collections.Generic;
using System.Text;
using DG.Tweening;
using Gamepad.GamepadEventSystem;
using IEvent;
using Rewired;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class UIWorldTime : ViewMonoBehaviour
{
	public float contentY;

	public Text txt_content;

	public RectTransform contentTra;

	public GameObject pushRoot;

	public GameObject accelerateRoot;

	public GameObject bubblePrefab;

	public GameObject selectRoot;

	public GameObject timeSpeedRoot;

	public Button btn_PigeonMsg;

	public GameObject go_SpineAnim;

	[SerializeField]
	private Text text_spendTime;

	[SerializeField]
	private Transform trans_RemainPrisonTerm;

	[SerializeField]
	private Text txt_RemainPrisonTerm;

	[SerializeField]
	private Button btn_JumpToExecutionDay;

	public Button btn_timeNext;

	public Button btn_timeLast;

	public Button btn_pushSwitch;

	public Animation anim_pushSwitch;

	public Toggle toggle_doNotDisturb;

	private List<string> contentList = new List<string>();

	private StringBuilder stringBuilder;

	public float pressStep = 0.2f;

	private bool isPushFold;

	public bool isMeditation;

	public Text[] contentTxt;

	private List<string> messageList = new List<string>();

	private long nS;

	public RectTransform arrow;

	public Transform fontTra;

	public GameObject closeBtn;

	public Text dateTxt;

	public Text weatherTxt;

	public Text spTxt;

	public Text messageTxt;

	private bool isShowAccel;

	private Tweener tweener_timeChange;

	private long strTime;

	private Action clickAction;

	private List<GameObject> bubbleList;

	private void OnClickPushSwitch()
	{
		anim_pushSwitch.Play(isPushFold ? "unfold" : "fold");
		isPushFold = !isPushFold;
	}

	private void OnReLogin()
	{
		contentList.Clear();
		messageList.Clear();
		if (contentTxt != null)
		{
			for (int i = 0; i < contentTxt.Length; i++)
			{
				contentTxt[i].text = string.Empty;
			}
		}
		messageTxt.text = string.Empty;
	}

	public bool HandleEscOnMain()
	{
		bool num = IsTimeOperating();
		if (num)
		{
			accelerateRoot.GetComponent<Animator>().Play("disappear");
			OnClose();
		}
		return num;
	}

	public bool IsTimeOperating()
	{
		return accelerateRoot?.activeInHierarchy ?? false;
	}

	private void Start()
	{
		InitRedPoint();
		stringBuilder = new StringBuilder(32);
		txt_content.lineSpacing = Singleton<GDataManager>.Instance.dicWorldTime[1].spacing;
		btn_PigeonMsg.onClick.AddListener(delegate
		{
			UIManager.Instance.OpenUI("UIPigeonMsg");
		});
		btn_JumpToExecutionDay.onClick.AddListener(delegate
		{
			ImprisonInfo playerImprisonInfo = GamePlaySingleton<PrisonManager>.Instance.PlayerImprisonInfo;
			if (playerImprisonInfo != null && playerImprisonInfo.isDeathPenalty)
			{
				Singleton<GDataManager>.Instance.playerData.gameTime = playerImprisonInfo.imprisonTimeStamp;
				ShowRemainPrisonTerm(isShow: false, isDeathPenalty: false);
			}
		});
		btn_pushSwitch.onClick.AddListener(OnClickPushSwitch);
		toggle_doNotDisturb.SetIsOnWithoutNotify(Singleton<GDataManager>.Instance.playerData.doNotDisturb);
		toggle_doNotDisturb.onValueChanged.AddListener(onToggleDoNotDisturb);
		ButtonExtension.Get(btn_timeNext).AddClick(OnNext).AddPress(OnPressNext)
			.SetPressStep(pressStep);
		ButtonExtension.Get(btn_timeLast).AddClick(OnLast).AddPress(OnPressLast)
			.SetPressStep(pressStep);
	}

	private void OnEnable()
	{
		UpdateSpendTime();
		UpdateRedPoint();
		EventSystem.Bind<bool, AccelType>(EventName.TimeAccel, OnTimeAccel);
		EventSystem.Bind<bool>(EventName.WorldTimePause, ClosePanel);
		EventSystem.Bind<bool>(EventName.OnTalkTouch, ClosePanel);
		EventSystem.Bind<int>(EventName.WorldTimeS, ChangeShiCheng);
		EventSystem.Bind<bool>(EventName.UIWorldTime, ClosePushRoot);
		EventSystem.Bind<NPCData>(EventName.OnNpcReName, OnNpcReName);
	}

	private void OnDisable()
	{
		isMeditation = false;
		WorldTime.SetMeditation(state: false);
		EventSystem.UnBind<bool, AccelType>(EventName.TimeAccel, OnTimeAccel);
		EventSystem.UnBind<bool>(EventName.WorldTimePause, ClosePanel);
		EventSystem.UnBind<bool>(EventName.OnTalkTouch, ClosePanel);
		EventSystem.UnBind<int>(EventName.WorldTimeS, ChangeShiCheng);
		EventSystem.UnBind<bool>(EventName.UIWorldTime, ClosePushRoot);
		EventSystem.UnBind<NPCData>(EventName.OnNpcReName, OnNpcReName);
	}

	private void OnDestroy()
	{
	}

	private void onToggleDoNotDisturb(bool state)
	{
		Singleton<GDataManager>.Instance.playerData.doNotDisturb = state;
	}

	private void OpenTimeUI(InputActionEventData eventData)
	{
		OnMeditation();
	}

	private void ChangeShiCheng(int s = 0)
	{
		dateTxt.text = WorldTime.GetTimeString();
		weatherTxt.text = MapManager.Instance.GetWeatherType().ToString();
		spTxt.text = Singleton<GDataManager>.Instance.playerData.SP.ToString();
	}

	private void ClosePanel(bool isShow)
	{
		if (isShow || !accelerateRoot.activeSelf)
		{
			EventSystem.Fire(EventName.UIWorldTime, !isShow || accelerateRoot.activeInHierarchy);
		}
	}

	private void ClosePushRoot(bool isShow)
	{
		pushRoot.SetActive(isShow);
	}

	private void OnNpcReName(NPCData npcData)
	{
	}

	public void SetContent(string content)
	{
		if (contentList.Count >= 4)
		{
			contentList.RemoveAt(0);
		}
		contentList.Add(content);
		stringBuilder.Clear();
		foreach (string content2 in contentList)
		{
			stringBuilder.AppendLine(content2);
		}
		contentTra.anchoredPosition = new Vector2(0f, contentY);
		txt_content.text = stringBuilder.ToString();
		for (int i = 0; i < contentList.Count; i++)
		{
			contentTxt[i].text = contentList[i];
		}
		SetMessage(content);
	}

	private void SetMessage(string message)
	{
		if (messageList.Count >= GamePlaySingleton<WorldEvolutionManager>.Instance.worldMsgLimit)
		{
			messageList.RemoveAt(0);
		}
		messageList.Add(message);
		stringBuilder.Clear();
		for (int num = messageList.Count - 1; num >= 0; num--)
		{
			stringBuilder.Append("▸");
			stringBuilder.AppendLine(messageList[num]);
		}
		messageTxt.text = stringBuilder.ToString();
	}

	private void OnTimeAccel(bool isShow, AccelType type)
	{
		isShowAccel = isShow;
		if (isShow)
		{
			ChangeShiCheng();
			selectRoot.SetActive(Time.timeScale == 1f);
			timeSpeedRoot.SetActive(Time.timeScale != 1f);
			closeBtn.SetActive(type != AccelType.Story);
			accelerateRoot.SetActive(isShow);
			MapManager.Instance.Player.StopMove();
		}
		else
		{
			accelerateRoot.GetComponent<Animator>().Play("disappear");
			EventSystem.Fire(EventName.UIWorldTime, arg1: true);
		}
	}

	private void FixedUpdate()
	{
		if (accelerateRoot.activeSelf && WorldTime.accelType != AccelType.Null)
		{
			ArrowRoate();
		}
	}

	private void ArrowRoate()
	{
		arrow.localRotation = Quaternion.Euler(new Vector3(0f, 0f, GetArrowRotate(WorldTime.CurrTime)));
	}

	private float GetArrowRotate(long timestamp)
	{
		float num = (float)(-(timestamp % 1440)) * 0.25f;
		num %= 360f;
		if (num < -180f)
		{
			num += 360f;
		}
		return num;
	}

	private void UpdateSpendTime()
	{
		if (nS <= 0 || nS == WorldTime.CurrTime)
		{
			text_spendTime.text = string.Empty;
			return;
		}
		string spendTimeString = WorldTime.GetSpendTimeString(nS - WorldTime.CurrTime);
		text_spendTime.text = Singleton<LanguageManager>.Instance.GetTextByKey("UIWorldTime_SpendTimeTip", spendTimeString.Replace("二", "两").Replace("一零", "十").Replace("一一", "十一"));
	}

	public bool OnChange(float delta, bool limitTip = true, float dtime = 0f)
	{
		if (WorldTime.accelType != AccelType.Null)
		{
			return false;
		}
		bool flag = true;
		long currTime = WorldTime.CurrTime;
		int num = (int)(delta * 120f);
		if (nS + num < currTime)
		{
			nS = currTime;
			if (limitTip)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("UIWorldTime_SpendTimeLimitTip1"), 0L);
			}
			flag = false;
		}
		else if (nS + num > currTime + 43200)
		{
			nS = currTime + 43200;
			if (limitTip)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("UIWorldTime_SpendTimeLimitTip2"), 0L);
			}
			flag = false;
		}
		else
		{
			nS += num;
		}
		if (dtime == 0f && flag)
		{
			if (tweener_timeChange != null)
			{
				tweener_timeChange.Kill(complete: true);
			}
			Quaternion quaternion = Quaternion.AngleAxis(-30f * delta, Vector3.forward);
			arrow.rotation *= quaternion;
		}
		else
		{
			if (tweener_timeChange != null)
			{
				tweener_timeChange.Kill();
			}
			tweener_timeChange = arrow.DOLocalRotate(new Vector3(0f, 0f, GetArrowRotate(nS)), dtime).SetEase(Ease.Linear);
		}
		UpdateSpendTime();
		return flag;
	}

	public void OnLast()
	{
		OnChange(-1f, limitTip: true, 0.3f);
	}

	public void OnNext()
	{
		OnChange(1f, limitTip: true, 0.3f);
	}

	public void OnPressLast()
	{
		OnChange(-1f, limitTip: false, ButtonExtension.Get(btn_timeLast).GetCurrPressStepTime());
	}

	public void OnPressNext()
	{
		OnChange(1f, limitTip: false, ButtonExtension.Get(btn_timeNext).GetCurrPressStepTime());
	}

	public void OnOk()
	{
		isMeditation = true;
		WorldTime.SetMeditation(state: true);
		if (nS != Singleton<GDataManager>.Instance.playerData.gameTime)
		{
			WorldTime.StartTime(unconditional: true);
			strTime = Singleton<GDataManager>.Instance.playerData.gameTime;
			WorldTime.TimeAccel(nS, AccelType.Meditation, isInteger: false, delegate
			{
				if (!Singleton<GDataManager>.Instance.playerData.isSandBoxMode)
				{
					float sT = (float)(Singleton<GDataManager>.Instance.playerData.gameTime - strTime) / 120f;
					Singleton<PlayerDataManager>.Instance.AddTiliAtTime(sT);
				}
				nS = 0L;
				UpdateSpendTime();
			});
			clickAction?.Invoke();
			clickAction = null;
		}
		else
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "请调整时间后再继续", 0L);
		}
	}

	public void OnMeditation()
	{
		bool flag = !GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask;
		if (GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty)
		{
			flag = false;
		}
		if (!flag)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("DisableMeditationTips");
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			return;
		}
		WorldTime.StopTime(unconditional: true);
		nS = Singleton<GDataManager>.Instance.playerData.gameTime;
		OnTimeAccel(isShow: true, AccelType.Null);
		ArrowRoate();
	}

	public void OnMeditation(Action action)
	{
		WorldTime.StopTime(unconditional: true);
		nS = Singleton<GDataManager>.Instance.playerData.gameTime;
		OnTimeAccel(isShow: true, AccelType.Null);
		ArrowRoate();
		clickAction = action;
	}

	public void OnClose()
	{
		nS = 0L;
		UpdateSpendTime();
		WorldTime.StopAccel();
		WorldTime.StartTime();
		if (clickAction != null)
		{
			clickAction?.Invoke();
			clickAction = null;
		}
		EventSystem.Fire(EventName.UIWorldTime, arg1: true);
	}

	public void SetTimeStall(int stall)
	{
		if (isShowAccel)
		{
			switch (stall)
			{
			case 1:
				Time.timeScale = Singleton<GDataManager>.Instance.dicWorldTime[1].speed1;
				break;
			case 2:
				Time.timeScale = Singleton<GDataManager>.Instance.dicWorldTime[1].speed2;
				break;
			case 3:
				Time.timeScale = Singleton<GDataManager>.Instance.dicWorldTime[1].speed3;
				break;
			}
		}
	}

	public void SetTimeScale(int scale)
	{
		Time.timeScale = scale;
	}

	public void SkipTime()
	{
		long cutTime = WorldTime.GetCutTime();
		if (cutTime != 0L)
		{
			Singleton<GDataManager>.Instance.playerData.gameTime = cutTime;
		}
		else
		{
			WorldTime.StopAccel();
		}
	}

	public void ShowBubble(string message)
	{
		if (bubbleList == null)
		{
			bubbleList = new List<GameObject>();
		}
		foreach (GameObject bubble in bubbleList)
		{
			if (!bubble.activeSelf)
			{
				SetBubbleMessage(bubble, message);
				return;
			}
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(bubblePrefab, accelerateRoot.transform);
		bubbleList.Add(gameObject);
		SetBubbleMessage(gameObject, message);
	}

	private void SetBubbleMessage(GameObject obj, string message)
	{
		obj.SetActive(value: true);
		float x = UnityEngine.Random.Range(-400, 400);
		float y = UnityEngine.Random.Range(0, 300);
		obj.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
		obj.transform.GetComponentInChildren<Text>().text = message;
	}

	public void InitRedPoint()
	{
		GamePlaySingleton<RedPointManager>.Instance.AddRedPoint(ERedPointID.PigeonMsg, btn_PigeonMsg.transform, ERedPointID.None, 80f, 20f);
	}

	public void UpdateRedPoint()
	{
		GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.PigeonMsg);
	}

	public void ShowRemainPrisonTerm(bool isShow, bool isDeathPenalty)
	{
		GameEventManager.Instance.isWorldTime = isShow;
		trans_RemainPrisonTerm.gameObject.SetActive(isShow);
		btn_JumpToExecutionDay.gameObject.SetActive(isDeathPenalty);
	}

	public void RefreshRemainPrisonTerm(string text)
	{
		txt_RemainPrisonTerm.text = text;
	}

	public void PlayPigeonMsgAnim()
	{
		GameObject cloneSpineAnim = UnityEngine.Object.Instantiate(go_SpineAnim, btn_PigeonMsg.transform);
		this.DelayDoSomething(0.1f, delegate
		{
			cloneSpineAnim.SetActive(value: true);
			SkeletonGraphic component = cloneSpineAnim.GetComponent<SkeletonGraphic>();
			if (component != null)
			{
				component.AnimationState.ClearTrack(0);
				component.Skeleton.SetToSetupPose();
				component.Skeleton.SetSlotsToSetupPose();
				component.AnimationState.SetAnimation(0, "fei", loop: false);
			}
			this.DelayDoSomething(1f, delegate
			{
				GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.PigeonMsg);
			});
			this.DelayDoSomething(2.5f, delegate
			{
				UnityEngine.Object.Destroy(cloneSpineAnim);
			});
		});
	}
}
