using UnityEngine;

public class FlyItemDeadEffect : MonoBehaviour
{
	private float cnt;

	private void Start()
	{
		cnt = 0f;
	}

	private void Update()
	{
		cnt += Time.deltaTime;
		if (cnt > 5f)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
