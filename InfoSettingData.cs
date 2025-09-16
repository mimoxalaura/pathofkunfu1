using System;
using UnityEngine;

[Serializable]
public class InfoSettingData
{
	public int height { get; set; }

	public int weight { get; set; }

	public bool isFull { get; set; }

	public bool isOpenViolence { get; set; }

	public float soundEffect { get; set; }

	public float soundVolume { get; set; }

	public int index { get; set; }

	public string skill1 { get; set; }

	public string skill2 { get; set; }

	public string skill3 { get; set; }

	public string skill4 { get; set; }

	public string skill5 { get; set; }

	public string magic { get; set; }

	public string qingKung { get; set; }

	public string icon1 { get; set; }

	public string icon2 { get; set; }

	public string block { get; set; }

	public string breakOut { get; set; }

	public string jump { get; set; }

	public string leap { get; set; }

	public string putten { get; set; }

	public string thump { get; set; }

	public string up { get; set; }

	public string down { get; set; }

	public string left { get; set; }

	public string right { get; set; }

	public int idx { get; set; }

	public (KeyCode, KeyCode) GetKeyCode(string key)
	{
		switch (key)
		{
		case "空格":
			return (KeyCode.Space, KeyCode.Space);
		case "鼠标左键":
			return (KeyCode.Mouse0, KeyCode.Mouse0);
		case "鼠标右键":
			return (KeyCode.Mouse1, KeyCode.Mouse1);
		case "鼠标中键":
			return (KeyCode.Mouse2, KeyCode.Mouse2);
		case "方向键上":
			return (KeyCode.UpArrow, KeyCode.UpArrow);
		case "方向键下":
			return (KeyCode.DownArrow, KeyCode.DownArrow);
		case "方向键左":
			return (KeyCode.LeftArrow, KeyCode.LeftArrow);
		case "方向键右":
			return (KeyCode.RightArrow, KeyCode.RightArrow);
		case "左SHIFT":
			return (KeyCode.LeftShift, KeyCode.LeftShift);
		case "右SHIFT":
			return (KeyCode.RightShift, KeyCode.RightShift);
		case "左ALT":
			return (KeyCode.LeftAlt, KeyCode.LeftAlt);
		case "右ALT":
			return (KeyCode.RightAlt, KeyCode.RightAlt);
		case "左CONTROL":
			return (KeyCode.LeftControl, KeyCode.LeftControl);
		case "右CONTROL":
			return (KeyCode.RightControl, KeyCode.RightControl);
		case "鼠标侧下":
			return (KeyCode.Mouse3, KeyCode.Mouse3);
		case "鼠标侧上":
			return (KeyCode.Mouse4, KeyCode.Mouse4);
		default:
		{
			int result = 0;
			if (int.TryParse(key, out result) && result >= 0 && result <= 9)
			{
				string value = "Alpha" + key;
				string value2 = "Keypad" + key;
				return ((KeyCode)Enum.Parse(typeof(KeyCode), value), (KeyCode)Enum.Parse(typeof(KeyCode), value2));
			}
			if (Enum.TryParse(typeof(KeyCode), key, out var result2))
			{
				KeyCode num = (KeyCode)result2;
				return (num, num);
			}
			return (KeyCode.None, KeyCode.None);
		}
		}
	}
}
