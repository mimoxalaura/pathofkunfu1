using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

public class GuaiWuAvatarControl : MonoBehaviour
{
	public List<string> pfList;

	private void Start()
	{
		if (pfList == null || pfList.Count == 0)
		{
			return;
		}
		SkeletonAnimation component = base.gameObject.GetComponent<SkeletonAnimation>();
		if ((object)component == null)
		{
			return;
		}
		Skeleton skeleton = component.skeleton;
		if (skeleton == null)
		{
			return;
		}
		SkeletonData data = skeleton.Data;
		Skin skin = new Skin("yifu/lanbaiyifu");
		for (int i = 0; i < pfList.Count; i++)
		{
			if (data.FindSkin(pfList[i]) != null)
			{
				skin.AddSkin(data.FindSkin(pfList[i]));
			}
		}
		component.state.ClearListenerNotifications();
		skeleton.SetSkin(skin);
		skeleton.SetSlotsToSetupPose();
	}
}
