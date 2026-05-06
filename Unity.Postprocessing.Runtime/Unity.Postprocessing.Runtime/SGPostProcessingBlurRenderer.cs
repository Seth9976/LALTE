using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000034 RID: 52
	public sealed class SGPostProcessingBlurRenderer : PostProcessEffectRenderer<SGPostProcessingBlur>
	{
		// Token: 0x06000087 RID: 135 RVA: 0x00008284 File Offset: 0x00006484
		private void SetupPass(SGPostProcessingBlur.BlurPostEffectInfo.Interface hBlurEffect, PostProcessRenderContext context, PropertySheet sheet, SGPostProcessingBlurRenderer.BlurDirection nBlurDirection)
		{
			hBlurEffect.GetPassData(nBlurDirection == SGPostProcessingBlurRenderer.BlurDirection.Horizontal, base.settings.standardDeviation, (float)context.width, (float)context.height, ref this.m_vBlurData);
			sheet.DisableKeyword("QUALITY_EVEN_EVEN_LOWER");
			sheet.DisableKeyword("QUALITY_EVEN_LOWER");
			sheet.DisableKeyword("QUALITY_LOW");
			sheet.DisableKeyword("QUALITY_MEDIUM");
			sheet.DisableKeyword("QUALITY_HIGH");
			sheet.EnableKeyword(hBlurEffect.GetQualityKeyword());
			sheet.properties.SetVectorArray("_BlurData", this.m_vBlurData);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000831C File Offset: 0x0000651C
		public override void Render(PostProcessRenderContext context)
		{
			SGPostProcessingBlur.BlurPostEffectInfo.Interface @interface;
			if (context.camera.TryGetComponent<SGPostProcessingBlur.BlurPostEffectInfo.Interface>(out @interface))
			{
				context.command.BeginSample("Blur");
				PropertySheet propertySheet = context.propertySheets.Get(Shader.Find("Hidden/Custom/SGPostProcessingBlur"));
				SGPostProcessingBlur.BlurPostEffectInfo.BlurMode blurMode = @interface.GetBlurMode();
				if ((blurMode & SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.Horizontal) != SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.None)
				{
					context.command.BeginSample("Blur Horizontal");
					this.SetupPass(@interface, context, propertySheet, SGPostProcessingBlurRenderer.BlurDirection.Horizontal);
					if ((blurMode & SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.Vertical) != SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.None)
					{
						RenderTextureFormat renderTextureFormat = (SGOverrides.m_bNoForcedHighPrecision ? context.sourceFormat : RenderTextureFormat.ARGBHalf);
						RenderTextureDescriptor descriptor = context.GetDescriptor(0, renderTextureFormat, RenderTextureReadWrite.Default);
						descriptor.width = context.width;
						descriptor.height = context.height;
						context.command.GetTemporaryRT(SGPostProcessingBlurRenderer.HorizontalBlurRT, descriptor, FilterMode.Bilinear);
						context.command.BlitFullscreenTriangle(context.source, SGPostProcessingBlurRenderer.HorizontalBlurRT, propertySheet, 0, false, null);
					}
					else
					{
						context.command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
					}
					context.command.EndSample("Blur Horizontal");
				}
				if ((blurMode & SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.Vertical) != SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.None)
				{
					context.command.BeginSample("Blur Vertical");
					this.SetupPass(@interface, context, propertySheet, SGPostProcessingBlurRenderer.BlurDirection.Vertical);
					context.command.EnableShaderKeyword("USE_HORIZONTAL_SAMPLER");
					if ((blurMode & SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.Horizontal) != SGPostProcessingBlur.BlurPostEffectInfo.BlurMode.None)
					{
						context.command.BlitFullscreenTriangle(SGPostProcessingBlurRenderer.HorizontalBlurRT, context.destination, propertySheet, 0, false, null);
						context.command.ReleaseTemporaryRT(SGPostProcessingBlurRenderer.HorizontalBlurRT);
					}
					else
					{
						context.command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
					}
					context.command.DisableShaderKeyword("USE_HORIZONTAL_SAMPLER");
					context.command.EndSample("Blur Vertical");
				}
				context.command.EndSample("Blur");
			}
		}

		// Token: 0x040000DA RID: 218
		private const float CONSTANT_EULER = 2.7182817f;

		// Token: 0x040000DB RID: 219
		[NonSerialized]
		private Vector4[] m_vBlurData = new Vector4[32];

		// Token: 0x040000DC RID: 220
		public static int HorizontalBlurRT = Shader.PropertyToID("_MainTex_HorizontalIn");

		// Token: 0x02000078 RID: 120
		private enum BlurDirection
		{
			// Token: 0x040002AB RID: 683
			Horizontal,
			// Token: 0x040002AC RID: 684
			Vertical
		}
	}
}
