using System;
using UnityEngine;

// Token: 0x0200009E RID: 158
[Serializable]
public struct SGShaderParamColorHDR
{
	// Token: 0x06000723 RID: 1827 RVA: 0x0002DDEC File Offset: 0x0002BFEC
	private static void ApplyGlobalFunc(int nNameID, Color paramValue)
	{
		Shader.SetGlobalColor(nNameID, paramValue);
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x0002DDF5 File Offset: 0x0002BFF5
	private static void ApplyToMaterialFunc(Material hMaterial, int nNameID, Color paramValue)
	{
		hMaterial.SetColor(nNameID, paramValue);
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x0002DDFF File Offset: 0x0002BFFF
	private static void ApplyToBlockFunc(MaterialPropertyBlock hBlock, int nNameID, Color paramValue)
	{
		hBlock.SetColor(nNameID, paramValue);
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x0002DE09 File Offset: 0x0002C009
	public SGShaderParamColorHDR(string sParamName)
	{
		this.paramName = sParamName;
		this.paramValue = new Color(0f, 0f, 0f, 0f);
		this.m_nParamID = 0;
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x0002DE38 File Offset: 0x0002C038
	public SGShaderParamColorHDR(string sParamName, Color cDefaultColor)
	{
		this.paramName = sParamName;
		this.paramValue = cDefaultColor;
		this.m_nParamID = 0;
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x0002DE4F File Offset: 0x0002C04F
	public void ApplyGlobal()
	{
		SGShaderParamColorHDR.ApplyGlobalFunc(this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000729 RID: 1833 RVA: 0x0002DE62 File Offset: 0x0002C062
	public void ApplyToMaterial(Material hMaterial)
	{
		SGShaderParamColorHDR.ApplyToMaterialFunc(hMaterial, this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600072A RID: 1834 RVA: 0x0002DE76 File Offset: 0x0002C076
	public void ApplyToBlock(MaterialPropertyBlock hBlock)
	{
		SGShaderParamColorHDR.ApplyToBlockFunc(hBlock, this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600072B RID: 1835 RVA: 0x0002DE8C File Offset: 0x0002C08C
	public int GetParamID()
	{
		if (this.m_nParamID == 0)
		{
			return this.m_nParamID = Shader.PropertyToID(this.paramName);
		}
		return this.m_nParamID;
	}

	// Token: 0x04000830 RID: 2096
	private string paramName;

	// Token: 0x04000831 RID: 2097
	[ColorUsage(true, true)]
	public Color paramValue;

	// Token: 0x04000832 RID: 2098
	private int m_nParamID;
}
