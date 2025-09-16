using System;
using System.Collections.Generic;
using System.Linq;
using IEvent;
using SpringGUI;
using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_World_Capture : ViewMonoBehaviour
{
	public static UIModEditor_World_Capture Instance;

	public UITree uiLipsTree;

	public Transform uiLipsTreeContent;

	public Toggle toggle_entry;

	public Transform toggleImage;

	public InputField input_entryName;

	public InputField input_entryDialog;

	public Button btn_new;

	public Button btn_clear;

	public DragDropContent dragDropContent;

	public GameObject g_buffSelectWin;

	public Button btn_closeBuffWin;

	public Transform tran_buffList;

	public bool isFullDetailMode = true;

	private Mod_World modInfo => UIModEditor_World.GetCurrEditorWorldModInfo();

	private CaptureLipsNode mCaptureLipsData => modInfo.mCaptureLipsData;

	private void Awake()
	{
		Instance = this;
		btn_new.onClick.AddListener(OnClickNew);
		btn_clear.onClick.AddListener(OnClickClear);
		btn_closeBuffWin.onClick.AddListener(CloseBuffWin);
		toggle_entry.onValueChanged.AddListener(OpenOrClose);
		input_entryName.onValueChanged.AddListener(OnSetEntryName);
		input_entryDialog.onValueChanged.AddListener(OnSetEntryDialog);
		DragDropContent obj = dragDropContent;
		obj.OnDragDrop_Accu = (Action<Transform, int, int, float>)Delegate.Remove(obj.OnDragDrop_Accu, new Action<Transform, int, int, float>(OnContentListDragDrop));
		DragDropContent obj2 = dragDropContent;
		obj2.OnDragDrop_Accu = (Action<Transform, int, int, float>)Delegate.Combine(obj2.OnDragDrop_Accu, new Action<Transform, int, int, float>(OnContentListDragDrop));
		DragDropContent obj3 = dragDropContent;
		obj3.OnBeginDragDrop = (Action<Transform>)Delegate.Remove(obj3.OnBeginDragDrop, new Action<Transform>(OnContentListBeginDrag));
		DragDropContent obj4 = dragDropContent;
		obj4.OnBeginDragDrop = (Action<Transform>)Delegate.Combine(obj4.OnBeginDragDrop, new Action<Transform>(OnContentListBeginDrag));
	}

	private void Start()
	{
		input_entryName.text = mCaptureLipsData.Name;
		input_entryDialog.text = mCaptureLipsData.dialog;
		g_buffSelectWin.SetActive(value: false);
		UpdateLipsTree();
		UpdateFullDetailMode();
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void CloseBuffWin()
	{
		g_buffSelectWin.SetActive(value: false);
	}

	public void OpenBuffWin(Action<MapBufferData> callback)
	{
		g_buffSelectWin.SetActive(value: true);
		List<MapBufferData> list = new List<MapBufferData>();
		list.AddRange(modInfo.MapBufferDatas_Custom.Values.ToList());
		list.AddRange(modInfo.MapBufferDatas_BuildIn.Values.ToList());
		tran_buffList.SimplePool(list.Count, delegate(Transform tran, int index)
		{
			MapBufferData buffData = list[index];
			tran.Find("name").GetComponent<Text>().text = buffData.GetBuffName();
			Image component = tran.Find("Image").GetComponent<Image>();
			Sprite modBuffCustomIconSprite = buffData.GetModBuffCustomIconSprite();
			if (modBuffCustomIconSprite != null)
			{
				component.sprite = modBuffCustomIconSprite;
			}
			else
			{
				Singleton<GDataManager>.Instance.LoadIcon(component, buffData.icon);
			}
			ButtonExtension.Get(tran).RemoveAllClick().AddClick(delegate
			{
				callback?.Invoke(buffData);
				CloseBuffWin();
			});
		});
		tran_buffList.SimplePool_Add(1, 0, delegate(Transform tran, int index)
		{
			tran.Find("name").GetComponent<Text>().text = "无";
			Image component = tran.Find("Image").GetComponent<Image>();
			Singleton<GDataManager>.Instance.LoadIcon(component, "mapbuff/buff_default");
			ButtonExtension.Get(tran).RemoveAllClick().AddClick(delegate
			{
				callback?.Invoke(null);
				CloseBuffWin();
			});
		});
	}

	private void OnClickNew()
	{
		mCaptureLipsData.Layer = 0;
		if (mCaptureLipsData.ChildNodes == null)
		{
			mCaptureLipsData.ChildNodes = new List<UITreeData>();
		}
		CaptureLipsNode captureLipsNode = new CaptureLipsNode(null, 1);
		mCaptureLipsData.AddChild(captureLipsNode);
		uiLipsTree.AddChild(mCaptureLipsData, captureLipsNode);
	}

	private void OnClickClear()
	{
		UIManager.Instance.ShowUI<UITip>().ShowTip("删除确认", "所有子交互选项将被删除，是否确定?", delegate
		{
			mCaptureLipsData.ClearChildren();
			UpdateLipsTree();
		}, null);
	}

	private void OpenOrClose(bool state)
	{
		isFullDetailMode = state;
		UpdateFullDetailMode();
	}

	private void OnSetEntryName(string val)
	{
		mCaptureLipsData.Name = val;
	}

	private void OnSetEntryDialog(string val)
	{
		mCaptureLipsData.dialog = val;
	}

	public void UpdateLipsTree()
	{
		uiLipsTree.Inject(mCaptureLipsData, ignoreRoot: true, DoOnNodeInject);
	}

	private void OnContentListBeginDrag(Transform tran)
	{
		tran.GetComponent<UITreeNode>()?.SetOpenOrClose(open: false);
	}

	private void OnContentListDragDrop(Transform drag, int end, int end_original, float dropNormalizeDis)
	{
		_ = DragDrop.thresholdOverlap;
		UITreeNode component = drag.GetComponent<UITreeNode>();
		OnLipsOrderChange(component.GetTreeData(), end, end_original, dropNormalizeDis);
	}

	public void OnLipsOrderChange(UITreeData node, int end, int end_original, float dropNormalizeDis)
	{
		if (end >= -1 && end < uiLipsTreeContent.childCount)
		{
			UITreeNode uITreeNode = ((end >= 0) ? uiLipsTreeContent.GetChild(end).GetComponent<UITreeNode>() : null);
			bool beChild = dropNormalizeDis <= DragDrop.thresholdOverlap;
			uiLipsTree.OnNodeOrderChange(node, uITreeNode?.GetTreeData(), end, end_original, beChild);
			UpdateLipsTree();
		}
	}

	private void DoOnNodeInject(UITreeNode TreeRootNode)
	{
		TreeRootNode.transform.GetComponent<UIModEditor_CaptureLipsUnitItem>().SetInfo(TreeRootNode.GetTreeData() as CaptureLipsNode, modInfo);
	}

	private void UpdateFullDetailMode()
	{
		toggleImage.localEulerAngles = (isFullDetailMode ? new Vector3(0f, 0f, 0f) : new Vector3(0f, 0f, 90f));
		EventSystem.Fire(EventName.ModEditor_UpdateLipsFullDetailMode, isFullDetailMode);
	}
}
