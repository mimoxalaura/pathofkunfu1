using UnityEngine;
using UnityEngine.EventSystems;
using XNode;

public class Connection : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public static Connection currSelect;

	private RectTransform rectTransform;

	private RectTransform rectTransform_onSelect;

	[SerializeField]
	private GameObject g_select;

	public bool IsTemp;

	public bool IsOnSelect;

	public bool IsDraging;

	public UGUIPort uGUIPort_src;

	public UGUIPort uGUIPort_dest;

	private Vector2 startPos;

	private void Awake()
	{
		ButtonExtension.Get(base.transform).RemoveAllEnter().AddEnter(OnEnter);
		ButtonExtension.Get(base.transform).RemoveAllExit().AddExit(OnExit);
	}

	public void SetPosition(Vector2 start, Vector2 end)
	{
		if (!rectTransform)
		{
			rectTransform = (RectTransform)base.transform;
		}
		if (!rectTransform_onSelect)
		{
			rectTransform_onSelect = (RectTransform)g_select.transform;
		}
		base.transform.position = (start + end) * 0.5f;
		float z = Mathf.Atan2(start.y - end.y, start.x - end.x) * 57.29578f;
		base.transform.rotation = Quaternion.Euler(0f, 0f, z);
		Vector2 sizeDelta = new Vector2(Vector2.Distance(start, end) - 0.1f, rectTransform.sizeDelta.y);
		rectTransform.sizeDelta = sizeDelta;
		rectTransform_onSelect.sizeDelta = sizeDelta;
	}

	public void SetOnSelect(bool state)
	{
		IsOnSelect = state;
		g_select.SetActive(state);
		if (uGUIPort_src != null)
		{
			uGUIPort_src.SetOnSelect(state);
		}
		if (uGUIPort_dest != null)
		{
			uGUIPort_dest.SetOnSelect(state);
		}
	}

	public void SetIsTemp(bool state)
	{
		IsTemp = state;
		SetOnSelect(state);
	}

	private void OnEnter()
	{
		if (!(currSelect != null))
		{
			currSelect = this;
			if (!IsTemp)
			{
				SetOnSelect(state: true);
			}
		}
	}

	private void OnExit()
	{
		if (!IsTemp)
		{
			currSelect = null;
			SetOnSelect(state: false);
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (!(uGUIPort_dest == null) && !(uGUIPort_src == null))
		{
			IsDraging = true;
			startPos = uGUIPort_src.transform.position;
			SetIsTemp(state: true);
			uGUIPort_dest.SetOnSelect(state: false);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!(uGUIPort_src == null))
		{
			SetPosition(startPos, eventData.position);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (uGUIPort_src == null)
		{
			return;
		}
		SetIsTemp(state: false);
		NodePort port = uGUIPort_src.GetPort();
		NodePort port2 = uGUIPort_dest.GetPort();
		RuntimeTaskGraph graph = uGUIPort_src.GetGraph();
		UGUIPort uGUIPort = UGUIPort.FindPortInStack(eventData.hovered);
		if ((bool)uGUIPort)
		{
			if (uGUIPort != uGUIPort_dest)
			{
				port.Disconnect(port2);
				port.Connect(uGUIPort.GetPort());
				graph.GetRuntimeNode(uGUIPort.node)?.UpdateGUI();
				graph.GetRuntimeNode(uGUIPort_dest.node)?.UpdateGUI();
			}
		}
		else
		{
			port.Disconnect(port2);
			graph.GetRuntimeNode(uGUIPort_dest.node)?.UpdateGUI();
		}
		IsDraging = false;
	}
}
