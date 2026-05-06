using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000033 RID: 51
	[PostProcess(typeof(SGPostProcessingBlurRenderer), PostProcessEvent.AfterStack, "Custom/SG Post Processing Blur", false)]
	[Serializable]
	public sealed class SGPostProcessingBlur : PostProcessEffectSettings
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00008230 File Offset: 0x00006430
		public override bool IsEnabledAndSupported(PostProcessRenderContext context)
		{
			SGPostProcessingBlur.BlurPostEffectInfo.Interface @interface;
			return context.camera.TryGetComponent<SGPostProcessingBlur.BlurPostEffectInfo.Interface>(out @interface) && @interface.UsePostProcessingBlur() && @interface.GetBlurSize() > 0f;
		}

		// Token: 0x040000D9 RID: 217
		public FloatParameter standardDeviation = new FloatParameter
		{
			value = 4f
		};

		// Token: 0x02000077 RID: 119
		public class BlurPostEffectInfo
		{
			// Token: 0x02000092 RID: 146
			public enum BlurMode
			{
				// Token: 0x0400031B RID: 795
				None,
				// Token: 0x0400031C RID: 796
				Horizontal,
				// Token: 0x0400031D RID: 797
				Vertical
			}

			// Token: 0x02000093 RID: 147
			public interface Interface
			{
				// Token: 0x0600025E RID: 606
				string GetQualityKeyword();

				// Token: 0x0600025F RID: 607
				int GetNumSamples();

				// Token: 0x06000260 RID: 608
				SGPostProcessingBlur.BlurPostEffectInfo.BlurMode GetBlurMode();

				// Token: 0x06000261 RID: 609
				bool UsePostProcessingBlur();

				// Token: 0x06000262 RID: 610
				float GetBlurSize();

				// Token: 0x06000263 RID: 611
				void GetPassData(bool bHorizontal, float fStandardDeviation, float fWidth, float fHeight, ref Vector4[] vBlurDataOut);
			}
		}
	}
}
