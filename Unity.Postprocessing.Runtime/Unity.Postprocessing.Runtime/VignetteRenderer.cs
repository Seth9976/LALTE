using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200003A RID: 58
	[Preserve]
	internal sealed class VignetteRenderer : PostProcessEffectRenderer<Vignette>
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00008DF8 File Offset: 0x00006FF8
		public override void Render(PostProcessRenderContext context)
		{
			PropertySheet uberSheet = context.uberSheet;
			uberSheet.properties.SetColor(ShaderIDs.Vignette_Color, base.settings.color.value);
			uberSheet.DisableKeyword("VIGNETTE");
			uberSheet.DisableKeyword("VIGNETTE_CLASSIC");
			if (base.settings.mode == VignetteMode.Classic)
			{
				uberSheet.EnableKeyword("VIGNETTE_CLASSIC");
				uberSheet.properties.SetFloat(ShaderIDs.Vignette_Mode, 0f);
				if (SGOverrides.m_bVignetteOverridePos)
				{
					uberSheet.properties.SetVector(ShaderIDs.Vignette_Center, SGOverrides.m_vVignettePos);
				}
				else
				{
					uberSheet.properties.SetVector(ShaderIDs.Vignette_Center, base.settings.center.value);
				}
				float num = (1f - base.settings.roundness.value) * 6f + base.settings.roundness.value;
				float fVignetteIntensity = SGOverrides.m_fVignetteIntensity;
				uberSheet.properties.SetVector(ShaderIDs.Vignette_Settings, new Vector4(fVignetteIntensity * 3f, base.settings.smoothness.value * 5f, num, base.settings.rounded.value ? 1f : 0f));
				return;
			}
			uberSheet.EnableKeyword("VIGNETTE");
			uberSheet.properties.SetFloat(ShaderIDs.Vignette_Mode, 1f);
			uberSheet.properties.SetTexture(ShaderIDs.Vignette_Mask, base.settings.mask.value);
			uberSheet.properties.SetFloat(ShaderIDs.Vignette_Opacity, Mathf.Clamp01(base.settings.opacity.value));
		}
	}
}
