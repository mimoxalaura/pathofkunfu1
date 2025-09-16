using System;
using System.Collections.Generic;
using System.Drawing;
using GMap;
using UnityEngine;

public static class PointExtensions
{
	private static int disX;

	private static int disY;

	private static int distanceX = 2;

	private static int distanceY = 1;

	private static int indexTag = 1;

	private static TileData temp_tileDataMain;

	private static TileData temp_tileDataOther;

	private static Point temp_point;

	public static int GetSometricDistance(this Point a, Point b)
	{
		disX = Mathf.Abs(a.X - b.X);
		disY = Mathf.Abs(a.Y - b.Y);
		return disX * distanceX + disY;
	}

	public static IEnumerable<Point> GetSometricFourDirections(this Point target)
	{
		if ((target.Y & indexTag) == indexTag)
		{
			yield return new Point(target.X, target.Y + 1);
			yield return new Point(target.X, target.Y - 1);
			yield return new Point(target.X - 1, target.Y - 1);
			yield return new Point(target.X - 1, target.Y + 1);
		}
		else
		{
			yield return new Point(target.X + 1, target.Y + 1);
			yield return new Point(target.X + 1, target.Y - 1);
			yield return new Point(target.X, target.Y - 1);
			yield return new Point(target.X, target.Y + 1);
		}
	}

	public static IEnumerable<Point> GetFourDirections2(this Point target, int mapId)
	{
		temp_tileDataMain = MapManager.Instance.GetMapTileData(mapId, target);
		if (temp_tileDataMain != null)
		{
			bool isStairway = false;
			if (temp_tileDataMain.Function != null)
			{
				FuncType funcType = (FuncType)temp_tileDataMain.Function.FuncType;
				isStairway = funcType == FuncType.楼梯3;
			}
			int height = temp_tileDataMain.Height;
			if ((temp_tileDataMain.CloseDirection & 1) != 1)
			{
				temp_point = target;
				temp_point.Offset(0, 1);
				temp_tileDataOther = MapManager.Instance.GetMapTileData(mapId, temp_point);
				if (temp_tileDataOther != null && (temp_tileDataOther.CloseDirection & 4) != 4)
				{
					bool flag = false;
					if (temp_tileDataOther.Function != null)
					{
						flag = temp_tileDataOther.Function.FuncType == 3;
					}
					if (height == temp_tileDataOther.Height || ((isStairway || flag) && Mathf.Abs(height - temp_tileDataOther.Height) == 1))
					{
						yield return temp_point;
					}
				}
			}
			if ((temp_tileDataMain.CloseDirection & 2) != 2)
			{
				temp_point = target;
				temp_point.Offset(-1, 0);
				temp_tileDataOther = MapManager.Instance.GetMapTileData(mapId, temp_point);
				if (temp_tileDataOther != null && (temp_tileDataOther.CloseDirection & 8) != 8)
				{
					bool flag = false;
					if (temp_tileDataOther.Function != null)
					{
						flag = temp_tileDataOther.Function.FuncType == 3;
					}
					if (height == temp_tileDataOther.Height || ((isStairway || flag) && Mathf.Abs(height - temp_tileDataOther.Height) == 1))
					{
						yield return temp_point;
					}
				}
			}
			if ((temp_tileDataMain.CloseDirection & 4) != 4)
			{
				temp_point = target;
				temp_point.Offset(0, -1);
				temp_tileDataOther = MapManager.Instance.GetMapTileData(mapId, temp_point);
				if (temp_tileDataOther != null && (temp_tileDataOther.CloseDirection & 1) != 1)
				{
					bool flag = false;
					if (temp_tileDataOther.Function != null)
					{
						flag = temp_tileDataOther.Function.FuncType == 3;
					}
					if (height == temp_tileDataOther.Height || ((isStairway || flag) && Mathf.Abs(height - temp_tileDataOther.Height) == 1))
					{
						yield return temp_point;
					}
				}
			}
			if ((temp_tileDataMain.CloseDirection & 8) == 8)
			{
				yield break;
			}
			temp_point = target;
			temp_point.Offset(1, 0);
			temp_tileDataOther = MapManager.Instance.GetMapTileData(mapId, temp_point);
			if (temp_tileDataOther != null && (temp_tileDataOther.CloseDirection & 2) != 2)
			{
				bool flag = false;
				if (temp_tileDataOther.Function != null)
				{
					flag = temp_tileDataOther.Function.FuncType == 3;
				}
				if (height == temp_tileDataOther.Height || ((isStairway || flag) && Mathf.Abs(height - temp_tileDataOther.Height) == 1))
				{
					yield return temp_point;
				}
			}
		}
		else
		{
			yield return new Point(target.X, target.Y + 1);
			yield return new Point(target.X - 1, target.Y);
			yield return new Point(target.X, target.Y - 1);
			yield return new Point(target.X + 1, target.Y);
		}
	}

	public static MyDirection GetDirction(this Point point, Point toPoint)
	{
		if (point.Equals(toPoint))
		{
			return MyDirection.Right;
		}
		if ((point.Y & indexTag) == indexTag)
		{
			if (toPoint.Y > point.Y)
			{
				if (toPoint.X < point.X)
				{
					return MyDirection.Left;
				}
				return MyDirection.Up;
			}
			if (toPoint.X < point.X)
			{
				return MyDirection.Down;
			}
			return MyDirection.Right;
		}
		if (toPoint.Y > point.Y)
		{
			if (toPoint.X <= point.X)
			{
				return MyDirection.Left;
			}
			return MyDirection.Up;
		}
		if (toPoint.X <= point.X)
		{
			return MyDirection.Down;
		}
		return MyDirection.Right;
	}

	public static MyDirection GetDirction2(this Point point, Point toPoint, MyDirection defaultDir = MyDirection.Right)
	{
		if (point.Equals(toPoint))
		{
			return defaultDir;
		}
		if (point.X == toPoint.X && toPoint.Y == point.Y)
		{
			return MyDirection.Down;
		}
		if (point.X == toPoint.X)
		{
			if (toPoint.Y <= point.Y)
			{
				return MyDirection.Down;
			}
			return MyDirection.Up;
		}
		if (point.Y == toPoint.Y)
		{
			if (toPoint.X <= point.X)
			{
				return MyDirection.Right;
			}
			return MyDirection.Left;
		}
		int num = Math.Abs(toPoint.X - point.X);
		if (Math.Abs(toPoint.Y - point.Y) > num)
		{
			if (toPoint.Y <= point.Y)
			{
				return MyDirection.Down;
			}
			return MyDirection.Up;
		}
		if (toPoint.X <= point.X)
		{
			return MyDirection.Right;
		}
		return MyDirection.Left;
	}

	public static MyDirection GetDirction8(this Point point, Point toPoint, MyDirection defaultDir = MyDirection.Right)
	{
		if (point.Equals(toPoint))
		{
			return defaultDir;
		}
		if (point.X == toPoint.X && toPoint.Y == point.Y)
		{
			return MyDirection.Down;
		}
		if (point.X == toPoint.X)
		{
			if (toPoint.Y <= point.Y)
			{
				return MyDirection.Down;
			}
			return MyDirection.Up;
		}
		if (point.Y == toPoint.Y)
		{
			if (toPoint.X <= point.X)
			{
				return MyDirection.Right;
			}
			return MyDirection.Left;
		}
		int num = toPoint.X - point.X;
		int num2 = toPoint.Y - point.Y;
		if (num > 0 && num2 > 0)
		{
			return MyDirection.UP_Left;
		}
		if (num > 0 && num2 < 0)
		{
			return MyDirection.Left_Down;
		}
		if (num < 0 && num2 > 0)
		{
			return MyDirection.UP_Right;
		}
		if (num < 0 && num2 < 0)
		{
			return MyDirection.Right_Down;
		}
		return defaultDir;
	}

	internal static float GetDistancePower(this Point pos, Point other)
	{
		return Mathf.Pow(pos.X - other.X, 2f) + Mathf.Pow(pos.Y - other.Y, 2f);
	}

	internal static int GetTileDistance(this Point pos, Point other)
	{
		pos.X = Mathf.Abs(pos.X - other.X) * distanceX;
		pos.Y = Mathf.Abs(pos.Y - other.Y) * distanceY;
		return pos.X + pos.Y;
	}
}
