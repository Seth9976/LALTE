using System;
using UnityEngine;

// Token: 0x020000A1 RID: 161
[Serializable]
public struct SGShaderParamFloatBool
{
	// Token: 0x0600073D RID: 1853 RVA: 0x0002E00C File Offset: 0x0002C20C
	private static void ApplyGlobalFunc(int nNameID, float paramValue)
	{
		Shader.SetGlobalFloat(nNameID, paramValue);
	}

	// Token: 0x0600073E RID: 1854 RVA: 0x0002E015 File Offset: 0x0002C215
	private static void ApplyToMaterialFunc(Material hMaterial, int nNameID, float paramValue)
	{
		hMaterial.SetFloat(nNameID, paramValue);
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x0002E01F File Offset: 0x0002C21F
	private static void ApplyToBlockFunc(MaterialPropertyBlock hBlock, int nNameID, float paramValue)
	{
		hBlock.SetFloat(nNameID, paramValue);
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x0002E029 File Offset: 0x0002C229
	public SGShaderParamFloatBool(string sParamName, bool bDefaultValue = false)
	{
		this.paramName = sParamName;
		this.paramValue = (bDefaultValue ? 1f : 0f);
		this.m_nParamID = 0;
	}

	// Token: 0x06000741 RID: 1857 RVA: 0x0002E04E File Offset: 0x0002C24E
	public void ApplyGlobal()
	{
		SGShaderParamFloatBool.ApplyGlobalFunc(this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000742 RID: 1858 RVA: 0x0002E061 File Offset: 0x0002C261
	public void ApplyToMaterial(Material hMaterial)
	{
		SGShaderParamFloatBool.ApplyToMaterialFunc(hMaterial, this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000743 RID: 1859 RVA: 0x0002E075 File Offset: 0x0002C275
	public void ApplyToBlock(MaterialPropertyBlock hBlock)
	{
		SGShaderParamFloatBool.ApplyToBlockFunc(hBlock, this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x0002E08C File Offset: 0x0002C28C
	public int GetParamID()
	{
		if (this.m_nParamID == 0)
		{
			return this.m_nParamID = Shader.PropertyToID(this.paramName);
		}
		return this.m_nParamID;
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x0002E0BC File Offset: 0x0002C2BC
	public bool ValueAsBool()
	{
		return this.paramValue > 0f;
	}

	// Token: 0x04000839 RID: 2105
	private string paramName;

	// Token: 0x0400083A RID: 2106
	public float paramValue;

	// Token: 0x0400083B RID: 2107
	private int m_nParamID;
}
