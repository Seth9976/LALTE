using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001F0 RID: 496
	[ExecuteInEditMode]
	public class EditorIK : MonoBehaviour
	{
		// Token: 0x06000ED1 RID: 3793 RVA: 0x00024C39 File Offset: 0x00022E39
		private void Start()
		{
			this.ik = base.GetComponent<IK>();
			this.ik.GetIKSolver().Initiate(this.ik.transform);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x00024C62 File Offset: 0x00022E62
		private void Update()
		{
			if (this.ik == null)
			{
				return;
			}
			if (this.ik.fixTransforms)
			{
				this.ik.GetIKSolver().FixTransforms();
			}
			this.ik.GetIKSolver().Update();
		}

		// Token: 0x04000A71 RID: 2673
		private IK ik;
	}
}
