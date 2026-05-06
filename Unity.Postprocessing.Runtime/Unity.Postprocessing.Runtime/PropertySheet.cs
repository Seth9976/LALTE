using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000063 RID: 99
	public sealed class PropertySheet
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000EC85 File Offset: 0x0000CE85
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000EC8D File Offset: 0x0000CE8D
		public MaterialPropertyBlock properties { get; private set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000EC96 File Offset: 0x0000CE96
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000EC9E File Offset: 0x0000CE9E
		internal Material material { get; private set; }

		// Token: 0x060001D1 RID: 465 RVA: 0x0000ECA7 File Offset: 0x0000CEA7
		internal PropertySheet(Material material)
		{
			this.material = material;
			this.properties = new MaterialPropertyBlock();
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000ECC1 File Offset: 0x0000CEC1
		public void ClearKeywords()
		{
			this.material.shaderKeywords = null;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000ECCF File Offset: 0x0000CECF
		public void EnableKeyword(string keyword)
		{
			this.material.EnableKeyword(keyword);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000ECDD File Offset: 0x0000CEDD
		public void DisableKeyword(string keyword)
		{
			this.material.DisableKeyword(keyword);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000ECEB File Offset: 0x0000CEEB
		internal void Release()
		{
			RuntimeUtilities.Destroy(this.material);
			this.material = null;
		}
	}
}
