using DG.Tweening;
using UnityEngine;

public static class ScreenFadeHelper
{
	private static GameObject cacheSpriteGo;

	private static SpriteRenderer fadeSpriteRenderer;

	public const float defaultFadeDuration = 0.5f;

	public static void FadeTo(float endValue, float duration = 0.5f)
	{
		if (cacheSpriteGo == null)
		{
			cacheSpriteGo = new GameObject("ScreenFade");
			cacheSpriteGo.transform.SetParent(BattleARPG.Instance._transform);
			fadeSpriteRenderer = cacheSpriteGo.AddComponent<SpriteRenderer>();
			fadeSpriteRenderer.sprite = CreateFadeSprite();
			fadeSpriteRenderer.color = default(Color);
			fadeSpriteRenderer.sortingOrder = 32767;
		}
		fadeSpriteRenderer.DOFade(endValue, duration);
	}

	private static Sprite CreateFadeSprite()
	{
		int num = 50;
		int num2 = 50;
		Texture2D texture2D = new Texture2D(num, num2);
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				texture2D.SetPixel(i, j, Color.black);
			}
		}
		texture2D.Apply();
		return Sprite.Create(texture2D, new Rect(0f, 0f, num, num2), new Vector2(0.5f, 0.5f), 1f);
	}

	public static void ClearCache()
	{
		Object.Destroy(cacheSpriteGo);
		cacheSpriteGo = null;
		fadeSpriteRenderer = null;
	}
}
