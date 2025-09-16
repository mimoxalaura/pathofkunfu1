using System.Collections.Generic;
using UnityEngine;

[SerializeField]
public class Picture
{
	public Texture2D texture;

	public string name { get; set; }

	public int padding { get; set; }

	public int w { get; set; }

	public int h { get; set; }

	public List<SpriteData> listSprite { get; set; }

	public List<SpriteData> listEmpty { get; set; }

	public void Clear()
	{
		if (listEmpty != null && listEmpty.Count > 0)
		{
			listEmpty.Clear();
			listEmpty = null;
		}
		if (listSprite != null && listSprite.Count > 0)
		{
			listSprite.Clear();
			listSprite = null;
		}
	}

	public SpriteData GetSpriteData()
	{
		return new SpriteData();
	}

	public SpriteData PackSprite(Sprite sprite)
	{
		if (listEmpty == null || listEmpty.Count == 0)
		{
			return null;
		}
		Rect rect = sprite.rect;
		int num = (int)rect.width;
		int num2 = (int)rect.height;
		if (num > w || num2 > h)
		{
			return null;
		}
		int num3 = -1;
		int count = listEmpty.Count;
		if (count > 1)
		{
			listEmpty.Sort((SpriteData a, SpriteData b) => b.y - a.y);
		}
		SpriteData spriteData = null;
		SpriteData spriteData2 = null;
		for (int num4 = 0; num4 < count; num4++)
		{
			spriteData = listEmpty[num4];
			if (spriteData.w < num || spriteData.h < num2)
			{
				continue;
			}
			if (spriteData2 != null)
			{
				if (spriteData.area < spriteData2.area)
				{
					num3 = num4;
					spriteData2 = spriteData;
				}
			}
			else
			{
				spriteData2 = spriteData;
				num3 = num4;
			}
		}
		SpriteData spriteData3 = null;
		if (spriteData2 != null)
		{
			listEmpty.RemoveAt(num3);
			count--;
			spriteData3 = GetSpriteData();
			spriteData3.x = spriteData2.x;
			spriteData3.y = spriteData2.y;
			spriteData3.w = num;
			spriteData3.h = num2;
			spriteData3.name = sprite.name;
			listSprite.Add(spriteData3);
			Color[] pixels = sprite.texture.GetPixels((int)rect.x, (int)rect.y, num, num2);
			texture.SetPixels(spriteData3.x, spriteData3.y, num, num2, pixels);
			if (spriteData2.w - num <= padding)
			{
				spriteData3.xPadding = false;
				if (spriteData2.w == num && spriteData2.maxX < w)
				{
					count = listEmpty.Count;
					for (int num5 = num3; num5 < count; num5++)
					{
						if (listEmpty[num5].IsRightDiretion(spriteData3))
						{
							listEmpty[num5].w -= padding;
							listEmpty[num5].x += padding;
							if (listEmpty[num5].w <= 0)
							{
								listEmpty.RemoveAt(num5);
							}
							break;
						}
					}
				}
			}
			else
			{
				spriteData3.w += padding;
				spriteData3.xPadding = true;
				spriteData = GetSpriteData();
				spriteData.x = spriteData3.maxX;
				spriteData.y = spriteData3.y;
				spriteData.w = spriteData2.w - (num + padding);
				spriteData.h = num2;
				listEmpty.Add(spriteData);
			}
			if (spriteData2.h - num2 <= padding)
			{
				spriteData3.yPadding = false;
				if (spriteData2.h == num2 && spriteData2.maxY < h)
				{
					count = listEmpty.Count;
					for (int num6 = num3; num6 < count; num6++)
					{
						if (listEmpty[num6].IsUpDiretion(spriteData3))
						{
							listEmpty[num6].h -= padding;
							listEmpty[num6].y += padding;
							if (listEmpty[num6].h <= 0)
							{
								listEmpty.RemoveAt(num6);
							}
							break;
						}
					}
				}
			}
			else
			{
				spriteData3.h += padding;
				spriteData3.yPadding = true;
				spriteData = GetSpriteData();
				spriteData.x = spriteData3.x;
				spriteData.y = spriteData3.maxY;
				spriteData.w = spriteData2.w;
				spriteData.h = spriteData2.h - (num2 + padding);
				listEmpty.Add(spriteData);
			}
		}
		return spriteData3;
	}

	public void Init(int w, int h, int padding)
	{
		Clear();
		this.w = w;
		this.h = h;
		this.padding = padding;
		if (texture == null)
		{
			texture = new Texture2D(w, h, TextureFormat.RGBA32, mipChain: false);
		}
		else
		{
			texture.Reinitialize(w, h);
		}
		texture.SetPixels(new Color[w * h]);
		if (listEmpty == null)
		{
			listEmpty = new List<SpriteData>();
		}
		if (listSprite == null)
		{
			listSprite = new List<SpriteData>();
		}
		SpriteData spriteData = GetSpriteData();
		spriteData.x = 0;
		spriteData.y = 0;
		spriteData.w = w;
		spriteData.h = h;
		listEmpty.Add(spriteData);
	}

	public void EndPackSprite()
	{
		if (!(texture != null))
		{
			return;
		}
		texture.Apply();
		if (listEmpty == null || listEmpty.Count <= 0)
		{
			return;
		}
		listEmpty.Sort((SpriteData a, SpriteData b) => b.w - a.w);
		SpriteData spriteData = listEmpty[0];
		if (spriteData.w == w)
		{
			int num = 64;
			if (spriteData.y > 1024)
			{
				num = 2048;
			}
			else if (spriteData.y > 512)
			{
				num = 1024;
			}
			else if (spriteData.y > 256)
			{
				num = 512;
			}
			else if (spriteData.y > 128)
			{
				num = 256;
			}
			else if (spriteData.y > 64)
			{
				num = 128;
			}
			if (texture.height > num)
			{
				Color[] pixels = texture.GetPixels(0, 0, texture.width, num);
				texture.Reinitialize(texture.width, num);
				texture.SetPixels(pixels);
				listEmpty.RemoveAt(0);
				h = num;
			}
		}
	}
}
