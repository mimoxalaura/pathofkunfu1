using UnityEngine;
using UnityEngine.EventSystems;

public class NodeDrag : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
	private Vector3 offset;

	private UGUIBaseUnitNode node;

	private Transform node_root;

	private RectTransform rect_root;

	private void Awake()
	{
		node = GetComponentInParent<UGUIBaseUnitNode>();
	}

	private void Start()
	{
		node_root = node.transform.parent;
		rect_root = node.transform.parent.GetComponent<RectTransform>();
	}

	public void OnDrag(PointerEventData eventData)
	{
		node.transform.localPosition = GetFinalPos(eventData.position);
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		node.transform.SetAsLastSibling();
		Vector2 vector = node_root.InverseTransformPoint(eventData.position);
		Vector2 vector2 = node.transform.localPosition;
		offset = vector - vector2;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		node.transform.localPosition = GetFinalPos(eventData.position);
		Vector2 position = node.transform.localPosition;
		position.y = 0f - position.y;
		node.node.position = position;
	}

	private Vector3 GetFinalPos(Vector2 eventPos)
	{
		Vector3 result = node_root.InverseTransformPoint(eventPos) - offset;
		Rect rect = rect_root.rect;
		float num = 1f / RuntimeTaskGraph.graphScaleLimit.x;
		result.Set(Mathf.Clamp(result.x, (0f - rect.xMax) * num + 200f, rect.xMax * num - 200f), Mathf.Clamp(result.y, (0f - rect.yMax) * num + 200f, rect.yMax * num - 200f), result.z);
		return result;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right && node.node.indexOnGraph != 0)
		{
			node.graph.nodeContextMenu.selectedNode = node.node;
			node.graph.nodeContextMenu.OpenAt(eventData.position);
		}
	}
}
