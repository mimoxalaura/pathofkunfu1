using UnityEngine;
using UnityEngine.UI;

public class UIMiJuanIem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("icon")]
	private Image m_icon;

	[SerializeField]
	[BindField("zhu")]
	private GameObject m_zhu;

	[SerializeField]
	[BindField("name")]
	private Text m_itemText;

	[SerializeField]
	[BindField("GoBtn")]
	private Button m_button;

	private MiJuanData m_miJuanData;

	public void SetUiData(MiJuanData data)
	{
		if (data != null)
		{
			m_miJuanData = data;
			m_icon.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByAtlasName("Skill", data.id.ToString());
			m_icon.name = data.id.ToString();
			m_itemText.text = data.name;
		}
	}
}
