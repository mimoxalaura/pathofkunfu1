using System;
using System.Drawing;
using Rewired.Utils.Classes.Data;

[Serializable]
public class SIntVector2
{
	public int x;

	public int y;

	public SIntVector2()
	{
		x = 0;
		y = 0;
	}

	public SIntVector2(int _x, int _y)
	{
		x = _x;
		y = _y;
	}

	public static implicit operator SIntVector2(IntVector2 rValue)
	{
		return new SIntVector2(rValue.x, rValue.y);
	}

	public static implicit operator IntVector2(SIntVector2 rValue)
	{
		return new IntVector2(rValue.x, rValue.y);
	}

	public static implicit operator SIntVector2(Point rValue)
	{
		return new SIntVector2(rValue.X, rValue.Y);
	}

	public static implicit operator Point(SIntVector2 rValue)
	{
		return new Point(rValue.x, rValue.y);
	}
}
