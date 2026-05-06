using System;
using UnityEngine;

// Token: 0x0200009F RID: 159
[Serializable]
public struct SGShaderParamTexture
{
	// Token: 0x0600072C RID: 1836 RVA: 0x0002DEBC File Offset: 0x0002C0BC
	private static void ApplyGlobalFunc(int nNameID, Texture paramValue)
	{
		Shader.SetGlobalTexture(nNameID, paramValue);
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x0002DEC5 File Offset: 0x0002C0C5
	private static void ApplyToMaterialFunc(Material hMaterial, int nNameID, Texture paramValue)
	{
		hMaterial.SetTexture(nNameID, paramValue);
	}

	// Token: 0x0600072E RID: 1838 RVA: 0x0002DECF File Offset: 0x0002C0CF
	private static void ApplyToBlockFunc(MaterialPropertyBlock hBlock, int nNameID, Texture paramValue)
	{
		hBlock.SetTexture(nNameID, paramValue);
	}

	// Token: 0x0600072F RID: 1839 RVA: 0x0002DED9 File Offset: 0x0002C0D9
	public SGShaderParamTexture(string sParamName)
	{
		this.paramName = sParamName;
		this.paramValue = null;
		this.m_nParamID = 0;
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x0002DEF0 File Offset: 0x0002C0F0
	public void ApplyGlobal()
	{
		SGShaderParamTexture.ApplyGlobalFunc(this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x0002DF03 File Offset: 0x0002C103
	public void ApplyToMaterial(Material hMaterial)
	{
		SGShaderParamTexture.ApplyToMaterialFunc(hMaterial, this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x0002DF17 File Offset: 0x0002C117
	public void ApplyToBlock(MaterialPropertyBlock hBlock)
	{
		SGShaderParamTexture.ApplyToBlockFunc(hBlock, this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x0002DF2C File Offset: 0x0002C12C
	public int GetParamID()
	{
		if (this.m_nParamID == 0)
		{
			return this.m_nParamID = Shader.PropertyToID(this.paramName);
		}
		return this.m_nParamID;
	}

	// Token: 0x06000734 RID: 1844 RVA: 0x0002DF5C File Offset: 0x0002C15C
	public bool IsSet()
	{
		return this.paramValue != null;
	}

	// Token: 0x04000833 RID: 2099
	private string paramName;

	// Token: 0x04000834 RID: 2100
	public Texture paramValue;

	// Token: 0x04000835 RID: 2101
	private int m_nParamID;
}
