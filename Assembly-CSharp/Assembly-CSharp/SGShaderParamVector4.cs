using System;
using UnityEngine;

// Token: 0x020000A5 RID: 165
[Serializable]
public struct SGShaderParamVector4
{
	// Token: 0x06000760 RID: 1888 RVA: 0x0002E30C File Offset: 0x0002C50C
	private static void ApplyGlobalFunc(int nNameID, Vector4 paramValue)
	{
		Shader.SetGlobalVector(nNameID, paramValue);
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x0002E315 File Offset: 0x0002C515
	private static void ApplyToMaterialFunc(Material hBlock, int nNameID, Vector4 paramValue)
	{
		hBlock.SetVector(nNameID, paramValue);
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x0002E31F File Offset: 0x0002C51F
	private static void ApplyToBlockFunc(MaterialPropertyBlock hBlock, int nNameID, Vector4 paramValue)
	{
		hBlock.SetVector(nNameID, paramValue);
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x0002E329 File Offset: 0x0002C529
	public SGShaderParamVector4(string sParamName)
	{
		this.paramName = sParamName;
		this.paramValue = default(Vector4);
		this.m_nParamID = 0;
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x0002E345 File Offset: 0x0002C545
	public void ApplyGlobal()
	{
		SGShaderParamVector4.ApplyGlobalFunc(this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x0002E358 File Offset: 0x0002C558
	public void ApplyToMaterial(Material hMaterial)
	{
		SGShaderParamVector4.ApplyToMaterialFunc(hMaterial, this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x0002E36C File Offset: 0x0002C56C
	public void ApplyToBlock(MaterialPropertyBlock hBlock)
	{
		SGShaderParamVector4.ApplyToBlockFunc(hBlock, this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x0002E380 File Offset: 0x0002C580
	public int GetParamID()
	{
		if (this.m_nParamID == 0)
		{
			return this.m_nParamID = Shader.PropertyToID(this.paramName);
		}
		return this.m_nParamID;
	}

	// Token: 0x04000845 RID: 2117
	private string paramName;

	// Token: 0x04000846 RID: 2118
	public Vector4 paramValue;

	// Token: 0x04000847 RID: 2119
	private int m_nParamID;
}
