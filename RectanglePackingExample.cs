using System;
using System.Collections.Generic;
using DaVikingCode.RectanglePacking;
using UnityEngine;
using UnityEngine.UI;

public class RectanglePackingExample : MonoBehaviour
{
	private const int RECTANGLE_COUNT = 500;

	private const float SIZE_MULTIPLIER = 2f;

	private Texture2D mTexture;

	private Color32[] mFillColor;

	private RectanglePacker mPacker;

	private List<Rect> mRectangles = new List<Rect>();

	public Image img;

	public Slider sliderWidth;

	public Slider sliderHeight;

	public Text packingTimeText;

	private void Start()
	{
		mTexture = new Texture2D((int)sliderWidth.value, (int)sliderHeight.value, TextureFormat.ARGB32, mipChain: false);
		mFillColor = mTexture.GetPixels32();
		for (int i = 0; i < mFillColor.Length; i++)
		{
			mFillColor[i] = Color.clear;
		}
		img.sprite = Sprite.Create(mTexture, new Rect(0f, 0f, mTexture.width, mTexture.height), Vector2.zero);
		createRectangles();
		updateRectangles();
		sliderWidth.onValueChanged.AddListener(updatePackingBox);
		sliderHeight.onValueChanged.AddListener(updatePackingBox);
	}

	private void updatePackingBox(float value)
	{
		updateRectangles();
	}

	private void createRectangles()
	{
		for (int i = 0; i < 10; i++)
		{
			int num = (int)(40f + Mathf.Floor(UnityEngine.Random.value * 8f) * 2f * 2f);
			int num2 = (int)(40f + Mathf.Floor(UnityEngine.Random.value * 8f) * 2f * 2f);
			mRectangles.Add(new Rect(0f, 0f, num, num2));
		}
		for (int j = 10; j < 500; j++)
		{
			int num = (int)(6f + Mathf.Floor(UnityEngine.Random.value * 8f) * 2f);
			int num2 = (int)(6f + Mathf.Floor(UnityEngine.Random.value * 8f) * 2f);
			mRectangles.Add(new Rect(0f, 0f, num, num2));
		}
	}

	private void updateRectangles()
	{
		DateTime now = DateTime.Now;
		if (mPacker == null)
		{
			mPacker = new RectanglePacker((int)sliderWidth.value, (int)sliderHeight.value, 1);
		}
		else
		{
			mPacker.reset((int)sliderWidth.value, (int)sliderHeight.value, 1);
		}
		for (int i = 0; i < 500; i++)
		{
			mPacker.insertRectangle((int)mRectangles[i].width, (int)mRectangles[i].height, i);
		}
		mPacker.packRectangles();
		DateTime now2 = DateTime.Now;
		if (mPacker.rectangleCount <= 0)
		{
			return;
		}
		packingTimeText.text = mPacker.rectangleCount + " rectangles packed in " + (now2 - now).Milliseconds + "ms";
		mTexture.SetPixels32(mFillColor);
		IntegerRectangle integerRectangle = new IntegerRectangle();
		for (int j = 0; j < mPacker.rectangleCount; j++)
		{
			integerRectangle = mPacker.getRectangle(j, integerRectangle);
			int num = integerRectangle.width * integerRectangle.height;
			Color32[] array = new Color32[num];
			for (int k = 0; k < num; k++)
			{
				array[k] = Color.black;
			}
			mTexture.SetPixels32(integerRectangle.x, integerRectangle.y, integerRectangle.width, integerRectangle.height, array);
			int rectangleId = mPacker.getRectangleId(j);
			Color color = convertHexToRGBA((uint)(4279703299u + ((18 * ((rectangleId + 4) % 13) << 16) + (31 * (rectangleId * 3 % 8) << 8) + 63 * ((rectangleId + 1) * 3 % 5))));
			num -= 4;
			array = new Color32[num];
			for (int l = 0; l < num; l++)
			{
				array[l] = color;
			}
			mTexture.SetPixels32(integerRectangle.x + 1, integerRectangle.y + 1, integerRectangle.width - 2, integerRectangle.height - 2, array);
		}
		mTexture.Apply();
	}

	private Color32 convertHexToRGBA(uint color)
	{
		return new Color32((byte)((color >> 16) & 0xFF), (byte)((color >> 8) & 0xFF), (byte)(color & 0xFF), (byte)((color >> 24) & 0xFF));
	}
}
