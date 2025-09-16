using System;
using UnityEngine;
using UnityEngine.UI;

public class Word : MonoBehaviour
{
	[SerializeField]
	[Tooltip("文字表唯一标识")]
	private int ID;

	[SerializeField]
	[Tooltip("是否使用图片替代文本")]
	private bool UseImage;

	[Header("Image Mode Settings")]
	[SerializeField]
	[Tooltip("替换文本的字体大小")]
	private int NewTextFontSize = 20;

	[SerializeField]
	[Tooltip("图片模式专用字体")]
	private Font ImageModeFont;

	[SerializeField]
	[Tooltip("文本显示颜色")]
	private Color TextColor = Color.white;

	private bool open = true;

	[SerializeField]
	private bool UseSpecial;

	[SerializeField]
	private string SpecialText;

	public void Awake()
	{
		if (WordManager.Singleton.Open)
		{
			Init();
		}
		if (WordManager.Singleton.Open)
		{
			Invoke("DelayInit", 0.07f);
		}
	}

	private void Init()
	{
		if (!WordManager.Singleton.Open)
		{
			return;
		}
		if (UseImage)
		{
			Image component = GetComponent<Image>();
			if (component != null)
			{
				component.color = new Color(1f, 1f, 1f, 0f);
			}
			Transform transform = base.transform.Find("TextChild");
			GameObject gameObject;
			if (transform == null)
			{
				gameObject = new GameObject("TextChild");
				gameObject.transform.SetParent(base.transform);
				RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.one;
				rectTransform.offsetMin = Vector2.zero;
				rectTransform.offsetMax = Vector2.zero;
				rectTransform.localScale = Vector3.one;
			}
			else
			{
				gameObject = transform.gameObject;
				gameObject.SetActive(value: true);
			}
			Text textComponent = gameObject.GetComponent<Text>() ?? gameObject.AddComponent<Text>();
			textComponent.font = ImageModeFont;
			textComponent.fontSize = NewTextFontSize;
			textComponent.color = TextColor;
			textComponent.alignment = TextAnchor.MiddleCenter;
			textComponent.resizeTextForBestFit = true;
			textComponent.resizeTextMinSize = NewTextFontSize;
			textComponent.resizeTextMaxSize = NewTextFontSize + 10;
			textComponent.horizontalOverflow = HorizontalWrapMode.Wrap;
			textComponent.verticalOverflow = VerticalWrapMode.Truncate;
			ID.IfNotZero((Action)delegate
			{
				textComponent.text = WordManager.Singleton.GetWord(ID);
			});
			return;
		}
		Text textComponent2 = GetComponent<Text>();
		if (textComponent2 == null)
		{
			Debug.LogError("非图片文本需要Text组件", this);
			return;
		}
		if (textComponent2.font == null)
		{
			textComponent2.font = ImageModeFont;
		}
		textComponent2.resizeTextForBestFit = true;
		textComponent2.resizeTextMinSize = 10;
		textComponent2.resizeTextMaxSize = 50;
		textComponent2.horizontalOverflow = HorizontalWrapMode.Wrap;
		textComponent2.verticalOverflow = VerticalWrapMode.Truncate;
		ID.IfNotZero((Action)delegate
		{
			textComponent2.text = WordManager.Singleton.GetWord(ID);
		});
	}

	private void DelayInit()
	{
		if (!WordManager.Singleton.Open || UseImage)
		{
			return;
		}
		Text textComponent = GetComponent<Text>();
		if (!(textComponent == null))
		{
			if (textComponent.font == null)
			{
				textComponent.font = ImageModeFont;
			}
			textComponent.resizeTextForBestFit = true;
			textComponent.resizeTextMinSize = 10;
			textComponent.resizeTextMaxSize = 50;
			textComponent.horizontalOverflow = HorizontalWrapMode.Wrap;
			textComponent.verticalOverflow = VerticalWrapMode.Truncate;
			ID.IfNotZero((Action)delegate
			{
				textComponent.text = WordManager.Singleton.GetWord(ID);
			});
			if (UseSpecial && !SteamHelper.GetCurrentGameLanguage().Contains("chinese"))
			{
				textComponent.text = SpecialText;
			}
		}
	}
}
