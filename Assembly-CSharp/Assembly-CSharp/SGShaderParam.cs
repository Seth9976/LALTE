using System;
using UnityEngine;

// Token: 0x0200009C RID: 156
public class SGShaderParam
{
	// Token: 0x0400080E RID: 2062
	public static int Ambience = Shader.PropertyToID("_Ambience");

	// Token: 0x0400080F RID: 2063
	public static int AmbienceHighlightAdditive = Shader.PropertyToID("_AmbienceHighlightAdditive");

	// Token: 0x04000810 RID: 2064
	public static int AlphaScalerHighlightAdditive = Shader.PropertyToID("_AlphaScalerHighlightAdditive");

	// Token: 0x04000811 RID: 2065
	public static int MainTex = Shader.PropertyToID("_MainTex");

	// Token: 0x04000812 RID: 2066
	public static int MainTex_ST = Shader.PropertyToID("_MainTex_ST");

	// Token: 0x04000813 RID: 2067
	public static int AlphaTexture = Shader.PropertyToID("_alphaTexture");

	// Token: 0x04000814 RID: 2068
	public static int AlphaTexture_ST = Shader.PropertyToID("_alphaTexture_ST");

	// Token: 0x04000815 RID: 2069
	public static int Color = Shader.PropertyToID("_Color");

	// Token: 0x04000816 RID: 2070
	public static int ColorMultiply = Shader.PropertyToID("_SGMultiplyColor");

	// Token: 0x04000817 RID: 2071
	public static int ColorScheme = Shader.PropertyToID("_ColorScheme");

	// Token: 0x04000818 RID: 2072
	public static int ColorScaler = Shader.PropertyToID("_ColorScaler");

	// Token: 0x04000819 RID: 2073
	public static int AlphaScaler = Shader.PropertyToID("_AlphaScaler");

	// Token: 0x0400081A RID: 2074
	public static int ColorTarget = Shader.PropertyToID("_ColorTarget");

	// Token: 0x0400081B RID: 2075
	public static int ColorTargetLerp = Shader.PropertyToID("_ColorTargetLerp");

	// Token: 0x0400081C RID: 2076
	public static int RimlightColor = Shader.PropertyToID("_RimlightColor");

	// Token: 0x0400081D RID: 2077
	public static int EmissiveInterpolationFrequency = Shader.PropertyToID("_EmissiveInterpolationFrequency");

	// Token: 0x0400081E RID: 2078
	public static int EmissiveColor = Shader.PropertyToID("_EmissiveColor");

	// Token: 0x0400081F RID: 2079
	public static int EmissiveColor2 = Shader.PropertyToID("_EmissiveColor2");

	// Token: 0x04000820 RID: 2080
	public static int EmissiveHighlightColor = Shader.PropertyToID("_EmissiveHighlightColor");

	// Token: 0x04000821 RID: 2081
	public static int EmissiveHighlightColor2 = Shader.PropertyToID("_EmissiveHighlightColor2");

	// Token: 0x04000822 RID: 2082
	public static int OutlineColor = Shader.PropertyToID("_OutlineColor");

	// Token: 0x04000823 RID: 2083
	public static int OutlineColor2 = Shader.PropertyToID("_OutlineColor2");

	// Token: 0x04000824 RID: 2084
	public static int OutlineHighlightColor = Shader.PropertyToID("_OutlineHighlightColor");

	// Token: 0x04000825 RID: 2085
	public static int OutlineHighlightColor2 = Shader.PropertyToID("_OutlineHighlightColor2");

	// Token: 0x04000826 RID: 2086
	public static int OutlineWidth = Shader.PropertyToID("_OutlineWidth");

	// Token: 0x04000827 RID: 2087
	public static int OutlineHighlightAdditiveWidth = Shader.PropertyToID("_OutlineHighlightAdditiveWidth");

	// Token: 0x04000828 RID: 2088
	public static int GradientOverlayWorldData = Shader.PropertyToID("_GradientOverlayWorldData");

	// Token: 0x04000829 RID: 2089
	public static int GradientOverlaySizeOverride = Shader.PropertyToID("_GradientOverlaySizeOverride");

	// Token: 0x0400082A RID: 2090
	public static int SGLightDirectionOverride0 = Shader.PropertyToID("_SGLightDirectionOverride0");

	// Token: 0x0400082B RID: 2091
	public static int SGLightColorOverride0 = Shader.PropertyToID("_SGLightColorOverride0");

	// Token: 0x0400082C RID: 2092
	public static int FontDistortionFix_Disable = Shader.PropertyToID("_FontDistortionFix_Disable");
}
