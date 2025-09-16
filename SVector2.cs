using System;
using UnityEngine;

[Serializable]
public class SVector2
{
	public float x;

	public float y;

	public SVector2()
	{
		x = 0f;
		y = 0f;
	}

	public SVector2(float _x, float _y)
	{
		x = _x;
		y = _y;
	}

	public static implicit operator SVector2(Vector2 rValue)
	{
		return new SVector2(rValue.x, rValue.y);
	}

	public static implicit operator Vector2(SVector2 rValue)
	{
		return new Vector2(rValue.x, rValue.y);
	}
}
