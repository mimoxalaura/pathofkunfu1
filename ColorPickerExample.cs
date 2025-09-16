using SpringGUI;
using UnityEngine;
using UnityEngine.UI;

public class ColorPickerExample : MonoBehaviour
{
	public ColorPicker ColorPicker;

	public Image Image;

	private void Awake()
	{
		ColorPicker.onPicker.AddListener(delegate(Color color)
		{
			Image.color = color;
		});
	}
}
