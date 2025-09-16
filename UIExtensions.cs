using UnityEngine;

public static class UIExtensions
{
	public static Transform Child(this Transform transform, int index)
	{
		if (transform == null)
		{
			Debug.LogError("Transform is null");
			return null;
		}
		if (index < 0 || index >= transform.childCount)
		{
			Debug.LogError($"Index {index} is out of bounds. Child count is {transform.childCount}");
			return null;
		}
		return transform.GetChild(index);
	}
}
