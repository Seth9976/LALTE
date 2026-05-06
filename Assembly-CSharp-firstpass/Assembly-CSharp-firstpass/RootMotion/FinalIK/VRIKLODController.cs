using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001FC RID: 508
	public class VRIKLODController : MonoBehaviour
	{
		// Token: 0x06000F0F RID: 3855 RVA: 0x00027143 File Offset: 0x00025343
		private void Start()
		{
			this.ik = base.GetComponent<VRIK>();
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00027151 File Offset: 0x00025351
		private void Update()
		{
			this.ik.solver.LOD = this.GetLODLevel();
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0002716C File Offset: 0x0002536C
		private int GetLODLevel()
		{
			if (this.allowCulled)
			{
				if (this.LODRenderer == null)
				{
					return 0;
				}
				if (!this.LODRenderer.isVisible)
				{
					return 2;
				}
			}
			if ((this.ik.transform.position - Camera.main.transform.position).sqrMagnitude > this.LODDistance * this.LODDistance)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04000AB0 RID: 2736
		public Renderer LODRenderer;

		// Token: 0x04000AB1 RID: 2737
		public float LODDistance = 15f;

		// Token: 0x04000AB2 RID: 2738
		public bool allowCulled = true;

		// Token: 0x04000AB3 RID: 2739
		private VRIK ik;
	}
}
