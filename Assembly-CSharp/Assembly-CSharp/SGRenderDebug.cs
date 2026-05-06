using System;
using UnityEngine;

// Token: 0x02000059 RID: 89
public class SGRenderDebug : MonoBehaviour
{
	// Token: 0x06000395 RID: 917 RVA: 0x00016DA8 File Offset: 0x00014FA8
	private void OnWillRenderObject()
	{
		Renderer renderer;
		if (base.TryGetComponent<Renderer>(out renderer))
		{
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			renderer.GetPropertyBlock(shared);
			int num = renderer.Ext_GetNumSharedMaterials();
			for (int i = 0; i < num; i++)
			{
				renderer.GetPropertyBlock(shared, i);
			}
			shared.Clear();
		}
	}
}
