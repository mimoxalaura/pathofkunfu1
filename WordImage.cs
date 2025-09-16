using UnityEngine;
using UnityEngine.UI;

public class WordImage : MonoBehaviour
{
	public Sprite s;

	public void OnEnable()
	{
		if (WordManager.Singleton.Open)
		{
			GetComponent<Image>().sprite = s;
		}
	}
}
