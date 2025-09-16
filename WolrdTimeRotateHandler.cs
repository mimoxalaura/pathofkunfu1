using UnityEngine;
using UnityEngine.EventSystems;

public class WolrdTimeRotateHandler : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IPointerExitHandler, IPointerEnterHandler
{
	public UIWorldTime view;

	public float speed = 0.5f;

	private bool canTip = true;

	private bool canRotate;

	private Transform tran_head;

	private Transform tran_center;

	private GameObject go_hightlight;

	private Vector2 dir_last = new Vector2(0f, 1f);

	private Vector2 dir_curr;

	private float ang;

	private float ds;

	public void OnPointerEnter(PointerEventData eventData)
	{
		canRotate = true;
		go_hightlight.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		canRotate = false;
		go_hightlight.SetActive(value: false);
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		canTip = true;
		dir_last = eventData.position - GetCenter();
	}

	public void OnEndDrag(PointerEventData eventData)
	{
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (canRotate && WorldTime.accelType == AccelType.Null)
		{
			dir_curr = eventData.position - GetCenter();
			ang = Vector2.SignedAngle(dir_curr, dir_last);
			ds = ang / 30f;
			if (!view.OnChange(ds, canTip))
			{
				canTip = false;
			}
			dir_last = dir_curr;
		}
	}

	private Vector2 GetCenter()
	{
		return tran_center.position;
	}

	private void Start()
	{
		tran_head = base.transform.GetChild(0);
		tran_center = base.transform.parent;
		go_hightlight = base.transform.Find("highlight").gameObject;
	}
}
