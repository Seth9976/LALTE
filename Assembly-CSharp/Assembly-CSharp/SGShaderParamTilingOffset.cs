using System;
using UnityEngine;

// Token: 0x020000A6 RID: 166
[Serializable]
public struct SGShaderParamTilingOffset
{
	// Token: 0x06000768 RID: 1896 RVA: 0x0002E3B0 File Offset: 0x0002C5B0
	private static void ApplyGlobalFunc(int nNameID, Vector4 paramValue)
	{
		Shader.SetGlobalVector(nNameID, paramValue);
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x0002E3B9 File Offset: 0x0002C5B9
	private static void ApplyToMaterialFunc(Material hBlock, int nNameID, Vector4 paramValue)
	{
		hBlock.SetVector(nNameID, paramValue);
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x0002E3C3 File Offset: 0x0002C5C3
	private static void ApplyToBlockFunc(MaterialPropertyBlock hBlock, int nNameID, Vector4 paramValue)
	{
		hBlock.SetVector(nNameID, paramValue);
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x0002E3D0 File Offset: 0x0002C5D0
	public SGShaderParamTilingOffset(string sTextureParamName, float fOffsetRemappingX = 1f, float fOffsetRemappingY = 1f)
	{
		this.paramName = sTextureParamName + "_ST";
		this.paramValue.x = 1f;
		this.paramValue.y = 1f;
		this.paramValue.z = 0f;
		this.paramValue.w = 0f;
		this.m_nParamID = 0;
		this.m_vScaling = Vector4.one;
		this.m_vScaling.z = 1f / fOffsetRemappingX;
		this.m_vScaling.w = 1f / fOffsetRemappingY;
	}

	// Token: 0x0600076C RID: 1900 RVA: 0x0002E464 File Offset: 0x0002C664
	public Vector4 GetScaling()
	{
		return this.m_vScaling;
	}

	// Token: 0x0600076D RID: 1901 RVA: 0x0002E46C File Offset: 0x0002C66C
	public void ApplyGlobal()
	{
		SGShaderParamTilingOffset.ApplyGlobalFunc(this.GetParamID(), Vector4.Scale(this.paramValue, this.m_vScaling));
	}

	// Token: 0x0600076E RID: 1902 RVA: 0x0002E48A File Offset: 0x0002C68A
	public void ApplyToMaterial(Material hMaterial)
	{
		SGShaderParamTilingOffset.ApplyToMaterialFunc(hMaterial, this.GetParamID(), Vector4.Scale(this.paramValue, this.m_vScaling));
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x0002E4A9 File Offset: 0x0002C6A9
	public void ApplyToBlock(MaterialPropertyBlock hBlock)
	{
		SGShaderParamTilingOffset.ApplyToBlockFunc(hBlock, this.GetParamID(), Vector4.Scale(this.paramValue, this.m_vScaling));
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x0002E4C8 File Offset: 0x0002C6C8
	public int GetParamID()
	{
		if (this.m_nParamID == 0)
		{
			return this.m_nParamID = Shader.PropertyToID(this.paramName);
		}
		return this.m_nParamID;
	}

	// Token: 0x06000771 RID: 1905 RVA: 0x0002E4F8 File Offset: 0x0002C6F8
	public Vector2 GetTiling()
	{
		return new Vector2(this.paramValue.x, this.paramValue.y);
	}

	// Token: 0x06000772 RID: 1906 RVA: 0x0002E515 File Offset: 0x0002C715
	public Vector2 GetOffset()
	{
		return new Vector2(this.paramValue.z, this.paramValue.w);
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x0002E532 File Offset: 0x0002C732
	public Vector4 GetParamValueForShader()
	{
		return Vector4.Scale(this.paramValue, this.m_vScaling);
	}

	// Token: 0x06000774 RID: 1908 RVA: 0x0002E545 File Offset: 0x0002C745
	public Vector2 GetOffsetForShader()
	{
		return new Vector2(this.paramValue.z * this.m_vScaling.z, this.paramValue.w * this.m_vScaling.w);
	}

	// Token: 0x06000775 RID: 1909 RVA: 0x0002E57A File Offset: 0x0002C77A
	public void SetTiling(Vector2 vTiling)
	{
		this.paramValue.x = vTiling.x;
		this.paramValue.y = vTiling.y;
	}

	// Token: 0x06000776 RID: 1910 RVA: 0x0002E59E File Offset: 0x0002C79E
	public void SetOffset(Vector2 vOffset)
	{
		this.paramValue.z = vOffset.x;
		this.paramValue.w = vOffset.y;
	}

	// Token: 0x04000848 RID: 2120
	private string paramName;

	// Token: 0x04000849 RID: 2121
	public Vector4 paramValue;

	// Token: 0x0400084A RID: 2122
	private int m_nParamID;

	// Token: 0x0400084B RID: 2123
	private Vector4 m_vScaling;
}
