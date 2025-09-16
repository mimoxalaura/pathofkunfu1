using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UILoading : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Content/UIProgressBar")]
	private UIProgressBar m_loadingBar;

	[SerializeField]
	[BindField("Content/UIProgressBar/Percent")]
	private Text m_tip;

	private Animation anim;

	[SerializeField]
	[BindField("Img_Loading")]
	private Image img_Loading;

	[SerializeField]
	private Sprite defaultLoadingBg;

	private void Awake()
	{
		EventSystem.Bind(EventName.OnCloseLoading, CloseLoading);
		EventSystem.Bind<float>(EventName.OnLoadingValue, OnLoadingValue);
		anim = GetComponent<Animation>();
		UIManager.Instance.CloseYiWaiUI();
		UIAttributeExtra.Instance.SkillList = null;
	}

	private void Start()
	{
		AutoSetLoading();
	}

	private void OnDestroy()
	{
		EventSystem.UnBind(EventName.OnCloseLoading, CloseLoading);
		EventSystem.UnBind<float>(EventName.OnLoadingValue, OnLoadingValue);
	}

	private void AutoSetLoading()
	{
		if (MapManager.Instance == null)
		{
			img_Loading.sprite = defaultLoadingBg;
			return;
		}
		int num = Random.Range(1, 16);
		Sprite sprite = Resources.Load<Sprite>($"Texture/Loading/loadingBg_ ({num})");
		if (sprite == null)
		{
			sprite = defaultLoadingBg;
		}
		img_Loading.sprite = sprite;
	}

	private void OnLoadingValue(float value)
	{
		SetBarVale(value);
	}

	public void SetBarVale(float value, string tips = "")
	{
		if (value >= 1f)
		{
			value = 1f;
		}
		m_loadingBar.Value = value;
		if (string.IsNullOrEmpty(tips))
		{
			string text = $"{(int)(value * 100f)}%";
			m_tip.text = text;
		}
		else
		{
			m_tip.text = tips;
		}
	}

	public void CloseLoading()
	{
		anim.Play("loadingViewFadeOut");
		float length = anim["loadingViewFadeOut"].length;
		this.DelayDoSomething(length, delegate
		{
			UIManager.Instance.CloseUI<UILoading>(destroy: true);
		});
	}
}
