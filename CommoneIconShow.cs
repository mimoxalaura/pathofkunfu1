using UnityEngine;
using UnityEngine.UI;

public class CommoneIconShow : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("icon")]
	private Image m_icon;

	[SerializeField]
	[BindField("name")]
	private Text m_itemText;

	public void SetUiData(string AtlasName, string spriteName, string showName)
	{
		m_icon.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByAtlasName(AtlasName, spriteName);
		m_icon.name = spriteName;
		m_itemText.text = showName;
	}
}
