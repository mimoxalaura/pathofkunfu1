using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenCapture : MonoBehaviour
{
	private RawImage breakImage;

	private bool isFading;

	private float fadeDuration = 0.01f;

	private float stopDuration = 0.01f;

	private Coroutine fadeCoroutine;

	private RawImage[] dividedImages;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private IEnumerator CaptureScreenCoroutine()
	{
		yield return new WaitForEndOfFrame();
		Texture2D screenTexture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, mipChain: false);
		screenTexture.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
		screenTexture.Apply();
		if (breakImage != null)
		{
			breakImage.texture = screenTexture;
			breakImage.color = new Color(breakImage.color.r, breakImage.color.g, breakImage.color.b, 1f);
			yield return new WaitForSeconds(stopDuration);
			SplitAndMoveImages(screenTexture);
		}
	}

	private void SplitAndMoveImages(Texture2D screenTexture)
	{
		int num = screenTexture.width / 2;
		int num2 = screenTexture.height / 2;
		Texture2D[] array = new Texture2D[4];
		for (int i = 0; i < 4; i++)
		{
			array[i] = new Texture2D(num, num2, TextureFormat.RGB24, mipChain: false);
		}
		array[0].SetPixels(screenTexture.GetPixels(0, num2, num, num2));
		array[1].SetPixels(screenTexture.GetPixels(num, num2, num, num2));
		array[2].SetPixels(screenTexture.GetPixels(0, 0, num, num2));
		array[3].SetPixels(screenTexture.GetPixels(num, 0, num, num2));
		Texture2D[] array2 = array;
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].Apply();
		}
		for (int k = 0; k < 4; k++)
		{
			dividedImages[k].texture = array[k];
			dividedImages[k].rectTransform.sizeDelta = new Vector2(num, num2);
			dividedImages[k].color = new Color(1f, 1f, 1f, 1f);
		}
		StartCoroutine(MoveDividedImagesCoroutine());
	}

	private IEnumerator MoveDividedImagesCoroutine()
	{
		Vector2[] targetPositions = new Vector2[4]
		{
			new Vector2(-19.2f, 10.8f),
			new Vector2(19.2f, 10.8f),
			new Vector2(-19.2f, -10.8f),
			new Vector2(19.2f, -10.8f)
		};
		float moveDuration = 0.5f;
		for (int i = 0; i < 4; i++)
		{
			Vector2 anchoredPosition = dividedImages[i].rectTransform.anchoredPosition;
			dividedImages[i].rectTransform.anchoredPosition = anchoredPosition + targetPositions[i];
		}
		float elapsedTime = 0f;
		while (elapsedTime < moveDuration)
		{
			for (int j = 0; j < 4; j++)
			{
				Vector2 vector = dividedImages[j].rectTransform.anchoredPosition - targetPositions[j];
				Vector2 b = vector + targetPositions[j];
				dividedImages[j].rectTransform.anchoredPosition = Vector2.Lerp(vector, b, elapsedTime / moveDuration);
			}
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		isFading = true;
		while (isFading)
		{
			RawImage[] array = dividedImages;
			foreach (RawImage rawImage in array)
			{
				rawImage.color = new Color(rawImage.color.r, rawImage.color.g, rawImage.color.b, Mathf.Lerp(rawImage.color.a, 0f, Time.deltaTime / fadeDuration));
				if (rawImage.color.a <= 0.01f)
				{
					rawImage.color = new Color(rawImage.color.r, rawImage.color.g, rawImage.color.b, 0f);
				}
			}
			if (dividedImages[3].color.a <= 0.01f)
			{
				isFading = false;
			}
			yield return null;
		}
		breakImage.color = new Color(breakImage.color.r, breakImage.color.g, breakImage.color.b, 0f);
	}

	private Vector2 GetCornerPosition(int index, RectTransform parentRect)
	{
		Vector2 size = parentRect.rect.size;
		Vector2 vector = new Vector2(size.x / 2f, size.y / 2f);
		return index switch
		{
			0 => new Vector2(0f - vector.x, vector.y), 
			1 => new Vector2(vector.x, vector.y), 
			2 => new Vector2(0f - vector.x, 0f - vector.y), 
			3 => new Vector2(vector.x, 0f - vector.y), 
			_ => Vector2.zero, 
		};
	}
}
