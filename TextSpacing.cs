using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("UI/Effects/TextSpacing")]
public class TextSpacing : BaseMeshEffect
{
	[SerializeField]
	private float spacing_x;

	private float spacing_y;

	private const int VERTEXT_RANGE = 6;

	private List<UIVertex> mVertexList;

	public override void ModifyMesh(VertexHelper vh)
	{
		if ((spacing_x == 0f && spacing_y == 0f) || !IsActive() || vh.currentVertCount == 0)
		{
			return;
		}
		if (mVertexList == null)
		{
			mVertexList = new List<UIVertex>();
		}
		vh.GetUIVertexStream(mVertexList);
		int num = 1;
		int num2 = 2;
		float num3 = mVertexList.GetRange(0, 6).Min((UIVertex v) => v.position.x);
		int count = mVertexList.Count;
		int num4 = 6;
		while (num4 < count)
		{
			if (num4 % 6 == 0)
			{
				float num5 = mVertexList.GetRange(num4, 6).Min((UIVertex v) => v.position.x);
				if (num3 - num5 >= -10f)
				{
					num3 = num5;
					num++;
					num2 = 1;
				}
			}
			for (int num6 = 0; num6 < 6; num6++)
			{
				UIVertex value = mVertexList[num4];
				value.position += Vector3.right * (num2 - 1) * spacing_x;
				value.position += Vector3.down * (num - 1) * spacing_y;
				mVertexList[num4] = value;
				num4++;
			}
			num2++;
		}
		vh.Clear();
		vh.AddUIVertexTriangleStream(mVertexList);
	}
}
