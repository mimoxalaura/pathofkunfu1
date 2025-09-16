using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIRead2 : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	private Transform _transform;

	private GameObject _gameObject;

	private CanvasGroup canvasGroup;

	private bool isOnClose;

	private string content;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		canvasGroup = GetComponent<CanvasGroup>();
		buttons[0].onClick.RemoveAllListeners();
		buttons[0].onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			if (texts[0].IsSkippable())
			{
				texts[0].SkipTypeText();
			}
			buttons[0].enabled = true;
		});
	}

	private void OnDestroy()
	{
		_transform = null;
		_gameObject = null;
	}

	public void OnClose()
	{
		UIManager.Instance.CloseUI("UIRead2");
		UIManager.Instance.CloseAllPopWinItems();
	}

	public void ShowText(string _content)
	{
		content = _content;
		content = content.Replace("/n", "\n");
		texts[0].text = string.Empty;
	}

	private void OnEnable()
	{
		if (canvasGroup != null)
		{
			canvasGroup.alpha = 0f;
			DOTween.To(() => canvasGroup.alpha, delegate(float value)
			{
				canvasGroup.alpha = value;
			}, 1f, 2f);
		}
		this.DelayDoSomething(1.5f, delegate
		{
			texts[0].TypeText(content);
		});
	}

	private void OnDisable()
	{
		isOnClose = false;
	}
}
