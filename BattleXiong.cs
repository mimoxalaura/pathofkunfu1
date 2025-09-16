using ActionFrame.Runtime;
using UnityEngine;

public class BattleXiong : MonoBehaviour
{
	public void Start()
	{
		BattleARPG.Instance.DelayDoSomething(1f, delegate
		{
			GetComponent<ESkeletonAnimation>().ChangeStateWithMix("xiong/Idle", isLoop: true, 0.03f, 0.03f);
		});
	}
}
