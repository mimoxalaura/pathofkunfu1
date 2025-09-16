using ActionFrame.Runtime;
using Spine.Unity;
using UnityEngine;

public class FollowSpine : MonoBehaviour
{
	[SerializeField]
	private Transform transSpine;

	private Transform trans;

	[SerializeField]
	private SkeletonAnimation[] skeletonAnimations;

	[SerializeField]
	private ESkeletonAnimation eSkeletonAnimation;

	[SerializeField]
	private Canvas canvas;

	private void Awake()
	{
		trans = base.transform;
	}

	private void LateUpdate()
	{
		if (transSpine != null)
		{
			trans.position = transSpine.position;
			trans.localScale = transSpine.localScale;
		}
		if (!(canvas != null))
		{
			return;
		}
		canvas.sortingOrder = eSkeletonAnimation.orderIndex + 1;
		if (skeletonAnimations != null)
		{
			SkeletonAnimation[] array = skeletonAnimations;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GetComponent<Renderer>().sortingOrder = eSkeletonAnimation.orderIndex + 2;
			}
		}
	}
}
