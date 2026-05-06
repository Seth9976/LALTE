using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000015 RID: 21
	[Preserve]
	internal sealed class BloomRenderer : PostProcessEffectRenderer<Bloom>
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00002B54 File Offset: 0x00000D54
		public override void Init()
		{
			this.m_Pyramid = new BloomRenderer.Level[16];
			for (int i = 0; i < 16; i++)
			{
				this.m_Pyramid[i] = new BloomRenderer.Level
				{
					down = Shader.PropertyToID("_BloomMipDown" + i.ToString()),
					up = Shader.PropertyToID("_BloomMipUp" + i.ToString())
				};
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002BCC File Offset: 0x00000DCC
		public override void Render(PostProcessRenderContext context)
		{
			bool flag = true;
			float num = ((SGOverrides.m_fBloomDirtOffsetFrequencyUV >= 0f) ? SGOverrides.m_fBloomDirtOffsetFrequencyUV : base.settings.dirtOffsetFrequencyUV);
			if (num > 0f)
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				float num2 = this.m_fLastRenderTimeStamp + 1f / num;
				if (realtimeSinceStartup > num2)
				{
					this.m_fLastRenderTimeStamp = realtimeSinceStartup;
					this.m_vNoiseUV = new Vector2(Random.Range(0f, 1f), Random.Range(0f, 1f));
					if (!SGOverrides.m_bBloomDirtEnableOffsetU)
					{
						this.m_vNoiseUV.x = 0f;
					}
					if (!SGOverrides.m_bBloomDirtEnableOffsetV)
					{
						this.m_vNoiseUV.y = 0f;
					}
				}
			}
			else
			{
				this.m_vNoiseUV = Vector2.zero;
			}
			CommandBuffer command = context.command;
			command.BeginSample("BloomPyramid");
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.bloom);
			bool flag2 = context.autoExposure != null && context.autoExposure.enabled && context.autoExposure.active;
			if (!flag2)
			{
				propertySheet.EnableKeyword("NO_AUTOEXPOSURE_TEXTURE");
			}
			else
			{
				propertySheet.DisableKeyword("NO_AUTOEXPOSURE_TEXTURE");
			}
			propertySheet.properties.SetTexture(ShaderIDs.AutoExposureTex, context.autoExposureTexture);
			float num3 = Mathf.Clamp(base.settings.anamorphicRatio, -1f, 1f);
			float num4 = ((num3 < 0f) ? (-num3) : 0f);
			float num5 = ((num3 > 0f) ? num3 : 0f);
			int num6 = Mathf.FloorToInt((float)context.screenWidth / (2f - num4));
			int num7 = Mathf.FloorToInt((float)context.screenHeight / (2f - num5));
			if (SGOverrides.m_bQuarterResolutionBloom)
			{
				num6 = Mathf.FloorToInt((float)context.screenWidth / (4f - num4));
				num7 = Mathf.FloorToInt((float)context.screenHeight / (4f - num5));
			}
			bool flag3 = context.stereoActive && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePass && context.camera.stereoTargetEye == StereoTargetEyeMask.Both;
			int num8 = (flag3 ? (num6 * 2) : num6);
			float num9 = (float)Mathf.Max(num6, num7);
			float num10 = base.settings.diffusion.value;
			if (flag)
			{
				num10 = SGOverrides.m_fBloomDiffusion;
			}
			float num11 = Mathf.Log(num9, 2f) + Mathf.Min(num10, 10f) - 10f;
			int num12 = Mathf.FloorToInt(num11);
			int num13 = Mathf.Clamp(num12, 1, 16);
			float num14 = 0.5f + num11 - (float)num12;
			propertySheet.properties.SetFloat(ShaderIDs.SampleScale, num14);
			float num15 = base.settings.threshold.value;
			if (flag)
			{
				num15 = SGOverrides.m_fBloomThreshold;
			}
			float num16 = Mathf.GammaToLinearSpace(num15);
			float num17 = num16 * base.settings.softKnee.value + 1E-05f;
			Vector4 vector = new Vector4(num16, num16 - num17, num17 * 2f, 0.25f / num17);
			propertySheet.properties.SetVector(ShaderIDs.Threshold, vector);
			float num18 = base.settings.clamp.value;
			if (flag)
			{
				num18 = SGOverrides.m_fBloomClamp;
			}
			float num19 = Mathf.GammaToLinearSpace(num18);
			propertySheet.properties.SetVector(ShaderIDs.Params, new Vector4(num19, 0f, 0f, 0f));
			int num20 = (base.settings.fastMode ? 1 : 0);
			int num21 = num20;
			if (base.settings.highQualityPreFilter)
			{
				num21 = 0;
			}
			RenderTextureDescriptor descriptor = context.GetDescriptor(0, context.sourceFormat, RenderTextureReadWrite.Default);
			RenderTargetIdentifier renderTargetIdentifier = context.source;
			for (int i = 0; i < num13; i++)
			{
				int down = this.m_Pyramid[i].down;
				int up = this.m_Pyramid[i].up;
				int num22 = ((i == 0) ? num21 : (2 + num20));
				context.GetScreenSpaceTemporaryRT(ref descriptor, command, down, FilterMode.Bilinear, num8, num7);
				context.GetScreenSpaceTemporaryRT(ref descriptor, command, up, FilterMode.Bilinear, num8, num7);
				command.BlitFullscreenTriangle(renderTargetIdentifier, down, propertySheet, num22, false, null);
				renderTargetIdentifier = down;
				num8 = ((flag3 && num8 / 2 % 2 > 0) ? (1 + num8 / 2) : (num8 / 2));
				num8 = Mathf.Max(num8, 1);
				num7 = Mathf.Max(num7 / 2, 1);
			}
			int num23 = this.m_Pyramid[num13 - 1].down;
			for (int j = num13 - 2; j >= 0; j--)
			{
				int down2 = this.m_Pyramid[j].down;
				int up2 = this.m_Pyramid[j].up;
				command.SetGlobalTexture(ShaderIDs.BloomTex, down2);
				command.BlitFullscreenTriangle(num23, up2, propertySheet, 4 + num20, false, null);
				num23 = up2;
			}
			Color color = base.settings.color.value;
			if (flag)
			{
				color = SGOverrides.m_cBloomColor;
			}
			Color linear = color.linear;
			float num24 = base.settings.intensity.value;
			if (flag)
			{
				num24 = SGOverrides.m_fBloomIntensity;
			}
			float num25 = RuntimeUtilities.Exp2(num24 / 10f) - 1f;
			float num26 = base.settings.dirtIntensity.value;
			if (flag)
			{
				num26 = SGOverrides.m_fBloomDirtIntensity;
			}
			Vector4 vector2 = new Vector4(num14, num25, num26, (float)num13);
			if (context.IsDebugOverlayEnabled(DebugOverlay.BloomThreshold))
			{
				context.PushDebugOverlay(command, context.source, propertySheet, 6);
			}
			else if (context.IsDebugOverlayEnabled(DebugOverlay.BloomBuffer))
			{
				propertySheet.properties.SetVector(ShaderIDs.ColorIntensity, new Vector4(linear.r, linear.g, linear.b, num25));
				context.PushDebugOverlay(command, this.m_Pyramid[0].up, propertySheet, 7 + num20);
			}
			Texture texture = ((base.settings.dirtTexture.value == null) ? RuntimeUtilities.blackTexture : base.settings.dirtTexture.value);
			if (flag && SGOverrides.m_hBloomDirtTexture != null)
			{
				texture = SGOverrides.m_hBloomDirtTexture;
			}
			Vector4 vector3 = new Vector4(1f, 1f, 0f, 0f);
			if (!base.settings.dirtTextureShouldTile)
			{
				float num27 = (float)texture.width / (float)texture.height;
				float num28 = (float)context.screenWidth / (float)context.screenHeight;
				if (num27 > num28)
				{
					vector3.x = num28 / num27;
					vector3.z = (1f - vector3.x) * 0.5f;
				}
				else if (num28 > num27)
				{
					vector3.y = num27 / num28;
					vector3.w = (1f - vector3.y) * 0.5f;
				}
			}
			else
			{
				Vector4 vector4 = new Vector4((float)context.screenWidth, (float)context.screenHeight, 1f, 1f);
				vector3.x = 1f / (float)texture.width;
				vector3.y = 1f / (float)texture.height;
				vector3.z = this.m_vNoiseUV.x;
				vector3.w = this.m_vNoiseUV.y;
				vector3 = Vector4.Scale(vector3, vector4);
			}
			PropertySheet uberSheet = context.uberSheet;
			if (base.settings.fastMode)
			{
				uberSheet.EnableKeyword("BLOOM_LOW");
			}
			else
			{
				uberSheet.EnableKeyword("BLOOM");
			}
			if (!flag2)
			{
				uberSheet.EnableKeyword("NO_AUTOEXPOSURE_TEXTURE");
			}
			else
			{
				uberSheet.DisableKeyword("NO_AUTOEXPOSURE_TEXTURE");
			}
			if (SGOverrides.m_bVignetteBeforeBloom)
			{
				uberSheet.EnableKeyword("SWAP_BLOOM_AND_VIGNETTE");
			}
			else
			{
				uberSheet.DisableKeyword("SWAP_BLOOM_AND_VIGNETTE");
			}
			if (SGOverrides.m_bClampBloom)
			{
				uberSheet.EnableKeyword("CLAMP_POST_BLOOM_COLOR");
			}
			else
			{
				uberSheet.DisableKeyword("CLAMP_POST_BLOOM_COLOR");
			}
			uberSheet.properties.SetVector(ShaderIDs.Bloom_DirtTileOffset, vector3);
			uberSheet.properties.SetVector(ShaderIDs.Bloom_Settings, vector2);
			uberSheet.properties.SetColor(ShaderIDs.Bloom_Color, linear);
			uberSheet.properties.SetTexture(ShaderIDs.Bloom_DirtTex, texture);
			command.SetGlobalTexture(ShaderIDs.BloomTex, num23);
			for (int k = 0; k < num13; k++)
			{
				if (this.m_Pyramid[k].down != num23)
				{
					command.ReleaseTemporaryRT(this.m_Pyramid[k].down);
				}
				if (this.m_Pyramid[k].up != num23)
				{
					command.ReleaseTemporaryRT(this.m_Pyramid[k].up);
				}
			}
			command.EndSample("BloomPyramid");
			context.bloomBufferNameID = num23;
		}

		// Token: 0x0400004E RID: 78
		private BloomRenderer.Level[] m_Pyramid;

		// Token: 0x0400004F RID: 79
		private const int k_MaxPyramidSize = 16;

		// Token: 0x04000050 RID: 80
		private float m_fLastRenderTimeStamp = -1f;

		// Token: 0x04000051 RID: 81
		private Vector2 m_vNoiseUV = Vector2.zero;

		// Token: 0x0200006D RID: 109
		private enum Pass
		{
			// Token: 0x0400026B RID: 619
			Prefilter13,
			// Token: 0x0400026C RID: 620
			Prefilter4,
			// Token: 0x0400026D RID: 621
			Downsample13,
			// Token: 0x0400026E RID: 622
			Downsample4,
			// Token: 0x0400026F RID: 623
			UpsampleTent,
			// Token: 0x04000270 RID: 624
			UpsampleBox,
			// Token: 0x04000271 RID: 625
			DebugOverlayThreshold,
			// Token: 0x04000272 RID: 626
			DebugOverlayTent,
			// Token: 0x04000273 RID: 627
			DebugOverlayBox
		}

		// Token: 0x0200006E RID: 110
		private struct Level
		{
			// Token: 0x04000274 RID: 628
			internal int down;

			// Token: 0x04000275 RID: 629
			internal int up;
		}
	}
}
