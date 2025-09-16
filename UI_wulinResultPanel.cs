using UnityEngine;
using UnityEngine.UI;

public class UI_wulinResultPanel : MonoBehaviour
{
	private Text text1;

	public GameObject Image1;

	public GameObject Image2;

	public void OnEnable()
	{
		text1 = GetComponent<Text>();
		if (text1.text == "武林盟主")
		{
			text1.text = "";
			Image1.SetActive(value: true);
			Image2.SetActive(value: false);
		}
		else if (text1.text == "半区魁首")
		{
			text1.text = "";
			Image1.SetActive(value: false);
			Image2.SetActive(value: true);
		}
		else
		{
			Image1.SetActive(value: false);
			Image2.SetActive(value: false);
		}
	}

	public void Update()
	{
	}
}
