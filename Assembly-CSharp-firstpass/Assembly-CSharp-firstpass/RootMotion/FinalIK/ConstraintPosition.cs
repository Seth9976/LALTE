using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001A7 RID: 423
	[Serializable]
	public class ConstraintPosition : Constraint
	{
		// Token: 0x06000B73 RID: 2931 RVA: 0x0000E539 File Offset: 0x0000C739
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
			this.transform.position = Vector3.Lerp(this.transform.position, this.position, this.weight);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0000E579 File Offset: 0x0000C779
		public ConstraintPosition()
		{
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0000E581 File Offset: 0x0000C781
		public ConstraintPosition(Transform transform)
		{
			this.transform = transform;
		}

		// Token: 0x040007DB RID: 2011
		public Vector3 position;
	}
}
