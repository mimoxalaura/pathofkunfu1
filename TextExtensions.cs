using UnityEngine;
using UnityEngine.UI;

public static class TextExtensions
{
	public static TextGenerator textGenerator;

	public static float GetTextPreferredHeight(this Text text, string content, Transform transCanvas)
	{
		if (text == null || content == null)
		{
			return 0f;
		}
		if (textGenerator == null)
		{
			textGenerator = new TextGenerator();
		}
		Vector2 extents = text.GetComponent<RectTransform>().rect.size * transCanvas.localScale;
		TextGenerationSettings generationSettings = text.GetGenerationSettings(extents);
		return textGenerator.GetPreferredHeight(content, generationSettings);
	}

	public static float GetTextPreferredWidth(this Text text, string content)
	{
		if (text == null || content == null)
		{
			return 0f;
		}
		if (textGenerator == null)
		{
			textGenerator = new TextGenerator();
		}
		Vector2 size = text.GetComponent<RectTransform>().rect.size;
		TextGenerationSettings generationSettings = text.GetGenerationSettings(size);
		return textGenerator.GetPreferredWidth(content, generationSettings);
	}

	public static string[] GetPageStrArray(this Text text, string content, Transform transCanvas)
	{
		if (text == null || string.IsNullOrEmpty(content))
		{
			return null;
		}
		if (textGenerator == null)
		{
			textGenerator = new TextGenerator();
		}
		Rect rect = text.GetComponent<RectTransform>().rect;
		_ = rect.size;
		float textPreferredHeight = text.GetTextPreferredHeight(content, transCanvas);
		int num = 1;
		if (textPreferredHeight > rect.height)
		{
			num = Mathf.CeilToInt(textPreferredHeight / rect.height);
		}
		string[] array = new string[num];
		if (num == 1)
		{
			array[0] = content;
		}
		else
		{
			int length = content.Length;
			int num2 = length / num;
			int i = 0;
			string text2 = null;
			int num3 = 0;
			bool flag = false;
			for (; i < num; i++)
			{
				if (text2 == null)
				{
					text2 = ((num2 < content.Length) ? content.Substring(0, num2) : content);
				}
				length = content.Length;
				if (text.GetTextPreferredHeight(text2, transCanvas) <= rect.height)
				{
					flag = false;
					do
					{
						num3 = text2.Length;
						if (num3 >= length)
						{
							flag = true;
							break;
						}
						text2 += content[num3];
					}
					while (text.GetTextPreferredHeight(text2, transCanvas) <= rect.height);
					if (!flag)
					{
						text2 = text2.Remove(text2.Length - 1);
					}
				}
				else
				{
					do
					{
						text2 = text2.Remove(text2.Length - 1);
					}
					while (text.GetTextPreferredHeight(text2, transCanvas) > rect.height);
				}
				array[i] = text2;
				if (text2.Equals(content))
				{
					break;
				}
				content = content.Replace(text2, string.Empty);
				num2 = text2.Length;
				text2 = null;
			}
		}
		return array;
	}
}
