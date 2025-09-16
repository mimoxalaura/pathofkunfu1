using UnityEngine;
using UnityEngine.UI;

public class UI_AICtrl : MonoBehaviour
{
	public GameObject ShiqiArea;

	public GameObject TiliArea;

	public GameObject TiliArea2;

	public Vector3 TiliInitPos;

	public Image ShiqiSlider;

	public void Start()
	{
		if (TiliArea != null && TiliArea2 != null)
		{
			TiliInitPos = TiliArea.transform.position;
		}
	}

	public void Action()
	{
	}
}
