using System;
using UnityEngine;

// Token: 0x020000A4 RID: 164
[Serializable]
public struct SGShaderParamVector3
{
	// Token: 0x06000758 RID: 1880 RVA: 0x0002E258 File Offset: 0x0002C458
	private static void ApplyGlobalFunc(int nNameID, Vector3 paramValue)
	{
		Shader.SetGlobalVector(nNameID, paramValue);
	}

	// Token: 0x06000759 RID: 1881 RVA: 0x0002E266 File Offset: 0x0002C466
	private static void ApplyToMaterialFunc(Material hMaterial, int nNameID, Vector3 paramValue)
	{
		hMaterial.SetVector(nNameID, paramValue);
	}

	// Token: 0x0600075A RID: 1882 RVA: 0x0002E275 File Offset: 0x0002C475
	private static void ApplyToBlockFunc(MaterialPropertyBlock hBlock, int nNameID, Vector3 paramValue)
	{
		hBlock.SetVector(nNameID, paramValue);
	}

	// Token: 0x0600075B RID: 1883 RVA: 0x0002E284 File Offset: 0x0002C484
	public SGShaderParamVector3(string sParamName)
	{
		this.paramName = sParamName;
		this.paramValue = default(Vector3);
		this.m_nParamID = 0;
	}

	// Token: 0x0600075C RID: 1884 RVA: 0x0002E2A0 File Offset: 0x0002C4A0
	public void ApplyGlobal()
	{
		SGShaderParamVector3.ApplyGlobalFunc(this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600075D RID: 1885 RVA: 0x0002E2B3 File Offset: 0x0002C4B3
	public void ApplyToMaterial(Material hMaterial)
	{
		SGShaderParamVector3.ApplyToMaterialFunc(hMaterial, this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x0002E2C7 File Offset: 0x0002C4C7
	public void ApplyToBlock(MaterialPropertyBlock hBlock)
	{
		SGShaderParamVector3.ApplyToBlockFunc(hBlock, this.GetParamID(), this.paramValue);
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x0002E2DC File Offset: 0x0002C4DC
	public int GetParamID()
	{
		if (this.m_nParamID == 0)
		{
			return this.m_nParamID = Shader.PropertyToID(this.paramName);
		}
		return this.m_nParamID;
	}

	// Token: 0x04000842 RID: 2114
	private string paramName;

	// Token: 0x04000843 RID: 2115
	public Vector3 paramValue;

	// Token: 0x04000844 RID: 2116
	private int m_nParamID;
}
