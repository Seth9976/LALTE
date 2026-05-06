using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000B9 RID: 185
public class SGRuntimeBatchManager : MonoBehaviour
{
	// Token: 0x060008A3 RID: 2211 RVA: 0x0003B0EC File Offset: 0x000392EC
	private void LateUpdate()
	{
		if (CameraAutoShaderParams.HasRequestedResetShaderTime())
		{
			this.m_fUnscaledTime = 0f;
		}
		if (!UIElement_MenuSystem.IsMenuSystemActive())
		{
			this.m_fUnscaledTime += Time.unscaledDeltaTime;
		}
		int i = 0;
		int count = this.precalcJitterMaterials.Count;
		while (i < count)
		{
			this.precalcJitterMaterials[i].Apply(this.m_fUnscaledTime);
			i++;
		}
	}

	// Token: 0x04000925 RID: 2341
	public List<Material> modifiedMaterials = new List<Material>();

	// Token: 0x04000926 RID: 2342
	public List<SGRuntimeBatchManager.JitterMaterial> precalcJitterMaterials = new List<SGRuntimeBatchManager.JitterMaterial>();

	// Token: 0x04000927 RID: 2343
	private float m_fUnscaledTime;

	// Token: 0x020002B2 RID: 690
	[Serializable]
	public struct JitterMaterial
	{
		// Token: 0x06001C95 RID: 7317 RVA: 0x000E863F File Offset: 0x000E683F
		public void Apply(float fTime)
		{
			this.material.SetFloat(SGRuntimeBatchManager.JitterMaterial.JitterSeedProperty, this.baseSeed + Mathf.Floor(fTime / this.jitterCycle));
		}

		// Token: 0x04002370 RID: 9072
		public static int JitterSeedProperty = Shader.PropertyToID("jitterSeed");

		// Token: 0x04002371 RID: 9073
		public Material material;

		// Token: 0x04002372 RID: 9074
		public float baseSeed;

		// Token: 0x04002373 RID: 9075
		public float jitterCycle;
	}
}
