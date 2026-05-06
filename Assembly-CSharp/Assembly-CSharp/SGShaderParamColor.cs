using System;
using UnityEngine;

// Token: 0x0200009D RID: 157
[Serializable]
public struct SGShaderParamColor
{
	// Token: 0x0600071A RID: 1818 RVA: 0x0002DD1E File Offset: 0x0002BF1E
	private static void ApplyGlobalFunc(int nNameID, Color paramValue)
	{
		Shader.SetGlobalColor(nNameID, paramValue);
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x0002DD27 File Offset: 0x0002BF27
	private static void ApplyToMaterialFunc(Material hMaterial, int nNameID, Color paramValue)
	{
		hMaterial.SetColor(nNameID, paramValue);
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x0002DD31 File Offset: 0x0002BF31
	private static void ApplyToBlockFunc(MaterialPropertyBlock hBlock, int nNameID, Color paramValue)
	{
		hBlock.SetColor(nNameID, paramValue);
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x0002DD3B File Offset: 0x0002BF3B
	public SGShaderParamColor(string sParamName)
	{
		this.paramName = sParamName;
		this.paramValue = new Color(1f, 1f, 1f, 1f);
		this.m_nParamID = 0;
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x0002DD6A File Offset: 0x0002BF6A
	public SGShaderParamColor(string sParamName, Color cColor)
	{
		this.paramName = sParamName;
		this.paramValue = cColor;
		this.m_nParamID = 0;
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x0002DD81 File Offset: 0x0002BF81
	public void ApplyGlobal()
	{
		SGShaderParamColor.ApplyGlobalFunc(this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x0002DD94 File Offset: 0x0002BF94
	public void ApplyToMaterial(Material hMaterial)
	{
		SGShaderParamColor.ApplyToMaterialFunc(hMaterial, this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x0002DDA8 File Offset: 0x0002BFA8
	public void ApplyToBlock(MaterialPropertyBlock hBlock)
	{
		SGShaderParamColor.ApplyToBlockFunc(hBlock, this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x0002DDBC File Offset: 0x0002BFBC
	public int GetParamID()
	{
		if (this.m_nParamID == 0)
		{
			return this.m_nParamID = Shader.PropertyToID(this.paramName);
		}
		return this.m_nParamID;
	}

	// Token: 0x0400082D RID: 2093
	[NonSerialized]
	private string paramName;

	// Token: 0x0400082E RID: 2094
	[ColorUsage(true, true)]
	public Color paramValue;

	// Token: 0x0400082F RID: 2095
	[NonSerialized]
	private int m_nParamID;
}
