using System;
using UnityEngine;

// Token: 0x0200016B RID: 363
[CreateAssetMenu(fileName = "New Material Properties", menuName = "Perspective Asset/Material Properties", order = -500)]
public class MaterialProperties : ScriptableObject
{
	// Token: 0x060011B8 RID: 4536 RVA: 0x00091FB4 File Offset: 0x000901B4
	public static Vector2 GetTextureFormatMaskFromFormat(TextureFormat nTextureFormat)
	{
		Vector2 zero = Vector2.zero;
		if (nTextureFormat <= TextureFormat.RHalf)
		{
			if (nTextureFormat == TextureFormat.Alpha8)
			{
				zero.y = 1f;
				return zero;
			}
			if (nTextureFormat != TextureFormat.R16 && nTextureFormat != TextureFormat.RHalf)
			{
				return zero;
			}
		}
		else if (nTextureFormat <= TextureFormat.BC4)
		{
			if (nTextureFormat != TextureFormat.RFloat && nTextureFormat != TextureFormat.BC4)
			{
				return zero;
			}
		}
		else if (nTextureFormat - TextureFormat.EAC_R > 1 && nTextureFormat != TextureFormat.R8)
		{
			return zero;
		}
		zero.x = 1f;
		return zero;
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x00092014 File Offset: 0x00090214
	public static Vector2 GetTextureFormatMaskFromFormat(RenderTextureFormat nTextureFormat)
	{
		Vector2 zero = Vector2.zero;
		if (nTextureFormat - RenderTextureFormat.RFloat <= 2 || nTextureFormat == RenderTextureFormat.R16)
		{
			zero.x = 1f;
		}
		return zero;
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x00092040 File Offset: 0x00090240
	private Vector2 GetTextureFormatMask()
	{
		Vector2 vector = Vector2.zero;
		if (this.texture.IsSet())
		{
			if (this.texture.paramValue is Texture2D)
			{
				vector = MaterialProperties.GetTextureFormatMaskFromFormat(((Texture2D)this.texture.paramValue).format);
			}
			else if (this.texture.paramValue is RenderTexture)
			{
				vector = MaterialProperties.GetTextureFormatMaskFromFormat(((RenderTexture)this.texture.paramValue).format);
			}
		}
		return vector;
	}

	// Token: 0x060011BB RID: 4539 RVA: 0x000920C0 File Offset: 0x000902C0
	private static Vector2 GetMainTextureFormatFromMaterial(Material hMaterial)
	{
		Vector2 vector = Vector2.zero;
		if (hMaterial.HasProperty(SGShaderParam.MainTex))
		{
			Texture texture = hMaterial.GetTexture(SGShaderParam.MainTex);
			if (texture != null)
			{
				vector = MaterialProperties.GetTextureFormatMaskFromFormat(((Texture2D)texture).format);
			}
		}
		return vector;
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x00092108 File Offset: 0x00090308
	public void ApplyToMaterial(Material hTarget)
	{
		if (this.texture.IsSet())
		{
			this.texture.ApplyToMaterial(hTarget);
			hTarget.SetVector(MaterialProperties.ShaderParamID.MainTexFormatMask, this.GetTextureFormatMask());
		}
		else
		{
			hTarget.SetVector(MaterialProperties.ShaderParamID.MainTexFormatMask, MaterialProperties.GetMainTextureFormatFromMaterial(hTarget));
		}
		if (this.alphaTexture.IsSet())
		{
			this.alphaTexture.ApplyToMaterial(hTarget);
		}
		this.alphaScaler.ApplyToMaterial(hTarget);
		this.textureTilingOffset.ApplyToMaterial(hTarget);
		this.textureRotation.ApplyToMaterial(hTarget);
		this.textureScrollSpeed.ApplyToMaterial(hTarget);
		this.colorTarget.ApplyToMaterial(hTarget);
		this.colorMultiply.ApplyToMaterial(hTarget);
		this.colorTargetLerp.ApplyToMaterial(hTarget);
		this.ambience.ApplyToMaterial(hTarget);
		this.ignoreLockedUVProjection.ApplyToMaterial(hTarget);
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x000921E4 File Offset: 0x000903E4
	public void ApplyToBlock(MaterialPropertyBlock hTarget, Material hMaterialSource = null)
	{
		if (this.texture.IsSet())
		{
			this.texture.ApplyToBlock(hTarget);
			hTarget.SetVector(MaterialProperties.ShaderParamID.MainTexFormatMask, this.GetTextureFormatMask());
		}
		else if (hMaterialSource != null)
		{
			hTarget.SetVector(MaterialProperties.ShaderParamID.MainTexFormatMask, MaterialProperties.GetMainTextureFormatFromMaterial(hMaterialSource));
		}
		if (this.alphaTexture.IsSet())
		{
			this.alphaTexture.ApplyToBlock(hTarget);
		}
		this.alphaScaler.ApplyToBlock(hTarget);
		this.textureTilingOffset.ApplyToBlock(hTarget);
		this.textureRotation.ApplyToBlock(hTarget);
		this.textureScrollSpeed.ApplyToBlock(hTarget);
		this.colorMultiply.ApplyToBlock(hTarget);
		this.colorTarget.ApplyToBlock(hTarget);
		this.colorTargetLerp.ApplyToBlock(hTarget);
		this.ambience.ApplyToBlock(hTarget);
		this.ignoreLockedUVProjection.ApplyToBlock(hTarget);
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x000922C8 File Offset: 0x000904C8
	public void SetupPropertyBlock()
	{
		if (this.m_hPropertyBlock == null)
		{
			this.m_hPropertyBlock = new MaterialPropertyBlock();
		}
		this.m_hPropertyBlock.Clear();
		this.ApplyToBlock(this.m_hPropertyBlock, null);
		this.m_hPropertyBlock.SetTexture(RendererMaterialProperties.ShaderParamID.OcclusionTexture, Texture2D.whiteTexture);
		this.m_hPropertyBlock.SetVector(RendererMaterialProperties.ShaderParamID.OcclusionTexture_FormatMask, Vector2.zero);
		this.m_bHasNoTexture = !this.texture.IsSet();
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x00092343 File Offset: 0x00090543
	private void OnEnable()
	{
		this.SetupPropertyBlock();
	}

	// Token: 0x060011C0 RID: 4544 RVA: 0x0009234C File Offset: 0x0009054C
	public void ApplyToRenderer(Renderer hRenderer, int nMaterialIndex, Material hMaterialSource = null)
	{
		if (this.m_hPropertyBlock == null)
		{
			this.SetupPropertyBlock();
		}
		if (this.m_bHasNoTexture && hMaterialSource != null)
		{
			this.m_hPropertyBlock.SetVector(MaterialProperties.ShaderParamID.MainTexFormatMask, MaterialProperties.GetMainTextureFormatFromMaterial(hMaterialSource));
		}
		hRenderer.SetPropertyBlock(this.m_hPropertyBlock, nMaterialIndex);
	}

	// Token: 0x040014E0 RID: 5344
	[Header("Main")]
	public SGShaderParamTexture texture = new SGShaderParamTexture("_MainTex");

	// Token: 0x040014E1 RID: 5345
	public SGShaderParamTilingOffset textureTilingOffset = new SGShaderParamTilingOffset("_MainTex", -1920f, 1080f);

	// Token: 0x040014E2 RID: 5346
	public SGShaderParamFloat textureRotation = new SGShaderParamFloat("_MainTexRotation", 0f);

	// Token: 0x040014E3 RID: 5347
	public SGShaderParamVector2 textureScrollSpeed = new SGShaderParamVector2("_MainTexScrollSpeed");

	// Token: 0x040014E4 RID: 5348
	public SGShaderParamTexture alphaTexture = new SGShaderParamTexture("_alphaTexture");

	// Token: 0x040014E5 RID: 5349
	public SGShaderParamLerpValue alphaScaler = new SGShaderParamLerpValue("_AlphaScaler", 1f);

	// Token: 0x040014E6 RID: 5350
	public SGShaderParamFloatBool ignoreLockedUVProjection = new SGShaderParamFloatBool("_IgnoreCustomUVProjection", false);

	// Token: 0x040014E7 RID: 5351
	public SGShaderParamColor colorMultiply = new SGShaderParamColor("_SGMultiplyColor", Color.white);

	// Token: 0x040014E8 RID: 5352
	public SGShaderParamColor colorTarget = new SGShaderParamColor("_ColorTarget");

	// Token: 0x040014E9 RID: 5353
	public SGShaderParamLerpValue colorTargetLerp = new SGShaderParamLerpValue("_ColorTargetLerp");

	// Token: 0x040014EA RID: 5354
	public SGShaderParamFloat ambience = new SGShaderParamFloat("_Ambience", 1f);

	// Token: 0x040014EB RID: 5355
	private MaterialPropertyBlock m_hPropertyBlock;

	// Token: 0x040014EC RID: 5356
	private bool m_bHasNoTexture;

	// Token: 0x02000403 RID: 1027
	public static class ShaderParamID
	{
		// Token: 0x04002950 RID: 10576
		public static int DistortionLookup = Shader.PropertyToID("_DistortionLookup");

		// Token: 0x04002951 RID: 10577
		public static int DistortionLookup_ST = Shader.PropertyToID("_DistortionLookup_ST");

		// Token: 0x04002952 RID: 10578
		public static int DistortionSpeedU = Shader.PropertyToID("_DistortionSpeedU");

		// Token: 0x04002953 RID: 10579
		public static int DistortionSpeedV = Shader.PropertyToID("_DistortionSpeedV");

		// Token: 0x04002954 RID: 10580
		public static int DistortionRotation = Shader.PropertyToID("_DistortionRotation");

		// Token: 0x04002955 RID: 10581
		public static int DistortionStrength = Shader.PropertyToID("_DistortionStrength");

		// Token: 0x04002956 RID: 10582
		public static int IsHighPrecisionDistort = Shader.PropertyToID("_IsHighPrecisionDistort");

		// Token: 0x04002957 RID: 10583
		public static int MainTexFormatMask = Shader.PropertyToID("_MainTex_FormatMask");
	}
}
