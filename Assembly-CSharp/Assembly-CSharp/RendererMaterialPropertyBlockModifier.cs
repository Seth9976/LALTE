using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200008F RID: 143
public class RendererMaterialPropertyBlockModifier
{
	// Token: 0x0600068D RID: 1677 RVA: 0x0002B301 File Offset: 0x00029501
	public static RendererMaterialPropertyBlockModifier CreateAdditive(bool bControlRendererStateByAlphaScaler = false)
	{
		return new RendererMaterialPropertyBlockModifier(RendererMaterialPropertyBlockModifier.Mode.AddToPropertyBlock, bControlRendererStateByAlphaScaler);
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x0002B30A File Offset: 0x0002950A
	public static RendererMaterialPropertyBlockModifier CreateOverwriter(bool bControlRendererStateByAlphaScaler = false)
	{
		return new RendererMaterialPropertyBlockModifier(RendererMaterialPropertyBlockModifier.Mode.OverwritePropertyBlock, bControlRendererStateByAlphaScaler);
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x0002B314 File Offset: 0x00029514
	public void AddRenderersWithMaterialToList(List<Renderer> hRenderers, Material hMaterial)
	{
		if (hMaterial == null)
		{
			return;
		}
		int i = 0;
		int count = hRenderers.Count;
		while (i < count)
		{
			Renderer renderer = hRenderers[i];
			renderer.GetSharedMaterials(RendererMaterialPropertyBlockModifier.l_hPrivateMaterialList);
			int j = 0;
			int count2 = RendererMaterialPropertyBlockModifier.l_hPrivateMaterialList.Count;
			while (j < count2)
			{
				if (RendererMaterialPropertyBlockModifier.l_hPrivateMaterialList[j] == hMaterial && !this.ContainsRenderer(renderer, j))
				{
					this.AddSubMesh(renderer, j);
				}
				j++;
			}
			RendererMaterialPropertyBlockModifier.l_hPrivateMaterialList.Clear();
			i++;
		}
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x0002B39C File Offset: 0x0002959C
	private bool ContainsRenderer(Renderer hRenderer, int nSubMesh)
	{
		int i = 0;
		int count = this.m_hRenderers.Count;
		while (i < count)
		{
			RendererMaterialPropertyBlockModifier.RendererInfo rendererInfo = this.m_hRenderers[i];
			if (rendererInfo.m_hRenderer == hRenderer && rendererInfo.m_nSubMesh == nSubMesh)
			{
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x0002B3E8 File Offset: 0x000295E8
	public RendererMaterialPropertyBlockModifier(RendererMaterialPropertyBlockModifier.Mode nMode = RendererMaterialPropertyBlockModifier.Mode.AddToPropertyBlock, bool bControlRendererStateByAlphaScaler = false)
	{
		this.m_nMode = nMode;
		this.m_bControlRendererStateByAlphaScaler = bControlRendererStateByAlphaScaler;
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x0002B409 File Offset: 0x00029609
	public bool IsEmpty()
	{
		return this.m_nNumRenderers == 0;
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x0002B414 File Offset: 0x00029614
	public void ClearRendererList()
	{
		this.m_hRenderers.Clear();
		this.m_nNumRenderers = 0;
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x0002B428 File Offset: 0x00029628
	public void AddGlobalRenderer(Renderer hRenderer)
	{
		this.m_hRenderers.Add(new RendererMaterialPropertyBlockModifier.RendererInfo(hRenderer, -1));
		this.m_hRenderers[this.m_nNumRenderers].m_bCanModifyRendererState = true;
		this.m_nNumRenderers++;
	}

	// Token: 0x06000695 RID: 1685 RVA: 0x0002B461 File Offset: 0x00029661
	public void AddSubMesh(Renderer hRenderer, int nSubMesh)
	{
		this.m_hRenderers.Add(new RendererMaterialPropertyBlockModifier.RendererInfo(hRenderer, nSubMesh));
		this.m_nNumRenderers++;
	}

	// Token: 0x06000696 RID: 1686 RVA: 0x0002B484 File Offset: 0x00029684
	public void AddAllSubMeshes(Renderer hRenderer)
	{
		int count = this.m_hRenderers.Count;
		int i = 0;
		int num = hRenderer.Ext_GetNumSharedMaterials();
		while (i < num)
		{
			this.m_hRenderers.Add(new RendererMaterialPropertyBlockModifier.RendererInfo(hRenderer, i));
			this.m_nNumRenderers++;
			i++;
		}
		if (this.m_nNumRenderers != count)
		{
			this.m_hRenderers[count].m_bCanModifyRendererState = true;
		}
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x0002B4EB File Offset: 0x000296EB
	public void BeginMultiValueModify()
	{
		if (this.m_bIsModifyingMultipleValues || RendererMaterialPropertyBlockModifier.l_nNumMultiValues != 0)
		{
			return;
		}
		this.m_bIsModifyingMultipleValues = true;
	}

	// Token: 0x06000698 RID: 1688 RVA: 0x0002B504 File Offset: 0x00029704
	private MaterialPropertyBlock GetTempMaterialBlock(RendererMaterialPropertyBlockModifier.RendererInfo hRendererInfo)
	{
		if (this.m_nMode == RendererMaterialPropertyBlockModifier.Mode.AddToPropertyBlock)
		{
			return SGHelpers.Rendering.TempMaterialBlock.BeginModify(hRendererInfo.m_hRenderer, hRendererInfo.m_nSubMesh);
		}
		return SGHelpers.Rendering.TempMaterialBlock.BeginOverwrite(hRendererInfo.m_hRenderer, hRendererInfo.m_nSubMesh);
	}

	// Token: 0x06000699 RID: 1689 RVA: 0x0002B534 File Offset: 0x00029734
	public void EndMultiValueModify()
	{
		if (!this.m_bIsModifyingMultipleValues)
		{
			return;
		}
		for (int i = 0; i < this.m_nNumRenderers; i++)
		{
			MaterialPropertyBlock tempMaterialBlock = this.GetTempMaterialBlock(this.m_hRenderers[i]);
			for (int j = 0; j < RendererMaterialPropertyBlockModifier.l_nNumMultiValues; j++)
			{
				RendererMaterialPropertyBlockModifier.l_hMultiValuesCache[j].Apply(tempMaterialBlock);
			}
			SGHelpers.Rendering.TempMaterialBlock.End();
		}
		this.m_bIsModifyingMultipleValues = false;
		RendererMaterialPropertyBlockModifier.l_nNumMultiValues = 0;
	}

	// Token: 0x0600069A RID: 1690 RVA: 0x0002B5A0 File Offset: 0x000297A0
	public void SetPingPongColors(RendererMaterialPropertyBlockModifier.ColorType nColorType, Color clrColor01, Color clrColor02)
	{
		int num;
		int num2;
		RendererMaterialPropertyBlockModifier.ShaderParams.GetColorParams(nColorType, out num, out num2);
		for (int i = 0; i < this.m_nNumRenderers; i++)
		{
			MaterialPropertyBlock tempMaterialBlock = this.GetTempMaterialBlock(this.m_hRenderers[i]);
			tempMaterialBlock.SetColor(num, clrColor01);
			tempMaterialBlock.SetColor(num2, clrColor02);
			SGHelpers.Rendering.TempMaterialBlock.End();
		}
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x0002B5EE File Offset: 0x000297EE
	public void SetFloat(string sShaderParam, float fValue)
	{
		this.SetFloat(Shader.PropertyToID(sShaderParam), fValue);
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x0002B600 File Offset: 0x00029800
	public void SetFloat(int nShaderParamID, float fValue)
	{
		if (!this.m_bIsModifyingMultipleValues)
		{
			for (int i = 0; i < this.m_nNumRenderers; i++)
			{
				this.GetTempMaterialBlock(this.m_hRenderers[i]).SetFloat(nShaderParamID, fValue);
				SGHelpers.Rendering.TempMaterialBlock.End();
			}
		}
		else
		{
			RendererMaterialPropertyBlockModifier.l_hMultiValuesCache[RendererMaterialPropertyBlockModifier.l_nNumMultiValues++].SetFloat(nShaderParamID, fValue);
		}
		if (this.m_bControlRendererStateByAlphaScaler && nShaderParamID == SGShaderParam.AlphaScaler)
		{
			RendererMaterialPropertyBlockModifier.RendererEnabledState rendererEnabledState = ((fValue > 0f) ? RendererMaterialPropertyBlockModifier.RendererEnabledState.Enabled : RendererMaterialPropertyBlockModifier.RendererEnabledState.Disabled);
			if (rendererEnabledState != this.m_nRendererEnabledState)
			{
				this.m_nRendererEnabledState = rendererEnabledState;
				bool flag = this.m_nRendererEnabledState == RendererMaterialPropertyBlockModifier.RendererEnabledState.Enabled;
				for (int j = 0; j < this.m_nNumRenderers; j++)
				{
					RendererMaterialPropertyBlockModifier.RendererInfo rendererInfo = this.m_hRenderers[j];
					if (rendererInfo.m_bCanModifyRendererState)
					{
						rendererInfo.m_hRenderer.enabled = flag;
					}
				}
			}
		}
	}

	// Token: 0x0600069D RID: 1693 RVA: 0x0002B6CC File Offset: 0x000298CC
	public void SetColor(string sShaderParam, Color cColor)
	{
		this.SetColor(Shader.PropertyToID(sShaderParam), cColor);
	}

	// Token: 0x0600069E RID: 1694 RVA: 0x0002B6DC File Offset: 0x000298DC
	public void SetColor(int nShaderParamID, Color cColor)
	{
		if (!this.m_bIsModifyingMultipleValues)
		{
			for (int i = 0; i < this.m_nNumRenderers; i++)
			{
				this.GetTempMaterialBlock(this.m_hRenderers[i]).SetColor(nShaderParamID, cColor);
				SGHelpers.Rendering.TempMaterialBlock.End();
			}
			return;
		}
		RendererMaterialPropertyBlockModifier.l_hMultiValuesCache[RendererMaterialPropertyBlockModifier.l_nNumMultiValues++].SetColor(nShaderParamID, cColor);
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x0002B73B File Offset: 0x0002993B
	public void SetVector(string sShaderParam, Vector4 vVector)
	{
		this.SetVector(Shader.PropertyToID(sShaderParam), vVector);
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x0002B74C File Offset: 0x0002994C
	public void SetVector(int nShaderParamID, Vector4 vVector)
	{
		if (!this.m_bIsModifyingMultipleValues)
		{
			for (int i = 0; i < this.m_nNumRenderers; i++)
			{
				this.GetTempMaterialBlock(this.m_hRenderers[i]).SetVector(nShaderParamID, vVector);
				SGHelpers.Rendering.TempMaterialBlock.End();
			}
			return;
		}
		RendererMaterialPropertyBlockModifier.l_hMultiValuesCache[RendererMaterialPropertyBlockModifier.l_nNumMultiValues++].SetVector(nShaderParamID, vVector);
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x0002B7AB File Offset: 0x000299AB
	public void SetTexture(string sShaderParam, Texture hTexture)
	{
		this.SetTexture(Shader.PropertyToID(sShaderParam), hTexture);
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x0002B7BC File Offset: 0x000299BC
	public void SetTexture(int nShaderParamID, Texture hTexture)
	{
		if (!this.m_bIsModifyingMultipleValues)
		{
			for (int i = 0; i < this.m_nNumRenderers; i++)
			{
				this.GetTempMaterialBlock(this.m_hRenderers[i]).SetTexture(nShaderParamID, hTexture);
				SGHelpers.Rendering.TempMaterialBlock.End();
			}
			return;
		}
		RendererMaterialPropertyBlockModifier.l_hMultiValuesCache[RendererMaterialPropertyBlockModifier.l_nNumMultiValues++].SetTexture(nShaderParamID, hTexture);
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x0002B81C File Offset: 0x00029A1C
	public void ClearPropertyBlocks()
	{
		for (int i = 0; i < this.m_nNumRenderers; i++)
		{
			RendererMaterialPropertyBlockModifier.RendererInfo rendererInfo = this.m_hRenderers[i];
			if (rendererInfo.m_nSubMesh == -1)
			{
				rendererInfo.m_hRenderer.SetPropertyBlock(null);
			}
			else
			{
				rendererInfo.m_hRenderer.SetPropertyBlock(null, rendererInfo.m_nSubMesh);
			}
		}
	}

	// Token: 0x040007A0 RID: 1952
	private List<RendererMaterialPropertyBlockModifier.RendererInfo> m_hRenderers = new List<RendererMaterialPropertyBlockModifier.RendererInfo>();

	// Token: 0x040007A1 RID: 1953
	private readonly RendererMaterialPropertyBlockModifier.Mode m_nMode;

	// Token: 0x040007A2 RID: 1954
	private int m_nNumRenderers;

	// Token: 0x040007A3 RID: 1955
	private RendererMaterialPropertyBlockModifier.RendererEnabledState m_nRendererEnabledState;

	// Token: 0x040007A4 RID: 1956
	private bool m_bIsModifyingMultipleValues;

	// Token: 0x040007A5 RID: 1957
	private readonly bool m_bControlRendererStateByAlphaScaler;

	// Token: 0x040007A6 RID: 1958
	private static RendererMaterialPropertyBlockModifier.MultiValueValue[] l_hMultiValuesCache = SGHelpers.AllocateArrayWithInstances<RendererMaterialPropertyBlockModifier.MultiValueValue>(32);

	// Token: 0x040007A7 RID: 1959
	private static int l_nNumMultiValues = 0;

	// Token: 0x040007A8 RID: 1960
	private static List<Material> l_hPrivateMaterialList = new List<Material>(4);

	// Token: 0x0200028C RID: 652
	public enum Mode
	{
		// Token: 0x040022DE RID: 8926
		AddToPropertyBlock,
		// Token: 0x040022DF RID: 8927
		OverwritePropertyBlock
	}

	// Token: 0x0200028D RID: 653
	public enum ColorType
	{
		// Token: 0x040022E1 RID: 8929
		Emissive,
		// Token: 0x040022E2 RID: 8930
		Outline
	}

	// Token: 0x0200028E RID: 654
	private class RendererInfo
	{
		// Token: 0x06001C2A RID: 7210 RVA: 0x000E5F25 File Offset: 0x000E4125
		public RendererInfo(Renderer hRenderer, int nSubMesh)
		{
			this.m_hRenderer = hRenderer;
			this.m_nSubMesh = nSubMesh;
		}

		// Token: 0x040022E3 RID: 8931
		public Renderer m_hRenderer;

		// Token: 0x040022E4 RID: 8932
		public int m_nSubMesh;

		// Token: 0x040022E5 RID: 8933
		public bool m_bCanModifyRendererState;
	}

	// Token: 0x0200028F RID: 655
	private class MultiValueValue
	{
		// Token: 0x06001C2B RID: 7211 RVA: 0x000E5F3B File Offset: 0x000E413B
		public void SetFloat(int nShaderParam, float fValue)
		{
			this.m_nParamID = nShaderParam;
			this.m_vVector.x = fValue;
			this.m_nValueType = RendererMaterialPropertyBlockModifier.MultiValueValue.ValueType.Float;
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x000E5F57 File Offset: 0x000E4157
		public void SetColor(int nShaderParam, Color cColor)
		{
			this.m_nParamID = nShaderParam;
			this.m_cColor = cColor;
			this.m_nValueType = RendererMaterialPropertyBlockModifier.MultiValueValue.ValueType.Color;
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x000E5F6E File Offset: 0x000E416E
		public void SetVector(int nShaderParam, Vector4 vVector)
		{
			this.m_nParamID = nShaderParam;
			this.m_vVector = vVector;
			this.m_nValueType = RendererMaterialPropertyBlockModifier.MultiValueValue.ValueType.Vector;
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x000E5F85 File Offset: 0x000E4185
		public void SetTexture(int nShaderParam, Texture hTexture)
		{
			this.m_nParamID = nShaderParam;
			this.m_hTexture = hTexture;
			this.m_nValueType = RendererMaterialPropertyBlockModifier.MultiValueValue.ValueType.Texture;
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x000E5F9C File Offset: 0x000E419C
		public void Apply(MaterialPropertyBlock hBlock)
		{
			switch (this.m_nValueType)
			{
			case RendererMaterialPropertyBlockModifier.MultiValueValue.ValueType.Float:
				hBlock.SetFloat(this.m_nParamID, this.m_vVector.x);
				return;
			case RendererMaterialPropertyBlockModifier.MultiValueValue.ValueType.Color:
				hBlock.SetColor(this.m_nParamID, this.m_cColor);
				return;
			case RendererMaterialPropertyBlockModifier.MultiValueValue.ValueType.Vector:
				hBlock.SetVector(this.m_nParamID, this.m_vVector);
				return;
			case RendererMaterialPropertyBlockModifier.MultiValueValue.ValueType.Texture:
				hBlock.SetTexture(this.m_nParamID, this.m_hTexture);
				return;
			default:
				return;
			}
		}

		// Token: 0x040022E6 RID: 8934
		public int m_nParamID;

		// Token: 0x040022E7 RID: 8935
		public Color m_cColor;

		// Token: 0x040022E8 RID: 8936
		public Vector4 m_vVector;

		// Token: 0x040022E9 RID: 8937
		public Texture m_hTexture;

		// Token: 0x040022EA RID: 8938
		private RendererMaterialPropertyBlockModifier.MultiValueValue.ValueType m_nValueType;

		// Token: 0x020004FA RID: 1274
		public enum ValueType
		{
			// Token: 0x04002EC3 RID: 11971
			Float,
			// Token: 0x04002EC4 RID: 11972
			Color,
			// Token: 0x04002EC5 RID: 11973
			Vector,
			// Token: 0x04002EC6 RID: 11974
			Texture
		}
	}

	// Token: 0x02000290 RID: 656
	private enum RendererEnabledState
	{
		// Token: 0x040022EC RID: 8940
		NotSet,
		// Token: 0x040022ED RID: 8941
		Enabled,
		// Token: 0x040022EE RID: 8942
		Disabled
	}

	// Token: 0x02000291 RID: 657
	private static class ShaderParams
	{
		// Token: 0x06001C31 RID: 7217 RVA: 0x000E601F File Offset: 0x000E421F
		public static void GetColorParams(RendererMaterialPropertyBlockModifier.ColorType nColorType, out int nParamID, out int nParamID2)
		{
			if (nColorType == RendererMaterialPropertyBlockModifier.ColorType.Emissive)
			{
				nParamID = RendererMaterialPropertyBlockModifier.ShaderParams._EmissiveColor;
				nParamID2 = RendererMaterialPropertyBlockModifier.ShaderParams._EmissiveColor2;
				return;
			}
			nParamID = RendererMaterialPropertyBlockModifier.ShaderParams._OutlineColor;
			nParamID2 = RendererMaterialPropertyBlockModifier.ShaderParams._OutlineColor2;
		}

		// Token: 0x040022EF RID: 8943
		private static readonly int _EmissiveColor = Shader.PropertyToID("_EmissiveColor");

		// Token: 0x040022F0 RID: 8944
		private static readonly int _EmissiveColor2 = Shader.PropertyToID("_EmissiveColor2");

		// Token: 0x040022F1 RID: 8945
		private static readonly int _OutlineColor = Shader.PropertyToID("_OutlineColor");

		// Token: 0x040022F2 RID: 8946
		private static readonly int _OutlineColor2 = Shader.PropertyToID("_OutlineColor2");
	}
}
