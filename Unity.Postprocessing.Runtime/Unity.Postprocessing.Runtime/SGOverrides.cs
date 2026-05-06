using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000013 RID: 19
	public static class SGOverrides
	{
		// Token: 0x04000030 RID: 48
		public static float m_fBloomIntensity = 0.6f;

		// Token: 0x04000031 RID: 49
		public static float m_fBloomThreshold = 0.82f;

		// Token: 0x04000032 RID: 50
		public static float m_fBloomClamp = 1.5f;

		// Token: 0x04000033 RID: 51
		public static float m_fBloomDiffusion = 6.91f;

		// Token: 0x04000034 RID: 52
		public static Color m_cBloomColor = Color.white;

		// Token: 0x04000035 RID: 53
		public static Texture2D m_hBloomDirtTexture = null;

		// Token: 0x04000036 RID: 54
		public static float m_fBloomDirtIntensity = 2f;

		// Token: 0x04000037 RID: 55
		public static float m_fBloomDirtOffsetFrequencyUV = 12f;

		// Token: 0x04000038 RID: 56
		public static bool m_bBloomDirtEnableOffsetU = true;

		// Token: 0x04000039 RID: 57
		public static bool m_bBloomDirtEnableOffsetV = true;

		// Token: 0x0400003A RID: 58
		public static bool m_bVignetteBeforeBloom = false;

		// Token: 0x0400003B RID: 59
		public static bool m_bClampBloom = false;

		// Token: 0x0400003C RID: 60
		public static bool m_bQuarterResolutionBloom = false;

		// Token: 0x0400003D RID: 61
		public static float m_fVignetteIntensity = 0.4f;

		// Token: 0x0400003E RID: 62
		public static bool m_bVignetteOverridePos = false;

		// Token: 0x0400003F RID: 63
		public static Vector2 m_vVignettePos = new Vector2(0.5f, 0.5f);

		// Token: 0x04000040 RID: 64
		public static bool m_bNoForcedHighPrecision = false;
	}
}
