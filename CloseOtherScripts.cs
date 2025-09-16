using UnityEngine;

public class CloseOtherScripts : MonoBehaviour
{
	private void Start()
	{
		base.gameObject.SetActive(value: false);
	}
}
