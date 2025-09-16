using UnityEngine;
using UnityEngine.UI;

public class WordSpecial : MonoBehaviour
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
			if (myText.text == "未习得")
			{
				myText.text = "UnLearn";
			}
			if (myText.text.Contains("两"))
			{
				myText.text = myText.text.Replace("两", "Liang");
			}
			if (myText.text.Contains("文"))
			{
				myText.text = myText.text.Replace("文", "Wen");
			}
			if (myText.text.Contains("鼠标左键"))
			{
				myText.text = myText.text.Replace("鼠标左键", "Mouse1");
			}
			if (myText.text.Contains("鼠标右键"))
			{
				myText.text = myText.text.Replace("鼠标右键", "Mouse2");
			}
			if (myText.text.Contains("药品"))
			{
				myText.text = myText.text.Replace("药品", "Normal");
			}
			if (myText.text.Contains("其他"))
			{
				myText.text = myText.text.Replace("其他", "Normal");
			}
			if (myText.text.Contains("精力"))
			{
				myText.text = myText.text.Replace("精力", "Energy");
			}
			if (myText.text.Contains("食物"))
			{
				myText.text = myText.text.Replace("食物", "Energy");
			}
			if (myText.text.Contains("材料"))
			{
				myText.text = myText.text.Replace("材料", "Materials");
			}
			if (myText.text.Contains("纵跃"))
			{
				myText.text = myText.text.Replace("纵跃", "Jump");
			}
			if (myText.text.Contains("闪避"))
			{
				myText.text = myText.text.Replace("闪避", "Eva");
			}
			if (myText.text.Contains("格挡"))
			{
				myText.text = myText.text.Replace("格挡", "Block");
			}
		}
	}
}
