using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200005C RID: 92
	public sealed class PostProcessResources : ScriptableObject
	{
		// Token: 0x04000199 RID: 409
		public Texture2D[] blueNoise64;

		// Token: 0x0400019A RID: 410
		public Texture2D[] blueNoise256;

		// Token: 0x0400019B RID: 411
		public PostProcessResources.SMAALuts smaaLuts;

		// Token: 0x0400019C RID: 412
		public PostProcessResources.Shaders shaders;

		// Token: 0x0400019D RID: 413
		public PostProcessResources.ComputeShaders computeShaders;

		// Token: 0x02000089 RID: 137
		[Serializable]
		public sealed class Shaders
		{
			// Token: 0x06000243 RID: 579 RVA: 0x00011356 File Offset: 0x0000F556
			public PostProcessResources.Shaders Clone()
			{
				return (PostProcessResources.Shaders)base.MemberwiseClone();
			}

			// Token: 0x040002DC RID: 732
			public Shader bloom;

			// Token: 0x040002DD RID: 733
			public Shader copy;

			// Token: 0x040002DE RID: 734
			public Shader copyStd;

			// Token: 0x040002DF RID: 735
			public Shader copyStdFromTexArray;

			// Token: 0x040002E0 RID: 736
			public Shader copyStdFromDoubleWide;

			// Token: 0x040002E1 RID: 737
			public Shader discardAlpha;

			// Token: 0x040002E2 RID: 738
			public Shader depthOfField;

			// Token: 0x040002E3 RID: 739
			public Shader finalPass;

			// Token: 0x040002E4 RID: 740
			public Shader grainBaker;

			// Token: 0x040002E5 RID: 741
			public Shader motionBlur;

			// Token: 0x040002E6 RID: 742
			public Shader temporalAntialiasing;

			// Token: 0x040002E7 RID: 743
			public Shader subpixelMorphologicalAntialiasing;

			// Token: 0x040002E8 RID: 744
			public Shader texture2dLerp;

			// Token: 0x040002E9 RID: 745
			public Shader uber;

			// Token: 0x040002EA RID: 746
			public Shader lut2DBaker;

			// Token: 0x040002EB RID: 747
			public Shader lightMeter;

			// Token: 0x040002EC RID: 748
			public Shader gammaHistogram;

			// Token: 0x040002ED RID: 749
			public Shader waveform;

			// Token: 0x040002EE RID: 750
			public Shader vectorscope;

			// Token: 0x040002EF RID: 751
			public Shader debugOverlays;

			// Token: 0x040002F0 RID: 752
			public Shader deferredFog;

			// Token: 0x040002F1 RID: 753
			public Shader scalableAO;

			// Token: 0x040002F2 RID: 754
			public Shader multiScaleAO;

			// Token: 0x040002F3 RID: 755
			public Shader screenSpaceReflections;
		}

		// Token: 0x0200008A RID: 138
		[Serializable]
		public sealed class ComputeShaders
		{
			// Token: 0x06000245 RID: 581 RVA: 0x0001136B File Offset: 0x0000F56B
			public PostProcessResources.ComputeShaders Clone()
			{
				return (PostProcessResources.ComputeShaders)base.MemberwiseClone();
			}

			// Token: 0x040002F4 RID: 756
			public ComputeShader autoExposure;

			// Token: 0x040002F5 RID: 757
			public ComputeShader exposureHistogram;

			// Token: 0x040002F6 RID: 758
			public ComputeShader lut3DBaker;

			// Token: 0x040002F7 RID: 759
			public ComputeShader texture3dLerp;

			// Token: 0x040002F8 RID: 760
			public ComputeShader gammaHistogram;

			// Token: 0x040002F9 RID: 761
			public ComputeShader waveform;

			// Token: 0x040002FA RID: 762
			public ComputeShader vectorscope;

			// Token: 0x040002FB RID: 763
			public ComputeShader multiScaleAODownsample1;

			// Token: 0x040002FC RID: 764
			public ComputeShader multiScaleAODownsample2;

			// Token: 0x040002FD RID: 765
			public ComputeShader multiScaleAORender;

			// Token: 0x040002FE RID: 766
			public ComputeShader multiScaleAOUpsample;

			// Token: 0x040002FF RID: 767
			public ComputeShader gaussianDownsample;
		}

		// Token: 0x0200008B RID: 139
		[Serializable]
		public sealed class SMAALuts
		{
			// Token: 0x04000300 RID: 768
			public Texture2D area;

			// Token: 0x04000301 RID: 769
			public Texture2D search;
		}
	}
}
