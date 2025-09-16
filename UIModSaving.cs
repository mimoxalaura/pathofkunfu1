using UnityEngine;
using UnityEngine.UI;

public class UIModSaving : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Bg/center/tip")]
	public Text tex_tip;

	public static UIModSaving OpenView()
	{
		return UIManager.Instance.OpenUI<UIModSaving>().GetComponent<UIModSaving>();
	}

	public static void CloseView()
	{
		UIManager.Instance.CloseUI<UIModSaving>();
	}

	private void OnEnable()
	{
		this.DelayDoSomething(30f, OnOverTime);
	}

	private void OnDisable()
	{
	}

	private void OnOverTime()
	{
		UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "to much time to wait" : "保存超时", 0L);
		CloseView();
	}
}
