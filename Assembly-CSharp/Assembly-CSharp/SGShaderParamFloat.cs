using System;
using UnityEngine;

// Token: 0x020000A0 RID: 160
[Serializable]
public struct SGShaderParamFloat
{
	// Token: 0x06000735 RID: 1845 RVA: 0x0002DF6A File Offset: 0x0002C16A
	private static void ApplyGlobalFunc(int nNameID, float paramValue)
	{
		Shader.SetGlobalFloat(nNameID, paramValue);
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x0002DF73 File Offset: 0x0002C173
	private static void ApplyToMaterialFunc(Material hMaterial, int nNameID, float paramValue)
	{
		hMaterial.SetFloat(nNameID, paramValue);
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x0002DF7D File Offset: 0x0002C17D
	private static void ApplyToBlockFunc(MaterialPropertyBlock hBlock, int nNameID, float paramValue)
	{
		hBlock.SetFloat(nNameID, paramValue);
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x0002DF87 File Offset: 0x0002C187
	public SGShaderParamFloat(string sParamName, float fDefaultValue = 0f)
	{
		this.paramName = sParamName;
		this.paramValue = fDefaultValue;
		this.m_nParamID = 0;
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x0002DF9E File Offset: 0x0002C19E
	public void ApplyGlobal()
	{
		SGShaderParamFloat.ApplyGlobalFunc(this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600073A RID: 1850 RVA: 0x0002DFB1 File Offset: 0x0002C1B1
	public void ApplyToMaterial(Material hMaterial)
	{
		SGShaderParamFloat.ApplyToMaterialFunc(hMaterial, this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x0002DFC5 File Offset: 0x0002C1C5
	public void ApplyToBlock(MaterialPropertyBlock hBlock)
	{
		SGShaderParamFloat.ApplyToBlockFunc(hBlock, this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x0002DFDC File Offset: 0x0002C1DC
	public int GetParamID()
	{
		if (this.m_nParamID == 0)
		{
			return this.m_nParamID = Shader.PropertyToID(this.paramName);
		}
		return this.m_nParamID;
	}

	// Token: 0x04000836 RID: 2102
	private string paramName;

	// Token: 0x04000837 RID: 2103
	public float paramValue;

	// Token: 0x04000838 RID: 2104
	private int m_nParamID;
}
