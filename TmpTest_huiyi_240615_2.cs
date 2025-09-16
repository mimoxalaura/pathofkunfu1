using UnityEngine;
using UnityEngine.UI;

public class TmpTest_huiyi_240615_2 : MonoBehaviour
{
	public GameObject start;

	public GameObject end;

	public Image UI;

	public Sprite aa;

	private void OnEnable()
	{
		start.SetActive(value: true);
		Invoke("ActivateEnd", 4f);
	}

	private void ActivateEnd()
	{
		UI.sprite = aa;
		end.SetActive(value: true);
	}
}
