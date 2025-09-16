using UnityEngine;

public class UIMapPoint : MonoBehaviour
{
	public int pathId;

	public int strId;

	public int endId;

	public Transform[] pos;

	private void Awake()
	{
		if (pos == null || pos.Length == 0)
		{
			pos = new Transform[base.transform.childCount];
			for (int i = 0; i < base.transform.childCount; i++)
			{
				pos[i] = base.transform.GetChild(i);
			}
		}
	}
}
