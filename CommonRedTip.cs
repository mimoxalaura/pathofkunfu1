using UnityEngine;

public class CommonRedTip : MonoBehaviour
{
	private CommonRedTipData myData;

	public void SetUiData(CommonRedTipData data)
	{
		myData = data;
	}

	public void OnPointerEnter()
	{
		if (myData.style == 1)
		{
			GamePlaySingleton<RedPointManager>.Instance.RemoveRedPointWuXue(myData.redPointId, myData.stringNum);
		}
	}
}
