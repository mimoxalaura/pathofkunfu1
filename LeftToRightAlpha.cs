using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeftToRightAlpha : WordAlphaEffectBase
{
	public override void ModifyMesh(VertexHelper vh, int currentWordIndex, int updateNum)
	{
		List<UIVertex> list = new List<UIVertex>();
		vh.GetUIVertexStream(list);
		vh.Clear();
		if (list.Count != 0)
		{
			int count = currentWordIndex * 6;
			SetColor(list, currentWordIndex, updateNum);
			AddVert(vh, list, count);
			AddTriangle(vh, count);
		}
	}

	private void AddVert(VertexHelper vh, List<UIVertex> verts, int count)
	{
		for (int i = 0; i < count; i += 6)
		{
			UIVertex v = verts[i];
			UIVertex v2 = verts[i + 1];
			UIVertex v3 = verts[i + 4];
			UIVertex v4 = verts[i + 3];
			UIVertex centerVertex = GetCenterVertex(verts[i], verts[i + 1]);
			UIVertex centerVertex2 = GetCenterVertex(verts[i + 3], verts[i + 4]);
			vh.AddVert(v);
			vh.AddVert(v2);
			vh.AddVert(v3);
			vh.AddVert(v4);
			vh.AddVert(centerVertex);
			vh.AddVert(centerVertex2);
		}
	}

	private void AddTriangle(VertexHelper vh, int count)
	{
		for (int i = 0; i < count; i += 6)
		{
			vh.AddTriangle(i, i + 4, i + 2);
			vh.AddTriangle(i + 4, i + 5, i + 2);
			vh.AddTriangle(i + 4, i + 1, i + 5);
			vh.AddTriangle(i + 1, i + 3, i + 5);
		}
	}

	protected override void SetColor(List<UIVertex> verts, int currentWordIndex, int updateNum)
	{
		int num = _wordUpdateTimes * 2 / 3;
		currentWordIndex = (currentWordIndex - 1) * 6;
		if (updateNum < num)
		{
			SetColor(verts, currentWordIndex + 1 - 6, _alphaOffset, updateNum + num);
			SetColor(verts, currentWordIndex + 3 - 6, _alphaOffset, updateNum + num);
			SetColor(verts, currentWordIndex + 1, 0f, updateNum);
			SetColor(verts, currentWordIndex + 3, 0f, updateNum);
			SetColor(verts, currentWordIndex, _alphaOffset, updateNum);
			SetColor(verts, currentWordIndex + 4, _alphaOffset, updateNum);
		}
		else
		{
			SetColor(verts, currentWordIndex + 1, _alphaOffset, updateNum - num);
			SetColor(verts, currentWordIndex + 3, _alphaOffset, updateNum - num);
		}
	}

	private void SetColor(List<UIVertex> verts, int index, float alphaOffset, int updateNum)
	{
		if (index >= 0 && index < verts.Count)
		{
			UIVertex value = verts[index];
			Color color = value.color;
			color.a = 0f;
			color.a += alphaOffset * (float)updateNum;
			value.color = color;
			verts[index] = value;
		}
	}

	private UIVertex GetCenterVertex(UIVertex left, UIVertex right)
	{
		UIVertex result = new UIVertex
		{
			normal = (left.normal + right.normal) / 2f,
			position = (left.position + right.position) / 2f,
			tangent = (left.tangent + right.tangent) / 2f,
			uv0 = (left.uv0 + right.uv0) / 2f,
			uv1 = (left.uv1 + right.uv1) / 2f
		};
		Color color = Color.Lerp(left.color, right.color, 0.5f);
		result.color = color;
		return result;
	}
}
