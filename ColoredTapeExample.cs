using SpringGUI;
using UnityEngine;

public class ColoredTapeExample : MonoBehaviour
{
	private Color[] Colors = new Color[7]
	{
		UnityEngine.Color.red,
		UnityEngine.Color.magenta,
		UnityEngine.Color.blue,
		UnityEngine.Color.cyan,
		UnityEngine.Color.green,
		UnityEngine.Color.yellow,
		UnityEngine.Color.red
	};

	private Color[] Color = new Color[2]
	{
		UnityEngine.Color.red,
		UnityEngine.Color.green
	};

	public ColoredTape VerticalCT;

	public ColoredTape HorizontalCT;

	private void OnGUI()
	{
		if (GUILayout.Button("Change vertical colored tape's color"))
		{
			VerticalCT.SetColors(Colors);
		}
		if (GUILayout.Button("Change horizontal colored tape's color"))
		{
			HorizontalCT.SetColors(Colors);
		}
		if (GUILayout.Button("Reset"))
		{
			VerticalCT.SetColors(Color);
			HorizontalCT.SetColors(Color);
		}
	}
}
