using SpringGUI;
using UnityEngine;

public class DoubleLongClickButton : MonoBehaviour
{
	public DoubleClickButton DoubleClickButton;

	public LongClickButton LongClickButton;

	public void Start()
	{
		DoubleClickButton.onDoubleClick.AddListener(delegate
		{
			Debug.Log("Double click button");
		});
		LongClickButton.onLongClick.AddListener(delegate
		{
			Debug.Log("Long click button");
		});
	}
}
