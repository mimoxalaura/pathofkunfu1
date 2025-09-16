using System;
using DG.Tweening;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIMapDragandDrop : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	private RectTransform rt;

	private Vector3 offset = Vector3.zero;

	private float minX;

	private float maxX;

	private float minY;

	private float maxY;

	private float MaxScale;

	private float MinScale;

	private float CurrScale;

	private float dragSpeed = 1f;

	private float zoomSpeed = 0.1f;

	private bool isLock;

	private Vector3 initPos;

	private bool isInit;

	private Tweener tweener_SetLocation;

	public RectTransform parnetRt;

	private float imgWidth = 4672f;

	private float imgHeight = 2302f;

	private float dragMaxX;

	private float dragMinX;

	private float dragMaxY;

	private float dragMinY;

	private void Start()
	{
		if (!isInit)
		{
			Init();
		}
	}

	private void Init()
	{
		if (Singleton<GDataManager>.Instance.dicMapOperate != null)
		{
			minX = Singleton<GDataManager>.Instance.dicMapOperate["dragMinX"].value;
			maxX = Singleton<GDataManager>.Instance.dicMapOperate["dragMaxX"].value;
			minY = Singleton<GDataManager>.Instance.dicMapOperate["dragMinY"].value;
			maxY = Singleton<GDataManager>.Instance.dicMapOperate["dragMaxY"].value;
			MaxScale = Singleton<GDataManager>.Instance.dicMapOperate["zoomMax"].value;
			MinScale = Singleton<GDataManager>.Instance.dicMapOperate["zoomMin"].value;
			dragSpeed = Singleton<GDataManager>.Instance.dicMapOperate["dragSpeed"].value;
			zoomSpeed = Singleton<GDataManager>.Instance.dicMapOperate["zoomSpeed"].value;
		}
		dragMinX = minX;
		dragMaxX = maxX;
		dragMinY = minY;
		dragMaxY = maxY;
		UpdateScaleRange();
		Astrict();
		rt = GetComponent<RectTransform>();
		isInit = true;
	}

	private void OnEnable()
	{
		UpdateScaleRange();
		Astrict();
		SetLocation(initPos, 0f);
	}

	private void OnDisable()
	{
		isLock = false;
	}

	public void SetInitFoucsPos(Vector3 pos)
	{
		initPos = pos;
		if (base.enabled)
		{
			SetLocation(initPos);
		}
	}

	public void LockOperate(Action callback)
	{
		isLock = true;
		if (!isInit)
		{
			Init();
		}
		float num = (MinScale + MaxScale) * 0.5f;
		float duration = Mathf.Abs(num - CurrScale) * 0.4f + 0.1f;
		base.transform.DOScale(num, duration).OnComplete(delegate
		{
			callback?.Invoke();
		});
	}

	public Tweener SetLocation(Vector3 v_foucs, float time = 0.5f)
	{
		if (!isInit)
		{
			Init();
		}
		if (tweener_SetLocation != null)
		{
			tweener_SetLocation.Kill();
		}
		tweener_SetLocation = base.transform.DOLocalMove(ClampPosLimit(v_foucs * CurrScale), time);
		return tweener_SetLocation;
	}

	private void Update()
	{
		ZoomImgByMousePos(base.gameObject);
		if (CurrScale != base.transform.localScale.x)
		{
			CurrScale = base.transform.localScale.x;
			Astrict();
		}
		Limitation();
	}

	private Vector3 ClampPosLimit(Vector3 orig)
	{
		return orig.Clamp(new Vector3(dragMinX, dragMinY, 0f), new Vector3(dragMaxX, dragMaxY, 0f));
	}

	private void Limitation()
	{
		if (base.transform.localPosition.y < dragMinY)
		{
			base.transform.SetLocalPositionY(dragMinY);
		}
		if (base.transform.localPosition.y > dragMaxY)
		{
			base.transform.SetLocalPositionY(dragMaxY);
		}
		if (base.transform.localPosition.x < dragMinX)
		{
			base.transform.SetLocalPositionX(dragMinX);
		}
		if (base.transform.localPosition.x > dragMaxX)
		{
			base.transform.SetLocalPositionX(dragMaxX);
		}
	}

	public static Vector2 ScreenPointToUILocalPoint(RectTransform parentRT, Vector2 screenPoint)
	{
		Camera main = Camera.main;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRT, screenPoint, main, out var localPoint);
		return localPoint;
	}

	private void ZoomImgByMousePos(GameObject ZoomObj)
	{
		if (Input.GetAxis("Mouse ScrollWheel") != 0f && !isLock)
		{
			if (Input.GetAxis("Mouse ScrollWheel") > 0f)
			{
				ZoomObj.transform.localScale += ((CurrScale > MaxScale - zoomSpeed) ? Vector3.zero : (Vector3.one * zoomSpeed));
			}
			else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
			{
				ZoomObj.transform.localScale += ((CurrScale < MinScale + zoomSpeed) ? Vector3.zero : (Vector3.one * (0f - zoomSpeed)));
			}
		}
	}

	private void UpdateScaleRange()
	{
		float a = (float)Screen.height / imgHeight;
		float b = (float)Screen.width / imgWidth;
		MinScale = Mathf.Max(a, b);
		MaxScale = MinScale * 2.5f;
		CurrScale = (MinScale + MaxScale) * 0.5f;
		base.transform.localScale = Vector3.one * CurrScale;
	}

	private void Astrict()
	{
		float num = (imgHeight * CurrScale - (float)Screen.height) * 0.5f;
		float num2 = (imgWidth * CurrScale - (float)Screen.width) * 0.5f;
		dragMaxX = maxX + num2;
		dragMinX = minX - num2;
		dragMaxY = maxY + num;
		dragMinY = minY - num;
	}

	public Vector2 GetPointPos(Image image, float inputX, float InputY)
	{
		Vector3[] array = new Vector3[4];
		image.gameObject.GetComponent<RectTransform>().GetWorldCorners(array);
		float x = inputX / ((float)image.sprite.texture.width / Mathf.Abs(array[0].x - array[3].x)) + array[0].x;
		float y = InputY / ((float)image.sprite.texture.height / Mathf.Abs(array[0].y - array[1].y)) + array[0].y;
		return new Vector2(x, y);
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(rt, eventData.position, eventData.enterEventCamera, out var worldPoint))
		{
			offset = rt.position - worldPoint;
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(rt, eventData.position, eventData.pressEventCamera, out var worldPoint) && !isLock)
		{
			rt.position = (worldPoint + offset) * dragSpeed;
		}
	}

	private Vector3 DragRangeLimit(Vector3 pos)
	{
		pos.x = Mathf.Clamp(pos.x, minX, maxX);
		pos.y = Mathf.Clamp(pos.y, minY, maxY);
		return pos;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
	}
}
