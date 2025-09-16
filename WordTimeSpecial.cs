using UnityEngine;
using UnityEngine.UI;

public class WordTimeSpecial : MonoBehaviour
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
			if (myText.text == "搜索")
			{
				myText.text = "Search";
			}
			if (myText.text == "子时")
			{
				myText.text = "Midnight";
			}
			else if (myText.text == "丑时")
			{
				myText.text = "Ox Hour";
			}
			else if (myText.text == "寅时")
			{
				myText.text = "Tiger Hour";
			}
			else if (myText.text == "卯时")
			{
				myText.text = "Rabbit Hour";
			}
			else if (myText.text == "辰时")
			{
				myText.text = "Dragon Hour";
			}
			else if (myText.text == "巳时")
			{
				myText.text = "Snake Hour";
			}
			else if (myText.text == "午时")
			{
				myText.text = "Noon";
			}
			else if (myText.text == "未时")
			{
				myText.text = "Goat Hour";
			}
			else if (myText.text == "申时")
			{
				myText.text = "Monkey Hour";
			}
			else if (myText.text == "酉时")
			{
				myText.text = "Rooster Hour";
			}
			else if (myText.text == "戌时")
			{
				myText.text = "Dog Hour";
			}
			else if (myText.text == "亥时")
			{
				myText.text = "Pig Hour";
			}
		}
	}
}
