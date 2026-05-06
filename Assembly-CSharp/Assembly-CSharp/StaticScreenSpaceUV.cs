using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000A9 RID: 169
public class StaticScreenSpaceUV : MonoBehaviour
{
	// Token: 0x0600078B RID: 1931 RVA: 0x0002EDB0 File Offset: 0x0002CFB0
	public void Init()
	{
		List<Renderer> l_hRendererList = SGHelpers.SharedLists.l_hRendererList;
		l_hRendererList.Clear();
		base.GetComponentsInChildren<Renderer>(true, l_hRendererList);
		foreach (Renderer renderer in l_hRendererList)
		{
			int num = renderer.Ext_GetNumSharedMaterials();
			Matrix4x4 localToWorldMatrix = renderer.transform.localToWorldMatrix;
			for (int i = 0; i < num; i++)
			{
				StaticScreenSpaceUV.SetStaticWorldTransform(renderer, i, localToWorldMatrix);
			}
			RendererMaterialProperties rendererMaterialProperties;
			if (renderer.TryGetComponent<RendererMaterialProperties>(out rendererMaterialProperties))
			{
				rendererMaterialProperties.SetHasStaticScreenSpaceUV(true);
			}
		}
		l_hRendererList.Clear();
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x0002EE54 File Offset: 0x0002D054
	public static void SetStaticWorldTransform(Renderer hRenderer, int nMaterialIndex, Matrix4x4 mWorldTransform)
	{
		MaterialPropertyBlock materialPropertyBlock = SGHelpers.Rendering.TempMaterialBlock.BeginModify(hRenderer, nMaterialIndex);
		materialPropertyBlock.SetMatrix(StaticScreenSpaceUV.StaticWorldTransform, mWorldTransform);
		materialPropertyBlock.SetFloat(StaticScreenSpaceUV.UseStaticWorldTransform, 1f);
		SGHelpers.Rendering.TempMaterialBlock.End();
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x0002EE7D File Offset: 0x0002D07D
	public static void SetStaticWorldTransformToBlock(MaterialPropertyBlock hBlock, Matrix4x4 mWorldTransform)
	{
		hBlock.SetMatrix(StaticScreenSpaceUV.StaticWorldTransform, mWorldTransform);
		hBlock.SetFloat(StaticScreenSpaceUV.UseStaticWorldTransform, 1f);
	}

	// Token: 0x0600078E RID: 1934 RVA: 0x0002EE9C File Offset: 0x0002D09C
	public static bool GetStaticWorldTransform(Renderer hRenderer, int nMaterialIndex, ref Matrix4x4 mWorldTransform)
	{
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		if (nMaterialIndex == -1)
		{
			hRenderer.GetPropertyBlock(shared);
		}
		else
		{
			hRenderer.GetPropertyBlock(shared, nMaterialIndex);
		}
		if (shared.GetFloat(StaticScreenSpaceUV.UseStaticWorldTransform) > 0f)
		{
			mWorldTransform = shared.GetMatrix(StaticScreenSpaceUV.StaticWorldTransform);
			return true;
		}
		return false;
	}

	// Token: 0x04000861 RID: 2145
	private static int StaticWorldTransform = Shader.PropertyToID("_StaticWorldTransform");

	// Token: 0x04000862 RID: 2146
	private static int UseStaticWorldTransform = Shader.PropertyToID("_UseStaticWorldTransform");
}
