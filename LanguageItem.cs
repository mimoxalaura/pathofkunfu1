using UnityEngine;
using UnityEngine.UI;

public class LanguageItem : MonoBehaviour
{
	[SerializeField]
	[InspectorShow("输入语言表的key")]
	private string m_key;

	public LanguageId myLanguageType = LanguageId.Language_JT;

	private void Start()
	{
		Text component = base.gameObject.GetComponent<Text>();
		if ((bool)component)
		{
			component.text = Singleton<LanguageManager>.Instance.GetTextByKey(m_key);
		}
	}

	[ContextMenu("进行多语言的数据重新加载", false)]
	public void GoLoadLanguageText()
	{
		LanguageLocal.UpDataLanguageText();
	}
}
