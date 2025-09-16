using System.Collections.Generic;
using GProject;
using UnityEngine;

public class UIWarehouse : MonoBehaviour
{
	public GameObject itemPrefab;

	public Transform knapsackParent;

	public Transform warehouseParent;

	private List<GameObject> knapsackList;

	public void ShowWarehouse()
	{
		base.gameObject.SetActive(value: true);
		UpdateKnapsack();
	}

	private void UpdateKnapsack()
	{
		knapsackList = new List<GameObject>();
		List<MyEuipData> allMyEuip = Singleton<GDataManager>.Instance.playerData.GetAllMyEuip();
		for (int num = allMyEuip.Count - 1; num >= 0; num--)
		{
			GameObject gameObject = Object.Instantiate(itemPrefab, knapsackParent);
			UIXingLiangItem component = gameObject.GetComponent<UIXingLiangItem>();
			if ((bool)component)
			{
				component.SetUiData(allMyEuip[num], 1, _isXingLiang: true, ETipsOpenSource.MyBag);
			}
			gameObject.SetActive(value: true);
			gameObject.name = allMyEuip[num].guid.ToString();
			knapsackList.Add(gameObject);
		}
	}
}
