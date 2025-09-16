using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeWholeWordAlpha : WordAlphaEffectBase
{
	protected override void SetColor(List<UIVertex> verts, int currentWordIndex, int updateNum)
	{
		int num = (currentWordIndex - 1) * 6;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				UIVertex value = verts[i];
				Color color = value.color;
				color.a = 1f;
				value.color = color;
				verts[i] = value;
			}
		}
		for (int j = num; j < currentWordIndex * 6 && j < verts.Count; j++)
		{
			UIVertex value2 = verts[j];
			Color color2 = value2.color;
			color2.a = 0f;
			color2.a += _alphaOffset * (float)updateNum;
			value2.color = color2;
			verts[j] = value2;
			num = j;
		}
	}

	public override void ModifyMesh(VertexHelper vh, int currentWordIndex, int updateNum)
	{
		List<UIVertex> list = new List<UIVertex>();
		vh.GetUIVertexStream(list);
		vh.Clear();
		SetColor(list, currentWordIndex, updateNum);
		AddVert(vh, list, currentWordIndex * 6);
		AddTriangle(vh, currentWordIndex * 4);
	}

	private void AddVert(VertexHelper vh, List<UIVertex> verts, int count)
	{
		for (int i = 0; i < count; i += 6)
		{
			UIVertex v = verts[i];
			UIVertex v2 = verts[i + 1];
			UIVertex v3 = verts[i + 4];
			UIVertex v4 = verts[i + 3];
			vh.AddVert(v);
			vh.AddVert(v2);
			vh.AddVert(v3);
			vh.AddVert(v4);
		}
	}

	private void AddTriangle(VertexHelper vh, int count)
	{
		for (int i = 0; i < count; i += 4)
		{
			vh.AddTriangle(i, i + 1, i + 2);
			vh.AddTriangle(i + 1, i + 3, i + 2);
		}
	}
}
