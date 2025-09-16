using UnityEngine;
using UnityEngine.UI;

public class UIAcupointItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("hui")]
	private GameObject m_hui;

	[SerializeField]
	[BindField("hong")]
	private GameObject m_hong;

	[SerializeField]
	[BindField("huang")]
	private GameObject m_huang;

	[SerializeField]
	[BindField("Tip")]
	private Text m_tip;

	private int m_style;

	private int m_index;

	public void SetUiData(int style, AcupointData acupointData, int index)
	{
		switch (style)
		{
		case 1:
			m_hui.gameObject.SetActive(value: true);
			break;
		case 2:
			m_hong.gameObject.SetActive(value: true);
			break;
		case 3:
			m_huang.gameObject.SetActive(value: true);
			if (acupointData != null)
			{
				TipsShowContect tipsShowContect = new TipsShowContect();
				tipsShowContect.m_title = acupointData.name;
				if (WordManager.Singleton.Open)
				{
					tipsShowContect.m_content = acupointData.tip1.Replace("内功攻击", "ATTACK").Replace("外功攻击", "ATTACK").Replace("气血上限", "Max HP")
						.Replace("内劲增长", "Inner Power Growth")
						.Replace("体力上限", "Max Stamina")
						.Replace("体力回复", "Stamina Recovery")
						.Replace("反伤", "Damage Reflection");
				}
				else
				{
					tipsShowContect.m_content = acupointData.tip1;
				}
				if ((bool)m_huang.GetComponent<CommonTips>())
				{
					m_huang.GetComponent<CommonTips>().SetUiData(tipsShowContect);
				}
			}
			break;
		}
		m_style = style;
		m_tip.text = acupointData.name;
		m_index = index;
	}

	public int GetStyle()
	{
		return m_style;
	}

	public int GetIndex()
	{
		return m_index;
	}
}
