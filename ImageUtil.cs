using System.Collections.Generic;
using UnityEngine;

public static class ImageUtil
{
	public static int maxImageSize = 2048;

	public static Texture2D[] SplitTo4PNG(this Texture2D texture2D)
	{
		if (texture2D == null)
		{
			return null;
		}
		_ = new Texture2D[4];
		int num = texture2D.width / 2;
		int num2 = texture2D.height / 2;
		int num3 = 2;
		Texture2D texture2D2 = null;
		string text = Application.persistentDataPath + "/temp";
		FileUtil.CreateDirectory(text);
		Debug.Log($"<color=#ff0000>path:</color>{text}");
		for (int i = 0; i < num3; i++)
		{
			for (int j = 0; j < num3; j++)
			{
				int num4 = i * num;
				int num5 = j * num2;
				int num6 = ((i != num3 - 1) ? num : (texture2D.width - num4));
				int num7 = ((j != num3 - 1) ? num2 : (texture2D.height - num5));
				texture2D2 = new Texture2D(num6, num7, TextureFormat.ARGB32, mipChain: false);
				texture2D2.SetPixels(texture2D.GetPixels(num4, num5, num6, num7));
				texture2D2.Apply();
				FileUtil.SaveFile($"{text}/{num4}_{num5}_{num6}_{num7}.png", texture2D2.EncodeToPNG());
			}
		}
		return null;
	}

	public static List<Texture2D> SplitToTexture(this Texture2D texture2D, int maxSize, out List<SpriteData> spriteDatas)
	{
		if (texture2D.width <= maxSize && texture2D.height <= maxSize)
		{
			spriteDatas = null;
			return null;
		}
		List<Texture2D> list = new List<Texture2D>();
		List<SpriteData> list2 = new List<SpriteData>();
		float num = maxSize;
		int num2 = Mathf.CeilToInt((float)texture2D.width / num);
		int num3 = Mathf.CeilToInt((float)texture2D.height / num);
		int num4 = 2;
		int num5 = 0;
		SpriteData spriteData = null;
		Texture2D texture2D2 = null;
		for (int i = 0; i < num2; i++)
		{
			int num6 = ((i != 0) ? (i * maxSize - num4 * i) : 0);
			int num7 = ((num6 + maxSize <= texture2D.width) ? maxSize : (texture2D.width - num6));
			for (int j = 0; j < num3; j++)
			{
				int num8 = ((j != 0) ? (j * maxSize - j * num4) : 0);
				int num9 = ((j < num3 - 1) ? maxSize : (texture2D.height - num8));
				num5 = i * num3 + j;
				texture2D2 = new Texture2D(num7, num9, TextureFormat.ARGB32, mipChain: false);
				texture2D2.SetPixels(texture2D.GetPixels(num6, num8, num7, num9));
				texture2D2.Apply();
				list.Add(texture2D2);
				spriteData = new SpriteData();
				spriteData.x = num6;
				spriteData.y = num8;
				spriteData.w = num7;
				spriteData.h = num9;
				spriteData.name = num5.ToString();
				list2.Add(spriteData);
			}
		}
		spriteDatas = list2;
		return list;
	}

	public static List<Picture> PackSprites(List<Texture2D> listTexture, int maxSize, int padding)
	{
		if (listTexture == null || listTexture.Count <= 1)
		{
			return null;
		}
		List<Sprite> list = new List<Sprite>();
		Sprite sprite = null;
		for (int i = 0; i < listTexture.Count; i++)
		{
			if (listTexture[i].width <= maxSize && listTexture[i].height <= maxSize)
			{
				sprite = Sprite.Create(listTexture[i], new Rect(0f, 0f, listTexture[i].width, listTexture[i].height), new Vector2(0.5f, 0.5f));
				sprite.name = listTexture[i].name;
				list.Add(sprite);
			}
		}
		return PackSprites(list, maxSize, padding);
	}

	public static List<Picture> PackSprites(List<Sprite> listSprite, int maxSize, int padding)
	{
		List<Picture> result = null;
		if (listSprite == null || listSprite.Count == 0)
		{
			return result;
		}
		int padding2 = 2;
		result = new List<Picture>();
		Picture picture = GetPicture(ref maxSize, ref padding2);
		result.Add(picture);
		Sprite sprite = null;
		int num = 1;
		bool flag = false;
		int width;
		int height;
		listSprite.Sort(delegate(Sprite a, Sprite b)
		{
			width = (int)Mathf.Max(b.rect.width, b.rect.height);
			height = (int)Mathf.Max(a.rect.width, a.rect.height);
			return width - height;
		});
		for (int num2 = 0; num2 < listSprite.Count; num2++)
		{
			sprite = listSprite[num2];
			if (sprite == null)
			{
				continue;
			}
			width = (int)sprite.rect.width;
			if (width > maxSize)
			{
				continue;
			}
			height = (int)sprite.rect.height;
			if (height > maxSize || (width == maxSize && height == maxSize))
			{
				continue;
			}
			flag = false;
			for (int num3 = 0; num3 < num; num3++)
			{
				if (result[num3].PackSprite(sprite) != null)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				picture = GetPicture(ref maxSize, ref padding2);
				picture.PackSprite(sprite);
				result.Add(picture);
				num++;
			}
		}
		for (int num4 = 0; num4 < result.Count; num4++)
		{
			result[num4].EndPackSprite();
		}
		return result;
	}

	public static Picture GetPicture(ref int maxSize, ref int padding)
	{
		Picture picture = new Picture();
		picture.Init(maxSize, maxSize, padding);
		return picture;
	}

	public static void PushBackPicture(List<Picture> pictures)
	{
		if (pictures != null)
		{
			pictures.Clear();
			pictures = null;
		}
	}
}
