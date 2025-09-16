using Spine;
using Spine.Unity;
using UnityEngine;

public class BattleA : MonoBehaviour
{
	private SkeletonAnimation m_spine;

	private void Start()
	{
		m_spine = base.transform.GetComponent<SkeletonAnimation>();
		Skeleton skeleton = m_spine.skeleton;
		SkeletonData data = skeleton.Data;
		Skin skin = new Skin("toufa/qianfa/toufa_15");
		skin.AddSkin(data.FindSkin("toufa/qianfa/toufa_15"));
		skeleton.SetSkin(skin);
	}
}
