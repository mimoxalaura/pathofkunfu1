using Spine.Unity;
using UnityEngine;

public class FollowRole : MonoBehaviour
{
	[SerializeField]
	private Renderer rendererRole;

	[SerializeField]
	private SkeletonAnimation[] rendererHairs;

	[SerializeField]
	private Canvas canvas;

	private void Awake()
	{
	}

	private void Update()
	{
		if (!(canvas != null))
		{
			return;
		}
		canvas.sortingOrder = rendererRole.sortingOrder + 1;
		if (rendererHairs != null)
		{
			SkeletonAnimation[] array = rendererHairs;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GetComponent<Renderer>().sortingOrder = rendererRole.sortingOrder + 2;
			}
		}
	}
}
