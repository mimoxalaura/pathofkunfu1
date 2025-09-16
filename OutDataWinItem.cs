using UnityEngine;
using UnityEngine.UI;

public class OutDataWinItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Tip")]
	private Text m_tip;

	[SerializeField]
	[BindField("select")]
	private GameObject m_select;

	private string m_myData = "";

	private Toggle tog;

	private void Start()
	{
		tog = base.gameObject.GetComponent<Toggle>();
		tog.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnToggleClick(tog, isOn);
		});
		tog.onValueChanged.AddListener(delegate(bool isOn)
		{
			OnToggleClick(tog, isOn);
		});
	}

	private void OnToggleClick(Toggle toggle, bool isOn)
	{
		m_select.SetActive(isOn && toggle.name == tog.name);
	}

	public void SetData(string name, string data)
	{
		m_tip.text = name;
		m_myData = data;
	}

	public bool GetSelectObjActive()
	{
		return m_select.activeSelf;
	}

	public void SetSelectActive()
	{
		m_select.SetActive(value: true);
	}

	public string GetData()
	{
		return m_myData;
	}
}
