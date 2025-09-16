using UnityEngine;

public class LocalDialogMonoBehaviour : MonoBehaviour
{
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Q))
		{
			LocalDialog.GetLocalFileName("存储位置:", "所有格式(*;)\0*;", "*", delegate
			{
			});
		}
		if (Input.GetKeyDown(KeyCode.W))
		{
			LocalDialog.GetStorageFolderName("存储位置:", delegate
			{
			});
		}
	}
}
