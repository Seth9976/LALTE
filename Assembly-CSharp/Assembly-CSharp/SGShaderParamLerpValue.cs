using System;
using UnityEngine;

// Token: 0x020000A2 RID: 162
[Serializable]
public struct SGShaderParamLerpValue
{
	// Token: 0x06000746 RID: 1862 RVA: 0x0002E0CB File Offset: 0x0002C2CB
	private static void ApplyGlobalFunc(int nNameID, float paramValue)
	{
		Shader.SetGlobalFloat(nNameID, paramValue);
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x0002E0D4 File Offset: 0x0002C2D4
	private static void ApplyToMaterialFunc(Material hMaterial, int nNameID, float paramValue)
	{
		hMaterial.SetFloat(nNameID, paramValue);
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x0002E0DE File Offset: 0x0002C2DE
	private static void ApplyToBlockFunc(MaterialPropertyBlock hBlock, int nNameID, float paramValue)
	{
		hBlock.SetFloat(nNameID, paramValue);
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x0002E0E8 File Offset: 0x0002C2E8
	public SGShaderParamLerpValue(string sParamName)
	{
		this.paramName = sParamName;
		this.paramValue = 0f;
		this.m_nParamID = 0;
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x0002E103 File Offset: 0x0002C303
	public SGShaderParamLerpValue(string sParamName, float fDefaultValue)
	{
		this.paramName = sParamName;
		this.paramValue = Mathf.Clamp01(fDefaultValue);
		this.m_nParamID = 0;
	}

	// Token: 0x0600074B RID: 1867 RVA: 0x0002E11F File Offset: 0x0002C31F
	public void ApplyGlobal()
	{
		SGShaderParamLerpValue.ApplyGlobalFunc(this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600074C RID: 1868 RVA: 0x0002E132 File Offset: 0x0002C332
	public void ApplyToMaterial(Material hMaterial)
	{
		SGShaderParamLerpValue.ApplyToMaterialFunc(hMaterial, this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600074D RID: 1869 RVA: 0x0002E146 File Offset: 0x0002C346
	public void ApplyToBlock(MaterialPropertyBlock hBlock)
	{
		SGShaderParamLerpValue.ApplyToBlockFunc(hBlock, this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x0002E15C File Offset: 0x0002C35C
	public int GetParamID()
	{
		if (this.m_nParamID == 0)
		{
			return this.m_nParamID = Shader.PropertyToID(this.paramName);
		}
		return this.m_nParamID;
	}

	// Token: 0x0400083C RID: 2108
	private string paramName;

	// Token: 0x0400083D RID: 2109
	public float paramValue;

	// Token: 0x0400083E RID: 2110
	private int m_nParamID;
}
