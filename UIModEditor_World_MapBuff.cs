using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_World_MapBuff : ViewMonoBehaviour
{
	public static UIModEditor_World_MapBuff Instance;

	public Transform buffListRoot;

	public Transform buffListRoot_new;

	public Button btn_createNewBuff;

	private Mod_World modInfo => UIModEditor_World.GetCurrEditorWorldModInfo();

	private void Awake()
	{
		Instance = this;
		btn_createNewBuff.onClick.AddListener(CreateNewBuff);
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
		UpdateBuffListShow_BuildIn();
		UpdateBuffListShow_Custom();
	}

	private void OnDisable()
	{
	}

	private void CreateNewBuff()
	{
		modInfo.CreateNewMapBuff();
		UpdateBuffListShow_Custom();
	}

	public void OnDelMapBuff(MapBufferData bufferData, bool isModNewBuff)
	{
		if (isModNewBuff)
		{
			UpdateBuffListShow_Custom();
		}
		else
		{
			UpdateBuffListShow_BuildIn();
		}
	}

	private void UpdateBuffListShow_BuildIn()
	{
		List<MapBufferData> list = modInfo.MapBufferDatas_BuildIn.Values.ToList();
		int count = list.Count;
		buffListRoot.SimplePool(count, delegate(Transform tran, int index)
		{
			tran.GetComponent<UIModEditor_MapBuffUnitItem>().SetInfo(list[index], modInfo).isModNewBuff = false;
		});
	}

	private void UpdateBuffListShow_Custom()
	{
		List<MapBufferData> list = modInfo.MapBufferDatas_Custom.Values.ToList();
		int count = list.Count;
		buffListRoot_new.SimplePool(count, delegate(Transform tran, int index)
		{
			tran.GetComponent<UIModEditor_MapBuffUnitItem>().SetInfo(list[index], modInfo).isModNewBuff = true;
		});
	}
}
