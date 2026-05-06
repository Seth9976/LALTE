using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001A9 RID: 425
	[Serializable]
	public class ConstraintRotation : Constraint
	{
		// Token: 0x06000B7A RID: 2938 RVA: 0x0000E676 File Offset: 0x0000C876
		public override void UpdateConstraint()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (!base.isValid)
			{
				return;
			}
			this.transform.rotation = Quaternion.Slerp(this.transform.rotation, this.rotation, this.weight);
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0000E6B6 File Offset: 0x0000C8B6
		public ConstraintRotation()
		{
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0000E6BE File Offset: 0x0000C8BE
		public ConstraintRotation(Transform transform)
		{
			this.transform = transform;
		}

		// Token: 0x040007E0 RID: 2016
		public Quaternion rotation;
	}
}
