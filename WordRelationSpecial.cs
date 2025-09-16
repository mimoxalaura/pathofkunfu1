using UnityEngine;
using UnityEngine.UI;

public class WordRelationSpecial : MonoBehaviour
{
	private Text myText;

	private bool Use;

	public void Start()
	{
		Use = SteamHelper.GetCurrentGameLanguage() == "english";
		myText = GetComponent<Text>();
	}

	public void Update()
	{
		if (Use)
		{
			if (myText.text == "父母")
			{
				myText.text = "Parent";
			}
			else if (myText.text == "同怀")
			{
				myText.text = "Classmate";
			}
			else if (myText.text == "金兰")
			{
				myText.text = "Brother";
			}
			else if (myText.text == "配偶")
			{
				myText.text = "Other hand";
			}
			else if (myText.text == "子女")
			{
				myText.text = "Children";
			}
		}
	}
}
