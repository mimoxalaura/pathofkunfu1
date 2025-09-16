using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Gamepad;
using Gamepad.GamepadEventSystem;
using GProject;
using GProject.Data;
using IEvent;
using Manager;
using UI.Common;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
	public static UIManager Instance;

	public Material uiGrayMat;

	private Transform _transform;

	[SerializeField]
	private Transform transObjGetItem;

	[SerializeField]
	private Transform transCanvansSystem;

	[SerializeField]
	private Transform transCanvansTop;

	[HideInInspector]
	public GameObject _gameObject;

	[SerializeField]
	private Transform transPartners;

	[SerializeField]
	private GameObject cunDangHuiFTip;

	public bool isUIOpen;

	[SerializeField]
	public List<string> openUiList = new List<string>();

	private Dictionary<string, UIConfigData> dicUIConf;

	private float time;

	private float timeShowTip = 0.8f;

	private List<(string, long, string, bool)> listTips;

	public List<(MyItemData, long)> listReward = new List<(MyItemData, long)>();

	public List<(MyEuipData, int)> listEuipData = new List<(MyEuipData, int)>();

	private Dictionary<int, MyItemData> dicItems = new Dictionary<int, MyItemData>(5);

	private string nameTipTrans;

	private Transform transTipOnlyOne;

	private Coroutine coroutineTip;

	private string[] IgnoreView = new string[2] { "UIMain", "UIWorldTime" };

	private string[] IgnoreView_top = new string[1] { "GetItemText" };

	private void Awake()
	{
		Instance = this;
		_gameObject = base.gameObject;
		_transform = base.transform.Find("UIRoot");
		EventSystem.Bind(EventName.SecondUpdate, OnSecondUpdate);
		EventSystem.Bind(EventName.OnReSetGame, OnReSetGame);
		EventSystem.Bind<TipsShowContect>(EventName.OnCommonTipsShow, OnCommonTipsShow);
		EventSystem.Bind<TipWinData>(EventName.OnCommonTipsShowOther, OnCommonTipsShowOther);
		LoadUIConfig();
	}

	private void OnDestroy()
	{
		EventSystem.UnBind(EventName.SecondUpdate, OnSecondUpdate);
		EventSystem.UnBind(EventName.OnReSetGame, OnReSetGame);
		EventSystem.UnBind<TipsShowContect>(EventName.OnCommonTipsShow, OnCommonTipsShow);
		EventSystem.UnBind<TipWinData>(EventName.OnCommonTipsShowOther, OnCommonTipsShowOther);
		Instance = null;
		openUiList = null;
	}

	private void OnCommonTipsShow(TipsShowContect data)
	{
		string prefabName = data.m_prefabName;
		if (data.isShow)
		{
			OnViewOpen(prefabName);
		}
		else
		{
			OnViewClose(prefabName);
		}
	}

	private void OnCommonTipsShowOther(TipWinData data)
	{
		string prefabName = data.PrefabName;
		OnViewOpen(prefabName);
	}

	private void OnViewOpen(string name)
	{
		if (!openUiList.Contains(name))
		{
			openUiList.Add(name);
		}
		this.DelayDoSomething(0f, delegate
		{
			WorldTime.StopTime();
		});
	}

	private void OnViewClose(string name)
	{
		openUiList.Remove(name);
		this.DelayDoSomething(0f, delegate
		{
			WorldTime.StartTime();
		});
	}

	private void OnReSetGame()
	{
		openUiList.Clear();
		_transform.DestroyAllChild();
		CloseAllPopWinItems();
		RemoveItemAddToList();
		isUIOpen = false;
	}

	private void LoadUIConfig()
	{
		dicUIConf = new Dictionary<string, UIConfigData>();
		string[] array = Resources.Load<TextAsset>("Config/UIConfig").text.Split('\n');
		for (int i = 1; i < array.Length; i++)
		{
			List<string> list = array[i].Replace("\r", "").ToStringList();
			if (list != null && list.Count == 3)
			{
				UIConfigData uIConfigData = new UIConfigData();
				uIConfigData.UiName = list[0];
				uIConfigData.IsListenEsc = list[1] == "1";
				uIConfigData.EscHandleType = list[2].ToInt();
				dicUIConf[uIConfigData.UiName] = uIConfigData;
			}
		}
	}

	public bool CheckListenEsc()
	{
		bool result = false;
		if (openUiList == null)
		{
			return false;
		}
		List<string> list = IgnoreView.ToList();
		bool flag = false;
		if (openUiList.Count > list.Count)
		{
			flag = true;
			list.Add(openUiList[openUiList.Count - 1]);
		}
		list.Reverse();
		foreach (string item in list)
		{
			if (dicUIConf.ContainsKey(item) && dicUIConf[item].IsListenEsc)
			{
				switch (dicUIConf[item].EscHandleType)
				{
				case 1:
					Instance.CloseUI(item);
					WorldTime.StartTime();
					Debug.LogError("当前监听esc的界面" + item);
					result = true;
					goto end_IL_0123;
				case 2:
				{
					Transform uI = GetUI(item);
					if (uI != null)
					{
						ViewMonoBehaviour component = uI.GetComponent<ViewMonoBehaviour>();
						if (component != null)
						{
							component.HandleEsc();
							Debug.LogError("当前监听esc的界面" + item);
							result = true;
							goto end_IL_0123;
						}
					}
					break;
				}
				}
			}
			if (flag)
			{
				return true;
			}
			continue;
			end_IL_0123:
			break;
		}
		return result;
	}

	public Transform GetUI(string strName)
	{
		Transform transform = _transform.Find(strName);
		if (transform == null)
		{
			transform = transCanvansTop.Find(strName);
		}
		if (transform == null)
		{
			transform = transCanvansSystem.Find(strName);
		}
		return transform;
	}

	public Transform OpenUI(string strName, bool isGoEnable = false, ViewData data = null)
	{
		GameManager.Instance.SetCursor(1);
		Transform transform = GetUI(strName) ?? MakeNewUIPrefab(strName);
		if (transform != null)
		{
			if (isGoEnable)
			{
				transform.gameObject.SetActive(value: false);
				transform.gameObject.SetActive(value: true);
			}
			else if (!transform.gameObject.activeSelf)
			{
				transform.gameObject.SetActive(value: true);
			}
			transform.SetAsLastSibling();
			SetUISortingOrder();
			ViewMonoBehaviour component = transform.GetComponent<ViewMonoBehaviour>();
			if (component != null)
			{
				component.SetVisible(visible: true);
				component.OnShow(data);
			}
		}
		OnViewOpen(strName);
		return transform;
	}

	private void SetUISortingOrder()
	{
		List<Canvas> list = _transform.GetComponentsInChildren<Canvas>().ToList();
		UIMain uI = GetUI<UIMain>();
		if (uI != null && uI.IsShowPartnerTalk())
		{
			int num = list.FindIndex((Canvas d) => d.name == "NpcTalk");
			int num2 = list.FindIndex((Canvas d) => d.name == "UIRoleAttribute");
			if (num >= 0 && num2 >= 0)
			{
				Canvas item = list[num];
				list.RemoveAt(num);
				list.Insert(num2, item);
			}
		}
		int count = list.Count;
		for (int num3 = 0; num3 < count; num3++)
		{
			list[num3].sortingOrder = num3;
		}
	}

	public T OpenUI<T>(ViewData data = null)
	{
		return ShowUI<T>(data);
	}

	public T GetUI<T>()
	{
		string strName = typeof(T).Name;
		Transform uI = GetUI(strName);
		if (uI != null)
		{
			return uI.GetComponent<T>();
		}
		return default(T);
	}

	public T ShowUI<T>(ViewData data = null)
	{
		string text = typeof(T).Name;
		Transform transform = OpenUI(text, isGoEnable: false, data);
		if (transform != null)
		{
			T component = transform.GetComponent<T>();
			if (component == null)
			{
				Debug.LogErrorFormat("不存在UI:{0}", text);
			}
			return component;
		}
		Debug.LogErrorFormat("不存在UI:{0}", text);
		return default(T);
	}

	public void CloseUI<T>(bool destroy = false)
	{
		string text = typeof(T).Name;
		CloseUI(text, destroy);
	}

	public bool CloseUI(string name, bool destroy = false)
	{
		OnViewClose(name);
		Transform uI = GetUI(name);
		if (uI != null)
		{
			ViewMonoBehaviour component = uI.GetComponent<ViewMonoBehaviour>();
			if (component != null)
			{
				component.SetVisible(visible: false);
				component.OnHide();
			}
			if (destroy)
			{
				UnityEngine.Object.Destroy(uI.gameObject);
			}
			else if (uI.gameObject.activeInHierarchy)
			{
				uI.gameObject.SetActive(value: false);
			}
			EventSystem.Fire(EventName.OnCloseUI, name);
			return true;
		}
		return false;
	}

	public void HideUI<T>()
	{
		string strName = typeof(T).Name;
		Transform uI = GetUI(strName);
		if (uI != null)
		{
			uI.gameObject.SetActive(value: false);
		}
	}

	public void EnableButtonFalse(Transform trans)
	{
		if (trans != null)
		{
			Button component = trans.GetComponent<Button>();
			EnableButtonFalse(component);
		}
	}

	public void EnableButtonFalse(Button btn)
	{
		if (!(btn != null) || btn.IsDestroyed())
		{
			return;
		}
		btn.enabled = false;
		this.DelayDoSomething(0.3f, delegate
		{
			if (btn != null && !btn.IsDestroyed())
			{
				btn.enabled = true;
			}
		});
	}

	private void OnSecondUpdate()
	{
	}

	private void Update()
	{
		time += Time.deltaTime;
		while (time - timeShowTip > float.Epsilon)
		{
			time = 0f;
			ShowTips();
		}
	}

	public void ShowGameShop(int shopId)
	{
		UIGameShop component = Instance.OpenUI("UIGameShop").GetComponent<UIGameShop>();
		component.OpenShop(shopId);
		component.SecondUpdate();
	}

	public void ShowUseItemPanel(ItemUseType itemUseType, MonsterData monsterData, PartnerAttribute partnerAttribute)
	{
		Instance.OpenUI("UITipSelectItem").GetComponent<UITipSelectItem>().ShowByItemUseType(itemUseType, monsterData, partnerAttribute);
	}

	public void ShowUseItemPanel(string itemUseType, MonsterData monsterData, PartnerAttribute partnerAttribute)
	{
		Instance.OpenUI("UITipSelectItem").GetComponent<UITipSelectItem>().ShowByString(itemUseType, monsterData, partnerAttribute);
	}

	public void OnGetAward(int id, long num)
	{
		if (num >= 1)
		{
			MyItemData value = null;
			if (!dicItems.TryGetValue(id, out value))
			{
				value = new MyItemData();
				value.itemId = id;
				value.number = num;
				dicItems[id] = value;
			}
			listReward.Add((value, num));
		}
	}

	public void OnShowGetReward(MyItemData data, int num)
	{
		if (data != null && !IsBattling())
		{
			listReward.Add((data, num));
		}
	}

	public void OnShowGetReward(MyEuipData data, long num)
	{
		if (data != null && !IsBattling())
		{
			listEuipData.Add((data, (int)num));
		}
	}

	public bool IsBattling()
	{
		return BattleARPG.Instance != null;
	}

	public void ShowGetItemAddToList(string icon, string itemName, long num = 0L, bool isWarning = false)
	{
		if (listTips == null)
		{
			listTips = new List<(string, long, string, bool)>(20);
		}
		itemName = itemName.Replace("\n", "", StringComparison.Ordinal);
		listTips.Add((itemName, num, icon, isWarning));
	}

	public void RemoveItemAddToList()
	{
		if (listTips != null)
		{
			listTips.Clear();
		}
	}

	private bool ShowGetAward()
	{
		if (IsBattling())
		{
			return false;
		}
		if (listReward.Count > 0 || listEuipData.Count > 0)
		{
			UIGetItemAward uIGetItemAward = Instance.ShowUI<UIGetItemAward>();
			if (uIGetItemAward != null)
			{
				uIGetItemAward.OnShow(listReward, listEuipData);
				listReward.Clear();
				listEuipData.Clear();
			}
			return true;
		}
		return false;
	}

	public void ClearTips()
	{
		if (listTips != null)
		{
			listTips.Clear();
		}
	}

	private void ShowTips()
	{
		ShowGetAward();
		if (listTips != null && listTips.Count > 0)
		{
			(string, long, string, bool) tuple = listTips[0];
			listTips.RemoveAt(0);
			ShowGetItem(null, tuple.Item1, tuple.Item2, tuple.Item3, 2f, isPlot: false, tuple.Item4);
		}
	}

	public void ShowGetItem(Sprite sprite, string itemName, long num = 0L, string icon = null, float duration = 2f, bool isPlot = false, bool isWarning = false)
	{
		Transform itemTrans = null;
		if (nameTipTrans == null)
		{
			nameTipTrans = transObjGetItem.name;
			itemTrans = UnityEngine.Object.Instantiate(transObjGetItem);
			itemTrans.name = nameTipTrans;
			ObjectPool.Instance.PutObjToPool(itemTrans);
		}
		itemTrans = ObjectPool.Instance.GetObjByName(nameTipTrans);
		CanvasGroup canvasGroup = itemTrans.GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = itemTrans.gameObject.AddComponent<CanvasGroup>();
		}
		canvasGroup.alpha = 0f;
		Text textContent = itemTrans.FindChildByName("TextContent").GetComponent<Text>();
		textContent.text = itemName;
		textContent.color = (isWarning ? Color.red : Color.white);
		GameObject objTextNum = itemTrans.FindChildByName("TextNum").gameObject;
		Action<float> actionAnimation = delegate(float time)
		{
			ContentSizeFitter contentSizeFitter = itemTrans.GetComponent<ContentSizeFitter>();
			ContentSizeFitter contentSizeFitterTextContent = textContent.GetComponent<ContentSizeFitter>();
			ContentSizeFitter contentSizeFitterTextNum = null;
			contentSizeFitter.enabled = false;
			contentSizeFitterTextContent.enabled = false;
			if (num != 0L)
			{
				contentSizeFitterTextNum = objTextNum.GetComponent<ContentSizeFitter>();
				contentSizeFitterTextNum.enabled = false;
			}
			this.DelayDoSomething(0.03f, delegate
			{
				contentSizeFitterTextContent.enabled = true;
				contentSizeFitterTextContent.SetLayoutVertical();
				if (contentSizeFitterTextNum != null)
				{
					contentSizeFitterTextNum.enabled = true;
					contentSizeFitterTextNum.SetLayoutVertical();
				}
				this.DelayDoSomething(0.03f, delegate
				{
					if (contentSizeFitter != null)
					{
						contentSizeFitter.enabled = true;
						contentSizeFitter.SetLayoutVertical();
					}
				});
			});
			Vector3 vector = Vector3.one * 0.75f;
			itemTrans.localScale = vector;
			Sequence sequence = DOTween.Sequence();
			sequence.Append(canvasGroup.DOFade(1f, time));
			sequence.Join(itemTrans.DOScale(Vector3.one, time));
			sequence.Append(itemTrans.DOScale(vector, time));
			sequence.Append(itemTrans.DOLocalMoveY(isPlot ? 200f : (-200f), 0.4f));
			sequence.AppendInterval(1.3f);
			sequence.Append(itemTrans.DOLocalMoveX(itemTrans.localPosition.x + 50f, 0.4f));
			sequence.Join(canvasGroup.DOFade(0f, time));
			sequence.OnComplete(delegate
			{
				ObjectPool.Instance.PutObjToPool(itemTrans);
			});
		};
		if (sprite == null && icon == null)
		{
			itemTrans.FindChildByName("ImgItem").gameObject.SetActive(value: false);
		}
		else
		{
			itemTrans.FindChildByName("ImgItem").gameObject.SetActive(value: true);
			Image component = itemTrans.FindChildByName("ImgItem").GetComponent<Image>();
			if (sprite != null)
			{
				component.sprite = sprite;
				itemTrans.gameObject.SetActive(value: true);
			}
			else
			{
				itemTrans.gameObject.SetActive(value: false);
				Singleton<GDataManager>.Instance.LoadIcon(component, icon);
				this.DelayDoSomething(0.1f, delegate
				{
					itemTrans.gameObject.SetActive(value: true);
					actionAnimation(0.3f);
				});
			}
		}
		if (num == 0L)
		{
			objTextNum.SetActive(value: false);
		}
		else
		{
			objTextNum.SetActive(value: true);
			objTextNum.GetComponent<Text>().text = ((num >= 0) ? $"+{num}" : $"{num}");
		}
		Vector3 localPosition = itemTrans.localPosition;
		localPosition.x = 931f;
		localPosition.y = (isPlot ? 50 : (-350));
		itemTrans.localPosition = localPosition;
		itemTrans.localScale = Vector3.zero;
		itemTrans.localEulerAngles = Vector3.zero;
		itemTrans.SetParent(transCanvansTop, worldPositionStays: false);
		if (icon == null)
		{
			itemTrans.gameObject.SetActive(value: true);
			actionAnimation(0.3f);
		}
	}

	public void ShowTipOnlyOne(string tip)
	{
		if (transTipOnlyOne == null)
		{
			transTipOnlyOne = UnityEngine.Object.Instantiate(transObjGetItem);
		}
		DOTweenAnimation component = transTipOnlyOne.GetComponent<DOTweenAnimation>();
		component.DOPause();
		float duration = 2f;
		transTipOnlyOne.localPosition = Vector3.up * -350f;
		transTipOnlyOne.localEulerAngles = Vector3.zero;
		transTipOnlyOne.SetParent(transCanvansTop, worldPositionStays: false);
		transTipOnlyOne.FindChildByName("TextContent").GetComponent<Text>().text = tip;
		component.onComplete.RemoveAllListeners();
		component.onComplete.AddListener(delegate
		{
			transTipOnlyOne.gameObject.SetActive(value: false);
		});
		transTipOnlyOne.gameObject.SetActive(value: true);
		component.duration = duration;
		component.DORestart();
	}

	public void ShowTipOnlyOne2(string tip)
	{
		if (tip == null)
		{
			return;
		}
		if (coroutineTip != null)
		{
			StopCoroutine(coroutineTip);
			coroutineTip = null;
		}
		if (transTipOnlyOne == null)
		{
			transTipOnlyOne = UnityEngine.Object.Instantiate(transObjGetItem);
		}
		else
		{
			DOTween.Kill(transTipOnlyOne);
		}
		CanvasGroup canvasGroup = transTipOnlyOne.GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = transTipOnlyOne.gameObject.AddComponent<CanvasGroup>();
		}
		canvasGroup.alpha = 0f;
		Text textContent = transTipOnlyOne.FindChildByName("TextContent").GetComponent<Text>();
		textContent.text = tip;
		GameObject obj = transTipOnlyOne.FindChildByName("TextNum").gameObject;
		Action<float> action = delegate(float time)
		{
			ContentSizeFitter contentSizeFitter = transTipOnlyOne.GetComponent<ContentSizeFitter>();
			ContentSizeFitter contentSizeFitterTextContent = textContent.GetComponent<ContentSizeFitter>();
			ContentSizeFitter contentSizeFitterTextNum = null;
			contentSizeFitter.enabled = false;
			contentSizeFitterTextContent.enabled = false;
			coroutineTip = this.DelayDoSomething(0.03f, delegate
			{
				contentSizeFitterTextContent.enabled = true;
				contentSizeFitterTextContent.SetLayoutVertical();
				if (contentSizeFitterTextNum != null)
				{
					contentSizeFitterTextNum.enabled = true;
					contentSizeFitterTextNum.SetLayoutVertical();
				}
				coroutineTip = null;
				coroutineTip = this.DelayDoSomething(0.03f, delegate
				{
					contentSizeFitter.enabled = true;
					contentSizeFitter.SetLayoutVertical();
					coroutineTip = null;
				});
			});
			DOTween.To(() => canvasGroup.alpha, delegate(float value)
			{
				canvasGroup.alpha = value;
			}, 1f, time);
			transTipOnlyOne.DOScale(Vector3.one * 1.25f, time).OnComplete(delegate
			{
				transTipOnlyOne.DOScale(Vector3.one, time).OnComplete(delegate
				{
					transTipOnlyOne.DOLocalMoveY(-200f, 1f).OnComplete(delegate
					{
						DOTween.To(() => canvasGroup.alpha, delegate(float value)
						{
							canvasGroup.alpha = value;
						}, 0f, time).OnComplete(delegate
						{
							transTipOnlyOne.gameObject.SetActive(value: false);
						});
					});
				});
			});
		};
		transTipOnlyOne.FindChildByName("ImgItem").gameObject.SetActive(value: false);
		obj.SetActive(value: false);
		transTipOnlyOne.localPosition = Vector3.up * -350f;
		transTipOnlyOne.localScale = Vector3.zero;
		transTipOnlyOne.localEulerAngles = Vector3.zero;
		transTipOnlyOne.SetParent(transCanvansTop, worldPositionStays: false);
		transTipOnlyOne.gameObject.SetActive(value: true);
		action(0.5f);
	}

	public Transform GetPartnerAnimationUI(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		Transform objByName = ObjectPool.Instance.GetObjByName(name);
		if (objByName == null)
		{
			objByName = transPartners.Find(name);
			if (objByName != null)
			{
				ObjectPool.Instance.PutObjToPool(objByName);
			}
			objByName = ObjectPool.Instance.GetObjByName(name);
		}
		if (objByName != null)
		{
			objByName.gameObject.SetActive(value: true);
		}
		return objByName;
	}

	public void BackPartnerAnimationUI(Transform trans)
	{
		ObjectPool.Instance.PutObjToPool(trans);
	}

	public void ShowRead(ReadData readData)
	{
		CloseAllPopWinItems();
		if (readData != null)
		{
			if (readData.IsReadBook())
			{
				ShowUI<UIRead>().ShowText(readData.text);
			}
			else
			{
				ShowUI<UIRead2>().ShowText(readData.text);
			}
			EventSystem.Fire(EventName.PlaySound, "12016");
		}
	}

	public Transform MakeNewUIPrefab(string PrefabName)
	{
		List<Transform> list = _transform.FindChildsByName(PrefabName);
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				UnityEngine.Object.Destroy(list[i].gameObject);
			}
		}
		GameObject objByName = MonoSingleton<ResManager>.Instance.GetObjByName(PrefabName);
		if (objByName == null)
		{
			Debug.LogError("预制名称不对==" + PrefabName);
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(objByName);
		gameObject.name = PrefabName;
		ViewMonoBehaviour component = gameObject.GetComponent<ViewMonoBehaviour>();
		Transform parent = _transform;
		if ((bool)component)
		{
			parent = component.sortLayer switch
			{
				UIViewSortLayer.System => transCanvansSystem, 
				UIViewSortLayer.Tip => transCanvansTop, 
				_ => _transform, 
			};
		}
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		RectTransform component2 = gameObject.GetComponent<RectTransform>();
		component2.anchoredPosition = Vector3.zero;
		component2.anchorMin = Vector3.zero;
		component2.anchorMax = Vector3.one;
		if (component != null)
		{
			component.OnAwake();
		}
		return gameObject.transform;
	}

	internal void OpenUIMain(bool isFirstMakeRole = false)
	{
		string[] strList = new string[4] { "UIMain", "UIWorldTime", "UITip", "UIGameArchive" };
		for (int i = 0; i < _transform.childCount; i++)
		{
			GameObject gameObject = _transform.GetChild(i).gameObject;
			if (!StringTool.CompareStringList(gameObject.name, strList))
			{
				gameObject.SetActive(value: false);
			}
		}
		UIMain uIMain = ShowUI<UIMain>();
		ShowUI<UIWorldTime>();
		if (GameManager.Instance.HasOpenUIMain)
		{
			uIMain.ShowMainUI(active: true);
		}
		else
		{
			GameManager.Instance.HasOpenUIMain = true;
		}
	}

	public void OpenTwoTipWin(string titleName, string content, Action callbackOK, Action callbackCancel, GameObject objOk = null, GameObject objCancel = null)
	{
		if (string.IsNullOrEmpty(titleName))
		{
			titleName = "提示";
		}
		if (string.IsNullOrEmpty(content))
		{
			content = "";
		}
		UITip uITip = ShowUI<UITip>();
		if (uITip != null)
		{
			uITip.ShowTip(titleName, content, callbackOK, callbackCancel, hideCancelBtn: false, isUp: false, objOk, objCancel);
		}
	}

	public void OpenPopWin(TipsShowContect winData)
	{
		if (winData == null || string.IsNullOrEmpty(winData.m_prefabName))
		{
			DeBugHelper.LogError("打开弹出界面失败！！");
		}
		else
		{
			EventSystem.Fire(EventName.OnCommonTipsShow, winData);
		}
	}

	public void ClosePopWin(string prefabName)
	{
		CloseUI(prefabName, destroy: true);
	}

	public bool IsOpenPopWin(string prefabName)
	{
		return HaveOpenUI(prefabName);
	}

	public bool HaveOpenOtherUI(bool IgnoreTimeOperate = false)
	{
		UIMain uI = GetUI<UIMain>();
		if (!uI)
		{
			return false;
		}
		if (!uI.RoleInZhuMap())
		{
			return true;
		}
		if (uI.GetIsTalkIng())
		{
			return true;
		}
		if (!IgnoreTimeOperate)
		{
			UIWorldTime uI2 = GetUI<UIWorldTime>();
			if ((object)uI2 != null && uI2.IsTimeOperating())
			{
				return true;
			}
		}
		for (int i = 0; i < _transform.childCount; i++)
		{
			GameObject gameObject = _transform.GetChild(i).gameObject;
			if (!StringTool.CompareStringList(gameObject.name, IgnoreView))
			{
				Canvas component = gameObject.GetComponent<Canvas>();
				if (gameObject.activeInHierarchy && gameObject.transform.lossyScale != Vector3.zero && component != null && component.enabled)
				{
					return true;
				}
			}
		}
		for (int j = 0; j < transCanvansTop.childCount; j++)
		{
			GameObject gameObject2 = transCanvansTop.GetChild(j).gameObject;
			if (!StringTool.CompareStringList(gameObject2.name, IgnoreView_top))
			{
				Canvas component2 = gameObject2.GetComponent<Canvas>();
				if (gameObject2.activeInHierarchy && gameObject2.transform.lossyScale != Vector3.zero && (component2 == null || component2.enabled))
				{
					return true;
				}
			}
		}
		for (int k = 0; k < transCanvansSystem.childCount; k++)
		{
			GameObject gameObject3 = transCanvansSystem.GetChild(k).gameObject;
			Canvas component3 = gameObject3.GetComponent<Canvas>();
			if (gameObject3.activeInHierarchy && gameObject3.transform.lossyScale != Vector3.zero && (component3 == null || component3.enabled))
			{
				return true;
			}
		}
		return false;
	}

	public bool HaveOpenUI(string uiName)
	{
		Transform uI = GetUI(uiName);
		if (uI == null)
		{
			return false;
		}
		return uI.gameObject.activeSelf;
	}

	public bool HasOpenUI<T>()
	{
		Transform uI = GetUI(typeof(T).Name);
		if (uI == null)
		{
			return false;
		}
		return uI.gameObject.activeInHierarchy;
	}

	public bool HasOpenUI()
	{
		if (openUiList.Count == 0)
		{
			return false;
		}
		bool result = false;
		if (GameEventManager.Instance.isWorldTime)
		{
			return true;
		}
		for (int i = 0; i < openUiList.Count; i++)
		{
			if (openUiList[i].Contains("UIMain"))
			{
				UIMain uI = GetUI<UIMain>();
				if ((bool)uI && uI.GetIsTalkIng())
				{
					result = true;
					break;
				}
			}
			else if (openUiList[i].Contains("UIWorldTime"))
			{
				UIWorldTime uI2 = GetUI<UIWorldTime>();
				if ((bool)uI2 && uI2.IsTimeOperating())
				{
					result = true;
					break;
				}
			}
			else
			{
				Transform uI3 = GetUI(openUiList[i]);
				if ((bool)uI3 && uI3.gameObject.activeInHierarchy)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool HasBattleUIOpen()
	{
		if (openUiList.Count == 0)
		{
			return false;
		}
		if (MonoSingleton<GameInputManager>.Instance.isShowBattleResult)
		{
			return true;
		}
		if (MonoSingleton<GameInputManager>.Instance.isShowBattleHelp)
		{
			return true;
		}
		if (MonoSingleton<GameInputManager>.Instance.isShowBattleMuTouRen)
		{
			return true;
		}
		bool result = false;
		for (int i = 0; i < openUiList.Count; i++)
		{
			if ((openUiList[i].Contains("UIMain") && (bool)GetUI<UIMain>()) || (openUiList[i].Contains("UIWorldTime") && (bool)GetUI<UIWorldTime>()))
			{
				continue;
			}
			if (openUiList[i].Contains("UIBattleGuide"))
			{
				UIBattleGuide uI = GetUI<UIBattleGuide>();
				if ((bool)uI && uI.GetGuideTaskTrackerActive())
				{
					result = true;
					break;
				}
			}
			else
			{
				Transform uI2 = GetUI(openUiList[i]);
				if ((bool)uI2 && uI2.gameObject.activeInHierarchy)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public void CutTo(string content, Action callBack = null)
	{
		Transform transform = OpenUI("UIGoToAnotherPlace");
		if (transform != null)
		{
			transform.GetComponent<UIGoToAnotherPlace>().InitData(content, callBack);
		}
	}

	public async void ShowGamepadUI()
	{
		Transform transform = base.transform.FindChildByName("UIMaxTop");
		CanvasGroup canvasGroup = transform.GetComponent<CanvasGroup>();
		if ((bool)canvasGroup)
		{
			canvasGroup.DOFade(1f, 1f);
			await UniTask.Delay(TimeSpan.FromSeconds(3.0));
			canvasGroup.DOFade(0f, 1f);
		}
	}

	public void CloseAllPopWinItems()
	{
		if ((bool)transCanvansTop)
		{
			for (int num = transCanvansTop.childCount - 1; num >= 0; num--)
			{
				string text = transCanvansTop.GetChild(num).name;
				CloseUI(text, destroy: true);
			}
		}
	}

	public void CloseYiWaiUI()
	{
		CloseUI("UIRoleAttribute");
		CloseAllPopWinItems();
		UIMain uI = GetUI<UIMain>();
		if ((bool)uI)
		{
			uI.HideTalkUI2();
		}
	}

	public void ShowCunDangWin(bool isShow)
	{
		cunDangHuiFTip.SetActive(isShow);
	}
}
