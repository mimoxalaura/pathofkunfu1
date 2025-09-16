using UnityEngine;

public class NpcSetLayer : MonoBehaviour
{
	private void OnEnable()
	{
		base.transform.parent.GetComponent<NpcAvatarControl>().SetChuRoleLayer();
	}
}
