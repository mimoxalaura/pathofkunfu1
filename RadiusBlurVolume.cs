using System;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
[VolumeComponentMenu("Custom/RadiusBlur")]
public class RadiusBlurVolume : VolumeComponent
{
	[Tooltip("中心位置")]
	public Vector2Parameter CenterPos = new Vector2Parameter(new Vector2(0.5f, 0.5f), overrideState: true);

	[Tooltip("中间挖空半径大小")]
	public ClampedFloatParameter RadiusValue = new ClampedFloatParameter(0f, 0f, 0.5f, overrideState: true);

	[Tooltip("模糊卷积步进")]
	public ClampedFloatParameter BlurStep = new ClampedFloatParameter(1f, 0f, 2f, overrideState: true);

	[Tooltip("模糊迭代次数")]
	public ClampedIntParameter Iteration = new ClampedIntParameter(1, 1, 30, overrideState: true);
}
