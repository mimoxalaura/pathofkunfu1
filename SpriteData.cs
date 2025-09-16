using UnityEngine;

[SerializeField]
public class SpriteData
{
	private int _area;

	public int x { get; set; }

	public int y { get; set; }

	public int w { get; set; }

	public int h { get; set; }

	public bool xPadding { get; set; }

	public bool yPadding { get; set; }

	public string name { get; set; }

	public int maxX => x + w;

	public int maxY => y + h;

	public int area
	{
		get
		{
			if (_area == 0)
			{
				_area = w * h;
			}
			return _area;
		}
	}

	public SpriteData()
	{
	}

	public SpriteData(ref int _x, ref int _y, ref int _w, ref int _h)
	{
		x = _x;
		y = _y;
		w = _w;
		h = _h;
		xPadding = false;
		yPadding = false;
	}

	public bool Overlaps(SpriteData other)
	{
		if (other.x >= maxX || x >= other.maxX)
		{
			return false;
		}
		if (other.y >= maxY || y >= other.maxY)
		{
			return false;
		}
		return true;
	}

	public bool IsIn(SpriteData other)
	{
		if (x >= other.x && maxX <= other.maxX && y >= other.y && maxY <= other.maxY)
		{
			return true;
		}
		return false;
	}

	public bool Contains(ref int _x, ref int _y, ref int _maxX, ref int _maxY)
	{
		if (_x >= x && _maxX <= maxX && _y >= y && _maxY <= maxY)
		{
			return true;
		}
		return false;
	}

	public bool IsUpDiretion(SpriteData other)
	{
		if (y == other.maxY && other.x >= x && other.maxX <= maxX)
		{
			return true;
		}
		return false;
	}

	public bool IsRightDiretion(SpriteData other)
	{
		if (x == other.maxX && other.y >= y && other.maxY <= maxY)
		{
			return true;
		}
		return false;
	}

	public bool IsNotLessThen(ref int _w, ref int _h)
	{
		if (w >= _w)
		{
			return h >= _h;
		}
		return false;
	}

	public bool IsWidthNotLessThen(ref int _w)
	{
		return w >= _w;
	}

	public bool IsHeightNotLessThen(ref int _h)
	{
		return h >= _h;
	}
}
