using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000026 RID: 38
	[Preserve]
	internal sealed class GrainRenderer : PostProcessEffectRenderer<Grain>
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00005954 File Offset: 0x00003B54
		public override void Render(PostProcessRenderContext context)
		{
			float num = Time.realtimeSinceStartup;
			bool flag = true;
			if (base.settings.updateFrequency > 0f)
			{
				float num2 = this.m_fLastRenderTimeStamp + 1f / base.settings.updateFrequency;
				if (num > num2)
				{
					this.m_fLastRenderTimeStamp = num;
				}
				else
				{
					flag = false;
				}
				num = this.m_fLastRenderTimeStamp;
			}
			if (flag)
			{
				int num3 = this.m_SampleIndex + 1;
				this.m_SampleIndex = num3;
				if (num3 >= 1024)
				{
					this.m_SampleIndex = 0;
				}
			}
			float num4 = num;
			float num5 = HaltonSeq.Get(this.m_SampleIndex & 1023, 2);
			float num6 = HaltonSeq.Get(this.m_SampleIndex & 1023, 3);
			if (this.m_GrainLookupRT == null || !this.m_GrainLookupRT.IsCreated())
			{
				RuntimeUtilities.Destroy(this.m_GrainLookupRT);
				this.m_GrainLookupRT = new RenderTexture(128, 128, 0, this.GetLookupFormat())
				{
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Repeat,
					anisoLevel = 0,
					name = "Grain Lookup Texture"
				};
				this.m_GrainLookupRT.Create();
			}
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.grainBaker);
			propertySheet.properties.Clear();
			propertySheet.properties.SetFloat(ShaderIDs.Phase, num4 % 10f);
			propertySheet.properties.SetVector(ShaderIDs.GrainNoiseParameters, new Vector3(12.9898f, 78.233f, 43758.547f));
			context.command.BeginSample("GrainLookup");
			context.command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, this.m_GrainLookupRT, propertySheet, base.settings.colored.value ? 1 : 0, false, null);
			context.command.EndSample("GrainLookup");
			PropertySheet uberSheet = context.uberSheet;
			uberSheet.EnableKeyword("GRAIN");
			uberSheet.properties.SetTexture(ShaderIDs.GrainTex, this.m_GrainLookupRT);
			uberSheet.properties.SetVector(ShaderIDs.Grain_Params1, new Vector2(base.settings.lumContrib.value, base.settings.intensity.value * 20f));
			uberSheet.properties.SetVector(ShaderIDs.Grain_Params2, new Vector4((float)context.width / (float)this.m_GrainLookupRT.width / base.settings.size.value, (float)context.height / (float)this.m_GrainLookupRT.height / base.settings.size.value, num5, num6));
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00005C04 File Offset: 0x00003E04
		private RenderTextureFormat GetLookupFormat()
		{
			if (RenderTextureFormat.ARGBHalf.IsSupported())
			{
				return RenderTextureFormat.ARGBHalf;
			}
			return RenderTextureFormat.ARGB32;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00005C11 File Offset: 0x00003E11
		public override void Release()
		{
			RuntimeUtilities.Destroy(this.m_GrainLookupRT);
			this.m_GrainLookupRT = null;
			this.m_SampleIndex = 0;
		}

		// Token: 0x040000A6 RID: 166
		private RenderTexture m_GrainLookupRT;

		// Token: 0x040000A7 RID: 167
		private const int k_SampleCount = 1024;

		// Token: 0x040000A8 RID: 168
		private int m_SampleIndex;

		// Token: 0x040000A9 RID: 169
		private float m_fLastRenderTimeStamp = -1f;
	}
}
