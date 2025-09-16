using System.Collections;
using System.Collections.Generic;
using Gamepad;
using Gamepad.GamepadEventSystem;
using GProject.Data;
using IEvent;
using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class GuideMask : MaskableGraphic, ICanvasRaycastFilter, IPointerClickHandler, IEventSystemHandler
{
	[HideInInspector]
	public static GuideMask Self;

	private RectTransform _target;

	private Vector2 _targetMin;

	private Vector2 _targetMax;

	[SerializeField]
	public RectTransform _targetArea;

	[SerializeField]
	private GameObject _objExitGuide;

	[SerializeField]
	private GameObject _objImageTip;

	[SerializeField]
	private Transform _transImageTip;

	[SerializeField]
	private Transform _transImageTipChild;

	[SerializeField]
	private Text textTip;

	private GameObject _objTargetArea;

	private Transform _transform;

	private GameObject _gameObject;

	private Button btnBundle;

	private float defaultAlpha = 0.5f;

	private string txtTipDes;

	private bool isClick;

	private bool clickedTargetArea;

	private Coroutine coroutineSetcClick;

	private WaitForSeconds waitForSeconds;

	private Camera eventCamera;

	private Vector2 vector2Offset;

	private RectTransform rectTransformTarget;

	private float heightImageTip = 60f;

	protected override void Awake()
	{
		if (Self != null)
		{
			Object.Destroy(this);
			return;
		}
		Self = this;
		_transform = base.transform;
		_gameObject = base.gameObject;
		GetComponent<CanvasRenderer>().cullTransparentMesh = false;
		Close();
	}

	protected override void OnDestroy()
	{
		StopCoroutine();
		Self = null;
		_transform = null;
		_gameObject = null;
		waitForSeconds = null;
		btnBundle = null;
		rectTransformTarget = null;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		GameEventManager.Instance.AddButtonDownInputEvent(OnCheckGuideNext, GameEventManager.Instance.GamePlayEvents[14]);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		GameEventManager.Instance.RemoveInputEvent(OnCheckGuideNext);
	}

	private void OnCheckGuideNext(InputActionEventData eventData)
	{
		if (!GamePlaySingleton<GuideManager>.Instance.IsOnGuide || !(_targetArea != null) || isClick)
		{
			return;
		}
		StopCoroutine();
		isClick = true;
		coroutineSetcClick = StartCoroutine(SetIsClickFalse());
		if (btnBundle != null)
		{
			btnBundle.onClick?.Invoke();
			btnBundle = null;
		}
		else if (rectTransformTarget != null)
		{
			Toggle component = rectTransformTarget.GetComponent<Toggle>();
			if (component != null)
			{
				component.isOn = !component.isOn;
			}
			rectTransformTarget = null;
		}
		SetActiveTargetArea(active: false);
		SetActiveTip(active: false);
		IEvent.EventSystem.Fire(EventName.OnClickGuideArea);
	}

	public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		return true;
	}

	public void SetActiveTargetArea(bool active)
	{
		if (_objTargetArea == null)
		{
			_objTargetArea = _targetArea.gameObject;
		}
		_objTargetArea.SetActive(active);
	}

	public void SetActiveTip(bool active)
	{
		_objImageTip.SetActive(active);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		clickedTargetArea = RectTransformUtility.RectangleContainsScreenPoint(_targetArea, eventData.position, eventData.pressEventCamera);
		if (!clickedTargetArea || isClick)
		{
			return;
		}
		StopCoroutine();
		isClick = clickedTargetArea;
		coroutineSetcClick = StartCoroutine(SetIsClickFalse());
		if (btnBundle != null)
		{
			btnBundle.onClick?.Invoke();
			btnBundle = null;
		}
		else if (rectTransformTarget != null)
		{
			Toggle component = rectTransformTarget.GetComponent<Toggle>();
			if (component != null)
			{
				component.isOn = !component.isOn;
			}
			rectTransformTarget = null;
		}
		SetActiveTargetArea(active: false);
		SetActiveTip(active: false);
		IEvent.EventSystem.Fire(EventName.OnClickGuideArea);
	}

	private IEnumerator SetIsClickFalse()
	{
		if (waitForSeconds == null)
		{
			waitForSeconds = new WaitForSeconds(0.5f);
		}
		yield return waitForSeconds;
		coroutineSetcClick = null;
		isClick = false;
	}

	public void SetClickFalse()
	{
		isClick = false;
	}

	private void StopCoroutine()
	{
		if (coroutineSetcClick != null)
		{
			StopCoroutine(coroutineSetcClick);
			coroutineSetcClick = null;
		}
	}

	public void Close()
	{
		_gameObject.SetActive(value: false);
	}

	public void Play(GuideData guideData, RectTransform target, Button button, List<int> listOffset = null, List<int> listPosOffset = null)
	{
		color = new Color(0f, 0f, 0f, defaultAlpha);
		txtTipDes = guideData.tip;
		textTip.text = ((MonoSingleton<GameInputManager>.Instance.Controller.type == ControllerType.Joystick) ? "点击A执行" : guideData.tip);
		rectTransformTarget = target;
		_gameObject.SetActive(value: true);
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(eventCamera, target.position);
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(base.rectTransform, screenPoint, eventCamera, out var localPoint))
		{
			Close();
			return;
		}
		if (button == null)
		{
			btnBundle = target.GetComponent<Button>();
		}
		else
		{
			btnBundle = button;
		}
		if (guideData.lightStyle == 2)
		{
			Sprite sprite = Resources.Load<Sprite>("Texture/Common/gulidbg02");
			_targetArea.GetComponent<Image>().sprite = sprite;
		}
		else
		{
			Sprite sprite2 = Resources.Load<Sprite>("Texture/Common/gulidbg01");
			_targetArea.GetComponent<Image>().sprite = sprite2;
		}
		if (listOffset != null && listOffset.Count > 1)
		{
			vector2Offset.Set(listOffset[0], listOffset[1]);
			_targetArea.sizeDelta = target.sizeDelta + vector2Offset;
		}
		else
		{
			_targetArea.sizeDelta = target.sizeDelta;
		}
		if (listPosOffset != null && listPosOffset.Count > 1)
		{
			vector2Offset.Set(listPosOffset[0], listPosOffset[1]);
			_targetArea.localPosition = localPoint + vector2Offset;
		}
		else
		{
			_targetArea.localPosition = localPoint;
		}
		Vector2 zero = Vector2.zero;
		if (!string.IsNullOrEmpty(guideData.tipOffset))
		{
			string[] array = guideData.tipOffset.Split(";");
			if (array.Length >= 2)
			{
				float.TryParse(array[0], out zero.x);
				float.TryParse(array[1], out zero.y);
			}
		}
		if (guideData.tipYFlip)
		{
			_transImageTip.localPosition = new Vector3(localPoint.x + zero.x, localPoint.y - _targetArea.sizeDelta.y * 0.5f - heightImageTip + zero.x);
		}
		else
		{
			_transImageTip.localPosition = new Vector3(localPoint.x + zero.x, localPoint.y + _targetArea.sizeDelta.y * 0.5f + heightImageTip + zero.y);
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_myTfList != null && playerData.m_myTfList.Contains(2007) && guideData.id == 1014)
		{
			_targetArea.localPosition += new Vector3(100f, 0f, 0f);
			_transImageTip.localPosition += new Vector3(50f, 0f, 0f);
		}
		Vector3 localScale = _transImageTip.localScale;
		localScale.Set(guideData.tipXFlip ? (0f - Mathf.Abs(localScale.x)) : Mathf.Abs(localScale.x), guideData.tipYFlip ? (0f - Mathf.Abs(localScale.y)) : Mathf.Abs(localScale.y), 1f);
		_transImageTip.localScale = localScale;
		_transImageTipChild.localScale = localScale;
		SetActiveTargetArea(active: true);
		SetActiveTip(active: true);
		_targetArea.ForceUpdateRectTransforms();
		_target = _targetArea;
		_target.ForceUpdateRectTransforms();
		RefreshView();
	}

	public void ShowExitGuide(bool active)
	{
		if (_objExitGuide != null)
		{
			_objExitGuide.SetActive(active);
		}
	}

	public void Init()
	{
		_targetArea = _transform.Find("TargetArea") as RectTransform;
		Close();
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		toFill.Clear();
		Rect rect = base.rectTransform.rect;
		Vector2 vector = new Vector2((0f - rect.width) / 2f, rect.height / 2f);
		Vector2 vector2 = new Vector2((0f - rect.width) / 2f, (0f - rect.height) / 2f);
		Vector2 vector3 = new Vector2(rect.width / 2f, rect.height / 2f);
		Vector2 vector4 = new Vector2(rect.width / 2f, (0f - rect.height) / 2f);
		Vector2 vector5 = new Vector2(_targetMin.x, _targetMax.y);
		Vector2 targetMin = _targetMin;
		Vector2 targetMax = _targetMax;
		Vector2 vector6 = new Vector2(_targetMax.x, _targetMin.y);
		toFill.AddVert(vector2, color, Vector2.zero);
		toFill.AddVert(targetMin, color, Vector2.zero);
		toFill.AddVert(vector6, color, Vector2.zero);
		toFill.AddVert(vector4, color, Vector2.zero);
		toFill.AddVert(targetMax, color, Vector2.zero);
		toFill.AddVert(vector3, color, Vector2.zero);
		toFill.AddVert(vector5, color, Vector2.zero);
		toFill.AddVert(vector, color, Vector2.zero);
		toFill.AddTriangle(0, 1, 2);
		toFill.AddTriangle(2, 3, 0);
		toFill.AddTriangle(3, 2, 4);
		toFill.AddTriangle(4, 5, 3);
		toFill.AddTriangle(6, 7, 5);
		toFill.AddTriangle(5, 4, 6);
		toFill.AddTriangle(7, 6, 1);
		toFill.AddTriangle(1, 0, 7);
	}

	private void LateUpdate()
	{
		RefreshView();
		if (MonoSingleton<GameInputManager>.Instance.Controller.type == ControllerType.Joystick)
		{
			textTip.text = "点击A执行";
		}
		else if (txtTipDes != null)
		{
			textTip.text = txtTipDes;
		}
	}

	private void RefreshView()
	{
		Vector2 vector;
		Vector2 vector2;
		if (_target != null && _target.gameObject.activeSelf)
		{
			Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(base.transform, _target);
			vector = bounds.min;
			vector2 = bounds.max;
		}
		else
		{
			vector = Vector2.zero;
			vector2 = Vector2.zero;
		}
		if (_targetMin != vector || _targetMax != vector2)
		{
			_targetMin = vector;
			_targetMax = vector2;
			SetAllDirty();
		}
	}

	public void ExitGuide()
	{
		Close();
		IEvent.EventSystem.Fire(EventName.OnJumpGuide);
	}

	public void SetMaskAlpha(float alpha)
	{
		color = new Color(0f, 0f, 0f, alpha);
	}
}
