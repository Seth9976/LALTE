using System;
using UnityEngine;

// Token: 0x020000A3 RID: 163
[Serializable]
public struct SGShaderParamVector2
{
	// Token: 0x0600074F RID: 1871 RVA: 0x0002E18C File Offset: 0x0002C38C
	private static void ApplyGlobalFunc(int nNameID, Vector2 paramValue)
	{
		Shader.SetGlobalVector(nNameID, paramValue);
	}

	// Token: 0x06000750 RID: 1872 RVA: 0x0002E19A File Offset: 0x0002C39A
	private static void ApplyToMaterialFunc(Material hMaterial, int nNameID, Vector2 paramValue)
	{
		hMaterial.SetVector(nNameID, paramValue);
	}

	// Token: 0x06000751 RID: 1873 RVA: 0x0002E1A9 File Offset: 0x0002C3A9
	private static void ApplyToBlockFunc(MaterialPropertyBlock hBlock, int nNameID, Vector2 paramValue)
	{
		hBlock.SetVector(nNameID, paramValue);
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x0002E1B8 File Offset: 0x0002C3B8
	public SGShaderParamVector2(string sParamName)
	{
		this.paramName = sParamName;
		this.paramValue = default(Vector2);
		this.m_nParamID = 0;
	}

	// Token: 0x06000753 RID: 1875 RVA: 0x0002E1D4 File Offset: 0x0002C3D4
	public SGShaderParamVector2(string sParamName, Vector2 vDefault)
	{
		this.paramName = sParamName;
		this.paramValue = vDefault;
		this.m_nParamID = 0;
	}

	// Token: 0x06000754 RID: 1876 RVA: 0x0002E1EB File Offset: 0x0002C3EB
	public void ApplyGlobal()
	{
		SGShaderParamVector2.ApplyGlobalFunc(this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x0002E1FE File Offset: 0x0002C3FE
	public void ApplyToMaterial(Material hMaterial)
	{
		SGShaderParamVector2.ApplyToMaterialFunc(hMaterial, this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x0002E212 File Offset: 0x0002C412
	public void ApplyToBlock(MaterialPropertyBlock hBlock)
	{
		SGShaderParamVector2.ApplyToBlockFunc(hBlock, this.GetParamID(), this.paramValue);
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x0002E228 File Offset: 0x0002C428
	public int GetParamID()
	{
		if (this.m_nParamID == 0)
		{
			return this.m_nParamID = Shader.PropertyToID(this.paramName);
		}
		return this.m_nParamID;
	}

	// Token: 0x0400083F RID: 2111
	private string paramName;

	// Token: 0x04000840 RID: 2112
	public Vector2 paramValue;

	// Token: 0x04000841 RID: 2113
	private int m_nParamID;
}
