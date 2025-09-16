using UnityEngine;

public class UIMainTip : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("tip1")]
	private GameObject m_tip1;

	private int m_select;

	public void SetUiData(int select)
	{
		base.gameObject.SetActive(value: true);
		m_select = select;
	}

	public void CloseUi()
	{
		base.gameObject.SetActive(value: false);
	}

	private void Start()
	{
		if (m_select == 1)
		{
			m_tip1.SetActive(value: true);
		}
	}
}
