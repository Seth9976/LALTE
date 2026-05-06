using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001F7 RID: 503
	public class OffsetPose : MonoBehaviour
	{
		// Token: 0x06000EF3 RID: 3827 RVA: 0x000256D4 File Offset: 0x000238D4
		public void Apply(IKSolverFullBodyBiped solver, float weight)
		{
			for (int i = 0; i < this.effectorLinks.Length; i++)
			{
				this.effectorLinks[i].Apply(solver, weight, solver.GetRoot().rotation);
			}
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x00025710 File Offset: 0x00023910
		public void Apply(IKSolverFullBodyBiped solver, float weight, Quaternion rotation)
		{
			for (int i = 0; i < this.effectorLinks.Length; i++)
			{
				this.effectorLinks[i].Apply(solver, weight, rotation);
			}
		}

		// Token: 0x04000A93 RID: 2707
		public OffsetPose.EffectorLink[] effectorLinks = new OffsetPose.EffectorLink[0];

		// Token: 0x020002A3 RID: 675
		[Serializable]
		public class EffectorLink
		{
			// Token: 0x0600130D RID: 4877 RVA: 0x000392DC File Offset: 0x000374DC
			public void Apply(IKSolverFullBodyBiped solver, float weight, Quaternion rotation)
			{
				solver.GetEffector(this.effector).positionOffset += rotation * this.offset * weight;
				Vector3 vector = solver.GetRoot().position + rotation * this.pin - solver.GetEffector(this.effector).bone.position;
				Vector3 vector2 = this.pinWeight * Mathf.Abs(weight);
				solver.GetEffector(this.effector).positionOffset = new Vector3(Mathf.Lerp(solver.GetEffector(this.effector).positionOffset.x, vector.x, vector2.x), Mathf.Lerp(solver.GetEffector(this.effector).positionOffset.y, vector.y, vector2.y), Mathf.Lerp(solver.GetEffector(this.effector).positionOffset.z, vector.z, vector2.z));
			}

			// Token: 0x04000D62 RID: 3426
			public FullBodyBipedEffector effector;

			// Token: 0x04000D63 RID: 3427
			public Vector3 offset;

			// Token: 0x04000D64 RID: 3428
			public Vector3 pin;

			// Token: 0x04000D65 RID: 3429
			public Vector3 pinWeight;
		}
	}
}
