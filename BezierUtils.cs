using System.Collections.Generic;
using UnityEngine;

public static class BezierUtils
{
	public static Vector3 BezierCurve(Vector3 p0, Vector3 p1, float t)
	{
		_ = Vector3.zero;
		return (1f - t) * p0 + t * p1;
	}

	public static Vector3 BezierCurve(Vector3 p0, Vector3 p1, Vector3 p2, float t)
	{
		_ = Vector3.zero;
		float num = (1f - t) * (1f - t);
		float num2 = 2f * t * (1f - t);
		float num3 = t * t;
		return num * p0 + num2 * p1 + num3 * p2;
	}

	public static Vector3 BezierCurve(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
	{
		_ = Vector3.zero;
		float num = (1f - t) * (1f - t) * (1f - t);
		float num2 = 3f * t * (1f - t) * (1f - t);
		float num3 = 3f * t * t * (1f - t);
		float num4 = t * t * t;
		return num * p0 + num2 * p1 + num3 * p2 + num4 * p3;
	}

	public static Vector3 BezierCurve(List<Vector3> pointList, float t)
	{
		Vector3 zero = Vector3.zero;
		if (pointList == null)
		{
			return zero;
		}
		if (pointList.Count < 2)
		{
			return pointList[0];
		}
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < pointList.Count - 1; i++)
		{
			Vector3 item = BezierCurve(pointList[i], pointList[i + 1], t);
			list.Add(item);
		}
		return BezierCurve(list, t);
	}
}
