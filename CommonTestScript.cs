using UnityEngine;

public class CommonTestScript : MonoBehaviour
{
	private void OnDisable()
	{
		DeBugHelper.LogError("这里是测试文件的隐藏方法");
	}

	private void OnDestroy()
	{
		DeBugHelper.LogError("这里是测试文件的摧毁方法");
	}
}
