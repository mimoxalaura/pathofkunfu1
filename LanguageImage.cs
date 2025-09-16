using UnityEngine;
using UnityEngine.UI;

public class LanguageImage : MonoBehaviour
{
	private void Start()
	{
		Image component = GetComponent<Image>();
		if ((bool)component)
		{
			component.sprite = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName(component.sprite.name);
			component.SetNativeSize();
		}
	}
}
