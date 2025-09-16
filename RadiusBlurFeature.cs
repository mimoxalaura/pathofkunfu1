using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RadiusBlurFeature : ScriptableRendererFeature
{
	[Serializable]
	public class RadiusBlurSetting
	{
		public RenderPassEvent Event = RenderPassEvent.AfterRenderingTransparents;
	}

	public class RadiusBlurFeaturePass : ScriptableRenderPass
	{
		private Material mt;

		private RenderTargetIdentifier source;

		private RadiusBlurVolume volume;

		private int propId_RadiusValue;

		private int propId_BlurStep;

		private int propId_IterationData;

		private int propId_CenterPos;

		public RadiusBlurFeaturePass(RadiusBlurSetting setting)
		{
			base.renderPassEvent = setting.Event;
			propId_RadiusValue = Shader.PropertyToID("_RadiusValue");
			propId_BlurStep = Shader.PropertyToID("_BlurStep");
			propId_IterationData = Shader.PropertyToID("_IterationData");
			propId_CenterPos = Shader.PropertyToID("_CenterPos");
		}

		public void SetValue(RenderTargetIdentifier source, Material mt, RadiusBlurVolume volume)
		{
			this.mt = mt;
			this.source = source;
			this.volume = volume;
		}

		private void UpdateMaterail()
		{
			mt.SetFloat(propId_RadiusValue, volume.RadiusValue.value);
			mt.SetFloat(propId_BlurStep, volume.BlurStep.value / 100f);
			if (volume.RadiusValue.value <= 0f)
			{
				mt.DisableKeyword("_USE_CIRCLE_CENTER");
			}
			else
			{
				mt.EnableKeyword("_USE_CIRCLE_CENTER");
			}
			mt.SetVector(propId_IterationData, new Vector2(volume.Iteration.value, 1f / (float)volume.Iteration.value));
			mt.SetVector(propId_CenterPos, volume.CenterPos.value);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			RenderTargetHandle renderTargetHandle = default(RenderTargetHandle);
			commandBuffer.GetTemporaryRT(renderTargetHandle.id, cameraTargetDescriptor);
			UpdateMaterail();
			commandBuffer.Blit(source, renderTargetHandle.Identifier(), mt);
			commandBuffer.Blit(renderTargetHandle.Identifier(), source);
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}
	}

	public Material material;

	public RadiusBlurSetting settings = new RadiusBlurSetting();

	private RadiusBlurFeaturePass myPass;

	public override void Create()
	{
		myPass = new RadiusBlurFeaturePass(settings);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (material == null)
		{
			Debug.LogError("未配置RadiusBlur材质");
			return;
		}
		if (!renderingData.cameraData.postProcessEnabled)
		{
			_ = renderingData.cameraData.isSceneViewCamera;
			return;
		}
		RadiusBlurVolume component = VolumeManager.instance.stack.GetComponent<RadiusBlurVolume>();
		if (component == null)
		{
			Debug.LogError("RadiusBlurVolume 不存在");
			return;
		}
		if (!component.active)
		{
			Debug.LogError("RadiusBlurVolume 未激活");
			return;
		}
		myPass.SetValue(renderer.cameraColorTarget, material, component);
		renderer.EnqueuePass(myPass);
	}
}
