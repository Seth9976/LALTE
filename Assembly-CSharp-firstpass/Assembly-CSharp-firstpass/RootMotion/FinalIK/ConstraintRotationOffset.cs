using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001AA RID: 426
	[Serializable]
	public class ConstraintRotationOffset : Constraint
	{
		// Token: 0x06000B7D RID: 2941 RVA: 0x0000E6D0 File Offset: 0x0000C8D0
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
			if (!this.initiated)
			{
				this.defaultLocalRotation = this.transform.localRotation;
				this.lastLocalRotation = this.transform.localRotation;
				this.initiated = true;
			}
			if (this.rotationChanged)
			{
				this.defaultLocalRotation = this.transform.localRotation;
			}
			this.transform.localRotation = this.defaultLocalRotation;
			this.transform.rotation = Quaternion.Slerp(this.transform.rotation, this.offset, this.weight);
			this.lastLocalRotation = this.transform.localRotation;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0000E787 File Offset: 0x0000C987
		public ConstraintRotationOffset()
		{
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0000E78F File Offset: 0x0000C98F
		public ConstraintRotationOffset(Transform transform)
		{
			this.transform = transform;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x0000E79E File Offset: 0x0000C99E
		private bool rotationChanged
		{
			get
			{
				return this.transform.localRotation != this.lastLocalRotation;
			}
		}

		// Token: 0x040007E1 RID: 2017
		public Quaternion offset;

		// Token: 0x040007E2 RID: 2018
		private Quaternion defaultRotation;

		// Token: 0x040007E3 RID: 2019
		private Quaternion defaultLocalRotation;

		// Token: 0x040007E4 RID: 2020
		private Quaternion lastLocalRotation;

		// Token: 0x040007E5 RID: 2021
		private Quaternion defaultTargetLocalRotation;

		// Token: 0x040007E6 RID: 2022
		private bool initiated;
	}
}
