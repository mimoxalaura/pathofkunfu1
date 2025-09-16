using System;
using UnityEngine;
using UnityEngine.EventSystems;
using XNode;

public class UGUIContextMenu : MonoBehaviour, IPointerExitHandler, IEventSystemHandler
{
	public Action<Type, Vector2> onClickSpawn;

	public CanvasGroup group;

	[HideInInspector]
	public Node selectedNode;

	private Vector2 pos;

	private void Start()
	{
		Close();
	}

	public void OpenAt(Vector2 pos)
	{
		base.transform.position = pos;
		group.alpha = 1f;
		group.interactable = true;
		group.blocksRaycasts = true;
		base.transform.SetAsLastSibling();
	}

	public void Close()
	{
		group.alpha = 0f;
		group.interactable = false;
		group.blocksRaycasts = false;
	}

	public void SpawnTaskStartNode()
	{
		SpawnNode(typeof(TaskStartNode));
	}

	public void SpawnTaskActionNode()
	{
		SpawnNode(typeof(TaskActionNode));
	}

	public void SpawnTaskBranchNode()
	{
		SpawnNode(typeof(TaskBranchNode));
	}

	public void SpawnTaskEndNode()
	{
		SpawnNode(typeof(TaskEndNode));
	}

	private void SpawnNode(Type nodeType)
	{
		Close();
		Vector2 arg = new Vector2(base.transform.localPosition.x, 0f - base.transform.localPosition.y);
		onClickSpawn(nodeType, arg);
	}

	public void RemoveNode()
	{
		RuntimeTaskGraph componentInParent = GetComponentInParent<RuntimeTaskGraph>();
		componentInParent.graph.RemoveNode(selectedNode);
		componentInParent.OnRemoveNode(selectedNode);
		Close();
	}

	public void CopyNode()
	{
		GetComponentInParent<RuntimeTaskGraph>().CopyNode(selectedNode);
		Close();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		Close();
	}
}
