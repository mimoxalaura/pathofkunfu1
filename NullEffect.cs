using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NullEffect : WordAlphaEffectBase
{
	public override void ModifyMesh(VertexHelper vh, int currentWordIndex, int updateNum)
	{
		List<UIVertex> list = new List<UIVertex>();
		vh.GetUIVertexStream(list);
		vh.Clear();
		if (list.Count != 0)
		{
			int num = list.Count / 6;
			AddVert(vh, list, num * 6);
			AddTriangle(vh, num * 4);
		}
	}

	protected override void SetColor(List<UIVertex> verts, int currentWordIndex, int updateNum)
	{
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
