using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class WordAlphaEffectBase
{
	protected int _wordUpdateTimes;

	protected float _alphaOffset;

	public void Init(float alphaOffset, int wordUpdateTimes)
	{
		_wordUpdateTimes = wordUpdateTimes;
		_alphaOffset = alphaOffset;
	}

	public abstract void ModifyMesh(VertexHelper vh, int currentWordIndex, int updateNum);

	protected abstract void SetColor(List<UIVertex> verts, int currentWordIndex, int updateNum);
}
