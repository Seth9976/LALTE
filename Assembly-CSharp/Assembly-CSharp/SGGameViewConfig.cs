using System;
using UnityEngine;

// Token: 0x02000095 RID: 149
public class SGGameViewConfig : MonoBehaviour
{
	// Token: 0x060006F1 RID: 1777 RVA: 0x0002D0A4 File Offset: 0x0002B2A4
	public bool CreateMaterialInstance(SGGameViewConfig.MaterialType nMaterialType, out Material hMaterial, out Material hMaterialInstance)
	{
		hMaterial = null;
		switch (nMaterialType)
		{
		case SGGameViewConfig.MaterialType.Main:
			hMaterial = this.material;
			break;
		case SGGameViewConfig.MaterialType.Clear:
			hMaterial = this.clearMaterial;
			break;
		case SGGameViewConfig.MaterialType.Transition:
			hMaterial = (this.supportFreezeFrame ? this.transitionMaterialFreezeFrame : this.transitionMaterial);
			break;
		}
		hMaterialInstance = ((hMaterial != null) ? global::UnityEngine.Object.Instantiate<Material>(hMaterial) : null);
		return hMaterialInstance != null;
	}

	// Token: 0x040007E4 RID: 2020
	public Material material;

	// Token: 0x040007E5 RID: 2021
	public Material clearMaterial;

	// Token: 0x040007E6 RID: 2022
	public Material transitionMaterial;

	// Token: 0x040007E7 RID: 2023
	public Material transitionMaterialFreezeFrame;

	// Token: 0x040007E8 RID: 2024
	public Mesh defaultPlaneMesh;

	// Token: 0x040007E9 RID: 2025
	public bool supportFreezeFrame;

	// Token: 0x02000298 RID: 664
	public enum MaterialType
	{
		// Token: 0x04002319 RID: 8985
		Main,
		// Token: 0x0400231A RID: 8986
		Clear,
		// Token: 0x0400231B RID: 8987
		Transition
	}
}
